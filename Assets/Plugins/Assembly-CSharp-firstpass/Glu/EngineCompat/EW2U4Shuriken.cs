// CD-063 v1.3 (2026-12-11, what's-left L22, R3 for a prewarmed loop: its birth schedule goes on too. EW2RateProbe v1.3 case LP_s7,
// switched off at clock 1.0667 (off the 0.1 s emission grid): at the switch-on Unity 6 emitted at once and kept a second birth phase,
// 4.2.1 went on with its next birth at 1.1. v1.2 restored only the particles and the clock; the old LP_off case switched off at 1.0,
// on the grid, and could not see it. Now GoOn, as R3 emitting and R4 do. Plant 10 = v1.2's prewarmed-loop restore).
// CD-063 v1.2 (2026-12-01, R4 from EW2RateProbe v1.2's pauseoff case: a PAUSED system switched off and on).
// CD-063 v1.1 (2026-11-30, v1.1: R1's removal step only after a Play that found live particles - phone cost; v1.0 KB topic 27 L-SYS-73; the user: "Yes, build it"), SOURCE_FAITHFUL (engine-semantic): Unity 4.2.1's Shuriken
// rules for EW2's own particle calls, where Unity 6 differs. Oracle: the Unity 4.2.1f4 editor running EW2RateProbe v1.1
// (Inventory/probes/rate421: one C# 3 source in both editors, every frame compared on game time by rate_compare).
// The rules (4.2.1 measured, Unity 6 differs):
//  R1 restart: Play on a playing or stopped system WITHOUT prewarm restarts its clock in both engines; Unity 6 emits one particle at
//     once, 4.2.1 does not (its next birth one emission interval on; from then on the births coincide). Applied: Play, then the one
//     particle born at the restart instant is removed after Unity 6's next particle update (a player-loop step after
//     PostLateUpdate.ParticleSystemEndUpdateAll, before any draw).
//     A paused system resumes in both engines alike (no rule).
//  R2 prewarmed loop: Play while it plays does nothing in 4.2.1 (Unity 6 restarts its clock); Play on a stopped one starts a fresh
//     prewarmed loop in 4.2.1 (Unity 6 goes on with the old particles, no prewarm). Applied: the first is skipped, the second is a
//     Stop-and-clear before Play, so Unity 6 prewarms.
//  R3 switch-off: a system switched off while playing keeps its particles in 4.2.1, frozen (not aged), and goes on with them at the
//     switch-on (clock restarted from 0 without prewarm; a prewarmed loop's clock goes on); Unity 6 empties it. Applied by SetActive:
//     the particles and clock are read before the switch-off and put back after the switch-on. v1.0 (EW2RateProbe v1.1): a play-on-
//     awake system restarts its clock at the switch-on (as Unity 6) and keeps its particles, a stopped one's too; a system that is not
//     play on awake goes on with its clock and birth schedule (emitting) or stays stopped with its particles going on dying (stopped);
//     a stopped prewarmed loop prewarms afresh in both engines (not kept).
//  R4 (v1.2, measured on the 4.2.1 editor, EW2RateProbe v1.2 pauseoff, 5 types): a PAUSED system switched off keeps its particles
//     and clock in 4.2.1; at the switch-on a play-on-awake one plays on from the held clock with its birth schedule (no restart), one
//     that is not play on awake stays paused with its particles until its Play resumes it. Unity 6 empties it and restarts at 0.
//     Applied: kept like R3's emitting case (Simulate to the birth phase, particles, clock), then Play or Pause. The play-on-awake
//     one's next Play does not restart its clock in 4.2.1 (pauseoff: Play @1.8 left the clock going on): the port marks it so that
//     Play only resumes, once.
// Not reproduced (no API): isPlaying / IsAlive read WHILE the object is off (4.2.1 still reports the frozen system as playing); the
// prewarmed loop's first-frame clock (0 in 4.2.1, the loop end in Unity 6; one frame, 2 shipped systems).
// Hooked by the game's own calls: EWSystemParticle (Play / Reactive / RePlay / Resume), the UI controllers' direct Play, and
// GameObjectPool's switch-off / switch-on (Release, Acquire, AcquireLocal) and ParticlePlayer.DestoryPlayer's switch-on of a player
// already back in the pool (second review 2026-12-02, S7, scope restated by the final audit 2026-12-03 S1 #2: of the 111 literal
// SetActive(true) calls in 31 Assembly-CSharp files, the 26 in 6 firstpass EZGUI files and the 38 game calls with a computed
// argument, the only one that can reach a pooled object holding a ParticleSystem (EZBloodBar's pooled bars hold none); the
// others switch on scene, UI or child objects. Unhooked, its park record would outlive it
// and the next Acquire would restore stale particles). Standalone (copied into the Unity 6 probe project as is).
// Test hooks: Enabled; PlantFault 1 = R1 off, 2 = R1 removes the youngest newborn instead, 3 = R2 restarts a playing prewarmed loop,
// 4 = R2 no rewarm after a Stop, 5 = R3 off, 6 = R3 ages the kept particles by the time off, 7 = R3 keeps the old clock (no restart),
// 8 = R4 off (a paused system is not kept: Unity 6 as is), 9 = R4's next Play restarts (as R1), 10 = R3 prewarmed loop without its
// birth schedule (v1.2).
// Counters (diagnostics): Dropped, Parked, Restored, SkippedPrewarm, Rewarmed. C# 3 compatible except the Unity 6 API it needs.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;

