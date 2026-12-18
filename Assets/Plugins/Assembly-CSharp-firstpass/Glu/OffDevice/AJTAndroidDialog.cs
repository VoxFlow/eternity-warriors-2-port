// CD-004 v2 (COMPAT_DEBT.md, 2026-12-01): the port's ANDROID build shows Glu's alerts, exit prompt and toasts as native Android UI,
// as the shipped com.glu.plugins.AJTUI did (the PC build keeps the Unity-drawn AJTDesktopDialog). The user saw the original ask
// for notifications in a native dialog where the port drew one in Unity. Semantics from the shipped smali (PROVEN, read 2026-12-01):
//  ShowAlert (AJTUI + AJTUI$5): returns at once when an alert is already showing (static singleAlert); on the UI thread
//    new AlertDialog.Builder(currentActivity).create(); setTitle; setMessage; setOnCancelListener; setButton(-1 / -2 / -3) only
//    for a non-null, non-empty label; show(); singleAlert = it; THEN setOnShowListener (after show(), so it never fires for that
//    dialog: kept, order and all). Click (AJTUI$5$1): UnityPlayer.UnitySendMessage(gameObject, callback, Integer.toString(which));
//    dismiss(); singleAlert = null. Cancel / Back (AJTUI$5$2): the same with "-2".
//  ShowExitPrompt (AJTUI$10): Builder(currentActivity).create(); title / message / Exit / Cancel from the app's string resources
//    exit_prompt_*; NOT the singleAlert (two exit prompts can stack, as shipped); click (AJTUI$10$1): which -1 -> finish(); then,
//    when gameObject and callback are non-empty, UnitySendMessage(..., which); cancel (AJTUI$10$2) sends "-2" the same way.
//  CancelAlert (AJTUI$9): on the UI thread, d = singleAlert; singleAlert = null; if d != null d.cancel() (which fires the cancel
//    listener: "-2" is sent, as shipped).
//  ShowToast (AJTUI + AJTUI$2): if currentActivity != null, on the UI thread Toast.makeText(activity, message, 1 = LENGTH_LONG).show().
// v4 (2026-12-08, LP13-5, design Reports/KBcensus_20261205/LP13_5_DIALOG_DESIGN.md revision 1): ShowGifting, the shipped
//   GiftingActivity error alert (GiftingActivity.ShowErrorAlert + $5 + $6, PROVEN smali): no title, the message, one neutral button
//   "OK" (a literal); OK finishes the activity and Back (keyCode 4) dismisses it and finishes it, and the activity's onDestroy sends
//   UnitySendMessage(<plugins object>, "HandleGiftingClosed", ""). Here: OK click or cancel (Back; outside taps do not cancel, so a
//   cancel is Back) sends HandleGiftingClosed once; the legacy dialog theme the shipped activity's Theme.NoTitleBar.Fullscreen gave
//   (AlertDialog.THEME_TRADITIONAL). Not reproduced (recorded): GiftingActivity itself, an opaque fullscreen page (title and a
//   spinner) that covered the game and paused Unity (OnApplicationPause true / false); the alert shows over the game instead.
//   Open counts are exception-safe: counted only with an activity, decremented by the dialog's dismiss listener (set before show)
//   or by the failure path; ShowExitPrompt got the same fix.
// v5 (2026-12-11, the user on phone B: "match the look"): ShowAlert and ShowExitPrompt build with AlertDialog.THEME_DEVICE_DEFAULT_DARK.
//   The shipped manifest sets no theme on the application or any game activity and targets SDK 16, so Android gives the activity
//   Theme.DeviceDefault (dark) and its alerts the dark device-default dialog (PROVEN: aapt2 manifest dump; the original's opt-in seen
//   dark on phone B, a project report). The port's activity theme is Unity 6's light one, so the plain Builder
//   gave a light dialog. v4's note ("the original's old targetSdk gave the legacy theme") was wrong for these two.
// Not the same (platform): the exit prompt's strings come from the port's android_strings text (the same text as the shipped
// res/values strings), not Android resources.
#if !UNITY_EDITOR && UNITY_ANDROID
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class AJTAndroidDialog
	{
		static readonly object s_Lock = new object();
		static AndroidJavaObject s_Single;   // AJTUI.singleAlert
		static int s_ExitOpen;               // exit prompts showing (no singleAlert for them, as shipped)
		static int s_PlainOpen;              // v4: SDK dialogs that were not AJTUI's (the Gifting error alert)
		static readonly System.Collections.Generic.List<AndroidJavaObject> s_Plain = new System.Collections.Generic.List<AndroidJavaObject>();   // v4: shown ones, newest last (harness answer)

		public static bool IsOpen { get { lock (s_Lock) return s_Single != null || s_ExitOpen > 0 || s_PlainOpen > 0; } }

		static AndroidJavaObject Activity()
		{
			using (AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				return up.GetStatic<AndroidJavaObject>("currentActivity");
		}

		static void UnitySendMessage(string obj, string method, string arg)
		{
			using (AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				up.CallStatic("UnitySendMessage", obj, method, arg);
		}

		static void OnUiThread(AndroidJavaObject act, AndroidJavaRunnable r)
		{
			act.Call("runOnUiThread", r);
		}

		class AlertClick : AndroidJavaProxy
		{
			readonly string m_Obj, m_Cb;
			public AlertClick(string obj, string cb) : base("android.content.DialogInterface$OnClickListener") { m_Obj = obj; m_Cb = cb; }
			void onClick(AndroidJavaObject dialog, int which)
			{
				UnitySendMessage(m_Obj, m_Cb, which.ToString());
				dialog.Call("dismiss");
				lock (s_Lock) s_Single = null;
			}
		}

		class AlertCancel : AndroidJavaProxy
		{
			readonly string m_Obj, m_Cb;
			public AlertCancel(string obj, string cb) : base("android.content.DialogInterface$OnCancelListener") { m_Obj = obj; m_Cb = cb; }
			void onCancel(AndroidJavaObject dialog)
			{
				UnitySendMessage(m_Obj, m_Cb, "-2");
				lock (s_Lock) s_Single = null;
			}
		}

		// AJTUI$1: focus the negative button; set after show() as shipped, so it does not run for the dialog it is set on
		class FocusNegative : AndroidJavaProxy
		{
			public FocusNegative() : base("android.content.DialogInterface$OnShowListener") { }
			void onShow(AndroidJavaObject dialog)
			{
				using (AndroidJavaObject b = dialog.Call<AndroidJavaObject>("getButton", -2))
				{
					if (b == null) return;
					b.Call("setFocusable", true);
					b.Call("setFocusableInTouchMode", true);
					b.Call<bool>("requestFocus");
				}
			}
		}

		class ExitClick : AndroidJavaProxy
		{
			readonly string m_Obj, m_Cb;
			public ExitClick(string obj, string cb) : base("android.content.DialogInterface$OnClickListener") { m_Obj = obj; m_Cb = cb; }
			void onClick(AndroidJavaObject dialog, int which)
			{
				if (which == -1)
					using (AndroidJavaObject act = Activity()) act.Call("finish");
				if (!string.IsNullOrEmpty(m_Obj) && !string.IsNullOrEmpty(m_Cb)) UnitySendMessage(m_Obj, m_Cb, which.ToString());
			}
		}

		class ExitCancel : AndroidJavaProxy
		{
			readonly string m_Obj, m_Cb;
			public ExitCancel(string obj, string cb) : base("android.content.DialogInterface$OnCancelListener") { m_Obj = obj; m_Cb = cb; }
			void onCancel(AndroidJavaObject dialog)
			{
				if (!string.IsNullOrEmpty(m_Obj) && !string.IsNullOrEmpty(m_Cb)) UnitySendMessage(m_Obj, m_Cb, "-2");
			}
		}

		// v4: the open count of an exit prompt or a plain dialog falls exactly once, when the dialog is dismissed (by a button, Back or
		// a cancel); set before show(), so a dialog that shows always has it
		class CountDown : AndroidJavaProxy
		{
			readonly bool m_Exit;
			public CountDown(bool exit) : base("android.content.DialogInterface$OnDismissListener") { m_Exit = exit; }
			void onDismiss(AndroidJavaObject dialog)
			{
				lock (s_Lock)
				{
					if (m_Exit) { if (s_ExitOpen > 0) s_ExitOpen--; }
					else
					{
						if (s_PlainOpen > 0) s_PlainOpen--;
						for (int i = s_Plain.Count - 1; i >= 0; i--)
							if (s_Plain[i].Call<bool>("equals", dialog)) { s_Plain.RemoveAt(i); break; }
					}
				}
			}
		}

		// v4: the Gifting error alert's end (OK click, or Back = cancel): HandleGiftingClosed once, as the activity's onDestroy sent it
		sealed class GiftingState { public string Obj; public bool Sent; }

		class GiftingEnd : AndroidJavaProxy
		{
			readonly GiftingState m_State;   // shared by the click and the cancel listener of one dialog (both run on the UI thread)
			public GiftingEnd(string iface, GiftingState state) : base(iface) { m_State = state; }
			void Send()
			{
				if (m_State.Sent) return;
				m_State.Sent = true;
				if (!string.IsNullOrEmpty(m_State.Obj)) UnitySendMessage(m_State.Obj, "HandleGiftingClosed", "");
			}
			void onClick(AndroidJavaObject dialog, int which) { Send(); dialog.Call("dismiss"); }
			void onCancel(AndroidJavaObject dialog) { Send(); }
		}

		static AndroidJavaObject Build(AndroidJavaObject act, string title, string message)
		{
			// v5: 4 = AlertDialog.THEME_DEVICE_DEFAULT_DARK, the theme the shipped dialogs got (see the header)
			using (AndroidJavaObject b = new AndroidJavaObject("android.app.AlertDialog$Builder", act, 4))
			{
				AndroidJavaObject d = b.Call<AndroidJavaObject>("create");
				d.Call("setTitle", title ?? "");   // null and "" both leave the title area hidden
				d.Call("setMessage", message ?? "");
				return d;
			}
		}

		public static void ShowAlert(string obj, string cb, string title, string message, string pos, string neg, string neu)
		{
			lock (s_Lock) if (s_Single != null) return;
			AndroidJavaObject act = Activity();
			if (act == null) return;
			OnUiThread(act, () =>
			{
				AndroidJavaObject d = Build(act, title, message);
				AlertClick click = new AlertClick(obj, cb);
				d.Call("setOnCancelListener", new AlertCancel(obj, cb));
				if (!string.IsNullOrEmpty(pos)) d.Call("setButton", -1, pos, click);
				if (!string.IsNullOrEmpty(neg)) d.Call("setButton", -2, neg, click);
				if (!string.IsNullOrEmpty(neu)) d.Call("setButton", -3, neu, click);
				d.Call("show");
				lock (s_Lock) s_Single = d;
				d.Call("setOnShowListener", new FocusNegative());
			});
		}

		public static void ShowExitPrompt(string obj, string cb, string title, string message, string exit, string cancel)
		{
			AndroidJavaObject act = Activity();
			if (act == null) return;
			lock (s_Lock) s_ExitOpen++;
			try
			{
				OnUiThread(act, () =>
				{
					try
					{
						AndroidJavaObject d = Build(act, title, message);
						ExitClick click = new ExitClick(obj, cb);
						d.Call("setOnCancelListener", new ExitCancel(obj, cb));
						d.Call("setOnDismissListener", new CountDown(true));
						d.Call("setButton", -1, exit, click);
						d.Call("setButton", -2, cancel, click);
						d.Call("show");
					}
					catch (System.Exception) { lock (s_Lock) if (s_ExitOpen > 0) s_ExitOpen--; }   // v4: never shown, never counted
				});
			}
			catch (System.Exception) { lock (s_Lock) if (s_ExitOpen > 0) s_ExitOpen--; }
		}

		// v4 (LP13-5): the shipped Gifting error alert (see the header); target = the plugins GameObject Gifting.Launch named
		public static void ShowGifting(string target, string message)
		{
			AndroidJavaObject act = Activity();
			if (act == null) return;
			lock (s_Lock) s_PlainOpen++;
			try
			{
				OnUiThread(act, () =>
				{
					AndroidJavaObject shown = null;
					try
					{
						AndroidJavaObject d;
						using (AndroidJavaObject b = new AndroidJavaObject("android.app.AlertDialog$Builder", act, 1))   // 1 = THEME_TRADITIONAL
							d = b.Call<AndroidJavaObject>("create");
						d.Call("setMessage", message ?? "");
						GiftingState st = new GiftingState { Obj = target };
						d.Call("setButton", -3, "OK", new GiftingEnd("android.content.DialogInterface$OnClickListener", st));
						d.Call("setOnCancelListener", new GiftingEnd("android.content.DialogInterface$OnCancelListener", st));
						d.Call("setCanceledOnTouchOutside", false);
						d.Call("setOnDismissListener", new CountDown(false));
						lock (s_Lock) s_Plain.Add(d);
						shown = d;
						d.Call("show");
					}
					catch (System.Exception)
					{
						lock (s_Lock) { if (s_PlainOpen > 0) s_PlainOpen--; if (shown != null) s_Plain.Remove(shown); }
					}
				});
			}
			catch (System.Exception) { lock (s_Lock) if (s_PlainOpen > 0) s_PlainOpen--; }
		}

		public static void CancelAlert()
		{
			AndroidJavaObject act = Activity();
			if (act == null) return;
			OnUiThread(act, () =>
			{
				AndroidJavaObject d;
				lock (s_Lock) { d = s_Single; s_Single = null; }
				if (d != null) d.Call("cancel");
			});
		}

		public static void ShowToast(string message)
		{
			AndroidJavaObject act = Activity();
			if (act == null) return;
			OnUiThread(act, () =>
			{
				using (AndroidJavaClass t = new AndroidJavaClass("android.widget.Toast"))
				using (AndroidJavaObject toast = t.CallStatic<AndroidJavaObject>("makeText", act, message, 1))
					toast.Call("show");
			});
		}

	}
}
#endif
