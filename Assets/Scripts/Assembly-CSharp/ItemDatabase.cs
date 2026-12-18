using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDatabase : IEnumerable, IEnumerable<ItemData>
{
	private Dictionary<string, ItemData> _database;

	private StoreDatabase _storeDatabase;

	public ItemData this[string name]
	{
		get
		{
			ItemData value;
			if (_database.TryGetValue(name, out value))
			{
				return value;
			}
			return null;
		}
	}

	public StoreDatabase StoreDatabase
	{
		get
		{
			return _storeDatabase;
		}
	}

	public ItemDatabase(ItemDataList[] itemDataLists)
	{
		_database = new Dictionary<string, ItemData>();
		_storeDatabase = new StoreDatabase();
		foreach (ItemDataList itemDataList in itemDataLists)
		{
			ItemData[] items = itemDataList.Items;
			foreach (ItemData itemData in items)
			{
				try
				{
					_database.Add(itemData._nameId, itemData);
				}
				catch
				{
					Debug.LogError("Duplicated item found in database: " + itemData._nameId);
				}
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<ItemData> GetEnumerator()
	{
		return _database.Values.GetEnumerator();
	}
}
