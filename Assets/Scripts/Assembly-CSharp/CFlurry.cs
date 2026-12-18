using System;
using System.Collections.Generic;
using UnityEngine;

public static class CFlurry
{
	private class FlurryLogger : Logger
	{
		public static void Debug(string format, params object[] args)
		{
			string message = string.Format(format, args);
			Logger.log(LOG_TYPE.Flurry, message, false);
		}
	}

	private static class Impl
	{
		private class FlurryImplLogger : FlurryLogger
		{
		}

		private const string kEventEventTime = "Event time";

		private const string kEventLanguage = "Language";

		private const string kEventCountry = "Country";

		private const string kEventOSVersion = "OS version";

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static AndroidJavaClass m_flurryAgent;
#endif

		private static GameObject m_goFlurry;

#pragma warning disable 0414   // CD-052: read only in the Android branch (#if UNITY_ANDROID && !UNITY_EDITOR) (p6_warning_fixes.py)
		private static string m_userID;
#pragma warning restore 0414

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static AndroidJavaClass m_system;
#endif

#pragma warning disable 0414   // CD-052: read only in the Android branch (#if UNITY_ANDROID && !UNITY_EDITOR) (p6_warning_fixes.py)
		private static bool m_isAppStarted;
#pragma warning restore 0414

#pragma warning disable 0414   // CD-052: read only in the Android branch (#if UNITY_ANDROID && !UNITY_EDITOR) (p6_warning_fixes.py)
		private static bool m_isSessionStarted;
#pragma warning restore 0414

#pragma warning disable 0414   // CD-052: read only in the Android branch (#if UNITY_ANDROID && !UNITY_EDITOR) (p6_warning_fixes.py)
		private static int m_sessionStartTime;
#pragma warning restore 0414

		static Impl()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_flurryAgent = new AndroidJavaClass("com.flurry.android.FlurryAgent");
#else
#endif
			m_goFlurry = null;
			m_userID = null;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_system = null;
#else
#endif
			m_isAppStarted = false;
			m_isSessionStarted = false;
			m_sessionStartTime = 0;
			CreateGameObject();
		}

		public static void SetAppVersion(string version)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_flurryAgent.CallStatic("setVersionName", version);
#else
#endif
		}

		public static string GetFlurryAgentVersion()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			return m_flurryAgent.CallStatic<int>("getAgentVersion", new object[0]).ToString();
#else
			return null;
#endif
		}

		public static void SetShowErrorInLogEnabled(bool value)
		{
		}

		public static void SetDebugLogEnabled(bool value)
		{
		}

		public static void SetSessionContinueSeconds(int seconds)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_flurryAgent.CallStatic("setContinueSessionMillis", (long)seconds * 1000L);
#else
#endif
		}

		public static void SetSecureTransportEnabled(bool value)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_flurryAgent.CallStatic("setUseHttps", value);
#else
#endif
		}

		public static string GetUserID()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (m_userID == null)
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (m_userID == null)
				{
					FlurryLogger.Debug("Trying to get unique device id...");
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getSystemService", new object[1] { "phone" });
					if (androidJavaObject2 != null)
					{
						m_userID = androidJavaObject2.Call<string>("getDeviceId", new object[0]);
					}
				}
				if (m_userID == null)
				{
					FlurryLogger.Debug("Trying to get hardware serial number...");
					AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.os.Build");
					if (androidJavaClass2 != null)
					{
						try
						{
							m_userID = androidJavaClass2.GetStatic<string>("SERIAL");
						}
						catch (Exception ex)
						{
							FlurryLogger.Debug("Caught exception: {0}", ex.ToString());
							m_userID = null;
						}
					}
				}
			}
			return m_userID;
#else
			return null;
