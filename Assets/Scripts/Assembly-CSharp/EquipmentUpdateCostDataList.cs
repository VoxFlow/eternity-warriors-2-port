using UnityEngine;

public class EquipmentUpdateCostDataList : ScriptableObject
{
	public EquipmentUpdateCostData[] _items;

	public EquipmentUpdateCostData[] Items
	{
		get
		{
			return _items;
		}
	}
}
