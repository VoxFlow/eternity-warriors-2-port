using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class CheatManager : MonoBehaviour
{
	public static bool _useURLTest;

	public static bool _stageS3 = true;

	public static bool _dontUsedSaveToEquipmentPlayer;

	public static bool _disableParticle;

	public static bool _disableBladeSlide;

	public static bool _superManHalf;

	public static bool _superMan;

	public static bool _superMan2;

	public static bool _dontReduceEnergy;

	public static bool _disableSpawnEnemy;

	public static bool _disableHitInfo = true;

	public static bool _outputIsOpen;

	public static bool _IsOpenFullScreenEffect;

	public static bool _isForceIapFailed;

	public static bool _isSeachAgain = true;

	public static bool _isPvPUsePowerToSearch = true;

	public static bool _isForceToCreateRoom;

	public GameObject _profilePrefab;

	private int _curIndex;

	private string[] _paramType = new string[3];

	private float[] _paramValue = new float[3];

	private string _itemId = string.Empty;

	private string _dropItemId = string.Empty;

	private string _spawnEnemyId = string.Empty;

	private int _frameRate = 30;

	private int _addSeconds = 120;

	private int _waveId;

	private string _gcIDText = "gc id";

	private string _udidText = "udid";

	private string _abTestText = "ab test";

	public static int _forcePromotionState;

	public static bool _isTestLoadingTip;

	private static bool _isStageUseTestServer;

	public static bool _isRandomDailyMission = true;

	public static int _dailyMissionPointer;

	public static bool _isRandomMBox = true;

	public static int _mBoxPointer;

	public static bool _EquipMaxValueEnabled;

	private float _openCheatMenuAreaWidth = 70f;

	private float _openCheatMenuAreaHeight = 70f;

	private bool _cheatsMenuVisible;

	private float _openCheatsMenuTimer;

	private float _openCheatsMenuTime = 1f;

	private float _cheatMenuWidthPercentage = 1f;

	private float _cheatMenuHeightPercentage = 0.8f;

	private float _cheatMenuWidth;

	private float _cheatMenuHeight;

	private float _cheatMenuBorderX = 10f;

	private float _cheatMenuBorderY = 10f;

	private float _displayWidth = 100f;

	private float _displayHeight = 30f;

	private float _displayBorderY = 30f;

	private float _displayBorderX = 20f;

	private float _softCurrencyIncrement = 1000f;

	private float _hardCurrencyIncrement = 1000f;

	private float _xpIncrement = 1000f;

	private int _dragonPoint = 1000;

	private bool _displayFps;

	private float _updateInterval = 0.5f;

	private float _accum;

	private int _frames;

	private float _timeleft;

	private string _fpsText = string.Empty;

	private GameObject _fpsMemDisplay;

	private float _pvpScore;

	public static int _pvpPowerScore;

	private int _pvpTimeThisRank;

	private int _freeMboxTime;

	private int _equipmentLv = 1;

	private int _inventorySize = 50;

	private GameManager _gameManager;

	private static ParticleManager _particleManager;

	private Texture2D _boxTexture;

	private GUIStyle _boxStyle;

	private int _cheatPanel;

	private Vector2 _scrollPositionAllEnemyInfo = Vector2.zero;

	private Vector2 _scrollPosition = Vector2.zero;

	private Vector2 _scrollPositionParam = Vector2.zero;

	private Vector2 _scrollPositionEnemy = Vector2.zero;

	private bool showUI = true;

	private int fileCounter;

	private int _meshCount;

	private int _textureCount;

	private int _animCount;

	private int _allObjectCount;

	private bool _isStatWorking;

	public static bool IsStageUseTestServer
	{
		get
		{
			if (PlayerPrefs.HasKey("_isStageUseTestServer"))
			{
				_isStageUseTestServer = PlayerPrefs.GetInt("_isStageUseTestServer") == 1;
			}
			return _isStageUseTestServer;
		}
	}

	public bool CheatMenuVisible
	{
		set
		{
			_cheatsMenuVisible = value;
			if (_cheatsMenuVisible)
			{
				Time.timeScale = 0f;
			}
			else
			{
				Time.timeScale = 1f;
			}
		}
	}

	private string LogFilename
	{
		get
		{
			string dataPath = Application.dataPath;
			int length = dataPath.LastIndexOf('/');
			dataPath = dataPath.Substring(0, length);
			length = dataPath.LastIndexOf('/');
			return Path.Combine(dataPath.Substring(0, length), string.Format("Documents/{0:000}.log", fileCounter));
		}
	}

	private void Awake()
	{
		_isStageUseTestServer = IsStageUseTestServer;
	}

	private void Start()
	{
		_gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
		_fpsMemDisplay = (GameObject)UnityEngine.Object.Instantiate(_profilePrefab);
		_fpsMemDisplay.SetActive(false);
		_boxTexture = new Texture2D(1, 1);
		Color color = new Color(0.5f, 0f, 0f, 0.5f);
		_boxTexture.SetPixel(0, 0, color);
		_boxTexture.Apply();
		for (int i = 0; i < 3; i++)
		{
			_paramType[i] = string.Empty;
		}
		PlayerWarrior.equipmentFormPrefab = _dontUsedSaveToEquipmentPlayer;
		PlayerSimple.equipmentFormPrefab = _dontUsedSaveToEquipmentPlayer;
	}

	private void OnDestroy()
	{
		if (_fpsMemDisplay != null)
		{
			UnityEngine.Object.Destroy(_fpsMemDisplay);
		}
	}

	public static void SetParticleManager()
	{
		_particleManager = GameObject.Find("ParticleManager").GetComponent<ParticleManager>();
		_particleManager.DisableAll = _disableParticle;
	}

	public static void ClearParticleManager()
	{
		_particleManager = null;
	}

	private void OnEnable()
	{
		_dontUsedSaveToEquipmentPlayer = PlayerPrefs.GetInt("_dontUsedSaveToEquipmentPlayer") == 1;
		_disableParticle = PlayerPrefs.GetInt("_disableParticle") == 1;
		_disableBladeSlide = PlayerPrefs.GetInt("_disableBladeSlide") == 1;
		_stageS3 = PlayerPrefs.GetInt("_stageS3", 1) == 1;
	}

	private void OnDisable()
	{
		PlayerPrefs.SetInt("_dontUsedSaveToEquipmentPlayer", _dontUsedSaveToEquipmentPlayer ? 1 : 0);
		PlayerPrefs.SetInt("_disableParticle", _disableParticle ? 1 : 0);
		PlayerPrefs.SetInt("_disableBladeSlide", _disableBladeSlide ? 1 : 0);
		PlayerPrefs.SetInt("_stageS3", _stageS3 ? 1 : 0);
		PlayerPrefs.SetInt("_isStageUseTestServer", _isStageUseTestServer ? 1 : 0);
	}

	private void OnGUI()
	{
		if (!AppManager._isStageBuild)
		{
			return;
		}
		if (_boxStyle == null)
		{
			_boxStyle = new GUIStyle(GUI.skin.box);
			_boxStyle.normal.background = _boxTexture;
		}
		if (_displayFps)
		{
			GUI.BeginGroup(new Rect((float)Screen.width - _displayWidth - _displayBorderX, _displayBorderY, _displayWidth, _displayHeight));
			GUILayout.BeginArea(new Rect(0f, 0f, _displayWidth, _displayHeight));
			GUI.Box(new Rect(0f, 0f, _displayWidth, _displayHeight), string.Empty, _boxStyle);
			GUIStyle style = GUI.skin.GetStyle("Label");
			style.alignment = TextAnchor.MiddleCenter;
			GUILayout.Label(_fpsText, style, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
			GUILayout.EndArea();
			GUI.EndGroup();
		}
		if (_cheatsMenuVisible)
		{
			_cheatMenuWidth = (float)Screen.width * _cheatMenuWidthPercentage;
			_cheatMenuHeight = (float)Screen.height * _cheatMenuHeightPercentage;
			GUI.BeginGroup(new Rect((float)(Screen.width / 2) - _cheatMenuWidth / 2f, (float)Screen.height - _cheatMenuHeight, _cheatMenuWidth, _cheatMenuHeight));
			GUI.Box(new Rect(0f, 0f, _cheatMenuWidth, _cheatMenuHeight), string.Empty, _boxStyle);
			GUILayout.BeginArea(new Rect(_cheatMenuBorderX, _cheatMenuBorderY, _cheatMenuWidth - _cheatMenuBorderX * 2f, _cheatMenuHeight - _cheatMenuBorderY * 2f));
			GUIStyle style2 = GUI.skin.GetStyle("Label");
			style2.alignment = TextAnchor.MiddleCenter;
			GUILayout.BeginHorizontal();
			ProcessCheatPanel();
			ProcessCloseCheatMenu();
			GUILayout.EndHorizontal();
			if (_cheatPanel == 0)
			{
				GUILayout.BeginHorizontal();
				ProcessDisplayFps();
				ProcessResetDataValidation();
				ProcessChangeNetworkStateSyncType();
				ProcessChangeNetworkDebugInfo();
				ProcessTargetFrameRate();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessAirPlayDebug();
				ProcessSoftCurrency();
				ProcessHardCurrency();
				ProcessXp();
				ProcessDragonPoint();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessStageUseTestServer();
				ProcessSuperManHalf();
				ProcessSuperMan();
				ProcessSuperMan2();
				ProcessReducePlayerHp();
				ProcessGameObjectPool();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessForceIapFail();
				ProcessResetJBValidtion();
				ProcessNewGame();
				ProcessGameRestart();
				ProcessPlayerDead();
				ProcessMissionComplete();
				GUILayout.EndHorizontal();
			}
			else if (_cheatPanel == 1)
			{
				GUILayout.BeginHorizontal();
				ProcessS3Server();
				ProcessResetBossRush();
				ProcessDontUsedSaveToEquipmentPlayer();
				ProcessDisableParticle();
				ProcessDisableBladeSlide();
				ProcessUICamera();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessPromotion();
				ProcessTestTip();
				ProcessShowHitInfo();
				ProcessOutput();
				ProcessDontReduceEnergy();
				ProcessCrash();
				ProcessShowFullScreenEffect();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessDisableSpawnEnemy();
				ProcessAddSeconds();
				ProcessChangeWaveId();
				ProcessTutorial();
				ProcessUnlockAll();
				GUILayout.EndHorizontal();
			}
			else if (_cheatPanel == 2)
			{
				GUILayout.BeginHorizontal();
				ProcessAddItemToInventory();
				GUILayout.BeginVertical();
				ProcessParam();
				GUILayout.EndVertical();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessItemNameList();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessParamType();
				GUILayout.EndHorizontal();
			}
			else if (_cheatPanel == 3)
			{
				GUILayout.BeginHorizontal();
				ProcessShowGCID();
				ProcessShowUDID();
				ProcessShowABTest();
				ProcessSwitchURL();
				ProcessDropItem();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessChangeInventorySize();
				ProcessAddEquipmentsToInventoryByLevel();
				ProcessRemoveEquipmentsFromInventoryByLevel();
				ProcessForgeEquipmentsByLevel();
				ProcessEquipmentsDataValidate();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessItemNameList();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessResetDailyQuest();
				ProcessDailyQuestRandom();
				ProcessFinishDailyQuest();
				ProcessMBoxRandom();
				ProcessClearServer();
				ProcessCheatCreateRoom();
				ProcessCheatUnityVersion();
				GUILayout.EndHorizontal();
			}
			else if (_cheatPanel == 4)
			{
				GUILayout.BeginHorizontal();
				ProcessSpawnOneEnemy();
				ProcessKillOneEnemy();
				ReportMemUsage();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessEnemyType();
				GUILayout.EndHorizontal();
			}
			else if (_cheatPanel == 5)
			{
				GUILayout.BeginHorizontal();
				ProcessRestAchievements();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessFinishQuest();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessPvPSearchRoom();
				ProcessPvPScore();
				ProcessPvPPowerScore();
				ProcessPvPTimeThisRank();
				ProcessFreeMboxTime();
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				ProcessPvPUsePowerScore();
				ProcessPvPForceCreateRoom();
				GUILayout.EndHorizontal();
			}
			else
			{
				GUILayout.BeginVertical();
				ProcessAllEnemyInfo();
				GUILayout.EndVertical();
			}
			GUILayout.EndArea();
			GUI.EndGroup();
		}
	}

	private void ProcessAllEnemyInfo()
	{
		_scrollPositionAllEnemyInfo = GUILayout.BeginScrollView(_scrollPositionAllEnemyInfo, GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUILayout.BeginVertical();
		if (CombatController.Instance != null)
		{
			foreach (ActionController enemy in CombatController.Instance.Enemys)
			{
				GameObject gameObject = enemy.gameObject;
				EW_STATE_LIST currentState = (EW_STATE_LIST)enemy.CurrentState;
				string text = gameObject.name + ":" + gameObject.transform.position.ToString() + " (hp:" + enemy.HitPoint + ") (" + currentState.ToString() + ")";
				if (!GUILayout.Button(text, GUILayout.ExpandWidth(true), GUILayout.MinHeight(80f)))
				{
				}
			}
		}
		else
		{
			_cheatPanel = 0;
		}
		GUILayout.EndVertical();
		GUILayout.EndScrollView();
	}

	private void ProcessItemNameList()
	{
		_scrollPosition = GUILayout.BeginScrollView(_scrollPosition, GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUILayout.BeginHorizontal();
		foreach (ItemData item in _gameManager.ItemDatabase)
		{
			if (GUILayout.Button(item._nameId, GUILayout.ExpandWidth(true), GUILayout.MinHeight(80f)))
			{
				_itemId = item._nameId;
				_dropItemId = item._nameId;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
	}

	private void ProcessResetDailyQuest()
	{
		if (GUILayout.Button("Reset Daily Quest", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.LastDailyMissionRefreshTime = default(DateTime);
			MissionManager.Instance.cheatReset();
		}
	}

	private void ProcessClearServer()
	{
		if (GUILayout.Button("clear rank", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			HttpManager.Instance.cheatClearServer();
		}
	}

	private void ProcessCheatCreateRoom()
	{
		if (GUILayout.Button("creat room", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			NetworkManager.Instance.LaunchServer();
		}
	}

	private void ProcessCheatUnityVersion()
	{
		if (GUILayout.Button("unityVersion", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			PlayerPrefs.SetInt("unity_version", 3);
			PlayerPrefs.DeleteKey("isServerOnLine");
			PlayerPrefs.Save();
		}
	}

	private void ProcessMBoxRandom()
	{
		if (_isRandomMBox)
		{
			if (GUILayout.Button("Random MBox:ture", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_isRandomMBox = false;
			}
		}
		else if (GUILayout.Button("Random MBox:false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isRandomMBox = true;
		}
	}

	private void ProcessDailyQuestRandom()
	{
		if (_isRandomDailyMission)
		{
			if (GUILayout.Button("Random Daily Quest:ture", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_isRandomDailyMission = false;
			}
		}
		else if (GUILayout.Button("Random Daily Quest:false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isRandomDailyMission = true;
		}
	}

	private void ProcessFinishDailyQuest()
	{
		if (GUILayout.Button("Finish Daily Quest", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			MissionManager.Instance.cheatFinishDailyQuest();
		}
	}

	private void ProcessParamType()
	{
		_scrollPositionParam = GUILayout.BeginScrollView(_scrollPositionParam, GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUILayout.BeginHorizontal();
		for (int i = 0; i < 39; i++)
		{
			string text = ((EW_HIT_PARAMS)i).ToString();
			if (GUILayout.Button(text, GUILayout.ExpandWidth(true), GUILayout.MinHeight(60f)))
			{
				_paramType[_curIndex] = text;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
	}

	private void ProcessAddItem()
	{
		if (GUILayout.Button("Add Item", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_gameManager.cheatAddItemToInventory(_itemId, _paramType, _paramValue);
		}
		GUILayout.Label(_itemId, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
	}

	private void ProcessAddItemToInventory()
	{
		if (GUILayout.Button("Add Item To Inventory", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_gameManager.cheatAddItemToInventory(_itemId, _paramType, _paramValue);
		}
		_itemId = GUILayout.TextField(_itemId, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
	}

	private void ProcessAddEquipmentsToInventoryByLevel()
	{
		if (GUILayout.Button("Get Equipments(Lv)", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_EquipMaxValueEnabled = true;
			foreach (ItemData item in GameManager.Instance.ItemDatabase)
			{
				ItemData.ItemType itemType = ItemData.GetItemType(item);
				ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
				if ((itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon) && item._level == _equipmentLv)
				{
					if (itemType == ItemData.ItemType.Weapon)
					{
						LootObject.OnCollectWeapon(item, info);
					}
					else
					{
						LootObject.OnCollectArmor(item, info);
					}
				}
			}
			_EquipMaxValueEnabled = false;
		}
		int.TryParse(GUILayout.TextField(_equipmentLv.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _equipmentLv);
	}

	private void ProcessChangeInventorySize()
	{
		if (GUILayout.Button("Bag Size", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.LateGameConst.InventorySize = _inventorySize;
			GameManager.Instance.PlayerProfile.BagSize = _inventorySize;
		}
		int.TryParse(GUILayout.TextField(_inventorySize.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _inventorySize);
	}

	private void ProcessRemoveEquipmentsFromInventoryByLevel()
	{
		if (GUILayout.Button("Remove Equipments(Lv)", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.PlayerInventory.RemoveEquipmentsByLevel(_equipmentLv);
		}
		int.TryParse(GUILayout.TextField(_equipmentLv.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _equipmentLv);
	}

	private void ProcessForgeEquipmentsByLevel()
	{
		if (GUILayout.Button("Forge Equipments(Lv)", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_EquipMaxValueEnabled = true;
			GameManager.Instance.PlayerProfile.PlayerInventory.UpgradeEquipmentsByLevel(_equipmentLv);
			_EquipMaxValueEnabled = false;
		}
		int.TryParse(GUILayout.TextField(_equipmentLv.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _equipmentLv);
	}

	private void ProcessEquipmentsDataValidate()
	{
		if (GUILayout.Button("Equipments Data Validate", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			if (!ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OpenConsole();
				ConsoleManager.Instance.ActiveOutput = EW_OUTPUT_TYPE.DATA_VALIDATION;
			}
			GameManager.Instance.PlayerProfile.PlayerInventory.CheckAllEquipmentDataValid();
		}
	}

	private void ProcessParam()
	{
		for (int i = 0; i < 3; i++)
		{
			GUILayout.BeginHorizontal();
			if (i == _curIndex)
			{
				GUI.color = Color.green;
			}
			if (GUILayout.Button("p" + (i + 1), GUILayout.ExpandWidth(true), GUILayout.MaxHeight(40f)))
			{
				_curIndex = i;
			}
			_paramType[i] = GUILayout.TextField(_paramType[i], GUILayout.ExpandWidth(true), GUILayout.MaxHeight(40f));
			GUILayout.Label("value:");
			float.TryParse(GUILayout.TextField(_paramValue[i].ToString(), GUILayout.ExpandWidth(true), GUILayout.MaxHeight(40f)), out _paramValue[i]);
			GUILayout.EndHorizontal();
			GUI.color = Color.white;
		}
	}

	private void ProcessShowGCID()
	{
		if (GUILayout.Button(_gcIDText, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_gcIDText = HttpManager.Instance.GCID;
		}
	}

	private void ProcessShowABTest()
	{
		if (!GUILayout.Button(_abTestText, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			return;
		}
		if (PlayerPrefs.HasKey("groupID"))
		{
			string text = "AAAAAAAAAA";
			if (PlayerPrefs.HasKey("groupTable"))
			{
				text = PlayerPrefs.GetString("groupTable");
			}
			_abTestText = text[PlayerPrefs.GetInt("groupID")] + " " + PlayerPrefs.GetInt("groupID");
		}
		else
		{
			_abTestText = "none";
		}
	}

	private void ProcessSwitchURL()
	{
		if (GUILayout.Button("url test:" + ((!_useURLTest) ? "no" : "yes"), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_useURLTest = !_useURLTest;
		}
	}

	private void ProcessShowUDID()
	{
		if (GUILayout.Button(_udidText, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_udidText = GameManager.Instance.PlayerProfile.OpenUDID;
		}
	}

	private void ProcessDropItem()
	{
		if (GUILayout.Button("Drop Item", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)) && CombatController.Instance != null)
		{
			CombatController.Instance.CheatDropItem(_dropItemId);
		}
		_dropItemId = GUILayout.TextField(_dropItemId, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
	}

	private void ProcessTargetFrameRate()
	{
		if (GUILayout.Button("Target Frame Rate", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			Application.targetFrameRate = _frameRate;
		}
		int.TryParse(GUILayout.TextField(_frameRate.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _frameRate);
	}

	private void ProcessAddSeconds()
	{
		if (GUILayout.Button("Add Seconds", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)) && CombatController.Instance != null)
		{
			CombatController.Instance.CheatAddSeconds(_addSeconds);
		}
		int.TryParse(GUILayout.TextField(_addSeconds.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _addSeconds);
	}

	private void ProcessChangeWaveId()
	{
		if (GUILayout.Button("Wave Id", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatNextWaveId(_waveId);
			}
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
		}
		int.TryParse(GUILayout.TextField(_waveId.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _waveId);
	}

	private void ProcessSpawnOneEnemy()
	{
		if (GUILayout.Button("Spawn One Enemy", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)) && CombatController.Instance != null)
		{
			CombatController.Instance.CheatSpawnOneEnemy(_spawnEnemyId);
		}
		_spawnEnemyId = GUILayout.TextField(_spawnEnemyId, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
	}

	private void ProcessEnemyType()
	{
		_scrollPositionEnemy = GUILayout.BeginScrollView(_scrollPositionEnemy, GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUILayout.BeginHorizontal();
		if (CombatController.Instance != null)
		{
			Enemy[] allEnemys = CombatController.Instance._enemyList._allEnemys;
			foreach (Enemy enemy in allEnemys)
			{
				if (GUILayout.Button(enemy.Id, GUILayout.ExpandWidth(true), GUILayout.MaxHeight(200f)))
				{
					_spawnEnemyId = enemy.Id;
				}
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
	}

	private void ProcessKillOneEnemy()
	{
		if (GUILayout.Button("Kill One Enemy", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)) && CombatController.Instance != null)
		{
			CombatController.Instance.CheatKillOneEnemy();
		}
	}

	private void ProcessSoftCurrency()
	{
		if (GUILayout.Button("Soft Currency", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GWalletHelper.AddSoftCurrency((int)_softCurrencyIncrement, "CREDIT_SC", "Cheats");
			_gameManager.PlayerProfile.AddSoftCurrency((int)_softCurrencyIncrement);
		}
		float.TryParse(GUILayout.TextField(_softCurrencyIncrement.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _softCurrencyIncrement);
	}

	private void ProcessHardCurrency()
	{
		if (GUILayout.Button("Hard Currency", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GWalletHelper.AddCurrency((int)_hardCurrencyIncrement, "CREDIT_IN_GAME_AWARD", "Cheats");
		}
		float.TryParse(GUILayout.TextField(_hardCurrencyIncrement.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _hardCurrencyIncrement);
	}

	private void ProcessXp()
	{
		if (GUILayout.Button("Xp", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_gameManager.PlayerProfile.AddXP((int)_xpIncrement);
		}
		float.TryParse(GUILayout.TextField(_xpIncrement.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _xpIncrement);
	}

	private void ProcessDragonPoint()
	{
		if (GUILayout.Button("Dragon Point", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_gameManager.PlayerProfile.DragonPoint = _dragonPoint;
		}
		int.TryParse(GUILayout.TextField(_dragonPoint.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _dragonPoint);
	}

	private void ProcessCheatPanel()
	{
		for (int i = 0; i < 7; i++)
		{
			if (_cheatPanel == i)
			{
				GUI.color = Color.green;
			}
			if (GUILayout.Button("cheat " + (i + 1), GUILayout.ExpandWidth(true), GUILayout.MinHeight(70f)))
			{
				_cheatPanel = i;
			}
			GUI.color = Color.white;
		}
	}

	private void ProcessDisplayFps()
	{
		if (_displayFps)
		{
			if (GUILayout.Button("Display FPS:   ON", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_fpsMemDisplay.SetActive(false);
				_displayFps = false;
			}
		}
		else if (GUILayout.Button("Display FPS: OFF", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_fpsMemDisplay.SetActive(true);
			_displayFps = true;
		}
	}

	private void ProcessAirPlayDebug()
	{
		if (AirPlayManager.Instance == null)
		{
			return;
		}
		if (!AirPlayManager.Instance.IsDebugEnabled)
		{
			if (GUILayout.Button("AP DEBUG:OFF", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				AirPlayManager.Instance.IsDebugEnabled = true;
			}
		}
		else if (GUILayout.Button("AP DEBUG:ON", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			AirPlayManager.Instance.IsDebugEnabled = false;
		}
	}

	private void ProcessResetDataValidation()
	{
		if (GUILayout.Button("Reset Data Validation", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.IsDataValid = true;
		}
	}

	private void ProcessResetJBValidtion()
	{
		if (GUILayout.Button("Reset JB Validation", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.IsValid = true;
		}
	}

	private void ProcessChangeNetworkStateSyncType()
	{
		if (!NetworkManager.Instance.IsPhotonEnabled)
		{
			if (GUILayout.Button("Network Sync Type: Unity P2P", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				NetworkManager.Instance.IsPhotonEnabled = true;
			}
		}
		else if (GUILayout.Button("PhotonNetwork Sync Type: Photon", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			NetworkManager.Instance.IsPhotonEnabled = false;
		}
	}

	private void ProcessChangeNetworkDebugInfo()
	{
		if (NetworkManager.Instance._isShowDebugInfo)
		{
			if (GUILayout.Button("Network Debug Info: On", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				NetworkManager.Instance._isShowDebugInfo = false;
				PhotonStatsTracker115.StatisticsButton = false;
			}
		}
		else if (GUILayout.Button("Network Debug Info: Off", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			NetworkManager.Instance._isShowDebugInfo = true;
			PhotonStatsTracker115.StatisticsButton = true;
		}
	}

	private void ProcessDontUsedSaveToEquipmentPlayer()
	{
		if (_dontUsedSaveToEquipmentPlayer)
		{
			if (GUILayout.Button("Equipment data from prefab:   true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_dontUsedSaveToEquipmentPlayer = false;
				PlayerWarrior.equipmentFormPrefab = false;
				PlayerSimple.equipmentFormPrefab = false;
				if (EquipCheat.Instance != null)
				{
					EquipCheat.Instance.ActiveCheatUI(false);
				}
			}
		}
		else if (GUILayout.Button("Equipment data from prefab: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_dontUsedSaveToEquipmentPlayer = true;
			PlayerWarrior.equipmentFormPrefab = true;
			PlayerSimple.equipmentFormPrefab = true;
			if (EquipCheat.Instance != null)
			{
				EquipCheat.Instance.ActiveCheatUI(true);
			}
		}
	}

	private void ProcessDisableParticle()
	{
		if (_disableParticle)
		{
			if (GUILayout.Button("Disable Particle:   true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_disableParticle = false;
				_particleManager.DisableAll = _disableParticle;
			}
		}
		else if (GUILayout.Button("Disable Particle: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_disableParticle = true;
			_particleManager.DisableAll = _disableParticle;
		}
	}

	private void ProcessS3Server()
	{
		if (_stageS3)
		{
			if (GUILayout.Button("stage s3", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_stageS3 = false;
				PlayerPrefs.SetInt("_stageS3", _stageS3 ? 1 : 0);
			}
		}
		else if (GUILayout.Button("local s3", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_stageS3 = true;
			PlayerPrefs.SetInt("_stageS3", _stageS3 ? 1 : 0);
		}
	}

	private void ProcessResetBossRush()
	{
		if (GUILayout.Button("reset boss rush", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.LastBossRushRefreshTime = default(DateTime);
		}
	}

	private void ProcessDisableBladeSlide()
	{
		if (_disableBladeSlide)
		{
			if (GUILayout.Button("Disable BladeSlide:   true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_disableBladeSlide = false;
				BladeSlide.isEffectOn = true;
			}
		}
		else if (GUILayout.Button("Disable BladeSlide: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_disableBladeSlide = true;
			BladeSlide.isEffectOn = false;
		}
	}

	private void ProcessStageUseTestServer()
	{
		if (_isStageUseTestServer)
		{
			if (GUILayout.Button("Use TestServer: true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_isStageUseTestServer = false;
				PlayerPrefs.SetInt("_isStageUseTestServer", 0);
				PlayerPrefs.Save();
			}
		}
		else if (GUILayout.Button("Use TestServer: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isStageUseTestServer = true;
			PlayerPrefs.SetInt("_isStageUseTestServer", 1);
			PlayerPrefs.Save();
		}
	}

	private void ProcessForceIapFail()
	{
		if (_isForceIapFailed)
		{
			if (GUILayout.Button("Force Iap Fail:true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_isForceIapFailed = false;
			}
		}
		else if (GUILayout.Button("Force Iap Fail:false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isForceIapFailed = true;
		}
	}

	private void ProcessSuperManHalf()
	{
		if (_superManHalf)
		{
			if (GUILayout.Button("Super Namekian: true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_superManHalf = false;
				if (CombatController.Instance != null)
				{
					CombatController.Instance.CheatSuperManHalf(_superManHalf);
				}
			}
		}
		else if (GUILayout.Button("Super Namekian: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_superManHalf = true;
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatSuperManHalf(_superManHalf);
			}
		}
	}

	private void ProcessSuperMan()
	{
		if (_superMan)
		{
			if (GUILayout.Button("Super SAIYAJIN: true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_superMan = false;
				if (CombatController.Instance != null)
				{
					CombatController.Instance.CheatSuperMan(_superMan);
				}
			}
		}
		else if (GUILayout.Button("Super SAIYAJIN: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_superMan = true;
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatSuperMan(_superMan);
			}
		}
	}

	private void ProcessSuperMan2()
	{
		if (_superMan2)
		{
			if (GUILayout.Button("Super SAIYAJIN2: true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_superMan2 = false;
				if (CombatController.Instance != null)
				{
					CombatController.Instance.CheatSuperMan2(_superMan2);
				}
			}
		}
		else if (GUILayout.Button("Super SAIYAJIN2: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_superMan2 = true;
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatSuperMan2(_superMan2);
			}
		}
	}

	private void ProcessDisableSpawnEnemy()
	{
		if (_disableSpawnEnemy)
		{
			if (GUILayout.Button("Disable Spawn Enemy:   true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_disableSpawnEnemy = false;
				if (CombatController.Instance != null)
				{
					CombatController.Instance.DisableSpawnEnemy = _disableSpawnEnemy;
				}
			}
		}
		else if (GUILayout.Button("Disable Spawn Enemy: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_disableSpawnEnemy = true;
			if (CombatController.Instance != null)
			{
				CombatController.Instance.DisableSpawnEnemy = _disableSpawnEnemy;
			}
		}
	}

	private void ProcessDontReduceEnergy()
	{
		if (_dontReduceEnergy)
		{
			if (GUILayout.Button("Dont Reduce Energy:   true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_dontReduceEnergy = false;
				if (CombatController.Instance != null)
				{
					CombatController.Instance.CheatDontReduceEnergy(_dontReduceEnergy);
				}
			}
		}
		else if (GUILayout.Button("Dont Reduce Energy: false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_dontReduceEnergy = true;
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatDontReduceEnergy(_dontReduceEnergy);
			}
		}
	}

	private void ProcessNewGame()
	{
		if (GUILayout.Button("Load New Game & Quit", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_gameManager.NewGame();
			GameManager.Instance.DontSave = false;
			_gameManager.SaveImmediately();
			StartCoroutine(CoQuit());
		}
	}

	private IEnumerator CoQuit()
	{
		yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Application.Quit();
	}

	private void ProcessGameRestart()
	{
		if (GUILayout.Button("Game Restart", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
			if (AppManager.Instance != null)
			{
				AppManager.Instance.Restart();
			}
		}
	}

	private void ProcessRestAchievements()
	{
	}

	private void ProcessPvPSearchRoom()
	{
		if (_isSeachAgain)
		{
			if (GUILayout.Button("Random Room:YES", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_isSeachAgain = false;
			}
		}
		else if (GUILayout.Button("Random Room:NO", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isSeachAgain = true;
		}
	}

	private void ProcessPvPPowerScore()
	{
		if (GUILayout.Button("Power Score\n" + PvPManager.Instance.PowerScore, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			PvPManager.Instance.setPowerScore(_pvpPowerScore);
		}
		int.TryParse(GUILayout.TextField(_pvpPowerScore.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _pvpPowerScore);
	}

	private void ProcessPvPTimeThisRank()
	{
		if (GUILayout.Button("pvp time\n" + GameManager.Instance.PlayerProfile.PvPTimeThisRank, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.PvPTimeThisRank = _pvpTimeThisRank;
		}
		int.TryParse(GUILayout.TextField(_pvpTimeThisRank.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _pvpTimeThisRank);
	}

	private void ProcessFreeMboxTime()
	{
		if (GUILayout.Button("free mbox", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameManager.Instance.PlayerProfile.FreeMboxTime += _freeMboxTime;
		}
		int.TryParse(GUILayout.TextField(_freeMboxTime.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _freeMboxTime);
	}

	private void ProcessPvPScore()
	{
		if (GUILayout.Button("PvP Score\n" + PvPManager.Instance.Score, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			PvPManager.Instance.setScore((int)_pvpScore);
		}
		float.TryParse(GUILayout.TextField(_pvpScore.ToString(), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)), out _pvpScore);
	}

	private void ProcessPvPUsePowerScore()
	{
		if (GUILayout.Button("use power score:" + ((!_isPvPUsePowerToSearch) ? "false" : "true"), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isPvPUsePowerToSearch = !_isPvPUsePowerToSearch;
		}
	}

	private void ProcessPvPForceCreateRoom()
	{
		if (GUILayout.Button("force create room:" + ((!_isForceToCreateRoom) ? "false" : "true"), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isForceToCreateRoom = !_isForceToCreateRoom;
		}
	}

	private void ProcessFinishQuest()
	{
		if (GUILayout.Button("Finish All Achievement Quset", GUILayout.Height(70f)))
		{
			foreach (MissionDataBase database in MissionManager.Instance.Databases)
			{
				foreach (MissionData value in database.Database.Values)
				{
					if (!string.IsNullOrEmpty(value.AchievementId) && value.AchievementId != "0")
					{
						GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(value.Id, true);
						GameManager.Instance.PlayerProfile.SetMissionGetRewardFlag(value.Id, false);
					}
				}
			}
		}
		if (!GUILayout.Button("Finish All Quset", GUILayout.Height(70f)))
		{
			return;
		}
		foreach (MissionDataBase database2 in MissionManager.Instance.Databases)
		{
			foreach (MissionData value2 in database2.Database.Values)
			{
				GameManager.Instance.PlayerProfile.SetMissionFinishedFlag(value2.Id, true);
				GameManager.Instance.PlayerProfile.SetMissionGetRewardFlag(value2.Id, false);
			}
		}
	}

	private void ProcessCloseCheatMenu()
	{
		GUI.color = Color.green;
		if (GUILayout.Button("Close Cheats", GUILayout.ExpandWidth(true), GUILayout.MinHeight(70f)))
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
		}
		GUI.color = Color.white;
	}

	private void ProcessOutput()
	{
		if (_outputIsOpen)
		{
			if (GUILayout.Button("Close Output", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_outputIsOpen = false;
				if (ConsoleManager.Instance != null)
				{
					ConsoleManager.Instance.CloseConsole();
				}
			}
		}
		else if (GUILayout.Button("Open Output", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_outputIsOpen = true;
			if (ConsoleManager.Instance != null)
			{
				ConsoleManager.Instance.OpenConsole();
				ConsoleManager.Instance.ActiveOutput = EW_OUTPUT_TYPE.DAMAGE;
				ConsoleManager.Instance.OutputToConsole("console is open", EW_OUTPUT_TYPE.MAX);
			}
		}
	}

	private void ProcessPromotion()
	{
		if (_forcePromotionState == 0)
		{
			if (GUILayout.Button("promotion: none", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_forcePromotionState = -1;
			}
		}
		else if (_forcePromotionState == -1)
		{
			if (GUILayout.Button("promotion: stop", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_forcePromotionState = 1;
			}
		}
		else if (GUILayout.Button("promotion: start", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_forcePromotionState = 0;
		}
	}

	private void ProcessTestTip()
	{
		if (_isTestLoadingTip)
		{
			if (GUILayout.Button("test tip:true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_isTestLoadingTip = false;
			}
		}
		else if (GUILayout.Button("test tip:false", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_isTestLoadingTip = true;
		}
	}

	private void ProcessShowHitInfo()
	{
		if (_disableHitInfo)
		{
			if (GUILayout.Button("Disable hit info: true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_disableHitInfo = false;
				if (CombatController.Instance != null)
				{
					CombatController.Instance.DisableSpawnEnemy = _disableHitInfo;
				}
			}
		}
		else if (GUILayout.Button("Show hit info: true", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_disableHitInfo = true;
			if (CombatController.Instance != null)
			{
				CombatController.Instance.DisableSpawnEnemy = _disableHitInfo;
			}
		}
	}

	private void ProcessShowFullScreenEffect()
	{
		if (_IsOpenFullScreenEffect)
		{
			if (GUILayout.Button("Disable FullScreen Effect", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				_IsOpenFullScreenEffect = false;
				if (CameraController.Inst() != null)
				{
					CameraController.Inst().IsFullScreenEffectEnabled = _IsOpenFullScreenEffect;
				}
			}
		}
		else if (GUILayout.Button("Show FullScreen Effect", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			_IsOpenFullScreenEffect = true;
			if (CameraController.Inst() != null)
			{
				CameraController.Inst().IsFullScreenEffectEnabled = _IsOpenFullScreenEffect;
			}
		}
	}

	private void ProcessPlayerDead()
	{
		if (GUILayout.Button("Kill Player", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatPlayerDead();
			}
		}
	}

	private void ProcessReducePlayerHp()
	{
		if (GUILayout.Button("- 10%HP", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)) && CombatController.Instance != null)
		{
			CombatController.Instance.ReducePlayerHp();
		}
	}

	private void ProcessMissionComplete()
	{
		if (GUILayout.Button("Mission Complete", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatMissionComplete();
			}
		}
	}

	private void ProcessTutorial()
	{
		if (GUILayout.Button("finish tutorial", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
			if (TutorialManager.Instance != null)
			{
				TutorialManager.CheatFinishTutorial();
				GameManager.Instance.DontSave = false;
				GameManager.Instance.SaveImmediately();
			}
		}
	}

	private void ProcessUnlockAll()
	{
		if (GUILayout.Button("Unlock All", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
			GameManager.Instance.CheatUnlockAllLevel();
			GameManager.Instance.DontSave = false;
			GameManager.Instance.SaveImmediately();
		}
	}

	private void ProcessCrash()
	{
		if (GUILayout.Button("Crash", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			if (CombatController.Instance != null)
			{
				CombatController.Instance.CheatCrash();
			}
			GameManager.Instance.CheatCrash();
		}
	}

	private void ProcessUICamera()
	{
		if (showUI)
		{
			if (GUILayout.Button("Hide UI", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				GameObject gameObject = GameObject.FindWithTag("UICamera");
				if (gameObject != null)
				{
					Camera component = gameObject.GetComponent<Camera>();
					component.cullingMask = 0;
					showUI = false;
				}
			}
		}
		else if (GUILayout.Button("Show UI", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameObject gameObject2 = GameObject.FindWithTag("UICamera");
			if (gameObject2 != null)
			{
				Camera component2 = gameObject2.GetComponent<Camera>();
				component2.cullingMask = 65536;
				showUI = true;
			}
		}
	}

	private void ProcessGameObjectPool()
	{
		if (GameObjectPool._disable)
		{
			if (GUILayout.Button("Object Pool Disable:  True", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
			{
				GameObjectPool._disable = false;
			}
		}
		else if (GUILayout.Button("Object Pool Disable:  False", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			GameObjectPool._disable = true;
		}
	}

	private void ProcessCheatMenuVisibility()
	{
		if (_cheatsMenuVisible)
		{
			return;
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.touches.Length > 0 && (Input.GetTouch(0).phase != TouchPhase.Ended || Input.GetTouch(0).phase != TouchPhase.Canceled))
#else
		if (EW2Touch.touches.Length > 0 && (EW2Touch.GetTouch(0).phase != TouchPhase.Ended || EW2Touch.GetTouch(0).phase != TouchPhase.Canceled))
#endif
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			Vector3 vector = Input.GetTouch(0).position;
#else
			Vector3 vector = EW2Touch.GetTouch(0).position;
#endif
			vector.y = (float)Screen.height - vector.y;
			float top = 0f;
			float left = 0f;
			Rect rect = new Rect(left, top, _openCheatMenuAreaWidth, _openCheatMenuAreaHeight);
			if (!(vector.x > rect.x) || !(vector.x < rect.x + rect.width) || !(vector.y > rect.y) || !(vector.y < rect.y + rect.height))
			{
				return;
			}
			_openCheatsMenuTimer += Time.deltaTime;
			if (_openCheatsMenuTimer > _openCheatsMenuTime)
			{
				_openCheatsMenuTimer = 0f;
				CheatMenuVisible = true;
				if (GameObject.Find("UIManager") != null)
				{
					GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = true;
				}
			}
		}
		else
		{
			_openCheatsMenuTimer = 0f;
		}
	}

	private void ProcessFPS()
	{
		_timeleft -= Time.deltaTime;
		_accum += Time.timeScale / Time.deltaTime;
		_frames++;
		if ((double)_timeleft <= 0.0)
		{
			float num = _accum / (float)_frames;
			_fpsText = string.Format("{0:F2} FPS", num);
			_timeleft = _updateInterval;
			_accum = 0f;
			_frames = 0;
		}
	}

	private void Update()
	{
		if (!AppManager._isStageBuild)
		{
			return;
		}
		ProcessCheatMenuVisibility();
		ProcessFPS();
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKey(KeyCode.Escape))
#else
		if (EW2Keys.GetKey(KeyCode.Escape))
#endif
		{
			CheatMenuVisible = false;
			if (GameObject.Find("UIManager") != null)
			{
				GameObject.Find("UIManager").GetComponent<UIManager>().blockInput = false;
			}
		}
	}

	private void ReportMemUsage()
	{
		GUILayout.BeginHorizontal();
		if (!_isStatWorking && GUILayout.Button("Stat", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			StartCoroutine(Stat());
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical();
		GUILayout.Label("All objects: " + _allObjectCount);
		GUILayout.Label("Mesh: " + _meshCount);
		GUILayout.Label("Texture 2D: " + _textureCount);
		GUILayout.Label("Anim Clip: " + _animCount);
		GUILayout.EndVertical();
	}

	private IEnumerator Stat()
	{
		_isStatWorking = true;
		Debug.Log("Object stat starts...");
		List<string> log = new List<string>();
		UnityEngine.Object[] objs = Resources.FindObjectsOfTypeAll(typeof(AnimationClip));
		WriteObjNamesToLog(objs, log, typeof(AnimationClip).Name);
		_animCount = Resources.FindObjectsOfTypeAll(typeof(AnimationClip)).Length;
		objs = null;
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(AssetBundle)), log, typeof(AssetBundle).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(AudioClip)), log, typeof(AudioClip).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(Component)), log, typeof(Component).Name);
		yield return null;
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(Flare)), log, typeof(Flare).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(Font)), log, typeof(Font).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(GameObject)), log, typeof(GameObject).Name);
		yield return null;
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(LightProbes)), log, typeof(LightProbes).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(Material)), log, typeof(Material).Name);
		yield return null;
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(UnityEngine.AI.NavMesh)), log, typeof(UnityEngine.AI.NavMesh).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(PhysicsMaterial)), log, typeof(PhysicsMaterial).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(QualitySettings)), log, typeof(QualitySettings).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(ScriptableObject)), log, typeof(ScriptableObject).Name);
		yield return null;
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(Shader)), log, typeof(Shader).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(TerrainData)), log, typeof(TerrainData).Name);
		WriteObjNamesToLog(Resources.FindObjectsOfTypeAll(typeof(TextAsset)), log, typeof(TextAsset).Name);
		objs = Resources.FindObjectsOfTypeAll(typeof(Texture)) as Texture[];
		WriteObjNamesToLog(objs, log, typeof(Texture).Name);
		_textureCount = objs.Length;
		objs = null;
		yield return null;
		yield return StartCoroutine(WriteMeshLog(log));
		_allObjectCount = Resources.FindObjectsOfTypeAll(typeof(UnityEngine.Object)).Length;
		yield return null;
		int count = 0;
		log.Insert(count++, "================ Start of object stat ============== No. " + fileCounter);
		log.Insert(count++, "All objects count: " + _allObjectCount);
		log.Insert(count++, "Mesh count: " + _meshCount);
		log.Insert(count++, "Texture count: " + _textureCount);
		log.Insert(count++, "Anim clip count: " + _animCount);
		log.Add("================ end of object stat ==============");
		try
		{
			string filePath = LogFilename;
			Debug.Log("Log will be written to file " + filePath);
			StreamWriter file = new StreamWriter(filePath);
			foreach (string s in log)
			{
				file.WriteLine(s);
			}
			file.Close();
			Debug.Log("Log file writing OK.");
			fileCounter++;
		}
		catch (Exception ex)
		{
			Exception e = ex;
			Console.WriteLine("Wrting log failed: " + e.Message);
		}
		_isStatWorking = false;
	}

	private void WriteObjNamesToLog(UnityEngine.Object[] objs, List<string> logList, string typeName)
	{
		List<string> list = new List<string>();
		foreach (UnityEngine.Object obj in objs)
		{
			if (obj != null)
			{
				list.Add(typeName + ": " + obj.name);
			}
		}
		list.Sort();
		logList.Add(string.Format("==== Type: {0}\t\tCount: {1} ====", typeName, list.Count));
		foreach (string item in list)
		{
			logList.Add(item);
		}
	}

	private IEnumerator WriteMeshLog(List<string> logList)
	{
		Mesh[] meshes = Resources.FindObjectsOfTypeAll(typeof(Mesh)) as Mesh[];
		_meshCount = meshes.Length;
		int skipCount = 0;
		List<string> nameList = new List<string>();
		Mesh[] array = meshes;
		foreach (Mesh m in array)
		{
			if (m == null || m.triangles == null)
			{
				skipCount++;
				continue;
			}
			string name = string.Format("Mesh name: {0,-30}\tTriangles: {1,6:d0}", m.name, m.triangles.Length / 3);
			nameList.Add(name);
		}
		logList.Add(string.Format("==== Type: Mesh\t\tCount: {0}, Null meshes skipped: {1} ====", nameList.Count, skipCount));
		nameList.Sort();
		foreach (string s in nameList)
		{
			logList.Add(s);
		}
		yield return null;
	}
}
