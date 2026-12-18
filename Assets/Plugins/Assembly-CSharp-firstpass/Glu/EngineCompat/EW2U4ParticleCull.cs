// EW2U4ParticleCull v1.2 (CD-045). L-SYS-24 (Reports/Particles/LSYS24_421/SHIM.md), SOURCE_FAITHFUL: Unity 4.2.1's visibility culling of "procedural" Shuriken
// systems, for the cullable ONE-SHOT systems (142 shipped). The base stays F1 (cullingMode AlwaysSimulate in the data); this shim
// adds only what 4.2.1 does on top of always-simulate.
// CARD-EXEMPT: an engine-compat shim shipped in the game (CD-045), not a tool that produces a quoted number; verified by the
// probe Inventory/probes/pfx_cull421 (v1.9: cmp.py series and deactcmp.py vs 4.2.1, planted inverted shim) and the pilot runs in Reports/B61.
//
// The 4.2.1 rule (shipped libunity.so, IDA, Reports/Particles/LSYS24_421/README.md section 1):
//   cullable  = supportsProcedural (0x1C9870) and renderMode != Stretch (0x1D0B88) and not invalidated (state+23: a parent's
//               enabled SubModule every frame, or a script setter; cleared by AwakeFromLoad and by Play from the stopped state)
//   seen -> unseen (RendererBecameInvisible 0x1DAB78 -> Cull 0x1DAB30): culled = 1, Clear, cullTime = now, RemoveFromManager.
//               playing / stopped flags untouched, so IsAlive (0x1C8FE4: !IsStopped || count) stays true while playing.
//   unseen -> seen (RendererBecameVisible 0x1DBA54): culled = 0; if still playing and emitting and procedural:
//               Simulate(t + elapsed, restart) (0x1DB61C) then Play (0x1DB750). Catch-up 0x1D0460: if t + elapsed > duration +
//               max lifetime (one-shot) Simulate stops and clears, and the Play restarts from t = 0.
//   Play on a culled system (0x1DB750) keeps it culled (Cull again: clear, new cull time).
//
// Unity 6 mapping (this file):
//   visibility  : OnBecameVisible / OnBecameInvisible of the ParticleSystemRenderer's GameObject (Unity 6 keeps an EMPTY playing
//                 system visible and drops a stopped one, like the 4.2.1 renderer list; probe evidence in SHIM.md). The events are
//                 queued and applied at the start of the next frame's Update, with the event frame's Time.time.
//   culled      : Clear (or Stop + Clear when its emission has ended, so IsAlive turns false as on 4.2.1) and
//                 main.simulationSpeed = 0: time frozen, count 0, isPlaying / IsAlive as 4.2.1 reports them.
//   seen again  : speed restored; Simulate(t + elapsed, false, restart: true, fixedTimeStep: true) + Play, or Stop + Clear + Play
//                 (replay from 0) when t + elapsed > duration + max start lifetime. t + elapsed is first rounded down to a
//                 multiple of Time.fixedDeltaTime, as 4.2.1's fixed-step catch-up leaves it (measured, SHIM.md).
//   Play while culled: detected at the start of PostLateUpdate (same frame): cull time restarts, it stays culled.
//   stopped in view (v1.2, B61, K55): Unity 6 drops a STOPPED system from the visible set at once (OnBecameInvisible in view).
//                 4.2.1 keeps it in the scene (ParticleSystemRenderer::UpdateRenderer, editor 0x673FA0, SetVisible(true)) with
//                 the renderer box of its last update: 0 particles -> a zero box at the local origin (UpdateBounds 0x6684A0,
//                 CombineBoundsRec 0x675A80; every cullable system is local space), so a point at the transform position that
//                 follows the transform. So a stop-time OnBecameInvisible while that point is inside a camera frustum (camera
//                 cullingMask has the layer, renderer enabled) does not cull: the system stays "seen" and is tested every frame
//                 at the start of PostLateUpdate; the frame the point is outside every frustum counts as its unseen event.
//   SetActive(false): "seen" is forgotten, no cull (probe placement INDEACT on 4.2.1: Renderer::RemoveFromScene 0x6B2E70 sends
//                 no BecameInvisible, m_IsVisibleInScene is never set for this renderer). A CULLED system STAYS culled
//                 (v1.2): ParticleSystem::Deactivate (0x66A410) = SyncJobs + RemoveFromManager; culled (state+0x18) is cleared
//                 only by RendererBecameVisible (0x66AC55). v1.1 unculled here, an outcome match for the pool path only (K55).
//   registration: a scan of the active ParticleSystems in the first Camera.onPreCull of each frame (before any culling of that
//                 frame), so instantiated, pooled and re-enabled prefabs are tracked before they can be seen; each new instance is
//                 classified once by Classify421 (= Inventory/probes/pfx_cull421/classify421.py) and only CULL_ONESHOT systems get
//                 this component.
//   script setters: 4.2.1's setters (enableEmission, emissionRate, startSpeed, startLifetime, gravityModifier, SetParticles,
//                 Emit(Particle)) make a system non-cullable until its next Play from the stopped state. Unity 6 cannot see the
//                 call: the game's call sites call EW2U4ParticleCull.OnScriptSetter(ps) (EW2: EWSystemParticle.Deactive / Reactive).
//
// Toggles: Enabled (A/B), PlantInvert (DIAGNOSTIC planted fault: transitions swapped), LogEvents (probe evidence).
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.LowLevel;

