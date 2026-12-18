// PLATFORM_ADAPTER (P5 input, CD-012): mouse = touch finger 0 off-device. User decision 1 (ARCHITECTURE_DECISION.md
// "Desktop input"), design Reports/P5input/input_survey.md 3(a), implementation Reports/P5input/implementation.md.
// Every touch read of the game (24 reads on 21 lines in 9 files: EZGUI UIManager.PollTouchpad, Joystick.InputHandlerTouchScreen
// and the other Input.touch* readers) was rewritten by Inventory/tools/p5_touch_rewrite.py into the pair
//   #if UNITY_ANDROID && !UNITY_EDITOR  <shipped line: Input.touchCount ...>  #else  <same line: EW2Touch.touchCount ...>  #endif
// (+ a desktop-only `using EW2Touch = Glu.Plugins.OffDevice.EW2Touch;`), so the Android build compiles the shipped text (its DLLs
// were byte-identical to master's; since p6 (Inventory/tools/p6_android_desktop_sdk.py, EW2_DESKTOP_SDK) the Android build compiles this file too, and on a touch device rule 1 returns Input's touches unchanged), and every consumer
// off-device gets the phone's input stream: one finger, no hover. Checked by Inventory/tools/p5_input_check.py.
// Rules (desktop player and Editor):
//  1. Real touches win: while Input.touchCount > 0 (a Windows touchscreen) Input's touches are returned unchanged and no mouse
//     finger exists; a mouse finger that is down when the first real touch arrives is dropped (no Ended), and a mouse press made
//     while a real touch exists (Windows promotes touch to mouse) is ignored until the button is released.
//  2. Otherwise mouse button 0 is finger 0: Began on press, Moved when the position changed since the previous frame, Stationary
//     when not, Ended on release (that frame only, then no touch), Canceled when the window loses focus while it is down (the
//     press is then ignored until released). A press and release inside one frame give Began, then Ended the next frame.
//  3. One state per frame (Time.frameCount): every reader in a frame sees the same touch, as with Input. The state follows the
//     button state, so a frame in which nobody read the touch loses no press or release.
//  4. Fields: fingerId 0; position = mouse position clamped to the screen (a finger cannot leave it); rawPosition = position;
//     deltaPosition = position - the previous frame's position (0 on Began); deltaTime = unscaled seconds since the finger's last
//     reported change (0 on Began); tapCount 1; pressure 1; maximumPossiblePressure 1; type Direct. The game reads fingerId,
//     phase, position and deltaPosition only (grep, 2026-11-04).
//  5. Mouse buttons 1 and 2 and the wheel make no touch. GetTouch(i) with no touch i throws ArgumentException (the game indexes
//     below touchCount only).
//  6. (2026-11-12) While a desktop stand-in for an Android dialog is open (AJTDesktopDialog, CD-004) no finger exists: on a device
//     the AlertDialog's window takes every touch and the Unity view gets none. A finger that is down when the dialog opens is
//     Canceled (as the focus rule), and a press made while it is open is ignored until released, so the click that answers the
//     dialog never reaches the game. Found by the menus driver (menus4): the notification opt-in dialog let taps through.
//  7. (2026-12-02, CD-013 v3, the user's PC control schema: left click attacks in a fight) A claimer (Assembly-CSharp
//     EW2DesktopControls) may take a press as a game button instead of a finger: ClaimPress is asked once, when the press
//     starts, with its clamped position. A claimed press makes no touch until the button is released (as rule 1's ignored
//     press). ClaimedDown is true in the frame the claimed press started, ClaimedHeld while it is held. A dialog (rule 6) or a
//     real touch (rule 1) ends a claim.
//  8. (2026-12-08, LP13-5, CD-004 v4; design Reports/KBcensus_20261205/LP13_5_DIALOG_DESIGN.md revision 1) Rule 6 also covers REAL
//     touches, and is checked before rule 1. Since p6 the Android build reads touches through this file too (the rewrite's guard is
//     `#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK`; the "Android compiles the shipped text" note above is history), and
//     on a touch device every touch is real, so rule 1 returned them before rule 6 and a tap on a Unity-drawn dialog also reached
//     the game. Now, while a dialog is drawn by Unity here (AJTDesktopDialog.DrawnHere: not the game's popup, and not a native
//     Android dialog, whose window takes its own touches), a real finger that goes down is hidden from the game until its own
//     Ended / Canceled (or until it is gone), so after the dialog the game never sees a Moved or Ended without its Began. A finger
//     the game already saw runs to its own end (INFERRED from Android's per-window gesture routing: a window added above does not
//     cancel the gesture of the window that got the down; to confirm on the tablet with the native Gifting dialog). A Began always
//     starts a new finger (Android reuses ids; an end nobody polled must not keep a new tap hidden). Unity's own GUI (the dialog's
//     buttons) reads Unity's event stream, not this file, so it still gets the tap. Not covered: game code reading the mouse
//     directly (PvPRankController.cs:357 GetMouseButtonUp, gated by its own press). Without such a dialog and with no hidden
//     finger, Input's touches are returned unchanged (as before).
// Harness seam (EW2_HARNESS / development / Editor only): EW2InputHarness can own the pointer for a run (the real mouse is then
// ignored; rule 2 without the focus rule).
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using System;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class EW2Touch
	{
		static int s_Frame = -1;
		static bool s_Real;        // this frame: Input's real touches are returned
		static bool s_Has;         // this frame: the mouse finger exists
		static Touch s_Touch;
		static bool s_Down;        // the mouse finger is down (Began .. before Ended/Canceled)
		static bool s_PendingEnd;  // pressed and released inside one frame: Ended next frame
		static bool s_Ignore;      // a press that is not a finger (rule 1, rule 2 Canceled): ignored until released
		static Vector2 s_Last;
		static float s_LastChange;

		// rule 8: this frame's real touches after the dialog filter; the fingers the game saw last frame; fingers hidden until they end
		static Touch[] s_RealBuf = new Touch[10];
		static int s_RealN;
		static readonly System.Collections.Generic.List<int> s_Visible = new System.Collections.Generic.List<int>();
		static readonly System.Collections.Generic.List<int> s_Hidden = new System.Collections.Generic.List<int>();
		static readonly System.Collections.Generic.List<int> s_Seen = new System.Collections.Generic.List<int>();

		// rule 7: the claim of a press as a game button
		public static Func<Vector2, bool> ClaimPress;
		static bool s_Claimed;     // the current ignored press is a claimed one
		static int s_ClaimFrame = -1;
		public static bool ClaimedDown { get { Poll(); return s_ClaimFrame == Time.frameCount; } }
		public static bool ClaimedHeld { get { Poll(); return s_Claimed && s_Ignore; } }


		public static int touchCount
		{
			get
			{
				Poll();
				return s_Real ? s_RealN : (s_Has ? 1 : 0);
			}
		}

		public static Touch[] touches
		{
			get
			{
				Poll();
				if (s_Real)
				{
					Touch[] r = new Touch[s_RealN];   // a new array per read, as Input.touches
					System.Array.Copy(s_RealBuf, r, s_RealN);
					return r;
				}
				return s_Has ? new Touch[] { s_Touch } : new Touch[0];
			}
		}

		public static Touch GetTouch(int index)
		{
			Poll();
			if (s_Real)
			{
				if (index < 0 || index >= s_RealN) throw new ArgumentException("EW2Touch: no touch " + index);
				return s_RealBuf[index];
			}
			if (!s_Has || index != 0) throw new ArgumentException("EW2Touch: no touch " + index);
			return s_Touch;
		}

		static void Poll()
		{
			if (s_Frame == Time.frameCount) return;
			s_Frame = Time.frameCount;
			s_Has = false;
			bool held, pressed, released, focusRule = true;
			Vector2 pos;
			{
				held = Input.GetMouseButton(0);
				pressed = Input.GetMouseButtonDown(0);
				released = Input.GetMouseButtonUp(0);
				pos = Input.mousePosition;
			}
			int real;
			{
				real = Input.touchCount;
				if (real > s_RealBuf.Length) s_RealBuf = new Touch[real];
				for (int i = 0; i < real; i++) s_RealBuf[i] = Input.GetTouch(i);
			}
			s_RealN = FilterReal(s_RealBuf, real, AJTDesktopDialog.DrawnHere);
			s_Real = real > 0;
			if (s_Real)
			{
				s_Down = s_PendingEnd = s_Claimed = false;
				s_Ignore = held || pressed;
				return;
			}
#if UNITY_5_3_OR_NEWER
			float now0 = Time.unscaledTime;
#else
			float now0 = Time.realtimeSinceStartup;
#endif
			if (AJTDesktopDialog.BlocksTouch)   // v3 (CD-004 v3): a dialog drawn by the game's own popup takes the finger
			{
				s_Claimed = false;
				if (s_Down)
				{
					s_Down = s_PendingEnd = false;
					s_Ignore = held;
					Set(TouchPhase.Canceled, s_Last, Vector2.zero, now0 - s_LastChange);
					return;
				}
				s_Ignore = s_Ignore || held || pressed;
				return;
			}
			if (s_Ignore)
			{
				if (held) return;
				s_Ignore = s_Claimed = false;
				if (!pressed) return;
			}
			pos.x = Mathf.Clamp(pos.x, 0f, Mathf.Max(0, Screen.width - 1));
			pos.y = Mathf.Clamp(pos.y, 0f, Mathf.Max(0, Screen.height - 1));
#if UNITY_5_3_OR_NEWER
			float now = Time.unscaledTime;
#else
			float now = Time.realtimeSinceStartup; // Unity 4.2 (EW-2-Ref421): no unscaledTime; the same real clock
#endif
			if (s_PendingEnd)
			{
				s_PendingEnd = s_Down = false;
				Set(TouchPhase.Ended, s_Last, Vector2.zero, now - s_LastChange);
				return;
			}
			if (!s_Down)
			{
				if (!held && !pressed) return;
				// rule 7: a claimed press is a game button, not a finger (no Began); held, it is ignored like rule 1's
				bool mayClaim = true;
				if (mayClaim && ClaimPress != null && ClaimPress(pos))
				{
					s_Claimed = true;
					s_ClaimFrame = Time.frameCount;
					s_Ignore = held;
					return;
				}
				s_Down = true;
				s_PendingEnd = !held;
				s_Last = pos;
				s_LastChange = now;
				Set(TouchPhase.Began, pos, Vector2.zero, 0f);
				return;
			}
#if UNITY_5_3_OR_NEWER
			if (focusRule && !Application.isFocused)
#else
			if (false) // Unity 4.2 (EW-2-Ref421): no Application.isFocused; the reference is driven by the harness pointer only
#endif
			{
				s_Down = false;
				s_Ignore = held;
				Set(TouchPhase.Canceled, s_Last, Vector2.zero, now - s_LastChange);
				return;
			}
			Vector2 d = pos - s_Last;
			float dt = now - s_LastChange;
			if (!held || released)
			{
				s_Down = false;
				Set(TouchPhase.Ended, pos, d, dt);
			}
			else if (d != Vector2.zero)
			{
				Set(TouchPhase.Moved, pos, d, dt);
			}
			else
			{
				Set(TouchPhase.Stationary, pos, d, dt);
				return;
			}
			s_Last = pos;
			s_LastChange = now;
		}

		// rule 8 on one frame's real touches (compacted in place; returns how many the game sees). Kept free of Input so the self-test
		// can drive it with made-up frames (EW2SelfTest "touchfilter.*").
		internal static int FilterReal(Touch[] t, int n, bool blocks)
		{
			s_Seen.Clear();
			int k = 0;
			for (int i = 0; i < n; i++)
			{
				Touch x = t[i];
				int id = x.fingerId;
				s_Seen.Add(id);
				bool ends = x.phase == TouchPhase.Ended || x.phase == TouchPhase.Canceled;
				if (x.phase == TouchPhase.Began) { s_Hidden.Remove(id); s_Visible.Remove(id); }   // a new finger, whatever the id did before
				if (s_Hidden.Contains(id))
				{
					if (ends) s_Hidden.Remove(id);
					continue;
				}
				if (blocks && !s_Visible.Contains(id))   // went down during the dialog: never seen by the game
				{
					if (!ends) s_Hidden.Add(id);
					continue;
				}
				t[k++] = x;                              // the game saw it before the dialog: it runs to its own end
			}
			for (int i = s_Hidden.Count - 1; i >= 0; i--)
				if (!s_Seen.Contains(s_Hidden[i])) s_Hidden.RemoveAt(i);   // gone without an end
			s_Visible.Clear();
			for (int i = 0; i < k; i++)
				if (t[i].phase != TouchPhase.Ended && t[i].phase != TouchPhase.Canceled) s_Visible.Add(t[i].fingerId);
			return k;
		}


		static void Set(TouchPhase phase, Vector2 pos, Vector2 delta, float dt)
		{
#if UNITY_5_3_OR_NEWER
			Touch t = new Touch();
			t.fingerId = 0;
			t.position = pos;
			t.rawPosition = pos;
			t.deltaPosition = delta;
			t.deltaTime = dt;
			t.tapCount = 1;
			t.phase = phase;
			t.pressure = 1f;
			t.maximumPossiblePressure = 1f;
			t.type = TouchType.Direct;
			s_Touch = t;
#else
			// Unity 4.2 (EW-2-Ref421): Touch is read-only; its private fields (UnityEngine 4.2.1: m_FingerId, m_Position,
			// m_PositionDelta, m_TimeDelta, m_TapCount, m_Phase) are written on a boxed copy
			object b = new Touch();
			System.Type tt = typeof(Touch);
			const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
			tt.GetField("m_FingerId", F).SetValue(b, 0);
			tt.GetField("m_Position", F).SetValue(b, pos);
			tt.GetField("m_PositionDelta", F).SetValue(b, delta);
			tt.GetField("m_TimeDelta", F).SetValue(b, dt);
			tt.GetField("m_TapCount", F).SetValue(b, 1);
			tt.GetField("m_Phase", F).SetValue(b, phase);
			s_Touch = (Touch)b;
#endif
			s_Has = true;
		}
	}
}
#endif
