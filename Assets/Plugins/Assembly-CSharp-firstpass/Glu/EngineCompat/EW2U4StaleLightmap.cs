// EW2 CD-034 (2026-11-10, stale-lightmap rule; Reports/P27/CLOSURE_20261110.md): Unity 4.2.1's per-object lightmap setup (shipped
// libunity sub_142890) binds unity_Lightmap / unity_LightmapST only for a renderer whose lightmap index is valid; a renderer without a
// lightmap keeps what the previous lit renderer bound, and 4.2.1 draws every lit renderer of a queue before the unlit ones. Shaders that
// sample unity_Lightmap without a LIGHTMAP_ON gate therefore show the last lit renderer's lightmap there. Unity 6 gives such a renderer
// nothing, or whatever the previous draw of the same pass left (black when it draws first: EW2LightmapProbe "alone", 0 / 0 / 0).
// EW2's ungated shaders (census p27_lightmap_ungated_census.py): ew2/unlit static(solid) (terrain_unlit) and ew2/light static(solid)
// (terrain_1light). Port (design from the Dragon Slayer port, its CD-47 v2): after each scene load (one frame later, after Start, so
// OctMap's tile materials are assigned) collect the (lightmap, ST) pairs of the active lit renderers; if they all agree, the borrowed
// state is independent of draw order and is given to every unlit renderer using those shaders through its MaterialPropertyBlock (the
// renderer stays unlit, so Unity's pass choice is unchanged; the block survives OctMap's material swaps). If they disagree: AMBIGUOUS,
// logged, nothing applied. Off: -ew2staleLm off (harness A/B).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Glu.EngineCompat
{
	public sealed class EW2U4StaleLightmap : MonoBehaviour
	{
		static readonly HashSet<string> Ungated = new HashSet<string> { "ew2/unlit static(solid)", "ew2/light static(solid)" };
		static readonly int LightmapId = Shader.PropertyToID("unity_Lightmap"), StId = Shader.PropertyToID("unity_LightmapST");

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Boot()
		{
			GameObject g = new GameObject("EW2U4StaleLightmap");
			g.hideFlags = HideFlags.HideAndDontSave;
			Object.DontDestroyOnLoad(g);
			g.AddComponent<EW2U4StaleLightmap>();
		}

		void OnEnable() { SceneManager.sceneLoaded += OnLoaded; }
		void OnDisable() { SceneManager.sceneLoaded -= OnLoaded; }
		void OnLoaded(Scene s, LoadSceneMode m) { StartCoroutine(ApplyNextFrame(s.name)); }

		IEnumerator ApplyNextFrame(string scene)
		{
			yield return null;
			Apply(scene);
		}

		static void Apply(string scene)
		{
			LightmapData[] maps = LightmapSettings.lightmaps;
			Renderer[] all = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			List<Renderer> cand = new List<Renderer>();
			int litIndex = -1; Vector4 litSt = Vector4.zero; int lit = 0; bool agree = true;
			foreach (Renderer r in all)
			{
				if (!r.enabled) continue;
				int i = r.lightmapIndex;
				if (i >= 0 && i < maps.Length && maps[i].lightmapColor != null)
				{
					if (lit == 0) { litIndex = i; litSt = r.lightmapScaleOffset; }
					else if (i != litIndex || r.lightmapScaleOffset != litSt) agree = false;
					lit++;
				}
				else if (UsesUngated(r)) cand.Add(r);
			}
			if (cand.Count == 0) return;
			if (lit == 0 || !agree)
			{
				return;
			}
			MaterialPropertyBlock b = new MaterialPropertyBlock();
			foreach (Renderer r in cand)
			{
				r.GetPropertyBlock(b);
				b.SetTexture(LightmapId, maps[litIndex].lightmapColor);
				b.SetVector(StId, litSt);
				r.SetPropertyBlock(b);
			}
		}

		static bool UsesUngated(Renderer r)
		{
			Material[] ms = r.sharedMaterials;
			for (int k = 0; k < ms.Length; k++) if (ms[k] != null && Ungated.Contains(ms[k].shader.name)) return true;
			return false;
		}
	}
}
