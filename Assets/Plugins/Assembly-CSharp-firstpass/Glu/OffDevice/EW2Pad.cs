// PLATFORM_ADAPTER (P5 input, CD-014, follow-up of CD-007): the shipped single-pad design off-Android. User decision 5
// (ARCHITECTURE_DECISION.md "Desktop input"), survey Reports/P5input/input_survey.md 1.6 and 3(b).
// On a device AndroidInputManager.RefreshDevices builds its AndroidJoystick list from the Android player's Java InputDevice
// queries, and AndroidJoystick reads InputManager rows named after the Android axis order and AndroidButton values. Off Android
// (CD-007: no Java player) this class supplies the two device-specific pieces, and everything after them is the shipped code
// unchanged (GamePadManager, GamePadInputMappings_pve/pvp, IGMPadCtrlManager, HandControl, pad HUD, tutorials):
//  - device list: one AndroidJoystick per non-empty Input.GetJoystickNames() entry, in slot order, deviceId = its list index
//    (as on Android: the index in the Java list). Windows keeps an empty name for an unplugged slot, so the count the shipped
//    rescan compares with is the non-empty count (ConnectedCount), not GetJoystickNames().Length.
//  - button/axis table: AndroidButton -> the shipped row "Joystick <deviceId+1> Button <n>" (positiveButton "joystick button <n>"),
//    AndroidAxis -> the shipped row "Joystick <deviceId+1> Axis <n>" times a sign, so the rows' dead zone, gravity and invert apply
//    as shipped. The game reads A/B/X/Y/TL/TR/START and AXIS_X/Y/HAT_X/HAT_Y of pad 1 only; every other entry is unmapped
//    (decision 4: Back/Select unmapped; decision 5: no triggers, right stick or extra pads).
// MEASUREMENT OPEN (FLAGGED, do not change without it): the desktop numbers are Unity's Windows XInput numbering in the old Input
// Manager as documented (INFERRED, not measured): buttons A 0, B 1, X 2, Y 3, LB 4, RB 5, Start 7; axes X 1, Y 2 (up negative raw,
// the shipped row "Axis 2" inverts it to up positive), D-pad X 6, D-pad Y 7. The shipped row "Joystick 1 Axis 6" is inverted (it
// was Android's HAT_Y); read for an XInput D-pad X it would make right negative. Whether that happens is UNMEASURED, so the sign
// stays the single table value HatXSign = +1 (the shipped row applied unchanged) until the probe run measures it:
//   EW2.exe -ew2input <script with "padprobe 30"> with a real XInput pad: press D-pad right, then up, then A, B, X, Y, LB, RB,
//   Start; the log lines give the raw row values and the button numbers. GamePadManager expects right and up positive
//   (HandleAndroidJoystickInput, threshold 0.3). If D-pad right reads negative through "Joystick 1 Axis 6", set HatXSign = -1.
// Harness seam (EW2_HARNESS / development / Editor only): EW2InputHarness can connect a virtual pad, which is then the only device
// and whose buttons/axes are given after the table (AndroidJoystick values).
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class EW2Pad
	{
		// FLAGGED, UNMEASURED: sign applied to the shipped (inverted) row "Joystick N Axis 6" read as the D-pad X axis. See the header.
		public const float HatXSign = 1f;

		static readonly AndroidButton[] s_Buttons = { AndroidButton.BUTTON_A, AndroidButton.BUTTON_B, AndroidButton.BUTTON_X,
			AndroidButton.BUTTON_Y, AndroidButton.BUTTON_TL, AndroidButton.BUTTON_TR, AndroidButton.BUTTON_START };
		static readonly int[] s_ButtonNumbers = { 0, 1, 2, 3, 4, 5, 7 };
		static readonly AndroidAxis[] s_Axes = { AndroidAxis.AXIS_X, AndroidAxis.AXIS_Y, AndroidAxis.AXIS_HAT_X, AndroidAxis.AXIS_HAT_Y };
		static readonly int[] s_AxisNumbers = { 1, 2, 6, 7 };
		static readonly float[] s_AxisSigns = { 1f, 1f, HatXSign, 1f };

		/// <summary>The desktop button number for an AndroidButton, or -1 when unmapped.</summary>
		public static int ButtonNumber(AndroidButton button)
		{
			int i = System.Array.IndexOf(s_Buttons, button);
			return i < 0 ? -1 : s_ButtonNumbers[i];
		}

		/// <summary>The shipped row axis number for an AndroidAxis (0 when unmapped) and its sign.</summary>
		public static int AxisNumber(AndroidAxis axis, out float sign)
		{
			int i = System.Array.IndexOf(s_Axes, axis);
			sign = i < 0 ? 0f : s_AxisSigns[i];
			return i < 0 ? 0 : s_AxisNumbers[i];
		}

		// second review 2026-12-02 (S15): the Input Manager row names, built once per (pad, number) instead of on every read; the same
		// strings ("Joystick <deviceId+1> Axis <n>" / "... Button <n>"), so the same rows are read
		const int kCachedPads = 8;
		static readonly string[,] s_AxisRows = new string[kCachedPads, 11], s_ButtonRows = new string[kCachedPads, 20];

		static string AxisRow(int deviceId, int n)
		{
			if (deviceId < 0 || deviceId >= kCachedPads || n < 0 || n > 10) return "Joystick " + (deviceId + 1) + " Axis " + n;
			return s_AxisRows[deviceId, n] ?? (s_AxisRows[deviceId, n] = "Joystick " + (deviceId + 1) + " Axis " + n);
		}

		static string ButtonRow(int deviceId, int n)
		{
			if (deviceId < 0 || deviceId >= kCachedPads || n < 0 || n >= 20) return "Joystick " + (deviceId + 1) + " Button " + n;
			return s_ButtonRows[deviceId, n] ?? (s_ButtonRows[deviceId, n] = "Joystick " + (deviceId + 1) + " Button " + n);
		}

		public static float GetAxis(int deviceId, AndroidAxis axis, bool raw)
		{
			float sign;
			int n = AxisNumber(axis, out sign);
			if (n == 0) return 0f;
			string row = AxisRow(deviceId, n);
			return sign * (raw ? Input.GetAxisRaw(row) : Input.GetAxis(row));
		}

		public static bool GetButtonDown(int deviceId, AndroidButton button)
		{
			int n = ButtonNumber(button);
			if (n >= 0 && deviceId >= 0 && deviceId < 8 && EW2Keys.Blocked((KeyCode)((int)KeyCode.Joystick1Button0 + 20 * deviceId + n))) return false; // dialog rule (EW2Keys)
			return n >= 0 && Input.GetButtonDown(ButtonRow(deviceId, n));
		}

		public static bool GetButtonUp(int deviceId, AndroidButton button)
		{
			int n = ButtonNumber(button);
			if (n >= 0 && deviceId >= 0 && deviceId < 8 && EW2Keys.Blocked((KeyCode)((int)KeyCode.Joystick1Button0 + 20 * deviceId + n))) return false; // dialog rule (EW2Keys)
			return n >= 0 && Input.GetButtonUp(ButtonRow(deviceId, n));
		}

		/// <summary>Connected pads: the non-empty names of Input.GetJoystickNames() (the harness pad alone while connected).</summary>
		public static List<string> ConnectedNames()
		{
			List<string> names = new List<string>();
			foreach (string n in Input.GetJoystickNames())
				if (!string.IsNullOrEmpty(n)) names.Add(n);
			return names;
		}

		public static int ConnectedCount()
		{
			// S15: counted without building the list (the same non-empty names ConnectedNames keeps)
			int c = 0;
			foreach (string n in Input.GetJoystickNames())
				if (!string.IsNullOrEmpty(n)) c++;
			return c;
		}

		/// <summary>AndroidInputManager.RefreshDevices off Android: the shipped list, built from the connected pads.</summary>
		public static void RefreshDevices(List<AndroidJoystick> list)
		{
			List<string> names = ConnectedNames();
			list.Clear();
			if (names.Count == 0)
			{
				Debug.Log("No Joysticks/Gamepads connected");
				return;
			}
			int[] axes = new int[s_Axes.Length];
			for (int i = 0; i < axes.Length; i++) axes[i] = (int)s_Axes[i];
			StringBuilder s = new StringBuilder("EW2Pad: desktop joysticks (CD-014, HatXSign " + HatXSign + "):\n");
			foreach (string n in names)
			{
				s.Append("\tJoystick " + list.Count + " (" + n + ")\n");
				list.Add(new AndroidJoystick(n, list.Count, axes));
			}
			Debug.Log(s.ToString());
		}

	}
}
#endif
