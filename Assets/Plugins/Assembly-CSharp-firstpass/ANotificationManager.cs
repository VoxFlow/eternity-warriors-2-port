using UnityEngine;

public class ANotificationManager
{
	private const string GWALLET_SERVER_STAGE = "http://gwallet-stage.glu.com/wallet-server/";

	private const string GWALLET_SERVER_CERTIFICATION = "http://gwallet-cert.glu.com/wallet-server/";

	private const string GWALLET_SERVER_PREPROD = "http://gwallet-pp.glu.com/wallet-server/";

	private const string GWALLET_SERVER_LIVE = "http://gwallet.glu.com/wallet-server/";

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	private static AndroidJavaClass _anm;

	public static AndroidJavaClass anm
	{
		get
		{
			if (_anm == null)
			{
				_anm = new AndroidJavaClass("com.glu.plugins.ANotificationManager");
			}
			return _anm;
		}
	}
#endif

	public static void Init(string legacyServerURL = "")
	{
		string gwStore = (AJavaTools.Properties.IsBuildAmazon() ? "AMAZON_APPSTORE_FOR_ANDROID" : "ANDROID_MARKET");
		ANM_Init(EW2Shipped.DebugBuild, AJavaTools.Properties.GetBuildType(), gwStore, AJavaTools.Properties.GetGWalletSKU(), (!EW2Shipped.DebugBuild) ? "http://gwallet.glu.com/wallet-server/" : "http://gwallet-pp.glu.com/wallet-server/", legacyServerURL);
	}

	public static void ScheduleNotificationSecFromNow(int time, string message, string uri = "")
	{
		ANM_ScheduleNotificationSecFromNow(time, message, uri);
	}

	public static void ScheduleNotificationMillisFromEpoch(long time, string message, string uri = "")
	{
		ANM_ScheduleNotificationMillisFromEpoch(time, message, uri);
	}

	public static void ClearActiveNotifications()
	{
		ANM_ClearActiveNotifications();
	}

	public static void ClearScheduledNotifications()
	{
		ANM_ClearScheduledNotifications();
	}

	public static bool IsEnabled()
	{
		return ANM_IsEnabled();
	}

	public static void SetEnabled(bool enable)
	{
		ANM_SetEnabled(enable);
	}

	private static void ANM_Init(bool debug, string buildType, string gwStore, string gwSKU, string gwURL, string legacyServerURL)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		anm.CallStatic("Init", debug, buildType, gwStore, gwSKU, gwURL, legacyServerURL);
#else
#endif
	}

	private static void ANM_ScheduleNotificationSecFromNow(int time, string message, string uri)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		anm.CallStatic("ScheduleNotificationSecFromNow", time, message, uri);
#else
#endif
	}

	private static void ANM_ScheduleNotificationMillisFromEpoch(long time, string message, string uri)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		anm.CallStatic("ScheduleNotificationMillisFromEpoch", time, message, uri);
#else
#endif
	}

	private static void ANM_ClearActiveNotifications()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		anm.CallStatic("ClearActiveNotifications");
#else
#endif
	}

	private static void ANM_ClearScheduledNotifications()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		anm.CallStatic("ClearScheduledNotifications");
#else
#endif
	}

	private static bool ANM_IsEnabled()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return anm.CallStatic<bool>("IsEnabled", new object[0]);
#else
		return Glu.Plugins.OffDevice.SdkDesktop.ANM_IsEnabled();
#endif
	}

	private static void ANM_SetEnabled(bool enable)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		anm.CallStatic("SetEnabled", enable);
#else
		Glu.Plugins.OffDevice.SdkDesktop.ANM_SetEnabled(enable);
#endif
	}
}
