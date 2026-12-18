using System.Collections.Generic;
using UnityEngine;

public class TapjoyPluginAndroid : MonoBehaviour
{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	private static AndroidJavaObject currentActivity;

	private static AndroidJavaClass tapjoyConnect;

	private static AndroidJavaObject tapjoyConnectInstance;

	private static AndroidJavaClass TapjoyConnect
	{
		get
		{
			if (tapjoyConnect == null)
			{
				MonoBehaviour.print("Loading TapjoyPlugin");
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				currentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				tapjoyConnect = new AndroidJavaClass("com.tapjoy.TapjoyConnectUnity");
			}
			return tapjoyConnect;
		}
	}

	private static AndroidJavaObject TapjoyConnectInstance
	{
		get
		{
			if (tapjoyConnectInstance == null)
			{
				tapjoyConnectInstance = TapjoyConnect.CallStatic<AndroidJavaObject>("getTapjoyConnectInstance", new object[0]);
			}
			return tapjoyConnectInstance;
		}
	}
#endif

	public static void SetCallbackHandler(string handlerName)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnect.CallStatic("setHandlerClass", handlerName);
#else
#endif
	}

	public static void RequestTapjoyConnect(string appID, string secretKey)
	{
		RequestTapjoyConnect(appID, secretKey, null);
	}

	public static void RequestTapjoyConnect(string appID, string secretKey, Dictionary<string, string> flags)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (flags != null)
		{
			foreach (KeyValuePair<string, string> flag in flags)
			{
				TapjoyConnect.CallStatic("setFlagKeyValue", flag.Key, flag.Value);
			}
		}
		TapjoyConnect.CallStatic("requestTapjoyConnect", currentActivity, appID, secretKey);
#else
#endif
	}

	public static void EnableLogging(bool enable)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.tapjoy.TapjoyLog");
		androidJavaClass.CallStatic("enableLogging", enable);
#else
#endif
	}

	public static void ActionComplete(string actionID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("actionComplete", actionID);
#else
#endif
	}

	public static void SetUserID(string userID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("setUserID", userID);
#else
#endif
	}

	public static void ShowOffers()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("showOffers");
#else
#endif
	}

	public static void GetTapPoints()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getTapPoints");
#else
#endif
	}

	public static void SpendTapPoints(int points)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("spendTapPoints", points);
#else
#endif
	}

	public static void AwardTapPoints(int points)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("awardTapPoints", points);
#else
#endif
	}

	public static int QueryTapPoints()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return TapjoyConnectInstance.Call<int>("getTapPointsTotal", new object[0]);
#else
		return 0;
#endif
	}

	public static void SetEarnedPointsNotifier()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("setEarnedPointsNotifier");
#else
#endif
	}

	public static void ShowDefaultEarnedCurrencyAlert()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("showDefaultEarnedCurrencyAlert");
#else
#endif
	}

	public static void GetDisplayAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getDisplayAd");
#else
#endif
	}

	public static void ShowDisplayAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("showDisplayAd");
#else
#endif
	}

	public static void HideDisplayAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("hideDisplayAd");
#else
#endif
	}

	public static void SetDisplayAdSize(string size)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("setDisplayAdSize", size);
#else
#endif
	}

	public static void EnableDisplayAdAutoRefresh(bool enable)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("enableDisplayAdAutoRefresh", enable);
#else
#endif
	}

	public static void RefreshDisplayAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getDisplayAd");
#else
#endif
	}

	public static void MoveDisplayAd(int x, int y)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("setDisplayAdPosition", x, y);
#else
#endif
	}

	public static void SetTransitionEffect(int transition)
	{
	}

	public static void GetFullScreenAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getFullScreenAd");
#else
#endif
	}

	public static void ShowFullScreenAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("showFullScreenAd");
#else
#endif
	}

	public static void GetDailyRewardAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getDailyRewardAd");
#else
#endif
	}

	public static void ShowDailyRewardAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("showDailyRewardAd");
#else
#endif
	}

	public static void SendShutDownEvent()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("sendShutDownEvent");
#else
#endif
	}

	public static void SendIAPEvent(string name, float price, int quantity, string currencyCode)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("sendIAPEvent", name, price, quantity, currencyCode);
#else
#endif
	}

	public static void ShowOffersWithCurrencyID(string currencyID, bool selector)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("showOffersWithCurrencyID", currencyID, selector);
#else
#endif
	}

	public static void GetDisplayAdWithCurrencyID(string currencyID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getDisplayAdWithCurrencyID", currencyID);
#else
#endif
	}

	public static void GetFullScreenAdWithCurrencyID(string currencyID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getFullScreenAdWithCurrencyID", currencyID);
#else
#endif
	}

	public static void SetCurrencyMultiplier(float multiplier)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("setCurrencyMultiplier", multiplier);
#else
#endif
	}

	public static void GetDailyRewardAdWithCurrencyID(string currencyID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		TapjoyConnectInstance.Call("getDailyRewardAdWithCurrencyID", currencyID);
#else
#endif
	}
}
