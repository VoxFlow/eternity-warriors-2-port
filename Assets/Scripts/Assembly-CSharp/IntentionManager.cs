using UnityEngine;

public class IntentionManager : MonoBehaviour
{
	public enum NetworkState
	{
		none = 0,
		goingToLobby = 1,
		inLevelSelect = 2,
		inLobby = 3,
		creatingRoom = 4,
		inRoom = 5,
		joiningRoom = 6,
		inGame = 7
	}

	private static IntentionManager _instance;

	private bool _isBuyRecommend;

	private int _startCombatSc;

	private bool _isInGame;

	private string _weaponWhenCombat;

	private bool _isCombatFinish;

	private bool _isTimeUp;

	private bool _isArena;

	private NetworkState _networkState;

	public static IntentionManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public NetworkState NetState
	{
		set
		{
			_networkState = value;
		}
	}

	public bool IsArena
	{
		set
		{
			_isArena = value;
		}
	}

	public bool IsTimeUp
	{
		set
		{
			_isTimeUp = value;
		}
	}

	public bool isCombatFinish
	{
		set
		{
			_isCombatFinish = value;
		}
	}

	public bool IsBuyRecommned
	{
		set
		{
			_isBuyRecommend = value;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void onExitLevelRecommend(string id)
	{
		if (!_isBuyRecommend)
		{
			PluginManager.Instance.trackNotBuyRecommend(id);
		}
	}

	public void onEnterLevelRecommend()
	{
		_isBuyRecommend = false;
	}

	public void onEnterCombat()
	{
		_isCombatFinish = false;
		PvPManager.Instance.checkPowerScore();
		_startCombatSc = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
		_weaponWhenCombat = GameManager.Instance.PlayerProfile.getEquipmentWeaponId();
		PluginManager.Instance.trackStartMission(_weaponWhenCombat);
		if (_isArena)
		{
			bool isMult = GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay;
			PluginManager.Instance.trackArenaStart(isMult);
		}
		if (_networkState == NetworkState.inRoom)
		{
			_networkState = NetworkState.inGame;
			PluginManager.Instance.trackMathStart();
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Succeed");
		}
	}

	public void onExitCombat()
	{
		if (_isCombatFinish)
		{
			PluginManager.Instance.trackFinishMission(_weaponWhenCombat);
			if (!AirPlayManager.Instance.SplitScreenEnabled && GameManager.Instance.SelectedGameMode != GameManager.GameMode.Multiplay && !GameManager.Instance.SelectedTowerId.Contains("tower_02") && !GameManager.Instance.SelectedTowerId.Contains("dungeon_01") && !GameManager.Instance.SelectedTowerId.Contains("dungeon_02"))
			{
				string text = LevelManager.changeToNormalLevel(GameManager.Instance.SelectedStageId);
				PluginManager.Instance.ShowPlayHaven(text + "_complete");
			}
		}
		else
		{
			PluginManager.Instance.trackFailMission(_weaponWhenCombat);
			if (!AirPlayManager.Instance.SplitScreenEnabled && GameManager.Instance.SelectedGameMode != GameManager.GameMode.Multiplay && !GameManager.Instance.SelectedTowerId.Contains("tower_02") && !GameManager.Instance.SelectedTowerId.Contains("dungeon_01") && !GameManager.Instance.SelectedTowerId.Contains("dungeon_02"))
			{
				string text2 = LevelManager.changeToNormalLevel(GameManager.Instance.SelectedStageId);
				PluginManager.Instance.ShowPlayHaven(text2 + "_fail");
			}
		}
		int num = GameManager.Instance.PlayerProfile.CurrentSoftCurrency - _startCombatSc;
		if (num > 0)
		{
			PluginManager.Instance.trackGainSc("Mission", num);
		}
		if (_isArena)
		{
			bool isMult = GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay;
			if (_isCombatFinish)
			{
				PluginManager.Instance.trackArenaFinish(isMult);
			}
			else
			{
				PluginManager.Instance.trackArenaFail(isMult, !_isTimeUp);
			}
		}
		if (_networkState == NetworkState.inGame)
		{
			PluginManager.Instance.trackInGameSuccess();
			_networkState = NetworkState.none;
		}
	}

	public void startIapFlow(bool isInGame)
	{
		_isInGame = isInGame;
	}

	public void endIapFlow()
	{
		PluginManager.Instance.trackExitIap(_isInGame);
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void onDisconnect()
	{
		switch (_networkState)
		{
		case NetworkState.goingToLobby:
			PluginManager.Instance.trackConnectToPhoton("Fail", "Failed_To_Connect");
			break;
		case NetworkState.creatingRoom:
			PluginManager.Instance.trackLobbyFail("Lobby_Match_Create_Fail", "Disconnected_From_Photon");
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Fail");
			break;
		case NetworkState.inLevelSelect:
			PluginManager.Instance.trackLobbyFail("Level_Select_Drop", "Disconnected_From_Photon");
			break;
		case NetworkState.inLobby:
			PluginManager.Instance.trackLobbyFail("Lobby_Drop", "Disconnected_From_Photon");
			break;
		case NetworkState.joiningRoom:
			PluginManager.Instance.trackLobbyFail("Lobby_Match_Join_Fail", "Disconnected_From_Photon");
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Fail");
			break;
		case NetworkState.inRoom:
			PluginManager.Instance.trackRoomFail("Disconnected_From_Photon");
			break;
		case NetworkState.inGame:
			PluginManager.Instance.trackInGameFail("In_Game_Drop", "Disconnected_From_Photon");
			break;
		}
		_networkState = NetworkState.none;
	}

	public void onConnectToPhotonSuccess()
	{
		if (_networkState == NetworkState.goingToLobby)
		{
			_networkState = NetworkState.inLevelSelect;
			PluginManager.Instance.trackConnectToPhoton("Succeed", string.Empty);
		}
	}

	public void onTimeOut()
	{
		switch (_networkState)
		{
		case NetworkState.goingToLobby:
			PluginManager.Instance.trackConnectToPhoton("Fail", "Time_Out");
			break;
		case NetworkState.joiningRoom:
			PluginManager.Instance.trackLobbyFail("Lobby_Match_Join_Fail", "Time_out");
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Fail");
			break;
		case NetworkState.creatingRoom:
			PluginManager.Instance.trackLobbyFail("Lobby_Match_Create_Fail", "Time_out");
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Fail");
			break;
		}
		_networkState = NetworkState.none;
	}

	public void onOtherQuit(bool isOtherHost)
	{
		if (_networkState == NetworkState.inGame)
		{
			if (isOtherHost)
			{
				PluginManager.Instance.trackInGameSuccess();
				_networkState = NetworkState.none;
			}
			PluginManager.Instance.trackInGameFail("In_Game_Drop_Other", "Player_Disconnected_From_Photon");
		}
	}

	public void onJoinRoom()
	{
		if (_networkState == NetworkState.joiningRoom)
		{
			_networkState = NetworkState.inRoom;
			PluginManager.Instance.trackLobbySuccess(true);
		}
	}

	public void onJoinRoomFail()
	{
		if (_networkState == NetworkState.joiningRoom)
		{
			PluginManager.Instance.trackLobbyFail("Lobby_Match_Join_Fail", "Join_Room_Failed");
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Fail");
		}
	}

	public void onCreateRoom()
	{
		if (_networkState == NetworkState.creatingRoom)
		{
			_networkState = NetworkState.inRoom;
			PluginManager.Instance.trackLobbySuccess(false);
		}
	}

	public void onCreateRoomFail()
	{
		if (_networkState == NetworkState.creatingRoom)
		{
			PluginManager.Instance.trackLobbyFail("Lobby_Match_Create_Fail", "Create_Room_Failed");
			PluginManager.Instance.trackPVEMatchMakingRules("Match_Fail");
		}
	}
}
