using UnityEngine;

public static class NativeUtils
{
	public enum NetworkType
	{
		NetNone = 0,
		NetWiFi = 1,
		Net3G = 2
	}

	public static bool IsNetworkAvailable()
	{
		int num = NetworkStatus();
		Debug.Log("NetworkStatus = " + num);
		return num != 0;
	}

	private static int NetworkStatus()
	{
		return 0;
	}

	public static void ReportMemory(string eventName)
	{
	}

	public static int GetCurrentMemoryBytes()
	{
		return MT_GetCurrentMemoryBytes();
	}

	private static int MT_GetCurrentMemoryBytes()
	{
		return -1;
	}
}
