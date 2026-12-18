// CD-071 v1.0 (2026-12-07, LP14-15 / OWE-85, Dragon Slayer CD-87; the user: "The final apk size is around 750MB which is more than the
// original 450 so I want Dragon Slayer's solution"), BEHAVIOUR_CHOICE (user, DEVIATED), ANDROID PLAYER ONLY.
// Shipped flow (AppManager.DoLoadBundles, Unity 4.2.1): every bundle of the shipped database is loaded with
// WWW.LoadFromCacheOrDownload(StreamingAssetsUrl + "/Bundles/" + file): the first launch of a version decompresses each LZMA bundle
// into the Unity cache (CD-062: stored uncompressed), and later launches read the cache. On the device that keeps both the APK's
// compressed bundles (104 MB) and their decompressed copies (528 MB) - the ~750 MB the user saw.
// Here: the Android player opens each shipped bundle where it is, AssetBundle.LoadFromFileAsync(streamingAssetsPath/Bundles/<file>)
// (inside the APK; EW2BundleInPlaceGradle stores those entries uncompressed so they can be read in place), so no cache copy is made.
// The bundles in the APK are built without LZMA for this (EW2BundleBuild.Compression; LZMA would be decompressed whole into memory
// on every launch). The same assets load; only where they are read from changes.
// A cache left by an earlier port build (the previous flow) is cleared once at start so its space is returned (Clean; v1.1: once per
// install, a marker file in persistentDataPath).
// v1.2 (2026-12-17, BLOCKER_LEDGER B136): v1.1 cleared only when Caching.defaultCache.spaceOccupied was above 0; at BeforeSceneLoad
// on phone A it read 0 with 529 MB of the 12-03 build's bundles in the cache, so the marker was written and nothing cleared.
// Now: while the marker is absent, ClearCache is called whatever the counter says, and the marker is written only after it returns
// true and the folder measures under 1 MB after it; the folder is measured on disk before and after and every clean attempt logs it (the
// marker-present and switched-off returns log nothing; corrected 2026-12-17, audit N1). New marker name (_v2), so a
// device that holds v1.1's marker without the clear is cleaned once.
// v1.3 (2026-12-17, fresh-context review of v1.2): the after-measure -1 meant both "no cache folder" (nothing to clear: done) and
// "no valid default cache / folder unreadable" (not measured), and v1.2 wrote the marker for both, so a device whose cache was not
// valid yet at BeforeSceneLoad would keep an earlier build's cache for good (B136's pattern). Now DirBytes returns -1 only for a
// valid path whose folder is absent and -2 when nothing could be measured; the marker needs a measurement (0 <= after < 1 MB, or
// -1); -2 retries at the next launch.
// Kept as designed (audit 2026-12-17, M3): a device where the clean keeps failing retries at every launch with no cap. Giving up after
// some launches would keep an earlier build's cache for good, B136's outcome; a retry costs one ClearCache and two walks of the cache
// folder before the first scene, and every attempt logs its numbers. Not seen on any device (RC11 / RC12: phone A cleaned once).
// Not on PC or in the Editor (PC keeps the shipped cache flow); bundles NOT in the shipped database (the game's online update path,
// a dead host since CD-011) keep LoadFromCacheOrDownload.
// Off switch: EW2BundleInPlace.Enabled = false restores the shipped flow (the build's compression and gradle hook then follow
// EW2BundleBuild.Compression / EW2BundleInPlaceGradle.On). Check logs an ERROR when a bundle cannot be opened in place (never silent).
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2BundleInPlace
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		public static bool Enabled = true;
#else
		public static bool Enabled = false;
#endif

		public static string PathOf(string filename)
		{
			return Application.streamingAssetsPath + "/Bundles/" + filename;
		}

		public static AssetBundle Check(AssetBundle bundle, string path)
		{
			if (bundle == null) Debug.LogError("EW2BundleInPlace: bundle not opened in place: " + path);
			return bundle;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Clean()
		{
			if (!Enabled) return;
			// v1.1 (2026-12-10, final audit a-11): once per install, as the header says (v1.0 cleared the cache at every start while it was
			// non-empty, so a bundle the non-shipped LoadFromCacheOrDownload path cached was dropped at each launch). Marker as AJTDesktop's
			// AdoptInternalExternalRoot.
			string marker = System.IO.Path.Combine(Application.persistentDataPath, ".ew2_bundlecache_cleared_v2");
			try
			{
				if (System.IO.File.Exists(marker)) return;
				string dir = Caching.defaultCache.valid ? Caching.defaultCache.path : null;
				long counted = Caching.defaultCache.valid ? Caching.defaultCache.spaceOccupied : -1;
				long before = DirBytes(dir);
				bool ok = Caching.ClearCache();
				long after = DirBytes(dir);
				Debug.Log("EW2BundleInPlace v1.3: cache clean once per install: ClearCache " + ok + "; Unity counted " + counted + " bytes; on disk " + before + " -> " + after + " bytes (" + (dir ?? "no valid default cache") + ")");
				// done only when the folder is measured near empty (Unity's index files stay): a true return that left the bundles in place
				// retries at the next launch instead of writing the marker as v1.1 did
				if (ok && after != -2 && after < 1024 * 1024) System.IO.File.WriteAllText(marker, System.DateTime.UtcNow.ToString("o"));
			}
			catch (System.Exception e) { Debug.Log("EW2BundleInPlace v1.3: cache clean skipped (" + e.Message + ")"); }
		}

		// bytes under a folder; -1 when the path is valid and the folder absent (nothing cached); -2 when there is no path or the folder
		// could not be read (not measured: Clean then writes no marker)
		static long DirBytes(string dir)
		{
			try
			{
				if (string.IsNullOrEmpty(dir)) return -2;
				if (!System.IO.Directory.Exists(dir)) return -1;
				long n = 0;
				foreach (string f in System.IO.Directory.GetFiles(dir, "*", System.IO.SearchOption.AllDirectories)) n += new System.IO.FileInfo(f).Length;
				return n;
			}
			catch (System.Exception) { return -2; }
		}
	}
}
