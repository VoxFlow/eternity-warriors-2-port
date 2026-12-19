// EW2 L-PLAT-07 / CD-033. The shipped game asks for 30 fps (GameManager.Awake: Application.targetFrameRate = 30, the Unity 4
// Android pacing).
// v3 (2026-11-30, KB OPERATOR_CONVENTIONS "Porting preferences": run at the display's rate, rules rescaled so the game plays the
// same, only smoother; supersedes the user's 2026-11-10 60 fps decision): the port renders at the display's refresh rate:
//   - PC (and the editor): VSync every refresh (vSyncCount 1); targetFrameRate = the refresh, used only if a driver forces VSync off;
//   - Android: targetFrameRate = the display's refresh rate (Android ignores vSyncCount).
//   A refresh outside 30-500 Hz (unknown) falls back to v2's 60 fps mode.
// v4 (2026-12-11, the user: ship playable now with "60 as the minimum even on mobile"; the frame-rate method (LP13-8: the 30 Hz tick
// with display-rate interpolation) comes later): every platform runs v2's 60 fps mode by default, the only rate above 30 whose
// rescaled rules were measured. PC: VSync k on a k x 60 Hz display, else a 60 fps cap without VSync. Android: targetFrameRate 60
// (Android ignores vSyncCount), on every display, so a 30-59 Hz mode report no longer lowers the rate. v3's display-rate mode is kept
// behind "-ew2fps display" (harness and editor builds only) for the later frame-rate work.
// v4.1 (2026-12-11, fresh-context review Reports/CD033_v4_review_20261211, M1 / m1 / m2): (M1) the 60 fps mode is re-applied when
// the display's refresh rate changes (a laptop panel dropping from 120 to 60 Hz left "vsync 2" at 30 fps; a window moved to a 144 Hz
// monitor left "vsync 1" at 144 fps): a player-loop step at the end of PreUpdate reads the rate once per real second; Android
// always uses vSyncCount 0 with targetFrameRate 60 (if the player honoured vSyncCount, a 120 Hz start would halve to 30 at 60 Hz).
// (m1) the pacing is applied before the first scene loads (bootstrap ran uncapped with the shipped per-frame rules, and a throw
// in GameManager.Awake before its call would have left the whole session so); GameManager.Awake's call (the shipped line) applies
// it again and starts the CD-081 tick as before. (m2) StepFrom: the first pass of a rule that starts on a frame takes the full
// per-frame value there, as the original did.
// v4.2 (2026-12-11, review Reports/CD033_v41_review_20261211): (F6) "-ew2fps <n>" other than 60 / display is applied by
// GameManager.Awake only, so under "-ew2fps 30" the bootstrap scene runs with the engine's defaults as in the original; (F2)
// FirstPass holds AI.RotateToTarget's first-frame test, so the probe runs the real line. Known and accepted (F8): the refresh check
// re-applies only the 60 fps mode, so it overrides a rate set by hand (the cheat menu) only when the refresh rate changes, and
// "-ew2fps display" (a harness mode) is not re-read.
// v4.3 (2026-12-19, the user: "Switch screen to 60 Hz"; KB topic 27 L-PLAT-36, the design of Dragon Slayer's DSDesktopFramePacing
// v5): Unity 6 rounds an Android targetFrameRate down to a divisor of the panel rate, so v4's target 60 gave 45 fps on tablet C's
// 90 Hz panel (Reports/Release/PORT2, 2026-12-19). In the 60 fps mode on Android the port now asks the window for a display mode
// whose rate is a multiple of 60 at the current physical resolution (Display.getSupportedModes, the lowest multiple first: 60, then
// 120; WindowManager.LayoutParams.preferredDisplayModeId, on the UI thread through AndroidJavaObject, no Java plugin), at the first
// Apply60, again on focus gain (Application.focusChanged) and when Screen.currentResolution changes; with no such mode an earlier
// request is cleared (id 0). The target follows the panel (AndroidTarget): 60 on a multiple of 60 (or an unknown rate); a panel
// that stays elsewhere (the request refused or not yet applied: OS rule, battery saver) runs at its own rate, never a value below
// 60, as v3's display mode did (the user accepted 90 Hz play on tablet 1, 2026-12-01). The refresh check now runs on Android too.
// Command line: "-ew2fps 30" = the shipped pacing and the exact original code path (fidelity comparisons); "-ew2fps 60" = v2's mode
// (the v4 default); "-ew2fps display" = v3; any other "-ew2fps <n>" = a cap at n without VSync.
// Gameplay rules that count frames instead of time are rescaled to the shipped 30 fps by EW2FrameRate (CD-033).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;