#endif
		}

		public static void StartSession(string apiKey)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_system = new AndroidJavaClass("java.lang.System");
			m_userID = null;
			m_userID = GetUserID();
			if (m_userID != null)
			{
				FlurryLogger.Debug("StartSession - Use following device id: {0}", m_userID);
			}
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			m_flurryAgent.CallStatic("onStartSession", androidJavaObject, apiKey);
			if (m_userID != null)
			{
				m_flurryAgent.CallStatic("setUserId", m_userID);
			}
			if (!m_isAppStarted)
			{
				int num = PlayerPrefs.GetInt(apiKey, 0) + 1;
				LogEvent("AppStart", new Dictionary<string, object> { { "eventValue", num } });
				PlayerPrefs.SetInt(apiKey, num);
				PlayerPrefs.Save();
				m_isAppStarted = true;
			}
			m_sessionStartTime = UNIXTime();
			LogEvent("SessionStart", GetSystemParameters());
			m_isSessionStarted = true;
#else
#endif
		}

		public static void LogEvent(string eventTypeId, Dictionary<string, object> eventParams)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (eventParams.ContainsKey("Event time"))
			{
				eventParams["Event time"] = m_system.CallStatic<long>("currentTimeMillis", new object[0]).ToString();
			}
			else
			{
				eventParams.Add("Event time", m_system.CallStatic<long>("currentTimeMillis", new object[0]).ToString());
			}
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.HashMap"))
			{
				IntPtr methodID = AndroidJNIHelper.GetMethodID(androidJavaObject.GetRawClass(), "put", "(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;");
				object[] array = new object[2];
				foreach (KeyValuePair<string, object> eventParam in eventParams)
				{
					array[0] = eventParam.Key;
					array[1] = ((eventParam.Value != null) ? eventParam.Value.ToString() : string.Empty);
					AndroidJNI.CallObjectMethod(androidJavaObject.GetRawObject(), methodID, AndroidJNIHelper.CreateJNIArgArray(array));
				}
				m_flurryAgent.CallStatic("logEvent", eventTypeId, androidJavaObject);
			}
#else
#endif
		}

		public static void SetSessionReportsOnCloseEnabled(bool sendSessionReportsOnClose)
		{
		}

		public static void SetSessionReportsOnPauseEnabled(bool setSessionReportsOnPauseEnabled)
		{
		}

		public static void SetEventLoggingEnabled(bool value)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_flurryAgent.CallStatic("setLogEnabled", value);
#else
#endif
		}

		public static void StopSession()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (m_isSessionStarted)
			{
				LogEvent("SessionStop", new Dictionary<string, object> { 
				{
					"eventValue",
					UNIXTime() - m_sessionStartTime
				} });
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
					{
						m_flurryAgent.CallStatic("onEndSession", androidJavaObject);
					}
				}
				m_isSessionStarted = false;
			}
#else
#endif
			m_userID = null;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			m_system = null;
#else
#endif
		}

		private static void CreateGameObject()
		{
			if (m_goFlurry == null)
			{
				GameObject gameObject = new GameObject("FlurryGameObject");
				gameObject.AddComponent<FlurryBehaviourScript>();
				EW2U4DontDestroy.Apply(gameObject);
				m_goFlurry = gameObject;
			}
		}

		private static int UNIXTime()
		{
			return (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
		}

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static Dictionary<string, object> GetSystemParameters()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale");
			AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]);
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.os.Build$VERSION");
			dictionary.Add("Language", androidJavaObject.Call<string>("getLanguage", new object[0]));
			dictionary.Add("Country", androidJavaObject.Call<string>("getCountry", new object[0]));
			dictionary.Add("OS version", androidJavaClass2.GetStatic<string>("RELEASE"));
			return dictionary;
		}
