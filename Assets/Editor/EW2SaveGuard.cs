// EW2SaveGuard v1.0 (2026-12-07, COMPAT_DEBT CD-072, the user's "Accept the six", candidate 7; Dragon Slayer CD-59 DSSaveGuard v1),
// EDITOR_SUPPORT: Editor folder, never in a player; kept in the public release project (the user, 2026-12-08). The list it reads is
// fixed at the commit named in its header until regenerated in the RC procedure; its generator (make_save_guard_list.py) is a
// workspace tool, not part of the release (final audit d-14, 2026-12-10; was labelled DEBUG_ONLY).
// A Unity 6 editor save rewrites the assets it touches (format upgrades, re-serialised components and ids), and the committed tree is the
// faithful one (CD-067 / CD-068 were deliberate, reviewed re-saves). So an interactive editor save of an asset that is committed in git
// is refused: the paths listed in Assets/Editor/EW2SaveGuard.txt (Inventory/tools/make_save_guard_list.py, from git HEAD). New files
// save as usual.
// Exempt: batch mode (-batchmode tools are deliberate, scripted writes reviewed in git: EW2Build's BuildInfo / database round trip,
// the Settings installers, EW2PfxResave ...; Dragon Slayer's guard blocked its installers until each opened it, its C127).
// Interactive tools that must save committed assets open the guard for their own run with `using (EW2SaveGuard.Open("why")) { ... }`
// (EW2EditorPlayPath's menu item does). Override for one editor session: menu Tools/EW2/Allow Saving Committed Assets (this session).
// Not covered: AssetDatabase.ForceReserializeAssets and importer re-imports do not pass through OnWillSaveAssets.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class EW2SaveGuard : AssetModificationProcessor
{
	public const string ListPath = "Assets/Editor/EW2SaveGuard.txt";
	const string AllowKey = "EW2SaveGuard.Allow";
	const string Menu = "Tools/EW2/Allow Saving Committed Assets (this session)";
	static HashSet<string> s_Protected;
	static int s_Open;

	public static HashSet<string> Protected()
	{
		if (s_Protected == null)
		{
			s_Protected = new HashSet<string>(StringComparer.Ordinal);
			if (File.Exists(ListPath))
			{
				foreach (string line in File.ReadAllLines(ListPath))
				{
					string p = line.Trim();
					if (p.Length > 0 && !p.StartsWith("#")) s_Protected.Add(p);
				}
			}
			else
			{
				Debug.LogError("EW2SaveGuard: " + ListPath + " missing - no committed asset is protected");
			}
		}
		return s_Protected;
	}

	public static bool Allowed { get { return SessionState.GetBool(AllowKey, false); } set { SessionState.SetBool(AllowKey, value); } }

	sealed class Scope : IDisposable
	{
		bool _done;
		public void Dispose() { if (!_done) { _done = true; s_Open--; } }
	}

	// opens the guard until the returned scope is disposed (nested scopes count)
	public static IDisposable Open(string why)
	{
		s_Open++;
		Debug.Log("EW2SaveGuard: opened for " + why);
		return new Scope();
	}

	[MenuItem(Menu, false, 40)]
	static void ToggleAllow()
	{
		Allowed = !Allowed;
		Debug.LogWarning("EW2SaveGuard: saving committed assets is now " + (Allowed ? "ALLOWED for this editor session" : "blocked"));
	}

	[MenuItem(Menu, true)]
	static bool ToggleAllowCheck()
	{
		UnityEditor.Menu.SetChecked(Menu, Allowed);
		return true;
	}

	// the decision, separate from Unity's callback so the development project's self-test can drive it
	public static string[] Filter(string[] paths, bool batch, out List<string> refused)
	{
		refused = new List<string>();
		if (batch || Allowed || s_Open > 0) return paths;
		HashSet<string> prot = Protected();
		List<string> keep = new List<string>();
		foreach (string p in paths)
		{
			if (prot.Contains(p.Replace('\\', '/'))) refused.Add(p); else keep.Add(p);
		}
		return keep.ToArray();
	}


	static string[] OnWillSaveAssets(string[] paths)
	{
		List<string> refused;
		string[] keep = Filter(paths, Application.isBatchMode, out refused);
		if (refused.Count > 0)
		{
			Debug.LogWarning("EW2SaveGuard: refused to save " + refused.Count + " committed asset(s) (COMPAT_DEBT CD-072; menu " + Menu
				+ " to override): " + string.Join(", ", refused.ToArray()));
		}
		return keep;
	}
}