namespace Glu.EngineCompat
{
	// CD-033: the shipped game's frame-counting rules, kept at the shipped 30 fps rate at any render rate. At the shipped pacing
	// (Rate 30; Rate 0 before Boot applies the pacing at a play session's start, e.g. Editor tools outside Play mode) every helper returns the original per-frame value, so the original
	// code path is exact. Otherwise a frame stands for k = (real frame time) x 30 shipped frames: a per-frame step s becomes s x k, a
	// per-frame smoothing factor f becomes 1 - (1 - f)^k, a per-frame multiplier m becomes m^k, a per-frame threshold t becomes t x k,
	// and a rule that runs "once per frame" runs once per shipped frame (a 1/30 s window).
	// v3: k uses REAL frame time (RealDeltaTime: the capture step under a capture rate, else Time.unscaledDeltaTime): the original applies its per-frame rules once per rendered frame whatever
	// Time.timeScale is (the game pauses with timeScale 0 and slows time in ActionController / PlayerWarrior); v2 used the scaled
	// Time.deltaTime, so in a paused menu a list's scroll inertia never decayed. k is clamped at 4: a hitch counts as at most 4
	// shipped frames (the original applied one step in a hitch frame; topic 21: Dragon Slayer's clamp).
	public static class EW2FrameRate
	{
		public const float MaxFrames = 4f;
		// CD-081 (stage A, harness): under the 30 Hz tick every tick IS a shipped frame, so every helper gives the original per-frame value
		public static bool Shipped { get { int r = EW2FramePacing.Rate; return r == 0 || r == EW2FramePacing.ShippedRate || EW2Tick.Active; } }
		// real frame time: the capture step when a capture rate is set (the harness fast mode: Time.unscaledDeltaTime is then the wall
		// clock, measured 2026-11-30: ~1 ms per frame under captureFramerate 30, Inventory/probes/rate421 EW2CaptureClock), else unscaled
		public static float RealDeltaTime { get { float c = Time.captureDeltaTime; return c > 0f ? c : Time.unscaledDeltaTime; } }
		public static float Frames { get { return Shipped ? 1f : Mathf.Min(RealDeltaTime * EW2FramePacing.ShippedRate, MaxFrames); } }
		public static float Step(float perFrame) { return Shipped ? perFrame : perFrame * Frames; }
		public static float Factor(float perFrame) { return Shipped ? perFrame : 1f - Mathf.Pow(1f - perFrame, Frames); }
		public static float Power(float perFrame) { return Shipped ? perFrame : Mathf.Pow(Mathf.Max(perFrame, 0f), Frames); }

		// v4.1 (review m2): a per-frame step whose rule starts on some frame (the original stepped the full value on that frame, then
		// once per frame): the full value on the first pass, Step after it. first is the caller's flag, true while the rule is idle.
		public static float StepFrom(float perFrame, ref bool first)
		{
			if (first) { first = false; return perFrame; }
			return Step(perFrame);
		}

		// v4.2 (review Reports/CD033_v41_review_20261211 F2): the first-pass test for a rule a caller runs every frame while it is
		// active (AI.RotateToTarget): first when the caller skipped at least one frame since its last pass; a second pass in the same
		// frame continues the rule (the original turned again). lastFrame is the caller's field (start it below -1); in the probe.
		public static bool FirstPass(ref int lastFrame, int frame)
		{
			bool first = frame > lastFrame + 1;
			lastFrame = frame;
			return first;
		}

