public static class DeviceNameChecker
{
	public static string GetMachineName()
	{
		return string.Empty;
	}

	public static int GetDefaultLevel(DeviceLODSetting settings)
	{
		return 3;
	}

	public static int GetDeviceLevelFromSetting(DeviceLODSetting settings)
	{
		string machineName = GetMachineName();
		DeviceLOD[] lODSettings = settings.LODSettings;
		foreach (DeviceLOD deviceLOD in lODSettings)
		{
			if (machineName.Contains(deviceLOD._deviceName))
			{
				return deviceLOD._level;
			}
		}
		return GetDefaultLevel(settings);
	}
}