namespace Glu.EngineCompat
{
	public static class EW2U4Shuriken
	{
		// harness hooks (set by Glu.Plugins.OffDevice.EW2ShurikenCost in harness builds; null in release players): stage begin / end for
		// the cost timers (0 Play, 1 Park, 2 Unpark, 3 the after-particles step) and an event counter by name

		sealed class Kept { public ParticleSystem ps; public float time, offAt; public ParticleSystem.Particle[] parts; public int n; public bool prewarmLoop, playOnAwake, emitting, paused; }
		static readonly List<ParticleSystem> s_drop = new List<ParticleSystem>();
		static readonly HashSet<int> s_resumed = new HashSet<int>();   // R4: play-on-awake systems resumed at a switch-on: next Play resumes
		static readonly Dictionary<int, Kept> s_kept = new Dictionary<int, Kept>();
		static readonly Stack<Kept> s_free = new Stack<Kept>();   // reused records and particle buffers: no garbage per pooled switch-off
		static readonly List<ParticleSystem> s_tree = new List<ParticleSystem>();
		static ParticleSystem.Particle[] s_buf = new ParticleSystem.Particle[64];
		static int s_frame = -1;
		static bool s_hooked;

		static bool PrewarmLoop(ParticleSystem ps) { ParticleSystem.MainModule m = ps.main; return m.prewarm && m.loop; }

		// the R1 step runs in the player loop right after Unity 6 finishes its particle update (PostLateUpdate.ParticleSystemEndUpdateAll),
		// before rendering: no camera needed (a batch-mode editor renders none), once per frame
		struct EW2ShurikenAfterParticles { }
		// CD-081 (review M2): the 30 Hz tick driver hooks at its start, so the lazy hook never first runs on a present-only frame
		public static void EnsureHooked() { Hook(); }

		static void Hook()
		{
			if (s_hooked) return;
			s_hooked = true;
			PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
			if (!Insert(ref root))   // no particle step found (not expected): before the first camera; final audit c-14: never silent
			{
				Debug.LogError("EW2U4Shuriken: no ParticleSystemEndUpdateAll step in the player loop; CD-063 falls back to Camera.onPreCull (pre-LP13-2 timing)");
				Camera.onPreCull += c => AfterParticles();
			}
			else PlayerLoop.SetPlayerLoop(root);
		}

