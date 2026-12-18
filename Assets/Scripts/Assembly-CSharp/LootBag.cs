using System.Collections.Generic;

public static class LootBag
{
	public static int _scCount = 200;

	public static int _elementCount = 20;

	public static Dictionary<string, int> _equipmentList = new Dictionary<string, int>();

	public static bool _hasCraft = false;

	public static EquipAttributes _craftAttributes;

	public static bool AddMoney(int count)
	{
		bool result = false;
		if (_scCount + count >= 0)
		{
			_scCount += count;
			result = true;
		}
		return result;
	}

	public static void AddEquipment(string itemId)
	{
		if (_equipmentList == null)
		{
			_equipmentList = new Dictionary<string, int>();
		}
		if (_equipmentList.ContainsKey(itemId))
		{
			_equipmentList[itemId] = 1 + _equipmentList[itemId];
		}
		else
		{
			_equipmentList[itemId] = 1;
		}
	}

	public static bool DeconstructEquipment(string itemId)
	{
		if (_equipmentList.ContainsKey(itemId) && _equipmentList[itemId] >= 1)
		{
			Dictionary<string, int> equipmentList;
			Dictionary<string, int> dictionary = (equipmentList = _equipmentList);
			string key2;
			string key = (key2 = itemId);
			int num = equipmentList[key2];
			dictionary[key] = num - 1;
			_elementCount++;
			return true;
		}
		return false;
	}

	public static bool AddElement(int count)
	{
		if (_elementCount + count >= 0)
		{
			_elementCount += count;
		}
		return false;
	}
}
