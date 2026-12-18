using System.Collections;
using System.Collections.Generic;

public class EnemyDataManager : IEnumerable, IEnumerable<EnemyData>
{
	private Dictionary<string, EnemyData> _database;

	public EnemyData this[string name]
	{
		get
		{
			EnemyData value;
			if (_database.TryGetValue(name, out value))
			{
				return value;
			}
			Logger.logError(LOG_TYPE.EnemyDataManager, "can not find enemy data: " + name);
			return null;
		}
	}

	public EnemyDataManager(EnemyDataBase list)
	{
		_database = new Dictionary<string, EnemyData>();
		EnemyData[] dataTable = list.dataTable;
		foreach (EnemyData enemyData in dataTable)
		{
			if (string.IsNullOrEmpty(enemyData._id))
			{
				Logger.logError(LOG_TYPE.EnemyDataManager, "enemy date id is null");
				continue;
			}
			try
			{
				_database.Add(enemyData._id, enemyData);
			}
			catch
			{
				Logger.logError(LOG_TYPE.EnemyDataManager, "Duplicated enemy data found in database: " + enemyData._id);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<EnemyData> GetEnumerator()
	{
		return _database.Values.GetEnumerator();
	}
}
