using System.Collections;
using System.Collections.Generic;

public class MapManager : IEnumerable, IEnumerable<MapData>
{
	private Dictionary<string, MapData> _database;

	public MapData this[string name]
	{
		get
		{
			MapData value;
			if (_database.TryGetValue(name, out value))
			{
				return value;
			}
			Logger.logError(LOG_TYPE.EnemyManager, "can not find mapData: " + name);
			return null;
		}
	}

	public MapManager(MapDataBase[] list)
	{
		_database = new Dictionary<string, MapData>();
		foreach (MapDataBase mapDataBase in list)
		{
			MapData[] dataTable = mapDataBase._dataTable;
			foreach (MapData mapData in dataTable)
			{
				if (string.IsNullOrEmpty(mapData._mapId))
				{
					Logger.logError(LOG_TYPE.EnemyManager, "MapId id is null");
					continue;
				}
				try
				{
					_database.Add(mapData._mapId, mapData);
				}
				catch
				{
					Logger.logError(LOG_TYPE.EnemyManager, "Duplicated Map Id found in database: " + mapData._mapId);
				}
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<MapData> GetEnumerator()
	{
		return _database.Values.GetEnumerator();
	}
}
