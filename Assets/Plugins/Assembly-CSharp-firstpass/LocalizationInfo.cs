public class LocalizationInfo
{
	private static string APP_GetLanguage()
	{
		return AJavaTools.DeviceInfo.GetDeviceLocale();
	}

	private static string APP_GetCountry()
	{
		return AJavaTools.DeviceInfo.GetDeviceCountry();
	}

	public static string GetLanguage()
	{
		return APP_GetLanguage();
	}

	public static string GetCountry()
	{
		return APP_GetCountry();
	}
}
