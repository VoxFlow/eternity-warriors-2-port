using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionDataBase : IEnumerable, IEnumerable<MissionData>
{
	private Dictionary<string, MissionData> _database;

	private List<MissionData> _missionList;

	private int _currentMission;

	public MissionData this[string id]
	{
		get
		{
			if (id == null)
			{
				Debug.LogError("mission name == null");
			}
			MissionData value;
			if (_database.TryGetValue(id, out value))
			{
				return value;
			}
			return null;
		}
	}

	public Dictionary<string, MissionData> Database
	{
		get
		{
			return _database;
		}
	}

	public List<MissionData> DataList
	{
		get
		{
			return _missionList;
		}
	}

	public MissionDataBase(List<MissionData> list)
	{
		_database = new Dictionary<string, MissionData>();
		_missionList = list;
		_currentMission = 0;
		foreach (MissionData item in list)
		{
			try
			{
				_database.Add(item.Id, item);
			}
			catch
			{
				Debug.LogError("Duplicated item found in database: " + item._id);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public int Count()
	{
		return _database.Count;
	}

	public IEnumerator<MissionData> GetEnumerator()
	{
		return _database.Values.GetEnumerator();
	}

	public MissionData getCurrentMission()
	{
		return _missionList[_currentMission];
	}

	public int getCurrentMissionIndex()
	{
		return _currentMission;
	}

	public void setCurrentMission()
	{
		_currentMission = 0;
		foreach (MissionData mission in _missionList)
		{
			if (!GameManager.Instance.PlayerProfile.MissionIsFinished(mission.Id) || !GameManager.Instance.PlayerProfile.MissionHasGetReward(mission.Id))
			{
				return;
			}
			_currentMission++;
		}
		_currentMission--;
	}

	public int getSpecialCount()
	{
		int num = 0;
		foreach (MissionData mission in _missionList)
		{
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(mission.Id))
			{
				num++;
				if (mission.Type == MissionType.FinishTower && !GameManager.Instance.PlayerProfile.MissionHasGetReward(mission.Id))
				{
					return num;
				}
			}
		}
		return num;
	}
}
