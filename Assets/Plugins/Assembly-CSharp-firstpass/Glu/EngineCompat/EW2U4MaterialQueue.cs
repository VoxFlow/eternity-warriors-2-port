// EW2U4MaterialQueue v1.0 (CD-069, 2026-12-03; triage sweep lead A1, Reports/Review/visual_regression/README.md). SOURCE_FAITHFUL:
// Unity 4.2.1's render-queue rule for the shader setter and Material.CopyPropertiesFromMaterial.
// MEASURED in both engines with one probe source (Inventory/probes/copyprops_twoengine, EW2CopyPropsProbe v1.1, out/u421.txt and
// out/u6_v11.txt): in 4.2.1f4 a material keeps its own queue override through `m.shader = s` and through
// `m.CopyPropertiesFromMaterial(src)` (a custom 2000 stays 2000 whatever the new shader's queue; a source's custom 2450 is not copied).
// In 6000.3.8f1 the shader setter drops the override (2000 -> the shader's 3000, even for the same shader) and the copy takes the
// source's queue (default -> 2450; custom 2000 -> the source's default 3000).
// The game swaps every actor material through MaterialConstructor.UpdateMaterial (shader set, then copy) after giving equipment a
// custom queue 2000 (ActionController.SetRenderQueue, PlayerSimple); MaterialManager.RegisterMaterial does the same for the shadow
// material. So in Unity 6 every swap put equipment back on its shader's queue (dead fade, Armor_Transparent: 3000) where 4.2.1
// kept 2000, and moved those renderers in and out of CD-043's ranked transparent set.
// Rule: read Material.rawRenderQueue (-1 = no override) before the call and write it back after it; the probe's fix_ cases give the
// 4.2.1 numbers in all 9 cases.
// KB search: kb.py search CopyPropertiesFromMaterial renderQueue shader setter custom queue --engine unity -> none (control:
//   WaitForSeconds deterministic --row -> L-API-21 hit).
// Harness / Editor / development builds: `-ew2matQueue off` turns the rule off (planted fault: the Unity 6 behaviour); counters
// Calls and Kept (calls where the engine changed the queue and the rule wrote it back) for EW2Pilot.
// CARD-EXEMPT: an engine-compat shim shipped in the game (CD-069), not a tool that produces a quoted number; verified by the probe above.
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2U4MaterialQueue
	{

		// m.shader = s, keeping m's own queue override as 4.2.1 does
		public static void SetShader(Material m, Shader s)
		{
			int raw = m.rawRenderQueue;
			m.shader = s;
			Restore(m, raw);
		}

		// m.CopyPropertiesFromMaterial(src), keeping m's own queue override as 4.2.1 does
		public static void CopyProperties(Material m, Material src)
		{
			int raw = m.rawRenderQueue;
			m.CopyPropertiesFromMaterial(src);
			Restore(m, raw);
		}

		static void Restore(Material m, int raw)
		{
			if (m.rawRenderQueue != raw) m.renderQueue = raw;
		}
	}
}
