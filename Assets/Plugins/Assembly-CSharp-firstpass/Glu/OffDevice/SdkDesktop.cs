// CD-008 (COMPAT_DEBT.md), PLATFORM_ADAPTER: desktop results of the Glu SDK Java bindings that need more than a constant
// or a no-op. Each binding keeps its shipped body under `#if UNITY_ANDROID && !UNITY_EDITOR` and calls this from `#else`.
// Source = the P5e contracts: Reports/P5e/contract_ads_stats.md (VideoAds.Launch, Gifting.Launch),
// Reports/P5e/contract_social.md (PlayGameServices API_ShowAchievements / API_ShowLeaderboards),
// Reports/P5e/contract_wallet_iap.md (AndroidInAppPurchase.InitCore, ANotificationManager IsEnabled / SetEnabled).
// Compiled only off-device. Dialogs use the CD-004 AJTDesktopDialog and the APK strings (AJTDesktop.GetString).
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using System.Collections;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public class SdkDesktop : MonoBehaviour
	{
		static SdkDesktop s_Instance;
		static string s_GiftingObject;

		// Receiver of the AJTDesktopDialog answers (the dialog answers by UnitySendMessage to a GameObject name).
		static SdkDesktop Instance
		{
			get
			{
				if (s_Instance == null)
				{
					GameObject g = new GameObject("SdkDesktop");
					DontDestroyOnLoad(g);
					s_Instance = g.AddComponent<SdkDesktop>();
				}
				return s_Instance;
			}
		}

		static string Str(string key)
		{
			return AJTDesktop.GetString(key, new string[0]);
		}

		// UnityPlayer.UnitySendMessage: find the GameObject by name, SendMessage(method, string).
		public static void UnitySendMessage(string objectName, string method, string arg)
		{
			GameObject g = string.IsNullOrEmpty(objectName) ? null : GameObject.Find(objectName);
			if (g == null)
			{
				return;
			}
			g.SendMessage(method, arg);
		}

		// A Java-side UnitySendMessage is queued and delivered on a later frame, never inside the calling binding.
		static IEnumerator SendNextFrame(string objectName, string[] methods, string arg)
		{
			yield return null;
			foreach (string m in methods)
			{
				UnitySendMessage(objectName, m, arg);
			}
		}

		public static void SendMessageNextFrame(MonoBehaviour host, string objectName, string method, string arg)
		{
			host.StartCoroutine(SendNextFrame(objectName, new string[1] { method }, arg));
		}

		// VideoAds.Launch (contract_ads_stats 3.1, INFERRED UI order): VideoAdsActivity with no ad available sends
		// onNoMoreVideos, then launches the offer wall (no Tapjoy connection: nothing shown) and finishes, which sends
		// OnVideoAdsClosed(""). OnVideoAdsReward is never sent. Target: the GameObject carrying AAds_VideoAds.
		internal static void VideoAdsLaunch(AAds_VideoAds callbacks)
		{
			if (callbacks == null)
			{
				return;
			}
			callbacks.StartCoroutine(SendNextFrame(callbacks.gameObject.name,
				new string[3] { "OnVideoAdsNoMore", "OnVideoAdsLaunchingOfferWall", "OnVideoAdsClosed" }, ""));
		}

		// Gifting.Launch (contract_ads_stats 3.2): GiftingActivity's campaign query fails against the dead server and
		// shows ShowErrorAlert: an AlertDialog with message gifting_query_campaign_failed, no title, one neutral button
		// "OK" (literal in smali); OK or Back finish the activity, whose onDestroy calls onCloseGifting ->
		// UnitySendMessage(<plugins GameObject>, "HandleGiftingClosed", "").
		public static void GiftingLaunch(string pluginsObjectName)
		{
			s_GiftingObject = pluginsObjectName;
#if !UNITY_EDITOR && UNITY_ANDROID
			// LP13-5 (2026-12-08, CD-004 v4): on the Android build the shipped native alert (AJTAndroidDialog.ShowGifting), so the system
			// dialog takes the touch as on the device; it sends HandleGiftingClosed itself (OK or Back)
			AJTAndroidDialog.ShowGifting(pluginsObjectName, Str("gifting_query_campaign_failed"));
#else
			AJTDesktopDialog.ShowAlert(Instance.gameObject.name, "OnGiftingAlertAnswer", "", Str("gifting_query_campaign_failed"), "", "", "OK");
#endif
		}

		void OnGiftingAlertAnswer(string which)
		{
			UnitySendMessage(s_GiftingObject, "HandleGiftingClosed", "");
		}

		// PlayGameServicesGlu.onShowAchievementsRequested / onShowLeaderboardsRequested with a null handle
		// (contract_social 3): AlertDialog with the *_not_available_title / _message strings, positive "sign_in" (Java
		// SignIn(), which returns while the handle is null) and negative "notification_prompt_button_no". No callback.
		public static void PgsShowNotAvailable(string titleKey, string messageKey)
		{
			AJTDesktopDialog.ShowAlert(Instance.gameObject.name, "OnPgsAlertAnswer", Str(titleKey), Str(messageKey),
				Str("sign_in"), Str("notification_prompt_button_no"), "");
		}

		void OnPgsAlertAnswer(string which)
		{
		}

		// ANotificationManager IsEnabled / SetEnabled (contract_wallet_iap 3): SharedPreferences "anm" boolean "ENABLED"
		// (default true) -> PlayerPrefs "anm.ENABLED", the AJTDesktop convention for SharedPreferences.
		public static bool ANM_IsEnabled()
		{
			return PlayerPrefs.GetInt("anm.ENABLED", 1) != 0;
		}

		public static void ANM_SetEnabled(bool enable)
		{
			PlayerPrefs.SetInt("anm.ENABLED", enable ? 1 : 0);
			PlayerPrefs.Save();
		}
	}
}
#endif
