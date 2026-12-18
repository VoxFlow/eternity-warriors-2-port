// CD-010 (COMPAT_DEBT.md), SOURCE_FAITHFUL: Unity 4's AssetBundle.mainAsset for bundles built by Unity 6 (P4c, B27).
// Unity 4 bundles carried a main asset (BuildPipeline.BuildAssetBundle(mainAsset, ...)); Unity 5+ bundles have none
// (m_MainAsset pathID 0) and the Unity 6 build cannot set one, so the obsolete mainAsset returns null. The game reads it at 4
// sites (StoreDataManager 139/166, AppManager 781/1058); each now calls MainAsset(bundle), which loads the shipped bundle's
// main asset by its container name. Names from the shipped bundles (Reports/P4c/p4c_plan.md §2-3, read with UnityPy).
using System.Collections.Generic;
using UnityEngine;

public static class EW2BundleCompat
{
	// shipped bundle file name -> container name of its main asset
	static readonly Dictionary<string, string> s_MainAssetName = new Dictionary<string, string>
	{
		{ "056a68f_431", "storedataconfig" },
		{ "index", "assetbundlesdatabase" }
	};

	public static Object MainAsset(AssetBundle bundle)
	{
#pragma warning disable 618
		Object main = bundle.mainAsset;
#pragma warning restore 618
		if (main != null)
		{
			return main;
		}
		string name;
		return s_MainAssetName.TryGetValue(bundle.name, out name) ? bundle.LoadAsset(name) : null;
	}
}
