using System;
using UnityEngine;

[Serializable]
public class MissionData
{
	public string _id;

	public MissionType _type;

	public string _subMissionType;

	public float _targetNumber;

	public int _group;

	public string _description;

	public int _starLevel;

	public int _finishStarLevel;

	public int _reward;

	public GameObject _thumbIconPrefab;

	public int _order;

	public bool _new;

	public string _achievementId;

	public int _rewardType;

	public int _difficulty;

	public string Id
	{
		get
		{
			return _id;
		}
	}

	public MissionType Type
	{
		get
		{
			return _type;
		}
	}

	public string SubMissionType
	{
		get
		{
			return _subMissionType;
		}
	}

	public float TargetNumber
	{
		get
		{
			return _targetNumber;
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
	}

	public int StarLevel
	{
		get
		{
			return _starLevel;
		}
	}

	public int FinishStarLevel
	{
		get
		{
			return _finishStarLevel;
		}
	}

	public int Reward
	{
		get
		{
			return _reward;
		}
	}

	public GameObject ThumbIconPrefab
	{
		get
		{
			return _thumbIconPrefab;
		}
	}

	public int Order
	{
		get
		{
			return _order;
		}
	}

	public bool New
	{
		get
		{
			return _new;
		}
		set
		{
			_new = value;
		}
	}

	public string AchievementId
	{
		get
		{
			return _achievementId;
		}
	}

	public int Group
	{
		get
		{
			return _group;
		}
	}

	public bool isDailyMission()
	{
		return _group == 0;
	}
}