namespace Glu.EngineCompat
{
	[DisallowMultipleComponent]
	[AddComponentMenu("")]
	public sealed class EW2U4ParticleCull : MonoBehaviour
	{
		public const string Version = "1.2";

		static readonly List<EW2U4ParticleCull> s_all = new List<EW2U4ParticleCull>();
		static readonly List<EW2U4ParticleCull> s_pending = new List<EW2U4ParticleCull>();
		static readonly Dictionary<int, int> s_known = new Dictionary<int, int>(); // instance id -> last frame found by the scan
		static readonly List<int> s_drop = new List<int>();
		static int s_scanFrame = -1;

		public static int Tracked { get { return s_all.Count; } }

		ParticleSystem m_ps;
		bool m_visible;     // the renderer is in the visible set (4.2.1: was seen and not yet unseen)
		bool m_culled;      // 4.2.1 state+24
		bool m_invalid;     // 4.2.1 state+23 (script setter)
		float m_cullTime;
		float m_frozenT;
		float m_speed = 1f;
		bool m_lastPlaying;
		bool m_watch;       // v1.2: stopped and dropped by Unity 6 while its 4.2.1 point box is still in view
		bool m_watchQueued;
		ParticleSystemRenderer m_renderer;
		static readonly List<Camera> s_camsCur = new List<Camera>(), s_camsLast = new List<Camera>();
		static int s_camFrame = -1;
		static readonly Plane[] s_planes = new Plane[6];
		readonly List<int> m_events = new List<int>(2); // +1 visible, -1 invisible (Unity 6), -2 left view (v1.2 point test), -3 stop drop in view
		readonly List<float> m_eventTimes = new List<float>(2);

