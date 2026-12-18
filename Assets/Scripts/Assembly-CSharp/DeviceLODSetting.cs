using UnityEngine;

public class DeviceLODSetting : ScriptableObject
{
	public DeviceLOD[] LODSettings;

	public int _standaloneDefaultLevel;

	public int _iphoneDefaultLevel;

	public int _androidDefaultLevel;
}