		// true once per shipped frame; acc is the caller's window accumulator (one per object)
		public static bool ShippedFrameDue(ref float acc)
		{
			if (Shipped) return true;
			const float w = 1f / EW2FramePacing.ShippedRate;
			acc += RealDeltaTime;
			if (acc + 0.0001f < w) return false;
			acc -= w;
			if (acc > w) acc = 0f;   // after a hitch, no backlog
			return true;
		}

		// v4: a rule that starts at some frame (a UI pop, a block of input): the caller sets acc = Start while the rule is idle, so its
		// first frame is due at once and its window starts there (the original stepped on its first frame, then once per frame)
		public const float Start = -1f;
		public static bool ShippedFrameDueFrom(ref float acc)
		{
			if (Shipped) return true;
			if (acc <= 0.5f * Start) { acc = 0f; return true; }   // Start only: ShippedFrameDue can leave acc a rounding error below 0
			return ShippedFrameDue(ref acc);
		}
	}

	public static class EW2FramePacing
	{
		public const int ShippedRate = 30;
		public static int Rate { get; private set; }
		public static string Mode { get; private set; }

		// v4.1 (m1, M1): the pacing from the first frame, and the refresh-rate check
		struct EW2FramePacingCheck { }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Boot()
		{
			// v4.2 (review F6): a fixed rate from "-ew2fps <n>" (30 = the shipped pacing) is applied by GameManager.Awake only, as the
			// original's targetFrameRate = 30 was; the bootstrap scene runs with the engine's defaults there, as it did in the original
			ApplyPacing(true);
			PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
			for (int i = 0; root.subSystemList != null && i < root.subSystemList.Length; i++)
			{
				if (root.subSystemList[i].type != typeof(UnityEngine.PlayerLoop.PreUpdate)) continue;
				PlayerLoopSystem pre = root.subSystemList[i];
				var list = new List<PlayerLoopSystem>(pre.subSystemList ?? new PlayerLoopSystem[0]);
				foreach (PlayerLoopSystem s in list) if (s.type == typeof(EW2FramePacingCheck)) return;   // already installed
				list.Add(new PlayerLoopSystem { type = typeof(EW2FramePacingCheck), updateDelegate = CheckRefresh });
				pre.subSystemList = list.ToArray();
				root.subSystemList[i] = pre;
				PlayerLoop.SetPlayerLoop(root);
				return;
			}
			Debug.LogError("EW2FramePacing: no PreUpdate step in the player loop; the 60 fps mode is not re-applied on a refresh-rate change");   // never silent
		}

		static bool s_Mode60;      // the current pacing is the 60 fps mode (Apply60)
		static double s_Hz;        // the refresh rate Apply60 last used
		static float s_NextCheck;

		// once per real second: a changed refresh rate re-applies the 60 fps mode (PC; Android's mode does not depend on it)
		static void CheckRefresh()
		{
			if (!s_Mode60) return;   // v4.3: Android too (its target follows the panel; a new resolution asks for a mode again)
			float t = Time.realtimeSinceStartup;
			if (t < s_NextCheck) return;
			s_NextCheck = t + 1f;
#if UNITY_ANDROID && !UNITY_EDITOR
			if (Application.platform == RuntimePlatform.Android)
			{
				Resolution res = Screen.currentResolution;
				if (res.width != s_ResW || res.height != s_ResH)
				{
					s_ResW = res.width; s_ResH = res.height;
					RequestMode60("resolution " + res.width + "x" + res.height);
				}
			}
#endif
			double hz = Screen.currentResolution.refreshRateRatio.value;
			if (hz != s_Hz)
			{
				Apply60(hz);
				LogMode();
			}
		}

		// v4.3 (L-PLAT-36): Android's target in the 60 fps mode. 60 on a panel at a multiple of 60 (60 / 120 ...: an even 60 fps) or at
		// an unknown rate; any other panel rate (90, 144 ...: the mode request refused or not applied yet) is followed, never below 60
		public static int AndroidTarget(double hz)
		{
			if (!(hz > 1.0) || IsMultipleOf60(hz)) return 60;
			return Math.Max(60, (int)Math.Round(hz));
		}

