using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Glu.Plugins.ASocial;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class CombatController : MonoBehaviour
{
	public enum SpawnPointType
	{
		NORMAL = 0,
		WAVE_LIMITED = 1,
		FORCE_START_NEW_WAVE = 2,
		NUM_TIMER_TYPE = 3
	}

	public enum PlayerPrebType
	{
		EW_WARRIOR_DUAL = 0,
		EW_WARRIOR_HEAVY = 1
	}

	public enum MissionState
	{
		start = 0,
		success = 1,
		fail = 2
	}

	private const int ArenaWavesMaxCount = 5;

	private const int MAX_ENEMY_SWAPN_TRIGGER = 10;

	private const int MAX_SCENE = 3;

	private const int MAX_ENEMY_COUNT = 20;

	private const string ENEMY_TYPE_NORMAL = "enemy";

	private const string ENEMY_TYPE_BOSS = "boss";

	private const string ENEMY_TYPE_SPECIAL = "special";

	private const string ENEMY_TYPE_CRYSTAL = "crystal";

	private const float TIMER_LIMITED_ENTER_DOOR = 30f;

	private static CombatController _instance;

	private string _gangnanMusic = string.Empty;

	private int _crashHc;

	private float[] _damagePercentFromPlayer = new float[2];

	private int _deadPlayerCount;

	public static float BULLET_RANDOM_SEED;

	public static float PVP_RANDOM_BUFF_SEED;

	public SpriteText _reviveText;

	public SpriteText _reviveValue;

	public UIButton _reviveButton;

	private bool _isAddBossRushTime;

	private bool _isShowTimeUpWindow;

	[HideInInspector]
	public GameObject _crystalWallGroupCollide;

	private int _killButNotDieCount;

	private ArenaWaveGroupData[] _arenaWaveGroupdata = new ArenaWaveGroupData[5];

	private int[] _arenaWaveTimeLimitedArr = new int[5];

	public static float EnemyCommonScaleFactor = 2f;

	private GameObject _focus_obj;

	public EnemyList _enemyList;

	private EnemyManager _enemyManager;

	private GameObject _blockTextObj;

	private bool _blockTipStart;

	private Vector3 _tutorialBlockEnemyPos;

	public bool isMultiFailed;

	private bool _canUseGangnan;

	public GameObject _chargeUnlockTipText;

	public GameObject _hpTipText;

	public GameObject _rageTipText;

	public GameObject _hpTipArrow;

	public GameObject _rageTipArrow;

	private bool _inHpTip;

	private bool _inRageTip;

	private GameObject _hpTipObj;

	private GameObject _hpTipArrowObj;

	private GameObject _rageTipObj;

	private GameObject _rageTipArrowObj;

	private Camera _mainCamera;

	private Camera _uiCamera;

	public SpriteText _leaveMessage;

	private float _leaveTimer;

	public GameObject _scIconPrefab;

	public GameObject _elementPrefab;

	public GameObject _misssionTextPrefab;

	private SpriteText _missingText;

	public GameObject _levelUpPrefab;

	private GameObject _levelUpObj;

	private SpriteText _levelUpText;

	private bool _showLevelUpEffect;

	private GameObject _misssionObj;

	public ResurgeWindow _resureWindow;

	public CombatBag _combatBag;

	public PauseWindow _pauseWindow;

	public Joystick _joyStick;

	public ButtonInput _buttonInput;

	public static bool _inPause;

	private GameObject spawnPoint;

	public GameObject _playerspawn;

	private PhotonView _photonView;

	public HUD _hud;

	private GameObject _player;

	private PlayerWarrior _playerController;

	private UnityEngine.Object[] _terrains;

	public float FORCE_START_NEW_WAVE_TIMER = 20f;

	private bool[] _enemySpawnActive = new bool[30];

	private bool[] _enemySpawnCanActive = new bool[30];

	private GameObject[] _triggers = new GameObject[30];

	private GameObject[] _branchTriggers = new GameObject[30];

	private bool[] _branchEnemyHaveSpawned = new bool[30];

	private ArrayList spawnPoints_Normal = new ArrayList();

	private ArrayList spawnPoints_Boss = new ArrayList();

	private ArrayList spawnPoints_Special = new ArrayList();

	private GameObject[] _scenes = new GameObject[3];

	private GameObject[] _doors = new GameObject[2];

	private CombatConfig _combatConfig;

	private int _nextWaveId;

	private int _curMapId;

	private int _curWaveEnemyCount;

	private float _nextWaveWaitingTime;

	private float _lastWaveTime;

	private Wave _nextWave;

	private Wave _curWave;

	private MapData _map;

	public bool isShowingIAPPopUp;

	public bool isShowingRecommendedIAPPopUp;

	public bool isShowingGiveUpPopUp;

	public bool isShowingResurgeWindow;

	private GameObject[] mechanismArr = new GameObject[3];

	private GameObject[] collisionArr = new GameObject[3];

	private bool _canAddHp = true;

	private bool _canAddMana = true;

	private int _cameraFocusPlayerIdx;

	private bool _isOver;

	private bool _missionFinishInvoked;

	private float _beginTime;

	private float _lowerHpFlashTimer = 1.5f;

	private bool _disableSpawnEnemy;

	private float[] _timers = new float[4];

	private bool _pauseTimer;

	private Arrow _doorArrow;

	private bool _isSpawnEnemyEnabled = true;

	private bool _isArenaBattleStart;

	private bool _boxIsOpen;

	public RndPool<float> _bulletRndPool;

	private List<ActionController> _enemys = new List<ActionController>();

	public string[] _playerPrefabNames;

	[Late]
	public GameObject _playerDualPrefab;

	[HideInInspector]
	public string _playerDualPrefabId;

	[Late]
	public GameObject _playerPrefab;

	[HideInInspector]
	public string _playerPrefabId;

	private int _curr_pvp_round;

	private HardModeConf _hardModeConfData;

	private List<GameObject> _players = new List<GameObject>();

	private List<ActionController> _playerControllers = new List<ActionController>();

	private bool _isLevelStart;

	private bool _showPlayerIndicator;

	private bool _playerAcceptInput = true;

	private int _dragonCrystalWaveId;

	private bool _dragonCryStalFlag;

	private bool _dragonNomalEnemy;

	private bool _spawnOneCrystalFlag;

	private int _needMoreCrystal;

	private int _nextCrystalPos;

	private int FROM_NEXT = 3;

	private int FROM_SKILL = 2;

	private int FROM_INVENTORY = 1;

	private int _fromButton = 1;

	private bool _showChargeUnlock;

	public int _hpPotionAmount;

	public int _ragePotionAmount;

	private int _CameraCutSceneStep;

	public static CombatController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(CombatController)) as CombatController;
			}
			return _instance;
		}
	}

	public string GangnanMusic
	{
		set
		{
			_gangnanMusic = value;
		}
	}

	public float[] DamagePercentFromPlayer
	{
		get
		{
			return _damagePercentFromPlayer;
		}
		set
		{
			_damagePercentFromPlayer = value;
		}
	}

	public GameObject Focus_obj
	{
		get
		{
			return _focus_obj;
		}
	}

	public EnemyManager EnemyManager
	{
		get
		{
			return _enemyManager;
		}
	}

	public bool CanUseGangnan
	{
		get
		{
			return _canUseGangnan;
		}
		set
		{
			_canUseGangnan = value;
		}
	}

	public PhotonView PhotonView
	{
		get
		{
			if (_photonView == null)
			{
				_photonView = GetComponent<PhotonView>();
			}
			return _photonView;
		}
	}

	public PlayerWarrior PlayerController
	{
		get
		{
			return _playerController;
		}
		set
		{
			_playerController = value;
		}
	}

	public GameObject Player
	{
		get
		{
			return _player;
		}
	}

	public UnityEngine.Object[] Terrains
	{
		get
		{
			return _terrains;
		}
	}

	public int CameraFocusPlayerIdx
	{
		get
		{
			return _cameraFocusPlayerIdx;
		}
		set
		{
			_cameraFocusPlayerIdx = value;
		}
	}

	public bool MissionFinishInvoded
	{
		get
		{
			return _missionFinishInvoked;
		}
	}

	public bool DisableSpawnEnemy
	{
		set
		{
			_disableSpawnEnemy = value;
		}
	}

	public float[] Timers
	{
		get
		{
			return _timers;
		}
	}

	public bool IsArenaBattleStart
	{
		get
		{
			return _isArenaBattleStart;
		}
	}

	public bool BoxIsOpen
	{
		get
		{
			return _boxIsOpen;
		}
		set
		{
			_boxIsOpen = value;
		}
	}

	public List<ActionController> Enemys
	{
		get
		{
			return _enemys;
		}
	}

	public GameObject PlayerDualPrefab
	{
		get
		{
			if (_playerDualPrefab != null)
			{
				return _playerDualPrefab;
			}
			_playerDualPrefab = AssetId.Resolve(_playerDualPrefab, _playerDualPrefabId);
			return _playerDualPrefab;
		}
	}

	public GameObject PlayerPrefab
	{
		get
		{
			if (_playerPrefab != null)
			{
				return _playerPrefab;
			}
			_playerPrefab = AssetId.Resolve(_playerPrefab, _playerPrefabId);
			return _playerPrefab;
		}
	}

	public int CurPvpRound
	{
		get
		{
			return _curr_pvp_round;
		}
	}

	public HardModeConf HardModeConfData
	{
		get
		{
			return _hardModeConfData;
		}
	}

	public List<GameObject> Players
	{
		get
		{
			return _players;
		}
	}

	public List<ActionController> PlayerControllers
	{
		get
		{
			return _playerControllers;
		}
	}

	public bool IsLevelStart
	{
		get
		{
			return _isLevelStart;
		}
		set
		{
			_isLevelStart = value;
		}
	}

	public bool ShowPlayerIndicator
	{
		get
		{
			return _showPlayerIndicator;
		}
		set
		{
			_showPlayerIndicator = value;
		}
	}

	public bool PlayerAcceptInput
	{
		get
		{
			return _playerAcceptInput;
		}
		set
		{
			_playerAcceptInput = value;
			Debug.Log("Player accept input = " + _playerAcceptInput);
		}
	}

	public bool DragonNomalEnemy
	{
		get
		{
			return _dragonNomalEnemy;
		}
	}

	public int HpPotionCountMax
	{
		get
		{
			if (GameManager.Instance.LateGameConst.hpPotionCountMax == -1 || GameManager.Instance.LateGameConst.hpPotionCountMax > GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0))
			{
				return GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0);
			}
			return GameManager.Instance.LateGameConst.hpPotionCountMax;
		}
	}

	public int RagePotionCountMax
	{
		get
		{
			if (GameManager.Instance.LateGameConst.ragePotionCountMax == -1 || GameManager.Instance.LateGameConst.ragePotionCountMax > GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(1))
			{
				return GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(1);
			}
			return GameManager.Instance.LateGameConst.ragePotionCountMax;
		}
	}

	public void UseHcInGame(int hc)
	{
		_crashHc += hc;
		PlayerPrefs.SetInt("CrashHc", _crashHc);
		PlayerPrefs.Save();
	}

	public void ClearCrashHc()
	{
		_crashHc = 0;
		PlayerPrefs.SetInt("CrashHc", 0);
		PlayerPrefs.Save();
	}

	public void InitRevive()
	{
		_reviveText.Text = LanguageTextManager.GetString("IDS_BUTTON_REVIVE");
		_reviveValue.Text = "x5";
		_reviveButton.scriptWithMethodToInvoke = this;
		_reviveButton.methodToInvoke = "ReviveOther";
		_reviveButton.gameObject.SetActive(false);
	}

	public void ReviveOther()
	{
		int reviveHc = GameManager.Instance.PlayerProfile.GetReviveHc();
		if (reviveHc <= GameManager.Instance.PlayerProfile.CurrentHardCurrency)
		{
			_reviveButton.controlIsEnabled = false;
			SendDataReviveOther();
		}
		else
		{
			GoIAPPopup();
		}
	}

	public void SendDataReviveResult(bool result)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.name, GetType().FullName, "ReceiveDataReviveResult", result);
			packet.SendPacket(false);
		}
		else if (NetworkManager.Instance.IsPhotonEnabled)
		{
			PhotonView.RPC("ReceiveDataReviveResult", PhotonTargets.Others, result);
		}
	}

	public void SendDataReviveOther()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.name, GetType().FullName, "ReceiveDataOtherReviveSelf", string.Empty);
				packet.SendPacket(false);
			}
		}
		else if (NetworkManager.Instance.IsPhotonEnabled)
		{
			PhotonView.RPC("ReceiveDataOtherReviveSelf", PhotonTargets.Others, string.Empty);
		}
	}

	private void changeDeadPlayerCount(bool isAdd)
	{
		if (IsArenaLevel())
		{
			if (isAdd)
			{
				_deadPlayerCount++;
			}
			else
			{
				_deadPlayerCount--;
			}
			if (_deadPlayerCount == 2)
			{
				BossRushTimerController.Instance.pause();
				BossRushTimerController.Instance.hide();
			}
			else if (!BossRushTimerController.Instance.isFinish())
			{
				BossRushTimerController.Instance.resume();
				BossRushTimerController.Instance.show();
			}
		}
	}

	public void ShowReviveButton()
	{
		int reviveHc = GameManager.Instance.PlayerProfile.GetReviveHc();
		_reviveValue.Text = "x" + reviveHc;
		_reviveButton.gameObject.SetActive(true);
		if (NetworkManager.Instance.IsMultiplayerEnabled && GameManager.Instance.PlayerProfile.CurrentHardCurrency < reviveHc)
		{
			_reviveButton.controlIsEnabled = false;
		}
		else
		{
			_reviveButton.controlIsEnabled = true;
		}
	}

	public void HideReviveButton()
	{
		if ((bool)_reviveButton)
		{
			_reviveButton.gameObject.SetActive(false);
		}
	}

	public static void OnTutorialBlock(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		if (Instance != null)
		{
			Instance.StartTutorialBlock();
		}
	}

	public void StartTutorialBlock()
	{
		if (!TutorialManager.Instance.IsTutorialBlockFinish && GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			_canUseGangnan = false;
			TutorialManager.Instance.IsTutorialBlock = true;
			_joyStick.ReleaseMove();
			_playerController.ForceToIdleSP();
			GameManager.Instance.PlayerProfile.UnlockSkill("IDS_SKILL_DEFENSE");
			MessageController.Instance.ShowMessage("IDS_SKILL_UNLOCK_BLOCK");
		}
	}

	public void FinishTutorialBlock()
	{
		_canUseGangnan = true;
		OpenTutorialBlock();
		TutorialManager.Instance.IsTutorialBlockFinish = true;
		TutorialManager.Instance.IsTutorialBlock = false;
	}

	public void ShowBlockTip()
	{
		_blockTextObj = UnityEngine.Object.Instantiate(_chargeUnlockTipText) as GameObject;
		SpriteText component = _blockTextObj.transform.Find("Text").gameObject.GetComponent<SpriteText>();
		if (GamePadManager.Instance.GamePadEnabled)
		{
			component.Text = LanguageTextManager.GetString("IDS_TUTORIAL_USE_BLOCK_CONTROLER");
		}
		else
		{
			component.Text = LanguageTextManager.GetString("IDS_TUTORIAL_USE_BLOCK");
		}
		_buttonInput.ShowBlockArrow();
		_buttonInput.PlayParticle(ButtonInput.BUTTONID.SKILL2);
	}

	public void CloseBlockTip()
	{
		_buttonInput.DestroyBlockArrow();
		_buttonInput.StopPartilce();
		UnityEngine.Object.Destroy(_blockTextObj);
	}

	public void PressBlockButton()
	{
		if (TutorialManager.Instance.IsTutorialBlock)
		{
			Time.timeScale = 1f;
			CloseBlockTip();
			FinishTutorialBlock();
			_playerController.ForceToFireParry(_tutorialBlockEnemyPos);
		}
	}

	public void TutorialBlockReady(Vector3 enemyPos)
	{
		_tutorialBlockEnemyPos = enemyPos;
		if (!_blockTipStart)
		{
			_blockTipStart = true;
			ShowBlockTip();
			StartCoroutine(DoBlockPause(0.02f));
		}
	}

	private IEnumerator DoBlockPause(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Time.timeScale = 0f;
	}

	private void ClearCache()
	{
		Debug.Log("clear enemy list");
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			Enemy[] allEnemys = _enemyList._allEnemys;
			foreach (Enemy enemy in allEnemys)
			{
				enemy._prefab = null;
			}
		}
		Debug.Log("clear item list");
		GameManager.Instance.ClearItemList();
		Debug.Log("clear sound clip resource");
		SoundManager.Instance.ClearSoundClipResource();
		Debug.Log("clear cache");
		if (GameObjectPool.Instance != null)
		{
			GameObjectPool.Instance.ClearCache();
		}
	}

	private void OnDestroy()
	{
		_enemyManager = null;
		_enemys.Clear();
		_enemys = null;
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			Enemy[] allEnemys = _enemyList._allEnemys;
			foreach (Enemy enemy in allEnemys)
			{
				enemy._prefab = null;
			}
			_playerDualPrefab = null;
			_playerPrefab = null;
		}
		_instance = null;
		if (AppManager._isStageBuild)
		{
			CheatManager.ClearParticleManager();
		}
	}

	public void CheatNextWaveId(int waveId)
	{
		_nextWaveId = waveId;
		if (_nextWaveId < 0)
		{
			_nextWaveId = 0;
		}
		if (_nextWaveId >= _map._waveGroup.Length - 1)
		{
			_nextWaveId = _map._waveGroup.Length - 2;
		}
	}

	public void CheatAddSeconds(int addSeconds)
	{
		_timers[1] += addSeconds;
	}

	public void CheatSuperManHalf(bool superman)
	{
		if (_playerController != null)
		{
			if (superman)
			{
				_playerController.SetActionSwitchFlag(4);
			}
			else
			{
				_playerController.ClearActionSwitchFlag(4);
			}
		}
	}

	public void CheatSuperMan(bool superman)
	{
		if (_playerController != null)
		{
			if (superman)
			{
				_playerController.SetActionSwitchFlag(2);
				_playerController.ClearActionSwitchFlag(3);
			}
			else
			{
				_playerController.ClearActionSwitchFlag(2);
				_playerController.ClearActionSwitchFlag(3);
			}
		}
	}

	public void CheatSuperMan2(bool superman)
	{
		if (_playerController != null)
		{
			if (superman)
			{
				_playerController.SetActionSwitchFlag(3);
				_playerController.ClearActionSwitchFlag(2);
			}
			else
			{
				_playerController.ClearActionSwitchFlag(3);
				_playerController.ClearActionSwitchFlag(2);
			}
		}
	}

	public void CheatDontReduceEnergy(bool dontReduce)
	{
		if (_playerController != null)
		{
			if (dontReduce)
			{
				_playerController.SetActionSwitchFlag(13);
			}
			else
			{
				_playerController.ClearActionSwitchFlag(13);
			}
		}
	}

	public void CheatSpawnOneEnemy(string enemyId)
	{
		if (GameManager.Instance.EnemyManager[enemyId] != null && _playerController != null)
		{
			StartCoroutine(SpawnOneEnemy(enemyId, "cheat enemy", _playerController.gameObject.transform.position + new Vector3(1f, 1f, 0f), Quaternion.identity, 0f));
			_curWaveEnemyCount++;
		}
	}

	public void CheatKillOneEnemy()
	{
		foreach (ActionController enemy in Enemys)
		{
			if (enemy.KillSelf())
			{
				break;
			}
		}
	}

	public void CheatDropItem(string itemId)
	{
		if (_playerController != null)
		{
			Vector3 vector = new Vector3(0f, 1f, 0f);
			vector.x = UnityEngine.Random.Range(-1, 1);
			vector.z = UnityEngine.Random.Range(-1, 1);
			LootManager.GenerateLoot(itemId, _playerController.gameObject.transform.position + vector);
		}
	}

	public void SetHudState(HudState hudState)
	{
		_hud.SetHudState(hudState);
		_buttonInput.SetHudState(hudState);
	}

	private void Awake()
	{
		_enemyManager = new EnemyManager(_enemyList);
		_instance = this;
		_inPause = false;
		_leaveMessage.Hide(true);
		_leaveTimer = -1f;
		if (GameManager.Instance != null)
		{
			_combatConfig = GameManager.Instance.CombatConfig;
			LevelEnemyCacheConfig levelCacheEnemyCfg = GameManager.Instance._levelCacheEnemyCfg;
			GameManager.Instance.CurrlevelCacheEnemyData = null;
			for (int i = 0; i < levelCacheEnemyCfg._dataTable.Length; i++)
			{
				if (levelCacheEnemyCfg._dataTable[i]._levelId.Equals(_combatConfig._level._levelId))
				{
					GameManager.Instance.CurrlevelCacheEnemyData = levelCacheEnemyCfg._dataTable[i];
					break;
				}
			}
		}
		if (NetworkManager.Instance.IsPhotonEnabled)
		{
			PhotonView.viewID = 2;
			base.GetComponent<NetworkView>().enabled = false;
		}
		spawnPoint = GameObject.Find("/pool_spawn_point");
		_playerspawn = GameObject.Find("playerspawn");
	}

	private void Start()
	{
		GameManager.Instance.NeedTryShowFailRecommendInStore = false;
		InitRevive();
		if (!GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE"))
		{
			_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL2, false);
		}
		if (!GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
		{
			_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL3, false);
		}
		_mainCamera = Camera.main;
		_uiCamera = UIManager.mainCamera;
		StartGame();
		if (AppManager._isStageBuild)
		{
			CheatManager.SetParticleManager();
		}
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			PvPManager.Instance.CurRound = 0;
		}
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				if (!GameManager.Instance.LateGameConst.IsTransferDataInLoading)
				{
					NetworkManager.Instance.TransferDataEnabled(true);
				}
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, PGSNetworkManager.Instance.name, PGSNetworkManager.Instance.gameObject.GetComponent<PGSNetworkManager>().GetType().FullName, "OnNetworkPlayerLoadedInLevel");
				packet.SendPacket(false);
				PGSNetworkManager.Instance.OnNetworkPlayerLoadedInLevel(packet);
				StartCoroutine(DoWaitingForOthers());
			}
			else
			{
				Begin();
			}
			return;
		}
		if (!NetworkManager.Instance.IsMultiplayerEnabled)
		{
			Begin();
			return;
		}
		if (!GameManager.Instance.LateGameConst.IsTransferDataInLoading)
		{
			NetworkManager.Instance.TransferDataEnabled(true);
		}
		if (NetworkManager.Instance.IsPhotonEnabled)
		{
			NetworkManager.Instance.PhotonView.RPC("OnRPCLoadLevelFinish", PhotonTargets.AllBuffered, true);
		}
		else
		{
			NetworkManager.Instance.GetComponent<NetworkView>().RPC("OnRPCLoadLevelFinishUnity", RPCMode.AllBuffered, true);
			Debug.Log("send OnRPCLoadLevelFinishUnity");
		}
		StartCoroutine(DoWaitingForOthers());
	}

	private IEnumerator DoWaitingForOthers()
	{
		if (IsArenaLevel())
		{
			CameraController.Inst().IsCameraArenaEnabled = true;
		}
		if (PGSNetworkManager.UsingPGS)
		{
			while (PlayGameServices.Participants.Count != PGSNetworkManager.Instance.LoadedPlayersCount)
			{
				yield return new EW2U4WaitForSeconds(0.1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			}
			Logger.logError(LOG_TYPE.Normal, "DoWaitingForOthers()");
			GameManager.Instance._sceneManager._isMultiplayerLoaded = true;
			Begin();
		}
		else if ((NetworkManager.Instance.IsPhotonEnabled && PhotonNetwork.playerList.Length == NetworkManager.Instance.LoadLevelSuccessPlayerList.Count) || NetworkManager.Instance.LoadLevelSuccessPlayerList_Unity.Count == Network.connections.Length + 1)
		{
			Logger.log(LOG_TYPE.PvPBattle, "Ready to begin");
			GameManager.Instance._sceneManager._isMultiplayerLoaded = true;
			Begin();
		}
		else
		{
			yield return new EW2U4WaitForSeconds(0.2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			yield return StartCoroutine(DoWaitingForOthers());
		}
	}

	public void EnemyDeadAddXp(int xp)
	{
		if (_playerController != null && _playerController.HitPoint > 0f && GameManager.Instance != null)
		{
			if (PromotionManager.Instance.XPPromotion.isInTime())
			{
				xp = PromotionManager.Instance.XPPromotion.scaleInt(xp);
			}
			GameManager.Instance.PlayerProfile.AddXP(xp);
			ShowFloatUpPickupXp(xp);
		}
	}

	private void StartGame()
	{
		if (GameManager.Instance != null)
		{
			if (_hud != null)
			{
				_hud.SetLevelText(GameManager.Instance.PlayerProfile.CurrentLevel.ToString());
				_hud.SetXpPrecent(GameManager.Instance.PlayerProfile.CurrentXpPercent);
			}
			PlayerProfile playerProfile = GameManager.Instance.PlayerProfile;
			playerProfile.OnLevelUp = (Action<int>)Delegate.Combine(playerProfile.OnLevelUp, new Action<int>(OnLevelUp));
			PlayerProfile playerProfile2 = GameManager.Instance.PlayerProfile;
			playerProfile2.OnXpPerCentChange = (Action<float>)Delegate.Combine(playerProfile2.OnXpPerCentChange, new Action<float>(OnXpPercentChange));
		}
		CameraController cameraController = UnityEngine.Object.FindFirstObjectByType(typeof(CameraController)) as CameraController;
		if (cameraController != null && _playerspawn != null)
		{
			cameraController.SetTarget(_playerspawn.transform);
		}
		if (PGSNetworkManager.UsingPGS)
		{
			Logger.log(LOG_TYPE.Normal, "Participant's IDX = " + PGSNetworkManager.Instance.LocalParticipant.ParticipantIndex);
			Instance.CameraFocusPlayerIdx = PGSNetworkManager.Instance.LocalParticipant.ParticipantIndex;
		}
		else
		{
			Instance.CameraFocusPlayerIdx = NetworkManager.Instance.NID;
		}
	}

	public void OnPlayerHPChange(int nid, float percent, float oldPercent)
	{
		if (!(_hud != null))
		{
			return;
		}
		if (percent <= 0f && oldPercent > 0f)
		{
			changeDeadPlayerCount(true);
		}
		else if (percent > 0f && oldPercent <= 0f)
		{
			changeDeadPlayerCount(false);
		}
		_hud.changeHpValue(nid, percent);
		if (PGSNetworkManager.UsingPGS)
		{
			if (nid != NetworkManager.Instance.NID)
			{
				return;
			}
		}
		else if (nid != NetworkManager.Instance.NID)
		{
			return;
		}
		if (percent < oldPercent)
		{
			_hud.HeadFlash(true);
		}
		if (oldPercent - percent > GameManager.Instance.LateGameConst.FlashValue || percent < GameManager.Instance.LateGameConst.FlashValue2)
		{
			_hud.FrameFlash(true);
		}
		if (!GameManager.Instance.PlayerProfile.TutorialTip.ContainsKey("HP_TIP") && GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay && TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish && !_isOver && !_resureWindow.IsShowing() && percent > 0.02f && percent <= GameManager.Instance.LateGameConst.HpTipValue && !_inRageTip)
		{
			GameManager.Instance.PlayerProfile.TutorialTip.Add("HP_TIP", 1);
			StartHpTip();
		}
	}

	public void OnPowerPointChange(int nid, float percent)
	{
		if (_hud != null)
		{
			_hud.changeEnergyValue(nid, percent);
			if (!GameManager.Instance.PlayerProfile.TutorialTip.ContainsKey("RAGE_TIP") && GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay && TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish && !_isOver && !_resureWindow.IsShowing() && percent <= GameManager.Instance.LateGameConst.RageTipValue && !_inHpTip)
			{
				GameManager.Instance.PlayerProfile.TutorialTip.Add("RAGE_TIP", 1);
				StartCoroutine(ReadyRageTip());
			}
		}
	}

	public void OnStaminaPointChange(int nid, float percent)
	{
		if (NetworkManager.Instance.IsPVPEnabled && _hud != null)
		{
			_hud.SetXpPrecent(percent);
		}
	}

	private void ChangeInputButton(bool active, bool hpTip)
	{
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL1, active);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL2, active);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL3, active);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.ATTACK, active);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.PAUSE, active);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.BAG, active);
		if (hpTip)
		{
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.POWER2, active);
		}
		else
		{
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.POWER, active);
		}
		if (active)
		{
			if (_playerController.DanceIsCD && _playerController.DanceIsCD)
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SPECIAL, active);
			}
		}
		else if (_playerController.DanceIsCD)
		{
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.SPECIAL, active);
		}
	}

	private void StartHpTip()
	{
		_hpTipArrowObj = UnityEngine.Object.Instantiate(_hpTipArrow) as GameObject;
		_hpTipObj = UnityEngine.Object.Instantiate(_hpTipText) as GameObject;
		SpriteText component = _hpTipObj.transform.Find("Text").gameObject.GetComponent<SpriteText>();
		if (GamePadManager.Instance.GamePadEnabled)
		{
			component.Text = LanguageTextManager.GetString("IDS_HP_TIP_CONTROLER");
		}
		else
		{
			component.Text = LanguageTextManager.GetString("IDS_HP_TIP");
		}
		_inHpTip = true;
		ChangeInputButton(false, true);
		HomeStatesBarController.Instance.DisableBuyButton();
		Time.timeScale = 0f;
	}

	private void FinishHpTip()
	{
		Time.timeScale = 1f;
		_inHpTip = false;
		UnityEngine.Object.Destroy(_hpTipObj);
		UnityEngine.Object.Destroy(_hpTipArrowObj);
		ChangeInputButton(true, true);
		HomeStatesBarController.Instance.EnableBuyButton();
	}

	private IEnumerator ReadyRageTip()
	{
		yield return new EW2U4WaitForSeconds(3f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (_isOver || _resureWindow.IsShowing())
		{
			FinishRageTip();
		}
		else
		{
			StartRageTip();
		}
	}

	private void StartRageTip()
	{
		_rageTipArrowObj = UnityEngine.Object.Instantiate(_rageTipArrow) as GameObject;
		_rageTipObj = UnityEngine.Object.Instantiate(_rageTipText) as GameObject;
		SpriteText component = _rageTipObj.transform.Find("Text").gameObject.GetComponent<SpriteText>();
		if (GamePadManager.Instance.GamePadEnabled)
		{
			component.Text = LanguageTextManager.GetString("IDS_RAGE_TIP_CONTROLER");
		}
		else
		{
			component.Text = LanguageTextManager.GetString("IDS_RAGE_TIP");
		}
		Time.timeScale = 0f;
		_inRageTip = true;
		ChangeInputButton(false, false);
		HomeStatesBarController.Instance.DisableBuyButton();
	}

	private void FinishRageTip()
	{
		_inRageTip = false;
		Time.timeScale = 1f;
		if (_rageTipObj != null)
		{
			UnityEngine.Object.Destroy(_rageTipObj);
		}
		if (_rageTipArrowObj != null)
		{
			UnityEngine.Object.Destroy(_rageTipArrowObj);
		}
		ChangeInputButton(true, false);
		HomeStatesBarController.Instance.EnableBuyButton();
	}

	public void OnLevelUp(int level)
	{
		if (_hud != null)
		{
			_hud.SetLevelText(level.ToString());
			SoundManager.Instance.PlaySoundEffect("warrior_levelup");
		}
		CheckSkillState();
		CheckDungeonUnlock();
		_showLevelUpEffect = true;
	}

	public void DoLevelUpEffect()
	{
		StartCoroutine(OnLevelUpEffect());
	}

	private IEnumerator OnLevelUpEffect()
	{
		yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (_levelUpObj == null)
		{
			_levelUpObj = UnityEngine.Object.Instantiate(_levelUpPrefab) as GameObject;
			_levelUpText = _levelUpObj.transform.Find("Text").gameObject.GetComponent<SpriteText>();
			_levelUpText.Text = LanguageTextManager.GetString("IDS_LEVEL_UP_BIG");
			UIPanel panel = _levelUpObj.GetComponent<UIPanel>();
			panel.BringIn();
			MessageController.Instance.HideMessageBar();
			yield return new EW2U4WaitForSeconds(2.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			MessageController.Instance.ShowMessageBar();
			MessageController.Instance.ShowMessage("IDS_LEVELUP", GameManager.Instance.PlayerProfile.CurrentLevel);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			UnityEngine.Object.Destroy(_levelUpObj);
			_levelUpObj = null;
		}
	}

	public void CheckDungeonUnlock()
	{
		TowerData[] dataTable = GameManager.Instance._towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._isDungeon && GameManager.Instance.PlayerProfile.CurrentLevel >= towerData._unlockLevel)
			{
				GameManager.Instance.PlayerProfile.UnlockTower(towerData._towerId);
			}
		}
	}

	public void OnSetNickNameText(int nid, string nickName)
	{
		if (_hud != null)
		{
			_hud.SetNickNameText(nid, nickName);
		}
	}

	public void OnSetDetailInfo(int nid)
	{
		if (_hud != null)
		{
			_hud.SetDetailInfo(nid);
		}
	}

	public void OnXpPercentChange(float percent)
	{
		if (_hud != null)
		{
			_hud.SetXpPrecent(percent);
		}
	}

	private void SpawnPlayer()
	{
		Logger.log(LOG_TYPE.Normal, "SpawnPlayer()");
		Quaternion quaternion = Quaternion.identity;
		SpawnPointInfo component = _playerspawn.GetComponent<SpawnPointInfo>();
		if ((bool)component)
		{
			quaternion = EW2U4Xf.AngleAxis(component._spawnFaceToAngle, Vector3.up);
		}
		Logger.log(LOG_TYPE.Normal, "SpawnPlayer() rotation = " + quaternion);
		Vector3 vector = Vector3.zero;
		if (_playerspawn != null)
		{
			vector = _playerspawn.transform.position;
			if (NetworkManager.Instance != null && NetworkManager.Instance.IsMultiplayerEnabled)
			{
				Transform child = _playerspawn.transform.GetChild(NetworkManager.Instance.NID);
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					SpawnPointInfo component2 = child.GetComponent<SpawnPointInfo>();
					if ((bool)component2)
					{
						quaternion = EW2U4Xf.AngleAxis(component2._spawnFaceToAngle, Vector3.up);
					}
				}
				vector = child.position;
			}
			if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Transform child2 = _playerspawn.transform.GetChild(PGSNetworkManager.Instance.LocalParticipant.ParticipantIndex);
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					SpawnPointInfo component3 = child2.GetComponent<SpawnPointInfo>();
					if ((bool)component3)
					{
						quaternion = EW2U4Xf.AngleAxis(component3._spawnFaceToAngle, Vector3.up);
					}
				}
				vector = child2.position;
				Logger.log(LOG_TYPE.Normal, "spawnPOS = " + vector);
			}
		}
		if (GameManager.Instance._playerWithDual)
		{
			_player = GameManager.Instance.InstanceObject(PlayerDualPrefab, vector, quaternion);
		}
		else
		{
			_player = GameManager.Instance.InstanceObject(PlayerPrefab, vector, quaternion);
		}
		if (_hud != null)
		{
			for (int i = 0; i < NetworkManager.Instance.PlayerCounts; i++)
			{
				_hud.setHpValue(i, 1f);
				_hud.setEnergyValue(i, 1f);
			}
		}
	}

	public void Begin()
	{
		if (GameManager.Instance.IsHardMode)
		{
			TowerData towerData = GameManager.Instance.GetTowerData(GameManager.Instance.SelectedTowerId);
			_hardModeConfData = towerData._hardModeConf;
		}
		ClearCrashHc();
		_canUseGangnan = true;
		_levelUpObj = null;
		_killButNotDieCount = 0;
		_isShowTimeUpWindow = false;
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			if (!GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE") && GameManager.Instance.SelectedStageId == "tower_01_level_04_normal")
			{
				StartCoroutine(CheckChargeSkillUnlock(8f));
			}
			GameManager.Instance.FromMultiPlayer = false;
		}
		else
		{
			bool useGameCenter = NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE;
			if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
			{
				FlurryManager.Instance.SendEvent_Network("wifi", useGameCenter);
			}
			else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
			{
				FlurryManager.Instance.SendEvent_Network("3g", useGameCenter);
			}
			FlurryManager.Instance.SendEvent_MultiplayerStart(GameManager.Instance.SelectedStageId);
			GameManager.Instance.FromMultiPlayer = true;
		}
		GameManager.Instance.PlayerProfile.ResetTutorialTip();
		GameManager.Instance.BackToLevelSelect = false;
		FlurryManager.Instance.SendEvent_FloorStart(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId);
		_beginTime = Time.realtimeSinceStartup;
		_missionFinishInvoked = false;
		StartCoroutine(DelayPlayerAnimation(0.5f, 1.5f, _misssionTextPrefab, MissionState.start));
		TutorialManager.Instance.BeginTutorial();
		GameManager.Instance.PlayerProfile.TempInventory.Inventory.Clear();
		_boxIsOpen = false;
		CheckSkillState();
		_hpPotionAmount = HpPotionCountMax;
		_ragePotionAmount = RagePotionCountMax;
		CheckDrugCount();
		if (!GameObjectPool._disable)
		{
			SpawnArrowToPool();
			SpawnBloodBarToPool();
			SpawnMonsterNameToPool();
			SpawnCoinToPool();
		}
		SpawnAllEnemyToPool();
		if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			SpawnAllNetworkComponetToPool();
		}
		if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode)
		{
			SpawnAllNetworkComponetToPool();
		}
		_scenes[0] = GameObject.Find("/scene_0");
		_scenes[1] = GameObject.Find("/scene_1");
		_scenes[2] = GameObject.Find("/scene_2");
		mechanismArr[0] = GameObject.Find("mechanism/scene00");
		mechanismArr[1] = GameObject.Find("mechanism/scene01");
		mechanismArr[2] = GameObject.Find("mechanism/scene02");
		collisionArr[0] = GameObject.Find("collision/c_0");
		collisionArr[1] = GameObject.Find("collision/c_1");
		collisionArr[2] = GameObject.Find("collision/c_2");
		OnActiveMechanismInArea(0);
		OnActiveCollisionInArea(0);
		_crystalWallGroupCollide = GameObject.Find("crystal_wall_group");
		if (_crystalWallGroupCollide != null)
		{
			_crystalWallGroupCollide.SetActive(false);
		}
		_terrains = UnityEngine.Object.FindObjectsByType(typeof(terrainLighting), UnityEngine.FindObjectsInactive.Exclude, UnityEngine.FindObjectsSortMode.InstanceID);
		FindAllTriggers();
		for (int i = 0; i < 30; i++)
		{
			_enemySpawnCanActive[i] = false;
			_enemySpawnActive[i] = false;
			_branchEnemyHaveSpawned[i] = false;
			if (_triggers[i] != null)
			{
				_triggers[i].GetComponent<BoxCollider>().enabled = false;
			}
		}
		GameObject[] array = GameObject.FindGameObjectsWithTag("gate");
		_doors = new GameObject[array.Length];
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Trigger componentInChildren = gameObject.GetComponentInChildrenU4<Trigger>();
			_doors[componentInChildren.TriggerId] = gameObject;
		}
		EnterMap(0);
		SpawnPlayer();
		_enemySpawnCanActive[0] = true;
		if ((bool)_triggers[0])
		{
			_triggers[0].GetComponent<BoxCollider>().enabled = true;
		}
		else
		{
			_isSpawnEnemyEnabled = false;
		}
		_lastWaveTime = 0f;
		if (NetworkManager.Instance != null && NetworkManager.Instance.IsMultiplayerEnabled && !NetworkManager.Instance._isServer)
		{
			_isSpawnEnemyEnabled = false;
		}
		if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode && !PGSNetworkManager.Instance.IsServer)
		{
			_isSpawnEnemyEnabled = false;
		}
		_buttonInput.ConnectionFunction(HandlePowerButton);
		GameManager.Instance.ResetScoreCounter();
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			BULLET_RANDOM_SEED = Time.realtimeSinceStartup;
		}
		_bulletRndPool = new RndPool<float>((long)BULLET_RANDOM_SEED, 1000, 0f, 1f);
		DotManager.Instance.ResetDotArray();
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			_isArenaBattleStart = true;
			_isSpawnEnemyEnabled = false;
			BULLET_RANDOM_SEED = Time.realtimeSinceStartup;
		}
		if (IsDragonLevel())
		{
			StartCoroutine(DelaySpawnDragon(3f));
			PlayerAcceptInput = false;
		}
		else if (IsArenaLevel() && !NetworkManager.Instance.IsPVPEnabled)
		{
			PlayerAcceptInput = false;
			preProcessArenaGroupWaveData();
			CameraController.Inst().IsCameraArenaEnabled = true;
			StartCoroutine(DelayBeginAreaBattle(5f));
			if (PGSNetworkManager.UsingPGS)
			{
				if (PGSNetworkManager.Instance.IsMultiplayerMode)
				{
					BossRushTimerController.Instance.ShouldRun = PGSNetworkManager.Instance.IsServer;
					_deadPlayerCount = 0;
				}
				else
				{
					BossRushTimerController.Instance.ShouldRun = true;
				}
			}
			else if (NetworkManager.Instance.IsMultiplayerEnabled)
			{
				BossRushTimerController.Instance.ShouldRun = NetworkManager.Instance._isServer;
				_deadPlayerCount = 0;
			}
			else
			{
				BossRushTimerController.Instance.ShouldRun = true;
			}
		}
		else if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
		{
			GameObject gameObject2 = GameObject.Find("pvptimer");
			if ((bool)gameObject2)
			{
				PvPManager.Instance.timerPVP = gameObject2.GetComponent<TimerController>();
			}
			PvPManager.Instance.timerPVP.curTime = (int)PvPManager.Instance.getPvPData(GameManager.Instance.SelectedStageId)._roundTime + 1;
			PvPManager.Instance.CurRound = 1;
			if (!NetworkManager.IsMasterClient)
			{
				PvPManager.Instance.timerPVP._networkFlag = TimerController.NetworkFlag.recevier;
			}
			else
			{
				PvPManager.Instance.timerPVP._networkFlag = TimerController.NetworkFlag.sender;
			}
			GameObject gameObject3 = GameObject.Find("cameraFocus");
			CameraController.Inst().SetTarget(gameObject3.transform);
			PlayerAcceptInput = false;
			ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 0, "cameraFocus", "OnPVPLookAtBegin");
		}
		if (TutorialManager.Instance.IsTutorialLevel)
		{
			PluginManager.Instance.ShowPlayHaven(PluginManager.Instance._PlayHavenPlacementTutorialStart);
		}
		BossRushTimerController.Instance.hide();
		if (GamePadManager.Instance.GamePadEnabled)
		{
			StartCoroutine(ShowGamepadInstruction());
		}
		_isLevelStart = true;
		_isOver = false;
	}

	private IEnumerator ShowGamepadInstruction()
	{
		yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (GamepadInstructionController.Instance != null)
		{
			GamepadInstructionController.Instance.Show(false);
		}
	}

	public void PlayerCannotInput(float time)
	{
		StartCoroutine(CannotAcceptInput(time));
	}

	private IEnumerator CannotAcceptInput(float time)
	{
		PlayerAcceptInput = false;
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		PlayerAcceptInput = true;
	}

	private void HandlePowerButton(bool isPress, ButtonInput.BUTTONID id)
	{
		if (!(_playerController != null) || !isPress || !_playerController.IsAlive)
		{
			return;
		}
		switch (id)
		{
		case ButtonInput.BUTTONID.POWER:
		case ButtonInput.BUTTONID.POWER2:
		{
			if (id == ButtonInput.BUTTONID.POWER)
			{
				if (_inHpTip)
				{
					FinishHpTip();
				}
			}
			else if (_inRageTip)
			{
				FinishRageTip();
			}
			int num = 0;
			int num2 = 0;
			if (id == ButtonInput.BUTTONID.POWER)
			{
				if (!(_playerController.GetHpPercent() < 1f) || !_canAddHp)
				{
					break;
				}
				num = 0;
				num2 = 1;
				PluginManager.Instance.trackInMissionAction("Health_Potion_Used");
			}
			else
			{
				if (!(_playerController.GetManaPerCent() < 1f) || !_canAddMana)
				{
					break;
				}
				num = 1;
				num2 = 2;
				PluginManager.Instance.trackInMissionAction("Rage_Potion_Used");
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					PluginManager.Instance.trackPvPPotion();
				}
			}
			int num3 = 0;
			switch (num)
			{
			case 0:
				num3 = _hpPotionAmount;
				break;
			case 1:
				num3 = _ragePotionAmount;
				break;
			}
			if (num3 > 0)
			{
				GameManager.Instance.PlayerProfile.PlayerInventory.ChangeDrugCount(num, -1);
				switch (num)
				{
				case 0:
					_hpPotionAmount--;
					break;
				case 1:
					_ragePotionAmount--;
					break;
				}
				_buttonInput.SetHCIconState(num, num3 > 1);
			}
			else
			{
				if (GameManager.Instance.PlayerProfile.CurrentHardCurrency < num2)
				{
					if (!NetworkManager.Instance.IsMultiplayerEnabled)
					{
						GoIAPPopup();
					}
					break;
				}
				GWalletHelper.SubtractCurrency(num2, "DEBIT_IN_APP_PURCHASE", "HandlePower");
				UseHcInGame(num2);
				int playerCount = GameManager.Instance.GetPlayerCount();
				switch (id)
				{
				case ButtonInput.BUTTONID.POWER:
					PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_IN_GAME, PluginManager.HcConsumeType2.health, num2, playerCount);
					break;
				case ButtonInput.BUTTONID.POWER2:
					PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_IN_GAME, PluginManager.HcConsumeType2.rage, num2, playerCount);
					break;
				}
			}
			if (id == ButtonInput.BUTTONID.POWER)
			{
				_playerController.UsePotionAddHitPoint();
				SoundManager.Instance.PlaySoundEffect("warrior_use_potion");
				_canAddHp = false;
				StartCoroutine(DelayTimerAddHp(2f));
				FlurryManager.Instance.SendEvent_UseHealth(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId);
				break;
			}
			_playerController.UsePotionAddMana();
			SoundManager.Instance.PlaySoundEffect("warrior_use_potion");
			_canAddMana = false;
			StartCoroutine(DelayTimerAddMana(2f));
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_buttonInput.btns[6].controlIsEnabled = false;
			}
			FlurryManager.Instance.SendEvent_UseRage(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId);
			break;
		}
		case ButtonInput.BUTTONID.BAG:
		case ButtonInput.BUTTONID.PAUSE:
			if (!_pauseWindow.IsShowing())
			{
				Pause();
				SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			}
			break;
		}
	}

	private IEnumerator DelayTimerAddHp(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_canAddHp = true;
	}

	private IEnumerator DelayTimerAddMana(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_canAddMana = true;
	}

	public void GoIAPPopup()
	{
		isShowingIAPPopUp = true;
		Pause();
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "DoBuy";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "DoClosePopup";
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_POPUP_BU_HC_ANDROID"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	private void DoBuy()
	{
		PopupManager.Instance.Close();
		IAPManager.Instance.ShowIapPurchaseConfirmHc();
	}

	private void DoClosePopup()
	{
		isShowingIAPPopUp = false;
		PopupManager.Instance.Close();
	}

	private void OpenCombatBag()
	{
	}

	private void EnterMap(int mapId)
	{
		_curMapId = mapId;
		_nextWaveId = 0;
		_curWaveEnemyCount = 0;
		_map = _combatConfig._map[_curMapId];
		_nextWaveWaitingTime = -1f;
	}

	private void FindAllTriggers()
	{
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 10; j++)
			{
				string text = "trigger_" + j;
				Transform transform = _scenes[i].transform.Find(text);
				if (transform == null)
				{
					Logger.log(LOG_TYPE.CombatController, "sceneId:" + i + " triggerId:" + j + " is null");
				}
				else
				{
					_triggers[j + i * 10] = transform.gameObject;
				}
				text = "b_trigger_" + j;
				transform = _scenes[i].transform.Find(text);
				if (transform == null)
				{
					Logger.log(LOG_TYPE.CombatController, "sceneId:" + i + "b_triggerId:" + j + " is null");
				}
				else
				{
					_branchTriggers[j + i * 10] = transform.gameObject;
				}
			}
		}
	}

	public static void EnemySpawnTrigger(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		if (Instance._enemySpawnCanActive[triggerId])
		{
			Instance._enemySpawnActive[triggerId] = true;
			return;
		}
		me.isTrigger = true;
		me.enabled = true;
	}

	public static void BranchEnemySpawnTrigger(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		if (!Instance._disableSpawnEnemy && !Instance.IsDragonLevel() && !Instance.IsArenaLevel() && !Instance._branchEnemyHaveSpawned[triggerId])
		{
			Instance._branchEnemyHaveSpawned[triggerId] = true;
			Instance.SpawnOneWaveBranchEnemy(triggerId);
		}
	}

	public static void ActiveMechanismTrigger(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		Mechanism componentInChildren = me.gameObject.GetComponentInChildrenU4<Mechanism>();
		switch (state)
		{
		case TRIGGER_STATE.ENTER:
			if (componentInChildren.MType == Mechanism.MechanismType.CURE)
			{
				ActionController component = other.gameObject.GetComponent<ActionController>();
				float curePoint = componentInChildren._attributeList._attribute[19];
				component.OnCure(curePoint);
				component.SendMessage("OnHandleSepcialEquipmentSkill", EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_BY_CURE_MECHANISM, SendMessageOptions.DontRequireReceiver);
				componentInChildren.SendMessage("OnSleep", SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				componentInChildren.SendMessage("OnActive", SendMessageOptions.DontRequireReceiver);
			}
			break;
		case TRIGGER_STATE.EXIT:
			if (componentInChildren.MType != Mechanism.MechanismType.RANDOM_BUFF)
			{
				componentInChildren.SendMessage("OnDeactive", SendMessageOptions.DontRequireReceiver);
			}
			break;
		}
	}

	public static void HandleMechanismBuffTrigger(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		MechanismBuff componentInChildren = me.gameObject.GetComponentInChildrenU4<MechanismBuff>();
		componentInChildren.SendMessage("OnHandleTrigger", other, SendMessageOptions.RequireReceiver);
	}

	public static void CloseDoorTrigger(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		IObjectEW component = other.GetComponent<IObjectEW>();
		Logger.log(LOG_TYPE.Normal, "CloseDoorTrigger() me = " + me.name + " other = " + other.name + " tripperID " + triggerId + " state = " + state);
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode && component.IsNetworkSyncEnabled)
			{
				int count = Instance.Players.Count;
				int count2 = PlayGameServices.Participants.Count;
				Logger.log(LOG_TYPE.Normal, "CloseDoorTrigger() currentPlayerCounts = " + count + " allPlayerCounts = " + count2);
				if (count == count2)
				{
					me.isTrigger = false;
					me.enabled = false;
				}
				else
				{
					me.isTrigger = true;
					me.enabled = true;
				}
				if (!component.IsMine)
				{
					Logger.log(LOG_TYPE.Normal, "CloseDoorTrigger() !obj.IsMine ");
					return;
				}
				Instance.SendRPC("OnRPCPlayerEnterMap", RPCMode.All, component.gameObject.name, component.Networkcontroller.ownerID, component.Networkcontroller.guid, triggerId + 1);
			}
			GameObject gameObject = me.transform.parent.gameObject;
			MechanismSimple component2 = gameObject.GetComponent<MechanismSimple>();
			GameObject gameObject2 = component2._normalModel.transform.Find("doorMesh").gameObject;
			if (!gameObject2.GetComponent<Collider>().enabled)
			{
				gameObject.SendMessage("OnDoorClose");
				Instance.OnActiveMechanismInArea(triggerId + 1);
				Instance.OnActiveCollisionInArea(triggerId + 1);
			}
			return;
		}
		if (NetworkManager.Instance.IsMultiplayerEnabled && component.IsNetworkSyncEnabled)
		{
			int count3 = Instance.Players.Count;
			int playerCounts = NetworkManager.Instance.PlayerCounts;
			if (count3 == playerCounts)
			{
				me.isTrigger = false;
				me.enabled = false;
			}
			else
			{
				me.isTrigger = true;
				me.enabled = true;
			}
			if (!component.IsMine)
			{
				return;
			}
			if (NetworkManager.Instance.IsPhotonEnabled)
			{
				PhotonView thisPhotonViewRPC = component.Networkcontroller._thisPhotonViewRPC;
				int viewID = thisPhotonViewRPC.viewID;
				Instance.SendRPC("OnRPCPlayerEnterMap", RPCMode.All, viewID, triggerId + 1);
			}
			else
			{
				NetworkView thisNetworkViewRPC = component.Networkcontroller._thisNetworkViewRPC;
				NetworkViewID viewID2 = thisNetworkViewRPC.viewID;
				Instance.SendRPC("OnRPCPlayerEnterMap", RPCMode.All, viewID2, triggerId + 1);
			}
		}
		GameObject gameObject3 = me.transform.parent.gameObject;
		MechanismSimple component3 = gameObject3.GetComponent<MechanismSimple>();
		GameObject gameObject4 = component3._normalModel.transform.Find("doorMesh").gameObject;
		if (!gameObject4.GetComponent<Collider>().enabled)
		{
			gameObject3.SendMessage("OnDoorClose");
			Instance.OnActiveMechanismInArea(triggerId + 1);
			Instance.OnActiveCollisionInArea(triggerId + 1);
		}
	}

	public GameObject GetEnemyPrefabByName(string name, out bool isUsePool)
	{
		isUsePool = false;
		Enemy enemy = EnemyManager.GetEnemyWithName(name);
		if (enemy != null)
		{
			isUsePool = GameManager.Instance.IsEnemyNeedCache(ref enemy);
			return enemy.Prefab;
		}
		Debug.LogError("GetEnemyPrefabWithName: [" + name + "]");
		return null;
	}

	private void SpawnAllEnemyToPool()
	{
		if (spawnPoint == null)
		{
			Debug.LogError("spawnPoint is null");
		}
		MapData[] map = _combatConfig._map;
		foreach (MapData mapData in map)
		{
			List<GameObject> list = new List<GameObject>();
			Wave[] waveGroup = mapData._waveGroup;
			foreach (Wave wave in waveGroup)
			{
				EnemySpawnData[] enemySpawnDataList = wave._enemySpawnDataList;
				foreach (EnemySpawnData enemySpawnData in enemySpawnDataList)
				{
					Enemy enemy = EnemyManager.GetEnemyWithId(enemySpawnData._enemyId);
					GameManager.Instance.IsEnemyNeedCache(ref enemy);
					if (!GameObjectPool._disable)
					{
						for (int l = 0; l < enemySpawnData._enemyAmount; l++)
						{
							if (enemy.IsNeedCache)
							{
								GameObject item = GameObjectPool.Instance.AcquireLocal(enemy.Prefab, spawnPoint.transform.position, Quaternion.identity, enemy.IsNeedCache);
								list.Add(item);
							}
						}
					}
					foreach (GameObject item3 in list)
					{
						GameObjectPool.Instance.Release(item3);
					}
					list.Clear();
				}
			}
			Wave[] branchGroup = mapData._branchGroup;
			foreach (Wave wave2 in branchGroup)
			{
				EnemySpawnData[] enemySpawnDataList2 = wave2._enemySpawnDataList;
				foreach (EnemySpawnData enemySpawnData2 in enemySpawnDataList2)
				{
					GameObject prefab = EnemyManager[enemySpawnData2._enemyId];
					Enemy enemy2 = EnemyManager.GetEnemyWithId(enemySpawnData2._enemyId);
					GameManager.Instance.IsEnemyNeedCache(ref enemy2);
					for (int num = 0; num < enemySpawnData2._enemyAmount; num++)
					{
						if (enemy2.IsNeedCache)
						{
							GameObject item2 = GameObjectPool.Instance.AcquireLocal(prefab, spawnPoint.transform.position, Quaternion.identity);
							list.Add(item2);
						}
					}
				}
			}
			foreach (GameObject item4 in list)
			{
				GameObjectPool.Instance.Release(item4);
			}
		}
	}

	private void SpawnArrowToPool()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < 10; i++)
		{
			GameObject item = GameObjectPool.Instance.AcquireLocal(ArrowManager.Instance.ArrowUp, Vector3.zero, Quaternion.identity);
			list.Add(item);
		}
		foreach (GameObject item2 in list)
		{
			GameObjectPool.Instance.Release(item2);
		}
	}

	private void SpawnBloodBarToPool()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < 10; i++)
		{
			GameObject item = GameObjectPool.Instance.AcquireLocal(BloodBarManager.Instance.GetBloodBar(0), Vector3.zero, Quaternion.identity);
			list.Add(item);
		}
		for (int j = 0; j < 5; j++)
		{
			GameObject item2 = GameObjectPool.Instance.AcquireLocal(BloodBarManager.Instance.GetBloodBar(1), Vector3.zero, Quaternion.identity);
			list.Add(item2);
		}
		foreach (GameObject item3 in list)
		{
			GameObjectPool.Instance.Release(item3);
		}
	}

	private void SpawnMonsterNameToPool()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < 5; i++)
		{
			GameObject item = GameObjectPool.Instance.AcquireLocal(MonsterNameManager.Instance.GetNamePrefab(), Vector3.zero, Quaternion.identity);
			list.Add(item);
		}
		foreach (GameObject item2 in list)
		{
			GameObjectPool.Instance.Release(item2);
		}
	}

	private void SpawnCoinToPool()
	{
	}

	private void SpawnAllNetworkComponetToPool()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < 12; i++)
		{
			GameObject item = GameObjectPool.Instance.AcquireLocal(NetworkManager.Instance.NetworkSyncComponentPrefab, Vector3.zero, Quaternion.identity);
			list.Add(item);
		}
		foreach (GameObject item2 in list)
		{
			GameObjectPool.Instance.Release(item2);
		}
	}

	private void SpawnOneWaveBranchEnemy(int triggerId)
	{
		if (_isOver || triggerId < _curMapId * 10 || !_isSpawnEnemyEnabled)
		{
			return;
		}
		Wave[] branchGroup = _map._branchGroup;
		foreach (Wave wave in branchGroup)
		{
			if (wave.TriggerID == triggerId)
			{
				_curWaveEnemyCount += SpawnOneWaveEnemyBranch(wave);
				break;
			}
		}
	}

	public bool EndlessCurrentTriggerFinish()
	{
		if (_nextWaveId <= 0 || _nextWaveId >= _map._waveGroup.Length)
		{
			if (_nextWaveId == _map._waveGroup.Length)
			{
				_curWave = _map._waveGroup[_nextWaveId - 1];
			}
			return true;
		}
		if (_curWaveEnemyCount == 0)
		{
			_curWave = _map._waveGroup[_nextWaveId - 1];
			_nextWave = _map._waveGroup[_nextWaveId];
			if (_nextWave.TriggerID != _curWave.TriggerID)
			{
				return true;
			}
		}
		return false;
	}

	public void ShowDragonMessage(int index)
	{
		if (index >= 0 && index < 9)
		{
			string text = GetDragonData().dragonTips[index];
			if (text != null)
			{
				MessageController.Instance.ShowMessageNoName(4f, true, text, null);
			}
		}
	}

	public DragonLevelData GetDragonData()
	{
		if (_combatConfig._level._floor_Id > GameManager.Instance.LateGameConst.DragonData.Length)
		{
			Debug.LogError("level id: " + _combatConfig._level._floor_Id + "   DragonData length" + GameManager.Instance.LateGameConst.DragonData.Length);
			return null;
		}
		return GameManager.Instance.LateGameConst.DragonData[_combatConfig._level._floor_Id - 1];
	}

	[ContextMenu("SpawnDragonCrystal")]
	public void SpawnDragonCrystal()
	{
		if (_isSpawnEnemyEnabled)
		{
			ShowPlayerIndicator = true;
			_spawnOneCrystalFlag = false;
			if (_dragonCrystalWaveId == 0)
			{
				_needMoreCrystal = GetDragonData().NeedSpawnMoreCrystal_1;
			}
			else
			{
				_needMoreCrystal = GetDragonData().NeedSpawnMoreCrystal_2;
			}
			_nextCrystalPos = 0;
			_dragonNomalEnemy = false;
			_dragonCryStalFlag = true;
			_dragonCrystalWaveId++;
			_curWaveEnemyCount += SpawnOneWaveEnemy(_map._branchGroup[0], true);
			Debug.Log("SpawnDragonCrystal:" + _dragonCrystalWaveId);
		}
	}

	private IEnumerator DelaySpawnOneCrystal(float time)
	{
		if (_isSpawnEnemyEnabled)
		{
			yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
			_spawnOneCrystalFlag = true;
			SpawnOneWaveEnemy(_map._branchGroup[0], true);
		}
	}

	private IEnumerator DelaySpawnDragon(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		SpawnDragonWaveEnemys();
		_dragonCrystalWaveId = 0;
	}

	private IEnumerator DelayBeginAreaBattle(float time)
	{
		_isArenaBattleStart = false;
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		PlayCameraCutScene();
	}

	[ContextMenu("SpawnDragonWaveEnemys")]
	public void SpawnDragonWaveEnemys()
	{
		if (_isSpawnEnemyEnabled)
		{
			_dragonCryStalFlag = false;
			_dragonNomalEnemy = true;
			_needMoreCrystal = 0;
			ShowPlayerIndicator = false;
			if (_nextWaveId == 0)
			{
				_dragonNomalEnemy = false;
				SpawnOneWaveEnemy(_map._waveGroup[0], false);
			}
			else if (_nextWaveId == 1)
			{
				_curWaveEnemyCount += SpawnDragonEnemys(_map._waveGroup, 1, GetDragonData().WaveEnemys[_nextWaveId - 1]);
			}
			else if (_nextWaveId == 2)
			{
				_curWaveEnemyCount += SpawnDragonEnemys(_map._waveGroup, 1, GetDragonData().WaveEnemys[_nextWaveId - 1]);
			}
			else if (_nextWaveId == 3)
			{
				_curWaveEnemyCount += SpawnDragonEnemys(_map._branchGroup, 1, GetDragonData().WaveEnemys[_nextWaveId - 1]);
			}
			else if (_nextWaveId == 4)
			{
				_curWaveEnemyCount += SpawnDragonEnemys(_map._branchGroup, 1, GetDragonData().WaveEnemys[_nextWaveId - 1]);
			}
			_nextWaveId++;
			if (_nextWaveId >= 2 && _nextWaveId <= 4 && GetDragonData().WaveEnemys[_nextWaveId - 1] == 0)
			{
				_nextWaveId++;
			}
		}
	}

	public int SpawnDragonEnemys(Wave[] waves, int begin, int times)
	{
		int num = 0;
		for (int i = 0; i < times; i++)
		{
			int num2 = UnityEngine.Random.Range(begin, waves.Length);
			num += SpawnOneWaveEnemy(waves[num2], false);
			Debug.Log("SpawnDragonEnemys   begin:" + begin + "   waves:" + num2 + "  count:" + num);
		}
		return num;
	}

	private void preProcessArenaGroupWaveData()
	{
		for (int i = 0; i < 5; i++)
		{
			_arenaWaveGroupdata[i] = new ArenaWaveGroupData();
			Wave[] waveGroup = _map._waveGroup;
			foreach (Wave wave in waveGroup)
			{
				if (i == wave.TriggerID)
				{
					_arenaWaveGroupdata[i].WaveGroup_GroupsID = i;
					_arenaWaveGroupdata[i].waveGroup_Groups.Add(wave);
				}
			}
		}
		int index = BossRushManager.Instance.getIndex(GameManager.Instance.SelectedStageId);
		for (int k = 0; k < 5; k++)
		{
			_arenaWaveTimeLimitedArr[k] = BossRushManager.Instance.getBossTimeStep(index, k);
		}
		BossRushTimerController.Instance.startTimer(_arenaWaveTimeLimitedArr[0]);
	}

	[ContextMenu("SpawnAreaWaveEnemys")]
	public void SpawnAreaWaveEnemys()
	{
		if (!_isArenaBattleStart)
		{
			return;
		}
		Logger.log(LOG_TYPE.Normal, "SpawnAreaWaveEnemys()");
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode && PGSNetworkManager.Instance.IsServer)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCCombatState", false, false);
				packet.SendPacket(false);
				OnRPCCombatState(false, false);
			}
			else
			{
				OnRPCCombatState(false, false);
			}
			BossRushTimerController.Instance.startTimer(_arenaWaveTimeLimitedArr[_nextWaveId]);
			BossRushTimerController.Instance.show();
			ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus_spawn", "OnLookAtAndHandleSpawnEnemy");
			StartCoroutine(OnDelayHandleSpawnWaveEnemys());
		}
		else
		{
			if (NetworkManager.Instance.IsMultiplayerEnabled && NetworkManager.Instance._isServer)
			{
				PhotonView.RPC("OnRPCCombatState", PhotonTargets.All, false, false);
			}
			else
			{
				OnRPCCombatState(false, false);
			}
			BossRushTimerController.Instance.startTimer(_arenaWaveTimeLimitedArr[_nextWaveId]);
			BossRushTimerController.Instance.show();
			ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus_spawn", "OnLookAtAndHandleSpawnEnemy");
			StartCoroutine(OnDelayHandleSpawnWaveEnemys());
		}
	}

	private IEnumerator OnDelayHandleSpawnWaveEnemys()
	{
		yield return new EW2U4WaitForSeconds(2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Instance.HandleSpawnWaveEnemys();
	}

	public void HandleSpawnWaveEnemys()
	{
		if (!IsArenaLevel())
		{
			return;
		}
		if (PGSNetworkManager.UsingPGS)
		{
			Logger.log(LOG_TYPE.Normal, "HandleSpawnWaveEnemys()");
			if (PGSNetworkManager.Instance.IsMultiplayerMode && PGSNetworkManager.Instance.IsServer)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCCombatState", true, true);
				packet.SendPacket(false);
				OnRPCCombatState(true, true);
			}
			else
			{
				OnRPCCombatState(true, true);
			}
			HandleSpawnAreaWaveEnemys();
		}
		else
		{
			if (NetworkManager.Instance.IsMultiplayerEnabled && NetworkManager.Instance._isServer)
			{
				PhotonView.RPC("OnRPCCombatState", PhotonTargets.All, true, true);
			}
			else
			{
				OnRPCCombatState(true, true);
			}
			HandleSpawnAreaWaveEnemys();
		}
	}

	public void HandleSpawnAreaWaveEnemys()
	{
		if (_isSpawnEnemyEnabled && _nextWaveId < 5)
		{
			_playerController.AddToThreat();
			MessageController.Instance.ShowMessageNoName(2f, true, "IDS_NAME_BOSS_RUSH_WAVE_START", _nextWaveId + 1);
			ArenaWaveGroupData arenaWaveGroupData = _arenaWaveGroupdata[_nextWaveId];
			object[] sourceArray = arenaWaveGroupData.waveGroup_Groups.ToArray();
			Wave[] array = new Wave[arenaWaveGroupData.waveGroup_Groups.Count];
			Array.Copy(sourceArray, array, array.Length);
			_curWaveEnemyCount += SpawnRandomEnemys(array);
			_nextWaveId++;
		}
	}

	public int SpawnRandomEnemys(Wave[] waves)
	{
		return SpawnRandomEnemys(waves, 0, 1);
	}

	public int SpawnRandomEnemys(Wave[] waves, int begin, int times)
	{
		int num = 0;
		for (int i = 0; i < times; i++)
		{
			int num2 = UnityEngine.Random.Range(begin, waves.Length);
			num += SpawnOneWaveEnemy(waves[num2], false);
			Debug.Log("SpawnRandomEnemys   begin:" + begin + "   waves:" + num2 + "  count:" + num);
		}
		return num;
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
		if (_combatConfig == null)
		{
			return false;
		}
		if (_combatConfig._level == null)
		{
			return false;
		}
		if (_combatConfig._level._towerId == null)
		{
			return false;
		}
		if (_combatConfig._level._towerId == "dungeon_05" || _combatConfig._level._towerId == "dungeon_05_h")
		{
			return true;
		}
		return false;
	}

	public void CheckSpawnOneCrystal()
	{
		if (_dragonCryStalFlag && _needMoreCrystal > 0)
		{
			_needMoreCrystal--;
			_curWaveEnemyCount++;
			StartCoroutine(DelaySpawnOneCrystal(GetDragonData().DelaySpawnCrystalTime));
		}
	}

	public void DragonWaveClear()
	{
		if (_curWaveEnemyCount != 0 || _needMoreCrystal != 0)
		{
			return;
		}
		Debug.Log("DragonWaveClear  :" + _dragonCryStalFlag + "   crystal:" + _dragonCrystalWaveId + "  enemy:" + _nextWaveId);
		if (_dragonCryStalFlag)
		{
			if (_dragonCrystalWaveId == 1)
			{
				GameObject.FindGameObjectWithTag("dragon").SendMessage("UpdateBossStage");
			}
			else if (_dragonCrystalWaveId == 2)
			{
				GameObject.FindGameObjectWithTag("dragon").SendMessage("UpdateBossStage");
			}
		}
		else if (_nextWaveId == 2)
		{
			SpawnDragonWaveEnemys();
		}
		else if (_nextWaveId == 3)
		{
			_dragonNomalEnemy = false;
			ChangeCameraState(EW_CAMERA_TYPE.THE_3RD_ROLE_VIEW, 2, null);
			GameObject.FindGameObjectWithTag("dragon").SendMessage("Land");
		}
		else if (_nextWaveId == 4)
		{
			SpawnDragonWaveEnemys();
		}
		else if (_nextWaveId == 5)
		{
			_dragonNomalEnemy = false;
			ChangeCameraState(EW_CAMERA_TYPE.THE_3RD_ROLE_VIEW, 2, null);
			GameObject.FindGameObjectWithTag("dragon").SendMessage("Land");
		}
	}

	private void RunSpawnEnemyRule()
	{
		if (!_isSpawnEnemyEnabled || (IsArenaLevel() && (_nextWaveId >= 5 || _resureWindow.IsShowing())) || _nextWaveId >= _map._waveGroup.Length)
		{
			return;
		}
		_nextWave = _map._waveGroup[_nextWaveId];
		if (_curWaveEnemyCount == 0 || IsArenaLevel())
		{
			_enemySpawnCanActive[_nextWave.TriggerID] = true;
			if (!_enemySpawnActive[_nextWave.TriggerID])
			{
				BoxCollider component = _triggers[_nextWave.TriggerID].GetComponent<BoxCollider>();
				component.enabled = true;
			}
		}
		if (!_enemySpawnActive[_nextWave.TriggerID] || !(_nextWaveWaitingTime < 0f))
		{
			return;
		}
		if (_nextWave._mode > 0)
		{
			if (Time.realtimeSinceStartup - _lastWaveTime > (float)_nextWave._mode)
			{
				int num = 0;
				for (int i = 0; i < _nextWave._enemySpawnDataList.Length; i++)
				{
					EnemySpawnData enemySpawnData = _nextWave._enemySpawnDataList[i];
					num += enemySpawnData._enemyAmount;
				}
				if (num + _curWaveEnemyCount <= 20)
				{
					_curWaveEnemyCount += SpawnOneWaveEnemyTrunk(_nextWave);
					_nextWaveId++;
					_lastWaveTime = Time.realtimeSinceStartup;
					CheckWaveCleared();
				}
			}
		}
		else if (_curWaveEnemyCount == 0)
		{
			if (IsArenaLevel())
			{
				SpawnAreaWaveEnemys();
			}
			else
			{
				_curWaveEnemyCount += SpawnOneWaveEnemyTrunk(_nextWave);
				_nextWaveId++;
			}
			_lastWaveTime = Time.realtimeSinceStartup;
			CheckWaveCleared();
		}
	}

	private void showTimeUpWindow()
	{
		isShowingResurgeWindow = true;
		if (!_isShowTimeUpWindow)
		{
			_isShowTimeUpWindow = true;
			_isAddBossRushTime = false;
			if (_inHpTip)
			{
				FinishHpTip();
			}
			else if (_inRageTip)
			{
				FinishRageTip();
			}
			if (_pauseWindow.IsShowing())
			{
				Resume();
			}
			_combatBag.MoveOut();
			_resureWindow.Show(true);
			if (!AirPlayManager.Instance.SplitScreenEnabled)
			{
				Vector3 position = _buttonInput._apbg.transform.position;
				_joyStick.MoveOut();
				_buttonInput.MoveOut();
				Instance._buttonInput._apbg.transform.position = position;
			}
			AirPlayManager.Instance.uiCtrlShowInDeviceWhenAP = true;
			_hud.DisableBuyButton();
			BossRushTimerController.Instance.hide();
		}
	}

	private void doAddBossRushTime()
	{
		_isShowTimeUpWindow = false;
		_playerController.ClearActionSwitchFlag(0);
		Logger.log(LOG_TYPE.Normal, "doAddBossRushTime()");
		if (PGSNetworkManager.UsingPGS)
		{
			if (!PGSNetworkManager.Instance.IsMultiplayerMode || PGSNetworkManager.Instance.IsServer)
			{
				BossRushTimerController.Instance.startTimer(_arenaWaveTimeLimitedArr[_nextWaveId - 1]);
				BossRushTimerController.Instance.show();
			}
		}
		else if (!NetworkManager.Instance.IsMultiplayerEnabled || NetworkManager.Instance._isServer)
		{
			BossRushTimerController.Instance.startTimer(_arenaWaveTimeLimitedArr[_nextWaveId - 1]);
			BossRushTimerController.Instance.show();
		}
		_resureWindow.MoveOut();
		_joyStick.MoveIn();
		_buttonInput.MoveIn();
		AirPlayManager.Instance.uiCtrlShowInDeviceWhenAP = false;
		if (!NetworkManager.Instance.IsMultiplayerEnabled)
		{
			_hud.EnableBuyButton();
		}
		if (_playerController.CurrentState == 7)
		{
			ShowResurgeWindow();
		}
	}

	public void addBossRushTime()
	{
		Logger.log(LOG_TYPE.Normal, "doAddBossRushTime()");
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				if (PGSNetworkManager.Instance.IsServer)
				{
					if (!_isAddBossRushTime)
					{
						costToAddTime();
						Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "ReceiveDataAddTimeResult", false);
						packet.SendPacket(false);
					}
				}
				else if (!_isAddBossRushTime)
				{
					Packet packet2 = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "ReceiveDataAddTime", null);
					packet2.SendPacket(false);
					_isAddBossRushTime = true;
					BossRushTimerController.Instance.lockTimerForAddTime();
				}
			}
			else
			{
				costToAddTime();
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			if (NetworkManager.Instance._isServer)
			{
				if (!_isAddBossRushTime)
				{
					costToAddTime();
					PhotonView.RPC("ReceiveDataAddTimeResult", PhotonTargets.Others, false);
				}
			}
			else if (!_isAddBossRushTime)
			{
				PhotonView.RPC("ReceiveDataAddTime", PhotonTargets.Others, null);
				_isAddBossRushTime = true;
				BossRushTimerController.Instance.lockTimerForAddTime();
			}
		}
		else
		{
			costToAddTime();
		}
	}

	private void costToAddTime()
	{
		_isAddBossRushTime = true;
		int bossRushAddTimeCost = GameManager.Instance.LateGameConst.BossRushAddTimeCost;
		GWalletHelper.SubtractCurrency(bossRushAddTimeCost, "DEBIT_IN_APP_PURCHASE", "Boss Rush Add Time Cost");
		Instance.UseHcInGame(bossRushAddTimeCost);
		PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_ADD_TIME, bossRushAddTimeCost, GameManager.Instance.GetPlayerCount());
	}

	public void CheatCrash()
	{
		_timers = new float[0];
		_map = null;
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	private void updateInput()
	{
		if (!TutorialManager.Instance.IsTutorialLevelFinish)
		{
			return;
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape))
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape))
#endif
		{
			if (isShowingResurgeWindow)
			{
				if (isShowingGiveUpPopUp)
				{
					_resureWindow.Show(_isShowTimeUpWindow);
					PopupManager.Instance.Close();
					isShowingGiveUpPopUp = false;
					isShowingResurgeWindow = true;
				}
				else
				{
					isShowingGiveUpPopUp = true;
					_resureWindow.OnGiveUp();
				}
			}
			else if (isMultiFailed)
			{
				isMultiFailed = false;
				BackToStore();
			}
			else if (isShowingRecommendedIAPPopUp)
			{
				isShowingRecommendedIAPPopUp = false;
				RecommendIAPPopupController.Instance.Hide();
			}
			else if (isShowingIAPPopUp)
			{
				isShowingIAPPopUp = false;
				DoClosePopup();
			}
			else if (!_inPause)
			{
				Pause();
			}
			else if (_inPause)
			{
				Resume();
			}
		}
		else if (Input.GetKeyUp(KeyCode.Menu) && !_inPause)
		{
			Pause();
		}
	}

	private void resumeGame()
	{
		Time.timeScale = 1f;
	}

	private void Update()
	{
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			updateInput();
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		else if (Input.GetKeyUp(KeyCode.Escape))
#else
		else if (EW2Keys.GetKeyUp(KeyCode.Escape))
#endif
		{
			if (Time.timeScale > 0.001f)
			{
				Time.timeScale = 0f;
			}
			AJavaTools.UI.ShowExitPrompt(base.gameObject.name, "resumeGame");
		}
		if ((_inPause || _inHpTip || _inRageTip) && GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay && Time.timeScale > 0.001f)
		{
			Time.timeScale = 0f;
		}
		if (!_isLevelStart)
		{
			return;
		}
		if (!_isOver)
		{
			if (Glu.EngineCompat.EW2FrameRate.Shipped) GameManager.Instance.LevelPlayTime += Time.deltaTime;
			else GameManager.Instance.EW2AddLevelPlayTime(Time.deltaTime); // CD-033 v4 (LP14-34)
		}
		if (!_pauseTimer)
		{
			if (_leaveTimer > 0f)
			{
				_leaveTimer -= Time.deltaTime;
				int num = (int)_leaveTimer;
				if (num > 0)
				{
					string text = string.Format(LanguageTextManager.GetString("IDS_QUEST_LEAVE_TIME"), num);
					_leaveMessage.Text = text;
					_leaveMessage.Hide(false);
				}
				else
				{
					_leaveMessage.Hide(true);
				}
			}
			for (int i = 0; i < _timers.Length; i++)
			{
				if (_timers[i] > 0f)
				{
					if (Time.deltaTime < _timers[i])
					{
						_timers[i] -= Time.deltaTime;
						UpdateTimerHUD((EW_Timer)i);
					}
					else
					{
						StopTimer((EW_Timer)i);
						HandleTimer((EW_Timer)i);
					}
				}
			}
		}
		if (_isOver)
		{
			return;
		}
		if (_showLevelUpEffect)
		{
			_showLevelUpEffect = false;
			DoLevelUpEffect();
		}
		if (_showChargeUnlock)
		{
			_showChargeUnlock = false;
			DoShowChargeUnlockTip();
		}
		CheckSkillState();
		CheckTutorialBlock();
		if (!_disableSpawnEnemy)
		{
			if (_nextWaveWaitingTime > 0f)
			{
				_nextWaveWaitingTime -= Time.deltaTime;
			}
			if (!IsDragonLevel())
			{
				RunSpawnEnemyRule();
			}
		}
		if (IsDragonLevel() && _curWaveEnemyCount == 0 && Enemys.Count == 0 && _nextWaveId >= 2)
		{
			MissionFinished(true, true);
		}
		if (IsArenaLevel())
		{
			if (_isAddBossRushTime)
			{
				doAddBossRushTime();
				_isAddBossRushTime = false;
			}
			if (_curWaveEnemyCount == 0 && _nextWaveId >= 5 && Enemys.Count == 0)
			{
				Debug.Log("Mission Succeed!");
				_isArenaBattleStart = false;
				MissionFinished(true, true);
			}
			if (BossRushTimerController.Instance.isFinish())
			{
				showTimeUpWindow();
				_playerController.SetActionSwitchFlag(0);
			}
		}
		else if (_nextWaveId >= _map._waveGroup.Length && _curWaveEnemyCount == 0 && Enemys.Count == 0)
		{
			if (_curMapId + 1 < _combatConfig._map.Length)
			{
				if (PGSNetworkManager.UsingPGS)
				{
					if (PGSNetworkManager.Instance.IsMultiplayerMode && PGSNetworkManager.Instance.IsServer)
					{
						Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCChangeDoorState", _curMapId, true);
						packet.SendPacket(true);
						OnRPCChangeDoorState(_curMapId, true);
					}
					else
					{
						DoorOpen(_curMapId);
					}
				}
				else if (NetworkManager.Instance.IsMultiplayerEnabled && NetworkManager.Instance._isServer)
				{
					PhotonView.RPC("OnRPCChangeDoorState", PhotonTargets.All, _curMapId, true);
				}
				else
				{
					DoorOpen(_curMapId);
				}
				EnterMap(_curMapId + 1);
				_hud.SetTimer(-1f);
			}
			else
			{
				MissionFinished(true, true);
			}
		}
		if (_isOver || !(_playerController != null))
		{
			return;
		}
		if (_playerController.GetHpPercent() > 0f && _playerController.GetHpPercent() < 0.2f)
		{
			_lowerHpFlashTimer -= Time.deltaTime;
			if (_lowerHpFlashTimer <= 0f)
			{
				_lowerHpFlashTimer = 1.5f;
				_hud.FrameFlash(true);
				SoundManager.Instance.PlaySoundEffect("warrior_danger");
			}
		}
		else
		{
			_lowerHpFlashTimer = 1.5f;
		}
	}

	public void roundTimeUp()
	{
		if (PvPManager.Instance.PvPGameMode != PvPManager.PVP_GameMode.PVP_1VS1)
		{
			return;
		}
		PlayerWarrior playerWarrior = null;
		PlayerWarrior playerWarrior2 = null;
		foreach (ActionController playerController in _playerControllers)
		{
			if (playerController.IsMine)
			{
				playerWarrior = playerController as PlayerWarrior;
			}
			else
			{
				playerWarrior2 = playerController as PlayerWarrior;
			}
		}
		string empty = string.Empty;
		Logger.log(LOG_TYPE.PvPBattle, "time up self hp%: " + playerWarrior.GetHpPercent() + " other hp%: " + playerWarrior2.GetHpPercent());
		if (playerWarrior.GetHpPercent() > playerWarrior2.GetHpPercent())
		{
			PvPManager.Instance.curRoundResult = PvPManager.Result.E_WIN;
			empty = LanguageTextManager.GetString("IDS_PVPSUMMWIN_INGAME");
		}
		else if (playerWarrior.GetHpPercent() < playerWarrior2.GetHpPercent())
		{
			PvPManager.Instance.curRoundResult = PvPManager.Result.E_LOSE;
			empty = LanguageTextManager.GetString("IDS_PVPSUMMLOSE_INGAME");
		}
		else
		{
			PvPManager.Instance.curRoundResult = PvPManager.Result.E_DRAW;
			empty = LanguageTextManager.GetString("IDS_PVPSUMMDRAW");
		}
		PvPMessageController.Instance.show(_curr_pvp_round, (int)PvPManager.Instance.curRoundResult);
		MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_TIME_OVER") + "  " + empty);
		PvPManager.Instance.OnRoundOver();
	}

	public void onNextRound()
	{
		Logger.log(LOG_TYPE.PvPBattle, "onNextRound");
		float sec = 0f;
		IsLevelStart = false;
		PlayerAcceptInput = false;
		if (PvPManager.Instance.timerPVP.curTime <= 0)
		{
			sec = 5f;
		}
		int roundNumber = PvPManager.Instance.getPvPData(GameManager.Instance.SelectedStageId)._roundNumber;
		if (!PvPManager.Instance.infiniteMode && (PvPManager.Instance.roundWinTimes >= (roundNumber + 1) / 2 || PvPManager.Instance.roundLoseTimes >= (roundNumber + 1) / 2 || CurPvpRound >= roundNumber))
		{
			StartCoroutine(WaitForMissionFinish(sec));
		}
		else
		{
			StartCoroutine(PvPManager.Instance.nextRound(sec));
		}
	}

	public IEnumerator WaitForMissionFinish(float sec)
	{
		yield return new EW2U4WaitForSeconds(sec); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (PvPManager.Instance.LocalCalc)
		{
			MissionFinished(true, false);
			yield break;
		}
		if (PvPManager.Instance.settleReady)
		{
			PopupManager.Instance.Close();
			MissionFinished(true, false);
			yield break;
		}
		float startTime = Time.time;
		float waitMaxTime = 30f;
		PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GETSERVERDATA"));
		while (!PvPManager.Instance.settleReady && Time.time - startTime < waitMaxTime)
		{
			yield return null;
		}
		PopupManager.Instance.Close();
		if (PvPManager.Instance.settleReady)
		{
			MissionFinished(true, false);
			yield break;
		}
		string failedMessage = LanguageTextManager.GetString("IDS_MULTI_DISCONNECTED_FROM_SERVER");
		ButtonConfig closeBtn = new ButtonConfig
		{
			_text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE"),
			script = NetworkManager.Instance,
			_method = "OnHandleDisconnected"
		};
		GameManager.Instance.ShowStateMessagePopup(failedMessage, closeBtn, null);
		NetworkManager.Instance.IsMultiplayerEnabled = false;
	}

	public void CheatMissionComplete()
	{
		if (IsDragonLevel())
		{
			Enemy[] allEnemys = _enemyList._allEnemys;
			foreach (Enemy enemy in allEnemys)
			{
				if (enemy.Id.Contains("Boss_d4_dragon"))
				{
					GameManager.Instance.PlayerProfile.MarkDragonBossKilled(enemy.Id);
				}
			}
		}
		MissionFinished(true, true);
	}

	public IEnumerator ClearMessage(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		MessageController.Instance.ClearAllMessage();
	}

	public void MissionFinished(bool isSucceed, bool isRPC)
	{
		if (_missionFinishInvoked)
		{
			return;
		}
		BossRushTimerController.Instance.hide();
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			FlurryManager.Instance.SendEvent_MultiplayerEnd(GameManager.Instance.SelectedStageId, (!isSucceed) ? "fail" : "success");
		}
		if (TutorialManager.Instance.IsTutorialLevel)
		{
			TutorialManager.Instance.FinishTutorialLevel(0f);
			_buttonInput.StopPartilce();
		}
		_isOver = true;
		_missionFinishInvoked = true;
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode && isRPC)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCMissionFinished", isSucceed);
				packet.SendPacket(true);
				OnRPCMissionFinished(isSucceed);
			}
			else
			{
				MissionFinishedInteral(isSucceed);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled && isRPC)
		{
			PhotonView.RPC("OnRPCMissionFinished", PhotonTargets.AllBuffered, isSucceed);
		}
		else
		{
			MissionFinishedInteral(isSucceed);
		}
	}

	private void MissionFinishedInteral(bool isSucceed)
	{
		if (GameManager.Instance.MaxComboHit > GameManager.Instance.PlayerProfile.MaxCombo)
		{
			GameManager.Instance.PlayerProfile.MaxCombo = GameManager.Instance.MaxComboHit;
		}
		if (GameManager.Instance.MaxComboHit > GameManager.Instance.PlayerProfile.DailyCombo)
		{
			GameManager.Instance.PlayerProfile.DailyCombo = GameManager.Instance.MaxComboHit;
		}
		if (isSucceed)
		{
			if (_playerController != null)
			{
				_playerController.SetActionSwitchFlag(2);
			}
			StartCoroutine(ClearMessage(2f));
			SoundManager.Instance.StopBGM(3f);
			if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				int timeScore = 0;
				int combatScore = 0;
				int lvlScore = 0;
				int comboScore = 0;
				int lvlPassTime = 0;
				int totalScore;
				string rank;
				GameManager.Instance.CountFinalScore(out timeScore, out combatScore, out lvlScore, out comboScore, out totalScore, out rank, out lvlPassTime);
				Instance.PlayerController.SendRPC("OnRPCGetFinalScore", RPCMode.AllBuffered, totalScore, rank);
			}
			else if (NetworkManager.Instance.IsMultiplayerEnabled)
			{
				int timeScore2 = 0;
				int combatScore2 = 0;
				int lvlScore2 = 0;
				int comboScore2 = 0;
				int lvlPassTime2 = 0;
				int totalScore2;
				string rank2;
				GameManager.Instance.CountFinalScore(out timeScore2, out combatScore2, out lvlScore2, out comboScore2, out totalScore2, out rank2, out lvlPassTime2);
				Instance.PlayerController.SendRPC("OnRPCGetFinalScore", RPCMode.AllBuffered, totalScore2, rank2);
			}
			if (_resureWindow.IsShowing())
			{
				_resureWindow.MoveOut();
			}
			if (_inRageTip)
			{
				FinishRageTip();
			}
			if (!IsArenaLevel())
			{
				StartCoroutine(DelayPlayerAnimation(2f, 5f, _misssionTextPrefab, MissionState.success));
			}
			else
			{
				_isArenaBattleStart = false;
				ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus", null);
				OnLookAtInBattleEnd();
				StartCoroutine(DelayPlayerAnimation(2f, 15f, _misssionTextPrefab, MissionState.success));
			}
		}
		else
		{
			MissionFail();
		}
		ClearCache();
	}

	private void OnLookAtInBattleEnd()
	{
		StartCoroutine(OnDelayCameraBackToPlayer());
	}

	private IEnumerator OnDelayCameraBackToPlayer()
	{
		Logger.log(LOG_TYPE.Normal, "OnDelayCameraBackToPlayer()");
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode && PGSNetworkManager.Instance.IsServer)
			{
				Packet p = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCCombatState", false, false);
				p.SendPacket(false);
				OnRPCCombatState(false, false);
			}
			else
			{
				OnRPCCombatState(false, false);
			}
			EndCameraCutScene();
			yield return new EW2U4WaitForSeconds(5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			CameraBackToPlayer();
			if (PGSNetworkManager.Instance.IsMultiplayerMode && PGSNetworkManager.Instance.IsServer)
			{
				Packet p2 = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCCombatState", false, true);
				p2.SendPacket(false);
				OnRPCCombatState(false, true);
			}
			else
			{
				OnRPCCombatState(false, true);
			}
		}
		else
		{
			if (NetworkManager.Instance.IsMultiplayerEnabled && NetworkManager.Instance._isServer)
			{
				PhotonView.RPC("OnRPCCombatState", PhotonTargets.All, false, false);
			}
			else
			{
				OnRPCCombatState(false, false);
			}
			EndCameraCutScene();
			yield return new EW2U4WaitForSeconds(5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			CameraBackToPlayer();
			if (NetworkManager.Instance.IsMultiplayerEnabled && NetworkManager.Instance._isServer)
			{
				PhotonView.RPC("OnRPCCombatState", PhotonTargets.All, false, true);
			}
			else
			{
				OnRPCCombatState(false, true);
			}
		}
	}

	public void CameraBackToPlayer()
	{
		if (Instance.IsArenaLevel() && !NetworkManager.Instance.IsPVPEnabled)
		{
			if (Instance.Focus_obj != null)
			{
				Instance.ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 1, Instance.Focus_obj.name, null);
			}
			else
			{
				Instance.ChangeCameraState(EW_CAMERA_TYPE.ARENA_VIEW, 1, null, null);
			}
		}
		else if (NetworkManager.Instance.IsPVPEnabled)
		{
			Instance.OnRPCChangeCameraState(3, 1, null, null);
			if (Instance.CurPvpRound == 0)
			{
				PvPManager.Instance.StartRound();
			}
		}
		else
		{
			Instance.ChangeCameraState(EW_CAMERA_TYPE.NORMAL, 1, null, null);
		}
	}

	private IEnumerator DelayPlayerAnimation(float waitTime, float animationTime, GameObject animationPrefab, MissionState missionState)
	{
		yield return new EW2U4WaitForSeconds(waitTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Logger.log(LOG_TYPE.PvPBattle, "delay anim");
		switch (missionState)
		{
		case MissionState.start:
			SoundManager.Instance.PlaySoundEffect("ui_floor_start");
			break;
		case MissionState.success:
			SoundManager.Instance.PlaySoundEffect("ui_floor_clear");
			break;
		}
		_misssionObj = null;
		if (animationPrefab != null)
		{
			_misssionObj = UnityEngine.Object.Instantiate(animationPrefab) as GameObject;
			_missingText = _misssionObj.transform.Find("Text").gameObject.GetComponent<SpriteText>();
			switch (missionState)
			{
			case MissionState.start:
				if (!NetworkManager.Instance.IsPVPEnabled)
				{
					_missingText.Text = LanguageTextManager.GetString("IDS_FLOOR_START");
				}
				else
				{
					_missingText.Text = LanguageTextManager.GetString("IDS_PVPSUMMBANNERSTART");
				}
				break;
			case MissionState.success:
				if (!NetworkManager.Instance.IsPVPEnabled)
				{
					_missingText.Text = LanguageTextManager.GetString("IDS_FLOOR_CLEAR");
				}
				else
				{
					_missingText.Text = LanguageTextManager.GetString("IDS_PVPSUMMBANNEREND");
				}
				break;
			}
			UIPanel panel = _misssionObj.GetComponent<UIPanel>();
			panel.BringIn();
			if (missionState == MissionState.success)
			{
				_leaveTimer = animationTime;
				_leaveMessage.Text = string.Empty;
				_leaveMessage.Hide(false);
			}
		}
		yield return new EW2U4WaitForSeconds(animationTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_leaveMessage.Hide(true);
		if (missionState == MissionState.start)
		{
		}
		if (_misssionObj != null)
		{
			UnityEngine.Object.Destroy(_misssionObj);
		}
		switch (missionState)
		{
		case MissionState.success:
			MissionSuccess();
			ReportKillEnemyLeaderboard();
			break;
		case MissionState.fail:
			MissionFail();
			ReportKillEnemyLeaderboard();
			break;
		}
	}

	private void ReportKillEnemyLeaderboard()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (Application.internetReachability == NetworkReachability.NotReachable || !PlayGameServices.IsSignedIn)
			{
				return;
			}
			int num = 0;
			foreach (int value in GameManager.Instance.PlayerProfile.KillEnemy.Values)
			{
				if (value > 0)
				{
					num += value;
				}
			}
			if (num > 0)
			{
				PlayGameServices.SubmitScore("EWARRIORS2_KILLER", num);
			}
		}
		else
		{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			if (Social.Active == null || Application.internetReachability == NetworkReachability.NotReachable || !Social.localUser.authenticated)
#pragma warning restore 0618
			{
				return;
			}
			int num2 = 0;
			foreach (int value2 in GameManager.Instance.PlayerProfile.KillEnemy.Values)
			{
				if (value2 > 0)
				{
					num2 += value2;
				}
			}
			if (num2 <= 0 || !(LeaderboardIdManager.Instance != null))
			{
				return;
			}
			string leaderboardGameCenterId = LeaderboardIdManager.Instance.GetLeaderboardGameCenterId("EW2_killer");
			if (!string.IsNullOrEmpty(leaderboardGameCenterId))
			{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
				Social.ReportScore(num2, leaderboardGameCenterId, delegate(bool success)
#pragma warning restore 0618
				{
					Debug.Log((!success) ? "Failed to report score" : "Reported score successfully");
				});
			}
		}
	}

	public void ReportDragonPointLeaderboard()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (Application.internetReachability == NetworkReachability.NotReachable || !PlayGameServices.IsSignedIn)
			{
				return;
			}
			int num = 0;
			foreach (int value in GameManager.Instance.PlayerProfile.KillEnemy.Values)
			{
				if (value > 0)
				{
					num += value;
				}
			}
			if (num > 0)
			{
				PlayGameServices.SubmitScore("EWARRIORS2_RENOWN", num);
			}
		}
		else
		{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			if (Social.Active == null || Application.internetReachability == NetworkReachability.NotReachable || !Social.localUser.authenticated)
#pragma warning restore 0618
			{
				return;
			}
			int dragonPoint = GameManager.Instance.PlayerProfile.DragonPoint;
			if (dragonPoint <= 0 || !(LeaderboardIdManager.Instance != null))
			{
				return;
			}
			string leaderboardGameCenterId = LeaderboardIdManager.Instance.GetLeaderboardGameCenterId("EW2_renown");
			if (!string.IsNullOrEmpty(leaderboardGameCenterId))
			{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
				Social.ReportScore(dragonPoint, leaderboardGameCenterId, delegate(bool success)
#pragma warning restore 0618
				{
					Debug.Log((!success) ? "Failed to report score" : "Reported score successfully");
				});
			}
		}
	}

	public bool IsDungeonFail()
	{
		LevelData levelData = GameManager.Instance.LevelManager[GameManager.Instance.SelectedStageId];
		if (levelData._difficulty.ToUpper() == "Endless".ToUpper())
		{
			return true;
		}
		return false;
	}

	private void MissionFail()
	{
		_isOver = true;
		GameManager.Instance.CurLvlData.CurrentEndlessData = null;
		GameManager.Instance.CurLvlData.CurrentLoopCount = -1;
		FlurryManager.Instance.SendEvent_FloorFailed(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId);
		GameManager.Instance.PlayerProfile.AddPlayTime(Time.realtimeSinceStartup - _beginTime);
		if (NetworkManager.Instance != null)
		{
			NetworkManager.Instance.Disconnect();
		}
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		if (TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				if (!GameManager.Instance.PlayerProfile.TutorialTip.ContainsKey("tip_weapon_upgrade") && GameManager.Instance.PlayerProfile.UpgradeWeaponTimes == 1)
				{
					GameManager.Instance.PlayerProfile.TutorialTip.Add("tip_weapon_upgrade", 1);
					ShowTipWeaponUpgrade();
					return;
				}
				if (!GameManager.Instance.PlayerProfile.TutorialTip.ContainsKey("tip_skill_upgrade") && GameManager.Instance.PlayerProfile.UpgradeSkillTimes == 1)
				{
					GameManager.Instance.PlayerProfile.TutorialTip.Add("tip_skill_upgrade", 1);
					ShowTipSkillUpgrade();
					return;
				}
				if (!GameManager.Instance.PlayerProfile.TutorialTip.ContainsKey("tip_goto_shop"))
				{
					GameManager.Instance.PlayerProfile.TutorialTip.Add("tip_goto_shop", 1);
					ShowTipGotoShop();
					return;
				}
				if (IsDungeonFail())
				{
					string selectedStageId = GameManager.Instance.SelectedStageId;
					LevelRecommendData levelRecommendData = GameManager.Instance.GetLevelRecommendData(selectedStageId);
					int drugCount = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0);
					int drugCount2 = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(1);
					int levelEnterTime = GameManager.Instance.PlayerProfile.GetLevelEnterTime(selectedStageId);
					if (levelEnterTime % 3 != 1 && GameManager.Instance.PlayerProfile.GetLevelRank(selectedStageId) == string.Empty)
					{
						if (GameManager.Instance.PlayerProfile.GetArmorTypeNeedImproveMost(levelRecommendData._armorScore) != EW_EQUIP_TYPE.MAX || drugCount < GameManager.Instance.LateGameConst.hpPotionRecommendLine || drugCount2 < GameManager.Instance.LateGameConst.ragePotionRecommendLine)
						{
							GameManager.Instance.NeedTryShowFailRecommendInStore = true;
						}
						else
						{
							GameManager.Instance.NeedTryShowFailRecommendInStore = false;
						}
					}
					else
					{
						GameManager.Instance.NeedTryShowFailRecommendInStore = false;
					}
					ShowTipGotoShop();
					return;
				}
				string selectedStageId2 = GameManager.Instance.SelectedStageId;
				LevelRecommendData levelRecommendData2 = GameManager.Instance.GetLevelRecommendData(selectedStageId2);
				int drugCount3 = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0);
				int drugCount4 = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(1);
				int levelEnterTime2 = GameManager.Instance.PlayerProfile.GetLevelEnterTime(selectedStageId2);
				if (levelEnterTime2 % 3 != 1 && GameManager.Instance.PlayerProfile.GetLevelRank(selectedStageId2) == string.Empty)
				{
					if (GameManager.Instance.PlayerProfile.GetArmorTypeNeedImproveMost(levelRecommendData2._armorScore) != EW_EQUIP_TYPE.MAX || drugCount3 < GameManager.Instance.LateGameConst.hpPotionRecommendLine || drugCount4 < GameManager.Instance.LateGameConst.ragePotionRecommendLine)
					{
						GameManager.Instance.NeedTryShowFailRecommendInStore = true;
					}
					else
					{
						GameManager.Instance.NeedTryShowFailRecommendInStore = false;
					}
				}
				else
				{
					GameManager.Instance.NeedTryShowFailRecommendInStore = false;
				}
				ShowFail();
			}
			else
			{
				ShowFail();
			}
		}
		else
		{
			ShowFail();
		}
	}

	private void MissionSuccess()
	{
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && (bool)PlayerController.Networkcontroller)
		{
			PlayerController.Networkcontroller._thisNetworkViewReliable.stateSynchronization = NetworkStateSynchronization.Off;
		}
		if (GameManager.Instance.SelectedStageId == "tower_01_level_02_normal")
		{
			if (!TutorialManager.Instance.IsTutorialBlockFinish)
			{
				TutorialManager.Instance.IsTutorialBlockFinish = true;
			}
			if (!GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE"))
			{
				GameManager.Instance.PlayerProfile.UnlockSkill("IDS_SKILL_DEFENSE");
			}
		}
		if (GameManager.Instance.SelectedStageId == "tower_01_level_04_normal" && !GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
		{
			GameManager.Instance.PlayerProfile.UnlockSkill("IDS_SKILL_CHARGE");
		}
		GameManager.Instance.PlayerProfile.MissionSuccess(GameManager.Instance.SelectedStageId);
		GameManager.Instance.PlayerProfile.AddPlayTime(Time.realtimeSinceStartup - _beginTime);
		_isOver = true;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		string nextLevel = GameManager.Instance.LevelManager.GetNextLevel(selectedStageId);
		Debug.Log("next level: " + nextLevel);
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				if (NetworkManager.Instance._isGCHost)
				{
					GameManager.Instance.PlayerProfile.UnlockLevel(nextLevel, 1);
					if (!LevelManager.isHardLevel(selectedStageId))
					{
						GameManager.Instance.LevelManager.TryUnlockNextTower(selectedStageId);
					}
				}
			}
			else
			{
				GameManager.Instance.PlayerProfile.UnlockLevel(nextLevel, 1);
				if (!LevelManager.isHardLevel(selectedStageId))
				{
					GameManager.Instance.LevelManager.TryUnlockNextTower(selectedStageId);
				}
			}
		}
		FlurryManager.Instance.SendEvent_FloorClear(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId);
		if (GameManager.Instance.GetPlayerCount() > 1)
		{
			GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes++;
		}
		_isOver = true;
		ShowSummary();
		TutorialManager.Instance.IsTutorialLevelFinish = true;
		TutorialManager.Instance.IsTutorialLevel = false;
	}

	public void ShowSummary()
	{
		_leaveMessage.Hide(true);
		if (!AirPlayManager.Instance.SplitScreenEnabled)
		{
			Vector3 position = _buttonInput._apbg.transform.position;
			_joyStick.MoveOut();
			_buttonInput.MoveOut();
			Instance._buttonInput._apbg.transform.position = position;
		}
		AirPlayManager.Instance.uiCtrlShowInDeviceWhenAP = true;
		_hud.DisableBuyButton();
		if (IsArenaLevel())
		{
			BossRushManager.Instance.checkReset();
			BossRushManager.Instance.finishLevel(BossRushManager.Instance.getIndex(GameManager.Instance.SelectedStageId));
		}
		if (PGSNetworkManager.UsingPGS)
		{
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				PvpSummaryController.Instance.ShowVictory();
			}
			else if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				MultiSummaryController.Instance.ShowVictory();
			}
			else
			{
				ShowVictory();
			}
		}
		else if (NetworkManager.Instance.IsPVPEnabled)
		{
			PvpSummaryController.Instance.ShowVictory();
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			MultiSummaryController.Instance.ShowVictory();
		}
		else
		{
			ShowVictory();
		}
	}

	public void ShowBagNotEnoughPopup()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_SELL");
		buttonConfig.script = this;
		buttonConfig._method = "DoSell";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_SALVAGE");
		buttonConfig2.script = this;
		buttonConfig2._method = "DoDisassemble";
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_INVENTORY_FULL"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	[ContextMenu("ShowPopupSell")]
	public void ShowPopuoSell()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_scIconPrefab) as GameObject;
		gameObject.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig._method = "DoClosePopup";
		buttonConfig.script = this;
		string message = LanguageTextManager.GetString("IDS_INVENTORY_FULL");
		PopupManager.Instance.ShowDeconstructPopup(message, "x" + GameManager.Instance.PlayerProfile.TotalPrice, string.Empty, gameObject, buttonConfig, null);
	}

	[ContextMenu("ShowPopupDisassemble")]
	public void ShowPopupDisassemble()
	{
		GameObject itemIcon = UnityEngine.Object.Instantiate(_elementPrefab) as GameObject;
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig._method = "DoClosePopup";
		buttonConfig.script = this;
		string message = LanguageTextManager.GetString("IDS_YOU_GET");
		PopupManager.Instance.ShowDeconstructPopup(message, "x" + GameManager.Instance.PlayerProfile.ElementCount, string.Empty, itemIcon, buttonConfig, null);
	}

	private void DoSell()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.PlayerProfile.TempInventoryDoSell();
		if (GameManager.Instance.PlayerProfile.TotalPrice > 0)
		{
			ShowPopuoSell();
			if (SummaryUIController.Instance != null)
			{
				SummaryUIController.Instance.NewTitle = false;
			}
		}
	}

	private void DoDisassemble()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.PlayerProfile.TempInventoryDoDisassemble();
		if (GameManager.Instance.PlayerProfile.ElementCount > 0)
		{
			ShowPopupDisassemble();
		}
	}

	public void ChangeCameraFollow()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			Instance.CameraFocusPlayerIdx = ++Instance.CameraFocusPlayerIdx % PlayGameServices.Participants.Count;
			Instance.FollowCameraToPlayerByNID(Instance.CameraFocusPlayerIdx);
		}
		else
		{
			Instance.CameraFocusPlayerIdx = ++Instance.CameraFocusPlayerIdx % PhotonNetwork.playerList.Length;
			Instance.FollowCameraToPlayerByNID(Instance.CameraFocusPlayerIdx);
		}
	}

	public void DoorOpen(int doorId)
	{
		Logger.log(LOG_TYPE.Normal, "DoorOpen()");
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				ResetPlayerList();
			}
			FeatureCamera component = _doors[doorId].GetComponent<FeatureCamera>();
			MechanismSimple component2 = _doors[doorId].GetComponent<MechanismSimple>();
			CameraController.Inst().SetFeatureCamera(component, component2.cameraInterval, _doors[doorId], "OnDoorActive");
		}
		else
		{
			if (NetworkManager.Instance.IsMultiplayerEnabled)
			{
				ResetPlayerList();
			}
			FeatureCamera component3 = _doors[doorId].GetComponent<FeatureCamera>();
			MechanismSimple component4 = _doors[doorId].GetComponent<MechanismSimple>();
			CameraController.Inst().SetFeatureCamera(component3, component4.cameraInterval, _doors[doorId], "OnDoorActive");
		}
	}

	public void SetDoorArrow(Transform transform)
	{
		GameObject gameObject = GameObjectPool.Instance.Acquire(ArrowManager.Instance.Door, Vector3.zero, Quaternion.identity);
		_doorArrow = gameObject.GetComponent<Arrow>();
		_doorArrow.Self = transform;
		_doorArrow.PlayerTransform = Player.transform;
		_doorArrow.IsDoor = true;
	}

	public void RemoveDoorArrow()
	{
		if ((bool)_doorArrow)
		{
			_doorArrow.Dismiss();
		}
	}

	private IEnumerator SyncTimeLimited(int type, float timer)
	{
		yield return new EW2U4WaitForSeconds(2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (Instance.Timers[type] <= 0f)
		{
			StopCoroutine("SyncTimeLimited");
		}
		else if (PGSNetworkManager.UsingPGS)
		{
			Packet p = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.name, GetType().FullName, "OnRPCSyncTimeLimited", type, Instance.Timers[type]);
			p.SendPacket(false);
			yield return StartCoroutine(SyncTimeLimited(type, timer));
		}
		else
		{
			PhotonView.RPC("OnRPCSyncTimeLimited", PhotonTargets.OthersBuffered, type, Instance.Timers[type]);
			yield return StartCoroutine(SyncTimeLimited(type, timer));
		}
	}

	public void SyncBossRushTime()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCSyncBossRushTime", BossRushTimerController.Instance.getCurrentTime(), BossRushTimerController.Instance.isShow(), BossRushTimerController.Instance.isStart());
				packet.SendPacket(false);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			PhotonView.RPC("OnRPCSyncBossRushTime", PhotonTargets.OthersBuffered, BossRushTimerController.Instance.getCurrentTime(), BossRushTimerController.Instance.isShow(), BossRushTimerController.Instance.isStart());
		}
	}

	private int SpawnOneWaveEnemyTrunk(Wave wave)
	{
		return SpawnOneWaveEnemy(wave, false);
	}

	private int SpawnOneWaveEnemyBranch(Wave wave)
	{
		return SpawnOneWaveEnemy(wave, true);
	}

	private int SpawnOneWaveEnemy(Wave wave, bool isBranch)
	{
		if (!RollUtility.IsHit(wave._triggerRatePercent))
		{
			return 0;
		}
		GameObject gameObject = null;
		gameObject = (isBranch ? _branchTriggers[wave.TriggerID] : _triggers[wave.TriggerID]);
		if (gameObject == null)
		{
			Logger.logError(LOG_TYPE.CombatController, "SpawnOneWaveEnemy(Branch = " + isBranch + "):" + wave.TriggerID + " is null");
			return 0;
		}
		spawnPoints_Normal.Clear();
		spawnPoints_Boss.Clear();
		spawnPoints_Special.Clear();
		int childCount = gameObject.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
			string text = gameObject2.name;
			if (text.Equals("enemy"))
			{
				spawnPoints_Normal.Add(gameObject2);
			}
			else if (text.Equals("boss"))
			{
				spawnPoints_Boss.Add(gameObject2);
			}
			else if (text.Equals("special"))
			{
				spawnPoints_Special.Add(gameObject2);
			}
		}
		int nextIndex = UnityEngine.Random.Range(0, spawnPoints_Normal.Count);
		int nextIndex2 = UnityEngine.Random.Range(0, spawnPoints_Boss.Count);
		int nextIndex3 = UnityEngine.Random.Range(0, spawnPoints_Special.Count);
		int num = 0;
		for (int j = 0; j < wave._enemySpawnDataList.Length; j++)
		{
			EnemySpawnData enemySpawnData = wave._enemySpawnDataList[j];
			for (int k = 0; k < enemySpawnData._enemyAmount; k++)
			{
				Vector3 spawnPos = Vector3.zero;
				Quaternion spawnRotation = Quaternion.identity;
				bool flag = false;
				if ((enemySpawnData._enemyType.Equals("enemy") || enemySpawnData._enemyType.Equals("crystal")) && spawnPoints_Normal.Count > 0)
				{
					if (enemySpawnData._enemyType.Equals("crystal") && _spawnOneCrystalFlag)
					{
						nextIndex = _nextCrystalPos;
					}
					spawnPos = GetEnemySpawnPosition(spawnPoints_Normal, ref nextIndex, ref spawnRotation);
					flag = true;
					if (enemySpawnData._enemyType.Equals("crystal"))
					{
						_nextCrystalPos = nextIndex;
					}
				}
				else if (enemySpawnData._enemyType.Equals("special") && spawnPoints_Special.Count > 0)
				{
					spawnPos = GetEnemySpawnPosition(spawnPoints_Special, ref nextIndex3, ref spawnRotation);
					flag = true;
				}
				else if (enemySpawnData._enemyType.Equals("boss") && spawnPoints_Boss.Count > 0)
				{
					spawnPos = GetEnemySpawnPosition(spawnPoints_Boss, ref nextIndex2, ref spawnRotation);
					flag = true;
				}
				if (flag)
				{
					float delayTime = (float)UnityEngine.Random.Range(0, 300) / 100f;
					if (j == 0 && k == 0)
					{
						delayTime = 0f;
					}
					if (enemySpawnData._enemyType.Equals("crystal"))
					{
						delayTime = 0f;
					}
					StartCoroutine(SpawnOneEnemy(enemySpawnData._enemyId, enemySpawnData._enemyType, spawnPos, spawnRotation, delayTime));
					if (!enemySpawnData._enemyType.Equals("boss"))
					{
						num++;
					}
					if (enemySpawnData._enemyType.Equals("crystal") && _spawnOneCrystalFlag)
					{
						return 1;
					}
				}
			}
		}
		return num;
	}

	private IEnumerator SpawnOneEnemy(string enemyId, string spawnType, Vector3 spawnPos, Quaternion spawnRotation, float delayTime)
	{
		yield return new EW2U4WaitForSeconds(delayTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		bool useLowerDeviceLimit = false;
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			useLowerDeviceLimit = true;
		}
		else if (GameManager.Instance.LodLevel <= GameManager.Instance.LateGameConst.LowerDeviceLodLevel)
		{
			useLowerDeviceLimit = true;
		}
		while (useLowerDeviceLimit && (!useLowerDeviceLimit || _enemys.Count >= GameManager.Instance.LateGameConst.LowerDeviceMaxEnemy))
		{
			yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		GameObject enemy = GameManager.Instance.SpawnEnemy(enemyId, spawnPos, spawnRotation);
		if (IsArenaLevel())
		{
			enemy.transform.localScale *= EnemyCommonScaleFactor;
		}
		Logger.log(LOG_TYPE.NetworkDebug, "spawn one enemy !!! pos = " + spawnPos);
		ActionController controller = enemy.GetComponent<ActionController>();
		controller._type = spawnType;
		_enemys.Add(controller);
	}

	public void CheckWaveCleared()
	{
		if (_curWaveEnemyCount == 0 && GameManager.Instance != null && GameManager.Instance.IsEndlessLevel() && EndlessCurrentTriggerFinish() && !IsArenaLevel())
		{
			_nextWaveWaitingTime = 3f;
			MessageController.Instance.ShowMessageNoName(_nextWaveWaitingTime, true, "IDS_WAVE_CLEARED", (_curWave.TriggerID + 1).ToString());
		}
	}

	public void onReceiveEnemyKilled()
	{
		_killButNotDieCount++;
		if (IsArenaLevel() && _curWaveEnemyCount - _killButNotDieCount <= 0)
		{
			BossRushTimerController.Instance.hide();
		}
	}

	public void ReceiveEnemyDead(GameObject enemy)
	{
		if (TutorialManager.Instance != null)
		{
			TutorialManager.Instance.OnKillEnemy();
		}
		_killButNotDieCount--;
		ActionController component = enemy.GetComponent<ActionController>();
		_enemys.Remove(component);
		if (!component._type.Equals("boss"))
		{
			_curWaveEnemyCount--;
			if (IsDragonLevel())
			{
				CheckSpawnOneCrystal();
				DragonWaveClear();
			}
			else
			{
				CheckWaveCleared();
			}
		}
		if (GameObjectPool.Instance != null)
		{
			Enemy enemyWithId = EnemyManager.GetEnemyWithId(component._id);
			GameObjectPool.Instance.Release(enemy, enemyWithId.IsNeedCache);
		}
		if (GameManager.Instance.CurrlevelCacheEnemyData != null && GameManager.Instance.CurrlevelCacheEnemyData._clearResource && _curWaveEnemyCount == 0 && GameManager.Instance.GetDeviceLevel() < 2)
		{
			ClearCache();
		}
		if (GameManager.Instance != null)
		{
			GameManager.Instance.PlayerProfile.AddKill(GameManager.Instance.EnemyDataManager[component._id]._class);
			if (component._id.Contains("Boss_d4_dragon"))
			{
				GameManager.Instance.PlayerProfile.MarkDragonBossKilled(component._id);
			}
		}
	}

	private Vector3 GetEnemySpawnPosition(ArrayList spawnPoints, ref int nextIndex, ref Quaternion spawnRotation)
	{
		int count = spawnPoints.Count;
		if (nextIndex < 0 || nextIndex >= count)
		{
			nextIndex = 0;
		}
		GameObject gameObject = (GameObject)spawnPoints[nextIndex];
		Vector3 pos = gameObject.transform.position;
		SpawnPointInfo component = gameObject.GetComponent<SpawnPointInfo>();
		if ((bool)component)
		{
			spawnRotation = EW2U4Xf.AngleAxis(component._spawnFaceToAngle, Vector3.up);
		}
		CollisionTile._currentTile.FallDownToGround(ref pos);
		nextIndex++;
		if (nextIndex >= count)
		{
			nextIndex = 0;
		}
		return pos;
	}

	public void ShowVictory()
	{
		if (TutorialManager.Instance.IsTutorialLevel && GameManager.Instance.PlayerProfile.TempInventory.Inventory.Count == 0)
		{
			ItemData data = GameManager.Instance.ItemDatabase["AD_warrior_axe1"];
			LootObject.OnCollectWeapon(data, null);
		}
		if (null != SummaryUIController.Instance)
		{
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
			buttonConfig.script = this;
			buttonConfig._method = "SummaryGoToInventory";
			ButtonConfig buttonConfig2 = new ButtonConfig();
			buttonConfig2._text = LanguageTextManager.GetString("IDS_SKILL");
			buttonConfig2.script = this;
			buttonConfig2._method = "SummaryGoToSkill";
			ButtonConfig buttonConfig3 = new ButtonConfig();
			buttonConfig3._text = LanguageTextManager.GetString("IDS_BUTTON_NEXT");
			buttonConfig3.script = this;
			buttonConfig3._method = "GoToNext";
			bool hasNewItem = false;
			if (GameManager.Instance.PlayerProfile.CanAddToInventory() && GameManager.Instance.PlayerProfile.TempInventory.GetWeaponAndArmorCount() > 0)
			{
				hasNewItem = true;
			}
			SummaryUIController.Instance.ShowVictory(buttonConfig, buttonConfig2, buttonConfig3, hasNewItem);
		}
	}

	public void SummaryGoToSkill()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		GoToSkill();
	}

	public void SummaryGoToInventory()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		BackInventory();
	}

	public void ShowTipGotoShop()
	{
		string message = LanguageTextManager.GetString("IDS_TUTORIAL_FAILURE_SHOP");
		PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "BackToStore");
	}

	public void ShowTipSkillUpgrade()
	{
		string message = LanguageTextManager.GetString("IDS_TUTORIAL_FAILURE_UPGRADE_SKILL");
		PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "GoToSkill");
	}

	public void ShowTipWeaponUpgrade()
	{
		string message = LanguageTextManager.GetString("IDS_TUTORIAL_FAILURE_UPGRADE_WEAPON");
		PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "BackInventory");
	}

	public void ShowFail()
	{
		if (!PopupManager.Instance)
		{
			return;
		}
		string message = LanguageTextManager.GetString("IDS_TITLE_FAILED");
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			message = LanguageTextManager.GetString("IDS_MULTI_FAILED");
			if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				if (GameCenterMultiplayerManager.IsConnneted)
				{
					PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "BackToGCLobby");
				}
				else
				{
					PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "BackHome");
				}
				return;
			}
		}
		isMultiFailed = true;
		PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "BackToStore");
	}

	public void AlertAddItemToInventory()
	{
		if (GameManager.Instance.PlayerProfile.TemInventoryCanAllAddToInventory())
		{
			GameManager.Instance.PlayerProfile.TempInventoryAddToInventory();
		}
		else
		{
			DoSell();
		}
	}

	public void BackInventory()
	{
		if (TutorialManager.Instance.IsTutorialUI)
		{
			TutorialManager.Instance.ExitTutorialUI("show_summary_10");
		}
		if ((bool)PopupManager.Instance)
		{
			PopupManager.Instance.Close();
			GameManager.Instance.GoToInventory = true;
			GameManager.Instance.GoToStore = false;
			GameManager.Instance.GotoState(GameManager.State.HOME);
			NetworkManager.Instance.Disconnect();
		}
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		ClearCrashHc();
		GameManager.Instance.Save();
	}

	public void GoToSkill()
	{
		GameManager.Instance.GoToSkill = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
		NetworkManager.Instance.Disconnect();
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		ClearCrashHc();
		GameManager.Instance.Save();
	}

	public void BackToPvpLobby()
	{
		GameManager.Instance.GoToPvpLobby = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
		PGSNetworkManager.Instance.Reset();
		ClearCrashHc();
		GameManager.Instance.Save();
	}

	public void BackToPracticeLobby()
	{
		GameManager.Instance.GoToPracticeLobby = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
		PGSNetworkManager.Instance.Reset();
		ClearCrashHc();
		GameManager.Instance.Save();
	}

	public void BackHome()
	{
		if ((bool)PopupManager.Instance)
		{
			PopupManager.Instance.Close();
			GameManager.Instance.GoToInventory = false;
			GameManager.Instance.GoToStore = false;
			GameManager.Instance.GotoState(GameManager.State.HOME);
			NetworkManager.Instance.Disconnect();
		}
		ClearCache();
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		ClearCrashHc();
		GameManager.Instance.Save();
		IGMPadCtrlManager.Instance.CurPadCtrl = null;
	}

	public void BackToGCLobby()
	{
		if ((bool)PopupManager.Instance)
		{
			PopupManager.Instance.Close();
			GameManager.Instance.GoToInventory = false;
			GameManager.Instance.GoToStore = false;
			GameManager.Instance.GoToGCLobby = true;
			GameManager.Instance.GotoState(GameManager.State.HOME);
			NetworkManager.Instance.Disconnect();
		}
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		ClearCrashHc();
		GameManager.Instance.Save();
	}

	public void BackToStore()
	{
		if ((bool)PopupManager.Instance)
		{
			PopupManager.Instance.Close();
			GameManager.Instance.GoToInventory = false;
			GameManager.Instance.GoToStore = true;
			GameManager.Instance.GotoState(GameManager.State.HOME);
			NetworkManager.Instance.Disconnect();
		}
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		ClearCrashHc();
		GameManager.Instance.Save();
	}

	public void GotoSelectTower()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.GotoTowerSelect = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
	}

	public void GotoSelectLevel()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.GoToLevelSelect = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
	}

	public void GotoSkillUpgrade()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.GoToSkill = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
	}

	public void GotoShop()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.GoToStore = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
	}

	public string GetTowerName(string towerId)
	{
		string result = string.Empty;
		TowerData[] dataTable = GameManager.Instance._towerDataBase._dataTable;
		foreach (TowerData towerData in dataTable)
		{
			if (towerData._towerId == towerId)
			{
				result = LanguageTextManager.GetString(towerData._towerName);
			}
		}
		return result;
	}

	public void ShowNewTower()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_LET_US_GO");
		buttonConfig.script = this;
		buttonConfig._method = "GotoSelectTower";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		if (_fromButton == FROM_NEXT)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_BACK");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSelectLevel";
		}
		else if (_fromButton == FROM_SKILL)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_SKILL");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSkillUpgrade";
		}
		else if (_fromButton == FROM_INVENTORY)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
			buttonConfig2.script = this;
			buttonConfig2._method = "BackInventory";
		}
		string empty = string.Empty;
		if (GameManager.Instance.PlayerProfile._tutotialNewTower == "dungeon_01")
		{
			empty = LanguageTextManager.GetString("IDS_TUTORIAL_SPIDER_LAIR_UNLOCK");
		}
		else
		{
			string towerName = GetTowerName(GameManager.Instance.PlayerProfile._tutotialNewTower);
			empty = string.Format(LanguageTextManager.GetString("IDS_TUTORIAL_SUCCESS_TOWER_UNLOCK"), towerName);
		}
		PopupManager.Instance.ShowPopup(string.Empty, empty, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void ShowNewLevel()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_BACK");
		buttonConfig.script = this;
		buttonConfig._method = "GotoSelectLevel";
		string midMessage = LanguageTextManager.GetString("IDS_TUTORIAL_BEAT_DUNGEON");
		ButtonConfig buttonConfig2 = new ButtonConfig();
		if (_fromButton == FROM_NEXT)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_BACK");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSelectLevel";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, null, buttonConfig2, null, null);
		}
		else if (_fromButton == FROM_SKILL)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_SKILL");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSkillUpgrade";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
		}
		else if (_fromButton == FROM_INVENTORY)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
			buttonConfig2.script = this;
			buttonConfig2._method = "BackInventory";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
		}
	}

	public void ShowNewSkill()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_SKILL");
		buttonConfig.script = this;
		buttonConfig._method = "GotoSkillUpgrade";
		string arg = LanguageTextManager.GetString(GameManager.Instance.PlayerProfile._tutorialNewSkill);
		string midMessage = string.Format(LanguageTextManager.GetString("IDS_TUTORIAL_SUCCESS_SKILL_UNLOCK"), arg);
		ButtonConfig buttonConfig2 = new ButtonConfig();
		if (_fromButton == FROM_NEXT)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_BACK");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSelectLevel";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
		}
		else if (_fromButton == FROM_SKILL)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_SKILL");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSkillUpgrade";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, null, buttonConfig2, null, null);
		}
		else if (_fromButton == FROM_INVENTORY)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
			buttonConfig2.script = this;
			buttonConfig2._method = "BackInventory";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
		}
	}

	public void ShowLevelTip()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_SHOP");
		buttonConfig.script = this;
		buttonConfig._method = "GotoShop";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		if (_fromButton == FROM_NEXT)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_BACK");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSelectLevel";
		}
		else if (_fromButton == FROM_SKILL)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_SKILL");
			buttonConfig2.script = this;
			buttonConfig2._method = "GotoSkillUpgrade";
		}
		else if (_fromButton == FROM_INVENTORY)
		{
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
			buttonConfig2.script = this;
			buttonConfig2._method = "BackInventory";
		}
		string midMessage = LanguageTextManager.GetString("IDS_TUTORIAL_SUCCESS_SHOP");
		PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public bool CheakCanShowLevelTip()
	{
		string[] shopLevels = TutorialManager.Instance._tutorialTip._tipInfo._shopLevels;
		foreach (string text in shopLevels)
		{
			if (text == GameManager.Instance.SelectedStageId && !GameManager.Instance.PlayerProfile.TutorialTip.ContainsKey(GameManager.Instance.SelectedStageId))
			{
				return true;
			}
		}
		return false;
	}

	public void GoToNext()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if ((bool)PopupManager.Instance)
		{
			PopupManager.Instance.Close();
		}
		ClearCrashHc();
		GameManager.Instance.Save();
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				if (PGSNetworkManager.Instance.IsServer)
				{
					SetNextLevelID();
					NetworkManager.Instance.StartLevel();
				}
			}
			else if (TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish)
			{
				_fromButton = FROM_NEXT;
				if (GameManager.Instance.PlayerProfile._tutotialNewTower != null)
				{
					ShowNewTower();
				}
				else if (GameManager.Instance.PlayerProfile._tutotialNewLevel != null)
				{
					ShowNewLevel();
				}
				else if (CheakCanShowLevelTip())
				{
					ShowLevelTip();
					GameManager.Instance.BackToLevelSelect = true;
					GameManager.Instance.PlayerProfile.TutorialTip.Add(GameManager.Instance.SelectedStageId, 1);
				}
				else if (GameManager.Instance.PlayerProfile._tutorialNewSkill != null)
				{
					ShowNewSkill();
					GameManager.Instance.BackToLevelSelect = true;
				}
				else
				{
					GameManager.Instance.GoToLevelSelect = true;
					GameManager.Instance.GotoState(GameManager.State.HOME, true);
				}
			}
			else
			{
				GameManager.Instance.GoToLevelSelect = true;
				GameManager.Instance.GotoState(GameManager.State.HOME, true);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			if (NetworkManager.Instance._isServer)
			{
				SetNextLevelID();
				NetworkManager.Instance.StartLevel();
			}
		}
		else if (TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish)
		{
			_fromButton = FROM_NEXT;
			if (GameManager.Instance.PlayerProfile._tutotialNewTower != null)
			{
				ShowNewTower();
			}
			else if (GameManager.Instance.PlayerProfile._tutotialNewLevel != null)
			{
				ShowNewLevel();
			}
			else if (CheakCanShowLevelTip())
			{
				ShowLevelTip();
				GameManager.Instance.BackToLevelSelect = true;
				GameManager.Instance.PlayerProfile.TutorialTip.Add(GameManager.Instance.SelectedStageId, 1);
			}
			else if (GameManager.Instance.PlayerProfile._tutorialNewSkill != null)
			{
				ShowNewSkill();
				GameManager.Instance.BackToLevelSelect = true;
			}
			else
			{
				GameManager.Instance.GoToLevelSelect = true;
				GameManager.Instance.GotoState(GameManager.State.HOME, true);
			}
		}
		else
		{
			GameManager.Instance.GoToLevelSelect = true;
			GameManager.Instance.GotoState(GameManager.State.HOME, true);
		}
	}

	private void SetNextLevelID()
	{
		string selectedStageId = GameManager.Instance.SelectedStageId;
		string nextLevel = GameManager.Instance.LevelManager.GetNextLevel(selectedStageId);
		GameManager.Instance.SelectedStageId = nextLevel;
	}

	public void ResetPlayerList()
	{
		Players.Clear();
		PlayerControllers.Clear();
	}

	public void SetTimer(EW_Timer type, float timer)
	{
		_timers[(int)type] = timer;
	}

	public void StopTimer(EW_Timer type)
	{
		_timers[(int)type] = 0f;
	}

	private void HandleTimer(EW_Timer type)
	{
		switch (type)
		{
		case EW_Timer.WAVE_LIMITED:
			MissionFinished(false, true);
			break;
		default:
			_hud.SetTimer(-1f);
			break;
		}
	}

	private void UpdateTimerHUD(EW_Timer type)
	{
		if (_hud != null && type != EW_Timer.GOTO_NEXT_LEVEL)
		{
			_hud.SetTimer(_timers[(int)type]);
		}
	}

	public void FollowCameraToPlayerByNID(int nid)
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			PlayerWarrior component = gameObject.GetComponent<PlayerWarrior>();
			if (component._NID == nid)
			{
				GameObject node = Utils.GetNode("CameraTarget", gameObject);
				CameraController.Inst().SetTarget(node.transform);
				break;
			}
		}
	}

	public void OnActiveMechanismInArea(int currentMapID)
	{
		for (int i = 0; i < 3; i++)
		{
			if (mechanismArr[i] == null)
			{
				continue;
			}
			if (currentMapID == i)
			{
				mechanismArr[currentMapID].SetActive(true);
				Mechanism[] componentsInChildren = mechanismArr[i].GetComponentsInChildrenU4<Mechanism>();
				Mechanism[] array = componentsInChildren;
				foreach (Mechanism mechanism in array)
				{
					mechanism.DeactiveNoLightingModel();
				}
				continue;
			}
			if (!mechanismArr[i].activeInHierarchy)
			{
				mechanismArr[i].SetActive(true);
			}
			Mechanism[] componentsInChildren2 = mechanismArr[i].GetComponentsInChildrenU4<Mechanism>();
			mechanismArr[i].SetActive(false);
			Mechanism[] array2 = componentsInChildren2;
			foreach (Mechanism mechanism2 in array2)
			{
				mechanism2.EnabledLightingMeshRenderObjs();
			}
		}
	}

	public void OnActiveCollisionInArea(int currentMapID)
	{
	}

	public void OnHandleShowMessage(bool showName, float time, bool immediatle, string message_ids, params object[] messageParams)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCHandleShowMessage", NetworkManager.Instance.NickName, showName, time, immediatle, message_ids, messageParams);
				packet.SendPacket(false);
				OnRPCHandleShowMessage(NetworkManager.Instance.NickName, showName, time, immediatle, message_ids, messageParams);
			}
			else
			{
				string message = MessageController.Instance.ResolveString(message_ids, messageParams);
				MessageController.Instance.AddMessage(message, time, immediatle);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			PhotonView.RPC("OnRPCHandleShowMessage", PhotonTargets.All, NetworkManager.Instance.NickName, showName, time, immediatle, message_ids, messageParams);
		}
		else
		{
			string message2 = MessageController.Instance.ResolveString(message_ids, messageParams);
			MessageController.Instance.AddMessage(message2, time, immediatle);
		}
	}

	public void ChangeCameraState(EW_CAMERA_TYPE state_type, int interval, string focusObjName)
	{
		ChangeCameraState(state_type, interval, focusObjName, null);
	}

	public void ChangeCameraState(EW_CAMERA_TYPE state_type, int interval, string focusObjName, string CALLBACK)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCChangeCameraState", (int)state_type, interval, focusObjName, CALLBACK);
				packet.SendPacket(true);
				OnRPCChangeCameraState((int)state_type, interval, focusObjName, CALLBACK);
			}
			else
			{
				OnRPCChangeCameraState((int)state_type, interval, focusObjName, CALLBACK);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			PhotonView.RPC("OnRPCChangeCameraState", PhotonTargets.All, (int)state_type, interval, focusObjName, CALLBACK);
		}
		else
		{
			OnRPCChangeCameraState((int)state_type, interval, focusObjName, CALLBACK);
		}
	}

	[RPC]
	private void OnRPCChangeDoorState(int doorID, bool open)
	{
		DoorOpen(doorID);
	}

	[RPC]
	public void OnRPCCombatState(bool _isArenaBattleStart, bool playerAcceptInput)
	{
		Instance._isArenaBattleStart = _isArenaBattleStart;
		Instance.PlayerAcceptInput = playerAcceptInput;
	}

	[RPC]
	public void OnRPCChangeCameraState(int state_type, int interval, string focusObjName)
	{
		OnRPCChangeCameraState(state_type, interval, focusObjName, null);
	}

	[RPC]
	public void OnRPCChangeCameraState(int state_type, int interval, string focusObjName, string CALLBACK)
	{
		switch ((EW_CAMERA_TYPE)state_type)
		{
		case EW_CAMERA_TYPE.NORMAL:
			CameraController.Inst().ChangeToDefaultView(interval);
			if (IsArenaLevel() && _isArenaBattleStart)
			{
				_focus_obj = null;
			}
			break;
		case EW_CAMERA_TYPE.THE_3RD_ROLE_VIEW:
			CameraController.Inst().ChangeToThe3rdRoleView(interval);
			if (IsArenaLevel() && _isArenaBattleStart)
			{
				_focus_obj = null;
			}
			break;
		case EW_CAMERA_TYPE.FOCUS_OBJ:
		{
			GameObject gameObject = GameObject.Find(focusObjName);
			if (IsArenaLevel() && _isArenaBattleStart)
			{
				_focus_obj = gameObject;
			}
			CameraController.Inst().Is3rdRoleCameraEnabled = false;
			CameraController.Inst().SetFeatureCamera(gameObject.GetComponentInChildrenU4<FeatureCamera>(), interval, gameObject, CALLBACK);
			break;
		}
		case EW_CAMERA_TYPE.ARENA_VIEW:
			if (IsArenaLevel() && _isArenaBattleStart)
			{
				_focus_obj = null;
			}
			CameraController.Inst().ChangeToDefaultArenaView(interval);
			break;
		case EW_CAMERA_TYPE.PVP_VIEW:
			CameraController.Inst().ChangeToDefaultPVPView(interval);
			break;
		}
	}

	[RPC]
	private void OnRPCAssigNID(int assignID)
	{
		NetworkManager.Instance.NID = assignID;
	}

	[RPC]
	private void OnRPCSyncTimeLimited(int type, float timer)
	{
		_timers[type] = timer;
	}

	public void OnRPCPlayerEnterMap(string gameObjectName, string ownerID, string guid, int currMapID)
	{
		if (_curMapId == currMapID)
		{
			ActionController actionController = (ActionController)PGSNetworkManager.Instance.GUIDToActionControllerMap[guid];
			if (actionController == null)
			{
				Logger.logError(LOG_TYPE.Normal, "OnRPCPlayerEnterMap() AC is null for GUID " + guid);
			}
			GameObject item = actionController.gameObject;
			NetworkComponentController networkcontroller = actionController.Networkcontroller;
			if (networkcontroller != null && !Players.Contains(item))
			{
				Players.Add(item);
				PlayerControllers.Add(actionController);
			}
			else
			{
				Logger.logError(LOG_TYPE.Normal, "Unable to find gameobject " + gameObjectName + " with guid " + guid);
			}
		}
	}

	[RPC]
	private void OnRPCPlayerEnterMap(int viewID, int currMapID)
	{
		if (_curMapId == currMapID)
		{
			GameObject gameObject = PhotonView.Find(viewID).gameObject.transform.root.gameObject;
			if (!Players.Contains(gameObject))
			{
				Players.Add(gameObject);
				PlayerControllers.Add(gameObject.GetComponent<ActionController>());
			}
		}
	}

	[RPC]
	public void OnRPCHandleShowMessage(string nickname, bool showName, float time, bool immediatle, string message_ids, params object[] messageParams)
	{
		string text = MessageController.Instance.ResolveString(message_ids, messageParams);
		if (showName)
		{
			text = (nickname.Equals(NetworkManager.Instance.NickName) ? ("[#00FF00]" + LanguageTextManager.GetString("IDS_YOU") + "[#FFFFFF] " + text) : (NetworkManager.Instance.IsPVPEnabled ? ("[#00FF00]" + LanguageTextManager.GetString("IDS_YOUR_OPPONENT") + "[#FFFFFF] " + text) : ("[#00FF00]" + LanguageTextManager.GetString("IDS_YOUR_FRIEND") + "[#FFFFFF] " + text)));
		}
		MessageController.Instance.AddMessage(text, time, immediatle);
	}

	[RPC]
	public void OnRPCMissionFinished(bool isSucceed)
	{
		MissionFinishedInteral(isSucceed);
	}

	[RPC]
	public void ReceiveDataAddTime()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.name, GetType().FullName, "ReceiveDataAddTimeResult", !_isAddBossRushTime);
			packet.SendPacket(false);
			_isAddBossRushTime = true;
			BossRushTimerController.Instance.lockTimerForAddTime();
		}
		else
		{
			PhotonView.RPC("ReceiveDataAddTimeResult", PhotonTargets.Others, !_isAddBossRushTime);
			_isAddBossRushTime = true;
			BossRushTimerController.Instance.lockTimerForAddTime();
		}
	}

	[RPC]
	public void ReceiveDataAddTimeResult(bool isSuccess)
	{
		if (isSuccess)
		{
			costToAddTime();
		}
		_isAddBossRushTime = true;
	}

	[RPC]
	public void ReceiveDataOtherReviveSelf(string param)
	{
		if (_resureWindow.IsShowing())
		{
			Revive();
			SendDataReviveResult(true);
			MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_REVIVE_BY_OTHER"));
		}
		else
		{
			SendDataReviveResult(false);
		}
	}

	[RPC]
	public void ReceiveDataReviveResult(bool result)
	{
		_reviveButton.controlIsEnabled = true;
		if (result)
		{
			MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_REVIVE_OTHER_SUCCESS"));
			int reviveHc = GameManager.Instance.PlayerProfile.GetReviveHc();
			GWalletHelper.SubtractCurrency(reviveHc, "DEBIT_IN_APP_PURCHASE", "Revive Other");
			UseHcInGame(reviveHc);
		}
		else
		{
			MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_REVIVE_OTHER_FAIL"));
		}
	}

	[RPC]
	private void OnRPCRemoteQuit()
	{
		string message = LanguageTextManager.GetString("IDS_POPUP_FRIEND_QUIT_GAME");
		string buttonText = LanguageTextManager.GetString("IDS_LOBBY");
		if (PGSNetworkManager.UsingPGS)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.name, GetType().FullName, "OnRPCReceivedRemoteQuitResponse");
			packet.SendPacket(false);
		}
		else
		{
			PhotonView.RPC("OnRPCReceivedRemoteQuitResponse", PhotonTargets.Others);
		}
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		NetworkManager.Instance.IsMultiplayerEnabled = false;
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, Instance, "BackToGCLobby");
			}
			else
			{
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, Instance, "BackToPvpLobby");
			}
		}
		else if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, Instance, "BackToGCLobby");
		}
		else
		{
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, Instance, "BackToStore");
		}
	}

	[RPC]
	private void OnRPCReceivedRemoteQuitResponse()
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			PvpSummaryController.Instance.GoBack();
		}
		else
		{
			MultiSummaryController.Instance.DoToLobby();
		}
	}

	[RPC]
	private void OnRPCDragonDamagePercent(float p1)
	{
		_damagePercentFromPlayer[0] = p1;
		_damagePercentFromPlayer[1] = 1f - p1;
		Debug.Log("Receive Dragon Damage:  " + p1);
	}

	[RPC]
	private void OnRPCReceiveSubTime(int time)
	{
		if ((bool)PvPManager.Instance.timerPVP)
		{
			PvPManager.Instance.timerPVP.onReceiveSubTime(time);
		}
	}

	[RPC]
	private void OnRPCSyncBossRushTime(int time, bool isShow, bool isStart)
	{
		BossRushTimerController.Instance.sync(time, isShow, isStart);
	}

	public void SendDragonDamagePercentToClient()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCDragonDamagePercent", _damagePercentFromPlayer[0]);
				packet.SendPacket(false);
			}
		}
		else if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance.IsMultiplayerEnabled)
		{
			PhotonView.RPC("OnRPCDragonDamagePercent", PhotonTargets.Others, _damagePercentFromPlayer[0]);
		}
	}

	[ContextMenu("Show Resurge Window")]
	public void ShowResurgeWindow()
	{
		isShowingResurgeWindow = true;
		if (!_resureWindow.isShow())
		{
			if (_inHpTip)
			{
				FinishHpTip();
			}
			else if (_inRageTip)
			{
				FinishRageTip();
			}
			if (_pauseWindow.IsShowing())
			{
				Resume();
			}
			_combatBag.MoveOut();
			_resureWindow.Show(false);
			if (!AirPlayManager.Instance.SplitScreenEnabled)
			{
				Vector3 position = _buttonInput._apbg.transform.position;
				_joyStick.MoveOut();
				_buttonInput.MoveOut();
				Instance._buttonInput._apbg.transform.position = position;
			}
			AirPlayManager.Instance.uiCtrlShowInDeviceWhenAP = true;
			_hud.DisableBuyButton();
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				TutorialManager.Instance.OnPlayerDie();
				BossRushTimerController.Instance.pause();
				BossRushTimerController.Instance.hide();
			}
		}
	}

	[ContextMenu("Show Combat Bag")]
	public void ShowCombatBag()
	{
		_combatBag.Show();
	}

	[ContextMenu("Close Combat Bag")]
	public void CloseCombatBag()
	{
		_combatBag.MoveOut();
	}

	[ContextMenu("GiveUp")]
	public void GiveUp()
	{
		isShowingResurgeWindow = false;
		_resureWindow.MoveOut();
		_joyStick.MoveIn();
		_buttonInput.MoveIn();
		AirPlayManager.Instance.uiCtrlShowInDeviceWhenAP = false;
		CheckSendWaveEvent("dead");
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		MissionFinished(false, true);
	}

	public int GetWaveNumber()
	{
		int num = _map._waveGroup[_map._waveGroup.Length - 1].TriggerID + 1;
		int num2 = 1;
		num2 = ((_nextWaveId == 0) ? 1 : ((_nextWaveId <= 0 || _nextWaveId >= _map._waveGroup.Length) ? num : (_map._waveGroup[_nextWaveId - 1].TriggerID + 1)));
		return GameManager.Instance.CurLvlData.CurrentLoopCount * num + num2;
	}

	public void CheckSendWaveEvent(string exit)
	{
		if (GameManager.Instance.IsEndlessLevel())
		{
			int waveNumber = GetWaveNumber();
			FlurryManager.Instance.SendEvent_DungeonWave(waveNumber, exit, GameManager.Instance.SelectedStageId);
		}
	}

	[ContextMenu("Revive")]
	public void Revive()
	{
		TutorialManager.Instance.OnReviveButton(true);
		if (_playerController != null)
		{
			_playerController.Resurge();
		}
		ResumeTimer();
		_resureWindow.MoveOut();
		_joyStick.MoveIn();
		_buttonInput.MoveIn();
		AirPlayManager.Instance.uiCtrlShowInDeviceWhenAP = false;
		if (!NetworkManager.Instance.IsMultiplayerEnabled)
		{
			_hud.EnableBuyButton();
		}
		isShowingResurgeWindow = false;
	}

	[ContextMenu("CheatPlayerDead")]
	public void CheatPlayerDead()
	{
		if (_playerController != null)
		{
			_playerController.Killer = "CheatKillPlayer";
			_playerController.Die();
		}
	}

	public void ReducePlayerHp()
	{
		if (_playerController != null)
		{
			_playerController.ReduceHp(_playerController.Hit_Params[0] / 10f, "GM", false, EW_HIT_DOT_TYPE_SET.UNVALID);
		}
	}

	public void PlayerDeadNotification(bool isMine, bool isShowResurgeWindow)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (!PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				if (isShowResurgeWindow)
				{
					ShowResurgeWindow();
					PauseTimer();
				}
				FlurryManager.Instance.SendEvent_PlayerDie(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId, _playerController.Killer);
				return;
			}
			if (isMine && !NetworkManager.Instance.IsPVPEnabled)
			{
				if (isShowResurgeWindow)
				{
					ShowResurgeWindow();
				}
				FlurryManager.Instance.SendEvent_PlayerDie(GameManager.Instance.PlayerProfile.CurrentLevel, GameManager.Instance.GetPlayerCount(), GameManager.Instance.SelectedStageId, _playerController.Killer);
			}
			if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
			{
				PvPManager.Instance.timerPVP.stop();
				if (isMine)
				{
					PvPManager.Instance.curRoundResult = PvPManager.Result.E_LOSE;
					MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_PVPSUMMLOSE_INGAME"));
				}
				else
				{
					PvPManager.Instance.curRoundResult = PvPManager.Result.E_WIN;
					MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_PVPSUMMWIN_INGAME"));
					GameManager.Instance.PlayerProfile.PvPKillCount++;
				}
				PluginManager.Instance.trackPvPDie(PvPManager.Instance.timerPVP.curTime);
				PvPManager.Instance.OnRoundOver();
				StartCoroutine(ShowPVPStatistics(5f));
			}
			return;
		}
		Logger.log(LOG_TYPE.PvPBattle, "PlayerDeadNotification");
		if (!NetworkManager.Instance.IsMultiplayerEnabled)
		{
			if (isShowResurgeWindow)
			{
				ShowResurgeWindow();
				PauseTimer();
			}
			PluginManager.Instance.trackPlayerDie(_playerController.Killer, GameManager.Instance.GetPlayerCount());
			return;
		}
		if (isMine && !NetworkManager.Instance.IsPVPEnabled)
		{
			if (isShowResurgeWindow)
			{
				ShowResurgeWindow();
			}
			PluginManager.Instance.trackPlayerDie(_playerController.Killer, GameManager.Instance.GetPlayerCount());
		}
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
		{
			PvPManager.Instance.timerPVP.stop();
			if (isMine)
			{
				PvPManager.Instance.curRoundResult = PvPManager.Result.E_LOSE;
				MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_PVPSUMMLOSE_INGAME"));
			}
			else
			{
				PvPManager.Instance.curRoundResult = PvPManager.Result.E_WIN;
				MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_PVPSUMMWIN_INGAME"));
				GameManager.Instance.PlayerProfile.PvPKillCount++;
			}
			PluginManager.Instance.trackPvPDie(PvPManager.Instance.timerPVP.curTime);
			PvPManager.Instance.OnRoundOver();
			StartCoroutine(ShowPVPStatistics(5f));
		}
	}

	private IEnumerator ShowPVPStatistics(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
		{
			PvPManager.Instance.StartNextRound();
			PvPMessageController.Instance.show(_curr_pvp_round, (int)PvPManager.Instance.curRoundResult);
		}
		else
		{
			Revive();
		}
	}

	public void SetNextPVPFightState()
	{
		IsLevelStart = true;
		PlayerAcceptInput = true;
		if (_curr_pvp_round > 0 && NetworkManager.IsMasterClient)
		{
			ChangeCameraState(EW_CAMERA_TYPE.PVP_VIEW, 2, null);
		}
		_curr_pvp_round++;
		MessageController.Instance.AddMessage(string.Format(LanguageTextManager.GetString("IDS_PVP_SUMMARY_ROUND_INGAME"), _curr_pvp_round));
		NetworkSync_Reliable.Instance.forceUpdate = true;
	}

	public void PVP_PlayerRespawn()
	{
		Logger.log(LOG_TYPE.PvPBattle, "respawn");
		if ((bool)_playerController)
		{
			_playerController.PVPRespawn();
		}
	}

	public void PauseTimer()
	{
		_pauseTimer = true;
	}

	public void ResumeTimer()
	{
		_pauseTimer = false;
	}

	public void ForceLockButton(ButtonInput.BUTTONID bid, float time)
	{
		_buttonInput.ForceLockButton(bid, time);
	}

	public void CheckTutorialBlock()
	{
		if (!TutorialManager.Instance.IsTutorialBlockFinish && TutorialManager.Instance.IsTutorialBlock)
		{
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL1, false);
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL2, true);
			if (GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL3, false);
			}
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.ATTACK, false);
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.POWER, false);
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.POWER2, false);
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.PAUSE, false);
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.BAG, false);
			if (_playerController.DanceIsCD)
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SPECIAL, false);
			}
			HomeStatesBarController.Instance.DisableBuyButton();
		}
	}

	public void OpenTutorialBlock()
	{
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL1, true);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL2, true);
		if (GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
		{
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL3, true);
		}
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.ATTACK, true);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.POWER, true);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.POWER2, true);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.PAUSE, true);
		_buttonInput.SetButtonState(ButtonInput.BUTTONID.BAG, true);
		if (_playerController.DanceIsCD && _playerController.DanceIsCD)
		{
			_buttonInput.SetButtonState(ButtonInput.BUTTONID.SPECIAL, true);
		}
		HomeStatesBarController.Instance.EnableBuyButton();
	}

	private IEnumerator CheckChargeSkillUnlock(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		GameManager.Instance.PlayerProfile.UnlockSkill("IDS_SKILL_CHARGE");
		_showChargeUnlock = true;
	}

	public void CheckSkillState()
	{
		if (!(GameManager.Instance != null))
		{
			return;
		}
		if ((bool)PlayerController)
		{
			if ((bool)PlayerController.CurrentAttackSkill && PlayerController.CurrentAttackSkill.IsEnabled())
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL1, true);
			}
			else
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL1, false);
			}
		}
		if (GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE"))
		{
			_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL2, true);
		}
		else
		{
			_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL2, false);
		}
		if (GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
		{
			_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL3, true);
			if ((bool)PlayerController)
			{
				if ((bool)PlayerController.CurrentChargeSkill && PlayerController.CurrentChargeSkill.IsEnabled())
				{
					_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL3, true);
				}
				else
				{
					_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL3, false);
				}
			}
		}
		else
		{
			_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL3, false);
		}
		_buttonInput.SetButtonActive(ButtonInput.BUTTONID.SKILL4, true);
		if ((bool)PlayerController)
		{
			if (PlayerController.HasEnoughStamina())
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL4, true);
			}
			else
			{
				_buttonInput.SetButtonState(ButtonInput.BUTTONID.SKILL4, false);
			}
		}
	}

	[ContextMenu("DoShowChargeUnlockTip")]
	public void DoShowChargeUnlockTip()
	{
		StartCoroutine(ShowChargeUnlockTip());
	}

	public IEnumerator ShowChargeUnlockTip()
	{
		_canUseGangnan = false;
		GameObject go = UnityEngine.Object.Instantiate(_chargeUnlockTipText) as GameObject;
		SpriteText text = go.transform.Find("Text").gameObject.GetComponent<SpriteText>();
		if (GamePadManager.Instance.GamePadEnabled)
		{
			text.Text = LanguageTextManager.GetString("IDS_TUTORIAL_USE_CHARGE_CONTROLER");
		}
		else
		{
			text.Text = LanguageTextManager.GetString("IDS_TUTORIAL_USE_CHARGE");
		}
		_buttonInput.PlayParticle(ButtonInput.BUTTONID.SKILL3);
		yield return new EW2U4WaitForSeconds(5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		UnityEngine.Object.Destroy(go);
		_buttonInput.StopPartilce();
		_canUseGangnan = true;
	}

	public void CheckDrugCount()
	{
		if (GameManager.Instance != null)
		{
			_buttonInput.SetHCIconState(0, _hpPotionAmount > 0);
			_buttonInput.SetHCIconState(1, _ragePotionAmount > 0);
		}
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			AppResume();
		}
	}

	public void AppResume()
	{
		if (!_isOver && !TutorialManager.Instance.IsTutorialLevel && !TutorialManager.Instance.IsTutorialBlock && !_inHpTip && !_inRageTip && !_resureWindow.IsShowing() && !_resureWindow.IsShowingGiveUp && (!NetworkManager.Instance.IsPVPEnabled || PvPManager.Instance.IsPvPFighting) && !_pauseWindow.IsShowing())
		{
			if (_combatBag.IsShowing())
			{
				_combatBag.MoveOut();
			}
			Pause();
		}
	}

	public void Pause()
	{
		if (!_isOver)
		{
			if (_gangnanMusic != string.Empty)
			{
				SoundManager.Instance.StopSoundEffect(_gangnanMusic);
			}
			MessageController.Instance.HideMessageBar();
			_combatBag.MoveOut();
			_pauseWindow.Show();
			_inPause = true;
			_joyStick.OnGamePause();
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				Time.timeScale = 0f;
			}
		}
	}

	public void Resume()
	{
		if (_gangnanMusic != string.Empty)
		{
			SoundManager.Instance.PlaySoundEffect(_gangnanMusic);
		}
		MessageController.Instance.ShowMessageBar();
		_inPause = false;
		_pauseWindow.MoveOut();
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			Time.timeScale = 1f;
		}
	}

	public void SendRPC(string methodName, RPCMode mode, params object[] args)
	{
		if (NetworkManager.Instance.IsPhotonEnabled)
		{
			PhotonTargets target;
			switch (mode)
			{
			case RPCMode.All:
				target = PhotonTargets.All;
				break;
			case RPCMode.AllBuffered:
				target = PhotonTargets.AllBuffered;
				break;
			case RPCMode.Others:
				target = PhotonTargets.Others;
				break;
			case RPCMode.OthersBuffered:
				target = PhotonTargets.OthersBuffered;
				break;
			case RPCMode.Server:
				target = PhotonTargets.MasterClient;
				break;
			default:
				target = PhotonTargets.All;
				break;
			}
			PhotonView.RPC(methodName, target, args);
		}
		else if (PGSNetworkManager.UsingPGS)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, methodName, args);
			Type type = GetType();
			MethodInfo method = type.GetMethod(methodName);
			switch (mode)
			{
			case RPCMode.All:
			case RPCMode.AllBuffered:
				packet.SendPacket(false);
				if (type != null && method != null)
				{
					method.Invoke(this, args);
				}
				else
				{
					Logger.logError(LOG_TYPE.Normal, "Unable to invoke method " + methodName + " for gameobject = " + base.gameObject.name);
				}
				break;
			case RPCMode.Others:
			case RPCMode.OthersBuffered:
				packet.SendPacket(false);
				break;
			case RPCMode.Server:
				if (PGSNetworkManager.Instance.IsServer)
				{
					if (type != null && method != null)
					{
						method.Invoke(this, args);
					}
					else
					{
						Logger.logError(LOG_TYPE.Normal, "Unable to invoke method " + methodName + " for gameobject = " + base.gameObject.name);
					}
				}
				else
				{
					packet.SendPacket(false);
				}
				break;
			case (RPCMode)3:
			case (RPCMode)4:
				break;
			}
		}
		else
		{
			base.GetComponent<NetworkView>().RPC(methodName, mode, args);
		}
	}

	public void PopupPickupSc(int sc)
	{
		Vector3 position = _mainCamera.WorldToViewportPoint(_playerController.gameObject.transform.position);
		position = _uiCamera.ViewportToWorldPoint(position);
		position.x -= 10f;
		position.z = 50f;
		position.y += 120f;
		PopupManager.Instance.ShowHcScPopup(0, sc, position, true);
	}

	public void ShowFloatUpPickupXp(int xp)
	{
		if (GameManager.Instance.IsHardMode)
		{
			xp = (int)((float)xp * GameManager.Instance.LateGameConst.HARD_MODE_XP_TIMES);
		}
		Vector3 playerViewPoint2D = GetPlayerViewPoint2D();
		PopupManager.Instance.ShowTextFloatUp(LanguageTextManager.GetString("IDS_XP"), xp, playerViewPoint2D);
	}

	public void ShowFloatUpRageRecover(float rage_recover)
	{
		Vector3 playerViewPoint2D = GetPlayerViewPoint2D();
		PopupManager.Instance.ShowTextFloatUp(LanguageTextManager.GetString("IDS_RAGE"), rage_recover, playerViewPoint2D);
	}

	public Vector3 GetPlayerViewPoint2D()
	{
		Vector3 position = _mainCamera.WorldToViewportPoint(_playerController.thisTransform.position);
		position = _uiCamera.ViewportToWorldPoint(position);
		position.x -= 50f;
		position.z = 51f;
		position.y += 120f;
		return position;
	}

	private void PlayCameraCutScene()
	{
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			_CameraCutSceneStep = 0;
			UpdateCameraCutScene();
		}
	}

	public void UpdateCameraCutScene()
	{
		if (_CameraCutSceneStep == 0)
		{
			ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus", "OnLookAt");
		}
		else if (_CameraCutSceneStep == 1)
		{
			ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus_" + _CameraCutSceneStep, "OnLookAt");
		}
		else if (_CameraCutSceneStep == 2)
		{
			_isArenaBattleStart = true;
			PlayerAcceptInput = true;
		}
		_CameraCutSceneStep++;
	}

	public void EndCameraCutScene()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("MagicWall");
		gameObject.SendMessage("OnObjDesappear", SendMessageOptions.DontRequireReceiver);
	}

	public void PVP_RoundFinish()
	{
	}
}
