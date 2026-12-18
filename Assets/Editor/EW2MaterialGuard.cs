// EW2MaterialGuard v1.1 (2026-12-17: Assets/Material and Assets/Resources too: the warnings check's Editor Play to the home screen
// re-saved HomeUI.mat / HomeUI2.mat (Assets/Material, used by bundle prefabs) in Unity 6 form, Reports/WARN_CHECK_20261217; v1 2026-11-17,
// review R3a-1), EDITOR ONLY: shipped game code writes material ASSETS at run time (e.g.
// EW2.UVAnimation.Update / OnDestroy -> Reset writes mainTextureOffset / mainTextureScale of its `material` field, which is the
// bundle's material asset). On a device that material is a loaded bundle copy, so the writes live in memory only. In the editor
// the field points at the project asset: the writes persist after play mode and the next AssetDatabase.SaveAssets (the build does
// one) puts them on disk. That is how btn_fluid_effect.mat got tiling (0,0) committed (b43738f7).
// This guard keeps the editor faithful to the device: when play mode ends, every material asset under Assets/Bundles, Assets/Material
// or Assets/Resources (every folder holding a material; on a device each is a loaded copy) that play mode
// changed in memory is reloaded from disk (the play-mode changes are discarded, as a device would discard them at exit).
// The game's behaviour DURING play is untouched (the writes still happen, as on the device).
// The development project checks it with a batch self-test (plant a change, revert, compare); the public release has the guard only.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class EW2MaterialGuard
{
	static readonly string[] Roots = { "Assets/Bundles", "Assets/Material", "Assets/Resources" };
	static readonly Dictionary<string, string> s_Before = new Dictionary<string, string>();

	static EW2MaterialGuard()
	{
		EditorApplication.playModeStateChanged += OnState;
	}

	static void OnState(PlayModeStateChange s)
	{
		if (s == PlayModeStateChange.ExitingEditMode) Snapshot();
		else if (s == PlayModeStateChange.EnteredEditMode) Revert("play mode ended");
	}

	// the material assets' on-disk text when play mode starts
	static void Snapshot()
	{
		s_Before.Clear();
		foreach (string guid in AssetDatabase.FindAssets("t:Material", Roots))
		{
			string p = AssetDatabase.GUIDToAssetPath(guid);
			if (p.EndsWith(".mat")) s_Before[p] = File.ReadAllText(p);
		}
	}

	// reload every bundle material whose in-memory state is dirty (or whose file changed since the snapshot) from disk
	public static int Revert(string why)
	{
		int n = 0;
		foreach (string guid in AssetDatabase.FindAssets("t:Material", Roots))
		{
			string p = AssetDatabase.GUIDToAssetPath(guid);
			if (!p.EndsWith(".mat")) continue;
			Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
			string before;
			bool fileChanged = s_Before.TryGetValue(p, out before) && File.ReadAllText(p) != before;
			if (fileChanged) File.WriteAllText(p, before);
			if (m != null && (EditorUtility.IsDirty(m) || fileChanged))
			{
				Resources.UnloadAsset(m);
				AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
				n++;
			}
		}
		if (n > 0) Debug.Log("EW2MaterialGuard: " + why + ": " + n + " bundle material(s) reloaded from disk (run-time writes discarded)");
		return n;
	}

}
