// CD-018 (COMPAT_DEBT.md, particles finding F2, Reports/Particles/particles_survey.md, user decision 2026-11-04), SOURCE_FAITHFUL:
// Unity 4's shared start random for Shuriken systems (topic 27 L-SYS-27). Unity 4 drew start lifetime, start size and start
// rotation, when they are in two-constants mode, from ONE random fraction t per particle (value = lerp(min, max, t)); Unity 6
// draws each independently. In EW2, 12 systems have at least two of the three in two-constants mode (the bubble_small family and
// others): in Unity 4.5 their long-lived particles are also the largest (corr(start lifetime, start size) 1.000), in Unity 6
// the two are unrelated (-0.36..0.08 on 7/7 measurable systems); the distributions themselves are equal.
// What it does: once per frame right after Unity 6's particle update (player loop, after PostLateUpdate.ParticleSystemEndUpdateAll and
// after CD-063's step there; LP13-2 2026-12-08: was Camera.onPreCull, which never fires when no camera renders, e.g. batch mode), every particle of such a system that has not been seen before gets
// its start size and start rotation re-derived from the fraction of its start lifetime (or, with a constant lifetime, of its
// start size), keeping the rotation it has turned since birth. Speed and angular velocity use other randoms in Unity 4 too.
//
// PROVENANCE (port, not a new derivation): copied 2026-11-04 from the KB reference shim (read-only)
//   <KB>/engines/unity/tools/reference_shims/U4Particles.cs (sha256 a926bb24a67a50b9..., KB commit 2df3069; Call of Mini: Squad
//   CD-019 v3, Unity 4.5.4f1 trace: 200 particles, |fraction - t| <= 0.00005).
//   EW2 changes: (1) only rule 1 (shared fraction). Rule 2 (burst back-dating) is left out: EW2's shipped data has 0 bursts
//   (pfx_census, 713 systems). Rule 3 (startLifetime get/set) is left out: the shipped IL has no startLifetime call site. Rule 4
//   (cullingMode = AlwaysSimulate at runtime) is left out: F1 writes it into the data (EW2PfxResave, Reports/Particles/f1).
//   (2) The frame scan skips systems without a shared fraction after their first check (cached per instance id); state of
//   destroyed systems is dropped when the scan no longer finds them. (3) name EW2U4Particles.
// Verification: Inventory/probes/pfx_twoengine (Unity 4.5.4f1 player vs Unity 6 player of the shipped systems, still pass):
//   Reports/Particles/f2/.
// Toggle: EW2U4Particles.Enabled (diagnostic A/B only).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;

public static class EW2U4Particles
{

	sealed class State
	{
		public bool shared;
		public int lastFrame;
		// audit 2026-12-17: created only for a system that shares its random value (Prepare); Apply runs for those only
		public HashSet<uint> seen;
		public HashSet<uint> next;
	}

	static readonly Dictionary<int, State> s_states = new Dictionary<int, State>();

	static readonly List<int> s_drop = new List<int>();

	static ParticleSystem.Particle[] s_buf = new ParticleSystem.Particle[256];

	static int s_frame = -1;

	struct EW2U4ParticlesAfterParticles { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	static void Install()
	{
		PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
		if (Insert(ref root)) { PlayerLoop.SetPlayerLoop(root); return; }
		Debug.LogError("EW2U4Particles: no ParticleSystemEndUpdateAll step in the player loop; CD-018 falls back to Camera.onPreCull (pre-LP13-2 timing, never in batch mode)");   // final audit c-14: never silent
		Camera.onPreCull -= OnPreCull;   // no particle step found (not expected): before the first camera, as before
		Camera.onPreCull += OnPreCull;
	}

	static void Step() { OnPreCull(null); }

	// right after ParticleSystemEndUpdateAll, and after CD-063's EW2ShurikenAfterParticles when it is already there (CD-063 inserts
	// itself directly after ParticleSystemEndUpdateAll, so it runs first in either install order, as it did with onPreCull)
	static bool Insert(ref PlayerLoopSystem sys)
	{
		if (sys.subSystemList == null) return false;
		for (int i = 0; i < sys.subSystemList.Length; i++)
		{
			if (sys.subSystemList[i].type == typeof(EW2U4ParticlesAfterParticles)) return false;   // already installed
			if (sys.subSystemList[i].type != null && sys.subSystemList[i].type.Name == "ParticleSystemEndUpdateAll")
			{
				int at = i + 1;
				while (at < sys.subSystemList.Length && sys.subSystemList[at].type != null && sys.subSystemList[at].type.Name == "EW2ShurikenAfterParticles") at++;
				var list = new List<PlayerLoopSystem>(sys.subSystemList);
				var mine = new PlayerLoopSystem();
				mine.type = typeof(EW2U4ParticlesAfterParticles);
				mine.updateDelegate = Step;
				list.Insert(at, mine);
				sys.subSystemList = list.ToArray();
				return true;
			}
			PlayerLoopSystem child = sys.subSystemList[i];
			if (Insert(ref child)) { sys.subSystemList[i] = child; return true; }
		}
		return false;
	}

