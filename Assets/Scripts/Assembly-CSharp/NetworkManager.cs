using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Glu.Plugins.ASocial;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class NetworkManager : MonoBehaviour
{
	public enum MULTI_CONNECTION_MODE
	{
		PURE_PHOTON_MODE = 0,
		GC_INVITE_PHOTON_MODE = 1
	}

	public enum RoomCustomPropertiesType
	{
		LevelID = 0,
		PLAYER_LV = 1,
		Title = 2,
		C0 = 3,
		C1 = 4,
		C5 = 5,
		C6 = 6,
		GUID = 7,
		PHOTON_FLG = 8,
		CONNECT_STATUS = 9,
		INVALID = 10
	}

	public enum PlayerCustomPropertiesType
	{
		Level = 0,
		Attack = 1,
		Defense = 2,
		Title = 3,
		INVALID = 4
	}

	private const int CONNECT_COUNT_ALLOWED = 32;

	public const string LEVEL_ID = "Level_ID";

	private static NetworkManager _instance;

	public MULTI_CONNECTION_MODE _multiConnMode;

	public bool _isGCHost;

	private string _matchClientAlias;

	private bool _isMultiplayerEnabled;

	public bool isDisconnectedShown;

	public GameObject _networkSyncComponentPrefab;

	public bool _isRealiableEnabled;

	public bool _isServer;

	public bool _useNat;

	public bool _isShowDebugInfo;

	private bool _isConnected;

	public ConnectionTesterStatus connectionTestResult = ConnectionTesterStatus.Undetermined;

	private float timer;

	private string testStatus = "Testing network connection capabilities.";

	private string testMessage = "Test in progress";

	private string shouldEnableNatMessage = string.Empty;

	private bool probingPublicIP;

	private bool doneTesting;

	private int PORT = 25000;

	public int DEFAULT_TCP_PORT = 4530;

	public int DEFAULT_UDP_PORT = 5055;

	public float CONNECTING_TIME_OUT = 25f;

	private float timeElapsedConnecting;

	private bool _isShowDisconnectMsg = true;

	private bool _isSelectedServerRegion = true;

	private bool _isPVPEnabled;

	private PhotonView _photonView;

	private bool _isPhotonEnabled = true;

	private double _delayTimeRPC;

	private double _delayTime;

	private string roomName = "myRoom";

	private Vector2 scrollPos = Vector2.zero;

	private Hashtable _roomInfo = new Hashtable();

	private Hashtable _playerInfo = new Hashtable();

	private List<NetworkPlayer> _loadLevelSuccessPlayerList_Unity = new List<NetworkPlayer>();

	private List<PhotonPlayer> _loadLevelSuccessPlayerList = new List<PhotonPlayer>();

	private int lastLevelPrefix;

	private int _NID;

	private int _playerCountStartLevel;

	private GUIStyle myStyle = new GUIStyle();

	private GUIStyle myStyleLabel = new GUIStyle();

	private bool wasRoomMaster;

	public static NetworkManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(NetworkManager)) as NetworkManager;
			}
			return _instance;
		}
	}

	public string MatchClientAlias
	{
		get
		{
			return _matchClientAlias;
		}
		set
		{
			_matchClientAlias = value;
		}
	}

	public static bool IsMasterClient
	{
		get
		{
			return PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator;
		}
	}

	public bool IsMultiplayerEnabled
	{
		get
		{
			if (PGSNetworkManager.UsingPGS)
			{
				return false;
			}
			return _isMultiplayerEnabled;
		}
		set
		{
			_isMultiplayerEnabled = value;
		}
	}

	public GameObject NetworkSyncComponentPrefab
	{
		get
		{
			return _networkSyncComponentPrefab;
		}
	}

	public bool IsShowDisconnectMsg
	{
		get
		{
			return _isShowDisconnectMsg;
		}
		set
		{
			_isShowDisconnectMsg = value;
		}
	}

	public bool IsPVPEnabled
	{
		get
		{
			if (PGSNetworkManager.UsingPGS)
			{
				return PGSNetworkManager.Instance.IsPVPEnabled;
			}
			return _isPVPEnabled;
		}
		set
		{
			if (PGSNetworkManager.UsingPGS)
			{
				PGSNetworkManager.Instance.IsPVPEnabled = value;
			}
			else
			{
				_isPVPEnabled = value;
			}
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

	public bool IsPhotonEnabled
	{
		get
		{
			if (PGSNetworkManager.UsingPGS)
			{
				return !PGSNetworkManager.UsingPGS;
			}
			return _isPhotonEnabled;
		}
		set
		{
			_isPhotonEnabled = value;
			if (_isPhotonEnabled)
			{
				base.GetComponent<NetworkView>().enabled = false;
			}
			else
			{
				base.GetComponent<NetworkView>().enabled = true;
			}
		}
	}

	public double DelayTimeRPC
	{
		get
		{
			return _delayTimeRPC;
		}
		set
		{
			_delayTimeRPC = value;
		}
	}

	public double DelayTime
	{
		get
		{
			return _delayTime;
		}
		set
		{
			_delayTime = value;
		}
	}

	public int PlayerCountOnline
	{
		get
		{
			return PhotonNetwork.countOfPlayers;
		}
	}

	public List<NetworkPlayer> LoadLevelSuccessPlayerList_Unity
	{
		get
		{
			return _loadLevelSuccessPlayerList_Unity;
		}
	}

	public List<PhotonPlayer> LoadLevelSuccessPlayerList
	{
		get
		{
			return _loadLevelSuccessPlayerList;
		}
	}

	public int NID
	{
		get
		{
			return _NID;
		}
		set
		{
			_NID = value;
		}
	}

	public int PlayerCounts
	{
		get
		{
			return PhotonNetwork.playerList.Length;
		}
	}

	public string NickName
	{
		get
		{
			if (string.IsNullOrEmpty(PhotonNetwork.playerName))
			{
				int mAX_GUEST_NAME_COUNT = GameManager.Instance.LateGameConst.MAX_GUEST_NAME_COUNT;
				return PhotonNetwork.playerName = UnityEngine.Random.Range(1, mAX_GUEST_NAME_COUNT).ToString();
			}
			return PhotonNetwork.playerName;
		}
	}

	public string NickNameFull
	{
		get
		{
			return string.Format(LanguageTextManager.GetString("IDS_MULTI_USERNAME_PREFIX"), NickName);
		}
	}

	public int PlayerCountStartLevel
	{
		get
		{
			return _playerCountStartLevel;
		}
	}

	public void ResetNickname()
	{
		Logger.log(LOG_TYPE.PvPBattle, "ResetNickname");
		string playerName = PhotonNetwork.playerName;
		int mAX_GUEST_NAME_COUNT = GameManager.Instance.LateGameConst.MAX_GUEST_NAME_COUNT;
		PhotonNetwork.playerName = UnityEngine.Random.Range(1, mAX_GUEST_NAME_COUNT).ToString();
		if (PhotonNetwork.playerName == playerName)
		{
			ResetNickname();
		}
	}

	private void Awake()
	{
		IsPVPEnabled = false;
		IsPhotonEnabled = true;
		PhotonView.viewID = 1;
		_isMultiplayerEnabled = false;
		myStyle.fontSize = 50;
		myStyle.normal.textColor = Color.white;
		myStyle.border = new RectOffset(0, 10, 0, 10);
		myStyleLabel.fontSize = 18;
		myStyleLabel.normal.textColor = Color.white;
		_multiConnMode = MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		PhotonNetwork.autoJoinLobby = false;
		PhotonNetwork.EnableLobbyStats = true;
		EW2U4Api.RegisterLogCallback(LogCallback);
	}

	private void Start()
	{
		PhotonNetwork.offlineMode = true;
		TestConnection();
	}

	private void OnDestroy()
	{
		NID = 0;
		PhotonNetwork.Disconnect();
		_instance = null;
	}

	public void OnGUI()
	{
		int num = Screen.width / 2;
		int num2 = Screen.height / 2;
		if (!_isSelectedServerRegion && GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			GUILayout.Label("Please select server region first ----------- !");
			if (GUI.Button(new Rect(num - 100 - 250, num2 - 50, 200f, 100f), "Server US"))
			{
				MonoBehaviour.print("Select Server : " + EW_CONST.PHOTON_SERVER_US);
				PhotonNetwork.PhotonServerSettings.ServerAddress = EW_CONST.PHOTON_SERVER_US;
				_isSelectedServerRegion = true;
			}
			else if (GUI.Button(new Rect(num - 100, num2 - 50, 200f, 100f), "Server EU"))
			{
				MonoBehaviour.print("Select Server : " + EW_CONST.PHOTON_SERVER_EU);
				PhotonNetwork.PhotonServerSettings.ServerAddress = EW_CONST.PHOTON_SERVER_EU;
				_isSelectedServerRegion = true;
			}
			else if (GUI.Button(new Rect(num - 100 + 250, num2 - 50, 200f, 100f), "Server ASIA"))
			{
				MonoBehaviour.print("Select Server : " + EW_CONST.PHOTON_SERVER_ASIA);
				PhotonNetwork.PhotonServerSettings.ServerAddress = EW_CONST.PHOTON_SERVER_ASIA;
				_isSelectedServerRegion = true;
			}
		}
		if (!_isShowDebugInfo)
		{
			return;
		}
		if (!_isConnected)
		{
			GUILayout.BeginArea(new Rect((Screen.width - 400) / 2, (Screen.height - 300) / 2, 400f, 300f));
			scrollPos = GUILayout.BeginScrollView(scrollPos);
			RoomInfo[] roomList = PhotonNetwork.GetRoomList();
			foreach (RoomInfo roomInfo in roomList)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label(roomInfo.name + " " + roomInfo.playerCount + "/" + roomInfo.maxPlayers);
				if (GUILayout.Button("JOIN"))
				{
					PhotonNetwork.JoinRoom(roomInfo.name);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndScrollView();
			GUILayout.EndArea();
			if (_isServer && PhotonNetwork.playerList.Length > 1 && GUI.Button(new Rect(num - 100, num2 - 50, 200f, 100f), "Start"))
			{
				MonoBehaviour.print("You clicked the Host button!");
			}
		}
		string text = string.Empty;
		if ((bool)CombatController.Instance && !_isServer)
		{
			text = "finding host...";
		}
		if (PhotonNetwork.connectionStateDetailed == PeerState.ConnectedComingFromGameserver)
		{
			text = "Connection status: Server!";
			text = text + "\nConnection: " + (PhotonNetwork.playerList.Length - 1);
			if (PhotonNetwork.playerList.Length - 1 >= 1)
			{
				text = text + "\n\nPing to first player: " + PhotonNetwork.GetPing();
			}
			text = text + "\nPlayerID = " + NID;
		}
		else if (PhotonNetwork.connectionStateDetailed == PeerState.ConnectingToGameserver)
		{
			text = "Connection status: Client!\nWaiting for start...\n";
			text = text + "\nPing to server: " + PhotonNetwork.GetPing();
			text = text + "\nPlayerID = " + NID;
		}
		if (IsPhotonEnabled)
		{
			text = text + "\nGet Photon Ping: " + PhotonNetwork.GetPing();
		}
		if (_isConnected)
		{
			string text2 = ((int)(_delayTimeRPC * 1000.0)).ToString();
			string text3 = ((int)(_delayTime * 1000.0)).ToString();
			string text4;
			if (!IsPhotonEnabled && Network.connections.Length > 0)
			{
				text4 = text;
				text = text4 + "\nGet Network Last Ping: " + Network.GetLastPing(Network.connections[0]) + " , Avg Ping : " + Network.GetAveragePing(Network.connections[0]);
			}
			text4 = text;
			text = text4 + "\nnetwork package [RPC delay]= " + text2 + " ms\n[sync delay]= " + text3 + " ms";
		}
		text = text + "\nnetwork type = " + connectionTestResult;
		GUILayout.BeginArea(new Rect(0f, num2 * 2 - 120, 500f, 100f), string.Empty);
		GUILayout.Label(text, myStyleLabel);
		GUILayout.EndArea();
	}

	public string GetPlayerNameFull(string playerName)
	{
		return string.Format(LanguageTextManager.GetString("IDS_MULTI_USERNAME_PREFIX"), playerName);
	}

	public void OnNetworkStart()
	{
		_isShowDebugInfo = true;
	}

	private void SetPlayerInfo()
	{
		_playerInfo.Clear();
		_playerInfo.Add(PlayerCustomPropertiesType.Level.ToString(), GameManager.Instance.PlayerProfile.CurrentLevel.ToString());
		_playerInfo.Add(PlayerCustomPropertiesType.Title.ToString(), GameManager.Instance.GetCurrentTitleData()._id);
		PhotonNetwork.player.SetCustomProperties(_playerInfo);
	}

	private void SetRoomInfo()
	{
		_roomInfo.Clear();
		_roomInfo[RoomCustomPropertiesType.LevelID.ToString()] = GameManager.Instance.SelectedStageId;
		_roomInfo[RoomCustomPropertiesType.PLAYER_LV.ToString()] = GameManager.Instance.PlayerProfile.CurrentLevel;
		_roomInfo[RoomCustomPropertiesType.Title.ToString()] = GameManager.Instance.GetCurrentTitleData()._id;
		if (!IsPVPEnabled)
		{
			_roomInfo[RoomCustomPropertiesType.C0.ToString()] = GameManager.Instance.PlayerProfile.CurrentLevel;
			_roomInfo[RoomCustomPropertiesType.C5.ToString()] = GameManager.Instance.SelectedStageId;
		}
		else if (PvPManager.Instance.IsPractice)
		{
			_roomInfo[RoomCustomPropertiesType.C0.ToString()] = PvPManager.Instance.PowerScore;
			_roomInfo[RoomCustomPropertiesType.C5.ToString()] = HttpManager.Instance.GCID;
			_roomInfo[RoomCustomPropertiesType.C6.ToString()] = "Practice";
		}
		else
		{
			_roomInfo[RoomCustomPropertiesType.C0.ToString()] = PvPManager.Instance.Score;
			_roomInfo[RoomCustomPropertiesType.C1.ToString()] = PvPManager.Instance.PowerScore;
			_roomInfo[RoomCustomPropertiesType.C5.ToString()] = HttpManager.Instance.GCID;
			_roomInfo[RoomCustomPropertiesType.C6.ToString()] = "Tournament";
		}
	}

	private void OnCreatedRoom()
	{
		string text = "None";
		if (_useNat)
		{
			text = Network.player.guid;
			Logger.log(LOG_TYPE.NetworkDebug, "==> GUID is " + text + ". Use this on clients to connect with NAT punchthrough.");
			Logger.log(LOG_TYPE.NetworkDebug, "==> Local IP/port is " + Network.player.ipAddress + "/" + Network.player.port + ". Use this on clients to connect directly.");
		}
		SetRoomInfo();
		_isServer = true;
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.onCreatedRoom();
		}
	}

	private void OnPhotonPlayerConnected(PhotonPlayer player)
	{
		_isMultiplayerEnabled = true;
		if (PhotonNetwork.room.maxPlayers != PhotonNetwork.room.playerCount || !PhotonNetwork.isMasterClient)
		{
			return;
		}
		PhotonNetwork.room.open = false;
		PhotonNetwork.room.visible = false;
		if (GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			if (IsPVPEnabled)
			{
				PvPUIController.Instance._startBtn.SetControlState(UIButton.CONTROL_STATE.DISABLED);
			}
			else
			{
				LobbyController.Instance.DisableAllLobbyButtons();
			}
		}
		StartLevel();
	}

	private void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
		Logger.log(LOG_TYPE.PvPBattle, "OnPhotonPlayerDisconnected");
		LoadLevelSuccessPlayerList.Remove(player);
		Logger.log(LOG_TYPE.NetworkDebug, "Clean up after player " + player);
		if (player.isMasterClient)
		{
			PhotonNetwork.RemoveRPCs(player);
			PhotonNetwork.DestroyPlayerObjects(player);
		}
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			PlayerWarrior component = gameObject.GetComponent<PlayerWarrior>();
			if ((bool)component && !component.IsMine)
			{
				BufferEffect.StopAllBuffer(component);
				GameManager.Instance.DestoryObject(gameObject);
			}
		}
		if (GameManager.Instance.SelectedGameMode != GameManager.GameMode.Multiplay || !IsMultiplayerEnabled)
		{
			return;
		}
		if (!IsPVPEnabled)
		{
			if (player.ID == 1)
			{
				string message = LanguageTextManager.GetString("IDS_POPUP_DISCONNECTED_WITH_HOST");
				ButtonConfig buttonConfig = new ButtonConfig();
				buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
				buttonConfig.script = this;
				buttonConfig._method = "OnHandleDisconnected";
				GameManager.Instance.ShowStateMessagePopup(message, buttonConfig, null);
				isDisconnectedShown = true;
				IntentionManager.Instance.onOtherQuit(true);
			}
			else
			{
				if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
				{
					return;
				}
				string empty = string.Empty;
				string message2 = string.Format(arg0: IsPVPEnabled ? LanguageTextManager.GetString("IDS_YOUR_OPPONENT") : LanguageTextManager.GetString("IDS_YOUR_FRIEND"), format: LanguageTextManager.GetString("IDS_LOST_PLAYER"));
				MessageController.Instance.AddMessage(message2, MessageController.Instance.SHOW_INTERVAL, true);
				IntentionManager.Instance.onOtherQuit(false);
			}
		}
		else
		{
			if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
			{
				return;
			}
			if (IsMasterClient && !_isServer)
			{
				Logger.log(LOG_TYPE.PvPBattle, "self set to masterclient.");
				_isServer = true;
			}
			if (!PvPManager.Instance.IsPvPFighting && PvPManager.Instance.CurRound == 0)
			{
				string message3 = LanguageTextManager.GetString("IDS_MULTI_DISCONNECTED_FROM_SERVER");
				ButtonConfig buttonConfig2 = new ButtonConfig();
				buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
				buttonConfig2.script = this;
				buttonConfig2._method = "OnHandleDisconnected";
				GameManager.Instance.ShowStateMessagePopup(message3, buttonConfig2, null);
				PvPManager.Instance.CurRound = 0;
				return;
			}
			string empty2 = string.Empty;
			string message4 = string.Format(arg0: IsPVPEnabled ? LanguageTextManager.GetString("IDS_YOUR_OPPONENT") : LanguageTextManager.GetString("IDS_YOUR_FRIEND"), format: LanguageTextManager.GetString("IDS_LOST_PLAYER"));
			MessageController.Instance.AddMessage(message4, MessageController.Instance.SHOW_INTERVAL, true);
			MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_PVPSUMMWIN_INGAME"));
			PvPManager.Instance.OnOtherDisconnected();
			PvPManager.Instance.CurRound = 0;
			IntentionManager.Instance.onOtherQuit(false);
		}
		IsMultiplayerEnabled = false;
	}

	private void ResumeAfterLostPlayer()
	{
		StateMessagePopupManager.Instance.Close();
		Time.timeScale = 1f;
	}

	private void OnHandleClose()
	{
		StopCoroutine("DoCheckingTimeOut");
		_isShowDisconnectMsg = false;
		StateMessagePopupManager.Instance.Close();
		PopupManager.Instance.Close();
		PvPUIController.Instance.onError();
		if (!PhotonNetwork.connected)
		{
			if (GameCenterMultiplayerManager.IsConnneted)
			{
				HomeUIController.Instance.DoToGCLobby();
			}
			else
			{
				HomeUIController.Instance.GoToHome();
			}
		}
	}

	private void OnHandleDisconnected()
	{
		StopCoroutine("DoCheckingTimeOut");
		_isShowDisconnectMsg = false;
		isDisconnectedShown = false;
		StateMessagePopupManager.Instance.Close();
		PopupManager.Instance.Close();
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			if (IsPVPEnabled)
			{
				if (PvPManager.Instance.IsPractice)
				{
					if (PvPManager.Instance.IsUsingGameCenter)
					{
						CombatController.Instance.BackToGCLobby();
					}
					else
					{
						CombatController.Instance.BackToPracticeLobby();
					}
				}
				else
				{
					CombatController.Instance.BackToPvpLobby();
				}
			}
			else if (!MultiSummaryController.Instance.IsShowing)
			{
				CombatController.Instance.MissionFinished(false, false);
			}
			else if (GameCenterMultiplayerManager.IsConnneted)
			{
				HomeUIController.Instance.DoToGCLobby();
			}
			else
			{
				HomeUIController.Instance.GoToHome();
			}
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			if (IsPVPEnabled && PhotonNetwork.connected && !PvPManager.Instance.IsUsingGameCenter)
			{
				PvPUIController.Instance.onError();
				return;
			}
			if (GameCenterMultiplayerManager.IsConnneted)
			{
				HomeUIController.Instance.DoToGCLobby();
				return;
			}
			PvPUIController.Instance.hide(false);
			HomeUIController.Instance.GoToHome();
		}
	}

	private void OnLeftRoom()
	{
		StopCoroutine("DoCheckingTimeOut");
		if ((bool)StateMessagePopupManager.Instance)
		{
			StateMessagePopupManager.Instance.Close();
		}
		if (GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			if (!PhotonNetwork.connected && PhotonNetwork.connectionState == ConnectionState.Disconnected)
			{
				ConnectToPhotonCloudServer();
			}
			else
			{
				StartCoroutine("DoCheckingTimeOut", EW2_TimeOutType.BACK_TO_MASTER);
			}
		}
	}

	private void OnConnectedToMaster()
	{
		StopCoroutine("DoCheckingTimeOut");
		if (_multiConnMode == MULTI_CONNECTION_MODE.PURE_PHOTON_MODE && GameManager.Instance.CurrentState == GameManager.State.HOME && !IsPVPEnabled && GameManager.Instance.SelectedTowerId != null)
		{
			LobbyController.Instance.Show();
		}
	}

	private void OnJoinedRoom()
	{
		StopCoroutine("DoCheckingTimeOut");
		StateMessagePopupManager.Instance.Close();
		_isMultiplayerEnabled = true;
		Logger.log(LOG_TYPE.NetworkDebug, "Connected to server");
		_NID = PhotonNetwork.player.ID - 1;
		for (int i = 0; i < LobbyController.Instance.lobbyCards.Length; i++)
		{
			if (LobbyController.Instance.lobbyCards[i] != null && LobbyController.Instance.lobbyCards[i].IsMatching)
			{
				if (PhotonNetwork.room.playerCount < PhotonNetwork.room.maxPlayers)
				{
					LobbyController.Instance.lobbyCards[i]._matchButton.SetControlState(UIButton.CONTROL_STATE.NORMAL);
					LobbyController.Instance.handCtrl.SelectedBtn = LobbyController.Instance.lobbyCards[i].GetComponent<ButtonLink>();
				}
				break;
			}
		}
		SetPlayerInfo();
		if (IsPVPEnabled && PvPUIController.Instance != null)
		{
			if (PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
			{
				PvPUIController.Instance.onJoinRoom();
			}
			else
			{
				PvPUIController.Instance._panel.Dismiss();
				HomeUIController.Instance.GoToRoom();
				RoomController.Instance.Show();
			}
		}
		if (PhotonNetwork.isMasterClient)
		{
			IntentionManager.Instance.onCreateRoom();
		}
		IntentionManager.Instance.onJoinRoom();
		if (!IsMasterClient)
		{
			_isConnected = true;
		}
	}

	private void OnDisconnectedFromServer(NetworkDisconnection info)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			return;
		}
		_isMultiplayerEnabled = false;
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && IsShowDisconnectMsg)
		{
			if ((bool)StateMessagePopupManager.Instance)
			{
				StateMessagePopupManager.Instance.Close();
			}
			if (IsShowDisconnectMsg)
			{
				string message = LanguageTextManager.GetString("IDS_MULTI_DISCONNECTED_FROM_SERVER");
				ButtonConfig buttonConfig = new ButtonConfig();
				buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
				buttonConfig.script = this;
				buttonConfig._method = "OnHandleDisconnected";
				GameManager.Instance.ShowStateMessagePopup(message, buttonConfig, null);
			}
			if (PvPUIController.Instance != null)
			{
				PvPUIController.Instance.onError();
			}
		}
	}

	private void LogCallback(string condition, string stackTrace, LogType type)
	{
		if (type == LogType.Error && condition.StartsWith("Receiving NAT punchthrough attempt from target", StringComparison.Ordinal))
		{
			OnFailedToConnect(NetworkConnectionError.NATPunchthroughFailed);
		}
	}

	private void OnFailedToConnect(NetworkConnectionError error)
	{
		_isPhotonEnabled = true;
		Logger.log(LOG_TYPE.NetworkDebug, "Could not connect to server: " + error);
	}

	private void OnPhotonCreateRoomFailed()
	{
		_isServer = false;
		_isMultiplayerEnabled = false;
		string message = LanguageTextManager.GetString("IDS_MULTI_FAILED_CREATE_GAME");
		string buttonText = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
		PopupManager.Instance.ShowGeneralPopup(message, buttonText, PopupManager.Instance, "Close");
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.onError();
		}
		IntentionManager.Instance.onCreateRoomFail();
	}

	private void OnDisconnectedFromPhoton()
	{
		if (!Instance.IsPhotonEnabled)
		{
			return;
		}
		Logger.log(LOG_TYPE.PvPBattle, "OnDisconnectedFromPhoton");
		_isMultiplayerEnabled = false;
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			if (Instance.IsPVPEnabled)
			{
				if (!PvPManager.Instance.IsUsingGameCenter || IsShowDisconnectMsg)
				{
					if ((bool)StateMessagePopupManager.Instance)
					{
						StateMessagePopupManager.Instance.Close();
					}
					if ((PvPManager.Instance.IsPvPFighting && PvPManager.Instance.CurRound > 0) || (!PvPManager.Instance.IsPvPFighting && PvPManager.Instance.CurRound == 0))
					{
						string message = LanguageTextManager.GetString("IDS_MULTI_DISCONNECTED_FROM_SERVER");
						ButtonConfig buttonConfig = new ButtonConfig();
						buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
						buttonConfig.script = this;
						buttonConfig._method = "OnHandleDisconnected";
						GameManager.Instance.ShowStateMessagePopup(message, buttonConfig, null);
					}
					if (PvPUIController.Instance != null)
					{
						PvPUIController.Instance.onError();
					}
				}
				if (wasRoomMaster || _isServer)
				{
					ResetNickname();
					_isServer = false;
				}
				PvPManager.Instance.CurRound = 0;
				PvPManager.Instance.OnSelfDisconnected();
			}
			else
			{
				if (!IsShowDisconnectMsg)
				{
					return;
				}
				if ((bool)StateMessagePopupManager.Instance)
				{
					StateMessagePopupManager.Instance.Close();
				}
				if (IsShowDisconnectMsg)
				{
					string message2 = LanguageTextManager.GetString("IDS_MULTI_DISCONNECTED_FROM_SERVER");
					ButtonConfig buttonConfig2 = new ButtonConfig();
					buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
					buttonConfig2.script = this;
					buttonConfig2._method = "OnHandleDisconnected";
					GameManager.Instance.ShowStateMessagePopup(message2, buttonConfig2, null);
				}
				if (PvPUIController.Instance != null)
				{
					PvPUIController.Instance.onError();
				}
			}
		}
		IntentionManager.Instance.onDisconnect();
		SendMessage("OnEventDisconnectFromServer", SendMessageOptions.DontRequireReceiver);
	}

	private void OnFailedToConnectToPhoton()
	{
		StopCoroutine("DoConnectToServer");
		timeElapsedConnecting = 0f;
		StateMessagePopupManager.Instance.Close();
		_isServer = false;
		_isMultiplayerEnabled = false;
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_MULTI_RETRY");
		buttonConfig.script = this;
		buttonConfig._method = "Retry";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
		buttonConfig2.script = this;
		buttonConfig2._method = "OnHandleDisconnected";
		IsShowDisconnectMsg = false;
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.onError();
		}
		IntentionManager.Instance.onDisconnect();
		GameManager.Instance.ShowStateMessagePopup(LanguageTextManager.GetString("IDS_MULTI_CANNOT_CONNECT_TO_SERVER"), buttonConfig2, null);
	}

	private void OnPhotonJoinRoomFailed()
	{
		StopCoroutine("DoCheckingTimeOut");
		StateMessagePopupManager.Instance.Close();
		string message = LanguageTextManager.GetString("IDS_MULTI_FAILED_JOIN_GAME");
		string buttonText = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
		if (!IsPVPEnabled)
		{
			if (_multiConnMode != MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, RoomController.Instance, "BackToLobby");
			}
			else
			{
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, HomeUIController.Instance, "DoToGCLobby");
			}
		}
		else if (PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter)
		{
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, HomeUIController.Instance, "DoToGCLobby");
		}
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.onJoinRoomFailed();
		}
		IntentionManager.Instance.onJoinRoomFail();
	}

	private void OnPhotonRandomJoinFailed()
	{
		if (_multiConnMode == MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
		{
			if (!IsPVPEnabled)
			{
				LobbyController.Instance.HandleMatching();
			}
			else
			{
				PvPUIController.Instance.HandleMatching();
			}
		}
	}

	private void CancelReconnect()
	{
		StateMessagePopupManager.Instance.Close();
		PopupManager.Instance.Close();
	}

	private void OnNetworkLoadedLevel()
	{
		_isShowDebugInfo = false;
		_isConnected = true;
		if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
		else
		{
			GameManager.Instance.GotoState(GameManager.State.COMBAT, true);
		}
	}

	private IEnumerator OnNetworkLoadedLevelCoroutine()
	{
		_isShowDebugInfo = false;
		_isConnected = true;
		if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
		else
		{
			GameManager.Instance.GotoState(GameManager.State.COMBAT, true);
		}
		yield return null;
		if (!GameManager.Instance.LateGameConst.IsTransferDataInLoading)
		{
			TransferDataEnabled(false);
		}
	}

	public void TryConnect(string guid)
	{
		Logger.log(LOG_TYPE.NetworkDebug, "Try to Connect Server2");
		PhotonNetwork.JoinRoom(roomName);
	}

	private void UpdateInput()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && isDisconnectedShown)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && isDisconnectedShown)
