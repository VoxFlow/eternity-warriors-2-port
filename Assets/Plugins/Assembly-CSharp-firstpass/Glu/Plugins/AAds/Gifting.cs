using System;
using System.Collections.Generic;
using Glu.Plugins.AAds.Implementation;
using Glu.Plugins.AAds.Stats;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds
{
	public static class Gifting
	{
		private const string tag = "gifting";

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static AndroidJavaClass giftingJava;
#endif

		private static Glu.Plugins.AMiscUtils.Logger log;

		private static bool isSupported;

		private static bool gWalletIDCheck;

		private static bool initialized;

		private static IStatLogger statLogger;

		private static int giftingWidth;

		private static int giftingHeight;

		private static int giftingGravity;

		private static int giftingPaddingLeft;

		private static int giftingPaddingTop;

		private static int giftingPaddingRight;

		private static int giftingPaddingBottom;

		public static bool Supported
		{
			get
			{
				return isSupported;
			}
		}

		public static bool Initialized
		{
			get
			{
				return initialized;
			}
		}

		public static event EventHandler<RewardsReceivedEventArgs> RewardsReceived;

		public static void MarkUsed(string code)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			giftingJava.CallStaticSafe("markUsed", code);
#else
#endif
		}

		public static void Init()
		{
			if (Initialized)
			{
				throw new InvalidOperationException("Gifting can only be initialized once");
			}
			try
			{
				log = new Glu.Plugins.AMiscUtils.Logger("AAds.Gifting");
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				AndroidJavaClass cls = JniUtils.FindClass("com.glu.plugins.aads.unity.UnityGifting");
				giftingJava = JniUtils.FindClass("com.glu.plugins.aads.gifting.Gifting");
#else
#endif
				GameObject pluginsGameObject = AJavaTools.GetPluginsGameObject();
				string defaultValue = "https://prdags-tc-1.glu.com:8443/gift/";
				string property = AJavaTools.Properties.GetProperty("GIFTING_SERVER_URL", defaultValue);
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				cls.CallStaticSafe("init", pluginsGameObject.name, property, AJavaTools.Properties.GetBuildType());
#else
#endif
				string property2 = AJavaTools.Properties.GetProperty("GIFTING_SUPPORTED_COUNTRIES");
				if (!string.IsNullOrEmpty(property2))
				{
					string[] array = property2.Split('|');
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					string text = giftingJava.CallStaticSafe<string>("getCurrentCountryISO", new object[0]);
#else
					string text = "";
#endif
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						if (text2 == text || text2 == "all")
						{
							isSupported = true;
							break;
						}
					}
				}
				if (isSupported)
				{
					AAds_Gifting aAds_Gifting = pluginsGameObject.AddComponent<AAds_Gifting>();
					aAds_Gifting.GiftingSuccess += HandleGiftingSuccessReceived;
					aAds_Gifting.GiftingFailure += HandleGiftingFailureReceived;
					aAds_Gifting.GiftingClosed += HandleGiftingClosedReceived;
					aAds_Gifting.CampaignClicked += HandleCampaignClickedReceived;
					aAds_Gifting.Destroyed += Destroy;
				}
				statLogger = new GiftingStatLogger();
				initialized = true;
			}
			catch (Exception)
			{
				Destroy();
				throw;
			}
		}

		public static void SetupButton(string image, int width, int height, int gravity, string altImage = "", int left = 0, int top = 0, int right = 0, int bottom = 0)
		{
			log.D("SetupButton");
			if (!Supported)
			{
				log.E("Gifting not supported, ignoring SetupButton");
				return;
			}
			GameObject pluginsGameObject = AJavaTools.GetPluginsGameObject();
			global::AAds.Custom.Init("gifting", pluginsGameObject.name, image, altImage);
			giftingWidth = width;
			giftingHeight = height;
			giftingGravity = gravity;
			giftingPaddingLeft = left;
			giftingPaddingTop = top;
			giftingPaddingRight = right;
			giftingPaddingBottom = bottom;
		}

		public static void ShowButton()
		{
			log.D("ShowButton");
			if (!Supported)
			{
				log.E("Gifting not supported, ignoring ShowButton");
				return;
			}
			global::AAds.Custom.SetPadding("gifting", giftingPaddingLeft, giftingPaddingTop, giftingPaddingRight, giftingPaddingBottom);
			global::AAds.Custom.Show("gifting", giftingWidth, giftingHeight, giftingGravity);
		}

		public static void HideButton()
		{
			log.D("HideButton");
			if (!Supported)
			{
				log.E("Gifting not supported, ignoring HideButton");
			}
			else
			{
				global::AAds.Custom.Hide("gifting");
			}
		}

		private static void Destroy()
		{
			initialized = false;
			statLogger = null;
		}

		public static void Launch()
		{
			if (!Initialized || !Supported)
			{
				return;
			}
			if (GWalletHelper.IsDeviceSupported() && !gWalletIDCheck)
			{
				string empty = string.Empty;
				int accountId = GWallet.GetAccountId();
				if (accountId >= 0)
				{
					empty += accountId;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					giftingJava.CallStaticSafe("setGWalletID", empty);
#else
#endif
				}
				gWalletIDCheck = true;
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			giftingJava.CallStaticSafe("launch");
#else
			OffDevice.SdkDesktop.GiftingLaunch(AJavaTools.GetPluginsGameObject().name);
#endif
			StatEvent e = new StatEvent("Launched");
			statLogger.LogEvent(e);
		}

		private static void HandleGiftingSuccessReceived(string message)
		{
			IList<string> list = SplitArguments(message, 5);
			if (list != null)
			{
				int num = 0;
				string text = list[num++];
				string value = list[num++];
				string text2 = list[num++];
				string text3 = list[num++];
				string value2 = list[num++];
				int result;
				if (!int.TryParse(text3, out result))
				{
					log.W("Failed to parse amount in '%s' - ignore".Fmt(text3));
					return;
				}
				SimpleReward reward = new SimpleReward("gifting", result, text2);
				Gifting.RewardsReceived.Raise(null, RewardsReceivedEventArgs.CreateSuccessful(reward));
				StatEvent e = new StatEvent("succeeded").SetValue("amount", result).AddData("type", text2).AddData("code", text)
					.AddData("campaign", value)
					.AddData("country", value2);
				statLogger.LogEvent(e);
				MarkUsed(text);
			}
		}

		private static void HandleGiftingFailureReceived(string message)
		{
			IList<string> list = SplitArguments(message, 3);
			if (list != null)
			{
				int num = 0;
				string value = list[num++];
				string message2 = list[num++];
				Gifting.RewardsReceived.Raise(null, RewardsReceivedEventArgs.CreateFailed(new Exception(message2)));
				StatEvent e = new StatEvent("failed").AddData("code", value);
				statLogger.LogEvent(e);
			}
		}

		private static void HandleGiftingClosedReceived(string message)
		{
			StatEvent e = new StatEvent("Closed");
			statLogger.LogEvent(e);
		}

		private static void HandleCampaignClickedReceived(string campaignName)
		{
			StatEvent e = new StatEvent("CampaignClicked").AddData("campaign", campaignName);
			statLogger.LogEvent(e);
		}

		private static IList<string> SplitArguments(string message, int count)
		{
			if (message == null)
			{
				log.W("No message - ignore");
				return null;
			}
			string[] array = message.Split('|');
			if (array.Length < count)
			{
				log.W("Not enough fields in '%s'- ignore".Fmt(message));
				return null;
			}
			return array;
		}
	}
}
