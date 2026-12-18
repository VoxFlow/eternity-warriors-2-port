// PLATFORM_ADAPTER (P5 input, CD-013): key reads of Glu's dormant HUD keys off-device. User decision 2 (ARCHITECTURE_DECISION.md
// "Desktop input"): J attack, K dash, L block, I charge, O potion, H dodge are the shipped ButtonInput.InputHandlerMouseKeyboard
// (no caller in the shipped IL); ButtonInput.Update now calls it off-Android (survey 3(b)). Its 12 key-read lines were rewritten
// by Inventory/tools/p5_touch_rewrite.py into `#if UNITY_ANDROID && !UNITY_EDITOR` <shipped Input line> `#else` <same line with
// EW2Keys> `#endif` pairs, so on desktop EW2Keys.GetKeyDown/GetKeyUp/GetKey are Input's own plus the harness seam below and the
// dialog rule. v2 (CD-004, review R3b-1 / R3b-13, 2026-11-13): the game's Back reads (Input.GetKey*(KeyCode.Escape), 18 lines in
// 16 files) go through EW2Keys too. Dialog rule: on a device an AJTUI AlertDialog has the window focus, so Unity sees no key or
// pad event while it is open, and the press that dismisses it (Back down + up) never reaches the game. Here: while
// AJTDesktopDialog.IsOpen every read returns false, and a key held when the dialog opens or closes stays swallowed until it is up
// (the frame of its release included), so the Escape that cancels a dialog does not also run the game's Back handler.
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using System.Collections.Generic;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class EW2Keys
	{
		public static bool GetKeyDown(KeyCode key)
		{
			if (Blocked(key)) return false;
			return Input.GetKeyDown(key);
		}

		public static bool GetKeyUp(KeyCode key)
		{
			if (Blocked(key)) return false;
			return Input.GetKeyUp(key);
		}

		public static bool GetKey(KeyCode key)
		{
			if (Blocked(key)) return false;
			return Input.GetKey(key);
		}

		// the dialog rule (header); also used by EW2Pad for pad buttons (KeyCode.JoystickNButtonM)
		static readonly HashSet<KeyCode> s_Swallow = new HashSet<KeyCode>();
		static readonly KeyCode[] s_All = (KeyCode[])System.Enum.GetValues(typeof(KeyCode));

		internal static bool Blocked(KeyCode key)
		{
			bool live = Input.GetKey(key) || Input.GetKeyUp(key);
			if (AJTDesktopDialog.IsOpen)
			{
				if (live) s_Swallow.Add(key);
				return true;
			}
			if (s_Swallow.Count == 0 || !s_Swallow.Contains(key)) return false;
			if (live) return true;
			s_Swallow.Remove(key);
			return false;
		}

		/// <summary>AJTDesktopDialog, when it opens or closes: every key held now stays swallowed until released.</summary>
		internal static void SwallowHeld()
		{
			foreach (KeyCode k in s_All)
				if (k != KeyCode.None && Input.GetKey(k)) s_Swallow.Add(k);
		}

	}
}
#endif
