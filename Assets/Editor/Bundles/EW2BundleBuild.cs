// EW2 bundle build (ACTIVE tool, v2 dependency stack, plan step 6): the 11 shipped asset bundles rebuilt in Unity 6 from BundleLayout
// (Assets/Bundles/BundleLayout.asset), under the shipped filenames, each asset addressable by its shipped id
// (AppManager.AssetIdResolver: bundle.LoadAsset(id, type)), scene bundles holding the database's scene names.
// Compression: LZMA (BuildAssetBundleOptions.None), as shipped (the shipped bundles are UnityWeb = LZMA); the Android player's bundles
// are built with EW2Build.InPlaceCompression since 2026-12-07 (CD-071: read in place from the APK, see Compression below).
// Database: for the player build only, each bundle's _hash = SHA-1 of the built file and _size = its length
// (WriteDatabase / RestoreDatabase, byte-exact restore). The shipped hash derivation is UNRESOLVED (not the SHA-1 of the
// shipped file, of its decompressed stream or of its data after the header: Reports/P6/hash_derivation.txt); the loader
// only derives the cache version from it (CachingUtils.GetVersionFromHash), so a content hash keeps "new content, new
// version". The database's own _id/_hash stay as shipped (the game's database identity).
// Validation first (refuses, builds nothing): every entry asset is a main asset; every scene file name equals its
// database scene name; per bundle the layout ids equal the database ids; no asset in two bundles.
// Run alone: Unity.exe -batchmode -quit -projectPath EW-2-Dev -executeMethod EW2.Editor.EW2BundleBuild.Run -ew2BundleOut <dir>
// (writes <dir>/bundle_build.txt as the handshake). EW2Build.Run uses Build/WriteDatabase/RestoreDatabase.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace EW2.Editor
{
	public static class EW2BundleBuild
	{
		public const string LayoutPath = "Assets/Bundles/BundleLayout.asset";
		public const string DatabasePath = "Assets/Resources/AssetBundlesDatabase.asset";

		public class Built
		{
			public string name;
			public string filename;
			public string path;
			public byte[] sha1;
			public int size;
		}

		static string Hex(byte[] b)
		{
			StringBuilder s = new StringBuilder();
			foreach (byte x in b) s.Append(x.ToString("x2"));
			return s.ToString();
		}

		// -> error list (empty = valid)
		public static List<string> Validate(BundleLayout layout, AssetBundlesDatabase db, out AssetBundleBuild[] builds)
		{
			List<string> errors = new List<string>();
			List<AssetBundleBuild> list = new List<AssetBundleBuild>();
			HashSet<string> seen = new HashSet<string>();
			foreach (BundleLayout.Bundle b in layout.bundles)
			{
				AssetBundlesDatabase.BundleData d = db.Bundles.FirstOrDefault(x => x.Name == b.name);
				if (d == null) { errors.Add(b.name + ": not in the database"); continue; }
				if (d.Filename != b.filename) errors.Add(b.name + ": filename " + b.filename + ", database " + d.Filename);
				AssetBundleBuild ab = new AssetBundleBuild { assetBundleName = b.filename };
				if (b.scenes.Count > 0)
				{
					if (b.entries.Count > 0) errors.Add(b.name + ": scenes and assets in one bundle");
					List<string> paths = new List<string>();
					for (int i = 0; i < b.scenes.Count; i++)
					{
						string p = AssetDatabase.GetAssetPath(b.scenes[i]);
						string want = i < b.sceneNames.Length ? b.sceneNames[i] : "?";
						if (!p.EndsWith(".unity")) errors.Add(b.name + ": scene " + i + " is not a scene (" + p + ")");
						else if (Path.GetFileNameWithoutExtension(p) != want) errors.Add(b.name + ": scene file " + p + " for scene name " + want);
						if (!seen.Add(p)) errors.Add(b.name + ": " + p + " in two bundles");
						paths.Add(p);
					}
					if (!b.sceneNames.SequenceEqual(d.SceneNames)) errors.Add(b.name + ": scene names differ from the database");
					ab.assetNames = paths.ToArray();
				}
				else
				{
					List<string> paths = new List<string>(), ids = new List<string>();
					foreach (BundleLayout.Entry e in b.entries)
					{
						string p = e.asset != null ? AssetDatabase.GetAssetPath(e.asset) : "";
						if (p.Length == 0) { errors.Add(b.name + ": id " + e.id + " has no asset"); continue; }
						if (!AssetDatabase.IsMainAsset(e.asset)) errors.Add(b.name + ": id " + e.id + " is not a main asset (" + p + ")");
						if (!seen.Add(p)) errors.Add(b.name + ": " + p + " in two bundles");
						paths.Add(p);
						ids.Add(e.id);
					}
					if (!new HashSet<string>(ids).SetEquals(d.AssetsIds)) errors.Add(b.name + ": ids differ from the database (" + ids.Count + " vs " + d.AssetsIds.Count + ")");
					ab.assetNames = paths.ToArray();
					ab.addressableNames = ids.ToArray();
				}
				list.Add(ab);
			}
			builds = list.ToArray();
			return errors;
		}

		// v2: Unity 4's dependency stack (BuildPipeline.PushAssetDependencies, one stack in database order; Dragon Slayer
		// found the same in its Glu build; checked for EW2 by the built-vs-shipped census, Inventory/tools/p6_bundle_verify.py):
		// each bundle also holds every dependency of its assets that no earlier bundle holds; later bundles reference those.
		// Unity 6 copies unassigned dependencies into every bundle (and every scene) that uses them (v1: scenes_others 89x
		// the shipped size), so each one is assigned explicitly to the first bundle in database order that needs it.
		// Scene bundles keep their own leftovers implicit (shipped: about one lightmap per scene). Dependencies get their
		// asset path as name (they are not in the shipped container; the game loads only by id).
		static bool Collectable(string p)
		{
			if (!p.StartsWith("Assets/")) return false;
			string ext = Path.GetExtension(p).ToLowerInvariant();
			return ext != ".cs" && ext != ".dll" && ext != ".js" && ext != ".unity" && !p.Contains("/Editor/");
		}

		public static AssetBundleBuild[] AddStackDependencies(AssetBundleBuild[] builds, StringBuilder report)
		{
			HashSet<string> held = new HashSet<string>();
			foreach (AssetBundleBuild b in builds)
				foreach (string p in b.assetNames)
					held.Add(p);
			AssetBundleBuild[] result = new AssetBundleBuild[builds.Length];
			for (int i = 0; i < builds.Length; i++)
			{
				AssetBundleBuild b = builds[i];
				bool scenes = b.assetNames.Length > 0 && b.assetNames[0].EndsWith(".unity");
				if (scenes)
				{
					result[i] = b;
					report.AppendLine(b.assetBundleName + ": scene bundle, dependencies left to the scenes");
					continue;
				}
				List<string> names = new List<string>(b.assetNames), addr = new List<string>(b.addressableNames);
				int added = 0;
				foreach (string d in AssetDatabase.GetDependencies(b.assetNames, true).OrderBy(x => x, StringComparer.Ordinal))
				{
					if (!Collectable(d) || held.Contains(d)) continue;
					held.Add(d);
					names.Add(d);
					addr.Add(d.ToLowerInvariant());
					added++;
				}
				b.assetNames = names.ToArray();
				b.addressableNames = addr.ToArray();
				result[i] = b;
				report.AppendLine(b.assetBundleName + ": " + added + " dependencies assigned (stack order)");
			}
			return result;
		}

		// 2026-11-17 (EW2Build -ew2Android): the bundle target follows the player target (Windows unless EW2Build sets Android)
		public static BuildTarget Target = BuildTarget.StandaloneWindows64;
		// 2026-12-07 (CD-071): the compression follows the player too. LZMA (None) as shipped, except for the Android player, whose
		// bundles are read in place from the APK (EW2BundleInPlace): EW2Build sets InPlaceCompression there (LZMA cannot be read in place).
		public static BuildAssetBundleOptions Compression = BuildAssetBundleOptions.None;
		public static string CompressionName { get { return Compression == BuildAssetBundleOptions.None ? "LZMA" : Compression == BuildAssetBundleOptions.ChunkBasedCompression ? "LZ4" : Compression == BuildAssetBundleOptions.UncompressedAssetBundle ? "uncompressed" : Compression.ToString(); } }

		public static List<Built> Build(string outDir, StringBuilder report)
		{
			BundleLayout layout = AssetDatabase.LoadAssetAtPath<BundleLayout>(LayoutPath);
			AssetBundlesDatabase db = AssetDatabase.LoadAssetAtPath<AssetBundlesDatabase>(DatabasePath);
			if (layout == null || db == null) { report.AppendLine("FAIL layout or database missing"); return null; }
			AssetBundleBuild[] builds;
			List<string> errors = Validate(layout, db, out builds);
			foreach (string e in errors) report.AppendLine("FAIL " + e);
			if (errors.Count > 0) { report.AppendLine("refused: " + errors.Count + " layout errors, nothing built"); return null; }
			builds = AddStackDependencies(builds, report);
			Directory.CreateDirectory(outDir);
			report.AppendLine("compression " + CompressionName + " target " + Target);
			AssetBundleManifest m = BuildPipeline.BuildAssetBundles(outDir, builds, Compression, Target);
			if (m == null) { report.AppendLine("FAIL BuildAssetBundles returned no manifest"); return null; }
			List<Built> result = new List<Built>();
			using (SHA1 sha = SHA1.Create())
			{
				foreach (BundleLayout.Bundle b in layout.bundles)
				{
					string p = Path.Combine(outDir, b.filename);
					if (!File.Exists(p)) { report.AppendLine("FAIL " + b.name + ": " + p + " not built"); return null; }
					byte[] bytes = File.ReadAllBytes(p);
					Built x = new Built { name = b.name, filename = b.filename, path = p, sha1 = sha.ComputeHash(bytes), size = bytes.Length };
					result.Add(x);
					report.AppendLine(b.name + "\t" + b.filename + "\tsize " + x.size + "\tsha1 " + Hex(x.sha1) + "\tassets " + (b.entries.Count + b.scenes.Count));
				}
			}
			return result;
		}

		// for the player build: built hashes and sizes into the database; returns the file's bytes for RestoreDatabase
		public static byte[] WriteDatabase(List<Built> built)
		{
			byte[] original = File.ReadAllBytes(DatabasePath);
			AssetBundlesDatabase db = AssetDatabase.LoadAssetAtPath<AssetBundlesDatabase>(DatabasePath);
			foreach (Built x in built)
			{
				AssetBundlesDatabase.BundleData d = db.Bundles.First(b => b.Name == x.name);
				d.Hash = x.sha1;
				d.Size = x.size;
			}
			EditorUtility.SetDirty(db);
			AssetDatabase.SaveAssets();
			return original;
		}

		// byte-exact restore (BuildPlayer reloads assets: never trust an instance held across it, B15); true if on disk equal
		public static bool RestoreDatabase(byte[] original)
		{
			// review R3b-3 (2026-11-13): the instance dirtied by WriteDatabase could be saved again when the editor exits, after this
			// check; clear the dirty flag of the loaded instance first (build_and_run.sh v5 checks the file against git HEAD after exit)
			AssetBundlesDatabase loaded = AssetDatabase.LoadAssetAtPath<AssetBundlesDatabase>(DatabasePath);
			if (loaded != null) EditorUtility.ClearDirty(loaded);
			File.WriteAllBytes(DatabasePath, original);
			AssetDatabase.ImportAsset(DatabasePath, ImportAssetOptions.ForceUpdate);
			return File.ReadAllBytes(DatabasePath).SequenceEqual(original);
		}

		public static void Run()
		{
			string[] a = Environment.GetCommandLineArgs();
			int i = Array.IndexOf(a, "-ew2BundleOut");
			if (i < 0 || i + 1 >= a.Length) { Debug.LogError("EW2BundleBuild: -ew2BundleOut <dir> missing"); EditorApplication.Exit(2); return; }
			string outDir = Path.GetFullPath(a[i + 1]);
			StringBuilder report = new StringBuilder();
			List<Built> built = Build(outDir, report);
			Directory.CreateDirectory(outDir);
			report.AppendLine(built != null ? "bundles " + built.Count : "failed");
			File.WriteAllText(Path.Combine(outDir, "bundle_build.txt"), report.ToString());
			EditorApplication.Exit(built != null ? 0 : 1);
		}
	}
}
