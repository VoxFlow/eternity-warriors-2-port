// CD-026 (COMPAT_DEBT.md), written by Inventory/tools/dev_shipped_answers_rewrite.py: the shipped release player's answers to
// Debug.isDebugBuild / Application.isEditor for the game's code during Editor Play mode (the editor answers true to both, the
// shipped Android release player answered false; the game branches on them at 90 + 13 sites, e.g. the Android-only native
// NullPointer.Init in GameManager.Awake). Outside Play mode and in every player build: the engine's own answers, except a development
// player launched with -ew2shippedBranches, which takes the shipped answers (since 6fb99df3; corrected 2026-12-17, audit N5).
using UnityEngine;

public static class EW2Shipped
{
	// set by the editor (Assets/Editor/EW2EditorMenu.cs, Tools/EW2/Editor Play: developers' debug branches); players never set it

	// decided once when Play mode starts (a change of the menu applies from the next Play); a plain field, so reads from any thread
	static bool s_Shipped;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	static void OnPlay()
	{
		s_Shipped = Application.isEditor;
		Application.quitting -= OnQuit;
		Application.quitting += OnQuit;
	}

	static void OnQuit() { s_Shipped = false; }

	public static bool DebugBuild { get { return s_Shipped ? false : Debug.isDebugBuild; } }

	public static bool IsEditor { get { return s_Shipped ? false : Application.isEditor; } }
}