		// ---- installation and registration -------------------------------------------------------------------------------------

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void ResetStatics()
		{
			s_all.Clear(); s_pending.Clear(); s_known.Clear(); s_scanFrame = -1;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Install()
		{
			Camera.onPreCull -= OnPreCull;
			Camera.onPreCull += OnPreCull;
			PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
			for (int i = 0; i < root.subSystemList.Length; i++)
			{
				System.Type t = root.subSystemList[i].type;
				if (t == typeof(UnityEngine.PlayerLoop.Update)) root.subSystemList[i] = Insert(root.subSystemList[i], typeof(EarlyStep), EarlyUpdate);
				else if (t == typeof(UnityEngine.PlayerLoop.PostLateUpdate)) root.subSystemList[i] = Insert(root.subSystemList[i], typeof(LateStep), LatePoll);
			}
			PlayerLoop.SetPlayerLoop(root);
		}

		struct EarlyStep { }
		struct LateStep { }

		static PlayerLoopSystem Insert(PlayerLoopSystem parent, System.Type type, PlayerLoopSystem.UpdateFunction f)
		{
			List<PlayerLoopSystem> l = new List<PlayerLoopSystem>();
			l.Add(new PlayerLoopSystem { type = type, updateDelegate = f });
			if (parent.subSystemList != null)
				foreach (PlayerLoopSystem s in parent.subSystemList) if (s.type != type) l.Add(s);
			parent.subSystemList = l.ToArray();
			return parent;
		}

		static void OnPreCull(Camera cam)
		{
			// v1.2: the cameras that render (4.2.1's Scene::NotifyVisible is per rendering camera); a manually rendered disabled
			// camera counts, as it does for OnBecameVisible
			if (s_camFrame != Time.frameCount)
			{
				s_camsLast.Clear(); s_camsLast.AddRange(s_camsCur); s_camsCur.Clear(); s_camFrame = Time.frameCount;
			}
			if (!s_camsCur.Contains(cam)) s_camsCur.Add(cam);
			if (s_scanFrame == Time.frameCount) return;
			s_scanFrame = Time.frameCount;
			ParticleSystem[] all = FrameSystems();
			foreach (ParticleSystem ps in all) Discover(ps);
			if (s_scanFrame % 300 == 0)
			{
				s_drop.Clear();
				foreach (KeyValuePair<int, int> kv in s_known) if (s_scanFrame - kv.Value > 300) s_drop.Add(kv.Key);
				foreach (int k in s_drop) s_known.Remove(k);
			}
		}

		// second review 2026-12-02 (S10): the active systems, found once per frame and shared with EW2U4Particles (CD-018). Since LP13-2
		// (2026-12-08) CD-018 scans first, in its player-loop step after ParticleSystemEndUpdateAll (and after CD-063's step), and this
		// file reuses that set in the first Camera.onPreCull. Between the two only engine steps run: no game code has a render callback
		// (grep 2026-12-08), and the onPreCull subscribers (RenderOrder, ShaderLoad, Trail) create, destroy or switch no system.
		// Run lp13_particles (121,082 frames, 3 rows): no MissingReference error.
		static ParticleSystem[] s_frameSystems;
		static int s_frameSystemsAt = -1;
		public static ParticleSystem[] FrameSystems()
		{
			if (s_frameSystems == null || s_frameSystemsAt != Time.frameCount)
			{
				s_frameSystems = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				s_frameSystemsAt = Time.frameCount;
			}
			return s_frameSystems;
		}

		/// <summary>Registers a system (called by the scan; may be called by other code that already walks the systems).</summary>
		public static void Discover(ParticleSystem ps)
		{
			int id = ps.GetInstanceID();
			if (s_known.ContainsKey(id)) { s_known[id] = s_scanFrame; return; }
			s_known[id] = s_scanFrame;
			if (ps.GetComponent<EW2U4ParticleCull>() != null) return;
			if (Classify421(ps) != "CULL_ONESHOT") return;
			ps.gameObject.AddComponent<EW2U4ParticleCull>();
		}

		/// <summary>4.2.1 state+23 = 1: the game called a ParticleSystem setter (enableEmission, emissionRate, startSpeed,
		/// startLifetime, gravityModifier, SetParticles, Emit(Particle)) on this system.</summary>
		public static void OnScriptSetter(ParticleSystem ps)
		{
			if (ps == null) return;
			EW2U4ParticleCull c = ps.GetComponent<EW2U4ParticleCull>();
			if (c == null) return;
			c.m_invalid = true;
			c.m_lastPlaying = ps.isPlaying;
			c.m_frozenT = ps.time;
		}

		// ---- the 4.2.1 classification (classify421.py v1.0) ---------------------------------------------------------------------

		/// <summary>"CULL_LOOP", "CULL_ONESHOT" or "NOCULL" by the 4.2.1 rule.</summary>
		public static string Classify421(ParticleSystem ps)
		{
			// audit 2026-12-17: the same tests as NotCullableBecause, stopping at the first, with no list or string built (Discover
			// classifies every new system instance; the reasons text is for diagnostics)
			if (Reasons(ps, null)) return "NOCULL";
			return ps.main.loop ? "CULL_LOOP" : "CULL_ONESHOT";
		}

		/// <summary>Comma-separated reasons (classify421.py tags), empty when 4.2.1 would cull the system.</summary>
		public static string NotCullableBecause(ParticleSystem ps)
		{
			List<string> why = new List<string>();
			Reasons(ps, why);
			return string.Join(",", why.ToArray());
		}

		// true when 4.2.1 would not cull the system; with a list, every reason is added (and the return is whether any was)
		static bool Reasons(ParticleSystem ps, List<string> why)
		{
			ParticleSystem.MainModule main = ps.main;
			if ((main.simulationSpace != ParticleSystemSimulationSpace.Local) && Hit(why, "world_space")) return true;
			if ((main.startLifetime.mode == ParticleSystemCurveMode.TwoCurves || main.startLifetime.mode == ParticleSystemCurveMode.TwoConstants) && Hit(why, "random_lifetime")) return true;
			ParticleSystem.EmissionModule em = ps.emission;
			if ((IsNonZero(em.rateOverDistance)) && Hit(why, "distance_emission")) return true;
			if ((ps.externalForces.enabled) && Hit(why, "external_forces")) return true;
			if ((ps.limitVelocityOverLifetime.enabled) && Hit(why, "clamp_velocity")) return true;
			if ((ps.rotationBySpeed.enabled) && Hit(why, "rotation_by_speed")) return true;
			if ((ps.collision.enabled) && Hit(why, "collision")) return true;
			if ((ps.subEmitters.enabled) && Hit(why, "sub_emitters")) return true;
			ParticleSystem.RotationOverLifetimeModule rot = ps.rotationOverLifetime;
			if ((rot.enabled && !(MmcOk(rot.z) && (!rot.separateAxes || (MmcOk(rot.x) && MmcOk(rot.y))))) && Hit(why, "rotation_curve_gt8")) return true;
			ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
			if ((vel.enabled && !(MmcOk(vel.x) && MmcOk(vel.y) && MmcOk(vel.z))) && Hit(why, "velocity_curve_gt8")) return true;
			ParticleSystem.ForceOverLifetimeModule force = ps.forceOverLifetime;
			if ((force.enabled && !(MmcOk(force.x) && MmcOk(force.y) && MmcOk(force.z))) && Hit(why, "force_curve_gt8")) return true;
			if ((force.enabled && force.randomized) && Hit(why, "force_random_per_frame")) return true;
			ParticleSystemRenderer r = ps.GetComponent<ParticleSystemRenderer>();
			if ((r != null && r.renderMode == ParticleSystemRenderMode.Stretch) && Hit(why, "stretch_render")) return true;
			if ((r == null) && Hit(why, "no_renderer")) return true;
			if ((IsSubEmitterChild(ps)) && Hit(why, "is_sub_emitter")) return true;
			return why != null && why.Count > 0;
		}

		static bool Hit(List<string> why, string tag)
		{
			if (why == null) return true;   // stop at the first reason
			why.Add(tag);
			return false;
		}

		static bool IsNonZero(ParticleSystem.MinMaxCurve c)
		{
			switch (c.mode)
			{
				case ParticleSystemCurveMode.Constant: return c.constant != 0f;
				case ParticleSystemCurveMode.TwoConstants: return c.constantMin != 0f || c.constantMax != 0f;
				default: return c.curveMultiplier != 0f;
			}
		}

		// classify421.py segs_ok: segments on [0, 1] counted from the keys, <= 8
		static bool SegsOk(AnimationCurve c)
		{
			if (c == null || c.length == 0) return true;
			Keyframe[] k = c.keys;
			int n = k[0].time == 0f ? k.Length - 1 : k.Length;
			if (k[k.Length - 1].time != 1f) n++;
			return n <= 8;
		}

		static bool MmcOk(ParticleSystem.MinMaxCurve c)
		{
			if (c.mode == ParticleSystemCurveMode.Curve) return SegsOk(c.curveMax);
			if (c.mode == ParticleSystemCurveMode.TwoCurves) return SegsOk(c.curveMax) && SegsOk(c.curveMin);
			return true;
		}

		static readonly List<ParticleSystem> s_subBuf = new List<ParticleSystem>();
		static bool IsSubEmitterChild(ParticleSystem ps)
		{
			ps.transform.root.GetComponentsInChildren(true, s_subBuf);   // audit 2026-12-17: a reused list, no array per system
			for (int k = 0; k < s_subBuf.Count; k++)
			{
				ParticleSystem p = s_subBuf[k];
				if (p == ps) continue;
				ParticleSystem.SubEmittersModule sm = p.subEmitters;
				if (!sm.enabled) continue;
				for (int i = 0; i < sm.subEmittersCount; i++) if (sm.GetSubEmitterSystem(i) == ps) return true;
			}
			return false;
		}

		// ---- per-system state machine ------------------------------------------------------------------------------------------

		void Awake()
		{
			m_ps = GetComponent<ParticleSystem>();
			m_renderer = GetComponent<ParticleSystemRenderer>();
			s_all.Add(this);
		}

		void OnDestroy()
		{
			s_all.Remove(this);
			s_pending.Remove(this);
		}

		void OnBecameVisible() { Queue(1); }

		void OnBecameInvisible()
		{
			// Unity 6 drops a stopped system at once; 4.2.1 keeps it while its point box is in view (v1.2)
			Queue(m_ps != null && m_ps.isStopped && PointInView() ? -3 : -1);
		}

		/// <summary>4.2.1's renderer box of a stopped one-shot: a point at the transform position (v1.2); inside the frustum of
		/// a camera that rendered this frame or the previous one (Camera.onPreCull) and whose cullingMask has the layer, with the
		/// renderer enabled.</summary>
		bool PointInView()
		{
			if (m_renderer == null || !m_renderer.enabled) return false;
			int bit = 1 << gameObject.layer;
			Bounds b = new Bounds(transform.position, Vector3.zero);
			return InAny(s_camsCur, bit, b) || InAny(s_camsLast, bit, b);
		}

		static bool InAny(List<Camera> cams, int bit, Bounds b)
		{
			for (int i = 0; i < cams.Count; i++)
			{
				Camera c = cams[i];
				if (c == null || (c.cullingMask & bit) == 0) continue;
				GeometryUtility.CalculateFrustumPlanes(c, s_planes);
				if (GeometryUtility.TestPlanesAABB(s_planes, b)) return true;
			}
			return false;
		}

		void Queue(int ev)
		{
			if (m_events.Count == 0) s_pending.Add(this);
			m_events.Add(ev);
			m_eventTimes.Add(Time.time);
		}

		static void EarlyUpdate()
		{
			if (s_pending.Count == 0) return;
			for (int i = 0; i < s_pending.Count; i++)
			{
				EW2U4ParticleCull c = s_pending[i];
				if (c == null || c.m_ps == null) continue;
				for (int j = 0; j < c.m_events.Count; j++) c.Apply(c.m_events[j], c.m_eventTimes[j]);
				c.m_events.Clear(); c.m_eventTimes.Clear();
			}
			s_pending.Clear();
		}

		void Apply(int ev, float when)
		{
			if (ev > 0)
			{
				Log(when, "visible");
				m_watch = false; m_watchQueued = false;
				m_visible = true;
				if (m_culled) Uncull(when);
			}
			else if (ev == -3)
			{
				// stopped in view: 4.2.1 still sees it; watch its point box (v1.2)
				if (!m_visible || m_culled) return;
				m_watch = true; m_watchQueued = false;
				Log(when, "stopped_in_view");
			}
			else
			{
				if (ev == -2 && !m_watch) return; // a visible event came first
				m_watch = false; m_watchQueued = false;
				Log(when, ev == -2 ? "invisible_point" : "invisible");
				if (m_visible && !m_culled && !m_invalid) Cull(when);
				m_visible = false;
			}
		}

		void Cull(float when)
		{
			m_culled = true;
			m_cullTime = when;
			ParticleSystem.MainModule main = m_ps.main;
			m_speed = main.simulationSpeed;
			bool ended = m_ps.isStopped || (m_ps.isPlaying && !m_ps.isEmitting);
			if (ended) m_ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
			else m_ps.Clear(false);
			main.simulationSpeed = 0f;
			m_frozenT = m_ps.time;
			m_lastPlaying = m_ps.isPlaying;
			Log(when, ended ? "cull_ended t=" + F(m_frozenT) : "cull t=" + F(m_frozenT));
		}

		void Uncull(float when)
		{
			m_culled = false;
			ParticleSystem.MainModule main = m_ps.main;
			main.simulationSpeed = m_speed;
			if (m_invalid || !m_ps.isPlaying || !m_ps.isEmitting) { Log(when, "uncull_plain"); return; }
			float total = m_frozenT + (when - m_cullTime);
			// 4.2.1's catch-up simulates in fixed steps and drops the remainder: measured t = floor(total / 0.02) x 0.02
			// (probe: INOFF 4.967 -> 4.96, INSTOP 1.333 -> 1.32). Unity 6's Simulate keeps the remainder, so quantize here.
			float step = Time.fixedDeltaTime;
			if (step > 0f) total = Mathf.Floor(total / step + 1e-4f) * step;
			if (total > main.duration + MaxLifetime(main))
			{
				m_ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
				m_ps.Play(false);
				Log(when, "uncull_replay total=" + F(total));
			}
			else
			{
				m_ps.Simulate(total, false, true, true);
				m_ps.Play(false);
				Log(when, "uncull_simulate total=" + F(total));
			}
		}

		static float MaxLifetime(ParticleSystem.MainModule main)
		{
			ParticleSystem.MinMaxCurve c = main.startLifetime;
			if (c.mode == ParticleSystemCurveMode.Constant) return c.constant;
			if (c.mode == ParticleSystemCurveMode.TwoConstants) return Mathf.Max(c.constantMin, c.constantMax);
			float m = 0f;
			if (c.curveMax != null) foreach (Keyframe k in c.curveMax.keys) m = Mathf.Max(m, k.value);
			return m * c.curveMultiplier;
		}

		// start of PostLateUpdate: every script Update / LateUpdate of this frame has run
		static void LatePoll()
		{
			if (s_all.Count == 0)
			{
				return;
			}
			for (int i = 0; i < s_all.Count; i++)
			{
				EW2U4ParticleCull c = s_all[i];
				if (c == null || c.m_ps == null) continue;
				if (c.m_watch && !c.m_watchQueued && !c.PointInView())
				{
					// the frame its 4.2.1 point box is outside every frustum: the unseen event (applied next frame, this time)
					c.m_watchQueued = true;
					c.Queue(-2);
				}
				if (!(c.m_culled || c.m_invalid)) continue;
				c.Poll();
			}
		}

		void Poll()
		{
			bool playing = m_ps.isPlaying;
			float t = m_ps.time;
			bool restarted = playing && (!m_lastPlaying || t < m_frozenT - 1e-4f);
			if (restarted)
			{
				// Play from the stopped state (or a time reset): 4.2.1 clears state+23; a culled system stays culled
				m_invalid = false;
				if (m_culled)
				{
					m_ps.Clear(false);
					m_cullTime = Time.time;
					Log(Time.time, "replay_while_culled");
				}
			}
			m_lastPlaying = playing;
			m_frozenT = t;
		}

		void OnDisable()
		{
			// the renderer leaves the scene. Probe placement INDEACT (4.2.1, SHIM.md): deactivating a seen system does NOT cull it; after
			// SetActive(true) off view it restarts (play on awake) and simulates like a never-seen system. So: forget "seen", no cull.
			// A CULLED system stays culled (4.2.1 ParticleSystem::Deactivate keeps state+0x18; a later Play culls again; K55). v1.1
			// unculled here: right for the game's pool path only because v1.0 culled a hit effect that ENDED IN VIEW, which 4.2.1
			// does not do (the stop-time handling above, v1.2; BLOCKER_LEDGER B61).
			if (m_culled) Log(Time.time, "deactivate_culled");
			m_visible = false;
			m_watch = false; m_watchQueued = false;
			if (m_events.Count > 0) { m_events.Clear(); m_eventTimes.Clear(); s_pending.Remove(this); }
		}

		// ---- diagnostics -------------------------------------------------------------------------------------------------------

		void Log(float when, string what)
		{
		}

		static string F(float v) { return v.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture); }

	}
}
