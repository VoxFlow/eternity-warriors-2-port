using System;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds
{
	public static class Advertising
	{
		private const string GetMoreGamesSupportedProperty = "GET_MORE_GAMES_SUPPORTED";

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static AndroidJavaObject sJavaObject;
#endif

		private static bool sRunning;

		public static bool GetMoreGamesSupported
		{
			get
			{
				if (!AJavaTools.Properties.GetPropertyBool("GET_MORE_GAMES_SUPPORTED", true))
				{
					return false;
				}
				return AJavaTools.Properties.IsBuildGoogle() || AJavaTools.Properties.IsBuildAmazon();
			}
		}

		[Obsolete("Use GetMoreGamesSupported")]
		public static bool IsGetMoreGamesSupported
		{
			get
			{
				return GetMoreGamesSupported;
			}
		}

		public static void LaunchGetMoreGames()
		{
			if (!GetMoreGamesSupported)
			{
				throw new InvalidOperationException("Get more games is not supported");
			}
			if (AJavaTools.Properties.IsBuildGoogle())
			{
				ShowInterstitialSync("more_games");
			}
			else if (AJavaTools.Properties.IsBuildAmazon())
			{
				string moreGamesURL = AJavaTools.Internet.GetMoreGamesURL();
				Application.OpenURL(moreGamesURL);
			}
		}

		public static void LaunchGetFreeCredits()
		{
			if (VideoAds.Initialized && VideoAds.Supported)
			{
				VideoAds.Launch();
			}
			else
			{
				LaunchOfferWall();
			}
		}

		public static void ShowInterstitial(string placement)
		{
			if (!TryShowTapjoyInterstitial(placement))
			{
				global::AAds.PlayHaven.Show(placement);
				global::AAds.ChartBoost.Show(placement);
			}
		}

		public static void ShowInterstitialSync(string placement)
		{
			if (!TryShowTapjoyInterstitial(placement))
			{
				global::AAds.PlayHaven.ShowSync(placement);
			}
		}

		internal static void Init()
		{
			Start();
		}

		internal static void Destroy()
		{
			Stop();
		}

		internal static void LaunchOfferWall()
		{
			LaunchOfferWallImpl();
		}

		private static bool TryShowTapjoyInterstitial(string placement)
		{
			if (global::AAds.Tapjoy.Initialized && global::AAds.Tapjoy.CanShowInterstitial(placement))
			{
				if (global::AAds.Tapjoy.InterstitialTimeoutPassed)
				{
					global::AAds.Tapjoy.ShowInterstitial(placement);
				}
				return true;
			}
			return false;
		}

		private static void Start()
		{
			if (!sRunning)
			{
				string text = AJavaTools.Properties.GetProperty("OFFER_WALL_ADVERTIZER");
				if (text.IsEmpty())
				{
					text = "tapjoy";
				}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				using (AndroidJavaObject androidJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlatformEnvironment"))
				{
					sJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.Advertising", androidJavaObject, text);
				}
#else
#endif
				sRunning = true;
			}
		}

		private static void Stop()
		{
			sRunning = false;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (sJavaObject != null)
			{
				sJavaObject.CallSafe("destroy");
				sJavaObject.Dispose();
				sJavaObject = null;
			}
#else
#endif
		}

		private static void LaunchOfferWallImpl()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			sJavaObject.CallSafe("launchOfferWall");
#else
#endif
		}
	}
}