	static void OnPreCull(Camera cam)
	{
		if (s_frame == Time.frameCount)
		{
			return;
		}
		s_frame = Time.frameCount;
		foreach (ParticleSystem ps in Glu.EngineCompat.EW2U4ParticleCull.FrameSystems())   // second review S10: one scan per frame, shared
		{
			State s = Prepare(ps);
			s.lastFrame = s_frame;
			if (s.shared && ps.particleCount > 0)
			{
				Apply(ps, s);
			}
		}
		if (s_frame % 300 == 0)
		{
			s_drop.Clear();
			foreach (KeyValuePair<int, State> kv in s_states)
			{
				if (s_frame - kv.Value.lastFrame > 300)
				{
					s_drop.Add(kv.Key);
				}
			}
			foreach (int k in s_drop)
			{
				s_states.Remove(k);
			}
		}
	}

	static State Prepare(ParticleSystem ps)
	{
		State s;
		if (s_states.TryGetValue(ps.GetInstanceID(), out s))
		{
			return s;
		}
		s = new State();
		ParticleSystem.MainModule m = ps.main;
		int random = (m.startLifetime.mode == ParticleSystemCurveMode.TwoConstants ? 1 : 0)
			+ (!m.startSize3D && m.startSize.mode == ParticleSystemCurveMode.TwoConstants ? 1 : 0)
			+ (!m.startRotation3D && m.startRotation.mode == ParticleSystemCurveMode.TwoConstants ? 1 : 0);
		s.shared = random >= 2;
		if (s.shared) { s.seen = new HashSet<uint>(); s.next = new HashSet<uint>(); }
		s_states[ps.GetInstanceID()] = s;
		return s;
	}

	static void Apply(ParticleSystem ps, State s)
	{
		if (s_buf.Length < ps.particleCount)
		{
			s_buf = new ParticleSystem.Particle[Mathf.NextPowerOfTwo(ps.particleCount)];
		}
		System.Array.Clear(s_buf, 0, Mathf.Min(s_buf.Length, ps.particleCount));   // LP13-1 / L-API-44 (2026-12-08): Unity 6 GetParticles leaves angularVelocity unwritten for a system without a rotation module (StaleProbe: 171.9 deg/s from the previous system); clear first
		int n = ps.GetParticles(s_buf);
		ParticleSystem.MainModule main = ps.main;
		ParticleSystem.MinMaxCurve lifeC = main.startLifetime;
		ParticleSystem.MinMaxCurve sizeC = main.startSize;
		ParticleSystem.MinMaxCurve rotC = main.startRotation;
		bool lifeR = lifeC.mode == ParticleSystemCurveMode.TwoConstants;
		bool sizeR = !main.startSize3D && sizeC.mode == ParticleSystemCurveMode.TwoConstants;
		bool rotR = !main.startRotation3D && rotC.mode == ParticleSystemCurveMode.TwoConstants;
		bool changed = false;
		s.next.Clear();
		for (int i = 0; i < n; i++)
		{
			uint seed = s_buf[i].randomSeed;
			s.next.Add(seed);
			if (s.seen.Contains(seed))
			{
				continue;
			}
			float age = s_buf[i].startLifetime - s_buf[i].remainingLifetime;
			float t = lifeR ? Fraction(lifeC, s_buf[i].startLifetime) : Fraction(sizeC, s_buf[i].startSize);
			if (sizeR)
			{
				s_buf[i].startSize = Mathf.LerpUnclamped(sizeC.constantMin, sizeC.constantMax, t);
			}
			if (rotR)
			{
				// replace the start rotation, keeping what the particle has turned since it was born
				s_buf[i].rotation = Mathf.LerpUnclamped(rotC.constantMin, rotC.constantMax, t) * Mathf.Rad2Deg + s_buf[i].angularVelocity * age;
			}
			changed = true;
		}
		HashSet<uint> swap = s.seen;
		s.seen = s.next;
		s.next = swap;
		if (changed)
		{
			ps.SetParticles(s_buf, n);
		}
	}

	static float Fraction(ParticleSystem.MinMaxCurve c, float v)
	{
		float range = c.constantMax - c.constantMin;
		return range == 0f ? 0f : (v - c.constantMin) / range;
	}
}