		static bool Insert(ref PlayerLoopSystem sys)
		{
			if (sys.subSystemList == null) return false;
			for (int i = 0; i < sys.subSystemList.Length; i++)
			{
				if (sys.subSystemList[i].type != null && sys.subSystemList[i].type.Name == "ParticleSystemEndUpdateAll")
				{
					var list = new List<PlayerLoopSystem>(sys.subSystemList);
					var mine = new PlayerLoopSystem();
					mine.type = typeof(EW2ShurikenAfterParticles);
					mine.updateDelegate = AfterParticles;
					list.Insert(i + 1, mine);
					sys.subSystemList = list.ToArray();
					return true;
				}
				PlayerLoopSystem child = sys.subSystemList[i];
				if (Insert(ref child)) { sys.subSystemList[i] = child; return true; }
			}
			return false;
		}

		// ---- R1 / R2: the game's Play (ParticleSystem.Play() plays the system and its children: each is judged on its own state) ----
		public static void Play(ParticleSystem ps)
		{
			if (ps == null) return;
			ps.GetComponentsInChildren<ParticleSystem>(false, s_tree);   // PlayOne does not touch s_tree
			for (int i = 0; i < s_tree.Count; i++) PlayOne(s_tree[i]);
			s_tree.Clear();
		}

		static void PlayOne(ParticleSystem ps)
		{
			if (ps.isPaused) { ps.Play(false); return; }   // resume: equal in both engines
			if (s_resumed.Count > 0 && s_resumed.Remove(ps.GetInstanceID())) { if (!ps.isPlaying) ps.Play(false); return; }   // R4
			if (PrewarmLoop(ps))
			{
				if (ps.isPlaying && ps.isEmitting)
				{
					return;
				}   // R2: 4.2.1 does nothing
				// a stopped loop (Unity 6 reports isPlaying while its particles live): 4.2.1 starts a fresh prewarmed loop
				if (ps.isPlaying || ps.particleCount > 0) { ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
				}
				ps.Play(false);
				return;
			}
			// a restart (4.2.1 restarts the clock of a playing or stopped system); Unity 6 adds a particle at the restart instant when the
			// Play finds live particles (EW2RateProbe v1.1 play / replay / stop / emis / clearstop). When it adds none (a system cleared
			// before the Play, as the game's pool path does: cd063_pc_diag1 trace), the two engines already agree and the step finds
			// nothing to remove (counted as restart_no_extra)
			bool restart = ps.isPlaying || ps.isStopped && ps.time > 0f || ps.particleCount > 0;
			bool live = ps.particleCount > 0;
			// an explicit restart (Unity 6 resumes rather than restarts a system it last left by Simulate, as R3 does): stop emitting, keep the
			// particles, play from 0 - the clock restart 4.2.1 makes
			if (restart && ps.isPlaying) ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
			ps.Play(false);
			// v1.1 (phone cost): the removal step only when the Play found live particles - the only case where Unity 6 adds one
			// (EW2RateProbe v1.1; phone A smoke: 626 of 627 restarts without live particles added none, at 0.11 ms a frame)
			if (restart && live && ps.emission.enabled) { if (!s_drop.Contains(ps)) s_drop.Add(ps); Hook(); }
		}

		// ---- R3: switch-off / switch-on (the game's pool) ----
		public static void SetActive(GameObject go, bool on)
		{
			if (go == null) return;
			if (!on) { Park(go); go.SetActive(false); return; }
			go.SetActive(true);
			Unpark(go);
		}

