// CD-004 v3 (PLATFORM_ADAPTER, desktop; the user's PC play session 2026-12-02: "the Unity drawn UI is out of place"): the presenter
// of AJTDesktopDialog (the desktop stand-in for the Android AJTUI AlertDialogs). It draws the dialog with the game's own popup,
// PopupManager.ShowPopup, as the game asks its own questions (PopupManager.ShowHcNotEnough: positive left, negative right, a
// neutral button in the middle, the title above). Its buttons answer through AJTDesktopDialog.GameAnswer with Android's codes
// (positive -1, negative -2, neutral -3), so the shipped callback contract is unchanged. No PopupManager in the scene (early
// boot): the presenter declines and AJTDesktopDialog draws its fallback.
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using Glu.Plugins.OffDevice;
using UnityEngine;

public class EW2DialogPopup : MonoBehaviour
{
	static EW2DialogPopup s_Target;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	static void Install()
	{
		AJTDesktopDialog.Present = Present;
		AJTDesktopDialog.Dismiss = Dismiss;
	}

	static bool Present(string title, string message, string pos, string neg, string neu)
	{
		PopupManager pm = PopupManager.Instance;
		if (pm == null) return false;
		if (s_Target == null)
		{
			GameObject g = new GameObject("EW2DialogPopup");
			DontDestroyOnLoad(g);
			s_Target = g.AddComponent<EW2DialogPopup>();
		}
		ButtonConfig left = Button(pos, "OnPositive"), mid = Button(neu, "OnNeutral"), right = Button(neg, "OnNegative");
		if (mid == null && (left == null) != (right == null))
		{
			// one button: in the middle, as the game's own one-button popups (GeneralPopupControl's action button)
			mid = left ?? right;
			left = right = null;
		}
		pm.ShowPopup(title ?? string.Empty, message ?? string.Empty, string.Empty, string.Empty, null, left, mid, right, null);
		return true;
	}

	static ButtonConfig Button(string text, string method)
	{
		if (string.IsNullOrEmpty(text)) return null;
		ButtonConfig b = new ButtonConfig();
		b._text = text;
		b.script = s_Target;
		b._method = method;
		return b;
	}

	static void Dismiss()
	{
		PopupManager pm = PopupManager.Instance;
		if (pm != null) pm.Close();
	}

	void OnPositive() { AJTDesktopDialog.GameAnswer(-1); }

	void OnNegative() { AJTDesktopDialog.GameAnswer(-2); }

	void OnNeutral() { AJTDesktopDialog.GameAnswer(-3); }
}
#endif
