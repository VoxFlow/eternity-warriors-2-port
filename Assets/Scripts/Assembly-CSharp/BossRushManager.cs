using System;
using UnityEngine;

public class BossRushManager : MonoBehaviour
{
	private static BossRushManager _instance;

	public BossRushLevelDataList _levelDatas;

	public static BossRushManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(BossRushManager)) as BossRushManager;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public string getLevelId(int index)
	{
		return (!GameManager.Instance.IsHardMode) ? _levelDatas.Levels[index]._levelId : (_levelDatas.Levels[index]._levelId + "_h");
	}

	public int getBossTimeStep(int levelIndex, int stepIndex)
	{
		return _levelDatas._levels[levelIndex]._bossTimeStep[stepIndex];
	}

	public void checkReset()
	{
		if (GameManager.Instance.IsServerTimeValid())
		{
			DateTime t = GameManager.Instance.GetRealServerTime().ToLocalTime();
			DateTime lastBossRushRefreshTime = GameManager.Instance.PlayerProfile.LastBossRushRefreshTime;
			DateTime refreashTime = getRefreashTime(true);
			if (DateTime.Compare(lastBossRushRefreshTime, refreashTime) < 0 && DateTime.Compare(t, refreashTime) > 0)
			{
				GameManager.Instance.PlayerProfile.resetBossRush(refreashTime);
			}
		}
	}

	public DateTime getRefreashTime()
	{
		return getRefreashTime(false);
	}

	public DateTime getRefreashTime(bool useServerTime)
	{
		if (!useServerTime || !GameManager.Instance.IsServerTimeValid())
		{
			return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, _levelDatas._refreshHour, _levelDatas._refreshMin, 0);
		}
		DateTime dateTime = GameManager.Instance.GetRealServerTime().ToLocalTime();
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, _levelDatas._refreshHour, _levelDatas._refreshMin, 0);
	}

	private void Update()
	{
	}

	public int getRecommendLevel(int index)
	{
		return _levelDatas._levels[index]._recommendLevel;
	}

	public int getFinishCount(int index)
	{
		return GameManager.Instance.PlayerProfile.getBossRushCount(index);
	}

	public void finishLevel(int index)
	{
		if (getRemainTimes(index) > 0)
		{
			GameManager.Instance.PlayerProfile.addBossRushCount(index);
		}
	}

	public int getTotalFinishTimes()
	{
		int num = 0;
		for (int i = 0; i < _levelDatas._levels.Length; i++)
		{
			num += getFinishCount(i);
		}
		return num;
	}

	public int getIndex(string id)
	{
		if (GameManager.Instance.IsHardMode)
		{
			id = id.Substring(0, id.Length - 2);
		}
		BossRushLevelData[] levels = _levelDatas.Levels;
		foreach (BossRushLevelData bossRushLevelData in levels)
		{
			if (id == bossRushLevelData._levelId)
			{
				return bossRushLevelData._index;
			}
		}
		return -1;
	}

	public int getReward(out bool isHc, int index)
	{
		BossRushLevelData bossRushLevelData = _levelDatas.Levels[index];
		isHc = bossRushLevelData._rewardHc != 0;
		return (!isHc) ? bossRushLevelData._rewardSc : bossRushLevelData._rewardHc;
	}

	public int getMaxFinishTimes(int index)
	{
		return _levelDatas.Levels[index]._maxFinishTime;
	}

	public int getRemainTimes(int index)
	{
		return getMaxFinishTimes(index) - getFinishCount(index);
	}

	public string getRank(int index)
	{
		return GameManager.Instance.PlayerProfile.GetLevelRank(_levelDatas.Levels[index]._levelId);
	}
}