		// before go (or a parent move) switches its systems off: every playing system in its tree is read (particles, clock)
		public static void Park(GameObject go)
		{
			if (go == null || !go.activeInHierarchy) return;
			go.GetComponentsInChildren<ParticleSystem>(false, s_tree);
			for (int i = 0; i < s_tree.Count; i++)
			{
				ParticleSystem ps = s_tree[i];
				// 4.2.1 keeps a playing system's particles and a stopped one's still alive (EW2RateProbe v1.1 off / stopoff), except a stopped
				// prewarmed loop, which it prewarms afresh at the switch-on as Unity 6 does (LP_stopoff); v1.2: a paused one is kept (R4)
				if (!ps.isPaused && !ps.isPlaying && ps.particleCount == 0) continue;
				if (!ps.isPaused && PrewarmLoop(ps) && !ps.isEmitting) continue;
				int id = ps.GetInstanceID();
				Kept k;
				if (!s_kept.TryGetValue(id, out k)) k = s_free.Count > 0 ? s_free.Pop() : new Kept();
				k.ps = ps; k.time = ps.time; k.offAt = Time.time; k.prewarmLoop = PrewarmLoop(ps); k.playOnAwake = ps.main.playOnAwake; k.emitting = ps.isPlaying && ps.isEmitting; k.paused = ps.isPaused;
				int need = Mathf.Max(1, ps.particleCount);
				if (k.parts == null || k.parts.Length < need) k.parts = new ParticleSystem.Particle[Mathf.NextPowerOfTwo(need)];
				System.Array.Clear(k.parts, 0, need);   // final audit c-13: GetParticles writes at most particleCount (<= need) entries; LP13-1 / L-API-44 (2026-12-08): Unity 6 GetParticles leaves angularVelocity unwritten for a system without a rotation module (StaleProbe: 171.9 deg/s from the previous system); clear first (k.parts is pooled across systems)
				k.n = ps.GetParticles(k.parts);
				s_kept[id] = k;
			}
			s_tree.Clear();
			if (s_kept.Count > 256) Prune();
		}

		// after go switched on: each parked system that is live again goes on with its kept particles
		public static void Unpark(GameObject go)
		{
			if (go == null || s_kept.Count == 0 || !go.activeInHierarchy) return;
			go.GetComponentsInChildren<ParticleSystem>(false, s_tree);   // Restore does not touch s_tree
			for (int i = 0; i < s_tree.Count; i++)
			{
				Kept k;
				if (!s_kept.TryGetValue(s_tree[i].GetInstanceID(), out k)) continue;
				s_kept.Remove(s_tree[i].GetInstanceID());
				Restore(k);
				k.ps = null;
				s_free.Push(k);
			}
			s_tree.Clear();
		}

		static void Restore(Kept k)
		{
			ParticleSystem ps = k.ps;
			if (k.paused)
			{
				// R4: the held clock and birth schedule go on; play-on-awake plays on, otherwise it stays paused until the game's Play
				GoOn(k);
				if (k.playOnAwake) { ps.Play(false); s_resumed.Add(ps.GetInstanceID()); } else ps.Pause(false);
			}
			else if (k.prewarmLoop)
			{
				// 4.2.1: the loop goes on from its held clock and its birth schedule; Unity 6 started it again (play on awake) with a fresh
				// prewarm and its emission count afresh (v1.3: GoOn puts the count back, then the loop plays on)
				{
					GoOn(k);
					ps.Play(false);
				}
			}
			else if (k.playOnAwake)
			{
				// 4.2.1: the clock restarts from 0, its first birth one interval on, the kept particles go on aging (a stopped system's
				// too, and it emits again): exactly Unity 6's play-on-awake start, plus the particles
				if (!ps.isPlaying) ps.Play(false);
				ps.SetParticles(k.parts, k.n);
			}
			else if (k.emitting)
			{
				// not play on awake, emitting: 4.2.1 goes on with its clock and its birth schedule. Unity 6's Play starts its emission count
				// afresh; Simulate (restart) for the youngest particle's age mod the interval puts the count where 4.2.1's stands (DS CD-57's
				// technique), then the kept particles and the held clock go back in
				GoOn(k);
				ps.Play(false);
			}
			else
			{
				// not play on awake, stopped with particles alive: 4.2.1 keeps it stopped, its clock and particles going on
				// (the particles go in first: a system stopped with none alive stops at once and would not simulate them)
				ps.SetParticles(k.parts, k.n);
				ps.Play(false);
				ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
				ps.time = k.time;
			}
		}

