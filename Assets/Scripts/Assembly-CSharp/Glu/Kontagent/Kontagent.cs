using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Glu.Kontagent
{
	public static class Kontagent
	{
		private class KontagentLogger : Logger
		{
			public static void Debug(string format, params object[] args)
			{
				string message = string.Format(format, args);
				Logger.log(LOG_TYPE.Flurry, message, false);
			}
		}

		private static Regex _alphaNumericSubRegex = new Regex("^[A-Za-z0-9_-]*$");


		private static void KontagentStartSession(string apiKey, bool testMode, bool trusted, string integrityDetails, string appVersion)
		{
		}

		private static void KontagentCustomEvent(string name, string st1, string st2, string st3, string level, string val, string data)
		{
		}

		private static void KontagentRevenueTracking(int val)
		{
		}

		private static string KontagentGetUserIDString()
		{
			return string.Empty;
		}

		private static string DictionaryToJSON(Dictionary<string, string> dict)
		{
			if (dict == null)
			{
				return null;
			}
			string text = "{";
			foreach (KeyValuePair<string, string> item in dict)
			{
				if (text != "{")
				{
					text += ",";
				}
				text += "\"";
				text += item.Key;
				text += "\":\"";
				text += item.Value;
				text += "\"";
			}
			text += "}";
			if (text == "{}")
			{
				text = null;
			}
			return text;
		}

		private static void CheckStringParam(string paramName, string param)
		{
			if (!_alphaNumericSubRegex.IsMatch(param))
			{
			}
			if (param.Length <= 32)
			{
			}
		}

		public static void StartSession(string apiKey)
		{
			StartSession(apiKey, false);
		}

		public static void StartSession(string apiKey, bool testMode)
		{
			KontagentLogger.Debug("StartSession:{0}", apiKey);
			string appVersion = "0.0.0";
			if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
			{
				appVersion = AppManager.Instance.BuildInfo.AppVersion;
			}
			KontagentStartSession(apiKey, testMode, !Integrity.IsJailbroken(), DictionaryToJSON(Integrity.GetDetails()), appVersion);
		}

		public static void LogEvent(string name, string st1, string st2, string st3, int? level, int? val)
		{
			LogEvent(name, st1, st2, st3, level, val, null);
		}

		public static void LogEvent(string name, string st1, string st2, string st3, int? val)
		{
			LogEvent(name, st1, st2, st3, GameManager.Instance.PlayerProfile.CurrentLevel, val, null);
		}

		public static void LogEvent(string name, string st1, string st2, string st3, int? val, Dictionary<string, string> data)
		{
			LogEvent(name, st1, st2, st3, GameManager.Instance.PlayerProfile.CurrentLevel, val, data);
		}

		public static void LogEvent(string name, string st1, string st2, string st3, int? level, int? val, Dictionary<string, string> data)
		{
			string text = ((!level.HasValue) ? null : level.Value.ToString());
			string text2 = ((!val.HasValue) ? null : val.Value.ToString());
			List<string> list = new List<string>();
			if (st1 != null)
			{
				if (AJavaTools.DeviceInfo.IsDeviceRooted())
				{
					name = "ZJB_" + st1;
				}
				list.Add("st1");
				list.Add(st1);
			}
			if (st2 != null)
			{
				list.Add("st2");
				list.Add(st2);
			}
			if (st3 != null)
			{
				list.Add("st3");
				list.Add(st3);
			}
			if (text != null)
			{
				list.Add("l");
				list.Add(text);
			}
			if (text2 != null)
			{
				list.Add("v");
				list.Add(text2);
			}
			if (data != null)
			{
				foreach (KeyValuePair<string, string> datum in data)
				{
					list.Add(datum.Key);
					list.Add(datum.Value);
				}
			}
			AStats.Kontagent.LogEvent(name, list.ToArray());
		}

		public static void RevenueTracking(int val)
		{
			AStats.Kontagent.RevenueTracking(val);
		}

		public static string GetUserID()
		{
			return KontagentGetUserIDString();
		}
	}
}
