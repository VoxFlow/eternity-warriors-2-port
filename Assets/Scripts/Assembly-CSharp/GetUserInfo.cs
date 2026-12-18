using UnityEngine;

public class GetUserInfo : MonoBehaviour
{
	public static string GetMacaddress()
	{
		return "GetMacaddress";
	}

	public static string GetUDID()
	{
		return "GetUDID";
	}

	public static string GetOpenUDID()
	{
		return AJavaTools.DeviceInfo.GetAndroidID();
	}

	public static string GetSecureUDID()
	{
		return "GetSecureUDID";
	}

	public static string GetCurrentVersionString()
	{
		return "GetCurrentVersionString";
	}

	public static string GetCurrentBuildString()
	{
		return "GetCurrentBuildString";
	}

	public static string GetIOSVersionString()
	{
		return "GetIOSVersionString";
	}

	public static string GetCurrentPlatformName()
	{
		return "GetCurrentPlatformName";
	}
}
