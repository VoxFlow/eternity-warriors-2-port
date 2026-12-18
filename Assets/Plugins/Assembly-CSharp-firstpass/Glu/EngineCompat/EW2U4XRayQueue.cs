// EW2U4XRayQueue v1.1 (v1.1: cost counters for UG4 / U4 in harness builds: calls, total and worst call in microseconds, worst
// frame (sum of one frame's calls), first call separately (JIT); the x-ray test is cached per shader (shader.name allocates a string per
// call); v1.0 CD-079, 2026-12-08; design Reports/KBcensus_20261206/LP14_4_XRAY_FIX_DESIGN.md Revision 1, challenged by a
// fresh-context agent). ENGINE_SEMANTIC run-time adapter: Unity 4.2.1's opaque draw order for the x-ray actor materials.
// 4.2.1 (IDA of the shipped libunity, opaque comparator 0x12DE58, Reports/LSYS56/ida_421_sort.md row 1f) sorts a queue's draws by
// first-pass flag, then lightmap index (lower first), static batch, shader and material instance id, and only then distance. An x-ray
// material (ew2/XRay/*: pass 0 = glow, ZTest Greater; then the body) at queue 2000 therefore has its glow drawn after every lightmapped
// queue-2000 draw (the glow shows through level geometry) and its body after every first pass (over a ZWrite-Off decal it is behind).
// Unity 6 draws an object's passes together, mostly by distance: the glow is lost behind level meshes whose bounds centre is farther
// (in game: EW2XRayOccWatch v1.5, dungeon 5 whole-map mesh). MEASURED in both engines by Inventory/probes/xray_order421 v1.4-v1.6.
// Rule: while a material's shader name starts with "ew2/XRay/" and its effective queue is 2000, it is drawn at 2002 (after every
// queue-2000 draw and the CD-078 decals at 2001, before the AlphaTest cutouts at 2450). The 4.2.1 raw queue (rawRenderQueue: -1 or a
// custom value, e.g. ActionController.SetRenderQueue's 2000 on equipment) is remembered and written back when the material leaves
// the x-ray set; a write by game code after the lift is the new 4.2.1 value and is kept (design review finding 1).
// Call sites (shipped code, one line each, marked CD-079): MaterialConstructor.UpdateMaterial (Release first, Apply last) and
// ActionController.SetRenderQueue (Forget then Apply after each write).
// Harness / Editor / development builds: `-ew2xrq off` (the Unity 6 behaviour); faults `-ew2xrqfault noRelease` (lifted materials keep
// 2002 after leaving the x-ray set) and `staleRelease` (Release writes the old value back even after a game write: Revision 0's bug);
// counters Lifted, Released, Kept, Untracked2002 and Lifted per shader for EW2Pilot.
// KB search: kb.py search renderQueue material shader swap xray queue adapter opaque order --engine unity -> EW2's own note only
//   (control: WaitForSeconds deterministic --row -> L-API-21 hit).
// CARD-EXEMPT: an engine-compat shim shipped in the game (CD-079), not a tool that produces a quoted number; verified by the probe above
// and the in-game census (COMPAT_DEBT CD-079).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Glu.EngineCompat
{
	public static class EW2U4XRayQueue
	{
		public const int Shipped = 2000, Slot = 2002;
		static readonly Dictionary<Material, int> s_Raw421 = new Dictionary<Material, int>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		static void Init() { SceneManager.sceneLoaded += (s, m) => Prune(); }

		static void Prune()
		{
			List<Material> dead = null;
			foreach (Material k in s_Raw421.Keys) if (k == null) (dead ?? (dead = new List<Material>())).Add(k);
			if (dead != null) foreach (Material k in dead) s_Raw421.Remove(k);
		}

		static readonly Dictionary<Shader, bool> s_IsXRay = new Dictionary<Shader, bool>();
		static bool IsXRay(Material m)
		{
			if (m == null) return false;
			Shader s = m.shader; if (s == null) return false;
			bool x; if (!s_IsXRay.TryGetValue(s, out x)) { x = s.name.StartsWith("ew2/XRay/", System.StringComparison.Ordinal); s_IsXRay[s] = x; }
			return x;
		}

		// The queue 4.2.1 would give this material (its own raw override, or -1): the remembered value while lifted, else the live one.
		public static int Raw421(Material m)
		{
			int r;
			if (m != null && s_Raw421.TryGetValue(m, out r)) return r;
			return m != null ? m.rawRenderQueue : -1;
		}

		// The effective queue 4.2.1 would use (Raw421, or the shader's queue when there is no override).
		public static int Queue421(Material m)
		{
			if (m == null) return -1;
			int r = Raw421(m);
			return r >= 0 ? r : (m.shader != null ? m.shader.renderQueue : m.renderQueue);
		}

		public static bool IsLifted(Material m) { return m != null && s_Raw421.ContainsKey(m); }

		// Before a shader swap: put the 4.2.1 value back, unless something else wrote the queue since the lift.
		public static void Release(Material m)
		{
			ReleaseCore(m);
		}
		static void ReleaseCore(Material m)
		{
			if (m == null) return;
			int raw;
			if (!s_Raw421.TryGetValue(m, out raw)) return;
			s_Raw421.Remove(m);
			if (m.rawRenderQueue == Slot)
			{
				m.renderQueue = raw;
			}
		}

		// After a game write to the queue: that value is the new 4.2.1 value.
		public static void Forget(Material m)
		{
			ForgetCore(m);
		}
		static void ForgetCore(Material m)
		{
			if (m == null) return;
			s_Raw421.Remove(m);
		}

		// After a shader swap or a game write: lift an x-ray material at effective 2000 to the slot.
		public static void Apply(Material m)
		{
			ApplyCore(m);
		}
		static void ApplyCore(Material m)
		{
			if (m == null) return;
			if (s_Raw421.ContainsKey(m)) return;   // still lifted (fault noRelease, or a swap between two x-ray shaders kept by Release)
			if (m.rawRenderQueue == Slot)
			{
				return;
			}
			if (m.renderQueue != Shipped || !IsXRay(m)) return;
			s_Raw421[m] = m.rawRenderQueue;
			m.renderQueue = Slot;
		}
	}
}
