// EW2 player build (ACTIVE tool). Builds the shipped asset bundles, the store data bundle and the Windows or Android player.
// v13 2026-12-07: Android bundles read in place (CD-071: compression, gradle stored entries, -ew2BundleCompression); release players
// log stack traces for errors / asserts / exceptions only (set for the build, restored after); build_result.txt names both.
// v12.2 2026-12-01: -ew2Keystore <file> -ew2KeyAlias <a> -ew2KeyPass <p> signs the APK with the port's public key (Signing/README.md),
// for that build only; build_result.txt names the key (keystore=).
// v12.3 2026-12-02 (second review R4): the development project's test hooks sit in test-build blocks, so the public release's
// copy of this file has none; the Android guard rewrite now lives in the source (no separate Android tree).
// v12 2026-12-01: the test options live in a development-only file. v11 2026-11-18: Android is IL2CPP ARMv7+ARM64, stripping
// Minimal. v10 2026-11-17: -ew2Android builds an Android APK, see AndroidSettings below. v8: the store data bundle 056a68f_431 at
// the StreamingAssets root. v6: asset bundles built, hashed and copied. v5: BuildInfo restore reloads the asset and is verified
// on disk.
// Scenes = the shipped BuildSettings list (bootstrap only); the bundle scenes ship in scene bundles. v4: the scene list is
// explicit (EditorBuildSettings also lists the bundle scenes for Editor Play), and BuildInfo.IsBundleBased is set to the shipped
// value (true) for the build and restored after it (the project keeps the developer state, false, for Editor Play).
// Run: Unity.exe -batchmode -quit -projectPath <project> -executeMethod EW2Build.Run -ew2BuildOut <exe or apk> [-ew2Android]
// Writes <out dir>/build_result.txt as the handshake (the exit code alone does not prove the method ran).
// v6 (plan step 6): the 11 asset bundles are built first (EW2.Editor.EW2BundleBuild into Temp/EW2Bundles), their SHA-1 and
// size written into Resources/AssetBundlesDatabase for this build only (restored byte-exact after it, checked on disk), and
// copied to <exe>_Data/StreamingAssets/Bundles/<filename>, where AppManager loads them (shipped BuildInfo
// _bundlesIncluded 1, _bundlesCacheIncluded 0: StreamingAssetsUrl + "/Bundles/" + filename). A failed bundle build stops
// before the player build.
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static partial class EW2Build
{
	// shipped mainData BuildSettings.levels (Reports/P0/buildsettings.txt)
	public static readonly string[] ShippedScenes = { "Assets/Scenes/bootstrap.unity" };


	public static void Run()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-ew2BuildOut");
		if (i < 0 || i + 1 >= args.Length)
		{
			Debug.LogError("EW2Build: -ew2BuildOut <exe> missing");
			EditorApplication.Exit(2);
			return;
		}
		string outExe = Path.GetFullPath(args[i + 1]);
		List<string> defines = new List<string>();
		bool harness = false;
		bool dev = false;
		// v10 (2026-11-17, user decision "route Android through the same desktop adapters the PC build uses"): -ew2Android builds
		// an APK. This build adds the define EW2_DESKTOP_SDK, which every platform guard of the source reads (`#if UNITY_ANDROID &&
		// !UNITY_EDITOR && !EW2_DESKTOP_SDK` and its pair), so the Android player compiles the PC code paths (desktop adapters; no
		// Glu Java plugins or native libraries, which the port does not have). Without the define (PC builds, the Editor) every
		// guard reads as in the original. The bundles are built for Android and packed into the APK's StreamingAssets/Bundles
		// (AppManager loads jar:file://<apk>!/assets/Bundles/<file> on Android).
		bool android = args.Contains("-ew2Android");
		EW2.Editor.EW2BundleBuild.Target = android ? BuildTarget.Android : BuildTarget.StandaloneWindows64;
		if (android) defines.Add("EW2_DESKTOP_SDK");
		// v13 (2026-12-07, CD-071, the user's in-place decision): the Android player reads its bundles in place from the APK
		// (EW2BundleInPlace), so they are built with InPlaceCompression (LZMA cannot be read in place) and stored uncompressed in the
		// APK (EW2BundleInPlaceGradle); -ew2BundleCompression lz4 | none overrides it for measurement. PC keeps LZMA, as shipped.
		string comp = Arg(args, "-ew2BundleCompression");
		if (comp != null && comp != "lz4" && comp != "none")
		{
			Debug.LogError("EW2Build: -ew2BundleCompression takes lz4 or none, not " + comp);
			EditorApplication.Exit(2);
			return;
		}
		EW2.Editor.EW2BundleBuild.Compression = !android ? BuildAssetBundleOptions.None
			: comp == "lz4" ? BuildAssetBundleOptions.ChunkBasedCompression : comp == "none" ? BuildAssetBundleOptions.UncompressedAssetBundle : InPlaceCompression;
		EW2BundleInPlaceGradle.On = android;
		EW2BundleInPlaceGradle.LastStored = -1;
		string[] scenes = ShippedScenes;
		BuildPlayerOptions o = new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = outExe,
			target = android ? BuildTarget.Android : BuildTarget.StandaloneWindows64,
			options = dev ? BuildOptions.Development : BuildOptions.None,
			extraScriptingDefines = defines.Count > 0 ? defines.ToArray() : null
		};
		string shippedName = PlayerSettings.productName;
		string builtName = shippedName;
		string dir = Path.GetDirectoryName(outExe);
		Directory.CreateDirectory(dir);
		StringBuilder bundleReport = new StringBuilder();
		BundleCompressionText = EW2.Editor.EW2BundleBuild.CompressionName;
		List<EW2.Editor.EW2BundleBuild.Built> built = EW2.Editor.EW2BundleBuild.Build(Path.GetFullPath("Temp/EW2Bundles"), bundleReport);
		File.WriteAllText(Path.Combine(dir, "bundle_build.txt"), bundleReport.ToString());
		string storeBundle = built == null ? null : BuildStoreData(Path.GetFullPath("Temp/EW2StoreData"), bundleReport);
		File.WriteAllText(Path.Combine(dir, "bundle_build.txt"), bundleReport.ToString());
		if (built == null || storeBundle == null)
		{
			File.WriteAllText(Path.Combine(dir, "build_result.txt"), "result=BundleBuildFailed\n");
			EditorApplication.Exit(1);
			return;
		}
		byte[] database = null;
		BuildInfo bi = AssetDatabase.LoadAssetAtPath<BuildInfo>("Assets/Resources/BuildInfo.asset");
		bool devBundleBased = bi != null && bi.IsBundleBased;
		BuildReport r;
		bool databaseRestored = false;
		// the build must leave Always Included Shaders as it found them
		int includedBefore = AlwaysIncludedCount();
		AndroidSettings androidBefore = android ? AndroidSettings.Apply(Arg(args, "-ew2Keystore"), Arg(args, "-ew2KeyAlias"), Arg(args, "-ew2KeyPass")) : null;
		int copiedIn = android ? CopyIntoStreamingAssets(built, storeBundle) : 0;
		bool extraAdded = false;
		// v13 (2026-12-07, the user's "Accept the six", candidate 4; Dragon Slayer DSBuild v2.18): a release player (no harness, not
		// development) logs no stack trace for Log / Warning and script-only traces for Error / Assert / Exception; set for the build
		// and restored after it (ProjectSettings unchanged). Test players keep the project's setting (script-only for every type).
		bool releaseTraces = !harness && !dev;
		StackTraceLogType[] tracesBefore = StackTraces();
		if (releaseTraces) SetStackTraces(ReleaseTraces);
		try
		{
			database = EW2.Editor.EW2BundleBuild.WriteDatabase(built);
			builtName = PlayerSettings.productName;
			if (bi != null)
			{
				bi.IsBundleBased = true;  // shipped Resources/BuildInfo: _isBundleBased 1
				EditorUtility.SetDirty(bi);
				AssetDatabase.SaveAssets();
			}
			r = BuildPipeline.BuildPlayer(o);
		}
		finally
		{
			PlayerSettings.productName = shippedName;
			// v5: the build reloads assets, so the instance loaded above is stale; reload before restoring (v4 restored the stale
			// copy and left _isBundleBased 1 on disk).
			BuildInfo after = AssetDatabase.LoadAssetAtPath<BuildInfo>("Assets/Resources/BuildInfo.asset");
			if (after != null)
			{
				after.IsBundleBased = devBundleBased;
				EditorUtility.SetDirty(after);
			}
			AssetDatabase.SaveAssets();
			if (database != null) databaseRestored = EW2.Editor.EW2BundleBuild.RestoreDatabase(database);
			if (android) { RemoveFromStreamingAssets(); androidBefore.Restore(); }
			SetStackTraces(tracesBefore);
			EW2.Editor.EW2BundleBuild.Compression = BuildAssetBundleOptions.None;
		}
		bool tracesRestored = StackTraces().SequenceEqual(tracesBefore);
		bool includedRestored = true;
		includedRestored = includedRestored && AlwaysIncludedCount() == includedBefore;
		int copied = copiedIn;
		if (!android && r.summary.result == BuildResult.Succeeded)
		{
			string sa = Path.Combine(dir, Path.GetFileNameWithoutExtension(outExe) + "_Data", "StreamingAssets", "Bundles");
			Directory.CreateDirectory(sa);
			foreach (EW2.Editor.EW2BundleBuild.Built x in built)
			{
				File.Copy(x.path, Path.Combine(sa, x.filename), true);
				copied++;
			}
			// v8: the store data bundle at the StreamingAssets root, where StoreDataManager's local fallback reads it
			File.Copy(storeBundle, Path.Combine(Path.GetDirectoryName(sa), StoreDataFile), true);
		}
		string biText = File.Exists("Assets/Resources/BuildInfo.asset") ? File.ReadAllText("Assets/Resources/BuildInfo.asset") : "";
		bool restored = biText.Contains("_isBundleBased: " + (devBundleBased ? "1" : "0"));
		File.WriteAllText(Path.Combine(dir, "build_result.txt"),
			"result=" + r.summary.result + "\nerrors=" + r.summary.totalErrors + "\nwarnings=" + r.summary.totalWarnings +
			"\nscenes=" + string.Join(";", scenes) + "\ndevelopment=" + dev + "\nharness=" + harness + "\nguid=" + r.summary.guid +
			"\nsizeBytes=" + r.summary.totalSize + "\nproductName=" + builtName +"\nbuildInfoRestored=" + restored +
			"\nbundles=" + copied + "/" + built.Count + "\ndatabaseRestored=" + databaseRestored +
			"\nalwaysIncludedRestored=" + includedRestored +
			"\nstackTraces=" + (releaseTraces ? TraceText(ReleaseTraces) : "project " + TraceText(tracesBefore)) + "\nstackTracesRestored=" + tracesRestored +
			"\nbundleCompression=" + BundleCompressionText + (android ? "\nbundlesInPlace=True\nbundleEntriesStored=" + EW2BundleInPlaceGradle.LastStored : "") +
			"\nandroid=" + android + (android ? "\napplicationId=" + AndroidSettings.PackageId + "\narchitecture=ARMv7+ARM64\nscripting=IL2CPP\nstripping=Minimal\nstripEngineCode=False\ngraphics=OpenGLES3\ntextures=ETC2"
				+ "\nkeystore=" + (androidBefore.Keystore != null ? Path.GetFileName(androidBefore.Keystore) + " alias " + androidBefore.Alias : "unity-debug") : "") + "\n");
		// v2: every Error/Exception/Assert message of the report, so totals can be explained (not all reach the log).
		using (StreamWriter w = new StreamWriter(Path.Combine(dir, "build_messages.txt")))
		{
			foreach (BuildStep step in r.steps)
			{
				foreach (BuildStepMessage m in step.messages)
				{
					if (m.type != LogType.Log && m.type != LogType.Warning)
						w.WriteLine(m.type + "\t" + step.name + "\t" + m.content.Replace("\n", " | "));
				}
			}
		}
		EditorApplication.Exit(r.summary.result == BuildResult.Succeeded && restored && databaseRestored && includedRestored && tracesRestored
			&& (!android || EW2BundleInPlaceGradle.LastStored == built.Count) && (extraAdded || !harness) && copied == built.Count ? 0 : 1);
	}

	// v13 (CD-071): the Android player's bundle compression (read in place from the APK): LZ4 (ChunkBasedCompression), Dragon Slayer's
	// own (DSBuild default; the user 2026-12-07: "I want Dragon Slayer's solution", then "What was Dragon Slayer's solution?"). Measured
	// on RC6's bundles: LZ4 about 162 MB vs 528 MB uncompressed (APK about 234 MB, nothing else on the device); assets are
	// LZ4-decompressed when read, the cost CD-062 removed from the cache. -ew2BundleCompression none builds the uncompressed variant.
	public static BuildAssetBundleOptions InPlaceCompression = BuildAssetBundleOptions.ChunkBasedCompression;
	static string BundleCompressionText = "";

	// v13: stack trace types in LogType order Error, Assert, Warning, Log, Exception
	static readonly LogType[] TraceTypes = { LogType.Error, LogType.Assert, LogType.Warning, LogType.Log, LogType.Exception };
	static readonly StackTraceLogType[] ReleaseTraces = { StackTraceLogType.ScriptOnly, StackTraceLogType.ScriptOnly, StackTraceLogType.None, StackTraceLogType.None, StackTraceLogType.ScriptOnly };

	static StackTraceLogType[] StackTraces()
	{
		return TraceTypes.Select(x => PlayerSettings.GetStackTraceLogType(x)).ToArray();
	}

	static void SetStackTraces(StackTraceLogType[] v)
	{
		for (int k = 0; k < TraceTypes.Length; k++) PlayerSettings.SetStackTraceLogType(TraceTypes[k], v[k]);
	}

	static string TraceText(StackTraceLogType[] v)
	{
		return string.Join(",", TraceTypes.Select((x, k) => x.ToString().ToLowerInvariant() + ":" + v[k]).ToArray());
	}

	// v10: the Android settings for one build, restored after it. Package id: the shipped com.glu.ewarriors2 plus ".port", so the
	// port installs beside the original on a phone (user decision 2026-11-17: "Make it different but similar"). v11 (2026-11-18,
	// user decision "Switch to iL2Cpp"): IL2CPP, ARMv7 + ARM64. Unity 6's Android Mono player is ARMv7 only and modern Android
	// needs ARM64, so IL2CPP is the only backend that builds both; ARMv7 stays, the shipped player's ABI. Managed stripping
	// Minimal (the least IL2CPP allows: the game's own assemblies are kept whole; Assets/link.xml keeps them too). OpenGL ES 3 (the port's shaders are 1:1 translations of
	// the shipped GLES programs), ETC2 textures (every OpenGL ES 3 phone).
	class AndroidSettings
	{
		public const string PackageId = "com.glu.ewarriors2.port";
		// the shipped APK's version (Original_extract/apktool/apktool.yml: versionCode 435, versionName 4.3.1); Gradle refuses 0
		public const int VersionCode = 435;
		public const string VersionName = "4.3.1";
		string id; int code; string ver; AndroidArchitecture arch; ScriptingImplementation backend; ManagedStrippingLevel strip; bool stripEngine; bool defaultApis; UnityEngine.Rendering.GraphicsDeviceType[] apis; MobileTextureSubtarget sub;
		// v12.2 (2026-12-01, user decision: a public signing key in the release repository, as Dragon Slayer's port; Signing/README.md):
		// -ew2Keystore <file> -ew2KeyAlias <alias> -ew2KeyPass <password> signs the APK with that key for this build only; without it
		// Unity's debug key. The keystore settings are restored after the build, so no password stays in ProjectSettings.
		bool customKey; string ksName, ksPass, kaName, kaPass;
		public string Keystore, Alias;
		static readonly UnityEditor.Build.NamedBuildTarget T = UnityEditor.Build.NamedBuildTarget.Android;
		public static AndroidSettings Apply(string keystore, string alias, string pass)
		{
			AndroidSettings s = new AndroidSettings();
			s.customKey = PlayerSettings.Android.useCustomKeystore; s.ksName = PlayerSettings.Android.keystoreName; s.ksPass = PlayerSettings.Android.keystorePass;
			s.kaName = PlayerSettings.Android.keyaliasName; s.kaPass = PlayerSettings.Android.keyaliasPass;
			if (!string.IsNullOrEmpty(keystore))
			{
				s.Keystore = Path.GetFullPath(keystore); s.Alias = alias;
				PlayerSettings.Android.useCustomKeystore = true;
				PlayerSettings.Android.keystoreName = s.Keystore; PlayerSettings.Android.keystorePass = pass;
				PlayerSettings.Android.keyaliasName = alias; PlayerSettings.Android.keyaliasPass = pass;
			}
			s.id = PlayerSettings.GetApplicationIdentifier(T); s.arch = PlayerSettings.Android.targetArchitectures;
			s.code = PlayerSettings.Android.bundleVersionCode; s.ver = PlayerSettings.bundleVersion;
			PlayerSettings.Android.bundleVersionCode = VersionCode; PlayerSettings.bundleVersion = VersionName;
			s.backend = PlayerSettings.GetScriptingBackend(T); s.defaultApis = PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android);
			s.apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android); s.sub = EditorUserBuildSettings.androidBuildSubtarget;
			PlayerSettings.SetApplicationIdentifier(T, PackageId);
			s.strip = PlayerSettings.GetManagedStrippingLevel(T);
			PlayerSettings.SetScriptingBackend(T, ScriptingImplementation.IL2CPP);
			PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
			PlayerSettings.SetManagedStrippingLevel(T, ManagedStrippingLevel.Minimal);
			// v11.1 (phone run 4, 2026-11-18): IL2CPP's "Strip Engine Code" removed native class 238 (NavMeshData), which the
			// scenes' navmeshes need ("Could not produce class with ID 238"). Mono builds never strip engine code, so off.
			s.stripEngine = PlayerSettings.stripEngineCode;
			PlayerSettings.stripEngineCode = false;
			PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
			PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
			EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ETC2;
			return s;
		}
		public void Restore()
		{
			PlayerSettings.SetApplicationIdentifier(T, id); PlayerSettings.Android.targetArchitectures = arch;
			PlayerSettings.Android.bundleVersionCode = code; PlayerSettings.bundleVersion = ver;
			PlayerSettings.SetScriptingBackend(T, backend); PlayerSettings.SetManagedStrippingLevel(T, strip); PlayerSettings.stripEngineCode = stripEngine; PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, apis);
			PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, defaultApis); EditorUserBuildSettings.androidBuildSubtarget = sub;
			PlayerSettings.Android.useCustomKeystore = customKey; PlayerSettings.Android.keystoreName = ksName; PlayerSettings.Android.keystorePass = ksPass;
			PlayerSettings.Android.keyaliasName = kaName; PlayerSettings.Android.keyaliasPass = kaPass;
		}
	}

	// the value after a command-line option, or null
	static string Arg(string[] args, string name)
	{
		int k = Array.IndexOf(args, name);
		return k >= 0 && k + 1 < args.Length ? args[k + 1] : null;
	}

	const string ApkBundles = "Assets/StreamingAssets/Bundles";

	// v10: the Android player packs Assets/StreamingAssets into the APK, so the bundles go there for the build (removed after it)
	static int CopyIntoStreamingAssets(List<EW2.Editor.EW2BundleBuild.Built> built, string storeBundle)
	{
		Directory.CreateDirectory(ApkBundles);
		int n = 0;
		foreach (EW2.Editor.EW2BundleBuild.Built x in built) { File.Copy(x.path, Path.Combine(ApkBundles, x.filename), true); n++; }
		File.Copy(storeBundle, Path.Combine("Assets/StreamingAssets", StoreDataFile), true);
		AssetDatabase.Refresh();
		return n;
	}

	static void RemoveFromStreamingAssets()
	{
		FileUtil.DeleteFileOrDirectory(ApkBundles); FileUtil.DeleteFileOrDirectory(ApkBundles + ".meta");
		string sd = Path.Combine("Assets/StreamingAssets", StoreDataFile);
		FileUtil.DeleteFileOrDirectory(sd); FileUtil.DeleteFileOrDirectory(sd + ".meta");
		AssetDatabase.Refresh();
	}

	static SerializedProperty AlwaysIncluded(out SerializedObject so)
	{
		so = new SerializedObject(UnityEngine.Rendering.GraphicsSettings.GetGraphicsSettings());
		return so.FindProperty("m_AlwaysIncludedShaders");
	}

	static int AlwaysIncludedCount()
	{
		SerializedObject so;
		return AlwaysIncluded(out so).arraySize;
	}

	// v8 (P4c): the shipped store data bundle "056a68f_" + AppVersion (StoreDataManager.BundleFileName; the OBB's
	// assets/056a68f_431, an LZMA bundle of StoreDataConfig + StoreDataList, Reports/P4c/p4c_plan.md). Built in its own
	// BuildAssetBundles call (no dependencies: the list holds no object references), so the database bundles' manifest is
	// untouched. Unity 6 bundles have no main asset (B27): the loaders read it through EW2BundleCompat.MainAsset (CD-010),
	// which loads the shipped main container name "storedataconfig".
	public const string StoreDataFile = "056a68f_431";
	const string StoreDataDir = "Assets/Bundles/_StoreData/056a68f_431/";

	static string BuildStoreData(string outDir, StringBuilder report)
	{
		Directory.CreateDirectory(outDir);
		AssetBundleBuild b = new AssetBundleBuild
		{
			assetBundleName = StoreDataFile,
			assetNames = new[] { StoreDataDir + "StoreDataConfig.asset", StoreDataDir + "StoreDataList.asset" },
			addressableNames = new[] { "storedataconfig", "storedatalist" }
		};
		AssetBundleManifest m = BuildPipeline.BuildAssetBundles(outDir, new[] { b }, BuildAssetBundleOptions.None, EW2.Editor.EW2BundleBuild.Target);
		string path = Path.Combine(outDir, StoreDataFile);
		if (m == null || !File.Exists(path))
		{
			report.AppendLine("FAIL store data bundle " + StoreDataFile + " not built");
			return null;
		}
		report.AppendLine("store data bundle " + StoreDataFile + " " + new FileInfo(path).Length + " bytes");
		return path;
	}
}
