using System.Collections;
using System.Collections.Generic;

public class StoreDatabase : IEnumerable, IEnumerable<StoreData>
{
	private Dictionary<string, StoreData> _database;

	public StoreData this[string name]
	{
		get
		{
			StoreData value;
			if (_database.TryGetValue(name, out value))
			{
				return value;
			}
			return null;
		}
	}

	public StoreDatabase()
	{
		_database = new Dictionary<string, StoreData>();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(StoreData item)
	{
	}

	public IEnumerator<StoreData> GetEnumerator()
	{
		return _database.Values.GetEnumerator();
	}
}
