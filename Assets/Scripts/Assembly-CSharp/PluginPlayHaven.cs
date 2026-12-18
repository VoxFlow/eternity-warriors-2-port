using System;
using UnityEngine;

[Serializable]
public class PluginPlayHaven
{
	public static string _token;

	public static string _secretKey;

	public static void Init(string token, string secretKey)
	{
		_token = token;
		_secretKey = secretKey;
	}

	public static void ShowWindow(string placement)
	{
		if (Application.internetReachability != NetworkReachability.NotReachable)
		{
			PlayHavenInterface.StartPublisherContentRequest(placement, false, false);
		}
	}

	public static int GetBadgeNumber()
	{
		return 0;
	}
}