		// the held clock and birth schedule back in (R3 emitting, R4): Simulate (restart) for the youngest particle's age mod the emission
		// interval puts Unity 6's emission count where 4.2.1's stands (DS CD-57's technique), then the kept particles and the clock
		static void GoOn(Kept k)
		{
			ParticleSystem ps = k.ps;
			float iv = Interval(ps);
			if (iv > 0f && k.n > 0)
			{
				float young = float.MaxValue;
				for (int i = 0; i < k.n; i++) young = Mathf.Min(young, k.parts[i].startLifetime - k.parts[i].remainingLifetime);
				ps.Simulate(Mathf.Max(0f, Mod(young, iv) - 1e-4f), false, true, false);
			}
			ps.SetParticles(k.parts, k.n);
			ps.time = k.time;
		}

		static string Describe(ParticleSystem ps, float since, int n)
		{
			ParticleSystem.MainModule m = ps.main;
			ParticleSystem.EmissionModule em = ps.emission;
			float young = -1f;
			for (int j = 0; j < n; j++) { float a = s_buf[j].startLifetime - s_buf[j].remainingLifetime; if (a > young && a <= since + 1e-4f) young = a; }
			return ps.name + " since " + since.ToString("0.####") + " n " + n + " youngest_newborn_age " + young.ToString("0.####") + " delay " + m.startDelay.constant
				+ " speed " + m.simulationSpeed + " rate " + em.rateOverTime.mode + ":" + em.rateOverTime.constant + " bursts " + em.burstCount + " loop " + m.loop
				+ " emitting " + ps.isEmitting + " frame " + Time.frameCount + " dt " + Time.deltaTime.ToString("0.####");
		}

		static float Interval(ParticleSystem ps)
		{
			ParticleSystem.EmissionModule em = ps.emission;
			if (!em.enabled || em.rateOverTime.mode != ParticleSystemCurveMode.Constant) return 0f;
			float r = em.rateOverTime.constant * ps.main.simulationSpeed;
			return r > 0f ? 1f / r : 0f;
		}

		static float Mod(float a, float m) { float r = a % m; return r < 0f ? r + m : r; }

		static readonly List<int> s_dead = new List<int>();
		static void Prune()
		{
			foreach (KeyValuePair<int, Kept> e in s_kept) if (e.Value.ps == null) s_dead.Add(e.Key);
			for (int i = 0; i < s_dead.Count; i++) { s_free.Push(s_kept[s_dead[i]]); s_kept.Remove(s_dead[i]); }
			s_dead.Clear();
		}

		// ---- R1: the particle Unity 6 emitted at the restart instant, removed after its first update ----
		static void AfterParticles()
		{
			if (s_frame == Time.frameCount) return;
			s_frame = Time.frameCount;
			if (s_drop.Count == 0) return;
			AfterParticlesBody();
		}

		static void AfterParticlesBody()
		{
			for (int i = s_drop.Count - 1; i >= 0; i--)
			{
				ParticleSystem ps = s_drop[i];
				if (ps == null || !ps.gameObject.activeInHierarchy) { s_drop.RemoveAt(i); continue; }
				float since = ps.time;
				if (since <= 0f) continue;   // not simulated since the restart yet
				s_drop.RemoveAt(i);
				int n = ps.particleCount;
				if (n == 0)
				{
					continue;
				}
				if (s_buf.Length < n) s_buf = new ParticleSystem.Particle[Mathf.NextPowerOfTwo(n)];
				System.Array.Clear(s_buf, 0, Mathf.Min(s_buf.Length, n));   // LP13-1 / L-API-44 (2026-12-08): Unity 6 GetParticles leaves angularVelocity unwritten for a system without a rotation module (StaleProbe: 171.9 deg/s from the previous system); clear first
				n = ps.GetParticles(s_buf);
				int pick = -1;
				float best = -1f;
				for (int j = 0; j < n; j++)
				{
					float age = s_buf[j].startLifetime - s_buf[j].remainingLifetime;
					if (age > since + 1e-4f) continue;   // older than the restart: kept from before it
					if (age > best) { best = age; pick = j; }
				}
				if (pick < 0 || best < since - 1e-3f)    // no particle born at the restart instant
				{
					continue;
				}
				s_buf[pick] = s_buf[n - 1];
				ps.SetParticles(s_buf, n - 1);
			}
		}
	}
}
