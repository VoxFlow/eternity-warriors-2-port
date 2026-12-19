using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EW2;
using Glu.Plugins.AAds;
using Glu.Plugins.AInAppPurchase;
using Glu.Plugins.ASocial;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public enum State
	{
		INTRO = 0,
		COMBAT = 1,
		HOME = 2
	}

	public enum ICloudResultState
	{
		SUCCESS = 0,
		FAILED = 1,
		COOLDOWNING = 2
	}

	[Serializable]
	public class StateTransitionSounds
	{
		public State _state;

		public AudioClip _onEnter;

		public State State
		{
			get
			{
				return _state;
			}
		}

		public AudioClip OnEnter
		{
			get
			{
				return _onEnter;
			}
		}
	}

	public enum GameMode
	{
		SinglePlay = 0,
		Multiplay = 1
	}

	private struct DeviceInfo
	{
		public bool isHighResolution;

		public int DeviceLevel;

		public int shadowLevel;
	}

	public delegate void ICloudResult(ICloudResultState results, int surplusSeconds);

	private const int EQUIP_MAX = 10;

	private const string SAVE_TAG_PLAYER_PROFILE = "PlayerProfile";

	private bool _isArenaPromotion;

	private bool _canOtherGetArenaReward;

	private bool _canSelfGetArenaReward;

	private GameMode _gameMode;

	public float _pauseRestartMinimumTime = 60f;

	public float _developmentPauseRestartMinimumTime = 10f;

	public SceneManager _sceneManager;

	private GameObject[] _equipmentPrefabs = new GameObject[10];

	[HideInInspector]
	public bool _playerWithDual = true;

	private bool _backToLevelSelect;

	private Dictionary<string, bool> _isHardMode = new Dictionary<string, bool>();

	private int _crashHc;

	private bool _needShowPlayHaven = true;

	private bool _firstEnterMainMenu = true;

	private bool _needTryShowFailRecommendInStore;

	public static string VER_1 = "1";

	public static string VER_3 = "3";

	public static string VER_4 = "4";

	public static string VER_5 = "5";

	public static string VER_6 = "6";

	public static string VER_7 = "7";

	public static string VER_8 = "8";

	public static string VER_9 = "9";

	public static string VER_10 = "10";

	public static string curVersion = VER_10;

	private List<string> _versions = new List<string>();

	private bool networkReachable = true;

	public bool maskNetworkReachable;

	private int _otherDragonPoint;

	private PlayerProfile _playerProfile;

	private float _pauseStartTime;

	public ItemDataList[] _itemDataList;

	private ItemDatabase _itemDatabase;

	public EnemyDataBase _enemyDataList;

	public EnemyDataBase _enemyDataList2;

	private EnemyDataManager _enemyDataManager2;

	private EnemyDataManager _enemyDataManager;

	public BuffDataBase _buffDataBase;

	public LevelDataBase _levelDataBase;

	public LevelEnemyCacheConfig _levelCacheEnemyCfg;

	private LevelCacheEnemyData _currlevelCacheEnemyData;

	private LevelManager _levelManager;

	public MapDataBase[] _mapDataBaseList;

	private MapManager _mapManager;

	public TowerDataBase _towerDataBase;

	private CombatConfig _combatConfig = new CombatConfig();

	public SaveDocumentAsset _initialGameSave;

	private GameObject _player;

	private ActionController _playerController;

	public PlayerLevelConfigDataBase _levelTable;

	public EndlessDataBase _endlessDataTable;

	private CurrentLvlData _currentLvlData;

	public DeviceLODSetting _lodSettings;

	public GameConst _gameConst;

	public SkillUpgradeDataBase[] _skillUpgradeDataBase = new SkillUpgradeDataBase[0];

	public EquipmentUpdateCostDataList _equipmentUpdateCostDataList;

	private EquipmentUpdateCostDataBase _equipmentUpdateCostDataBase;

	public EquipmentUpdateCostDataList _armorEquipmentUpdateCostDataList;

	private EquipmentUpdateCostDataBase _armorEquipmentUpdateCostDataBase;

	public DragonEquipmentUpgradeCostDataBase _dragonEquipmentUpgradeDataBase;

	public DragonEquipmentUpgradeCostDataBase _dragonArmorUpgradeDataBase;

	private float _levelPlayTime;

	private int _damageTotal;

	private string _popupMessage;

	private ButtonConfig _midButtonConfig;

	private ButtonConfig _closeButtonConfig;

	private DeviceInfo _deviceInfo;

	private int _maxComboHit;

	private State _currentState;

	private State _previousState;

	private State _nextState;

	private bool _changeState;

	private int _gCInviteState;

	private bool _savePending;

	public Action<State> EventOnEnterState;

	private string[] addScenes;

	private bool _isSinglePlayer;

	private bool _isDungeon;

	private string _selectedStageId;

	private string _selectedTowerId;

	private bool _fromMultiPlayer;

	private bool _gotoInventory;

	private bool _gotoStore;

	private bool _gotoLevelSelect;

	private bool _gotoPvpLobby;

	private bool _gotoPracticeLobby;

	private bool _gotoLobby;

	private bool _gotoGCLobby;

	private bool _gotoTowerSelect;

	private bool _gotoSkill;

	private bool _gotoOption;

	private bool _gotoDragonTitle;

	private bool _gotoPromotionIAP;

	private int _serverTime;

	private int _realtimeSinceStartupForServerTime;

	private static GameManager _instance = null;

	private int _lodLevel;

	private bool _isFirstLoading;

	private bool hasPromptUserToSignIn;

	private bool userChooseToSkip;

	private bool loadingFromCloudDone;

	private bool cloudLoadError;

	private bool _isDataValid = true;

	private int _equipmentDataInValidFlg;

	[HideInInspector]
	public string _firstInstallVersion = "b_2.1.0";

	private bool _dontSave;

	public bool forceDoubleCoin;

	private bool _isCoinBuffOn;

	private int _coinBuffEffect = 100;

	private DateTime _coinBuffStartTime;

	private DateTime _coinBuffEndTime;

	public SpecialEquipmentList _specialEquipmentList;

	public DragonLevelAwardDataBase _dragonLevelAwardDataBase;

	public DragonTitleDataBase _dragonTitleDataBase;

	public LevelRecommendDataBase _levelRecommendDataBase;

	public MatchMakingDataBase _matchMakingDB;

	public bool IsArenaPromotion
	{
		get
		{
			return _isArenaPromotion;
		}
	}

	public bool CanSelfGetArenaReward
	{
		get
		{
			return _canSelfGetArenaReward;
		}
		set
		{
			_canSelfGetArenaReward = value;
		}
	}

	public bool CanOtherGetArenaReward
	{
		get
		{
			return _canOtherGetArenaReward;
		}
		set
		{
			_canOtherGetArenaReward = value;
		}
	}

	public GameMode SelectedGameMode
	{
		get
		{
			return _gameMode;
		}
		set
		{
			_gameMode = value;
		}
	}

	public bool BackToLevelSelect
	{
		get
		{
			return _backToLevelSelect;
		}
		set
		{
			_backToLevelSelect = value;
		}
	}

	public bool IsHardMode
	{
		get
		{
			if (_gameMode == GameMode.Multiplay || string.IsNullOrEmpty(_selectedTowerId))
			{
				return false;
			}
			if (!_isHardMode.ContainsKey(_selectedTowerId))
			{
				_isHardMode[_selectedTowerId] = false;
				return false;
			}
			return _isHardMode[_selectedTowerId];
		}
		set
		{
			if (_gameMode != GameMode.Multiplay && !string.IsNullOrEmpty(_selectedTowerId))
			{
				_isHardMode[_selectedTowerId] = value;
			}
		}
	}

	public int CrashHc
	{
		get
		{
			return _crashHc;
		}
		set
		{
			_crashHc = value;
		}
	}

	public bool NeedShowPlayHaven
	{
		get
		{
			return _needShowPlayHaven;
		}
		set
		{
			_needShowPlayHaven = value;
		}
	}

	public bool FirstEnterMainMenu
	{
		get
		{
			return _firstEnterMainMenu;
		}
		set
		{
			_firstEnterMainMenu = value;
		}
	}

	public bool NeedTryShowFailRecommendInStore
	{
		get
		{
			return _needTryShowFailRecommendInStore;
		}
		set
		{
			_needTryShowFailRecommendInStore = value;
		}
	}

	public List<string> Versions
	{
		get
		{
			return _versions;
		}
	}

	public int OtherDragpnPoint
	{
		get
		{
			return _otherDragonPoint;
		}
		set
		{
			_otherDragonPoint = value;
		}
	}

	public PlayerProfile PlayerProfile
	{
		get
		{
			return _playerProfile;
		}
	}

	public EnemyManager EnemyManager
	{
		get
		{
			return CombatController.Instance.EnemyManager;
		}
	}

	public EnemyDataManager EnemyDataManager2
	{
		get
		{
			return _enemyDataManager2;
		}
	}

	public EnemyDataManager EnemyDataManager
	{
		get
		{
			return _enemyDataManager;
		}
	}

	public LevelCacheEnemyData CurrlevelCacheEnemyData
	{
		get
		{
			return _currlevelCacheEnemyData;
		}
		set
		{
			_currlevelCacheEnemyData = value;
		}
	}

	public LevelManager LevelManager
	{
		get
		{
			return _levelManager;
		}
	}

	public MapManager MapManager
	{
		get
		{
			return _mapManager;
		}
	}

	public CombatConfig CombatConfig
	{
		get
		{
			return _combatConfig;
		}
	}

	public CurrentLvlData CurLvlData
	{
		get
		{
			return _currentLvlData;
		}
	}

	public GameConst LateGameConst
	{
		get
		{
			return _gameConst;
		}
	}

	public EquipmentUpdateCostDataBase EquipmentUpdateCostDataBase
	{
		get
		{
			return _equipmentUpdateCostDataBase;
		}
	}

	public EquipmentUpdateCostDataBase ArmorEquipmentUpdateCostDataBase
	{
		get
		{
			return _armorEquipmentUpdateCostDataBase;
		}
	}

	public float LevelPlayTime
	{
		get
		{
			return _levelPlayTime;
		}
		set
		{
			_levelPlayTime = value;
			_ew2LevelPlayTimeD = value;
		}
	}

	// CD-033 v4 (LP14-34): off the shipped pacing the level time is summed in double (a float sum of smaller frame steps rounds
	// differently from 30 fps); the shipped pacing keeps the original float sum (CombatController)
	private double _ew2LevelPlayTimeD;

	public void EW2AddLevelPlayTime(float dt)
	{
		_ew2LevelPlayTimeD += dt;
		_levelPlayTime = (float)_ew2LevelPlayTimeD;
	}

	public int DamageTotal
	{
		get
		{
			return _damageTotal;
		}
		set
		{
			_damageTotal = value;
		}
	}

	public int MaxComboHit
	{
		get
		{
			return _maxComboHit;
		}
		set
		{
			_maxComboHit = value;
		}
	}

	public State CurrentState
	{
		get
		{
			return _currentState;
		}
	}

	public int GCInviteState
	{
		get
		{
			return _gCInviteState;
		}
		set
		{
			_gCInviteState = value;
		}
	}

	private static string SaveFilePath
	{
		get
		{
			return Path.Combine(AJavaTools.GameInfo.GetFilesPath(), "savegame");
		}
	}

	public bool IsSinglePlayer
	{
		get
		{
			return _isSinglePlayer;
		}
		set
		{
			_isSinglePlayer = value;
		}
	}

	public bool IsDungeon
	{
		get
		{
			return _isDungeon;
		}
	}

	public string SelectedStageId
	{
		get
		{
			return _selectedStageId;
		}
		set
		{
			_selectedStageId = value;
			if (!(Instance != null) || Instance.LevelManager == null)
			{
				return;
			}
			LevelData levelData = Instance.LevelManager[_selectedStageId];
			CurLvlData.CurrentLevelData = levelData;
			if (levelData._difficulty.ToUpper() == "ENDLESS")
			{
				_isDungeon = true;
				if (levelData._towerId == "dungeon_04" || levelData._towerId == "dungeon_05" || levelData._towerId == "dungeon_04_h" || levelData._towerId == "dungeon_05_h")
				{
					CurLvlData.CurrentEndlessData = null;
					CurLvlData.CurrentLoopCount = 0;
				}
				else
				{
					CurLvlData.CurrentEndlessData = GetEndLessLevelData(_selectedStageId);
					CurLvlData.CurrentLoopCount = levelData._floor_Id - 1;
				}
			}
			else
			{
				_isDungeon = false;
				CurLvlData.CurrentEndlessData = null;
				CurLvlData.CurrentLoopCount = 0;
			}
		}
	}

	public string SelectedTowerId
	{
		get
		{
			return _selectedTowerId;
		}
		set
		{
			_selectedTowerId = value;
		}
	}

	public bool FromMultiPlayer
	{
		get
		{
			return _fromMultiPlayer;
		}
		set
		{
			_fromMultiPlayer = value;
		}
	}

	public bool GoToInventory
	{
		get
		{
			return _gotoInventory;
		}
		set
		{
			_gotoInventory = value;
		}
	}

	public bool GoToStore
	{
		get
		{
			return _gotoStore;
		}
		set
		{
			_gotoStore = value;
		}
	}

	public bool GoToLevelSelect
	{
		get
		{
			return _gotoLevelSelect;
		}
		set
		{
			_gotoLevelSelect = value;
		}
	}

	public bool GoToPvpLobby
	{
		get
		{
			return _gotoPvpLobby;
		}
		set
		{
			_gotoPvpLobby = value;
		}
	}

	public bool GoToPracticeLobby
	{
		get
		{
			return _gotoPracticeLobby;
		}
		set
		{
			_gotoPracticeLobby = value;
		}
	}

	public bool GoToLobby
	{
		get
		{
			return _gotoLobby;
		}
		set
		{
			_gotoLobby = value;
		}
	}

	public bool GoToGCLobby
	{
		get
		{
			return _gotoGCLobby;
		}
		set
		{
			_gotoGCLobby = value;
		}
	}

	public bool GotoTowerSelect
	{
		get
		{
			return _gotoTowerSelect;
		}
		set
		{
			_gotoTowerSelect = value;
		}
	}

	public bool GoToSkill
	{
		get
		{
			return _gotoSkill;
		}
		set
		{
			_gotoSkill = value;
		}
	}

	public bool GoToOption
	{
		get
		{
			return _gotoOption;
		}
		set
		{
			_gotoOption = value;
		}
	}

	public bool GoToDratonTitle
	{
		get
		{
			return _gotoDragonTitle;
		}
		set
		{
			_gotoDragonTitle = value;
		}
	}

	public bool GoToPromotionIAP
	{
		get
		{
			return _gotoPromotionIAP;
		}
		set
		{
			_gotoPromotionIAP = value;
		}
	}

	public int RealtimeSinceStartupForServerTime
	{
		get
		{
			return _realtimeSinceStartupForServerTime;
		}
		set
		{
			_realtimeSinceStartupForServerTime = value;
		}
	}

	public int ServerTime
	{
		get
		{
			return _serverTime;
		}
		set
		{
			_serverTime = value;
		}
	}

	public static GameManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(GameManager)) as GameManager;
			}
			return _instance;
		}
	}

	public int LodLevel
	{
		get
		{
			return _lodLevel;
		}
	}

	public string DeviceLevel
	{
		get
		{
			if (_lodLevel < 2)
			{
				return "low_end";
			}
			return "high_end";
		}
	}

	public int DeviceLevelToIndex
	{
		get
		{
			if (_lodLevel < 2)
			{
				return 0;
			}
			return 1;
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
			_isDataValid = value;
		}
	}

	private bool IsAllEquipmentDataValid
	{
		get
		{
			if ((_equipmentDataInValidFlg != 0 || 1 == 0) && ConsoleManager.Instance.IsActive)
			{
				for (int i = 0; i < 10; i++)
				{
					EW_EQUIP_TYPE eW_EQUIP_TYPE = (EW_EQUIP_TYPE)i;
					if (HasEquipmentDataInValidFlg(eW_EQUIP_TYPE))
					{
						ConsoleManager.Instance.OutputToConsole(string.Format("equipment data[{0}] is invalid !", Enum.GetName(typeof(EW_EQUIP_TYPE), eW_EQUIP_TYPE)), EW_OUTPUT_TYPE.DATA_VALIDATION);
						PlayerProfile.IsEquipedItemDataValid(eW_EQUIP_TYPE);
					}
				}
			}
			return _equipmentDataInValidFlg == 0;
		}
	}

	private bool IsPVPDataValid
	{
		get
		{
			bool flag = PvPManager.Instance.PowerScore >= 0 && PvPManager.Instance.PowerScore <= Instance.LateGameConst.PVPPowerScoreVerify;
			if (!flag && ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole(string.Format("PvP data is invalid ! [PvP Power Score]: {0} , [Max Power Score]:{1}", PvPManager.Instance.PowerScore, Instance.LateGameConst.PVPPowerScoreVerify), EW_OUTPUT_TYPE.DATA_VALIDATION);
			}
			return flag;
		}
	}

	private bool IsCurrencyDataValid
	{
		get
		{
			bool flag = Instance.PlayerProfile.CurrentHardCurrency >= 0 && Instance.PlayerProfile.CurrentHardCurrency <= Instance.LateGameConst.HcLimited;
			if (!flag && ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole(string.Format("currency data is invalid ! [hc]: {0} , [Max hc limited]:{1}", Instance.PlayerProfile.CurrentHardCurrency, Instance.LateGameConst.HcLimited), EW_OUTPUT_TYPE.DATA_VALIDATION);
			}
			return flag;
		}
	}

	public bool IsAllDataValid
	{
		get
		{
			bool flag = Instance.PlayerProfile.IsDataValid && IsAllEquipmentDataValid && IsPVPDataValid && IsCurrencyDataValid;
			if (!flag)
			{
				Instance.PlayerProfile.IsDataValid = false;
			}
			return flag;
		}
	}

	public ItemDatabase ItemDatabase
	{
		get
		{
			return _itemDatabase;
		}
	}

	public StoreDatabase StoreDatabase
	{
		get
		{
			return _itemDatabase.StoreDatabase;
		}
	}

	public State PreviousState
	{
		get
		{
			return _previousState;
		}
	}

	public bool DontSave
	{
		get
		{
			return _dontSave;
		}
		set
		{
			_dontSave = value;
		}
	}

	public bool IsCoinBuffOn
	{
		get
		{
			return _isCoinBuffOn;
		}
	}

	public int CoinBuffEffect
	{
		get
		{
			return _coinBuffEffect;
		}
	}

	private void AddCurrentVersion()
	{
		foreach (string version in _versions)
		{
			if (version.Equals(curVersion))
			{
				return;
			}
		}
		_versions.Add(curVersion);
	}

	public void SaveList(SaveObject saveObject, List<string> list, string name)
	{
		SaveArray saveArray = new SaveArray();
		foreach (string item in list)
		{
			saveArray.Add(item);
		}
		saveObject[name] = saveArray;
	}

	public void LoadList(SaveObject saveObject, List<string> list, string name)
	{
		if (saveObject[name] == null)
		{
			return;
		}
		SaveArray saveArray = (SaveArray)saveObject[name];
		foreach (SaveValue item2 in saveArray)
		{
			string item = (string)item2;
			list.Add(item);
		}
	}

	public void ClearEnemyList()
	{
		if (AppManager.Instance != null && !AppManager.Instance.BundlesEnabled)
		{
		}
	}

	public void ClearSoundClip()
	{
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			SoundManager.Instance.ClearSoundClipResource();
		}
	}

	public void ClearItemList()
	{
		if (!(AppManager.Instance != null) || !AppManager.Instance.BundlesEnabled)
		{
			return;
		}
		ItemDataList[] itemDataList = _itemDataList;
		foreach (ItemDataList itemDataList2 in itemDataList)
		{
			ItemData[] items = itemDataList2.Items;
			foreach (ItemData itemData in items)
			{
				itemData._picPrefab = null;
				itemData._instancePrefab = null;
				itemData._dropPrefab = null;
				itemData._maskPrefab = null;
			}
		}
	}

	public void ClearStoreDataList()
	{
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			IAPManager.Instance.ClearStoreDataList();
		}
	}

	public DragonEquipmentUpgradeCostData GetDragonEquipmentUpgradeCostData(int forgeTime, bool isWeapon)
	{
		DragonEquipmentUpgradeCostData result = null;
		if (isWeapon)
		{
			if (null != _dragonEquipmentUpgradeDataBase && forgeTime >= 0 && forgeTime < _dragonEquipmentUpgradeDataBase._dataTable.Length)
			{
				result = _dragonEquipmentUpgradeDataBase._dataTable[forgeTime];
			}
		}
		else if (null != _dragonArmorUpgradeDataBase && forgeTime >= 0 && forgeTime < _dragonArmorUpgradeDataBase._dataTable.Length)
		{
			result = _dragonArmorUpgradeDataBase._dataTable[forgeTime];
		}
		return result;
	}

	public bool IsShowNewSkillUpgradeTip()
	{
		if (GetSkillNextUnlockLevel("dash_special"))
		{
			return true;
		}
		if (GetSkillNextUnlockLevel("dash_damage"))
		{
			return true;
		}
		if (GetSkillNextUnlockLevel("dash_rage"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE") && GetSkillNextUnlockLevel("defense_special"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE") && GetSkillNextUnlockLevel("defense_damage"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE") && GetSkillNextUnlockLevel("defense_rage"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GetSkillNextUnlockLevel("charge_special"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GetSkillNextUnlockLevel("charge_damage"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GetSkillNextUnlockLevel("charge_rage"))
		{
			return true;
		}
		return false;
	}

	public bool IsNewDashSkillUpgradeTip()
	{
		if (GetSkillNextUnlockLevel("dash_special"))
		{
			return true;
		}
		if (GetSkillNextUnlockLevel("dash_damage"))
		{
			return true;
		}
		if (GetSkillNextUnlockLevel("dash_rage"))
		{
			return true;
		}
		return false;
	}

	public bool IsNewBlockSkillUpgradeTip()
	{
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE") && GetSkillNextUnlockLevel("defense_special"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE") && GetSkillNextUnlockLevel("defense_damage"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE") && GetSkillNextUnlockLevel("defense_rage"))
		{
			return true;
		}
		return false;
	}

	public bool IsNewChargeSkillUpgradeTip()
	{
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GetSkillNextUnlockLevel("charge_special"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GetSkillNextUnlockLevel("charge_damage"))
		{
			return true;
		}
		if (Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GetSkillNextUnlockLevel("charge_rage"))
		{
			return true;
		}
		return false;
	}

	public bool GetSkillNextUnlockLevel(string upgradeKey)
	{
		int skillUpgradLevel = Instance.PlayerProfile.GetSkillUpgradLevel(upgradeKey);
		if (skillUpgradLevel >= 4)
		{
			return false;
		}
		SkillUpgradeDataBase[] skillUpgradeDataBase = _skillUpgradeDataBase;
		foreach (SkillUpgradeDataBase skillUpgradeDataBase2 in skillUpgradeDataBase)
		{
			SkillUpgradeData[] dataTable = skillUpgradeDataBase2._dataTable;
			foreach (SkillUpgradeData skillUpgradeData in dataTable)
			{
				if (upgradeKey == skillUpgradeData._attributeId && skillUpgradeData._index == skillUpgradLevel + 1)
				{
					if (Instance.PlayerProfile.CurrentLevel >= skillUpgradeData._levelLock)
					{
						return true;
					}
					return false;
				}
			}
		}
		return false;
	}

	public void ShowStateMessagePopup(string message, ButtonConfig midButtonConfig, ButtonConfig closeButtonConfig)
	{
		StopCoroutine("WaitShowMessagePopup");
		_popupMessage = message;
		_midButtonConfig = midButtonConfig;
		_closeButtonConfig = closeButtonConfig;
		StartCoroutine("WaitShowMessagePopup");
	}

	private IEnumerator WaitShowMessagePopup()
	{
		while (null == StateMessagePopupManager.Instance || !StateMessagePopupManager.Instance.Started)
		{
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		StateMessagePopupManager.Instance.ShowGeneralPopup(_popupMessage, _midButtonConfig, _closeButtonConfig);
	}

	public void PlayerIsHit()
	{
	}

	public bool IsEndlessLevel()
	{
		return LevelManager[SelectedStageId]._difficulty == "Endless";
	}

	public float GetFovFactor()
	{
		return (!_deviceInfo.isHighResolution) ? LateGameConst.FovFactorForLowRes : LateGameConst.FovFactorForHightRes;
	}

	public int GetDeviceLevel()
	{
		return _deviceInfo.DeviceLevel;
	}

	public int GetShadowLevel()
	{
		return _deviceInfo.shadowLevel;
	}

	public void ResetScoreCounter()
	{
		MaxComboHit = 0;
		LevelPlayTime = 0f;
		DamageTotal = 0;
	}

	public void CountFinalScore(out int timeScore, out int combatScore, out int lvlScore, out int comboScore, out int totalScore, out string rank, out int lvlPassTime)
	{
		totalScore = 0;
		int num = 0;
		if (CurLvlData.CurrentLevelData._timeGoal > 0)
		{
			num = (int)((float)CurLvlData.CurrentLevelData._timeGoal - (LevelPlayTime - (float)CurLvlData.CurrentLevelData._timeGoal * LateGameConst.GSFullTimeScore)) * LateGameConst.GSPerSecond;
		}
		if (num < 0)
		{
			num = 0;
		}
		if (CurLvlData.CurrentLoopCount > 0)
		{
			num *= CurLvlData.CurrentLoopCount;
		}
		timeScore = num;
		totalScore += num;
		totalScore += (comboScore = MaxComboHit * LateGameConst.GSPerComboIncrease);
		num = CurLvlData.CurrentLevelData._reward;
		if (CurLvlData.CurrentLoopCount > 0)
		{
			num *= CurLvlData.CurrentLoopCount;
		}
		lvlScore = num;
		totalScore += num;
		totalScore += (combatScore = DamageTotal * LateGameConst.GSPerHitReduce);
		if (totalScore < 0)
		{
			totalScore = 0;
		}
		lvlPassTime = (int)LevelPlayTime;
		int num2 = 0;
		num2 = ((CurLvlData.CurrentLoopCount <= 0) ? (CurLvlData.CurrentLevelData._reward + LateGameConst.GSMaxComboCount * LateGameConst.GSPerComboIncrease + CurLvlData.CurrentLevelData._timeGoal * LateGameConst.GSPerSecond) : (CurLvlData.CurrentLevelData._reward * CurLvlData.CurrentLoopCount + LateGameConst.GSMaxComboCount * LateGameConst.GSPerComboIncrease + CurLvlData.CurrentLevelData._timeGoal * LateGameConst.GSPerSecond * CurLvlData.CurrentLoopCount));
		float num3 = (float)totalScore / (float)num2 * 100f;
		if (num3 > (float)LateGameConst.GS_SSS_STANDARD)
		{
			rank = LateGameConst.GS_RANK_1;
		}
		else if (num3 > (float)LateGameConst.GS_SS_STANDARD)
		{
			rank = LateGameConst.GS_RANK_2;
		}
		else if (num3 > (float)LateGameConst.GS_S_STANDARD)
		{
			rank = LateGameConst.GS_RANK_3;
		}
		else if (num3 > (float)LateGameConst.GS_A_STANDARD)
		{
			rank = LateGameConst.GS_RANK_4;
		}
		else if (num3 > (float)LateGameConst.GS_B_STANDARD)
		{
			rank = LateGameConst.GS_RANK_5;
		}
		else
		{
			rank = LateGameConst.GS_RANK_6;
		}
		if (ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole("Time Score = " + timeScore, EW_OUTPUT_TYPE.SCORE);
			ConsoleManager.Instance.OutputToConsole("Combat score = " + combatScore, EW_OUTPUT_TYPE.SCORE);
			ConsoleManager.Instance.OutputToConsole("Level score = " + lvlScore, EW_OUTPUT_TYPE.SCORE);
			ConsoleManager.Instance.OutputToConsole("Combo score = " + comboScore, EW_OUTPUT_TYPE.SCORE);
			ConsoleManager.Instance.OutputToConsole("Total score = " + totalScore, EW_OUTPUT_TYPE.SCORE);
			ConsoleManager.Instance.OutputToConsole("rank = " + rank.ToString(), EW_OUTPUT_TYPE.SCORE);
			ConsoleManager.Instance.OutputToConsole("level pass time = " + lvlPassTime, EW_OUTPUT_TYPE.SCORE);
		}
	}

	public void cheatAddItemToInventory(string itemId, string[] paramType, float[] paramValue)
	{
		ItemData itemData = ItemDatabase[itemId];
		if (itemData != null)
		{
			EquipAttList equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
			for (int i = 0; i < 3; i++)
			{
				equipAttList.AddParam(paramType[i], paramValue[i], true);
			}
			PlayerProfile.PlayerInventory.AddItem(itemData, null, equipAttList);
		}
	}

	public void OnDestroy()
	{
		SaveImmediately();
		_instance = null;
		PlayGameServices.onCloudLoadSuccessHandler -= onCloudLoadSuccess;
		PlayGameServices.onCloudLoadNoDataHandler -= onCloudLoadNoData;
		PlayGameServices.onCloudLoadNetworkErrorHandler -= onCloudLoadNetworkError;
		PlayGameServices.onCloudLoadNetworkErrorNoDataHandler -= onCloudLoadNetworkErrorNoData;
	}

	private void onCloudLoadNetworkErrorNoData(object sender, EventArgs args)
	{
	}

	private void onCloudLoadSuccess(object sender, EventArgs args)
	{
		Debug.Log("onCloudLoadSuccess success");
		PluginICloud._isQueryCompleted = true;
	}

	private void onCloudLoadNoData(object sender, EventArgs args)
	{
		Debug.Log("onCloudLoadNoData");
		PluginICloud._isQueryCompleted = true;
	}

	private void onCloudLoadNetworkError(object sender, EventArgs args)
	{
		Debug.Log("onCloudLoadNetworkError");
	}

	public void CheatUnlockAllLevel()
	{
		LevelData[] dataTable = _levelDataBase._dataTable;
		foreach (LevelData levelData in dataTable)
		{
			_playerProfile.UnlockLevel(levelData._levelId, 1);
		}
		TowerData[] dataTable2 = _towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable2)
		{
			_playerProfile.UnlockTower(towerData._towerId);
		}
	}

	public EndlessData GetEndLessLevelData(string levelId)
	{
		EndlessData result = null;
		EndlessData[] dataTable = _endlessDataTable._dataTable;
		EndlessData[] array = dataTable;
		foreach (EndlessData endlessData in array)
		{
			if (endlessData._levelId.ToUpper() == levelId.ToUpper())
			{
				result = endlessData;
				break;
			}
		}
		return result;
	}

	public void CheatCrash()
	{
		_itemDatabase = null;
		_levelManager = null;
		_playerProfile = null;
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	private void onNotificationAlert(string info)
	{
		Debug.Log("Unity: customCallback: " + info);
		switch (Convert.ToInt32(info))
		{
		case -1:
			Debug.Log("Positive!");
			ANotificationManager.SetEnabled(true);
			PlayerPrefs.SetString("AndroidNotifications", "true");
			PlayerPrefs.Save();
			AStats.Flurry.LogEvent("NOTIFICATIONS_TOGGLED", "true");
			break;
		case -2:
			Debug.Log("Negative!");
			ANotificationManager.SetEnabled(false);
			PlayerPrefs.SetString("AndroidNotifications", "false");
			PlayerPrefs.Save();
			AStats.Flurry.LogEvent("NOTIFICATIONS_TOGGLED", "false");
			break;
		case -3:
			Debug.Log("Neutral!");
			break;
		}
	}

	public void Awake()
	{
		if (EW2Shipped.DebugBuild)
		{
			NullPointer.Init();
		}
		AJavaTools.Init();
		AJavaTools.Util.VerifySignature();
		AStats.MobileAppTracking.Init();
		AAds.Init();
		AAds.Tapjoy.Init(base.gameObject.name);
		AAds.Tapjoy.SetPadding(0, 0, Screen.width / 10, 0);
		AAds.PlayHaven.Init(base.gameObject.name);
		AAds.ChartBoost.Init();
		VideoAds.Init();
		VideoAds.VideoAdsAwarded += HandleVideoAdsAward;
		PGSNetworkManager.Instance.Init();
		PlayGameServices.onCloudLoadSuccessHandler += onCloudLoadSuccess;
		PlayGameServices.onCloudLoadNoDataHandler += onCloudLoadNoData;
		PlayGameServices.onCloudLoadNetworkErrorHandler += onCloudLoadNetworkError;
		PlayGameServices.onCloudLoadNetworkErrorNoDataHandler += onCloudLoadNetworkErrorNoData;
		Facebook.Init();
		AAds.Custom.Init("vipViewBenefits", base.gameObject.name, "vipvb", string.Empty);
		AAds.Custom.Init("vipFreeGluCredits", base.gameObject.name, "vipfreeglucredits", string.Empty);
		AAds.Custom.Init("goVip", base.gameObject.name, "govipoff", "govipon");
		bool flag = false;
		if (!AJavaTools.Util.IsFirstLaunch())
		{
			flag = PlayerPrefs.GetString("AndroidNotifications") == "true";
		}
		else if (PlayerPrefs.GetString("AndroidNotifications", "true") == "true")
		{
			flag = true;
		}
		ANotificationManager.Init(string.Empty);
		ANotificationManager.SetEnabled(flag);
		base.gameObject.AddComponent<GWalletHelper>();
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Init();
			AAds.Amazon.SetPadding(0, 0, Screen.width / 10, 0);
		}
		Glu.EngineCompat.EW2FramePacing.Apply(); // CD-033 (user decision): 60 fps with VSync where the display allows; shipped: targetFrameRate = 30
		_playerWithDual = true;
		_instance = this;
		PlayerPrefs.SetString("_versionUrl", LateGameConst._versionUrl);
		PlayerPrefs.SetInt("_useVersionUrl", LateGameConst._useVersionUrl ? 1 : 0);
		PlayerPrefs.SetString("_bundleS3Url", LateGameConst._bundleS3Url);
		PlayerPrefs.SetString("_bundleCDNUrl", LateGameConst._bundleCDNUrl);
		PlayerPrefs.SetInt("_useS3WhenCdnFail", LateGameConst._useS3WhenCdnFail ? 1 : 0);
		PlayerPrefs.Save();
		_itemDatabase = new ItemDatabase(_itemDataList);
		_enemyDataManager = new EnemyDataManager(_enemyDataList);
		_enemyDataManager2 = new EnemyDataManager(_enemyDataList2);
		_levelManager = new LevelManager(_levelDataBase);
		_mapManager = new MapManager(_mapDataBaseList);
		_playerProfile = new PlayerProfile(_equipmentPrefabs, _levelTable);
		_currentLvlData = new CurrentLvlData();
		_equipmentUpdateCostDataBase = new EquipmentUpdateCostDataBase(_equipmentUpdateCostDataList);
		_armorEquipmentUpdateCostDataBase = new EquipmentUpdateCostDataBase(_armorEquipmentUpdateCostDataList);
		Load();
		// PORT (CD-085, DEVIATED, the user 2026-12-18 "Fix it as deviation"): the shipped "Refund for crash" (CrashHc) ran here, before
		// GWalletHelper.Init (Start), threw "GWalletHelper is not initialized", and the engine disabled GameManager (4.2.1 as Unity 6,
		// Inventory/probes/awake_throw): every later launch stayed on the loading screen. Moved to Start, right after GWalletHelper.Init.
		string machineName = DeviceNameChecker.GetMachineName();
		int deviceLevelFromSetting = DeviceNameChecker.GetDeviceLevelFromSetting(_lodSettings);
		if (SystemInfo.processorCount > 2)
		{
			Shader.globalMaximumLOD = 550;
			QualitySettings.antiAliasing = 2;
			_lodLevel = 4;
		}
		else if (SystemInfo.processorCount == 2)
		{
			Shader.globalMaximumLOD = 450;
			QualitySettings.antiAliasing = 2;
			_lodLevel = 3;
		}
		else
		{
			Debug.Log("SystemInfo.graphicsDeviceName: " + SystemInfo.graphicsDeviceName);
			switch (SystemInfo.graphicsDeviceName)
			{
			case "PowerVR SGX 543":
			case "Mali-400 MP":
			case "Adreno 205":
			case "Adreno (TM) 220":
			case "Adreno 220":
			case "ULP GeForce":
			case "NVIDIA Tegra":
			case "NVIDIA Tegra 3":
				Shader.globalMaximumLOD = 250;
				QualitySettings.antiAliasing = 0;
				_lodLevel = 2;
				break;
			default:
				Shader.globalMaximumLOD = 250;
				QualitySettings.antiAliasing = 0;
				_lodLevel = 0;
				break;
			}
		}
		Debug.Log("QualitySettings.antiAliasing: " + QualitySettings.antiAliasing);
		Debug.Log("Shader.globalMaximumLOD: " + Shader.globalMaximumLOD);
		Debug.Log("_lodLevel: " + _lodLevel);
		deviceLevelFromSetting = _lodLevel;
		if (EW2Shipped.DebugBuild)
		{
			Debug.Log("Device:" + machineName + "   Level:" + deviceLevelFromSetting);
		}
		if (Screen.width > 1000 || machineName.Contains("standalone"))
		{
			Debug.Log("isHighResolution is set to true for core = " + SystemInfo.processorCount);
			_deviceInfo.isHighResolution = true;
		}
		else
		{
			Debug.Log("isHighResolution is set to false for core = " + SystemInfo.processorCount);
			_deviceInfo.isHighResolution = false;
		}
		_deviceInfo.shadowLevel = 0;
		_deviceInfo.DeviceLevel = deviceLevelFromSetting;
		Debug.Log("_deviceInfo.shadowLevel: " + _deviceInfo.shadowLevel);
		BladeSlide.isEffectOn = deviceLevelFromSetting >= LateGameConst.BladeSlideEnableLevel;
		if ("google" == AJavaTools.Properties.GetBuildType())
		{
		}
		AAds.Tapjoy.GetPoints();
		AAds.Tapjoy.ClearPoints();
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		if (Social.Active != null && !Social.localUser.authenticated)
#pragma warning restore 0618
		{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			Social.localUser.Authenticate(delegate(bool success)
#pragma warning restore 0618
			{
				if (success)
				{
					Debug.Log("SocialPlatform Authentication successful");
				}
				else
				{
					Debug.Log("SocialPlatform Authentication failed");
				}
			});
		}
		forceDoubleCoin = false;
		InitCoinBuff();
		StartCoroutine(UpdateCoinBuff());
	}

	public EnemyDataManager GetEnemyDataManager(int playerCount)
	{
		switch (playerCount)
		{
		case 1:
			return _enemyDataManager;
		case 2:
			return _enemyDataManager2;
		default:
			return _enemyDataManager;
		}
	}

	public int GetPlayerCount()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				return PGSNetworkManager.Instance.PlayerCountStartLevel;
			}
			return 1;
		}
		if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			return NetworkManager.Instance.PlayerCountStartLevel;
		}
		return 1;
	}

	public bool IsEnemyNeedCache(ref Enemy enemy)
	{
		if (CurrlevelCacheEnemyData != null)
		{
			if (CurrlevelCacheEnemyData._cacheAll)
			{
				enemy.IsNeedCache = true;
			}
			else
			{
				for (int i = 0; i < CurrlevelCacheEnemyData._cacheEnemyPrefabNameGroup.Length; i++)
				{
					if (CurrlevelCacheEnemyData._cacheEnemyPrefabNameGroup[i].Equals(enemy.PrefabName))
					{
						enemy.IsNeedCache = true;
					}
				}
			}
		}
		return enemy.IsNeedCache;
	}

	public GameObject SpawnEnemy(string _id, Vector3 pos, Quaternion rotation)
	{
		Enemy enemyWithId = EnemyManager.GetEnemyWithId(_id);
		EnemyDataManager enemyDataManager = GetEnemyDataManager(GetPlayerCount());
		EnemyData enemyData = enemyDataManager[_id];
		if (enemyData == null)
		{
			Logger.logError(LOG_TYPE.GameManager, "SpawnEnemy:" + _id);
			return null;
		}
		GameObject gameObject = GameObjectPool.Instance.Acquire(enemyWithId.Prefab, pos, rotation, enemyWithId._isNeedCache);
		IObjectEW component = gameObject.GetComponent<IObjectEW>();
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode && component.IsNetworkSyncEnabled)
			{
				Logger.log(LOG_TYPE.Normal, "SpawnEnemy for COMP = " + component.gameObject.GetComponent<ActionController>().GetType().FullName);
				component.SendRPC(component.name, component.gameObject.GetComponent<ActionController>().GetType().FullName, "OnRPCBind", RPCMode.All, _id, component.Networkcontroller.guid);
			}
			else
			{
				StartCoroutine(OnBind(gameObject, _id));
			}
			return gameObject;
		}
		if (NetworkManager.Instance.IsMultiplayerEnabled && component.IsNetworkSyncEnabled)
		{
			component.SendRPC("OnRPCBind", RPCMode.All, _id);
		}
		else
		{
			StartCoroutine(OnBind(gameObject, _id));
		}
		return gameObject;
	}

	public IEnumerator OnBind(GameObject go, string _id)
	{
		Logger.log(LOG_TYPE.Normal, "SpawnEnemy:" + _id);
		EnemyDataManager enemyDataManager = GetEnemyDataManager(GetPlayerCount());
		EnemyData data = enemyDataManager[_id];
		if (data == null)
		{
			Logger.logError(LOG_TYPE.GameManager, "SpawnEnemy:" + _id);
			yield break;
		}
		AttributeList list = ScriptableObject.CreateInstance<AttributeList>();
		list.name = _id + "_AttributeList";
		list.setData(data);
		ActionController controller = go.GetComponent<ActionController>();
		yield return null;
		bool isElite = false;
		if (data._type.Contains("elite"))
		{
			isElite = true;
		}
		bool isUseNormalTex = false;
		if (data._type.Contains("_N"))
		{
			isUseNormalTex = true;
		}
		controller.IsElite = isElite;
		controller.IsUseNormalTex = isUseNormalTex;
		controller.Spawn(list, _id);
		if (!_id.Contains("Boss_d4_dragon"))
		{
			GameObject arrowPrefab = ArrowManager.Instance.ArrowUp;
			GameObject arrowObj = GameObjectPool.Instance.AcquireLocal(arrowPrefab, Vector3.zero, Quaternion.identity);
			Arrow arrow = arrowObj.GetComponent<Arrow>();
			arrow.PlayerTransform = CombatController.Instance.Player.transform;
			controller.SetArrow(arrow);
		}
		int bloorBarId = (isElite ? 1 : 0);
		if (CombatController.Instance.IsDragonLevel())
		{
			if (_id.Contains("Boss_d4_dragon"))
			{
				bloorBarId = 3;
			}
			else if (_id.Contains("Dragon_crystal"))
			{
				bloorBarId = 2;
			}
		}
		GameObject bloorBarPrefab = BloodBarManager.Instance.GetBloodBar(bloorBarId);
		GameObject bloorBarObj = GameObjectPool.Instance.AcquireLocal(bloorBarPrefab, Vector3.zero, Quaternion.identity);
		EZBloodBar bloorBar = bloorBarObj.GetComponent<EZBloodBar>();
		controller.SetBloodBar(bloorBar);
		if (bloorBar._dragonBloodBar)
		{
			bloorBar.SetHudParent(CombatController.Instance._hud._dragonBloodBar);
		}
		if (isElite && !_id.Contains("Boss_d4_dragon"))
		{
			GameObject monsterNameObj = GameObjectPool.Instance.AcquireLocal(MonsterNameManager.Instance.GetNamePrefab(), Vector3.zero, Quaternion.identity);
			MonsterName monsterName = monsterNameObj.GetComponent<MonsterName>();
			monsterName.SetName(LanguageTextManager.GetString(data._name));
			controller.SetMonsterName(monsterName);
		}
	}

	public GameObject InstanceObjectLocal(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		return UnityEngine.Object.Instantiate(prefab, position, rotation) as GameObject;
	}

	public GameObject InstanceObject(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, position, rotation) as GameObject;
		IObjectEW component = gameObject.GetComponent<IObjectEW>();
		if (SelectedGameMode == GameMode.Multiplay && (bool)component && (component.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER || component.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY))
		{
			NetworkManager.Instance.BindNetworkComponent(gameObject, prefab.name, position, rotation);
		}
		return gameObject;
	}

	public void DestoryObject(GameObject obj, float timer)
	{
		EW2U4Destroy.Destroy(obj, timer); // CD-031: Unity 4.2.1 timed-destroy frame
	}

	public void DestoryObject(GameObject obj)
	{
		DestoryObject(obj, 0f);
	}

	private void SignIn(string info)
	{
		Logger.log(LOG_TYPE.Normal, "SignIn info " + info);
		switch (Convert.ToInt32(info))
		{
		case -1:
			PlayGameServices.SignIn();
			break;
		case -2:
			userChooseToSkip = true;
			break;
		}
	}

	private void Restart(string info)
	{
		Logger.log(LOG_TYPE.Normal, "Restart info " + info);
		loadingFromCloudDone = true;
	}

	public void LoadICloudResult(ICloudResultState rr, int surplusSeconds)
	{
		switch (rr)
		{
		case ICloudResultState.SUCCESS:
			AJavaTools.UI.ShowAlert(base.name, "Restart", LanguageTextManager.GetString("IDS_ATTENSION"), LanguageTextManager.GetString("IDS_ICLOUD_SAVE_FILE_SUCCESSFULLY_LOADED_ANDROID") + "\n\n" + LanguageTextManager.GetString("IDS_GAME_RESTARTED"), LanguageTextManager.GetString("IDS_BUTTON_OK"), string.Empty, string.Empty);
			break;
		case ICloudResultState.FAILED:
		case ICloudResultState.COOLDOWNING:
			cloudLoadError = true;
			loadingFromCloudDone = true;
			break;
		}
	}

	public IEnumerator Start()
	{
		yield return null;
		GWalletHelper.Init(base.gameObject);
		int num = PlayerPrefs.GetInt("CrashHc", 0); // PORT (CD-085): the shipped refund, moved here from Awake, unchanged
		if (num > 0)
		{
			GWalletHelper.AddCurrency(num, "CREDIT_IN_GAME_AWARD", "Refund for crash");
			PlayerPrefs.SetInt("CrashHc", 0);
			PlayerPrefs.Save();
		}
		if (AJavaTools.Util.IsFirstLaunch() && Application.internetReachability != NetworkReachability.NotReachable && PlayGameServices.IsPlayServicesSupportedOnDevice() && !PlayGameServices.IsSignedIn)
		{
			if (!hasPromptUserToSignIn)
			{
				hasPromptUserToSignIn = true;
				AJavaTools.UI.ShowAlert(base.name, "SignIn", LanguageTextManager.GetString("IDS_G_SI_REQUIRED"), LanguageTextManager.GetString("IDS_SI_GOOGLE_CLOUD"), LanguageTextManager.GetString("IDS_SIGN_IN"), LanguageTextManager.GetString("IDS_SKIP"), string.Empty);
			}
			while (!PlayGameServices.IsSignedIn && !userChooseToSkip && !PGSNetworkManager.Instance.SiginToPGSFailed)
			{
				GL.Clear(true, true, new Color(0f, 0f, 0f, 1f));
				yield return null;
			}
			if (PlayGameServices.IsSignedIn)
			{
				Logger.log(LOG_TYPE.Normal, "Loading from cloud!!!");
				StartCoroutine(Instance.LoadFromICloud(10f, LoadICloudResult));
				while (!loadingFromCloudDone)
				{
					GL.Clear(true, true, new Color(0f, 0f, 0f, 1f));
					yield return null;
				}
				if (!cloudLoadError)
				{
					GL.Clear(true, true, new Color(0f, 0f, 0f, 1f));
					AJavaTools.Util.RelaunchGame();
					yield break;
				}
			}
		}
		if (AJavaTools.Util.GetRunCountThisVersion() == 1 && PlayerPrefs.GetInt("AndroidShowNotifications", 0) == 0)
		{
			AJavaTools.UI.ShowAlert(base.gameObject.name, "onNotificationAlert", LanguageTextManager.GetString("IDS_NOTIFICATIONS"), LanguageTextManager.GetString("IDS_NOTIFICATION_TEXT"), LanguageTextManager.GetString("IDS_BUTTON_OK"), LanguageTextManager.GetString("IDS_BUTTON_NO"), string.Empty);
			PlayerPrefs.SetInt("AndroidShowNotifications", 1);
			PlayerPrefs.Save();
		}
		FlurryManager.Instance.SendEvent_enterpointScene_loaded();
		_isFirstLoading = true;
		SelectedTowerId = "tower_01";
		SelectedStageId = "tower_01_level_01_normal";
		if (TutorialManager.Instance.IsTutorialLevelFinish)
		{
			TutorialManager.Instance.IsTutorialLevel = false;
			if (!TutorialManager.Instance.IsTutorialUIFInish)
			{
				TutorialManager.Instance.IsTutorialUI = true;
				Instance.GoToInventory = true;
			}
			Instance.GotoState(State.HOME);
			FlurryManager.Instance.SendEvent_mainmenu();
			Instance.NeedShowPlayHaven = true;
		}
		else
		{
			Instance.NeedShowPlayHaven = false;
			Instance.IsSinglePlayer = true;
			if ((bool)NetworkManager.Instance)
			{
				NetworkManager.Instance._isServer = false;
			}
			TutorialManager.Instance.IsTutorialLevel = true;
			SelectedStageId = LevelManager.GetTutorialLevel();
			Instance.GotoState(State.COMBAT);
		}
		if (PlayerProfile._currentHardCurrency > 0)
		{
			GWalletHelper.LocalHardCurrency = PlayerProfile._currentHardCurrency;
			PlayerProfile._currentHardCurrency = 0;
		}
	}

	public void EW2_OnLevelWasLoaded(int level) // CD-035: sent by EW2U4LevelLoaded in Unity 4.2.1 order
	{
		if (!_sceneManager.IsLoadingScene())
		{
			OnEnterState(_currentState);
		}
	}

	private void LateUpdate()
	{
		if (_changeState)
		{
			_changeState = false;
			_previousState = _currentState;
			_currentState = _nextState;
			OnStateChanged(_currentState);
		}
		if (_savePending)
		{
			_savePending = false;
			SaveImmediately();
		}
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			string buildType = AJavaTools.Properties.GetBuildType();
			if (buildType == "google")
			{
			}
			AAds.Tapjoy.GetPoints();
			AAds.Tapjoy.ClearPoints();
		}
		if (pause)
		{
			SaveImmediately();
		}
		else if (_currentState != State.INTRO && TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish && !IAPManager.Instance._isPurchaseTransactionning && !PGSNetworkManager.Instance.IsMultiplayerMode && !PGSNetworkManager.Instance.IsPVPEnabled)
		{
			PluginManager.Instance.ShowPlayHaven_LaunchGame();
			CheckTapjoyPoint();
		}
	}

	public void GotoState(State state)
	{
		if (_currentState != state)
		{
			_nextState = state;
			_changeState = true;
			if (state == State.COMBAT)
			{
				setGetArenaRewardFlag();
				Save();
				if (IntentionManager.Instance != null)
				{
					IntentionManager.Instance.onEnterCombat();
				}
			}
		}
		if (state == State.INTRO && PluginManager.Instance != null)
		{
			PluginManager.Instance.ShowAd(false);
		}
	}

	private void setGetArenaRewardFlag()
	{
		int index = BossRushManager.Instance.getIndex(_selectedStageId);
		if (index >= 0)
		{
			_canSelfGetArenaReward = BossRushManager.Instance.getRemainTimes(index) > 0;
			if (IntentionManager.Instance != null)
			{
				IntentionManager.Instance.IsArena = true;
			}
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
			_isArenaPromotion = promotionData.isInTime();
		}
		else
		{
			if (IntentionManager.Instance != null)
			{
				IntentionManager.Instance.IsArena = false;
			}
			_canSelfGetArenaReward = false;
		}
	}

	public void GotoState(State state, bool force)
	{
		_nextState = state;
		_changeState = true;
		if (state == State.INTRO && PluginManager.Instance != null)
		{
			PluginManager.Instance.ShowAd(false);
		}
	}

	public void ClearResource()
	{
		Instance.PlayerProfile.ClearAction();
		if (MaterialManager.Instance != null)
		{
			MaterialManager.Instance.Clear();
		}
		Instance.ClearEnemyList();
		Instance.ClearItemList();
		Instance.ClearSoundClip();
		Instance.ClearStoreDataList();
	}

	private void OnStateChanged(State state)
	{
		switch (state)
		{
		case State.INTRO:
			break;
		case State.COMBAT:
			if (SelectedStageId != null)
			{
				ClearResource();
				_combatConfig._level = LevelManager[SelectedStageId];
				int num = _combatConfig._level._mapGroup.Length;
				_combatConfig._map = new MapData[num];
				for (int i = 0; i < num; i++)
				{
					_combatConfig._map[i] = MapManager[_combatConfig._level._mapGroup[i]];
				}
				addScenes = new string[1];
				addScenes[0] = "combatScene";
				string sceneId = _combatConfig._map[0]._sceneId;
				if (_isFirstLoading)
				{
					_isFirstLoading = false;
					_sceneManager.GotoScene(SceneManager.LoadingIndication.FULL_LOAD, SceneManager.LoadingMode.UNLOAD_CURRENT, sceneId, addScenes);
				}
				else
				{
					_sceneManager.GotoScene(SceneManager.LoadingIndication.QUICK_LOAD, SceneManager.LoadingMode.UNLOAD_CURRENT, sceneId, addScenes);
				}
			}
			break;
		case State.HOME:
			ClearResource();
			if (_isFirstLoading)
			{
				_isFirstLoading = false;
				_sceneManager.GotoScene(SceneManager.LoadingIndication.FULL_LOAD, SceneManager.LoadingMode.UNLOAD_CURRENT, "WorldMap_first_playable");
			}
			else
			{
				_sceneManager.GotoScene(SceneManager.LoadingIndication.MENU_LOAD, SceneManager.LoadingMode.UNLOAD_CURRENT, "WorldMap_first_playable");
			}
			break;
		}
	}

	private void OnEnterState(State state)
	{
		switch (state)
		{
		case State.HOME:
			SoundManager.Instance.PlayBGM("map_full.mp3", 0.5f);
			break;
		case State.COMBAT:
			TutorialManager.Instance.IsTutorialUI = false;
			break;
		}
		if (EventOnEnterState != null)
		{
			EventOnEnterState(state);
		}
	}

	private void BackToPreviousState()
	{
		GotoState(_previousState);
	}

	public void SetEquipmentDataInValidFlg(EW_EQUIP_TYPE iValue)
	{
		_equipmentDataInValidFlg |= 1 << (int)iValue;
	}

	public bool HasEquipmentDataInValidFlg(EW_EQUIP_TYPE iValue)
	{
		return (_equipmentDataInValidFlg & (1 << (int)iValue)) != 0;
	}

	public void ClearEquipmentDataInValidFlg(EW_EQUIP_TYPE iValue)
	{
		_equipmentDataInValidFlg &= ~(1 << (int)iValue);
	}

	public bool checkIsHCWillFull(int increase_value)
	{
		if (Instance.PlayerProfile.CurrentHardCurrency + increase_value > Instance.LateGameConst.HcLimited)
		{
			string message = LanguageTextManager.GetString("IDS_HC_FULL");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, StoreUIController.Instance, "ClosePopup");
			return true;
		}
		return false;
	}

	[ContextMenu("New Game")]
	public void NewGame()
	{
		SaveDocument.Delete(SaveFilePath);
		SaveDocument document = _initialGameSave.Document;
		Load(document.Root, document);
		_firstInstallVersion = GetUserInfo.GetCurrentVersionString();
	}

	public void Save()
	{
		_savePending = true;
	}

	[ContextMenu("Save Game")]
	public bool SaveImmediately()
	{
		if (_playerProfile == null)
		{
			return false;
		}
		if (_dontSave)
		{
			return false;
		}
		SaveDocument saveDocument = new SaveDocument();
		saveDocument.Version = 0;
		Save(saveDocument.Root, saveDocument);
		if (saveDocument.Save(SaveFilePath))
		{
			if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole("save success", EW_OUTPUT_TYPE.SAVE);
			}
			bool flag = Instance.SaveToICloud();
			if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole("SaveImmediately : result = " + flag, EW_OUTPUT_TYPE.SAVE);
			}
			return true;
		}
		if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole("save fail", EW_OUTPUT_TYPE.SAVE);
		}
		return false;
	}

	public bool SaveToICloud()
	{
		if (!CheckNetworkReady())
		{
			return false;
		}
		if (_dontSave)
		{
			return false;
		}
		SaveDocument saveDocument = new SaveDocument();
		saveDocument.Version = 0;
		Save(saveDocument.Root, saveDocument);
		if (saveDocument.Save(SaveFilePath))
		{
			PlayGameServices.SaveToCloud(saveDocument.ToRawBytes());
			if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole("icloud save success", EW_OUTPUT_TYPE.SAVE);
			}
			return true;
		}
		if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole("icoud save fail", EW_OUTPUT_TYPE.SAVE);
		}
		return false;
	}

	[ContextMenu("Load Save Game")]
	public bool Load()
	{
		SaveDocument saveDocument = SaveDocument.Load(SaveFilePath);
		if (saveDocument != null)
		{
			Load(saveDocument.Root, saveDocument);
			return true;
		}
		NewGame();
		return false;
	}

	public IEnumerator LoadFromICloud(float timeout, ICloudResult icr)
	{
		if (!CheckNetworkReady())
		{
			GL.Clear(true, true, new Color(0f, 0f, 0f, 1f));
			yield break;
		}
		PlayGameServices.LoadFromCloud();
		float timer = timeout;
		while (timer >= 0f && !PluginManager.Instance.IsLastCloudProcessComplete)
		{
			timer = ((!PGSNetworkManager.Instance.IsResolvingCloudDataConflict) ? (timer - Time.deltaTime) : timeout);
			GL.Clear(true, true, new Color(0f, 0f, 0f, 1f));
			yield return null;
		}
		if (!PluginManager.Instance.IsLastCloudProcessComplete)
		{
			Debug.Log("Cloud load did not work");
		}
		byte[] buffer;
		if (!PluginManager.Instance.IsLastCloudProcessComplete)
		{
			Debug.Log("Cloud load did not work");
			buffer = null;
		}
		else
		{
			buffer = PlayGameServices.GetcloudSave();
		}
		if (buffer != null)
		{
			SaveDocument doc = SaveDocument.FromRawBytes(buffer);
			Load(doc.Root, doc);
			if (PlayerSimple.Instance != null)
			{
				PlayerSimple.Instance.UpdateEquips();
			}
			if (null != InventoryController.Instance)
			{
				InventoryController.Instance.ReFreshList();
			}
			Debug.Log("success to open cloud file");
			if (icr != null)
			{
				icr(ICloudResultState.SUCCESS, 0);
			}
		}
		else
		{
			if (icr != null)
			{
				icr(ICloudResultState.FAILED, 0);
			}
			Debug.Log("fail to open cloud file");
		}
	}

	protected void Save(SaveObject saveObject, SaveDocument document)
	{
		saveObject["firstInstallVersion"] = _firstInstallVersion;
		AddCurrentVersion();
		SaveList(saveObject, _versions, "Versions");
		SaveObject saveObject2 = new SaveObject();
		_playerProfile.Save(saveObject2, document);
		saveObject["PlayerProfile"] = saveObject2;
		SaveObject saveObject3 = new SaveObject();
		TutorialManager.Save(saveObject3, document);
		saveObject["Tutorial"] = saveObject3;
	}

	protected void Load(SaveObject saveObject, SaveDocument document)
	{
		if (saveObject["firstInstallVersion"] != null)
		{
			_firstInstallVersion = (string)saveObject["firstInstallVersion"];
		}
		_versions.Clear();
		LoadList(saveObject, _versions, "Versions");
		_playerProfile.Load(saveObject["PlayerProfile"] as SaveObject, document);
		TutorialManager.Load(saveObject["Tutorial"] as SaveObject, document);
	}

	public int GetElementHcPrice(int level)
	{
		int result = 0;
		foreach (StoreData storeData in StoreUIController.Instance.StoreDataList)
		{
			if (!(storeData.Id == "element_" + level))
			{
				continue;
			}
			bool flag = false;
			if (storeData._saleOff >= 1E-05f && storeData._saleStartTime != "0" && storeData._saleEndTime != "0")
			{
				DateTime utcNow = DateTime.UtcNow;
				if (utcNow.CompareTo(TimeUtils.ConvertFromStringWithSplit(storeData._saleStartTime, ",")) >= 0 && utcNow.CompareTo(TimeUtils.ConvertFromStringWithSplit(storeData._saleEndTime, ",")) <= 0)
				{
					flag = true;
				}
			}
			result = ((!flag) ? storeData.BuyCost._hardCurrency : storeData._saleOffBuyCost._hardCurrency);
		}
		return result;
	}

	public ItemData GetElementData(int level)
	{
		ItemData result = null;
		foreach (ItemData item in ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType == ItemData.ItemType.Element && item._level == level)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public ItemData GetDragonElementData()
	{
		ItemData result = null;
		foreach (ItemData item in ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType == ItemData.ItemType.Element && item._nameId == "element_dragon")
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public bool GetCurrentEndlessInfo(float[] hitParams)
	{
		if (CurLvlData.CurrentLoopCount > 0)
		{
			hitParams[0] *= 1f + CurLvlData.CurrentEndlessData._hp * (float)CurLvlData.CurrentLoopCount;
			hitParams[6] *= 1f + CurLvlData.CurrentEndlessData._attack * (float)CurLvlData.CurrentLoopCount;
			hitParams[5] *= 1f + CurLvlData.CurrentEndlessData._defence * (float)CurLvlData.CurrentLoopCount;
			hitParams[8] *= 1f + CurLvlData.CurrentEndlessData._fireAttack * (float)CurLvlData.CurrentLoopCount;
			hitParams[7] *= 1f + CurLvlData.CurrentEndlessData._fireResist * (float)CurLvlData.CurrentLoopCount;
			hitParams[10] *= 1f + CurLvlData.CurrentEndlessData._posionAttack * (float)CurLvlData.CurrentLoopCount;
			hitParams[9] *= 1f + CurLvlData.CurrentEndlessData._posionResist * (float)CurLvlData.CurrentLoopCount;
			hitParams[14] *= 1f + CurLvlData.CurrentEndlessData._iceAttack * (float)CurLvlData.CurrentLoopCount;
			hitParams[13] *= 1f + CurLvlData.CurrentEndlessData._iceResist * (float)CurLvlData.CurrentLoopCount;
			hitParams[12] *= 1f + CurLvlData.CurrentEndlessData._thunderAttack * (float)CurLvlData.CurrentLoopCount;
			hitParams[11] *= 1f + CurLvlData.CurrentEndlessData._thunderResist * (float)CurLvlData.CurrentLoopCount;
			hitParams[33] *= 1f + CurLvlData.CurrentEndlessData._exp * (float)CurLvlData.CurrentLoopCount;
			hitParams[32] *= 1f + CurLvlData.CurrentEndlessData._thresholdMax * (float)CurLvlData.CurrentLoopCount;
		}
		return true;
	}

	public bool ResolveLevelData(string level_id, out LevelData level_data)
	{
		level_data = Instance.LevelManager[level_id];
		if (level_data == null)
		{
			return false;
		}
		return true;
	}

	public bool ResolveLevelInfo(string level_id, out string strTowerName, out string strLevelName, out string strDifficulty)
	{
		LevelData levelData = Instance.LevelManager[level_id];
		if (levelData == null)
		{
			strTowerName = null;
			strLevelName = null;
			strDifficulty = null;
			return false;
		}
		strTowerName = LanguageTextManager.GetString(levelData._towerName);
		strLevelName = LanguageTextManager.GetString(levelData._name);
		strDifficulty = levelData._difficulty + " Mode";
		return true;
	}

	public string GetTowerName(string towerId)
	{
		string result = string.Empty;
		TowerData[] dataTable = _towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._towerId.Equals(towerId))
			{
				result = LanguageTextManager.GetString(towerData._towerName);
				break;
			}
		}
		return result;
	}

	public string GetLevelName(string levelId)
	{
		return LanguageTextManager.GetString(LevelManager[levelId]._name);
	}

	public TowerData GetTowerData(string towerId)
	{
		TowerData[] dataTable = _towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._towerId.Equals(towerId))
			{
				return towerData;
			}
		}
		return null;
	}

	public string GetNextTowerId(string curTowerId)
	{
		int towerIndex = GetTowerIndex(curTowerId);
		int index = towerIndex + 1;
		return GetTowerId(index);
	}

	public int GetTowerIndex(string towerId)
	{
		TowerData[] dataTable = _towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._towerId.Equals(towerId))
			{
				return towerData._index;
			}
		}
		return 0;
	}

	public string GetTowerId(int index)
	{
		string result = string.Empty;
		TowerData[] dataTable = _towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._index == index && !towerData._isDungeon)
			{
				result = towerData._towerId;
			}
		}
		return result;
	}

	[ContextMenu("CheckTapjoyPoint")]
	public void CheckTapjoyPoint()
	{
		if (_currentState != State.COMBAT)
		{
		}
	}

	public void InitCoinBuff()
	{
		_coinBuffStartTime = TimeUtils.ConvertFromStringWithSplit(LateGameConst.coinBuffStartTime, ",");
		_coinBuffEndTime = TimeUtils.ConvertFromStringWithSplit(LateGameConst.coinBuffEndTime, ",");
	}

	public void CheckCoinBuff()
	{
		if (forceDoubleCoin)
		{
			_isCoinBuffOn = true;
			_coinBuffEffect = 200;
		}
		else if (LateGameConst.isCoinBuffOn)
		{
			DateTime now = DateTime.Now;
			if (now.CompareTo(_coinBuffEndTime) <= 0 && now.CompareTo(_coinBuffStartTime) >= 0)
			{
				_isCoinBuffOn = true;
				_coinBuffEffect = LateGameConst.coinBuffEffect;
			}
			else
			{
				_isCoinBuffOn = false;
				_coinBuffEffect = 100;
			}
		}
		else
		{
			_isCoinBuffOn = false;
			_coinBuffEffect = 100;
		}
	}

	private IEnumerator UpdateCoinBuff()
	{
		while (true)
		{
			CheckCoinBuff();
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	public string GetDoubleCoinBuffTimeStr()
	{
		DateTime now = DateTime.Now;
		if (now.CompareTo(_coinBuffEndTime) <= 0 && now.CompareTo(_coinBuffStartTime) >= 0)
		{
			TimeSpan span = _coinBuffEndTime.Subtract(now);
			return TimeUtils.GetTimeStringForDoubleCoinBuff(span);
		}
		if (forceDoubleCoin)
		{
			return string.Empty;
		}
		return "00:00";
	}

	public bool IsSpecialEquipment(string itemId)
	{
		bool result = false;
		SpecialEquipment[] dataTable = _specialEquipmentList._dataTable;
		foreach (SpecialEquipment specialEquipment in dataTable)
		{
			if (specialEquipment._itemId.Equals(itemId))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool IsSpecialEquipment(string itemId, ref EQUIPMENT_SKILL_TYPE eST)
	{
		eST = EQUIPMENT_SKILL_TYPE.NORMAL;
		bool result = false;
		SpecialEquipment[] dataTable = _specialEquipmentList._dataTable;
		foreach (SpecialEquipment specialEquipment in dataTable)
		{
			if (specialEquipment._itemId.Equals(itemId))
			{
				eST = specialEquipment._equipment_skill_type;
				result = true;
				break;
			}
		}
		return result;
	}

	public string GetSpecialEquipmentDesc(string itemId)
	{
		string result = string.Empty;
		SpecialEquipment[] dataTable = _specialEquipmentList._dataTable;
		foreach (SpecialEquipment specialEquipment in dataTable)
		{
			if (specialEquipment._itemId.Equals(itemId))
			{
				result = ((!(specialEquipment._value <= 1f)) ? string.Format(LanguageTextManager.GetString(specialEquipment._description), specialEquipment._value) : string.Format(LanguageTextManager.GetString(specialEquipment._description), specialEquipment._value * 100f));
				break;
			}
		}
		return result;
	}

	public bool GetSpecialEquipmentInfo(string itemId, ref float[] skillRatio, ref float[] skillValue)
	{
		bool result = false;
		SpecialEquipment[] dataTable = _specialEquipmentList._dataTable;
		foreach (SpecialEquipment specialEquipment in dataTable)
		{
			if (specialEquipment._itemId.Equals(itemId))
			{
				if (specialEquipment._ratio > skillRatio[(int)specialEquipment._equipment_skill_type])
				{
					skillRatio[(int)specialEquipment._equipment_skill_type] = specialEquipment._ratio;
				}
				skillValue[(int)specialEquipment._equipment_skill_type] += specialEquipment._value;
				result = true;
				break;
			}
		}
		return result;
	}

	public string GetLevelProgressStr()
	{
		string text = string.Empty;
		TowerData[] dataTable = _towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			text += towerData._towerId;
			if (!PlayerProfile.IsTowerUnLocked(towerData._towerId))
			{
				text += ": 0";
			}
			else
			{
				int num = 1;
				LevelData[] dataTable2 = _levelDataBase._dataTable;
				foreach (LevelData levelData in dataTable2)
				{
					if (levelData._towerId.ToUpper() == towerData._towerId.ToUpper() && PlayerProfile.IsLevelUnLocked(levelData._levelId) && levelData._floor_Id > num)
					{
						num = levelData._floor_Id;
					}
				}
				text = text + ": " + num;
			}
			text += "\n";
		}
		Logger.log(LOG_TYPE.LevelProgress, text);
		return text;
	}

	public bool HasGangumEquipment(string[] itemIds)
	{
		EQUIPMENT_SKILL_TYPE eST = EQUIPMENT_SKILL_TYPE.NORMAL;
		bool flag = false;
		foreach (string itemId in itemIds)
		{
			flag = IsSpecialEquipment(itemId, ref eST);
			if (flag && eST == EQUIPMENT_SKILL_TYPE.GANGNUM_STYLE_DANCE)
			{
				flag = true;
				break;
			}
		}
		return flag;
	}

	public bool IsOwnGangumEquipment()
	{
		bool result = false;
		SpecialEquipment[] dataTable = _specialEquipmentList._dataTable;
		foreach (SpecialEquipment specialEquipment in dataTable)
		{
			if (_playerProfile.PlayerInventory.HasItemWithId(specialEquipment._itemId) && specialEquipment._equipment_skill_type == EQUIPMENT_SKILL_TYPE.GANGNUM_STYLE_DANCE)
			{
				return true;
			}
		}
		return result;
	}

	public bool IsDragonLevel()
	{
		if (_combatConfig._level._towerId == "dungeon_04" || _combatConfig._level._towerId == "dungeon_04_h")
		{
			return true;
		}
		return false;
	}

	public bool IsArenaLevel()
	{
		if (_combatConfig._level._towerId == "dungeon_05" || _combatConfig._level._towerId == "dungeon_05_h")
		{
			return true;
		}
		return false;
	}

	public int GetDragonPointAward(string levelId, string rank, bool isMultiPlayer)
	{
		levelId = LevelManager.changeToNormalLevel(levelId);
		DragonLevelAwardData[] dataTable = _dragonLevelAwardDataBase._dataTable;
		foreach (DragonLevelAwardData dragonLevelAwardData in dataTable)
		{
			if (!(dragonLevelAwardData._levelID.ToUpper() == levelId.ToUpper()))
			{
				continue;
			}
			DragonAwardPair[] array = null;
			array = ((!isMultiPlayer) ? dragonLevelAwardData._singlePlayerDragonPointAwardArray : dragonLevelAwardData._multiPlayerDragonPointAwardArray);
			DragonAwardPair[] array2 = array;
			foreach (DragonAwardPair dragonAwardPair in array2)
			{
				if (rank.ToUpper() == dragonAwardPair._rank.ToUpper())
				{
					return dragonAwardPair._dragonPointAward;
				}
			}
		}
		return 0;
	}

	public int getDragonRecommendLevel(string level)
	{
		DragonLevelAwardData[] dataTable = _dragonLevelAwardDataBase._dataTable;
		foreach (DragonLevelAwardData dragonLevelAwardData in dataTable)
		{
			if (dragonLevelAwardData._levelID == level)
			{
				return dragonLevelAwardData._recommendLevel;
			}
		}
		return 0;
	}

	public DragonTitleData GetCurrentTitleData()
	{
		int dragonPoint = PlayerProfile.DragonPoint;
		return GetDragonTitleData(dragonPoint);
	}

	public DragonTitleData GetDragonTitleData(int point)
	{
		DragonTitleData result = null;
		int num = 0;
		DragonTitleData[] dataTable = _dragonTitleDataBase._dataTable;
		foreach (DragonTitleData dragonTitleData in dataTable)
		{
			if (point >= dragonTitleData._pointsNeed && dragonTitleData._pointsNeed >= num)
			{
				num = dragonTitleData._pointsNeed;
				result = dragonTitleData;
			}
		}
		return result;
	}

	public void MarkTitleBeAwarded(string title)
	{
		PlayerProfile.Titles[title] = 1;
	}

	public bool IsTitleAwarded(string title)
	{
		if (PlayerProfile.Titles.ContainsKey(title) && PlayerProfile.Titles[title] == 1)
		{
			return true;
		}
		return false;
	}

	public bool IsNewTitleUnlocked(int newPoint)
	{
		int dragonPoint = PlayerProfile.DragonPoint;
		DragonTitleData currentTitleData = GetCurrentTitleData();
		DragonTitleData dragonTitleData = GetDragonTitleData(dragonPoint + newPoint);
		if (currentTitleData._id != dragonTitleData._id)
		{
			return true;
		}
		return false;
	}

	public DragonTitleData GetDragonTitleData(string id)
	{
		DragonTitleData[] dataTable = _dragonTitleDataBase._dataTable;
		foreach (DragonTitleData dragonTitleData in dataTable)
		{
			if (dragonTitleData._id == id)
			{
				return dragonTitleData;
			}
		}
		return null;
	}

	public bool IsAnyTitleUnAwarded()
	{
		int dragonPoint = PlayerProfile.DragonPoint;
		DragonTitleData[] dataTable = _dragonTitleDataBase._dataTable;
		foreach (DragonTitleData dragonTitleData in dataTable)
		{
			if (dragonPoint >= dragonTitleData._pointsNeed && dragonTitleData._pointsNeed > 0 && !IsTitleAwarded(dragonTitleData._id))
			{
				return true;
			}
		}
		return false;
	}

	public LevelRecommendData GetLevelRecommendData(string levelId)
	{
		LevelRecommendData[] dataTable = _levelRecommendDataBase._dataTable;
		foreach (LevelRecommendData levelRecommendData in dataTable)
		{
			if (levelId.ToUpper().Equals(levelRecommendData._levelId.ToUpper()))
			{
				return levelRecommendData;
			}
		}
		return null;
	}

	public MatchMakingData GetMatchMakingData(string towerId)
	{
		MatchMakingData[] dataTable = _matchMakingDB._dataTable;
		foreach (MatchMakingData matchMakingData in dataTable)
		{
			if (towerId.ToUpper().Equals(matchMakingData._towerId.ToUpper()))
			{
				return matchMakingData;
			}
		}
		return null;
	}

	public EW2.LobbyInfo GetLobbyInfoData(string towerId, string lobbyId)
	{
		MatchMakingData matchMakingData = GetMatchMakingData(towerId);
		if (matchMakingData != null)
		{
			for (int i = 0; i < matchMakingData._lobbyInfo.Length; i++)
			{
				if (lobbyId.ToUpper().Equals(matchMakingData._lobbyInfo[i]._lobbyID.ToUpper()))
				{
					return matchMakingData._lobbyInfo[i];
				}
			}
		}
		return null;
	}

	public bool IsUpgradeItemScOnSale()
	{
		if (Instance.LateGameConst._upgradeItemOnSale_Sc)
		{
			DateTime value = TimeUtils.ConvertFromStringWithSplit(Instance.LateGameConst._upgradeItemOnSaleStartTime_Sc, ",");
			DateTime value2 = TimeUtils.ConvertFromStringWithSplit(Instance.LateGameConst._upgradeItemOnSaleEndTime_Sc, ",");
			DateTime pSTDateTime = TimeUtils.GetPSTDateTime();
			if (pSTDateTime.CompareTo(value) >= 0 && pSTDateTime.CompareTo(value2) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsUpgradeItemHcOnSale()
	{
		if (Instance.LateGameConst._upgradeItemOnSale_Hc)
		{
			DateTime value = TimeUtils.ConvertFromStringWithSplit(Instance.LateGameConst._upgradeItemOnSaleStartTime_Hc, ",");
			DateTime value2 = TimeUtils.ConvertFromStringWithSplit(Instance.LateGameConst._upgradeItemOnSaleEndTime_Hc, ",");
			DateTime pSTDateTime = TimeUtils.GetPSTDateTime();
			if (pSTDateTime.CompareTo(value) >= 0 && pSTDateTime.CompareTo(value2) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public void ShowGCLeaderboard()
	{
		Debug.Log("ShowGCLeaderboard");
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		if (Social.Active != null && Application.internetReachability != NetworkReachability.NotReachable && Social.localUser.authenticated)
#pragma warning restore 0618
		{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			Social.ShowLeaderboardUI();
#pragma warning restore 0618
			Debug.Log("ShowGCLeaderboard : show");
		}
	}

	public bool CheckNetworkReady()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				Debug.Log("Not Connected with internet");
				return false;
			}
			if (!PlayGameServices.IsSignedIn)
			{
				Debug.LogError("User not signed in");
				return false;
			}
		}
		return true;
	}

	public bool AttemptNetworkAction(Action _Action)
	{
		PopupManager.Instance.Close();
		DetectNetworkReachable();
		string midMessage = LanguageTextManager.GetString("IDS_ICLOUD_REQUIRE_INTERNET_ANDROID");
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig._method = "ClosePopup";
		buttonConfig.script = this;
		if (!networkReachable)
		{
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, null, buttonConfig, null, null);
			return false;
		}
		_Action();
		return true;
	}

	public bool AttemptSignIn()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "ClosePopup";
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_ICLOUD_REQUIRE_INTERNET_ANDROID"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			return false;
		}
		if (!PlayGameServices.IsPlayServicesSupportedOnDevice())
		{
			ButtonConfig buttonConfig2 = new ButtonConfig();
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig2.script = this;
			buttonConfig2._method = "ClosePopup";
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_G_SI_REQUIRED"), string.Empty, string.Empty, null, null, buttonConfig2, null, null);
			return false;
		}
		if (!PlayGameServices.IsSignedIn)
		{
			PlayGameServices.DisplaySignInPrompt();
		}
		return PlayGameServices.IsSignedIn;
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public void DetectNetworkReachable()
	{
		networkReachable = Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork || Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
		networkReachable &= !maskNetworkReachable;
	}

	public void onRevServerTime(HttpMeta hm)
	{
		_serverTime = hm.getInt("current_time");
		_realtimeSinceStartupForServerTime = Mathf.FloorToInt(Time.realtimeSinceStartup);
	}

	public void requestServerTime()
	{
		HttpManager.Instance.requestServerTime();
	}

	public bool IsServerTimeValid()
	{
		return _serverTime != 0;
	}

	public int GetRealServerTimeSecondes()
	{
		return _serverTime + Mathf.FloorToInt(Time.realtimeSinceStartup) - _realtimeSinceStartupForServerTime;
	}

	public DateTime GetRealServerTime()
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(GetRealServerTimeSecondes());
	}

	private void onTapjoyPointsReceived(string info)
	{
		int num = Convert.ToInt32(info);
		Debug.Log("Unity: onTapjoyPointsReceived: " + num);
		AAds.Tapjoy.ClearPoints();
		GWalletHelper.AddCurrency(num, "CREDIT_TAPJOY_AWARD", "Tapjoy");
		PopupManager.Instance.ShowGeneralPopup(num + " " + LanguageTextManager.GetString("IDS_TAPJOY_AWARDED"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePop");
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingAnyPopUp = true;
		}
	}

	private void ClosePop()
	{
		PopupManager.Instance.Close();
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingAnyPopUp = false;
		}
	}

	private void onTapjoyOfferWallClosed(string info)
	{
		Debug.Log("Unity: onTapjoyOfferWallClosed: " + info);
		if (!GamePadManager.Instance.GamePadEnabled)
		{
			Advertising.ShowInterstitial("tj_closed");
		}
	}

	private void onPlayHavenShouldMakePurchase(string info)
	{
		Debug.Log("Unity: onPlayHavenShouldMakePurchase: " + info);
		if (info.Equals("com.glu.tapjoy"))
		{
			AAds.Tapjoy.Launch(false);
			AAds.PlayHaven.ReportResolution(info, 1, "buy");
		}
		else
		{
			AInAppPurchase.RequestPurchase(info.ToLower());
		}
	}

	private void HandleVideoAdsAward(object sender, VideoAdsAwardEventArgs e)
	{
		int sum = e.Sum;
		foreach (VideoAdsReward reward in e.Rewards)
		{
			string desc = string.Format("Video ad: network='{0}', currency='{1}'", reward.Network, reward.Currency);
			string type = "CREDIT_IN_GAME_AWARD";
			switch (reward.Network)
			{
			case "adcolony":
				type = "CREDIT_AD_COLONY_AWARD";
				break;
			case "flurry":
				type = "CREDIT_FLURRY_AWARD";
				break;
			}
			GWalletHelper.AddCurrency(reward.Amount, type, desc);
		}
		PopupManager.Instance.ShowGeneralPopup(sum + " " + LanguageTextManager.GetString("IDS_TAPJOY_AWARDED"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePop");
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingAnyPopUp = true;
		}
	}

	private void onCustomTap(string info)
	{
		string[] array = info.Split('|');
		string text = array[0];
		string text2 = array[1];
		float num = float.Parse(array[2]);
		float num2 = float.Parse(array[3]);
		Debug.Log("Unity: onCustomTap [" + text + "] " + text2 + " at (" + num + "," + num2 + ")");
	}

	private void showFeaturedApp()
	{
		if (GWallet.IsSubscriber())
		{
			return;
		}
		_playerProfile.FeaturedAppCount += 1;
		if (EW2Shipped.DebugBuild)
		{
			if (_playerProfile.FeaturedAppCount == 3)
			{
				_playerProfile.FeaturedAppCount = 0;
				AAds.Tapjoy.ShowFullScreenAd();
			}
		}
		else if (_playerProfile.FeaturedAppCount == 8)
		{
			_playerProfile.FeaturedAppCount = 0;
			AAds.Tapjoy.ShowFullScreenAd();
		}
	}

	private void onGWalletSubscriptionRecommendationsChanged()
	{
		Debug.Log("onGWalletSubscriptionRecommendationsChanged()");
		StoreUIController storeUIController = UnityEngine.Object.FindFirstObjectByType(typeof(StoreUIController)) as StoreUIController;
		if (storeUIController != null)
		{
			Debug.Log("StoreUIController In UpdateList");
			StartCoroutine(storeUIController.UpdateList());
		}
	}

	private void onGWalletBillingRecommendationsChanged()
	{
		Debug.Log("onGWalletSubscriptionRecommendationsChanged()");
		IList<string> list = new List<string>();
		for (int i = 0; i < GWalletHelper.combined_recommendations.Length; i++)
		{
			if (GWalletHelper.combined_recommendations[i].isSubscription)
			{
				if (AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions))
				{
					list.Add(GWalletHelper.combined_recommendations[i].sub.m_storeSkuCode);
				}
			}
			else
			{
				list.Add(GWalletHelper.combined_recommendations[i].iap.m_storeSkuCode);
			}
		}
		AInAppPurchase.QueryStoreItems(list);
		StoreUIController storeUIController = UnityEngine.Object.FindFirstObjectByType(typeof(StoreUIController)) as StoreUIController;
		if (storeUIController != null)
		{
			Debug.Log("StoreUIController In UpdateList");
			StartCoroutine(storeUIController.UpdateList());
		}
	}

	private void onGWalletBalanceChanged()
	{
		Debug.Log("[GWH] onGWalletBalanceChanged()");
	}
}
