using UnityEngine;

public class AFlurry
{
	private static AndroidJavaClass _af;

	public static AndroidJavaClass af
	{
		get
		{
			if (_af == null)
			{
				_af = new AndroidJavaClass("com.glu.plugins.AFlurry");
			}
			return _af;
		}
	}

	public static void SetDebug(bool debug)
	{
		AF_SetDebug(debug);
	}

	public static void SetExtras(params string[] parameters)
	{
		AF_SetExtras(parameters);
	}

	public static void StartSession(string key)
	{
		AF_StartSession(key);
	}

	public static void LogEvent(string eventId)
	{
		AF_LogEvent(eventId, false);
	}

	public static void LogEventTimed(string eventId)
	{
		AF_LogEvent(eventId, true);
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
		AF_LogEvent(eventId, parameters, false);
	}

	public static void LogEventTimed(string eventId, params string[] parameters)
	{
		AF_LogEvent(eventId, parameters, true);
	}

	public static void EndTimedEvent(string eventId)
	{
		AF_EndTimedEvent(eventId);
	}

	public static void EndSession()
	{
		AF_EndSession();
	}

	private static void AF_SetDebug(bool debug)
	{
		af.CallStatic("SetDebug", debug);
	}

	private static void AF_SetExtras(string[] parameters)
	{
		af.CallStatic("SetExtras", false, parameters);
	}

	private static void AF_StartSession(string key)
	{
		af.CallStatic("StartSession", key);
	}

	private static void AF_LogEvent(string eventId, bool timed)
	{
		af.CallStatic("LogEvent", eventId, timed);
	}

	private static void AF_LogEvent(string eventId, string[] parameters, bool timed)
	{
		af.CallStatic("LogEvent", eventId, parameters, timed);
	}

	private static void AF_EndTimedEvent(string eventId)
	{
		af.CallStatic("EndTimedEvent", eventId);
	}

	private static void AF_EndSession()
	{
		af.CallStatic("EndSession");
	}
}
