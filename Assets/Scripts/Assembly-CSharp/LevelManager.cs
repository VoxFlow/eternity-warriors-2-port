using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : IEnumerable, IEnumerable<LevelData>
{
	private Dictionary<string, LevelData> _database;

	public LevelData this[string name]
	{
		get
		{
			LevelData value;
			if (_database.TryGetValue(name, out value))
			{
				return value;
			}
			Logger.logError(LOG_TYPE.EnemyManager, "can not find Level: " + name);
			return null;
		}
	}

	public LevelManager(LevelDataBase list)
	{
		_database = new Dictionary<string, LevelData>();
		LevelData[] dataTable = list._dataTable;
		foreach (LevelData levelData in dataTable)
		{
			if (string.IsNullOrEmpty(levelData._levelId))
			{
				Logger.logError(LOG_TYPE.EnemyManager, "LevelManager id is null");
				continue;
			}
			try
			{
				_database.Add(levelData._levelId, levelData);
			}
			catch
			{
				Logger.logError(LOG_TYPE.EnemyManager, "Duplicated level Id found in database: " + levelData._levelId);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public static string changeToNormalLevel(string id)
	{
		if (isHardLevel(id))
		{
			id = id.Substring(0, id.Length - 2);
		}
		return id;
	}

	public static bool isUnlockHardMode()
	{
		bool result = GameManager.Instance.PlayerProfile.IsLevelUnLocked("tower_01_level_06_hard");
		if (GameManager.Instance.PlayerProfile.ShowHardModePopup == 0)
		{
			GameManager.Instance.PlayerProfile.ShowHardModePopup = 1;
		}
		return result;
	}

	public IEnumerator<LevelData> GetEnumerator()
	{
		return _database.Values.GetEnumerator();
	}

	public string GetNextLevel(string currentLevel)
	{
		string result = string.Empty;
		LevelData levelData = _database[currentLevel];
		if (levelData._difficulty.ToUpper() == "TUTORIAL")
		{
			return result;
		}
		bool flag = false;
		foreach (LevelData value in _database.Values)
		{
			if (value._towerId.ToUpper() == levelData._towerId.ToUpper() && isHardLevel(value._levelId) == isHardLevel(currentLevel) && value._floor_Id == levelData._floor_Id + 1)
			{
				flag = true;
				result = value._levelId;
			}
		}
		if (!flag)
		{
			return currentLevel;
		}
		return result;
	}

	public static bool isHardLevel(string id)
	{
		return id[id.Length - 1] == 'h' && id[id.Length - 2] == '_';
	}

	public bool IsEndLessModeUnlockMessageShowed(string curLevelId)
	{
		bool result = false;
		LevelData levelData = _database[curLevelId];
		string level = GetLevel(levelData._towerId, "ENDLESS", 1);
		if (string.Empty == level)
		{
			return true;
		}
		if (GameManager.Instance.PlayerProfile.LevelUnlocked.ContainsKey(level))
		{
			int num = GameManager.Instance.PlayerProfile.LevelUnlocked[level];
			if (num == 2)
			{
				result = true;
			}
		}
		return result;
	}

	public void SetEndlessModeUnlockShowed(string curLevelId)
	{
		LevelData levelData = _database[curLevelId];
		string level = GetLevel(levelData._towerId, "ENDLESS", 1);
		GameManager.Instance.PlayerProfile.LevelUnlocked[level] = 2;
	}

	public bool IsNormalModeLast(string curLevelId)
	{
		LevelData levelData = _database[curLevelId];
		bool flag = false;
		string difficulty = levelData._difficulty;
		if (difficulty.ToUpper() != "NORMAL")
		{
			return false;
		}
		foreach (LevelData value in _database.Values)
		{
			if (value._difficulty.ToUpper() == difficulty.ToUpper() && value._towerId.ToUpper() == levelData._towerId.ToUpper() && value._floor_Id == levelData._floor_Id + 1)
			{
				flag = true;
				break;
			}
		}
		return !flag;
	}

	public void TryUnlockEndless(string curLevelId)
	{
		LevelData levelData = _database[curLevelId];
		bool flag = false;
		string difficulty = levelData._difficulty;
		if (difficulty.ToUpper() != "NORMAL")
		{
			return;
		}
		foreach (LevelData value in _database.Values)
		{
			if (value._difficulty.ToUpper() == difficulty.ToUpper() && value._towerId.ToUpper() == levelData._towerId.ToUpper() && value._floor_Id == levelData._floor_Id + 1)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			string level = GetLevel(levelData._towerId, "ENDLESS", 1);
			GameManager.Instance.PlayerProfile.UnlockLevel(level, 1);
		}
	}

	public void TryUnlockNextTower(string curLevelId)
	{
		LevelData levelData = _database[curLevelId];
		string text = levelData._towerId;
		if (isHardLevel(curLevelId))
		{
			text = text.Substring(0, text.Length - 2);
		}
		TowerData towerData = GameManager.Instance.GetTowerData(text);
		if (towerData._isDungeon)
		{
			return;
		}
		string nextTowerId = GameManager.Instance.GetNextTowerId(towerData._towerId);
		if (string.Empty == nextTowerId)
		{
			return;
		}
		bool flag = false;
		foreach (LevelData value in _database.Values)
		{
			if (value._towerId.ToUpper() == levelData._towerId.ToUpper() && value._floor_Id == levelData._floor_Id + 1)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			GameManager.Instance.PlayerProfile.UnlockTower(nextTowerId);
		}
	}

	public string GetLevel(string towerId, string difficulty, int floor)
	{
		string text = string.Empty;
		foreach (LevelData value in _database.Values)
		{
			if (value._towerId.ToUpper() == towerId.ToUpper() && value._difficulty.ToUpper() == difficulty.ToUpper() && value._floor_Id == floor)
			{
				text = value._levelId;
				break;
			}
		}
		if (GameManager.Instance.IsHardMode && text.Length != 0)
		{
			text += "_h";
		}
		return text;
	}

	public List<LevelData> GetSortedLevelList(string towerId)
	{
		if (GameManager.Instance.IsHardMode)
		{
			towerId += "_h";
		}
		List<LevelData> list = new List<LevelData>();
		foreach (LevelData value in _database.Values)
		{
			if (value._towerId.ToUpper() == towerId.ToUpper() && value._difficulty.ToUpper() != "TUTORIAL")
			{
				list.Add(value);
			}
		}
		Glu.EngineCompat.EW2U4Sort.Sort(list, LevelDataCompare); // PORT (CD-038): the shipped corlib's List.Sort order for equal elements
		return list;
	}

	public List<LevelData> GetSortedLevelList()
	{
		List<LevelData> list = new List<LevelData>();
		foreach (LevelData value in _database.Values)
		{
			if (value._difficulty.ToUpper() != "TUTORIAL")
			{
				list.Add(value);
			}
		}
		Glu.EngineCompat.EW2U4Sort.Sort(list, LevelDataCompare); // PORT (CD-038): the shipped corlib's List.Sort order for equal elements
		return list;
	}

	public string GetLastLockedLevel_Dungeon(string dungeonId)
	{
		Dictionary<string, int> levelUnlocked = GameManager.Instance.PlayerProfile.LevelUnlocked;
		if (GameManager.Instance.PlayerProfile.TowerUnlocked.ContainsKey(dungeonId))
		{
			List<LevelData> sortedLevelList = GetSortedLevelList(dungeonId);
			for (int num = sortedLevelList.Count; num > 0; num--)
			{
				if (levelUnlocked.ContainsKey(sortedLevelList[num - 1]._levelId))
				{
					return sortedLevelList[num - 1]._levelId;
				}
			}
		}
		return dungeonId + "_locked";
	}

	public string GetLastLockedLevel()
	{
		Dictionary<string, int> levelUnlocked = GameManager.Instance.PlayerProfile.LevelUnlocked;
		string text = "tower_02";
		if (GameManager.Instance.PlayerProfile.TowerUnlocked.ContainsKey(text))
		{
			List<LevelData> sortedLevelList = GetSortedLevelList(text);
			for (int num = sortedLevelList.Count; num > 0; num--)
			{
				if (levelUnlocked.ContainsKey(sortedLevelList[num - 1]._levelId))
				{
					return sortedLevelList[num - 1]._levelId;
				}
			}
		}
		text = "tower_01";
		List<LevelData> sortedLevelList2 = GetSortedLevelList(text);
		for (int num2 = sortedLevelList2.Count; num2 > 0; num2--)
		{
			if (levelUnlocked.ContainsKey(sortedLevelList2[num2 - 1]._levelId))
			{
				return sortedLevelList2[num2 - 1]._levelId;
			}
		}
		return sortedLevelList2[0]._levelId;
	}

	public string GetTutorialLevel()
	{
		foreach (LevelData value in _database.Values)
		{
			if (value._levelId.Equals("tower_01_level_00_tutorial"))
			{
				return value._levelId;
			}
		}
		Debug.LogError("there is no tutorial level");
		return "tower_01_level_00_tutorial";
	}

	private int LevelDataCompare(LevelData item1, LevelData item2)
	{
		if (item1._floor_Id == item2._floor_Id)
		{
			return 0;
		}
		if (item1._floor_Id < item2._floor_Id)
		{
			return -1;
		}
		return 1;
	}
}
