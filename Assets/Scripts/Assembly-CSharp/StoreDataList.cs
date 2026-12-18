using System.Collections.Generic;
using UnityEngine;

public class StoreDataList : ScriptableObject
{
	public StoreData[] _dataTable;

	public void copy(List<StoreData> list)
	{
		_dataTable = new StoreData[list.Count];
		for (int i = 0; i < _dataTable.Length; i++)
		{
			_dataTable[i] = list[i];
		}
	}
}
