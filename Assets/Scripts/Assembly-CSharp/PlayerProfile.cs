using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProfile
{
	private const int EQUIP_MAX = 10;

	private const string SAVE_TAG_CURRENT_XP_PERCENT = "CurrentXpPercent";

	private const string SAVE_TAG_CURRENT_XP = "CurrentXP";

	private const string SAVE_TAG_CURRENT_SOFT_CURRENCY = "CurrentSoftCurrency";

	private const string SAVE_TAG_CURRENT_HARD_CURRENCY = "CurrentHardCurrency";

	private const string SAVE_TAG_CURRENT_LEVEL = "CurrentLevel";

	private const string SAVE_TAG_INVENTORY = "Inventory";

	private const string SAVE_TAG_NAME = "Name";

	private string _playerName = "Warrior";

	private int _currentXp;

	private float _currentXpPrecent;

	private int _currentSoftCurrency;

	public int _currentHardCurrency;

	private int _currentLevel = 1;

	private int _bagSize = 50;

	private int _tapjoyPoint;

	private bool _rate;

	private int _totalSc;

	private int _totalHc;

	private int _totalKill;

	private int _totalTime;

	private int _upgradeWeaponTimes;

	private int _playMultiplayerTimes;

	private int _upgradeSkillTimes;

	private int _maxCombo;

	private int _serverAreaId;

	private bool _isMBoxHalf;

	private bool _isMBox5Half;

	private int _mboxHalfTime;

	private int _mbox5HalfTime;

	private bool _serverAreaHaveSelected;

	private string _giftDataContentMD5;

	private float _playTime;

	private int _playTimeStep;

	private short _showHardModePopup;

	private int _serverNumber;

	private int _dailyPvPTime;

	private bool _hasGetDailyPvPTimeReward;

	private bool _hasGetPvPTimeReward;

	private int _addPowerTimes;

	private int _todayEndTime;

	private int _freeMBoxTime;

	private int _pvpTimeThisRank;

	private int _pvpWinningStreak;

	private int _pvpBattleFinishedSinceV420;

	private int _flag;

	private int _pvpKillCount;

	private string _openUDID = string.Empty;

	private bool _isValid = true;

	private bool _isDataValid = true;

	private string _platformFlg;

	private string _iapPurchasedDataContentMD5;

	private int _dragonPoint = 1;

	private bool _havePopupGuangnum;

	private bool _useRreeHcToRevive;

	private PlayerInventory _playerInventory = new PlayerInventory();

	private ItemInfo[] _itemInfos = new ItemInfo[10];

	private PlayerInventory _tempInventory = new PlayerInventory();

	private PlayerLevelConfigDataBase _levelTable;

	private int _featuredAppCount;

	private int _bossRushCount;

	private bool _isHideStoreItemByPower = true;

	private Dictionary<string, int> _levelPlayerTimes = new Dictionary<string, int>();

	private Dictionary<string, int> _levelUnLocked = new Dictionary<string, int>();

	private Dictionary<string, int> _skillUpgraded = new Dictionary<string, int>();

	private Dictionary<string, int> _levelRank = new Dictionary<string, int>();

	private Dictionary<string, int> _towerUnLocked = new Dictionary<string, int>();

	private Dictionary<string, int> _missionSave = new Dictionary<string, int>();

	private Dictionary<string, int> _mBoxCountSave = new Dictionary<string, int>();

	private List<IAPSave> _IAPs = new List<IAPSave>();

	private Dictionary<string, int> _skillUnlock = new Dictionary<string, int>();

	private Dictionary<string, int> _tutorialTip = new Dictionary<string, int>();

	private Dictionary<string, int> _killEnemy = new Dictionary<string, int>();

	private Dictionary<string, int> _titles = new Dictionary<string, int>();

	private Dictionary<string, int> _dragonBossKilled = new Dictionary<string, int>();

	public Dictionary<string, int> _levelEnterTime = new Dictionary<string, int>();

	private int _equipmentUpgradeFailedTimes;

	private DateTime _lastDailyBonusTime;

	private int _dailyBonusCombo = -1;

	private DateTime _lastBossRushRefreshTime;

	private Dictionary<string, int> _dailyMissions;

	private DateTime _lastDailyMissionRefreshTime;

	public string _tutotialNewTower;

	public string _tutotialNewLevel;

	public string _tutorialNewSkill;

	private int _dailyCombo;

	public Action<int> OnLevelUp;

	public Action<float> OnXpPerCentChange;

	private int _totalPrice;

	private int _elementCount;

	private bool _isIapRecommendShowed;

	private bool _isIapRecommendBought;

	private string _iapRecommendId = string.Empty;

	private string _iapRecommendStartTime = string.Empty;

	private string _iapPromotionEndTime = string.Empty;

	private int _lastLoadiCloudServerTimeSeconds;

	private DateTime _lastLoadiCloudTime;

	public int PvPBattleFinishedSinceV420
	{
		get
		{
			return _pvpBattleFinishedSinceV420;
		}
		set
		{
			_pvpBattleFinishedSinceV420 = value;
		}
	}

	public int PvPTimeThisRank
	{
		get
		{
			return _pvpTimeThisRank;
		}
		set
		{
			_pvpTimeThisRank = value;
		}
	}

	public int PvPWinningStreak
	{
		get
		{
			return _pvpWinningStreak;
		}
		set
		{
			_pvpWinningStreak = value;
		}
	}

	public string OpenUDID
	{
		get
		{
			return _openUDID;
		}
		set
		{
			_openUDID = value;
		}
	}

	public int FreeMboxTime
	{
		get
		{
			return _freeMBoxTime;
		}
		set
		{
			_freeMBoxTime = value;
		}
	}

	public int AddPowerTimes
	{
		get
		{
			return _addPowerTimes;
		}
		set
		{
			_addPowerTimes = value;
		}
	}

	public int TodayEndTime
	{
		get
		{
			return _todayEndTime;
		}
		set
		{
			_todayEndTime = value;
		}
	}

	public bool HasGetPvPTimeReward
	{
		get
		{
			return _hasGetPvPTimeReward;
		}
		set
		{
			_hasGetPvPTimeReward = value;
		}
	}

	public int DailyPvPTime
	{
		get
		{
			return _dailyPvPTime;
		}
		set
		{
			_dailyPvPTime = value;
		}
	}

	public bool HasGetPvPDailyReward
	{
		get
		{
			return _hasGetDailyPvPTimeReward;
		}
		set
		{
			_hasGetDailyPvPTimeReward = value;
		}
	}

	public short ShowHardModePopup
	{
		get
		{
			return _showHardModePopup;
		}
		set
		{
			_showHardModePopup = value;
		}
	}

	public float PlayTime
	{
		get
		{
			return _playTime;
		}
		set
		{
			_playTime = value;
		}
	}

	public int PlayTimeStep
	{
		get
		{
			return _playTimeStep;
		}
		set
		{
			_playTimeStep = value;
		}
	}

	public string GiftDataContentMD5
	{
		get
		{
			return _giftDataContentMD5;
		}
		set
		{
			_giftDataContentMD5 = value;
		}
	}

	public bool IsMBoxHalf
	{
		get
		{
			return _isMBoxHalf;
		}
		set
		{
			_isMBoxHalf = value;
		}
	}

	public bool IsMBox5Half
	{
		get
		{
			return _isMBox5Half;
		}
		set
		{
			_isMBox5Half = value;
		}
	}

	public int PvPKillCount
	{
		get
		{
			return _pvpKillCount;
		}
		set
		{
			_pvpKillCount = value;
		}
	}

	public int MBoxHalfTime
	{
		get
		{
			return _mboxHalfTime;
		}
		set
		{
			_mboxHalfTime = value;
		}
	}

	public int MBox5HalfTime
	{
		get
		{
			return _mbox5HalfTime;
		}
		set
		{
			_mbox5HalfTime = value;
		}
	}

	public bool IsValid
	{
		get
		{
			return _isValid;
		}
		set
		{
			if (AppManager._isStageBuild)
			{
				_isValid = value;
			}
			else
			{
				_isValid = false;
			}
			if (GameManager.Instance != null)
			{
				GameManager.Instance.SaveImmediately();
			}
		}
	}

	public bool IsDataValid
	{
		get
		{
			return _isDataValid;
		}
		set
		{
			if (AppManager._isStageBuild)
			{
				_isDataValid = value;
			}
			else
			{
				_isDataValid = false;
			}
			if (GameManager.Instance != null)
			{
				GameManager.Instance.SaveImmediately();
			}
		}
	}

	public string IAPPurchasedDataContentMD5
	{
		get
		{
			return _iapPurchasedDataContentMD5;
		}
		set
		{
			_iapPurchasedDataContentMD5 = value;
		}
	}

	public int DragonPoint
	{
		get
		{
			return _dragonPoint;
		}
		set
		{
			_dragonPoint = value;
		}
	}

	public bool HavePopupGuangnum
	{
		get
		{
			return _havePopupGuangnum;
		}
		set
		{
			_havePopupGuangnum = value;
		}
	}

	public bool UseRreeHcToRevive
	{
		get
		{
			return _useRreeHcToRevive;
		}
		set
		{
			_useRreeHcToRevive = value;
		}
	}

	public int FeaturedAppCount
	{
		get
		{
			return _featuredAppCount;
		}
		set
		{
			_featuredAppCount = value;
		}
	}

	public int TapjoyPoint
	{
		get
		{
			return _tapjoyPoint;
		}
		set
		{
			_tapjoyPoint = value;
		}
	}

	public bool Rate
	{
		get
		{
			return _rate;
		}
		set
		{
			_rate = value;
		}
	}

	public bool IsHideStoreItemByPower
	{
		get
		{
			return _isHideStoreItemByPower;
		}
		set
		{
			_isHideStoreItemByPower = value;
		}
	}

	public Dictionary<string, int> Titles
	{
		get
		{
			return _titles;
		}
	}

	public int EquipmentUpgradeFailedTimes
	{
		get
		{
			return _equipmentUpgradeFailedTimes;
		}
		set
		{
			_equipmentUpgradeFailedTimes = value;
		}
	}

	public Dictionary<string, int> SkillUnlock
	{
		get
		{
			return _skillUnlock;
		}
	}

	public DateTime LastBossRushRefreshTime
	{
		get
		{
			return _lastBossRushRefreshTime;
		}
		set
		{
			_lastBossRushRefreshTime = value;
		}
	}

	public Dictionary<string, int> DailyMissions
	{
		get
		{
			return _dailyMissions;
		}
		set
		{
			_dailyMissions = value;
		}
	}

	public DateTime LastDailyMissionRefreshTime
	{
		get
		{
			return _lastDailyMissionRefreshTime;
		}
		set
		{
			_lastDailyMissionRefreshTime = value;
		}
	}

	public Dictionary<string, int> TutorialTip
	{
		get
		{
			return _tutorialTip;
		}
	}

	public int ServerAreaId
	{
		get
		{
			return _serverAreaId;
		}
		set
		{
			_serverAreaId = value;
		}
	}

	public bool ServerAreaHaveSelected
	{
		get
		{
			if (PGSNetworkManager.UsingPGS)
			{
				return true;
			}
			if (_serverAreaHaveSelected && PlayerPrefs.HasKey("isServerOnLine"))
			{
				string text = PlayerPrefs.GetString("isServerOnLine");
				if (text[_serverAreaId] != '1')
				{
					return false;
				}
				return true;
			}
			return _serverAreaHaveSelected;
		}
		set
		{
			_serverAreaHaveSelected = value;
		}
	}

	public int MaxCombo
	{
		get
		{
			return _maxCombo;
		}
		set
		{
			_maxCombo = value;
		}
	}

	public int DailyCombo
	{
		get
		{
			return _dailyCombo;
		}
		set
		{
			_dailyCombo = value;
		}
	}

	public int UpgradeSkillTimes
	{
		get
		{
			return _upgradeSkillTimes;
		}
		set
		{
			_upgradeSkillTimes = value;
		}
	}

	public int UpgradeWeaponTimes
	{
		get
		{
			return _upgradeWeaponTimes;
		}
		set
		{
			_upgradeWeaponTimes = value;
		}
	}

	public int PlayMultiPlayerTimes
	{
		get
		{
			return _playMultiplayerTimes;
		}
		set
		{
			_playMultiplayerTimes = value;
		}
	}

	public Dictionary<string, int> KillEnemy
	{
		get
		{
			return _killEnemy;
		}
	}

	public int TotalSc
	{
		get
		{
			return _totalSc;
		}
	}

	public int TotalHc
	{
		get
		{
			return _totalHc;
		}
	}

	public int TotalKill
	{
		get
		{
			return _totalKill;
		}
	}

	public int TotalTime
	{
		get
		{
			return _totalTime;
		}
	}

	public Dictionary<string, int> LevelPlayerTimes
	{
		get
		{
			return _levelPlayerTimes;
		}
	}

	public int CurrentSoftCurrency
	{
		get
		{
			return _currentSoftCurrency;
		}
	}

	public int CurrentHardCurrency
	{
		get
		{
			return GWalletHelper.GetBalance();
		}
	}

	public int CurrentLevel
	{
		get
		{
			return _currentLevel;
		}
	}

	public int CurrentXp
	{
		get
		{
			return _currentXp;
		}
	}

	public float CurrentXpPercent
	{
		get
		{
			return _currentXpPrecent;
		}
	}

	public PlayerLevelConfigDataBase LevelTable
	{
		get
		{
			return _levelTable;
		}
	}

	public PlayerInventory PlayerInventory
	{
		get
		{
			return _playerInventory;
		}
	}

	public PlayerInventory TempInventory
	{
		get
		{
			return _tempInventory;
		}
	}

	public Dictionary<string, int> LevelRank
	{
		get
		{
			return _levelRank;
		}
	}

	public Dictionary<string, int> LevelUnlocked
	{
		get
		{
			return _levelUnLocked;
		}
	}

	public Dictionary<string, int> TowerUnlocked
	{
		get
		{
			return _towerUnLocked;
		}
	}

	public Dictionary<string, int> MissionSave
	{
		get
		{
			return _missionSave;
		}
	}

	public Dictionary<string, int> MBoxCountSave
	{
		get
		{
			return _mBoxCountSave;
		}
	}

	public int BagSize
	{
		get
		{
			return _bagSize;
		}
		set
		{
			_bagSize = value;
		}
	}

	public string PlayerName
	{
		get
		{
			return _playerName;
		}
		set
		{
			_playerName = value;
		}
	}

	public DateTime LastDailyBonusTime
	{
		get
		{
			return _lastDailyBonusTime;
		}
		set
		{
			_lastDailyBonusTime = value;
		}
	}

	public int DailyBonusCombo
	{
		get
		{
			return _dailyBonusCombo;
		}
		set
		{
			_dailyBonusCombo = value;
		}
	}

	public int TotalPrice
	{
		get
		{
			return _totalPrice;
		}
	}

	public int ElementCount
	{
		get
		{
			return _elementCount;
		}
	}

	public bool IsIapRecommendShowed
	{
		get
		{
			return _isIapRecommendShowed;
		}
		set
		{
			_isIapRecommendShowed = value;
		}
	}

	public bool IsIapRecommendBought
	{
		get
		{
			return _isIapRecommendBought;
		}
		set
		{
			_isIapRecommendBought = value;
		}
	}

	public string IapRecommendId
	{
		get
		{
			return _iapRecommendId;
		}
		set
		{
			_iapRecommendId = value;
		}
	}

	public string IapRecommendStartTime
	{
		get
		{
			return _iapRecommendStartTime;
		}
		set
		{
			_iapRecommendStartTime = value;
		}
	}

	public string IapPromotionEndTime
	{
		get
		{
			return _iapPromotionEndTime;
		}
		set
		{
			_iapPromotionEndTime = value;
		}
	}

	public int LastLoadiCloudServerTimeSeconds
	{
		get
		{
			return _lastLoadiCloudServerTimeSeconds;
		}
		set
		{
			_lastLoadiCloudServerTimeSeconds = value;
		}
	}

	public DateTime LastLoadiCloudTime
	{
		get
		{
			return _lastLoadiCloudTime;
		}
		set
		{
			_lastLoadiCloudTime = value;
		}
	}

	public PlayerProfile(GameObject[] _equipmentPrefabs, PlayerLevelConfigDataBase levelTable)
	{
		_levelTable = levelTable;
		for (int i = 0; i < 10; i++)
		{
			_itemInfos[i] = new ItemInfo();
			_itemInfos[i].Id = i;
			_itemInfos[i].IsEquiped = false;
		}
		for (int j = 0; j < 10; j++)
		{
			if (_equipmentPrefabs[j] != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(_equipmentPrefabs[j]) as GameObject;
				string name = gameObject.GetComponent<PrefabName>().Name;
				ItemData itemData = GameManager.Instance.ItemDatabase[name];
				if (itemData != null)
				{
					_itemInfos[j].IsEquiped = true;
					EquipBase component = gameObject.GetComponent<EquipBase>();
					_playerInventory.AddItem(itemData, _itemInfos[j], component._attributeList);
				}
			}
		}
	}

	public void resetBossRush(DateTime time)
	{
		_bossRushCount = 0;
		_lastBossRushRefreshTime = time;
	}

	public void addBossRushCount(int index)
	{
		int num = 1 << (index << 2);
		_bossRushCount += num;
	}

	public int getBossRushCount(int index)
	{
		return (_bossRushCount >> (index << 2)) & 0xF;
	}

	public void MarkDragonBossKilled(string bossId)
	{
		_dragonBossKilled[bossId] = 1;
	}

	public bool IsDragonBossKilled(string bossId)
	{
		if (_dragonBossKilled.ContainsKey(bossId) && _dragonBossKilled[bossId] == 1)
		{
			return true;
		}
		return false;
	}

	public void AddLevelEnterTime(string levelId)
	{
		if (_levelEnterTime.ContainsKey(levelId))
		{
			Dictionary<string, int> levelEnterTime;
			Dictionary<string, int> dictionary = (levelEnterTime = _levelEnterTime);
			string key2;
			string key = (key2 = levelId);
			int num = levelEnterTime[key2];
			dictionary[key] = num + 1;
		}
		else
		{
			_levelEnterTime.Add(levelId, 1);
		}
	}

	public int GetLevelEnterTime(string levelId)
	{
		if (_levelEnterTime.ContainsKey(levelId))
		{
			return _levelEnterTime[levelId];
		}
		return 0;
	}

	public void setFlag(int bit)
	{
		int num = 1 << bit;
		_flag |= num;
	}

	public void clearFlag(int bit)
	{
		int num = 1 << bit;
		num = ~num;
		_flag &= num;
	}

	public bool getFlag(int bit)
	{
		int num = 1 << bit;
		return (_flag & num) > 0;
	}

	public void ResetTutorialTip()
	{
		_tutotialNewTower = null;
		_tutotialNewLevel = null;
		_tutorialNewSkill = null;
	}

	public void UnlockSkill(string name)
	{
		if (_skillUnlock.ContainsKey(name))
		{
			return;
		}
		_skillUnlock.Add(name, 1);
		string[] unlockSkills = TutorialManager.Instance._tutorialTip._tipInfo._unlockSkills;
		foreach (string text in unlockSkills)
		{
			if (text == name)
			{
				_tutorialNewSkill = name;
				break;
			}
		}
	}

	public void ClearAction()
	{
		OnLevelUp = null;
		OnXpPerCentChange = null;
	}

	public float getCurrentThreshold()
	{
		return _levelTable._dataTable[_currentLevel]._threshold;
	}

	public int GetReviveHc()
	{
		return _levelTable._dataTable[_currentLevel]._reviveHcCost;
	}

	public int GetCurrentLevelHp()
	{
		return _levelTable._dataTable[_currentLevel]._hp;
	}

	public void AddXP(int xp)
	{
		int num = _levelTable._dataTable.Length - 1;
		if (_currentLevel >= num)
		{
			_currentLevel = num;
			return;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (GameManager.Instance.IsHardMode)
		{
			xp = (int)((float)xp * GameManager.Instance._gameConst.HARD_MODE_XP_TIMES);
		}
		_currentXp += xp;
		if (xp >= 0)
		{
			for (int i = 1; i < _currentLevel; i++)
			{
				num2 += _levelTable._dataTable[i]._xp;
			}
		}
		else
		{
			_currentLevel = 1;
			if (OnLevelUp != null)
			{
				OnLevelUp(_currentLevel);
			}
			if (_currentXp < 0)
			{
				_currentXp = 0;
				XpPercentChange(0f);
				return;
			}
		}
		num3 = _currentXp - num2;
		while (num3 > 0)
		{
			num4 = _levelTable._dataTable[_currentLevel]._xp;
			if (num3 >= num4)
			{
				num3 -= num4;
				if (num3 == 0)
				{
					XpPercentChange(0f);
				}
				_currentLevel++;
				if (_currentLevel > num)
				{
					_currentLevel = num;
					XpPercentChange(1f);
					num3 = 0;
				}
				PluginManager.Instance.trackLevelUp();
				if (OnLevelUp != null)
				{
					OnLevelUp(_currentLevel);
				}
				continue;
			}
			float num5 = (float)num3 * 1f;
			XpPercentChange(num5 / (float)num4);
			break;
		}
	}

	private void XpPercentChange(float percent)
	{
		_currentXpPrecent = percent;
		if (OnXpPerCentChange != null)
		{
			OnXpPerCentChange(_currentXpPrecent);
		}
	}

	public void AddHardCurrency(int hardCurrency)
	{
		if (_currentHardCurrency + hardCurrency >= 0)
		{
			_currentHardCurrency += hardCurrency;
			if (hardCurrency > 0)
			{
				_totalHc += hardCurrency;
			}
		}
	}

	public void AddSoftCurrency(int softCurrency, bool hardMode)
	{
		if (_currentSoftCurrency + softCurrency < 0)
		{
			return;
		}
		if (softCurrency > 0)
		{
			if (hardMode && GameManager.Instance.IsHardMode)
			{
				softCurrency = (int)((float)softCurrency * GameManager.Instance._gameConst.HARD_MODE_REWARD_TIMES);
			}
			_totalSc += softCurrency;
		}
		_currentSoftCurrency += softCurrency;
	}

	public void AddSoftCurrency(int softCurrency)
	{
		AddSoftCurrency(softCurrency, true);
	}

	public void AddFreeSpins(int freeSpins)
	{
		if (_freeMBoxTime + freeSpins >= 0 && freeSpins > 0)
		{
			_freeMBoxTime += freeSpins;
		}
	}

	public int getAllSkillLevel()
	{
		int num = 0;
		int damageLevel = 0;
		int rageLevel = 0;
		int specialLevel = 0;
		GetSkillUpgradLevel(EW_CONST.SKILL_UPGRADE_TYPE_DASH, out damageLevel, out rageLevel, out specialLevel);
		damageLevel = damageLevel * (damageLevel + 1) / 2;
		rageLevel = rageLevel * (rageLevel + 1) / 2;
		specialLevel = specialLevel * (specialLevel + 1) / 2;
		num += damageLevel + rageLevel + specialLevel;
		GetSkillUpgradLevel(EW_CONST.SKILL_UPGRADE_TYPE_CHARGE, out damageLevel, out rageLevel, out specialLevel);
		damageLevel = damageLevel * (damageLevel + 1) / 2;
		rageLevel = rageLevel * (rageLevel + 1) / 2;
		specialLevel = specialLevel * (specialLevel + 1) / 2;
		num += damageLevel + rageLevel + specialLevel;
		GetSkillUpgradLevel(EW_CONST.SKILL_UPGRADE_TYPE_DEFENSE, out damageLevel, out rageLevel, out specialLevel);
		damageLevel = damageLevel * (damageLevel + 1) / 2;
		rageLevel = rageLevel * (rageLevel + 1) / 2;
		specialLevel = specialLevel * (specialLevel + 1) / 2;
		return num + (damageLevel + rageLevel + specialLevel);
	}

	public bool GetSkillUpgradLevel(string skillName, out int damageLevel, out int rageLevel, out int specialLevel)
	{
		if (skillName != EW_CONST.SKILL_UPGRADE_TYPE_DASH && skillName != EW_CONST.SKILL_UPGRADE_TYPE_DEFENSE && skillName != EW_CONST.SKILL_UPGRADE_TYPE_CHARGE)
		{
			damageLevel = 0;
			rageLevel = 0;
			specialLevel = 0;
			return false;
		}
		string key = skillName + "_" + EW_CONST.SKILL_UPGRADE_ROUTE_DAMAGE;
		if (_skillUpgraded.ContainsKey(key))
		{
			damageLevel = _skillUpgraded[key];
		}
		else
		{
			damageLevel = 0;
		}
		string key2 = skillName + "_" + EW_CONST.SKILL_UPGRADE_ROUTE_RAGE;
		if (_skillUpgraded.ContainsKey(key2))
		{
			rageLevel = _skillUpgraded[key2];
		}
		else
		{
			rageLevel = 0;
		}
		string key3 = skillName + "_" + EW_CONST.SKILL_UPGRADE_ROUTE_SPECIAL;
		if (_skillUpgraded.ContainsKey(key3))
		{
			specialLevel = _skillUpgraded[key3];
		}
		else
		{
			specialLevel = 0;
		}
		return true;
	}

	public int GetSkillUpgradLevel(string upgradeKey)
	{
		int result = 0;
		if (_skillUpgraded.ContainsKey(upgradeKey))
		{
			result = _skillUpgraded[upgradeKey];
		}
		return result;
	}

	public void SetSkillUpgradeLevel(string upgradeKey, int level)
	{
		_skillUpgraded[upgradeKey] = level;
	}

	public bool TryApplyCost(Cost cost, string eventInfo, string gWalletActivityType = null, string gWalletTransactionTag = null)
	{
		if (gWalletActivityType == null || gWalletTransactionTag == null)
		{
			Debug.LogError("WARNING: HardCurrency spend without valid gWallet Event Strings!!!!!! BUG THIS IF GWALLET SUPPORTED");
		}
		bool result = false;
		if (cost.HardCurrency == 0 && cost.SoftCurrency == 0)
		{
			result = true;
		}
		if (cost.HardCurrency > 0 && cost.HardCurrency <= CurrentHardCurrency)
		{
			result = true;
			GWalletHelper.SubtractCurrency(cost.HardCurrency, gWalletActivityType, gWalletTransactionTag);
		}
		else if (cost._softCurrency > 0 && cost.SoftCurrency <= CurrentSoftCurrency)
		{
			result = true;
			AddSoftCurrency(-cost.SoftCurrency);
			GWalletHelper.SubtractSoftCurrency(cost.SoftCurrency, "DEBIT_SC", "EW2_" + eventInfo);
		}
		return result;
	}

	public void ApplyCost(Cost cost)
	{
		_currentHardCurrency -= cost.HardCurrency;
		_currentSoftCurrency -= cost.SoftCurrency;
		if (_currentHardCurrency < 0)
		{
			_currentHardCurrency = 0;
		}
		if (_currentSoftCurrency < 0)
		{
			_currentSoftCurrency = 0;
		}
	}

	public void RevertCost(Cost cost)
	{
		if (_currentHardCurrency + cost.HardCurrency >= 0)
		{
			_currentHardCurrency += cost.HardCurrency;
		}
		if (_currentSoftCurrency + cost.SoftCurrency >= 0)
		{
			_currentSoftCurrency += cost.SoftCurrency;
		}
	}

	public void GetEquipmentInstance(GameObject[] equipments)
	{
		if (equipments == null || equipments.Length != 10)
		{
			return;
		}
		GameManager.Instance._playerWithDual = false;
		for (int i = 0; i < 10; i++)
		{
			if (_itemInfos[i].IsEquiped)
			{
				ItemInventory itemInventory = _playerInventory.GetItemInventory(_itemInfos[i]);
				GameObject instancePrefab = itemInventory.ItemData.InstancePrefab;
				GameObject gameObject = UnityEngine.Object.Instantiate(instancePrefab) as GameObject;
				AttackerSet component = gameObject.GetComponent<AttackerSet>();
				if (component != null && component._attackerSet != null)
				{
					GameManager.Instance._playerWithDual = true;
					if (i == 6)
					{
						i--;
					}
					for (int j = 0; j < component._attackerSet.Length; j++)
					{
						equipments[i] = UnityEngine.Object.Instantiate(component._attackerSet[j]) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(equipments[i].transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
						component._attackerSet[j] = null;
						EquipBase component2 = equipments[i].GetComponent<EquipBase>();
						component2._attributeList = itemInventory.EquipAttList;
						Attacker component3 = equipments[i].GetComponent<Attacker>();
						component3._isSingle = true;
						component3.WeaponCraftLvl = itemInventory.GetEffectLevel();
						i++;
					}
					UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					Attacker component4 = gameObject.GetComponent<Attacker>();
					if (component4 != null)
					{
						component4.WeaponCraftLvl = itemInventory.GetEffectLevel();
					}
					equipments[i] = gameObject;
					EquipBase component5 = equipments[i].GetComponent<EquipBase>();
					component5._attributeList = itemInventory.EquipAttList;
				}
			}
			else
			{
				equipments[i] = null;
			}
		}
	}

	public void GetEquipmentInstanceWithIds(GameObject[] equipments, string[] ids, int weaponLv)
	{
		if (equipments == null || equipments.Length != 10 || ids.Length != 10)
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			if (ids[i] != "id_null")
			{
				GameObject instancePrefab = GameManager.Instance.ItemDatabase[ids[i]].InstancePrefab;
				GameObject gameObject = UnityEngine.Object.Instantiate(instancePrefab) as GameObject;
				AttackerSet component = gameObject.GetComponent<AttackerSet>();
				if (component != null && component._attackerSet != null)
				{
					if (i == 6)
					{
						i--;
					}
					for (int j = 0; j < component._attackerSet.Length; j++)
					{
						equipments[i] = UnityEngine.Object.Instantiate(component._attackerSet[j]) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(equipments[i].transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
						component._attackerSet[j] = null;
						Attacker component2 = equipments[i].GetComponent<Attacker>();
						component2._isSingle = true;
						component2.WeaponCraftLvl = weaponLv;
						i++;
					}
					UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					Attacker component3 = gameObject.GetComponent<Attacker>();
					if (component3 != null)
					{
						component3.WeaponCraftLvl = weaponLv;
					}
					equipments[i] = gameObject;
				}
			}
			else
			{
				equipments[i] = null;
			}
		}
	}

	public string getEquipmentWeaponId()
	{
		int num = 5;
		if (!_itemInfos[num].IsEquiped)
		{
			num = 6;
		}
		ItemInventory itemInventory = _playerInventory.GetItemInventory(_itemInfos[num]);
		return itemInventory.ItemData._nameId;
	}

	public void GetEquipmentItemIds(string[] equipmentIds)
	{
		if (equipmentIds == null || equipmentIds.Length != 10)
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			if (_itemInfos[i].IsEquiped)
			{
				ItemInventory itemInventory = _playerInventory.GetItemInventory(_itemInfos[i]);
				equipmentIds[i] = itemInventory.ItemData._nameId;
			}
			else
			{
				equipmentIds[i] = "id_null";
			}
		}
	}

	public void GetEquipmentPrefabs(GameObject[] equipmentPrefabs)
	{
		if (equipmentPrefabs == null || equipmentPrefabs.Length != 10)
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			if (_itemInfos[i].IsEquiped)
			{
				ItemInventory itemInventory = _playerInventory.GetItemInventory(_itemInfos[i]);
				equipmentPrefabs[i] = itemInventory.ItemData.InstancePrefab;
			}
			else
			{
				equipmentPrefabs[i] = null;
			}
		}
	}

	public EW_EQUIP_TYPE GetArmorTypeNeedImproveMost(int armorScore)
	{
		EW_EQUIP_TYPE result = EW_EQUIP_TYPE.MAX;
		int num = armorScore;
		ItemInventory itemInventory = _playerInventory.GetItemInventory(_itemInfos[0]);
		int score = itemInventory.GetScore();
		if (score < armorScore)
		{
			result = EW_EQUIP_TYPE.HELM;
			num = score;
		}
		ItemInventory itemInventory2 = _playerInventory.GetItemInventory(_itemInfos[1]);
		int score2 = itemInventory2.GetScore();
		if (score2 < armorScore && score2 < num)
		{
			result = EW_EQUIP_TYPE.SHOUDER;
			num = score2;
		}
		ItemInventory itemInventory3 = _playerInventory.GetItemInventory(_itemInfos[2]);
		int score3 = itemInventory3.GetScore();
		if (score3 < armorScore && score3 < num)
		{
			result = EW_EQUIP_TYPE.BREAST;
			num = score3;
		}
		ItemInventory itemInventory4 = _playerInventory.GetItemInventory(_itemInfos[3]);
		int score4 = itemInventory4.GetScore();
		if (score4 < armorScore && score4 < num)
		{
			result = EW_EQUIP_TYPE.ARM;
			num = score4;
		}
		ItemInventory itemInventory5 = _playerInventory.GetItemInventory(_itemInfos[4]);
		int score5 = itemInventory5.GetScore();
		if (score5 < armorScore && score5 < num)
		{
			result = EW_EQUIP_TYPE.LEG;
			num = score5;
		}
		return result;
	}

	public int GetEquippedWeaponScore()
	{
		int result = 0;
		if (_itemInfos[5].IsEquiped)
		{
			result = PlayerInventory.GetItemInventory(_itemInfos[5]).GetScore();
		}
		if (_itemInfos[6].IsEquiped)
		{
			result = PlayerInventory.GetItemInventory(_itemInfos[6]).GetScore();
		}
		return result;
	}

	public void getEquippedItemScore(out int weaponScore, out int armourScore)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 10; i++)
		{
			if (_itemInfos[i].IsEquiped)
			{
				if (i <= 4)
				{
					num2 += PlayerInventory.GetItemInventory(_itemInfos[i]).GetScore();
				}
				else if (i < 9)
				{
					num += PlayerInventory.GetItemInventory(_itemInfos[i]).GetScore();
				}
			}
		}
		weaponScore = num;
		armourScore = num2;
	}

	public int getEquippedWeaponMaxForgeLv()
	{
		if (_itemInfos[5].IsEquiped)
		{
			return PlayerInventory.GetItemInventory(_itemInfos[5]).ItemData._level;
		}
		if (_itemInfos[6].IsEquiped)
		{
			return PlayerInventory.GetItemInventory(_itemInfos[6]).ItemData._level;
		}
		return 1;
	}

	public void EquipItem(ItemData data, ItemInfo info)
	{
		int num = ParseEquipPos(data);
		if (num < 0)
		{
			return;
		}
		if (num == 5 || num == 6)
		{
			if (_itemInfos[5].IsEquiped)
			{
				PlayerInventory.GetItemInventory(_itemInfos[5]).ItemInfo.IsEquiped = false;
			}
			if (_itemInfos[6].IsEquiped)
			{
				PlayerInventory.GetItemInventory(_itemInfos[6]).ItemInfo.IsEquiped = false;
			}
			_itemInfos[5].IsEquiped = false;
			_itemInfos[6].IsEquiped = false;
		}
		if (_itemInfos[num].IsEquiped)
		{
			PlayerInventory.GetItemInventory(_itemInfos[num]).ItemInfo.IsEquiped = false;
		}
		_itemInfos[num].Id = info.Id;
		_itemInfos[num].IsEquiped = true;
		PlayerInventory.GetItemInventory(_itemInfos[num]).ItemInfo.IsEquiped = true;
	}

	public bool CheckEquipmentDataValid(ItemInventory item)
	{
		ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
		if (itemType != ItemData.ItemType.Armor && itemType != ItemData.ItemType.Weapon)
		{
			Debug.LogError("This item is not equipment , wrong called this function! item id = " + item.ItemData._id);
			return true;
		}
		EquipAttributes[] equipAttributes = item.EquipAttList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (equipAttributes2.IsNature)
			{
				continue;
			}
			switch (itemType)
			{
			case ItemData.ItemType.Armor:
			{
				ArmorData armorData = (ArmorData)item.ItemData;
				if (!CraftManager.IsArmorAttrDataValid(equipAttributes2, item.ItemData._level, armorData._isDragon))
				{
					return false;
				}
				break;
			}
			case ItemData.ItemType.Weapon:
			{
				WeaponData weaponData = (WeaponData)item.ItemData;
				if (!CraftManager.IsWeaponAttrDataValid(equipAttributes2, item.ItemData._level, weaponData._isDragon))
				{
					return false;
				}
				break;
			}
			}
		}
		int score = item.GetScore();
		if (score < 0 || score > item.MaxValueValidation)
		{
			if (ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole(string.Format("==> item[{0}] score is invalid ! Curr Value[{1}] , Max Value[{2}]", item.ItemData._nameId, score, item.MaxValueValidation), EW_OUTPUT_TYPE.DATA_VALIDATION);
			}
			return false;
		}
		score = CraftManager.GetInventoryItemMaxValue(item);
		if (score < 0 || score > item.MaxValueValidation)
		{
			if (ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole(string.Format("==> item[{0}] max value is invalid ! Curr Value[{1}] , Max Value[{2}]", item.ItemData._nameId, score, item.MaxValueValidation), EW_OUTPUT_TYPE.DATA_VALIDATION);
			}
			return false;
		}
		return true;
	}

	public bool IsEquipedItemDataValid(EW_EQUIP_TYPE type)
	{
		if (!_itemInfos[(int)type].IsEquiped)
		{
			return true;
		}
		if (type == EW_EQUIP_TYPE.WEAPON_SP)
		{
			return true;
		}
		ItemInventory itemInventory = PlayerInventory.GetItemInventory(_itemInfos[(int)type]);
		return CheckEquipmentDataValid(itemInventory);
	}

	public bool IsHeaveyWeaponEquipped()
	{
		return _itemInfos[6].IsEquiped;
	}

	public int ParseEquipPos(ItemData data)
	{
		return ParseEquipPos(data._class);
	}

	public int ParseEquipPos(int itemClass)
	{
		int result = -1;
		switch (itemClass)
		{
		case 0:
			result = 0;
			break;
		case 1:
			result = 1;
			break;
		case 2:
			result = 2;
			break;
		case 3:
			result = 3;
			break;
		case 4:
			result = 4;
			break;
		case 5:
			result = 5;
			break;
		case 6:
			result = 6;
			break;
		case 9:
			result = 9;
			break;
		}
		return result;
	}

	public void RemoveItemInventory(ItemInfo info)
	{
		ItemInfo[] itemInfos = _itemInfos;
		foreach (ItemInfo itemInfo in itemInfos)
		{
			if (itemInfo.Id == info.Id)
			{
				itemInfo.IsEquiped = false;
			}
		}
		_playerInventory.RemoveItemInventory(info);
	}

	public void TempInventoryAddToInventory()
	{
		foreach (ItemInventory item in _tempInventory.Inventory)
		{
			_playerInventory.AddItem(item.ItemData, null, item.EquipAttList, item.Amount);
		}
		_tempInventory.Reset();
	}

	public void TempInventoryDoSell()
	{
		_tempInventory.SortByScore();
		_totalPrice = 0;
		foreach (ItemInventory item in _tempInventory.Inventory)
		{
			if (CanAddToInventory())
			{
				_playerInventory.AddItem(item.ItemData, null, item.EquipAttList, item.Amount);
				continue;
			}
			ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
			if (itemType == ItemData.ItemType.Element)
			{
				_playerInventory.ChangeElementCount(item.ItemData._level, 1);
				continue;
			}
			int score = item.GetScore();
			int num = (int)((float)score * item.ItemData._sellPrice);
			if (num == 0)
			{
				num = 1;
			}
			_totalPrice += num;
			GameManager.Instance.PlayerProfile.AddSoftCurrency(num);
		}
		_tempInventory.Reset();
	}

	public void TempInventoryDoDisassemble()
	{
		_tempInventory.SortByScore();
		_elementCount = 0;
		foreach (ItemInventory item in _tempInventory.Inventory)
		{
			if (CanAddToInventory())
			{
				_playerInventory.AddItem(item.ItemData, null, item.EquipAttList, item.Amount);
				continue;
			}
			GameManager.Instance.PlayerProfile.PlayerInventory.ChangeElementCount(1, 1);
			_elementCount++;
		}
		_tempInventory.Reset();
	}

	public bool TemInventoryCanAllAddToInventory()
	{
		if (_tempInventory.GetWeaponAndArmorCount() > 0 && _tempInventory.GetWeaponAndArmorCount() + _playerInventory.GetWeaponAndArmorCount() > _bagSize)
		{
			return false;
		}
		return true;
	}

	public bool CanAddToInventory()
	{
		if (_playerInventory.GetWeaponAndArmorCount() < _bagSize)
		{
			return true;
		}
		return false;
	}

	public ItemInfo GetEquippedItemInfo(int itemClass)
	{
		int num = ParseEquipPos(itemClass);
		if (num == 5 || num == 6)
		{
			num = ((!IsHeaveyWeaponEquipped()) ? 5 : 6);
		}
		if (num != -1)
		{
			return _itemInfos[num];
		}
		return null;
	}

	public void UnlockLevel(string levelId, int state)
	{
		if (!(string.Empty == levelId) && !LevelUnlocked.ContainsKey(levelId))
		{
			LevelUnlocked[levelId] = state;
			LevelData levelData = GameManager.Instance.LevelManager[levelId];
			if (levelData._difficulty.ToUpper() == "ENDLESS")
			{
				_tutotialNewLevel = levelId;
			}
			string id = "unlock_" + levelId;
			PromotionData promotionIAPData = PromotionManager.Instance.GetPromotionIAPData(id);
			if (promotionIAPData != null && PromotionManager.Instance.ActivePromotionIAPData(id))
			{
				string message = LanguageTextManager.GetString("IDS_PROMOTION_IAP_FREE_SPIN_ACTIVE");
				NotificationConfig.createNotification(message, 3f);
			}
		}
	}

	public void UnlockTower(string towerId)
	{
		if (!(string.Empty != towerId) || towerId == null || _towerUnLocked.ContainsKey(towerId))
		{
			return;
		}
		_towerUnLocked[towerId] = 1;
		if (towerId == "tower_02")
		{
			_levelUnLocked["tower_02_level_01_normal"] = 1;
			_levelUnLocked["tower_02_level_01_normal_h"] = 1;
		}
		if (towerId == "dungeon_01")
		{
			_levelUnLocked["dungeon_01_map_01_normal"] = 1;
			_levelUnLocked["dungeon_01_map_01_normal_h"] = 1;
		}
		if (towerId == "dungeon_02")
		{
			_levelUnLocked["dungeon_02_map_01_normal"] = 1;
			_levelUnLocked["dungeon_02_map_01_normal_h"] = 1;
		}
		if (towerId == "dungeon_03")
		{
			_levelUnLocked["dungeon_03_map_01_normal"] = 1;
			_levelUnLocked["dungeon_03_map_01_normal_h"] = 1;
		}
		if (towerId == "dungeon_04")
		{
			_levelUnLocked["dungeon_04_map_01_normal"] = 1;
			_levelUnLocked["dungeon_04_map_01_normal_h"] = 1;
		}
		if (towerId == "dungeon_05")
		{
			_levelUnLocked["dungeon_05_map_01_normal"] = 1;
			_levelUnLocked["dungeon_05_map_01_normal_h"] = 1;
		}
		string[] unlockTowers = TutorialManager.Instance._tutorialTip._tipInfo._unlockTowers;
		foreach (string text in unlockTowers)
		{
			if (text == towerId)
			{
				_tutotialNewTower = towerId;
				break;
			}
		}
	}

	public bool IsLevelUnLocked(string level)
	{
		if (_levelUnLocked.ContainsKey(level))
		{
			return true;
		}
		return false;
	}

	public bool IsTowerUnLocked(string towerId)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		TowerData towerData = GameManager.Instance.GetTowerData(towerId);
		if (towerData != null)
		{
			if (towerData._isDungeon && currentLevel >= towerData._unlockLevel)
			{
				UnlockTower(towerId);
				return true;
			}
			if (_towerUnLocked.ContainsKey(towerId))
			{
				return true;
			}
		}
		return false;
	}

	public string GetRandomUnlockedLevel()
	{
		int count = _levelUnLocked.Count;
		System.Random random = new System.Random((int)Time.realtimeSinceStartup);
		int num = random.Next(0, count);
		int num2 = 0;
		foreach (KeyValuePair<string, int> item in _levelUnLocked)
		{
			if (num2 != num)
			{
				num2++;
				continue;
			}
			return item.Key;
		}
		return string.Empty;
	}

	public void AddPlayTime(float time)
	{
		int num = (int)time;
		_totalTime += num;
	}

	public void AddKill(string type)
	{
		_totalKill++;
		if (_killEnemy.ContainsKey(type))
		{
			Dictionary<string, int> killEnemy;
			Dictionary<string, int> dictionary = (killEnemy = _killEnemy);
			string key2;
			string key = (key2 = type);
			int num = killEnemy[key2];
			dictionary[key] = num + 1;
		}
		else
		{
			_killEnemy[type] = 1;
		}
	}

	private int GetRankNumber(string rank)
	{
		int result = 0;
		if (GameManager.Instance != null)
		{
			if (rank.Equals(GameManager.Instance.LateGameConst.GS_RANK_1))
			{
				result = 100;
			}
			else if (rank.Equals(GameManager.Instance.LateGameConst.GS_RANK_2))
			{
				result = 90;
			}
			else if (rank.Equals(GameManager.Instance.LateGameConst.GS_RANK_3))
			{
				result = 80;
			}
			else if (rank.Equals(GameManager.Instance.LateGameConst.GS_RANK_4))
			{
				result = 70;
			}
			else if (rank.Equals(GameManager.Instance.LateGameConst.GS_RANK_5))
			{
				result = 60;
			}
			else if (rank.Equals(GameManager.Instance.LateGameConst.GS_RANK_6))
			{
				result = 50;
			}
		}
		return result;
	}

	public void ChangeLevelRank(string levelId, string rank)
	{
		int rankNumber = GetRankNumber(rank);
		if (_levelRank.ContainsKey(levelId))
		{
			int num = _levelRank[levelId];
			if (rankNumber > num)
			{
				_levelRank[levelId] = rankNumber;
			}
		}
		else
		{
			_levelRank[levelId] = rankNumber;
		}
	}

	public void clearLevelRank(string levelId)
	{
		_levelRank.Remove(levelId);
	}

	public string GetLevelRank(string levelId)
	{
		string result = string.Empty;
		int num = 0;
		if (_levelRank.ContainsKey(levelId))
		{
			num = _levelRank[levelId];
		}
		switch (num)
		{
		case 100:
			result = GameManager.Instance.LateGameConst.GS_RANK_1;
			break;
		case 90:
			result = GameManager.Instance.LateGameConst.GS_RANK_2;
			break;
		case 80:
			result = GameManager.Instance.LateGameConst.GS_RANK_3;
			break;
		case 70:
			result = GameManager.Instance.LateGameConst.GS_RANK_4;
			break;
		case 60:
			result = GameManager.Instance.LateGameConst.GS_RANK_5;
			break;
		case 50:
			result = GameManager.Instance.LateGameConst.GS_RANK_6;
			break;
		}
		return result;
	}

	public void MissionSuccess(string levelId)
	{
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			if (_levelPlayerTimes.ContainsKey(levelId))
			{
				Dictionary<string, int> levelPlayerTimes;
				Dictionary<string, int> dictionary = (levelPlayerTimes = _levelPlayerTimes);
				string key2;
				string key = (key2 = levelId);
				int num = levelPlayerTimes[key2];
				dictionary[key] = num + 1;
			}
			else
			{
				_levelPlayerTimes[levelId] = 1;
			}
		}
	}

	public void SetMissionFinishedFlag(string missionId, bool flag)
	{
		int num = 1;
		int value = 0;
		if (_missionSave.ContainsKey(missionId))
		{
			if (flag)
			{
				value = _missionSave[missionId];
				value |= num;
				_missionSave[missionId] = value;
			}
			else
			{
				value = _missionSave[missionId];
				value &= ~num;
				_missionSave[missionId] = value;
			}
		}
		else if (flag)
		{
			_missionSave[missionId] = num;
		}
		else
		{
			_missionSave[missionId] = value;
		}
	}

	public void SetMissionNewFlag(string missionId, bool flag)
	{
		int num = 16;
		int value = 0;
		if (_missionSave.ContainsKey(missionId))
		{
			if (flag)
			{
				value = _missionSave[missionId];
				value |= num;
				_missionSave[missionId] = value;
			}
			else
			{
				value = _missionSave[missionId];
				value &= ~num;
				_missionSave[missionId] = value;
			}
		}
		else if (flag)
		{
			_missionSave[missionId] = num;
		}
		else
		{
			_missionSave[missionId] = value;
		}
	}

	public void SetMissionGetRewardFlag(string missionId, bool flag)
	{
		int num = 256;
		int value = 0;
		if (_missionSave.ContainsKey(missionId))
		{
			if (flag)
			{
				value = _missionSave[missionId];
				value |= num;
				_missionSave[missionId] = value;
			}
			else
			{
				value = _missionSave[missionId];
				value &= ~num;
				_missionSave[missionId] = value;
			}
		}
		else if (flag)
		{
			_missionSave[missionId] = num;
		}
		else
		{
			_missionSave[missionId] = value;
		}
	}

	public bool MissionIsFinished(string missionId)
	{
		int num = 1;
		int num2 = 0;
		if (_missionSave.ContainsKey(missionId))
		{
			num2 = _missionSave[missionId];
			if ((num & num2) > 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public void removeMission(string id)
	{
		_missionSave.Remove(id);
	}

	public bool MissionIsNew(string missionId)
	{
		int num = 16;
		int num2 = 0;
		if (_missionSave.ContainsKey(missionId))
		{
			num2 = _missionSave[missionId];
			if ((num & num2) > 0)
			{
				return true;
			}
			return false;
		}
		if (MissionManager.Instance != null)
		{
			MissionData missionById = MissionManager.Instance.getMissionById(missionId);
			if (missionById != null)
			{
				return missionById.New;
			}
			return false;
		}
		return false;
	}

	public bool MissionHasGetReward(string missionId)
	{
		int num = 256;
		int num2 = 0;
		if (_missionSave.ContainsKey(missionId))
		{
			num2 = _missionSave[missionId];
			if ((num & num2) > 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public void Save(SaveObject saveObject, SaveDocument document)
	{
		saveObject["Music"] = SoundManager._enableBGM;
		saveObject["Sound"] = SoundManager._enableSFX;
		saveObject["LocalNotification"] = PluginManager._localPushNotification;
		saveObject["Name"] = _playerName;
		saveObject["CurrentXP"] = _currentXp;
		saveObject["CurrentXpPercent"] = _currentXpPrecent;
		saveObject["CurrentLevel"] = _currentLevel;
		saveObject["CurrentSoftCurrency"] = _currentSoftCurrency;
		saveObject["CurrentHardCurrency"] = _currentHardCurrency;
		saveObject["BossRushCount"] = _bossRushCount;
		saveObject["BagSize"] = _bagSize;
		saveObject["TotalSc"] = _totalSc;
		saveObject["TotalHc"] = _totalHc;
		saveObject["TotalKill"] = _totalKill;
		saveObject["TotalTime"] = _totalTime;
		saveObject["LastDailyBonusTime"] = SaveUtils.SaveDateTime(_lastDailyBonusTime);
		saveObject["LastBossRushRefreshTime"] = SaveUtils.SaveDateTime(_lastBossRushRefreshTime);
		saveObject["LastDailyMissionRefreashTime"] = SaveUtils.SaveDateTime(_lastDailyMissionRefreshTime);
		saveObject["DailyBonusCombo"] = _dailyBonusCombo;
		SaveDictionary(saveObject, _dailyMissions, "DailyMissions");
		saveObject["Rate"] = _rate;
		saveObject["TapjoyPoint"] = _tapjoyPoint;
		saveObject["playTime"] = _playTime;
		saveObject["playTimeStep"] = _playTimeStep;
		saveObject["PvPKillCount"] = _pvpKillCount;
		saveObject["PvPTimeThisRank"] = _pvpTimeThisRank;
		saveObject["PvPWinningSteak"] = _pvpWinningStreak;
		saveObject["PvPOneBattleFinished"] = _pvpBattleFinishedSinceV420;
		saveObject["UpgradeWeaponTimes"] = _upgradeWeaponTimes;
		saveObject["UpgradeSkillTimes"] = _upgradeSkillTimes;
		saveObject["PlayMultiplayerTimes"] = _playMultiplayerTimes;
		saveObject["MaxCombo"] = _maxCombo;
		saveObject["DailyCombo"] = _dailyCombo;
		saveObject["saveFlag"] = _flag;
		saveObject["ServerAreaId"] = _serverAreaId;
		saveObject["ServerAreaHaveSelected"] = _serverAreaHaveSelected;
		saveObject["UseRreeHcToRevive"] = _useRreeHcToRevive;
		saveObject["HavePopupGuangnum"] = _havePopupGuangnum;
		saveObject["DragonPoint"] = _dragonPoint;
		saveObject["GiftDataMD5"] = _giftDataContentMD5;
		saveObject["IapPurchasedDataMD5"] = _iapPurchasedDataContentMD5;
		saveObject["HideItemInStore"] = _isHideStoreItemByPower;
		saveObject["MBoxHalf"] = _isMBoxHalf;
		saveObject["MBox5Half"] = _isMBox5Half;
		saveObject["MBoxHalfTime"] = _mboxHalfTime;
		saveObject["MBox5HalfTime"] = _mbox5HalfTime;
		saveObject["ShowHardModePopup"] = _showHardModePopup;
		saveObject["serverNumber"] = _serverNumber;
		saveObject["dailyPvPTimes"] = _dailyPvPTime;
		saveObject["hasGetDailyPvPTimeReward"] = _hasGetDailyPvPTimeReward;
		saveObject["hasGetPvPTimeReward"] = _hasGetPvPTimeReward;
		saveObject["todayEndTime"] = _todayEndTime;
		saveObject["addPowerTimes"] = _addPowerTimes;
		saveObject["openUDID"] = _openUDID;
		saveObject["freeMboxTime"] = _freeMBoxTime;
		saveObject["platformFlg"] = Application.platform.ToString();
		if (_isValid)
		{
			if (FlurryManager._isSaveBroken || FlurryManager._isCrack)
			{
				_isValid = false;
			}
			saveObject["IsValid"] = _isValid;
		}
		else
		{
			saveObject["IsValid"] = false;
		}
		if (_isDataValid)
		{
			saveObject["IsDataValid"] = true;
		}
		else
		{
			saveObject["IsDataValid"] = false;
		}
		SaveObject saveObject2 = new SaveObject();
		_playerInventory.Save(saveObject2, document);
		saveObject["Inventory"] = saveObject2;
		SaveArray saveArray = new SaveArray();
		for (int i = 0; i < 10; i++)
		{
			SaveObject saveObject3 = new SaveObject();
			_itemInfos[i].Save(saveObject3, document);
			saveArray.Add(saveObject3);
		}
		saveObject["Equipments"] = saveArray;
		saveObject["IapRecommendId"] = _iapRecommendId;
		saveObject["IsIapRecommendShowed"] = _isIapRecommendShowed;
		saveObject["IsIapRecommendBought"] = _isIapRecommendBought;
		saveObject["IapRecommendStartTime"] = _iapRecommendStartTime;
		saveObject["LastLoadiCloudServerTime"] = _lastLoadiCloudServerTimeSeconds;
		saveObject["LastLoadiCloudTime"] = SaveUtils.SaveDateTime(_lastLoadiCloudTime);
		saveObject["IapPromotionEndTime"] = _iapPromotionEndTime;
		SaveDictionary(saveObject, _skillUnlock, "SkillUnlock");
		SaveDictionary(saveObject, _towerUnLocked, "TowerUnLocked");
		SaveDictionary(saveObject, _levelUnLocked, "LevelUnLocked");
		SaveDictionary(saveObject, _levelRank, "LevelRank");
		SaveDictionary(saveObject, _levelPlayerTimes, "LevelPlayerTimes");
		SaveDictionary(saveObject, _skillUpgraded, "SkillUpgraded");
		SaveDictionary(saveObject, _killEnemy, "CountKillEnemy");
		SaveDictionary(saveObject, _tutorialTip, "TutorialTip");
		SaveDictionary(saveObject, _missionSave, "MissionSave");
		SaveDictionary(saveObject, _titles, "Titles");
		SaveDictionary(saveObject, _dragonBossKilled, "DragonBossKilled");
		SaveDictionary(saveObject, _mBoxCountSave, "MBoxSave");
		SaveList(saveObject, document, _IAPs, "IAP");
	}

	public void saveList(SaveObject save, List<string> list, string name)
	{
		SaveArray saveArray = new SaveArray();
		for (int i = 0; i < list.Count; i++)
		{
			SaveObject saveObject = new SaveObject();
			saveObject["key"] = i;
			saveObject["value"] = list[i];
			saveArray.Add(saveObject);
		}
		save[name] = saveArray;
	}

	public void loadList(SaveObject save, List<string> list, string name)
	{
		if (save[name] == null)
		{
			return;
		}
		SaveArray saveArray = save[name] as SaveArray;
		foreach (SaveObject item in saveArray)
		{
			list.Add((string)item["value"]);
		}
	}

	public void SaveDictionary(SaveObject saveObject, Dictionary<string, int> dictionary, string name)
	{
		SaveArray saveArray = new SaveArray();
		foreach (string key in dictionary.Keys)
		{
			SaveObject saveObject2 = new SaveObject();
			saveObject2["Key"] = key;
			saveObject2["Value"] = dictionary[key];
			saveArray.Add(saveObject2);
		}
		saveObject[name] = saveArray;
	}

	public void LoadDictionary(SaveObject saveObject, Dictionary<string, int> dictionary, string name)
	{
		if (saveObject[name] == null)
		{
			return;
		}
		SaveArray saveArray = saveObject[name] as SaveArray;
		foreach (SaveObject item in saveArray)
		{
			string key = (string)item["Key"];
			int value = (int)item["Value"];
			dictionary.Add(key, value);
		}
	}

	public void Load(SaveObject saveObject, SaveDocument document)
	{
		if (saveObject["platformFlg"] != null)
		{
			string text = (string)saveObject["platformFlg"];
			if (!text.Equals(Application.platform.ToString()))
			{
				GameManager.Instance.NewGame();
				GameManager.Instance.DontSave = true;
				Application.Quit();
				return;
			}
		}
		if (saveObject["LocalNotification"] != null)
		{
			PluginManager._localPushNotification = (bool)saveObject["LocalNotification"];
		}
		if (saveObject["Music"] != null)
		{
			SoundManager._enableBGM = (bool)saveObject["Music"];
		}
		if (saveObject["Sound"] != null)
		{
			SoundManager._enableSFX = (bool)saveObject["Sound"];
		}
		if (saveObject["Rate"] != null)
		{
			_rate = (bool)saveObject["Rate"];
		}
		if (saveObject["TapjoyPoint"] != null)
		{
			_tapjoyPoint = (int)saveObject["TapjoyPoint"];
		}
		_playerName = (string)saveObject["Name"];
		_currentXp = (int)saveObject["CurrentXP"];
		_currentXpPrecent = (float)saveObject["CurrentXpPercent"];
		_currentLevel = (int)saveObject["CurrentLevel"];
		_currentSoftCurrency = (int)saveObject["CurrentSoftCurrency"];
		_currentHardCurrency = (int)saveObject["CurrentHardCurrency"];
		if (saveObject["MBoxHalf"] != null)
		{
			_isMBoxHalf = (bool)saveObject["MBoxHalf"];
		}
		if (saveObject["MBox5Half"] != null)
		{
			_isMBox5Half = (bool)saveObject["MBox5Half"];
		}
		if (saveObject["saveFlag"] != null)
		{
			_flag = (int)saveObject["saveFlag"];
		}
		else
		{
			_flag = 0;
		}
		if (saveObject["PvPTimeThisRank"] != null)
		{
			_pvpTimeThisRank = (int)saveObject["PvPTimeThisRank"];
		}
		else
		{
			_pvpTimeThisRank = 0;
		}
		if (saveObject["PvPWinningSteak"] != null)
		{
			_pvpWinningStreak = (int)saveObject["PvPWinningSteak"];
		}
		else
		{
			_pvpWinningStreak = 0;
		}
		if (saveObject["PvPOneBattleFinished"] != null)
		{
			_pvpBattleFinishedSinceV420 = (int)saveObject["PvPOneBattleFinished"];
		}
		else
		{
			_pvpBattleFinishedSinceV420 = 0;
		}
		if (saveObject["todayEndTime"] != null)
		{
			_todayEndTime = (int)saveObject["todayEndTime"];
		}
		else
		{
			_todayEndTime = 0;
		}
		if (saveObject["freeMboxTime"] != null)
		{
			_freeMBoxTime = (int)saveObject["freeMboxTime"];
		}
		else
		{
			_freeMBoxTime = 0;
		}
		if (saveObject["MBoxHalfTime"] != null)
		{
			_mboxHalfTime = (int)saveObject["MBoxHalfTime"];
		}
		if (saveObject["MBox5HalfTime"] != null)
		{
			_mbox5HalfTime = (int)saveObject["MBox5HalfTime"];
		}
		if (saveObject["PvPKillCount"] != null)
		{
			_pvpKillCount = (int)saveObject["PvPKillCount"];
		}
		else
		{
			_pvpKillCount = 0;
		}
		if (saveObject["BossRushCount"] != null)
		{
			_bossRushCount = (int)saveObject["BossRushCount"];
		}
		else
		{
			_bossRushCount = 0;
		}
		if (saveObject["openUDID"] != null)
		{
			_openUDID = (string)saveObject["openUDID"];
		}
		else
		{
			_openUDID = string.Empty;
		}
		if (saveObject["dailyPvPTimes"] != null)
		{
			_dailyPvPTime = (int)saveObject["dailyPvPTimes"];
		}
		else
		{
			_dailyPvPTime = 0;
		}
		if (saveObject["hasGetDailyPvPTimeReward"] != null)
		{
			_hasGetDailyPvPTimeReward = (bool)saveObject["hasGetDailyPvPTimeReward"];
		}
		else
		{
			_hasGetDailyPvPTimeReward = false;
		}
		if (saveObject["addPowerTimes"] != null)
		{
			_addPowerTimes = (int)saveObject["addPowerTimes"];
		}
		else
		{
			_addPowerTimes = 0;
		}
		if (saveObject["ShowHardModePopup"] != null)
		{
			_showHardModePopup = (short)(int)saveObject["ShowHardModePopup"];
		}
		else
		{
			_showHardModePopup = 0;
		}
		if (saveObject["playTime"] != null)
		{
			_playTime = (float)saveObject["playTime"];
		}
		else
		{
			_playTime = 0.01f;
		}
		if (saveObject["playTimeStep"] != null)
		{
			_playTimeStep = (int)saveObject["playTimeStep"];
		}
		else
		{
			_playTimeStep = 0;
		}
		if (saveObject["HideItemInStore"] != null)
		{
			_isHideStoreItemByPower = (bool)saveObject["HideItemInStore"];
		}
		else
		{
			_isHideStoreItemByPower = true;
		}
		if (saveObject["hasGetPvPTimeReward"] != null)
		{
			_hasGetPvPTimeReward = (bool)saveObject["hasGetPvPTimeReward"];
		}
		else
		{
			_hasGetPvPTimeReward = false;
		}
		if (saveObject["TotalSc"] != null)
		{
			_totalSc = (int)saveObject["TotalSc"];
		}
		if (saveObject["TotalHc"] != null)
		{
			_totalHc = (int)saveObject["TotalHc"];
		}
		if (saveObject["TotalKill"] != null)
		{
			_totalKill = (int)saveObject["TotalKill"];
		}
		if (saveObject["TotalTime"] != null)
		{
			_totalTime = (int)saveObject["TotalTime"];
		}
		if (saveObject["UpgradeWeaponTimes"] != null)
		{
			_upgradeWeaponTimes = (int)saveObject["UpgradeWeaponTimes"];
		}
		if (saveObject["UpgradeSkillTimes"] != null)
		{
			_upgradeSkillTimes = (int)saveObject["UpgradeSkillTimes"];
		}
		if (saveObject["PlayMultiplayerTimes"] != null)
		{
			_playMultiplayerTimes = (int)saveObject["PlayMultiplayerTimes"];
		}
		if (saveObject["MaxCombo"] != null)
		{
			_maxCombo = (int)saveObject["MaxCombo"];
		}
		if (saveObject["DailyCombo"] != null)
		{
			_dailyCombo = (int)saveObject["DailyCombo"];
		}
		else
		{
			_dailyCombo = 0;
		}
		if (saveObject["LastDailyBonusTime"] != null)
		{
			_lastDailyBonusTime = SaveUtils.LoadDateTime(saveObject["LastDailyBonusTime"]);
		}
		if (saveObject["LastBossRushRefreshTime"] != null)
		{
			_lastBossRushRefreshTime = SaveUtils.LoadDateTime(saveObject["LastBossRushRefreshTime"]);
		}
		else
		{
			_lastBossRushRefreshTime = default(DateTime);
		}
		if (saveObject["LastDailyMissionRefreashTime"] != null)
		{
			_lastDailyMissionRefreshTime = SaveUtils.LoadDateTime(saveObject["LastDailyMissionRefreashTime"]);
		}
		else
		{
			_lastDailyMissionRefreshTime = default(DateTime);
		}
		if (saveObject["LastLoadiCloudServerTime"] != null)
		{
			_lastLoadiCloudServerTimeSeconds = (int)saveObject["LastLoadiCloudServerTime"];
		}
		else
		{
			_lastLoadiCloudServerTimeSeconds = 0;
		}
		if (saveObject["LastLoadiCloudTime"] != null)
		{
			_lastLoadiCloudTime = SaveUtils.LoadDateTime(saveObject["LastLoadiCloudTime"]);
		}
		else
		{
			_lastLoadiCloudTime = default(DateTime);
		}
		_dailyMissions = new Dictionary<string, int>();
		LoadDictionary(saveObject, _dailyMissions, "DailyMissions");
		if (saveObject["DailyBonusCombo"] != null)
		{
			_dailyBonusCombo = (int)saveObject["DailyBonusCombo"];
		}
		if (saveObject["ServerAreaId"] != null)
		{
			_serverAreaId = (int)saveObject["ServerAreaId"];
		}
		if (saveObject["ServerAreaHaveSelected"] != null)
		{
			_serverAreaHaveSelected = (bool)saveObject["ServerAreaHaveSelected"];
		}
		if (saveObject["serverNumber"] != null)
		{
			_serverNumber = (int)saveObject["serverNumber"];
			if (_serverNumber != GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS.Length)
			{
				_serverAreaHaveSelected = false;
			}
		}
		_serverNumber = GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS.Length;
		if (saveObject["UseRreeHcToRevive"] != null)
		{
			_useRreeHcToRevive = (bool)saveObject["UseRreeHcToRevive"];
		}
		if (saveObject["HavePopupGuangnum"] != null)
		{
			_havePopupGuangnum = (bool)saveObject["HavePopupGuangnum"];
		}
		if (saveObject["DragonPoint"] != null)
		{
			_dragonPoint = (int)saveObject["DragonPoint"];
		}
		if (saveObject["GiftDataMD5"] != null)
		{
			_giftDataContentMD5 = (string)saveObject["GiftDataMD5"];
		}
		if (saveObject["IapPurchasedDataMD5"] != null)
		{
			_iapPurchasedDataContentMD5 = (string)saveObject["IapPurchasedDataMD5"];
		}
		if (saveObject["IsValid"] != null)
		{
			_isValid = (bool)saveObject["IsValid"];
			if (!_isValid)
			{
				FlurryManager._isSaveBroken = true;
			}
		}
		if (saveObject["IsDataValid"] != null)
		{
			_isDataValid = (bool)saveObject["IsDataValid"];
		}
		if (saveObject["IapRecommendId"] != null)
		{
			_iapRecommendId = (string)saveObject["IapRecommendId"];
		}
		if (saveObject["IsIapRecommendShowed"] != null)
		{
			_isIapRecommendShowed = (bool)saveObject["IsIapRecommendShowed"];
		}
		if (saveObject["IsIapRecommendBought"] != null)
		{
			_isIapRecommendBought = (bool)saveObject["IsIapRecommendBought"];
		}
		if (saveObject["IapRecommendStartTime"] != null)
		{
			_iapRecommendStartTime = (string)saveObject["IapRecommendStartTime"];
		}
		if (saveObject["IapPromotionEndTime"] != null)
		{
			_iapPromotionEndTime = (string)saveObject["IapPromotionEndTime"];
		}
		_playerInventory.Reset();
		_playerInventory.Load(saveObject["Inventory"] as SaveObject, document);
		SaveArray saveArray = saveObject["Equipments"] as SaveArray;
		int num = 0;
		foreach (SaveObject item in saveArray)
		{
			_itemInfos[num].Load(item, document);
			num++;
		}
		if (saveObject["BagSize"] != null)
		{
			_bagSize = (int)saveObject["BagSize"];
			_bagSize = GameManager.Instance._gameConst.InventorySize;
		}
		_dragonBossKilled.Clear();
		LoadDictionary(saveObject, _dragonBossKilled, "DragonBossKilled");
		_titles.Clear();
		LoadDictionary(saveObject, _titles, "Titles");
		_skillUnlock.Clear();
		LoadDictionary(saveObject, _skillUnlock, "SkillUnlock");
		_killEnemy.Clear();
		LoadDictionary(saveObject, _killEnemy, "CountKillEnemy");
		_tutorialTip.Clear();
		LoadDictionary(saveObject, _tutorialTip, "TutorialTip");
		_levelRank.Clear();
		LoadDictionary(saveObject, _levelRank, "LevelRank");
		_skillUpgraded.Clear();
		LoadDictionary(saveObject, _skillUpgraded, "SkillUpgraded");
		_levelUnLocked.Clear();
		LoadDictionary(saveObject, _levelUnLocked, "LevelUnLocked");
		_towerUnLocked.Clear();
		LoadDictionary(saveObject, _towerUnLocked, "TowerUnLocked");
		_missionSave.Clear();
		LoadDictionary(saveObject, _missionSave, "MissionSave");
		_mBoxCountSave.Clear();
		if (saveObject["MBoxSave"] != null)
		{
			LoadDictionary(saveObject, _mBoxCountSave, "MBoxSave");
		}
		_levelPlayerTimes.Clear();
		LoadDictionary(saveObject, _levelPlayerTimes, "LevelPlayerTimes");
		_IAPs.Clear();
		LoadList(saveObject, document, _IAPs, "IAP");
		if (_currentSoftCurrency < 0)
		{
			_currentSoftCurrency = 0;
		}
		if (_currentHardCurrency < 0)
		{
			_currentHardCurrency = 0;
		}
		UnlockDefault();
		FixVersion_1();
		FixVersion_13();
	}

	public void UnlockDefault()
	{
		_towerUnLocked["tower_01"] = 1;
		_levelUnLocked["tower_01_level_01_normal"] = 1;
		_levelUnLocked["tower_01_level_01_normal_h"] = 1;
	}

	public void FixVersion_1()
	{
		if (GameManager.Instance.Versions.Count == 1 && GameManager.Instance.Versions.Contains(GameManager.VER_1) && _levelUnLocked.ContainsKey("tower_01_level_05_hard"))
		{
			_towerUnLocked["tower_02"] = 1;
		}
	}

	public void FixVersion_13()
	{
		if (GameManager.Instance.Versions.Contains(GameManager.VER_1) || GameManager.Instance.Versions.Contains(GameManager.VER_3))
		{
			if (!SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE"))
			{
				UnlockSkill("IDS_SKILL_DEFENSE");
			}
			if (!SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
			{
				UnlockSkill("IDS_SKILL_CHARGE");
			}
			UnlockTower("tower_02");
			UnlockTower("dungeon_01");
			UnlockTower("dungeon_02");
		}
	}

	public bool IsDataVersionValid()
	{
		if (GameManager.Instance.Versions.Contains(GameManager.VER_1) || GameManager.Instance.Versions.Contains(GameManager.VER_3) || GameManager.Instance.Versions.Contains(GameManager.VER_4) || GameManager.Instance.Versions.Contains(GameManager.VER_5) || GameManager.Instance.Versions.Contains(GameManager.VER_6) || GameManager.Instance.Versions.Contains(GameManager.VER_7) || GameManager.Instance.Versions.Contains(GameManager.VER_8))
		{
			if (GameManager.Instance.Versions.Contains(GameManager.VER_9))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public void FixUnlockTower()
	{
		TowerData[] dataTable = GameManager.Instance._towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._isDungeon)
			{
				if (_currentLevel >= towerData._unlockLevel || _towerUnLocked.ContainsKey(towerData._towerId))
				{
					_towerUnLocked.Remove(towerData._towerId);
					UnlockTower(towerData._towerId);
				}
			}
			else if (_towerUnLocked.ContainsKey(towerData._towerId))
			{
				_towerUnLocked.Remove(towerData._towerId);
				UnlockTower(towerData._towerId);
			}
		}
	}

	public void SaveList(SaveObject saveObject, SaveDocument document, List<IAPSave> list, string name)
	{
		SaveArray saveArray = new SaveArray();
		foreach (IAPSave iAP in _IAPs)
		{
			SaveObject saveObject2 = new SaveObject();
			iAP.Save(saveObject2, document);
			saveArray.Add(saveObject2);
		}
		saveObject[name] = saveArray;
	}

	public void LoadList(SaveObject saveObject, SaveDocument document, List<IAPSave> list, string name)
	{
		if (saveObject[name] == null)
		{
			return;
		}
		SaveArray saveArray = (SaveArray)saveObject[name];
		foreach (SaveObject item in saveArray)
		{
			IAPSave iAPSave = new IAPSave();
			iAPSave.Load(item, document);
			list.Add(iAPSave);
		}
	}

	public void BuyIAP(string iapId, string moneyType, float moneyNumber, int hc, int sc)
	{
		IAPSave iAPSave = new IAPSave();
		iAPSave._id = iapId;
		iAPSave._moneyType = moneyType;
		iAPSave._moneyNumber = moneyNumber;
		iAPSave._hc = hc;
		iAPSave._sc = sc;
		iAPSave._level = _currentLevel;
		iAPSave._maxUnlockLevel = GameManager.Instance.LevelManager.GetLastLockedLevel();
		DateTime utcNow = DateTime.UtcNow;
		iAPSave._year = utcNow.Year;
		iAPSave._month = utcNow.Month;
		iAPSave._day = utcNow.Day;
		_IAPs.Add(iAPSave);
	}
}