		// v4.3: a rate within 1 Hz of 60, 120, 180 ... (59.94 counts as 60)
		public static bool IsMultipleOf60(double hz)
		{
			double k = Math.Round(hz / 60.0);
			return k >= 1.0 && Math.Abs(hz - 60.0 * k) <= 1.0;
		}

		// v4.3: the display mode to ask for: at the current physical resolution, a rate that is a multiple of 60, the lowest multiple
		// first (60, then 120 ...), the nearest to it on a tie, the first listed on an exact tie; 0 = none (Dragon Slayer's ChooseMode)
		public static int ChooseMode(int[] ids, int[] widths, int[] heights, double[] rates, int curW, int curH)
		{
			int best = 0;
			double bestK = 0.0, bestErr = 0.0;
			for (int i = 0; i < ids.Length; i++)
			{
				if (widths[i] != curW || heights[i] != curH || !IsMultipleOf60(rates[i])) continue;
				double k = Math.Round(rates[i] / 60.0), err = Math.Abs(rates[i] - 60.0 * k);
				if (best == 0 || k < bestK || (k == bestK && err < bestErr)) { best = ids[i]; bestK = k; bestErr = err; }
			}
			return best;
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		static bool s_ModeHooked;             // the first request made and the focus hook installed (main thread)
		static int s_ResW = -1, s_ResH = -1;  // the resolution the last request was made at (main thread)
		static volatile int s_RequestedModeId; // the preferredDisplayModeId set (UI thread); 0 = none

		static void HookMode60()
		{
			if (s_ModeHooked) return;
			s_ModeHooked = true;
			Resolution res = Screen.currentResolution;
			s_ResW = res.width; s_ResH = res.height;
			Application.focusChanged += OnFocus;
			RequestMode60("start");
		}

		static void OnFocus(bool focused)
		{
			if (focused && s_Mode60) RequestMode60("focus");   // the window may have lost the request (resume, another window)
		}

		// posted to the UI thread; each request re-reads the mode list (a few JNI calls, at start, focus gain and resolution change)
		static void RequestMode60(string why)
		{
			try
			{
				AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject act = up.GetStatic<AndroidJavaObject>("currentActivity");
				act.Call("runOnUiThread", new AndroidJavaRunnable(delegate { PickOnUiThread(act, why); }));
			}
			catch (Exception e) { Debug.Log("EW2FramePacing v4.3: mode request not posted (" + why + "): " + e.Message); }
		}

		static void PickOnUiThread(AndroidJavaObject act, string why)
		{
			try
			{
				System.Globalization.CultureInfo ic = System.Globalization.CultureInfo.InvariantCulture;
				AndroidJavaObject window = act.Call<AndroidJavaObject>("getWindow");
				AndroidJavaObject display = act.Call<AndroidJavaObject>("getWindowManager").Call<AndroidJavaObject>("getDefaultDisplay");
				AndroidJavaObject cur = display.Call<AndroidJavaObject>("getMode");
				int curW = cur.Call<int>("getPhysicalWidth"), curH = cur.Call<int>("getPhysicalHeight");
				AndroidJavaObject[] modes = display.Call<AndroidJavaObject[]>("getSupportedModes");
				int n = modes == null ? 0 : modes.Length;
				int[] ids = new int[n], ws = new int[n], hs = new int[n];
				double[] rates = new double[n];
				string list = "";
				for (int i = 0; i < n; i++)
				{
					ids[i] = modes[i].Call<int>("getModeId");
					ws[i] = modes[i].Call<int>("getPhysicalWidth");
					hs[i] = modes[i].Call<int>("getPhysicalHeight");
					rates[i] = modes[i].Call<float>("getRefreshRate");
					list += (i > 0 ? ", " : "") + ids[i] + ":" + ws[i] + "x" + hs[i] + "@" + rates[i].ToString("0.##", ic);
				}
				int id = ChooseMode(ids, ws, hs, rates, curW, curH);
				if (id > 0 || s_RequestedModeId > 0)   // no fitting mode now: an earlier request is cleared, not left pulling another resolution
				{
					AndroidJavaObject lp = window.Call<AndroidJavaObject>("getAttributes");
					lp.Set<int>("preferredDisplayModeId", id);
					window.Call("setAttributes", lp);
					s_RequestedModeId = id;
				}
				Debug.Log("EW2FramePacing v4.3: modes [" + list + "], current " + cur.Call<int>("getModeId") + " " + curW + "x" + curH + "@"
					+ cur.Call<float>("getRefreshRate").ToString("0.##", ic) + " -> preferredDisplayModeId " + id + " (" + why + ")"
					+ (id > 0 ? "" : " (no multiple-of-60 mode at this resolution: the panel rate is followed)"));
			}
			catch (Exception e) { Debug.Log("EW2FramePacing v4.3: mode request failed (" + why + "): " + e.Message); }
		}
#endif

		// replaces the shipped Application.targetFrameRate = 30 (GameManager.Awake)
		public static void Apply()
		{
			ApplyPacing(false);
		}

		static string s_LoggedMode;
		static void LogMode()
		{
			s_LoggedMode = Mode;
		}

		static void ApplyPacing(bool boot)
		{
			s_Mode60 = false;
			string[] a = null;
			int i = -1;
			int r;
			double hz = Screen.currentResolution.refreshRateRatio.value;
			if (i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out r) && r > 0)
			{
				if (r == 60) Apply60(hz);
				else if (boot) return;   // v4.2 (F6): Rate stays 0 (Shipped) until GameManager.Awake, as in the original
				else { Rate = r; QualitySettings.vSyncCount = 0; Application.targetFrameRate = r; Mode = "cap " + r; }
			}
			else if (!(i >= 0 && i + 1 < a.Length && a[i + 1] == "display"))
			{
				Apply60(hz);   // v4: the default on every platform
			}
			else
			{
				int hzi = (int)Math.Round(hz);
				if (hzi < 30 || hzi > 500) Apply60(hz);
				else if (Application.platform == RuntimePlatform.Android)
				{
					Rate = hzi;
					QualitySettings.vSyncCount = 0;
					Application.targetFrameRate = hzi;
					Mode = "display rate " + hzi + " (Android targetFrameRate, " + hz.ToString("0.##") + " Hz)";
				}
				else
				{
					Rate = hzi;
					QualitySettings.vSyncCount = 1;
					Application.targetFrameRate = hzi;   // ignored while VSync is on; a cap if a driver forces VSync off
					Mode = "display rate " + hzi + " (vsync 1 at " + hz.ToString("0.##") + " Hz)";
				}
			}
			LogMode();
		}

