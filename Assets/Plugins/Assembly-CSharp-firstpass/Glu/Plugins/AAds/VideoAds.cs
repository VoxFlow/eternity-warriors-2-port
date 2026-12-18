using System;
using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AAds.Stats;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds
{
	public static class VideoAds
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static AndroidJavaClass videoAdsJava;
#endif

		private static AAds_VideoAds callbacks;

		private static bool initialized;

		private static Glu.Plugins.AMiscUtils.Logger log;

		private static IList<VideoAdsReward> rewards;

		private static IStatLogger statLogger;

		private static bool supported;

		[Obsolete("Use Supported")]
		public static bool IsSupported
		{
			get
			{
				return Supported;
			}
		}

		public static bool Supported
		{
			get
			{
				return supported;
			}
		}

		[Obsolete("Use Initialized")]
		public static bool IsInitialized
		{
			get
			{
				return Initialized;
			}
		}

		public static bool Initialized
		{
			get
			{
				return initialized;
			}
		}

		public static event EventHandler<VideoAdsAwardEventArgs> VideoAdsAwarded;

		public static void Init(GameObject gameObject = null)
		{
			if (Initialized)
			{
				throw new InvalidOperationException("Video ads can be initialized once");
			}
			try
			{
				log = new Glu.Plugins.AMiscUtils.Logger("AAds.VideoAds");
				Action flurryInitializer = GetFlurryInitializer();
				Action adColonyInitializer = GetAdColonyInitializer();
				Action kInviteInitializer = GetKInviteInitializer();
				supported = adColonyInitializer != null || flurryInitializer != null || kInviteInitializer != null;
				if (supported)
				{
					GameObject gameObject2 = gameObject ?? AJavaTools.GetPluginsGameObject();
					AAds_VideoAds aAds_VideoAds = gameObject2.AddComponent<AAds_VideoAds>();
					aAds_VideoAds.AwardReceived += OnVideoAdsAwardReceived;
					aAds_VideoAds.Closed += OnVideoAdsClosed;
					aAds_VideoAds.WatchingVideoStarted += OnWatchingVideoStarted;
					aAds_VideoAds.VideoAdFailed += OnVideoAdFailed;
					aAds_VideoAds.NoMoreVideoAds += OnNoMoreVideoAds;
					aAds_VideoAds.OfferWallLaunching += OnOfferWallLaunching;
					aAds_VideoAds.InviteLaunching += OnInviteLaunching;
					aAds_VideoAds.Destroyed += Destroy;
					callbacks = aAds_VideoAds;
					statLogger = new VideoAdsStatLogger();
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					videoAdsJava = JniUtils.FindClass("com.glu.plugins.aads.video.VideoAds");
					using (AndroidJavaObject androidJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlatformEnvironment"))
					{
						using (AndroidJavaObject androidJavaObject2 = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityVideoAdsCallbacks", androidJavaObject, gameObject2.name))
						{
							videoAdsJava.CallStaticSafe("init", androidJavaObject, androidJavaObject2);
						}
					}
#else
#endif
					if (adColonyInitializer != null)
					{
						adColonyInitializer();
					}
					if (flurryInitializer != null)
					{
						flurryInitializer();
					}
					if (kInviteInitializer != null)
					{
						kInviteInitializer();
					}
				}
				rewards = new List<VideoAdsReward>();
				initialized = true;
			}
			catch (Exception)
			{
				Destroy();
				throw;
			}
		}

		public static void Destroy()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (videoAdsJava != null)
			{
				try
				{
					videoAdsJava.CallStaticSafe("destroy");
					videoAdsJava.Dispose();
					videoAdsJava = null;
				}
				catch (Exception message)
				{
					Debug.LogError(message);
				}
			}
#else
#endif
			if (callbacks != null)
			{
				callbacks.Dispose();
				callbacks = null;
			}
			VideoAds.VideoAdsAwarded = null;
			log = null;
			rewards = null;
			statLogger = null;
			supported = false;
			initialized = false;
		}

		public static void Launch()
		{
			if (Initialized && Supported)
			{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				videoAdsJava.CallStaticSafe("launch");
#else
				OffDevice.SdkDesktop.VideoAdsLaunch(callbacks);
#endif
				StatEvent e = new StatEvent("Launched");
				statLogger.LogEvent(e);
			}
		}

		private static Action GetAdColonyInitializer()
		{
			Action result = null;
			string appId = AJavaTools.Properties.GetProperty("ADCOLONY_APPID");
			if (!string.IsNullOrEmpty(appId))
			{
				string property = AJavaTools.Properties.GetProperty("ADCOLONY_VIDEO_ZONE_IDS", string.Empty);
				string[] zones = (from zone in property.Split('|')
					select zone.Trim()).ToArray();
				if (zones.Length > 0)
				{
					result = delegate
					{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
						videoAdsJava.CallStaticSafe("initAdColony", appId, AJavaTools.GameInfo.GetVersionName(), zones);
#else
#endif
					};
				}
			}
			return result;
		}

		private static Action GetFlurryInitializer()
		{
			Action result = null;
			string adSpace = AJavaTools.Properties.GetProperty("FLURRY_CLIPS_ADSPACE");
			if (!string.IsNullOrEmpty(adSpace))
			{
				result = delegate
				{
					string property = AJavaTools.Properties.GetProperty("FLURRY_CLIPS_REWARD_AMOUNT");
					int result2;
					if (!int.TryParse(property, out result2))
					{
						result2 = 1;
					}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					videoAdsJava.CallStaticSafe("initFlurry", adSpace, result2);
#else
#endif
				};
			}
			return result;
		}

		private static Action GetKInviteInitializer()
		{
			Action result = null;
			if (KInvite.Initialized && KInvite.Supported)
			{
				result = delegate
				{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					videoAdsJava.CallStaticSafe("initInvite");
#else
#endif
				};
			}
			return result;
		}

		private static void OnVideoAdsAwardReceived(string message)
		{
			IList<string> list = SplitArguments(message, 3);
			if (list == null)
			{
				return;
			}
			int num = 0;
			string text = list[num++];
			string text2 = list[num++];
			string text3 = list[num++];
			int result;
			if (!int.TryParse(text3, out result))
			{
				log.W("Failed to parse amount in '%s' - ignore".Fmt(text3));
				return;
			}
			rewards.Add(new VideoAdsReward(text, text2, result));
			StatEvent statEvent = new StatEvent("VideoAwarded").AddContext("videoad").AddData("network", text).SetValue("value", result);
			if (!text2.IsEmpty())
			{
				statEvent.AddData("currency", text2);
			}
			statLogger.LogEvent(statEvent);
		}

		private static void OnWatchingVideoStarted(string message)
		{
			IList<string> list = SplitArguments(message, 2);
			if (list != null)
			{
				int num = 0;
				string value = list[num++];
				string value2 = list[num++];
				StatEvent e = new StatEvent("VideoStarted").AddContext("videoad").AddData("network", value).AddData("zone", value2);
				statLogger.LogEvent(e);
			}
		}

		private static void OnVideoAdFailed(string message)
		{
			IList<string> list = SplitArguments(message, 2);
			if (list != null)
			{
				int num = 0;
				string value = list[num++];
				string value2 = list[num++];
				StatEvent e = new StatEvent("VideoFailed").AddContext("videoad").AddData("network", value).AddData("zone", value2);
				statLogger.LogEvent(e);
			}
		}

		private static void OnVideoAdsClosed(string message)
		{
			IList<VideoAdsReward> source = rewards;
			if (rewards.Count > 0)
			{
				VideoAdsAwardEventArgs eventArgs = new VideoAdsAwardEventArgs(rewards);
				rewards = new List<VideoAdsReward>();
				VideoAds.VideoAdsAwarded.Raise(null, eventArgs);
			}
			StatEvent e = new StatEvent("Closed").SetValue("value", source.Sum((VideoAdsReward r) => r.Amount));
			statLogger.LogEvent(e);
		}

		private static void OnNoMoreVideoAds(string message)
		{
			StatEvent e = new StatEvent("NoMoreVideoAds");
			statLogger.LogEvent(e);
		}

		private static void OnOfferWallLaunching(string message)
		{
			StatEvent e = new StatEvent("LaunchedOfferWall");
			statLogger.LogEvent(e);
		}

		private static void OnInviteLaunching(string message)
		{
			StatEvent e = new StatEvent("LaunchedInvite");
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
