using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : IEnumerable, IEnumerable<Enemy>
{
	private Dictionary<string, Enemy> _IdDatabase;

	private Dictionary<string, Enemy> _nameDatabase;

	public GameObject this[string enemyId]
	{
		get
		{
			Enemy value;
			if (_IdDatabase.TryGetValue(enemyId, out value))
			{
				return value.Prefab;
			}
			Logger.logError(LOG_TYPE.EnemyManager, "can not find enemy ,id: " + enemyId);
			return null;
		}
	}

	private Dictionary<string, Enemy> DataBase
	{
		get
		{
			return _IdDatabase;
		}
	}

	public EnemyManager(EnemyList list)
	{
		_IdDatabase = new Dictionary<string, Enemy>();
		_nameDatabase = new Dictionary<string, Enemy>();
		Enemy[] allEnemys = list._allEnemys;
		foreach (Enemy enemy in allEnemys)
		{
			if (string.IsNullOrEmpty(enemy.Id))
			{
				Logger.logError(LOG_TYPE.EnemyManager, "enemy id is null");
				continue;
			}
			try
			{
				_IdDatabase.Add(enemy.Id, enemy);
			}
			catch
			{
				Logger.logError(LOG_TYPE.EnemyManager, "Duplicated enemy found in database: " + enemy.Id);
			}
			if (string.IsNullOrEmpty(enemy.PrefabName))
			{
				Logger.logError(LOG_TYPE.EnemyManager, "PrefabName id is null : " + enemy.Id);
			}
			else if (!_nameDatabase.ContainsKey(enemy.PrefabName))
			{
				_nameDatabase.Add(enemy.PrefabName, enemy);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Enemy GetEnemyWithName(string name)
	{
		Enemy value;
		if (_nameDatabase.TryGetValue(name, out value))
		{
			return value;
		}
		Logger.logError(LOG_TYPE.EnemyManager, "can not find enemy ,name: " + name);
		return null;
	}

	public Enemy GetEnemyWithId(string enemyId)
	{
		Enemy value;
		if (_IdDatabase.TryGetValue(enemyId, out value))
		{
			return value;
		}
		Logger.logError(LOG_TYPE.EnemyManager, "can not find enemy ,name: " + enemyId);
		return null;
	}

	public IEnumerator<Enemy> GetEnumerator()
	{
		return _IdDatabase.Values.GetEnumerator();
	}
}
