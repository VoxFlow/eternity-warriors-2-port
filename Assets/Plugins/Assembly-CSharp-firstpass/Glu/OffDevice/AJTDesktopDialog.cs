// CD-004 (COMPAT_DEBT.md): desktop stand-in for the Android AlertDialogs of com.glu.plugins.AJTUI, with the shipped
// callback contract (AJTUI$5 = ShowAlert, AJTUI$10 = ShowExitPrompt, PROVEN from smali):
//  ShowAlert: buttons only when their label is non-empty; a click sends UnitySendMessage(gameObject, callback, which)
//    with Android's codes positive -1, negative -2, neutral -3; cancel (Back) sends "-2". One dialog at a time.
//  ShowExitPrompt: Exit (positive) finishes the activity = quits; Cancel (-2) or Back sends "-2" to the callback when
//    gameObject and callback are non-empty.
// On a device the dialog takes the Back key, so the game does not see it while a dialog is open; here Escape cancels the
// dialog and new exit prompts are ignored while one is open (INFERRED equivalent). Keys and pad buttons: EW2Keys dialog rule
// (v2 2026-11-13, review R3b-1): the game's key reads return false while a dialog is open, and keys held when it opens or
// closes (the cancelling Escape) stay swallowed until released; touch: EW2Touch rule 6.
using System;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public class AJTDesktopDialog : MonoBehaviour
	{
		const int Positive = -1, Negative = -2, Neutral = -3;

		static AJTDesktopDialog s_Instance;

		string m_Object, m_Callback, m_Title, m_Message, m_Pos, m_Neg, m_Neu;
		bool m_Exit;

		// v3 (2026-12-02, the user's PC play session: "the Unity drawn UI is out of place"): the dialog is drawn by the game's own
		// popup when a presenter is installed and can show it (Assembly-CSharp EW2DialogPopup: PopupManager.ShowPopup, the panel of
		// the game's own "Buy more?" questions); the presenter's buttons answer through GameAnswer. Unity's default GUI below stays
		// the fallback (no game popup yet, e.g. early boot). The contract (codes, Escape = cancel, one dialog) is unchanged.
		public static Func<string, string, string, string, string, bool> Present;
		public static Action Dismiss;
		bool m_GameDrawn;

		// EW2Touch rule 6 applies only to a dialog drawn here: the game's popup needs the finger
		public static bool BlocksTouch { get { return IsOpen && !(s_Instance != null && s_Instance.m_GameDrawn); } }

		// EW2Touch rule 8 (LP13-5): a dialog Unity draws here (the IMGUI fallback), not the game's popup and not a native Android dialog
		public static bool DrawnHere { get { return s_Instance != null && s_Instance.enabled && !s_Instance.m_GameDrawn; } }

		public static void GameAnswer(int which)
		{
			if (s_Instance != null && s_Instance.enabled && s_Instance.m_GameDrawn) s_Instance.Answer(which);
		}

		static AJTDesktopDialog Instance
		{
			get
			{
				if (s_Instance == null)
				{
					GameObject g = new GameObject("AJTDesktopDialog");
					DontDestroyOnLoad(g);
					s_Instance = g.AddComponent<AJTDesktopDialog>();
					s_Instance.enabled = false;
				}
				return s_Instance;
			}
		}

		public static void ShowAlert(string gameObjectName, string callbackName, string title, string message, string pos, string neg, string neu)
		{
			Instance.Open(false, gameObjectName, callbackName, title, message, pos, neg, neu);
		}

		public static void ShowExitPrompt(string gameObjectName, string callbackName, string title, string message, string exit, string cancel)
		{
			if (s_Instance != null && s_Instance.enabled && s_Instance.m_Exit) return;
			Instance.Open(true, gameObjectName, callbackName, title, message, exit, cancel, "");
		}

		// rule 6 of EW2Touch: while a dialog is open the game gets no touch (the device's AlertDialog window takes them)
		// on the Android build the dialogs are native (CD-004 v2, AJTAndroidDialog): IsOpen and the harness answer follow them
		public static bool IsOpen
		{
			get
			{
#if !UNITY_EDITOR && UNITY_ANDROID
				if (AJTAndroidDialog.IsOpen) return true;
#endif
				return s_Instance != null && s_Instance.enabled;
			}
		}


		public static void Cancel()
		{
			if (s_Instance != null) s_Instance.enabled = false;
		}

		void Open(bool exit, string go, string cb, string title, string msg, string pos, string neg, string neu)
		{
			m_Exit = exit; m_Object = go; m_Callback = cb; m_Title = title; m_Message = msg; m_Pos = pos; m_Neg = neg; m_Neu = neu;
			m_GameDrawn = Present != null && Present(title, msg, pos, neg, neu);
			enabled = true;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
			EW2Keys.SwallowHeld();
#endif
		}

		void Answer(int which)
		{
			enabled = false;
			if (m_GameDrawn)
			{
				m_GameDrawn = false;
				if (Dismiss != null) Dismiss();
			}
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
			EW2Keys.SwallowHeld();
#endif
			if (m_Exit)
			{
				if (which == Positive)
				{
					Application.Quit();
					return;
				}
				if (string.IsNullOrEmpty(m_Object) || string.IsNullOrEmpty(m_Callback)) return;
			}
			UnitySendMessage(m_Object, m_Callback, which.ToString());
		}

		// UnityPlayer.UnitySendMessage: find the GameObject by name, SendMessage(method, string).
		static void UnitySendMessage(string objectName, string method, string arg)
		{
			GameObject g = string.IsNullOrEmpty(objectName) ? null : GameObject.Find(objectName);
			if (g == null)
			{
				return;
			}
			g.SendMessage(method, arg);
		}

		void OnGUI()
		{
			GUI.depth = -1000;
			Event e = Event.current;
			if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
			{
				e.Use();
				Answer(Negative);
				return;
			}
			if (m_GameDrawn) return;   // v3: the game's popup draws it
			float w = Mathf.Min(Screen.width * 0.8f, 640f), h = Mathf.Min(Screen.height * 0.6f, 320f);
			Rect r = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
			GUI.Box(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none);
			GUILayout.BeginArea(r, m_Title ?? "", GUI.skin.window);
			GUILayout.FlexibleSpace();
			GUILayout.Label(m_Message ?? "");
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			if (!string.IsNullOrEmpty(m_Neg) && GUILayout.Button(m_Neg, GUILayout.Height(40))) Answer(Negative);
			if (!string.IsNullOrEmpty(m_Neu) && GUILayout.Button(m_Neu, GUILayout.Height(40))) Answer(Neutral);
			if (!string.IsNullOrEmpty(m_Pos) && GUILayout.Button(m_Pos, GUILayout.Height(40))) Answer(Positive);
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}
	}
}
