using UnityEngine;

public class MissionDataList : ScriptableObject
{
	public MissionData[] _items;

	public MissionData[] Items
	{
		get
		{
			return _items;
		}
	}
}
