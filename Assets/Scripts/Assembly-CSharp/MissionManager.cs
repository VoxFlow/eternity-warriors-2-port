using System;
using System.Collections.Generic;
using Glu.Plugins.ASocial;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class MissionManager : MonoBehaviour
{
	private static MissionManager _instance;

	public MissionDataList[] _dataList;

	public List<MissionDataBase> _databases;

	private MissionDataBase _dailyMission;

	private List<MissionData> _dailyMissionList;

	private int _finishedMissionNumber;

	private bool _isCheatReset;

	public static MissionManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(MissionManager)) as MissionManager;
			}
			return _instance;
		}
	}

	public MissionDataList[] DataList
	{
		get
		{
			return _dataList;
		}
	}

	public List<MissionDataBase> Databases
	{
		get
		{
			return _databases;
		}
	}

	private void Awake()
	{
		_instance = this;
		_finishedMissionNumber = -1;
		_databases = new List<MissionDataBase>();
		List<MissionData> list = new List<MissionData>();
		int num = -1;
		MissionDataList[] dataList = _dataList;
		foreach (MissionDataList missionDataList in dataList)
		{
			MissionData[] items = missionDataList.Items;
			foreach (MissionData missionData in items)
			{
				if (num != -1 && missionData.Group != num)
				{
					if (list[0]._group == 0)
					{
						_dailyMission = new MissionDataBase(list);
					}
					else
					{
						MissionDataBase item = new MissionDataBase(list);
						_databases.Add(item);
					}
					list = new List<MissionData>();
				}
				num = missionData.Group;
				list.Add(missionData);
			}
		}
		if (list[0]._group == 0)
		{
			_dailyMission = new MissionDataBase(list);
		}
		else
		{
			_databases.Add(new MissionDataBase(list));
		}
		_dailyMissionList = new List<MissionData>();
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			checkRefreash();
		}
	}

	public int getDailyMissionTime()
	{
		int num = (int)BossRushManager.Instance.getRefreashTime().Subtract(DateTime.Now).TotalSeconds;
		if (num < 0)
		{
			num += 86400;
		}
		return num;
	}

	public List<MissionData> getDailyMissionList()
	{
		List<MissionData> list = new List<MissionData>();
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			list.Add(dailyMission);
		}
		return list;
	}

	public void cheatFinishDailyQuest()
	{
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(dailyMission.Id, true);
			GameManager.Instance.PlayerProfile.SetMissionGetRewardFlag(dailyMission.Id, true);
		}
	}

	public void cheatReset()
	{
		_isCheatReset = true;
	}

	private void refreashDailyMission()
	{
		GameManager.Instance.PlayerProfile.DailyCombo = 0;
		Dictionary<string, int> dailyMissions = GameManager.Instance.PlayerProfile.DailyMissions;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		_dailyMissionList = randomDailyList();
		foreach (string key in dailyMissions.Keys)
		{
			bool flag = GameManager.Instance.PlayerProfile.MissionIsFinished(key);
			if (flag && !GameManager.Instance.PlayerProfile.MissionHasGetReward(key))
			{
				removeByDifficulty(key);
				dictionary.Add(key, dailyMissions[key]);
			}
			else
			{
				GameManager.Instance.PlayerProfile.removeMission(key);
			}
			foreach (MissionData data in _dailyMission.DataList)
			{
				if (data.Id == key)
				{
					PluginManager.Instance.trackFinishDailyQuest(key, data._difficulty, !flag);
				}
			}
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			if (!dictionary.ContainsKey(dailyMission.Id))
			{
				initDailyTargetNumber(dailyMission, dictionary);
			}
		}
		GameManager.Instance.PlayerProfile.DailyMissions = dictionary;
	}

	private void removeByDifficulty(string id)
	{
		MissionData missionData = null;
		foreach (MissionData item in _dailyMission)
		{
			if (id == item.Id)
			{
				missionData = item;
				break;
			}
		}
		for (int i = 0; i < _dailyMissionList.Count; i++)
		{
			if (_dailyMissionList[i]._difficulty == missionData._difficulty)
			{
				GameManager.Instance.PlayerProfile.SetMissionNewFlag(missionData.Id, false);
				_dailyMissionList[i] = missionData;
				break;
			}
		}
	}

	public void checkRefreash()
	{
		DateTime lastDailyMissionRefreshTime = GameManager.Instance.PlayerProfile.LastDailyMissionRefreshTime;
		DateTime now = DateTime.Now;
		DateTime refreashTime = BossRushManager.Instance.getRefreashTime();
		if (DateTime.Compare(lastDailyMissionRefreshTime, refreashTime) < 0 && DateTime.Compare(now, refreashTime) > 0)
		{
			refreashDailyMission();
			GameManager.Instance.PlayerProfile.LastDailyMissionRefreshTime = refreashTime;
		}
		else
		{
			_dailyMissionList = new List<MissionData>();
			foreach (string key in GameManager.Instance.PlayerProfile.DailyMissions.Keys)
			{
				foreach (MissionData item in _dailyMission)
				{
					if (item.Id == key)
					{
						_dailyMissionList.Add(item);
						break;
					}
				}
			}
		}
		sortDailyMission();
		GameManager.Instance.Save();
	}

	private void sortDailyMission()
	{
		for (int i = 0; i < _dailyMissionList.Count; i++)
		{
			for (int j = i + 1; j < _dailyMissionList.Count; j++)
			{
				if (_dailyMissionList[i]._difficulty > _dailyMissionList[j]._difficulty)
				{
					MissionData value = _dailyMissionList[i];
					_dailyMissionList[i] = _dailyMissionList[j];
					_dailyMissionList[j] = value;
				}
			}
		}
	}

	private List<MissionData> randomDailyList()
	{
		List<MissionData> list = new List<MissionData>();
		List<MissionData> list2 = new List<MissionData>();
		foreach (MissionData item in _dailyMission)
		{
			list.Add(item);
		}
		if (CheatManager._isRandomDailyMission)
		{
			System.Random random = new System.Random();
			for (int i = 0; i < _dailyMission.Count(); i++)
			{
				int index = random.Next(0, _dailyMission.Count());
				MissionData value = list[index];
				list[index] = list[i];
				list[i] = value;
			}
			foreach (MissionData item2 in list)
			{
				bool flag = false;
				foreach (MissionData item3 in list2)
				{
					if (item3._difficulty == item2._difficulty)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list2.Add(item2);
					GameManager.Instance.PlayerProfile.SetMissionNewFlag(item2.Id, true);
				}
			}
		}
		else
		{
			for (int j = 0; j < 3; j++)
			{
				if (CheatManager._dailyMissionPointer >= list.Count)
				{
					CheatManager._dailyMissionPointer = 0;
				}
				list2.Add(list[CheatManager._dailyMissionPointer++]);
			}
		}
		return list2;
	}

	public int GetFinishedMissionCount()
	{
		int num = 0;
		foreach (MissionDataBase database in _databases)
		{
			foreach (MissionData value in database.Database.Values)
			{
				if (GameManager.Instance.PlayerProfile.MissionIsFinished(value.Id))
				{
					num++;
				}
			}
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(dailyMission.Id))
			{
				num++;
			}
		}
		return num;
	}

	public bool hasDailyQuest()
	{
		foreach (string key in GameManager.Instance.PlayerProfile.DailyMissions.Keys)
		{
			if (!GameManager.Instance.PlayerProfile.MissionIsFinished(key) || !GameManager.Instance.PlayerProfile.MissionHasGetReward(key))
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		if (_isCheatReset)
		{
			_isCheatReset = false;
			checkRefreash();
		}
	}

	private int getSpecialMissionCount()
	{
		int num = 0;
		foreach (MissionDataBase database in _databases)
		{
			num += database.getSpecialCount();
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(dailyMission.Id))
			{
				num++;
			}
		}
		return num;
	}

	public MissionData changeCurrentMissiont(MissionData data)
	{
		foreach (MissionDataBase database in _databases)
		{
			if (database.getCurrentMission() == data)
			{
				database.setCurrentMission();
				return database.getCurrentMission();
			}
		}
		return null;
	}

	public MissionData getMissionById(string id)
	{
		foreach (MissionDataBase database in _databases)
		{
			if (database[id] != null)
			{
				return database[id];
			}
		}
		return null;
	}

	public bool HasNewMission()
	{
		foreach (MissionDataBase database in _databases)
		{
			MissionData currentMission = database.getCurrentMission();
			if (GameManager.Instance.PlayerProfile.MissionIsNew(currentMission.Id))
			{
				MonoBehaviour.print(currentMission.Id);
				return true;
			}
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			if (GameManager.Instance.PlayerProfile.MissionIsNew(dailyMission.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void setAllCurrentMission()
	{
		foreach (MissionDataBase database in _databases)
		{
			database.setCurrentMission();
		}
	}

	public bool HasCanGetRewardMission()
	{
		foreach (MissionDataBase database in _databases)
		{
			MissionData currentMission = database.getCurrentMission();
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(currentMission.Id) && !GameManager.Instance.PlayerProfile.MissionHasGetReward(currentMission.Id))
			{
				return true;
			}
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(dailyMission.Id) && !GameManager.Instance.PlayerProfile.MissionHasGetReward(dailyMission.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void SetAllMissionIsNotNew()
	{
		foreach (MissionDataBase database in _databases)
		{
			foreach (MissionData value in database.Database.Values)
			{
				GameManager.Instance.PlayerProfile.SetMissionNewFlag(value.Id, false);
			}
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			GameManager.Instance.PlayerProfile.SetMissionNewFlag(dailyMission.Id, false);
		}
	}

	public void ReportAllReportAchievements()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			foreach (MissionDataBase database in _databases)
			{
				foreach (MissionData value in database.Database.Values)
				{
					if (GameManager.Instance.PlayerProfile.MissionIsFinished(value.Id) && GameManager.Instance.PlayerProfile.MissionHasGetReward(value.Id) && !string.IsNullOrEmpty(value.AchievementId) && value.AchievementId != "0")
					{
						PlayGameServices.UpdateProgress(value.AchievementId.ToUpper(), 100f);
					}
				}
			}
			return;
		}
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		if (Social.Active == null || Application.internetReachability == NetworkReachability.NotReachable || !Social.localUser.authenticated)
#pragma warning restore 0618
		{
			return;
		}
#pragma warning disable 0618   // CD-052 Social, IAchievement: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		Social.LoadAchievements(delegate(IAchievement[] achievements)
#pragma warning restore 0618
		{
			if (achievements != null && achievements.Length > 0)
			{
				Debug.Log(achievements.Length + " achievements returned");
				{
					foreach (MissionDataBase database2 in _databases)
					{
						foreach (MissionData value2 in database2.Database.Values)
						{
							if (GameManager.Instance.PlayerProfile.MissionIsFinished(value2.Id) && GameManager.Instance.PlayerProfile.MissionHasGetReward(value2.Id) && !string.IsNullOrEmpty(value2.AchievementId) && value2.AchievementId != "0")
							{
								bool flag = false;
#pragma warning disable 0618   // CD-052 IAchievement: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
								foreach (IAchievement achievement in achievements)
#pragma warning restore 0618
								{
									if (achievement.id == value2.Id)
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
#pragma warning disable 0618   // CD-052 Social, IAchievement: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
									IAchievement achievement2 = Social.CreateAchievement();
#pragma warning restore 0618
									achievement2.id = value2.AchievementId;
									achievement2.percentCompleted = 100.0;
									achievement2.ReportProgress(delegate(bool result)
									{
										if (result)
										{
											Debug.Log("Successfully reported progress");
										}
										else
										{
											Debug.Log("Failed to report progress");
										}
									});
								}
								else
								{
									Debug.Log("Already reported :" + value2.AchievementId);
								}
							}
						}
					}
					return;
				}
			}
			Debug.Log("No achievements returned");
			foreach (MissionDataBase database3 in _databases)
			{
				foreach (MissionData value3 in database3.Database.Values)
				{
					if (GameManager.Instance.PlayerProfile.MissionIsFinished(value3.Id) && GameManager.Instance.PlayerProfile.MissionHasGetReward(value3.Id) && !string.IsNullOrEmpty(value3.AchievementId) && value3.AchievementId != "0")
					{
#pragma warning disable 0618   // CD-052 Social, IAchievement: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
						IAchievement achievement3 = Social.CreateAchievement();
#pragma warning restore 0618
						achievement3.id = value3.AchievementId;
						achievement3.percentCompleted = 100.0;
						achievement3.ReportProgress(delegate(bool result)
						{
							if (result)
							{
								Debug.Log("Successfully reported progress");
							}
							else
							{
								Debug.Log("Failed to report progress");
							}
						});
					}
				}
			}
		});
	}

	public void CheckMission()
	{
		CheckMission(-1);
	}

	public void CheckMission(int type)
	{
		if (_dailyMissionList.Count == 0)
		{
			checkRefreash();
		}
		if (_finishedMissionNumber == -1)
		{
			_finishedMissionNumber = getSpecialMissionCount();
		}
		foreach (MissionDataBase database in _databases)
		{
			if (type != -1 && type != (int)database.getCurrentMission().Type)
			{
				continue;
			}
			for (int i = database.getCurrentMissionIndex(); i < database.DataList.Count; i++)
			{
				MissionData missionData = database.DataList[i];
				if (!GameManager.Instance.PlayerProfile.MissionIsFinished(missionData.Id))
				{
					switch (missionData.Type)
					{
					case MissionType.KillEnemy:
						CheckKillEnemy(missionData);
						break;
					case MissionType.FinishTower:
						CheckFinishTower(missionData);
						break;
					case MissionType.CollectCoins:
						CheckCollectCoins(missionData);
						break;
					case MissionType.Levelup:
						CheckLevelup(missionData);
						break;
					case MissionType.UpgradeWeapon:
						CheckUpgradeWeapon(missionData);
						break;
					case MissionType.MultiPlay:
						CheckMultiPlay(missionData);
						break;
					case MissionType.SkillUpgrade:
						CheckSkillUpgrade(missionData);
						break;
					case MissionType.FloorClear:
					case MissionType.FloorClear_Hard:
						CheckFloorClear(missionData, missionData.Type != MissionType.FloorClear);
						break;
					case MissionType.Combo:
						CheckCombo(missionData);
						break;
					}
				}
			}
		}
		foreach (MissionData dailyMission in _dailyMissionList)
		{
			if (!GameManager.Instance.PlayerProfile.MissionIsFinished(dailyMission.Id))
			{
				switch (dailyMission.Type)
				{
				case MissionType.KillEnemy:
					CheckKillEnemyDaily(dailyMission);
					break;
				case MissionType.CollectCoins:
					CheckCollectCoinsDaily(dailyMission);
					break;
				case MissionType.UpgradeWeapon:
					CheckUpgradeWeaponDaily(dailyMission);
					break;
				case MissionType.MultiPlay:
					CheckMultiPlayDaily(dailyMission);
					break;
				case MissionType.SkillUpgrade:
					CheckSkillUpgradeDaily(dailyMission);
					break;
				case MissionType.FloorClear:
				case MissionType.FloorClear_Hard:
					CheckFloorClearDaily(dailyMission, dailyMission.Type == MissionType.FloorClear_Hard);
					break;
				case MissionType.Combo:
					CheckComboDaily(dailyMission);
					break;
				case MissionType.FloorClear_BossRush:
					CheckFinishBossRushDaily(dailyMission);
					break;
				}
			}
		}
		int specialMissionCount = getSpecialMissionCount();
		if (specialMissionCount > _finishedMissionNumber)
		{
			string format = LanguageTextManager.GetString("IDS_QUEST_FINISH_HINT");
			format = string.Format(format, specialMissionCount - _finishedMissionNumber + string.Empty);
			NotificationConfig.createNotification(format, 3f);
		}
		_finishedMissionNumber = specialMissionCount;
	}

	public int getDailyMissionTargetNumber(MissionData data)
	{
		int num = 0;
		switch (data.Type)
		{
		case MissionType.CollectCoins:
			num = GameManager.Instance.PlayerProfile.TotalSc;
			break;
		case MissionType.Combo:
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(data.Id))
			{
				return (int)((double)data.TargetNumber + 0.1);
			}
			return GameManager.Instance.PlayerProfile.DailyCombo;
		case MissionType.FloorClear:
		case MissionType.FloorClear_Hard:
		{
			bool flag = MissionType.FloorClear_Hard == data.Type;
			foreach (string key in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
			{
				if (flag)
				{
					if (LevelManager.isHardLevel(key))
					{
						num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
					}
				}
				else
				{
					num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
				}
			}
			break;
		}
		case MissionType.KillEnemy:
			if (GameManager.Instance.PlayerProfile.KillEnemy.ContainsKey(data.SubMissionType))
			{
				num = GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType];
			}
			break;
		case MissionType.MultiPlay:
			num = GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes;
			break;
		case MissionType.SkillUpgrade:
			num = GameManager.Instance.PlayerProfile.UpgradeSkillTimes;
			break;
		case MissionType.UpgradeWeapon:
			num = GameManager.Instance.PlayerProfile.UpgradeWeaponTimes;
			break;
		case MissionType.FloorClear_BossRush:
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(data.Id))
			{
				return (int)((double)data.TargetNumber + 0.1);
			}
			BossRushManager.Instance.checkReset();
			return BossRushManager.Instance.getTotalFinishTimes();
		}
		return num - GameManager.Instance.PlayerProfile.DailyMissions[data.Id];
	}

	private void initDailyTargetNumber(MissionData data, Dictionary<string, int> dailyTargetNumber)
	{
		int num = 0;
		switch (data.Type)
		{
		case MissionType.CollectCoins:
			dailyTargetNumber.Add(data.Id, GameManager.Instance.PlayerProfile.TotalSc);
			break;
		case MissionType.Combo:
			dailyTargetNumber.Add(data.Id, 0);
			break;
		case MissionType.FloorClear:
		case MissionType.FloorClear_Hard:
		{
			bool flag = MissionType.FloorClear_Hard == data.Type;
			foreach (string key in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
			{
				if (flag)
				{
					if (LevelManager.isHardLevel(key))
					{
						num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
					}
				}
				else
				{
					num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
				}
			}
			dailyTargetNumber.Add(data.Id, num);
			break;
		}
		case MissionType.KillEnemy:
			if (GameManager.Instance.PlayerProfile.KillEnemy.ContainsKey(data.SubMissionType))
			{
				num = GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType];
			}
			dailyTargetNumber.Add(data.Id, num);
			break;
		case MissionType.MultiPlay:
			dailyTargetNumber.Add(data.Id, GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes);
			break;
		case MissionType.SkillUpgrade:
			dailyTargetNumber.Add(data.Id, GameManager.Instance.PlayerProfile.UpgradeSkillTimes);
			break;
		case MissionType.UpgradeWeapon:
			dailyTargetNumber.Add(data.Id, GameManager.Instance.PlayerProfile.UpgradeWeaponTimes);
			break;
		case MissionType.FloorClear_BossRush:
			dailyTargetNumber.Add(data.Id, 0);
			if (!GameManager.Instance.PlayerProfile.MissionIsFinished(data.Id) || GameManager.Instance.PlayerProfile.MissionHasGetReward(data.Id))
			{
				GameManager.Instance.PlayerProfile.removeMission(data.Id);
			}
			break;
		default:
			dailyTargetNumber.Add(data.Id, -(int)data.TargetNumber);
			break;
		}
	}

	private void CheckFinishBossRushDaily(MissionData data)
	{
		if (data._type == MissionType.FloorClear_BossRush)
		{
			BossRushManager.Instance.checkReset();
			if ((float)BossRushManager.Instance.getTotalFinishTimes() >= data.TargetNumber)
			{
				GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
			}
		}
	}

	private void CheckKillEnemy(MissionData data)
	{
		if (data.Type == MissionType.KillEnemy && GameManager.Instance.PlayerProfile.KillEnemy.ContainsKey(data.SubMissionType))
		{
			int num = GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType];
			if ((float)num >= data.TargetNumber)
			{
				GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
			}
		}
	}

	private void CheckKillEnemyDaily(MissionData data)
	{
		if (data.Type == MissionType.KillEnemy && GameManager.Instance.PlayerProfile.KillEnemy.ContainsKey(data.SubMissionType))
		{
			int num = GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType] - GameManager.Instance.PlayerProfile.DailyMissions[data.Id];
			if ((float)num >= data.TargetNumber)
			{
				GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
			}
		}
	}

	private void CheckFinishTower(MissionData data)
	{
		if (data.Type == MissionType.FinishTower && GameManager.Instance.PlayerProfile.LevelPlayerTimes.ContainsKey(data.SubMissionType) && GameManager.Instance.PlayerProfile.LevelPlayerTimes[data.SubMissionType] >= 1)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckCollectCoins(MissionData data)
	{
		if (data.Type == MissionType.CollectCoins && (float)GameManager.Instance.PlayerProfile.TotalSc >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckCollectCoinsDaily(MissionData data)
	{
		if (data.Type == MissionType.CollectCoins && (float)(GameManager.Instance.PlayerProfile.TotalSc - GameManager.Instance.PlayerProfile.DailyMissions[data.Id]) >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckLevelup(MissionData data)
	{
		if (data.Type == MissionType.Levelup && (float)GameManager.Instance.PlayerProfile.CurrentLevel >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	public int getMissionCount()
	{
		int num = 0;
		foreach (MissionDataBase database in _databases)
		{
			num += database.Count();
		}
		return num;
	}

	private void CheckUpgradeWeapon(MissionData data)
	{
		if (data.Type == MissionType.UpgradeWeapon && (float)GameManager.Instance.PlayerProfile.UpgradeWeaponTimes >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckUpgradeWeaponDaily(MissionData data)
	{
		if (data.Type == MissionType.UpgradeWeapon && (float)(GameManager.Instance.PlayerProfile.UpgradeWeaponTimes - GameManager.Instance.PlayerProfile.DailyMissions[data.Id]) >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckMultiPlay(MissionData data)
	{
		if (data.Type == MissionType.MultiPlay && (float)GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckMultiPlayDaily(MissionData data)
	{
		if (data.Type == MissionType.MultiPlay && (float)(GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes - GameManager.Instance.PlayerProfile.DailyMissions[data.Id]) >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckSkillUpgrade(MissionData data)
	{
		if (data.Type == MissionType.SkillUpgrade && (float)GameManager.Instance.PlayerProfile.UpgradeSkillTimes >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckSkillUpgradeDaily(MissionData data)
	{
		if (data.Type == MissionType.SkillUpgrade && (float)(GameManager.Instance.PlayerProfile.UpgradeSkillTimes - GameManager.Instance.PlayerProfile.DailyMissions[data.Id]) >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckFloorClear(MissionData data, bool isHard)
	{
		if (data.Type != MissionType.FloorClear && data.Type != MissionType.FloorClear_Hard)
		{
			return;
		}
		int num = 0;
		foreach (string key in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
		{
			if (isHard)
			{
				if (LevelManager.isHardLevel(key))
				{
					num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
				}
			}
			else
			{
				num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
			}
		}
		if ((float)num >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckFloorClearDaily(MissionData data, bool isHard)
	{
		if (data.Type != MissionType.FloorClear && data.Type != MissionType.FloorClear_Hard)
		{
			return;
		}
		int num = 0;
		foreach (string key in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
		{
			if (isHard)
			{
				if (LevelManager.isHardLevel(key))
				{
					num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
				}
			}
			else
			{
				num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
			}
		}
		if ((float)(num - GameManager.Instance.PlayerProfile.DailyMissions[data.Id]) >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckCombo(MissionData data)
	{
		if (data.Type == MissionType.Combo && (float)GameManager.Instance.PlayerProfile.MaxCombo >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}

	private void CheckComboDaily(MissionData data)
	{
		if (data.Type == MissionType.Combo && (float)GameManager.Instance.PlayerProfile.DailyCombo >= data.TargetNumber)
		{
			GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(data.Id, true);
		}
	}
}
