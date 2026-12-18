// CD-046 (COMPAT_DEBT.md), KB L-PLAT-21 "load time as hidden behaviour", user decision 2026-11-17: "About 2.5 seconds is fine".
// The shipped SceneManager hides the loading screen as soon as every async load isDone (SceneManager.Update -> HideAll). On the
// Android phones the game shipped for, a level load took seconds, so the loading tip (LoadingTip / loadingQuick LoadingText) was
// readable; on a PC the load takes a fraction of a second and the tip flashes. Engine semantics are equal; only the load time differs.
// This reproduces the phone's slower load, not just a longer screen: the MAIN scene's activation is held
// (AsyncOperation.allowSceneActivation = false) until the loading screen has been up MinSeconds (real time, from GotoScene), so the
// level starts only then, as it did on the phone (holding the screen alone would let the level run, and enemies act, unseen behind it).
// Only the main load is held: Unity runs later async loads (the additive scenes) after it, as before. The screen then hides by the
// game's own rule (every load isDone) after the existing 0.1 s + 0.1 s fade.
// Call sites (SceneManager): GotoScene -> Begin; LoadScene -> Hold(main op); Update (before its isDone test) -> Tick.
// Harness switch: -ew2loadmin <seconds> (0 = off, the shipped PC behaviour). Diagnostics: Loads, HeldMs (EW2Pilot summary).
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2LoadingMinTime
	{
		public static float MinSeconds = 2.5f;
		static float s_Start = -1f;
		static AsyncOperation s_Main;
		static float s_ReadyAt = -1f;
		static bool s_Parsed;

		static void Parse()
		{
			if (s_Parsed) return;
			s_Parsed = true;
		}


		// GotoScene: the loading screen appears now
		public static void Begin()
		{
			Parse();
			// review R3a-5: a load still held from an earlier GotoScene is released, never dropped (a dropped op keeps
			// allowSceneActivation false and every later async load would queue behind it)
			if (s_Main != null)
			{
				s_Main.allowSceneActivation = true;
			}
			s_Start = Time.realtimeSinceStartup;
			s_Main = null;
			s_ReadyAt = -1f;
		}

		// LoadScene: the main scene's async load
		public static void Hold(AsyncOperation op)
		{
			Parse();
			if (op == null || MinSeconds <= 0f || s_Start < 0f) return;
			if (Time.realtimeSinceStartup - s_Start >= MinSeconds) return;
			op.allowSceneActivation = false;
			s_Main = op;
		}

		// SceneManager.Update, every frame while loading: release when the load is ready (progress 0.9: Unity waits for activation)
		// and the screen has been up MinSeconds
		public static void Tick()
		{
			if (s_Main == null) return;
			if (s_ReadyAt < 0f && s_Main.progress >= 0.9f) s_ReadyAt = Time.realtimeSinceStartup;
			if (s_ReadyAt >= 0f && Time.realtimeSinceStartup - s_Start >= MinSeconds)
			{
				s_Main.allowSceneActivation = true;
				s_Main = null;
			}
		}
	}
}
