// EW2 bundle layout (ACTIVE, v1): the editable source of truth for how the project's assets pack into the shipped bundles.
// One entry per shipped bundle (database order): its name, shipped filename, scene names and, per shipped asset id, the asset
// that id resolves to (AppManager.AssetIdResolver -> bundle.LoadAsset(id, type)). Seeded from the shipped
// Resources/AssetBundlesDatabase plus the proven id map (Reports/P4/ids/STEP2_ID_MAP.md) by EW2BundleLayoutTool.Generate.
// Edit it in the Inspector to mod the layout; Inventory/tools/p3_layout_validate.py checks it (the bundle build, plan step 6,
// will refuse an invalid layout).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EW2.Editor
{
	public class BundleLayout : ScriptableObject
	{
		[Serializable]
		public class Entry
		{
			public string id;
			public UnityEngine.Object asset;
		}

		[Serializable]
		public class Bundle
		{
			public string name;
			public string filename;
			public string[] sceneNames = new string[0];
			public List<UnityEngine.Object> scenes = new List<UnityEngine.Object>();
			public List<Entry> entries = new List<Entry>();
		}

		public List<Bundle> bundles = new List<Bundle>();
	}
}
