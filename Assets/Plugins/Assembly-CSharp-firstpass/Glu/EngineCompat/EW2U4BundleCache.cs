// CD-062 v1.0 (2026-11-30; the user: "I want performance fidelity gaps to be closed first", "Resolve the remaining gaps"), SOURCE_FAITHFUL:
// the asset-bundle cache stores bundles UNCOMPRESSED, as Unity 4.2.1's did.
// The game loads every bundle with WWW.LoadFromCacheOrDownload (AppManager). Unity 4.2.1 (player_win.exe IDB with symbols,
// AsyncCachedUnityWebStream::LoadCachedUnityWebStream, CachingManager.cpp): a cached bundle is a folder of plain serialized files listed
// in its __info file, opened with PersistentManager::LoadCachedFile - no decompression when an asset is read. Unity 5.3+ (Unity 6
// default Caching.compressionEnabled = true) recompresses the LZMA download into LZ4 chunks in the cache, so every asset read later
// decompresses LZ4: on phone A the level's first frame spent ~70 of 541 sampled ms in UNITY_LZ4_decompress_safe
// (Reports/LP12/README.md item 2, call-stack samples). Off = the cache holds the decompressed bundle, read without decompression.
// Set before the first scene loads, so before AppManager's first LoadFromCacheOrDownload. Bundles cached earlier by a compressing build
// stay as they are until the game's own cache clear (AppManager's unity_version reset) or a fresh install.
// Toggle: EW2U4BundleCache.Enabled; harness builds: -ew2bundleCache lz4 (Unity 6's default) for A/B runs.
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2U4BundleCache
	{

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Boot()
		{
			Caching.compressionEnabled = false;
		}
	}
}