		// v2 (user decision 2026-11-10, "-ew2fps 60"): VSync k on a k x 60 Hz display, else a 60 fps cap without VSync
		static void Apply60(double hz)
		{
			Rate = 60;
			s_Mode60 = true;
			s_Hz = hz;
			if (Application.platform == RuntimePlatform.Android)
			{
				// v4.1 (M1): Android always paces by targetFrameRate, VSync count 0, whatever the panel reports
				QualitySettings.vSyncCount = 0;
				int target = AndroidTarget(hz);   // v4.3: 60, or the panel's own rate while it stays off a multiple of 60
				Application.targetFrameRate = target;
				Mode = "android target " + target + " (vsync 0, " + hz.ToString("0.##") + " Hz)";
#if UNITY_ANDROID && !UNITY_EDITOR
				HookMode60();   // v4.3: ask the window for a multiple-of-60 mode (once; again on focus gain and resolution change)
#endif
				return;
			}
			int k = (int)Math.Round(hz / 60.0);
			if (k >= 1 && k <= 4 && Math.Abs(hz - 60.0 * k) <= 0.5 * k)
			{
				QualitySettings.vSyncCount = k;
				Application.targetFrameRate = 60;   // ignored while VSync is on; keeps 60 if a driver forces VSync off
				Mode = "vsync " + k + " at " + hz.ToString("0.##") + " Hz";
			}
			else
			{
				QualitySettings.vSyncCount = 0;
				Application.targetFrameRate = 60;
				Mode = "cap 60 (no vsync: " + hz.ToString("0.##") + " Hz)";
			}
		}
	}
}
