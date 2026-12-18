// EW2BundleInPlaceGradle v1.0 (2026-12-07, COMPAT_DEBT CD-071; Dragon Slayer DSBundleInPlaceGradle v3, same mechanism). The Android player
// reads the shipped bundles in place (EW2BundleInPlace), and AssetBundle.LoadFromFile cannot read a Deflate-compressed APK entry. The
// bundle files have no extension, so Unity's gradle noCompress list (unityStreamingAssets property) misses them. This adds
// "Bundles/<file>" for every bundle under src/main/assets/Bundles to unityStreamingAssets in the generated gradle.properties
// (noCompress matches a path suffix), so those entries are STORED. Every Android build rewrites the line: Unity's incremental build
// keeps an older gradle.properties when its own inputs are unchanged (Dragon Slayer v2), so entries are stripped when On is false.
// Prints "EW2BIP gradle: ON / OFF, stripped <k> ..., <n> bundle entries set to stored" or throws (no silent pass).
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Android;
using UnityEngine;

public class EW2BundleInPlaceGradle : IPostGenerateGradleAndroidProject
{
	// EW2Build sets this per build (true for every Android build while CD-071 is in force)
	public static bool On = true;
	public static int LastStored = -1;

	public int callbackOrder { get { return 1000; } }

	public void OnPostGenerateGradleAndroidProject(string path)
	{
		string bundles = Path.Combine(path, "src/main/assets/Bundles");
		string[] files = new string[0];
		if (On)
		{
			if (!Directory.Exists(bundles)) throw new Exception("EW2BIP gradle: no bundle folder " + bundles);
			files = Directory.GetFiles(bundles);
			if (files.Length == 0) throw new Exception("EW2BIP gradle: bundle folder empty " + bundles);
		}
		string props = Path.Combine(Path.GetDirectoryName(path.TrimEnd('/', '\\')), "gradle.properties");
		if (!File.Exists(props)) throw new Exception("EW2BIP gradle: no " + props);
		string[] lines = File.ReadAllLines(props);
		int hit = -1;
		for (int i = 0; i < lines.Length; i++)
			if (lines[i].StartsWith("unityStreamingAssets="))
			{
				if (hit >= 0) throw new Exception("EW2BIP gradle: two unityStreamingAssets lines");
				hit = i;
			}
		if (hit < 0) throw new Exception("EW2BIP gradle: no unityStreamingAssets line in " + props);
		string[] tok = lines[hit].Substring("unityStreamingAssets=".Length).Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
		List<string> keep = new List<string>();
		int stripped = 0;
		foreach (string t in tok) { if (t.StartsWith("Bundles/")) stripped++; else keep.Add(t); }
		foreach (string f in files) keep.Add("Bundles/" + Path.GetFileName(f));
		lines[hit] = "unityStreamingAssets=" + string.Join(", ", keep.ToArray());
		File.WriteAllLines(props, lines);
		LastStored = files.Length;
		Debug.Log("EW2BIP gradle: " + (On ? "ON" : "OFF") + ", stripped " + stripped + " old bundle entries, " + files.Length + " bundle entries set to stored (" + props + ")");
	}
}
