using System.Collections.Generic;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

public class AStats
{
	public class Flurry
	{
		public static void SetExtras(params string[] parameters)
		{
			Flurry_SetExtras(parameters);
		}

		public static void StartSession()
		{
			Flurry_StartSession(AJavaTools.Properties.GetFlurryKey());
		}

		public static void LogEvent(string eventId)
		{
			Flurry_LogEvent(eventId, false);
		}

		public static void LogEventTimed(string eventId)
		{
			Flurry_LogEvent(eventId, true);
		}

		public static void LogEvent(string eventId, string info)
		{
			LogEvent(eventId, "info", info);
		}

		public static void LogEventTimed(string eventId, string info)
		{
			LogEventTimed(eventId, "info", info);
		}

		public static void LogEvent(string eventId, params string[] parameters)
		{
			Flurry_LogEvent(eventId, parameters, false);
		}

		public static void LogEventTimed(string eventId, params string[] parameters)
		{
			Flurry_LogEvent(eventId, parameters, true);
		}

		public static void LogEvent(string eventId, IDictionary<string, string> dict)
		{
			Flurry_LogEvent(eventId, FlattenDictionary(dict), false);
		}

		public static void LogEventTimed(string eventId, IDictionary<string, string> dict)
		{
			Flurry_LogEvent(eventId, FlattenDictionary(dict), true);
		}

		public static void EndTimedEvent(string eventId)
		{
			Flurry_EndTimedEvent(eventId);
		}

		public static void EndSession()
		{
			Flurry_EndSession();
		}
	}

	public class Kontagent
	{
		private const string JailbrokenPrefix = "ZJB_";

		public static void StartSession()
		{
			Kontagent_StartSession(AJavaTools.Properties.GetKontagentKey());
		}

		public static void LogEvent(string eventId)
		{
			Kontagent_LogEvent(eventId);
		}

		public static void LogEvent(string eventId, string info)
		{
			LogEvent(eventId, "info", info);
		}

		public static void LogEvent(string eventId, params string[] parameters)
		{
			Kontagent_LogEvent(eventId, AdjustArguments(parameters));
		}

		public static void LogEvent(string eventId, IDictionary<string, string> dict)
		{
			Kontagent_LogEvent(eventId, AdjustArguments(FlattenDictionary(dict)));
		}

		public static void RevenueTracking(int val)
		{
			Kontagent_TrackRevenue(val);
		}

		public static void RevenueTracking(int val, string info)
		{
			RevenueTracking(val, "info", info);
		}

		public static void RevenueTracking(int val, params string[] parameters)
		{
			Kontagent_TrackRevenue(val, AdjustArguments(parameters));
		}

		public static void RevenueTracking(int val, IDictionary<string, string> dict)
		{
			Kontagent_TrackRevenue(val, AdjustArguments(FlattenDictionary(dict)));
		}

		public static void EndSession()
		{
			Kontagent_EndSession();
		}

		private static string[] AdjustArguments(string[] args)
		{
			if (args == null)
			{
				return args;
			}
			if (!AJavaTools.DeviceInfo.IsDeviceRooted())
			{
				return args;
			}
			int num = args.Length;
			string[] array = new string[num];
			for (int i = 0; i < num; i += 2)
			{
				string key = (array[i] = args[i]);
				if (i + 1 >= num)
				{
					break;
				}
				array[i + 1] = AdjustRootedValue(key, args[i + 1]);
			}
			return array;
		}

		private static string AdjustRootedValue(string key, string val)
		{
			return (!(key == "st1")) ? val : ("ZJB_" + val);
		}
	}

	public class MobileAppTracking
	{
		public static void Init()
		{
			string mobileAppTrackingPackage = AJavaTools.Properties.GetMobileAppTrackingPackage();
			string mobileAppTrackingKey = AJavaTools.Properties.GetMobileAppTrackingKey();
			if (!mobileAppTrackingPackage.IsEmpty() && !mobileAppTrackingKey.IsEmpty())
			{
				MAT_Init(mobileAppTrackingPackage, mobileAppTrackingKey);
				GameObject pluginsGameObject = AJavaTools.GetPluginsGameObject();
				AStats_MobileAppTracking component = pluginsGameObject.GetComponent<AStats_MobileAppTracking>();
				if (component == null)
				{
					pluginsGameObject.AddComponent<AStats_MobileAppTracking>();
				}
			}
		}

		public static void TrackAction(string eventName)
		{
			MAT_TrackAction(eventName);
		}

		public static void RevenueTracking(string eventId, double price, string currency)
		{
			MAT_TrackRevenue(eventId, price, PrepareCurrency(currency));
		}

		internal static void RevenueTracking(string eventId, double price, string currency, string data, string signature)
		{
			MAT_TrackRevenue(eventId, price, PrepareCurrency(currency), data, signature);
		}

		private static string PrepareCurrency(string currency)
		{
			return (!string.IsNullOrEmpty(currency)) ? currency : "USD";
		}
	}

