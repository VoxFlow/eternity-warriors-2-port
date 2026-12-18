using UnityEngine;

public class DailyBonusDataList : ScriptableObject
{
	public DailyBonusData[] _items;

	public DailyBonusData[] Items
	{
		get
		{
			return _items;
		}
	}
}