#endif
	}

	public static void SetAppVersion(string version)
	{
		FlurryLogger.Debug("SetAppVersion - Started, set to \"{0}\"", version ?? "null");
		Impl.SetAppVersion(version);
		FlurryLogger.Debug("SetAppVersion - Finished");
	}

	public static string GetFlurryAgentVersion()
	{
		FlurryLogger.Debug("GetFlurryAgentVersion - Started");
		string flurryAgentVersion = Impl.GetFlurryAgentVersion();
		FlurryLogger.Debug("GetFlurryAgentVersion - Finished, result is \"{0}\"", flurryAgentVersion ?? "null");
		return flurryAgentVersion;
	}

	public static void SetShowErrorInLogEnabled(bool value)
	{
		FlurryLogger.Debug("SetShowErrorInLogEnabled - Started, set to \"{0}\"", value);
		Impl.SetShowErrorInLogEnabled(value);
		FlurryLogger.Debug("SetShowErrorInLogEnabled - Finished");
	}

	public static void SetDebugLogEnabled(bool value)
	{
		FlurryLogger.Debug("SetDebugLogEnabled - Started, set to \"{0}\"", value);
		Impl.SetDebugLogEnabled(value);
		FlurryLogger.Debug("SetDebugLogEnabled - Finished");
	}

	public static void SetSessionContinueSeconds(int seconds)
	{
		FlurryLogger.Debug("SetSessionContinueSeconds - Started, set to \"{0}\"", seconds);
		Impl.SetSessionContinueSeconds(seconds);
		FlurryLogger.Debug("SetSessionContinueSeconds - Finished");
	}

	public static void SetSecureTransportEnabled(bool value)
	{
		FlurryLogger.Debug("SetSecureTransportEnabled - Started, set to \"{0}\"", value);
		Impl.SetSecureTransportEnabled(value);
		FlurryLogger.Debug("SetSecureTransportEnabled - Finished");
	}

	public static string GetUserID()
	{
		FlurryLogger.Debug("GetUserID - Started");
		string text = Impl.GetUserID() ?? "Undefined";
		FlurryLogger.Debug("GetUserID - Finished, result is \"{0}\"", text ?? "null");
		return text;
	}

	public static void StartSession(string apiKey)
	{
		FlurryLogger.Debug("StartSession - Started, apiKey: \"{0}\"", apiKey ?? "null");
		Impl.StartSession(apiKey);
		FlurryLogger.Debug("StartSession - Finished");
	}

	public static void StopSession()
	{
		FlurryLogger.Debug("StopSession - Started");
		Impl.StopSession();
		FlurryLogger.Debug("StopSession - Finished");
	}

	public static void LogEvent(string eventTypeId, Dictionary<string, object> eventParams)
	{
		FlurryLogger.Debug("LogEvent - Started, event \"{0}\"", eventTypeId ?? "null");
		string text = string.Empty;
		if (eventParams != null && eventParams.Count > 0)
		{
			foreach (KeyValuePair<string, object> eventParam in eventParams)
			{
				text += string.Format("\n\t{0}: \"{1}\"", eventParam.Key, eventParam.Value ?? "null");
			}
		}
		else
		{
			text = "<empty>";
		}
		Impl.LogEvent(eventTypeId, eventParams);
		FlurryLogger.Debug("LogEvent - Finished");
	}

	public static void SetSessionReportsOnCloseEnabled(bool sendSessionReportsOnClose)
	{
		FlurryLogger.Debug("SetSessionReportsOnCloseEnabled - Started, set to \"{0}\"", sendSessionReportsOnClose);
		Impl.SetSessionReportsOnCloseEnabled(sendSessionReportsOnClose);
		FlurryLogger.Debug("SetSessionReportsOnCloseEnabled - Finished");
	}

	public static void SetSessionReportsOnPauseEnabled(bool setSessionReportsOnPauseEnabled)
	{
		FlurryLogger.Debug("SetSessionReportsOnPauseEnabled - Started, set to \"{0}\"", setSessionReportsOnPauseEnabled);
		Impl.SetSessionReportsOnPauseEnabled(setSessionReportsOnPauseEnabled);
		FlurryLogger.Debug("SetSessionReportsOnPauseEnabled - Finished");
	}

	public static void SetEventLoggingEnabled(bool value)
	{
		FlurryLogger.Debug("SetEventLoggingEnabled - Started, set to \"{0}\"", value);
		Impl.SetEventLoggingEnabled(value);
		FlurryLogger.Debug("SetEventLoggingEnabled - Finished");
	}
}
