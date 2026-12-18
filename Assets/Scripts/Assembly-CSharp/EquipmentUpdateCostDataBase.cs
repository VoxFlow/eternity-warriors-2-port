public class EquipmentUpdateCostDataBase
{
	private EquipmentUpdateCostDataList _database;

	public EquipmentUpdateCostDataBase(EquipmentUpdateCostDataList dataLists)
	{
		_database = dataLists;
	}

	public Cost GetCostData(int level, int colorIndex, int forgeTime)
	{
		Cost result = null;
		if (_database != null)
		{
			EquipmentUpdateCostData[] items = _database.Items;
			foreach (EquipmentUpdateCostData equipmentUpdateCostData in items)
			{
				if (equipmentUpdateCostData.Level == level && equipmentUpdateCostData.ColorIndex == colorIndex && equipmentUpdateCostData.Price.Length > forgeTime)
				{
					result = equipmentUpdateCostData.Price[forgeTime];
					break;
				}
			}
		}
		return result;
	}
}