#endif
		{
			OnHandleDisconnected();
		}
	}

	private void Update()
	{
		if ((bool)PopupManager.Instance)
		{
			UpdateInput();
		}
	}

	public void LaunchServer()
	{
		if (!IsPhotonEnabled)
		{
			_useNat = !Network.HavePublicAddress();
			Logger.log(LOG_TYPE.NetworkDebug, "Try to Start Server" + _useNat);
			Network.maxConnections = 2;
			Network.InitializeServer(2, PORT, _useNat);
		}
		SetRoomInfo();
		string[] array = new string[_roomInfo.Count];
		array[0] = RoomCustomPropertiesType.LevelID.ToString();
		array[1] = RoomCustomPropertiesType.PLAYER_LV.ToString();
		array[2] = RoomCustomPropertiesType.Title.ToString();
		array[3] = RoomCustomPropertiesType.C0.ToString();
		if (!IsPVPEnabled)
		{
			array[4] = RoomCustomPropertiesType.C5.ToString();
		}
		else if (IsPVPEnabled)
		{
			if (!PvPManager.Instance.IsPractice)
			{
				array[4] = RoomCustomPropertiesType.C1.ToString();
				array[5] = RoomCustomPropertiesType.C5.ToString();
				array[6] = RoomCustomPropertiesType.C6.ToString();
			}
			else
			{
				array[4] = RoomCustomPropertiesType.C5.ToString();
				array[5] = RoomCustomPropertiesType.C6.ToString();
			}
		}
		bool isVisible = true;
		if (_multiConnMode == MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			isVisible = false;
		}
		string empty = string.Empty;
		PhotonNetwork.CreateRoom(lobbyName: IsPVPEnabled ? PvPUIController.Instance.LobbyID : LobbyController.Instance.SelectedLobbyID, roomName: NickName, isVisible: isVisible, isOpen: true, maxPlayers: (!IsPVPEnabled) ? 2 : PvPManager.Instance.PlayerCount, customRoomProperties: _roomInfo, propsToListInLobby: array, lobbyType: LobbyType.SqlLobby);
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.creatingRoom;
		StartCoroutine("DoCheckingTimeOut", EW2_TimeOutType.CREATEING_ROOM);
	}

	public void Disconnect()
	{
		if (_isServer)
		{
			wasRoomMaster = true;
		}
		else
		{
			wasRoomMaster = false;
		}
		_isServer = false;
		_isMultiplayerEnabled = false;
		PhotonNetwork.Disconnect();
	}

	public void LeaveRoom()
	{
		_isServer = false;
		_isMultiplayerEnabled = false;
		if ((bool)PvPUIController.Instance && (PvPUIController.Instance.IsInRoom || PvPUIController.Instance.IsSearching))
		{
			StartCoroutine("DoCheckingTimeOut", EW2_TimeOutType.LEAVING_ROOM);
		}
	}

	public void JoinRoom(string roomName, string guid)
	{
		Logger.log(LOG_TYPE.NetworkDebug, "Join Room = " + roomName + ", guid = " + guid);
		PhotonNetwork.autoCleanUpPlayerObjects = false;
		_isServer = false;
		_isMultiplayerEnabled = false;
		if (!IsPhotonEnabled)
		{
			Network.Connect(guid);
		}
		PhotonNetwork.JoinRoom(roomName);
		if (!IsPVPEnabled || (PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter))
		{
			PopupManager.Instance.Close();
			string message = LanguageTextManager.GetString("IDS_JOINING_ROOM");
			GameManager.Instance.ShowStateMessagePopup(message, null, null);
		}
		StartCoroutine("DoCheckingTimeOut", EW2_TimeOutType.JOINING_ROOM);
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.joiningRoom;
	}

	public void JoinRandomRoom()
	{
		_isServer = false;
		_isMultiplayerEnabled = false;
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.joiningRoom;
	}

	private void Retry()
	{
		StateMessagePopupManager.Instance.Close();
		PopupManager.Instance.Close();
		ConnectToPhotonCloudServer();
		string nickName = Instance.NickName;
		Logger.log(LOG_TYPE.NetworkDebug, "nickname = " + nickName);
	}

	public void PopUpErrorMessage(string errMsg, string buttonName, string invokeMethodName)
	{
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = buttonName;
		buttonConfig.script = this;
		buttonConfig._method = invokeMethodName;
		GameManager.Instance.ShowStateMessagePopup(errMsg, buttonConfig, null);
	}

	private IEnumerator DoConnectToServer(string serverAddress)
	{
		if (PhotonNetwork.connectionState == ConnectionState.Disconnecting && (!IsPVPEnabled || (PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter)))
		{
			PopupManager.Instance.Close();
			string str = LanguageTextManager.GetString("IDS_MULTI_CONNECTING");
			GameManager.Instance.ShowStateMessagePopup(str, null, null);
			timeElapsedConnecting = 0f;
		}
		while (PhotonNetwork.connectionState == ConnectionState.Disconnecting)
		{
			ConsoleManager.Instance.OutputToConsole("Connecting time elapsed = " + timeElapsedConnecting, EW_OUTPUT_TYPE.NETWORK);
			if (timeElapsedConnecting > CONNECTING_TIME_OUT)
			{
				PopupManager.Instance.Close();
				if ((bool)HomeUIController.Instance && HomeUIController.Instance.isShowingPVP)
				{
					PopUpErrorMessage(LanguageTextManager.GetString("IDS_CONNECTING_TIME_OUT"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
				}
				timeElapsedConnecting = 0f;
				IntentionManager.Instance.onTimeOut();
				yield break;
			}
			yield return new EW2U4WaitForSeconds(0.2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		if (PhotonNetwork.connectionState != ConnectionState.Disconnected || PhotonNetwork.connected)
		{
			yield break;
		}
		string gameVersion = string.Empty;
		string appID = PhotonNetwork.PhotonServerSettings.AppID;
		if (AppManager._isStageBuild)
		{
			gameVersion = EW_CONST.PHOTON_CONNECT_VERSION_STAGE + "_" + GameManager.Instance.DeviceLevel;
			if (IsPVPEnabled)
			{
				gameVersion = gameVersion + "_pvp_mode" + ((!PvPManager.Instance.IsPractice) ? string.Empty : "_practice");
			}
		}
		else if (_multiConnMode == MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
		{
			gameVersion = EW_CONST.PHOTON_CONNECT_VERSION_LIVE + "_" + GameManager.Instance.DeviceLevel;
			if (IsPVPEnabled)
			{
				gameVersion = gameVersion + "_pvp_mode" + ((!PvPManager.Instance.IsPractice) ? string.Empty : "_practice");
			}
		}
		else
		{
			gameVersion = EW_CONST.PHOTON_CONNECT_VERSION_LIVE;
		}
		Logger.log(LOG_TYPE.NetworkDebug, "serverAddress = " + serverAddress);
		int port = 0;
		if (GameManager.Instance.LateGameConst.IsTcpProtocolEnabled)
		{
			port = DEFAULT_TCP_PORT;
			PhotonNetwork.SwitchToProtocol(ConnectionProtocol.Tcp);
		}
		else
		{
			port = DEFAULT_UDP_PORT;
			PhotonNetwork.SwitchToProtocol(ConnectionProtocol.Udp);
		}
		PhotonNetwork.Connect(serverAddress, port, appID, gameVersion);
		string nickName = Instance.NickName;
		Logger.log(LOG_TYPE.NetworkDebug, "nickname = " + nickName);
		StartCoroutine("DoCheckingTimeOut", EW2_TimeOutType.CONNECTING_TO_SERVER);
	}

	public IEnumerator DoCheckingTimeOut(EW2_TimeOutType type)
	{
		timeElapsedConnecting = 0f;
		StateMessagePopupManager.Instance.Close();
		if ((!IsPVPEnabled && type != EW2_TimeOutType.CREATEING_ROOM && type != EW2_TimeOutType.LEAVING_ROOM) || (PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter))
		{
			string str = LanguageTextManager.GetString("IDS_MULTI_CONNECTING");
			GameManager.Instance.ShowStateMessagePopup(str, null, null);
		}
		float timeOut = CONNECTING_TIME_OUT;
		while (timeElapsedConnecting <= timeOut)
		{
			timeElapsedConnecting += Time.deltaTime;
			switch (type)
			{
			case EW2_TimeOutType.CONNECTING_TO_SERVER:
				if (PhotonNetwork.connectionState != ConnectionState.Connected)
				{
					break;
				}
				StateMessagePopupManager.Instance.Close();
				IntentionManager.Instance.onConnectToPhotonSuccess();
				if (_multiConnMode == MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
				{
					if (!IsPVPEnabled)
					{
						HomeUIController.Instance.GoToStageSelect();
					}
				}
				else
				{
					HomeUIController.Instance.OnShowGCLobbyUI();
				}
				yield break;
			case EW2_TimeOutType.LEAVING_ROOM:
				if (IsPVPEnabled)
				{
					StateMessagePopupManager.Instance.Close();
					if (GameManager.Instance.CurrentState == GameManager.State.HOME)
					{
						PvPUIController.Instance.onLeaveRoom();
					}
				}
				break;
			case EW2_TimeOutType.BACK_TO_MASTER:
				StateMessagePopupManager.Instance.Close();
				break;
			}
			yield return null;
		}
		timeElapsedConnecting = 0f;
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.onError();
		}
		IntentionManager.Instance.onTimeOut();
		StateMessagePopupManager.Instance.Close();
		if ((!IsPVPEnabled || (PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter)) && (bool)HomeUIController.Instance && HomeUIController.Instance.isShowingPVP)
		{
			PopUpErrorMessage(LanguageTextManager.GetString("IDS_CONNECTING_TIME_OUT"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
		}
		Logger.log(LOG_TYPE.NetworkDebug, "end of DoCheckingTimeOut , type " + type);
	}

	public string GetStoragedServerAddress()
	{
		if (GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
		{
			int serverAreaId = GameManager.Instance.PlayerProfile.ServerAreaId;
			if (IsPVPEnabled)
			{
				return GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS_PVP[serverAreaId];
			}
			return GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS[serverAreaId];
		}
		return GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS[0];
	}

	public void ConnectToPhotonCloudServer()
	{
		PhotonNetwork.offlineMode = false;
		string serverAddress = PhotonNetwork.PhotonServerSettings.ServerAddress;
		ConnectToPhotonCloudServer(serverAddress);
	}

	public void ConnectToPhotonCloudServer(string serverAddress)
	{
		_isServer = false;
		_isMultiplayerEnabled = false;
		StartCoroutine("DoConnectToServer", serverAddress);
	}

	public void StartLevel()
	{
		CombatController.BULLET_RANDOM_SEED = Time.realtimeSinceStartup;
		if (PGSNetworkManager.UsingPGS)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, PGSNetworkManager.Method_Names.OnNetworkLoadedLevel.ToString(), GameManager.Instance.SelectedStageId, CombatController.BULLET_RANDOM_SEED);
			packet.SendPacket(true);
			PGSNetworkManager.Instance.OnNetworkLoadedLevel(packet);
		}
		else if (Instance.IsPhotonEnabled)
		{
			Instance.PhotonView.RPC("OnRPCNetworkLoadedLevel", PhotonTargets.AllBuffered, GameManager.Instance.SelectedStageId, CombatController.BULLET_RANDOM_SEED);
		}
		else
		{
			Instance.GetComponent<NetworkView>().RPC("OnRPCNetworkLoadedLevel", RPCMode.AllBuffered, GameManager.Instance.SelectedStageId, CombatController.BULLET_RANDOM_SEED);
		}
	}

	public void TestConnection()
	{
	}

	public IEnumerator DoTestConnection()
	{
		connectionTestResult = Network.TestConnection();
		switch (connectionTestResult)
		{
		case ConnectionTesterStatus.Error:
			testMessage = "Problem determining NAT capabilities";
			doneTesting = true;
			break;
		case ConnectionTesterStatus.Undetermined:
			testMessage = "Undetermined NAT capabilities";
			doneTesting = false;
			break;
		case ConnectionTesterStatus.PublicIPIsConnectable:
			testMessage = "Directly connectable public IP address.";
			_useNat = false;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.PublicIPPortBlocked:
			testMessage = "Non-connectable public IP address (port " + PORT + " blocked), running a server is impossible.";
			_useNat = false;
			if (!probingPublicIP)
			{
				connectionTestResult = Network.TestConnectionNAT();
				probingPublicIP = true;
				testStatus = "Testing if blocked public IP can be circumvented";
				timer = Time.time + 10f;
			}
			else if (Time.time > timer)
			{
				probingPublicIP = false;
				_useNat = true;
				doneTesting = true;
			}
			break;
		case ConnectionTesterStatus.PublicIPNoServerStarted:
			testMessage = "Public IP address but server not initialized, it must be started to check server accessibility. Restart connection test when ready.";
			break;
		case ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted:
			testMessage = "Limited NAT punchthrough capabilities. Cannot connect to all types of NAT servers. Running a server is ill advised as not everyone can connect.";
			_useNat = true;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.LimitedNATPunchthroughSymmetric:
			testMessage = "Limited NAT punchthrough capabilities. Cannot connect to all types of NAT servers. Running a server is ill advised as not everyone can connect.";
			_useNat = true;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.NATpunchthroughFullCone:
		case ConnectionTesterStatus.NATpunchthroughAddressRestrictedCone:
			testMessage = "NAT punchthrough capable. Can connect to all servers and receive connections from all clients. Enabling NAT punchthrough functionality.";
			_useNat = true;
			doneTesting = true;
			break;
		default:
			testMessage = "Error in test routine, got " + connectionTestResult;
			break;
		}
		if (doneTesting)
		{
			Debug.Log("_useNat = " + _useNat);
			if (_useNat)
			{
				shouldEnableNatMessage = "When starting a server the NAT punchthrough feature should be enabled (useNat parameter)";
			}
			else
			{
				shouldEnableNatMessage = "NAT punchthrough not needed";
			}
			testStatus = "Done testing";
			Debug.Log(testMessage);
			Debug.Log(testMessage);
			Debug.Log(shouldEnableNatMessage);
			Debug.Log(testStatus);
		}
		else
		{
			yield return new EW2U4WaitForSeconds(0.2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			yield return StartCoroutine(DoTestConnection());
		}
	}

	public bool CanConnectTo(ConnectionTesterStatus type1, ConnectionTesterStatus type2)
	{
		if (type1 == ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted && type2 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric)
		{
			return false;
		}
		if (type1 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric && type2 == ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted)
		{
			return false;
		}
		if (type1 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric && type2 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric)
		{
			return false;
		}
		return true;
	}

	private void OnServerInitialized()
	{
		Debug.Log("OnServerInitialized ...... _useNat = " + _useNat);
		string text = "==> GUID is " + Network.player.guid + ". Use this on clients to connect with NAT punchthrough.";
		string text2 = text;
		text = text2 + "\n==> Local IP/port is " + Network.player.ipAddress + "/" + Network.player.port;
		text2 = text;
		text = text2 + "\n==> external IP/port is " + Network.player.externalIP + "/" + Network.player.externalPort + ". Use this on clients to connect directly.";
		Debug.Log(text);
		ConsoleManager.Instance.OutputToConsole(text, EW_OUTPUT_TYPE.NETWORK);
	}

	private void OnConnectedToServer()
	{
		_isMultiplayerEnabled = true;
		ConsoleManager.Instance.OutputToConsole("Connected to server", EW_OUTPUT_TYPE.NETWORK);
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.onConnectedToServer();
		}
		IntentionManager.Instance.onConnectToPhotonSuccess();
	}

	public void BindNetworkComponent(GameObject observer, string observerPrefabName, Vector3 position, Quaternion rotation)
	{
		if (IsPhotonEnabled)
		{
			IObjectEW component = observer.GetComponent<IObjectEW>();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (component.Networkcontroller == null)
			{
				GameObject gameObject = GameObjectPool.Instance.AcquireLocal(NetworkSyncComponentPrefab, Vector3.zero, Quaternion.identity);
				NetworkComponentController component2 = gameObject.GetComponent<NetworkComponentController>();
				component2._networkSyncCom.gameObject.SetActive(false);
				if (component2._thisPhotonViewUnreliable.owner == null || component2._thisPhotonViewReliable.owner == null || component2._thisPhotonViewRPC.owner == null)
				{
					num = PhotonNetwork.AllocateViewID();
					num2 = PhotonNetwork.AllocateViewID();
					num3 = PhotonNetwork.AllocateViewID();
				}
				else
				{
					num = component2._thisPhotonViewReliable.viewID;
					num2 = component2._thisPhotonViewUnreliable.viewID;
					num3 = component2._thisPhotonViewRPC.viewID;
				}
				component2.BindNetworkViewByPhoton(component, num, num2, num3);
			}
			else
			{
				component.Networkcontroller._networkSyncCom.gameObject.SetActive(false);
				if (component.Networkcontroller._thisPhotonViewUnreliable.owner == null || component.Networkcontroller._thisPhotonViewReliable.owner == null || component.Networkcontroller._thisPhotonViewRPC.owner == null)
				{
					num = PhotonNetwork.AllocateViewID();
					num2 = PhotonNetwork.AllocateViewID();
					num3 = PhotonNetwork.AllocateViewID();
				}
				else
				{
					num = component.Networkcontroller._thisPhotonViewReliable.viewID;
					num2 = component.Networkcontroller._thisPhotonViewUnreliable.viewID;
					num3 = component.Networkcontroller._thisPhotonViewRPC.viewID;
				}
				component.Networkcontroller.BindNetworkViewByPhoton(component, num, num2, num3);
			}
			Instance.PhotonView.RPC("OnRPCNetworkInstanceObjectByPhoton", PhotonTargets.Others, num, num2, num3, observerPrefabName, position, rotation);
			return;
		}
		NetworkViewID networkViewID = default(NetworkViewID);
		NetworkViewID networkViewID2 = default(NetworkViewID);
		NetworkViewID networkViewID3 = default(NetworkViewID);
		if (!PGSNetworkManager.UsingPGS)
		{
			networkViewID = Network.AllocateViewID();
			networkViewID2 = Network.AllocateViewID();
			networkViewID3 = Network.AllocateViewID();
		}
		IObjectEW component3 = observer.GetComponent<IObjectEW>();
		if (component3.Networkcontroller == null)
		{
			GameObject gameObject2 = GameObjectPool.Instance.AcquireLocal(NetworkSyncComponentPrefab, Vector3.zero, Quaternion.identity);
			NetworkComponentController component4 = gameObject2.GetComponent<NetworkComponentController>();
			if (PGSNetworkManager.UsingPGS)
			{
				component4.ownerID = PGSNetworkManager.Instance.LocalParticipant.ParticipantID;
				component4.tag = PGSNetworkManager.Instance.GetNewGameObjectTag(component4.name);
				component4.guid = PGSNetworkManager.GetNewGUID();
			}
			component4._photonSyncCom.gameObject.SetActive(false);
			component4.BindNetworkViewByUnity(component3, networkViewID, networkViewID2, networkViewID3);
		}
		else
		{
			component3.Networkcontroller._photonSyncCom.gameObject.SetActive(false);
			component3.Networkcontroller.BindNetworkViewByUnity(component3, networkViewID, networkViewID2, networkViewID3);
		}
		if (PGSNetworkManager.UsingPGS)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnNetworkInstanceObject", observerPrefabName, component3.Networkcontroller.ownerID, component3.Networkcontroller.tag, component3.Networkcontroller.guid, position, rotation);
			packet.SendPacket(true);
			ActionController actionController = (ActionController)component3;
			if (actionController == null)
			{
				Logger.logError(LOG_TYPE.Normal, "OnNetworkInstanceObject AC is NULL!!");
			}
			PGSNetworkManager.Instance.GUIDToActionControllerMap[actionController.Networkcontroller.guid] = actionController;
		}
		else
		{
			Instance.GetComponent<NetworkView>().RPC("OnRPCNetworkInstanceObjectByUnity", RPCMode.Others, networkViewID, networkViewID2, networkViewID3, observerPrefabName, position, rotation);
		}
	}

	public void TransferDataEnabled(bool isEnable)
	{
		if (IsPhotonEnabled)
		{
			PhotonNetwork.isMessageQueueRunning = isEnable;
			PhotonNetwork.SetSendingEnabled(0, isEnable);
		}
		else
		{
			Network.isMessageQueueRunning = isEnable;
			Network.SetSendingEnabled(0, isEnable);
		}
	}

	[RPC]
	private void OnRPCNetworkLoadedLevel(string stageID, float bullet_random_seed)
	{
		LoadLevelSuccessPlayerList_Unity.Clear();
		LoadLevelSuccessPlayerList.Clear();
		if (Instance._isPhotonEnabled)
		{
			_playerCountStartLevel = PhotonNetwork.playerList.Length;
		}
		else
		{
			_playerCountStartLevel = Network.connections.Length + 1;
		}
		GameManager.Instance.SelectedStageId = stageID.ToString();
		char c = '_';
		string[] array = stageID.Split(c);
		short num = short.Parse(array[3]);
		Logger.log(LOG_TYPE.NetworkDebug, "Loading level " + array[1] + " with prefix " + num);
		lastLevelPrefix = num;
		Logger.log(LOG_TYPE.NetworkDebug, "lastLevelPrefix = " + lastLevelPrefix);
		if (GameManager.Instance.LateGameConst.IsTransferDataInLoading)
		{
			TransferDataEnabled(false);
		}
		if (GameManager.Instance.LateGameConst.IsTransferDataInLoading)
		{
			TransferDataEnabled(true);
			OnNetworkLoadedLevel();
		}
		else
		{
			StartCoroutine("OnNetworkLoadedLevelCoroutine");
		}
	}

	[RPC]
	private void OnRPCLoadLevelFinish(bool isSuccess, PhotonMessageInfo info)
	{
		LoadLevelSuccessPlayerList.Add(info.sender);
	}

	[RPC]
	private void OnRPCLoadLevelFinishUnity(bool isSuccess, NetworkMessageInfo info)
	{
		LoadLevelSuccessPlayerList_Unity.Add(info.sender);
	}

	[RPC]
	private void OnRPCNetworkInstanceObjectByPhoton(int reliable_ID, int UnReliable_ID, int RPC_ID, string prefabName, Vector3 position, Quaternion rotation, PhotonMessageInfo info)
	{
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		bool flag = false;
		for (int i = 0; i < CombatController.Instance._playerPrefabNames.Length; i++)
		{
			if (prefabName.Equals(CombatController.Instance._playerPrefabNames[i]))
			{
				gameObject = ((i != 1) ? CombatController.Instance.PlayerDualPrefab : CombatController.Instance.PlayerPrefab);
				gameObject2 = GameManager.Instance.InstanceObjectLocal(gameObject, position, rotation);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			bool isUsePool = false;
			gameObject = CombatController.Instance.GetEnemyPrefabByName(prefabName, out isUsePool);
			gameObject2 = GameObjectPool.Instance.AcquireLocal(gameObject, position, rotation);
		}
		IObjectEW component = gameObject2.GetComponent<IObjectEW>();
		GameObject gameObject3 = GameObjectPool.Instance.AcquireLocal(NetworkSyncComponentPrefab, Vector3.zero, Quaternion.identity);
		NetworkComponentController component2 = gameObject3.GetComponent<NetworkComponentController>();
		component2._networkSyncCom.gameObject.SetActive(false);
		component2.BindNetworkViewByPhoton(component, reliable_ID, UnReliable_ID, RPC_ID);
		if (component.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
		{
			if (CombatController.Instance.IsArenaLevel())
			{
				component.transform.localScale *= CombatController.EnemyCommonScaleFactor;
			}
			CombatController.Instance.Enemys.Add((ActionController)component);
		}
	}

	public void OnNetworkInstanceObject(string prefabName, string ownerID, string tag, string guid, Vector3 position, Quaternion rotation)
	{
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		bool flag = false;
		for (int i = 0; i < CombatController.Instance._playerPrefabNames.Length; i++)
		{
			if (prefabName.Equals(CombatController.Instance._playerPrefabNames[i]))
			{
				gameObject = ((i != 1) ? CombatController.Instance.PlayerDualPrefab : CombatController.Instance.PlayerPrefab);
				gameObject2 = GameManager.Instance.InstanceObjectLocal(gameObject, position, rotation);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			bool isUsePool = false;
			gameObject = CombatController.Instance.GetEnemyPrefabByName(prefabName, out isUsePool);
			gameObject2 = GameObjectPool.Instance.AcquireLocal(gameObject, position, rotation);
		}
		IObjectEW component = gameObject2.GetComponent<IObjectEW>();
		GameObject gameObject3 = GameObjectPool.Instance.AcquireLocal(NetworkSyncComponentPrefab, Vector3.zero, Quaternion.identity);
		NetworkComponentController component2 = gameObject3.GetComponent<NetworkComponentController>();
		component2.ownerID = ownerID;
		component2.tag = tag;
		component2.guid = guid;
		component2._networkSyncCom.gameObject.SetActive(true);
		component2.BindNetworkViewByUnity(component, default(NetworkViewID), default(NetworkViewID), default(NetworkViewID));
		if (component.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
		{
			if (CombatController.Instance.IsArenaLevel())
			{
				component.transform.localScale *= CombatController.EnemyCommonScaleFactor;
			}
			CombatController.Instance.Enemys.Add((ActionController)component);
		}
		ActionController actionController = (ActionController)component;
		if (actionController == null)
		{
			Logger.logError(LOG_TYPE.Normal, "OnNetworkInstanceObject AC is NULL!!");
		}
		PGSNetworkManager.Instance.GUIDToActionControllerMap[actionController.Networkcontroller.guid] = actionController;
	}

	[RPC]
	private void OnRPCNetworkInstanceObjectByUnity(NetworkViewID reliable_ID, NetworkViewID UnReliable_ID, NetworkViewID RPC_ID, string prefabName, Vector3 position, Quaternion rotation, NetworkMessageInfo info)
	{
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		bool flag = false;
		for (int i = 0; i < CombatController.Instance._playerPrefabNames.Length; i++)
		{
			if (prefabName.Equals(CombatController.Instance._playerPrefabNames[i]))
			{
				gameObject = ((i != 1) ? CombatController.Instance.PlayerDualPrefab : CombatController.Instance.PlayerPrefab);
				gameObject2 = GameManager.Instance.InstanceObjectLocal(gameObject, position, rotation);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			bool isUsePool = false;
			gameObject = CombatController.Instance.GetEnemyPrefabByName(prefabName, out isUsePool);
			gameObject2 = GameObjectPool.Instance.AcquireLocal(gameObject, position, rotation, isUsePool);
		}
		IObjectEW component = gameObject2.GetComponent<IObjectEW>();
		GameObject gameObject3 = GameObjectPool.Instance.AcquireLocal(NetworkSyncComponentPrefab, Vector3.zero, Quaternion.identity);
		NetworkComponentController component2 = gameObject3.GetComponent<NetworkComponentController>();
		component2._networkSyncCom.gameObject.SetActive(true);
		component2.BindNetworkViewByUnity(component, reliable_ID, UnReliable_ID, RPC_ID);
		if (component.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
		{
			CombatController.Instance.Enemys.Add((ActionController)component);
		}
	}
}