	public class GoogleAnalytics
	{
		public static void StartSession()
		{
			GA_StartSession(AJavaTools.Properties.GetGATrackingID());
		}

		public static void LogEvent(string category, string action, string label, long val = 0)
		{
			GA_SendEvent(category, action, label, val);
		}
	}

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	private static AndroidJavaClass _astats;

	private static AndroidJavaClass _flurry;

	private static AndroidJavaClass _kontagent;

	private static AndroidJavaClass _mat;

	private static AndroidJavaClass _ga;

	private static AndroidJavaClass astats
	{
		get
		{
			if (_astats == null)
			{
				_astats = JniUtils.FindClass("com.glu.plugins.astats.AStats");
			}
			return _astats;
		}
	}

	private static AndroidJavaClass flurry
	{
		get
		{
			if (_flurry == null)
			{
				_flurry = JniUtils.FindClass("com.glu.plugins.astats.flurry.FlurryGlu");
			}
			return _flurry;
		}
	}

	private static AndroidJavaClass kontagent
	{
		get
		{
			if (_kontagent == null)
			{
				_kontagent = JniUtils.FindClass("com.glu.plugins.astats.kontagent.KontagentGlu");
			}
			return _kontagent;
		}
	}

	private static AndroidJavaClass mat
	{
		get
		{
			if (_mat == null)
			{
				_mat = JniUtils.FindClass("com.glu.plugins.astats.mobileapptracking.MobileAppTrackerGlu");
			}
			return _mat;
		}
	}

	private static AndroidJavaClass ga
	{
		get
		{
			if (_ga == null)
			{
				_ga = JniUtils.FindClass("com.glu.plugins.astats.google.GoogleAnalyticsGlu");
			}
			return _ga;
		}
	}
#endif

	public static void Init()
	{
		AStats_Init(EW2Shipped.DebugBuild);
	}

	private static string[] FlattenDictionary(IDictionary<string, string> dict)
	{
		if (dict == null)
		{
			return new string[0];
		}
		string[] array = new string[dict.Count * 2];
		int num = 0;
		foreach (KeyValuePair<string, string> item in dict)
		{
			array[num++] = item.Key;
			array[num++] = item.Value;
		}
		return array;
	}

	private static void AStats_Init(bool debug)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		astats.CallStaticSafe("init", debug);
#else
#endif
	}

	private static void Flurry_SetExtras(string[] parameters)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		flurry.CallStaticSafe("setExtras", false, parameters);
#else
#endif
	}

	private static void Flurry_StartSession(string key)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		flurry.CallStaticSafe("startSession", key);
#else
#endif
	}

	private static void Flurry_LogEvent(string eventId, bool timed)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		flurry.CallStaticSafe("logEvent", eventId, timed);
#else
#endif
	}

	private static void Flurry_LogEvent(string eventId, string[] parameters, bool timed)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		flurry.CallStaticSafe("logEvent", eventId, parameters, timed);
#else
#endif
	}

	private static void Flurry_EndTimedEvent(string eventId)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		flurry.CallStaticSafe("endTimedEvent", eventId);
#else
#endif
	}

	private static void Flurry_EndSession()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		flurry.CallStaticSafe("endSession");
#else
#endif
	}

	private static void Kontagent_StartSession(string key)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		kontagent.CallStaticSafe("startSession", key);
#else
#endif
	}

	private static void Kontagent_LogEvent(string eventId)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		kontagent.CallStaticSafe("logEvent", eventId);
#else
#endif
	}

	private static void Kontagent_LogEvent(string eventId, string[] parameters)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		kontagent.CallStaticSafe("logEvent", eventId, parameters);
#else
#endif
	}

	private static void Kontagent_TrackRevenue(int val)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		kontagent.CallStaticSafe("trackRevenue", val);
#else
#endif
	}

	private static void Kontagent_TrackRevenue(int val, string[] parameters)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		kontagent.CallStaticSafe("trackRevenue", val, parameters);
#else
#endif
	}

	private static void Kontagent_EndSession()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		kontagent.CallStaticSafe("endSession");
#else
#endif
	}

	private static void MAT_Init(string packageName, string conversionKey)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		mat.CallStaticSafe("init", packageName, conversionKey);
#else
#endif
	}

	private static void MAT_TrackAction(string eventName)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		mat.CallStaticSafe("trackAction", eventName);
#else
#endif
	}

	private static void MAT_TrackRevenue(string eventId, double price, string currency)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		mat.CallStaticSafe("trackRevenue", eventId, price, currency);
#else
#endif
	}

	private static void MAT_TrackRevenue(string eventId, double price, string currency, string data, string signature)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		mat.CallStaticSafe("trackPurchase", eventId, price, currency, data, signature);
#else
#endif
	}

	private static void GA_StartSession(string trackingID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		ga.CallStaticSafe("startSession", trackingID);
#else
#endif
	}

	private static void GA_SendEvent(string category, string action, string label, long value)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		ga.CallStaticSafe("sendEvent", category, action, label, value);
#else
#endif
	}
}
