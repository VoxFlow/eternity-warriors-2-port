using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Glu.Plugins.AMiscUtils;
using Glu.Plugins.ASocial;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PGSNetworkManager : MonoBehaviour
{
	public enum Lobby_Status
	{
		CHILLING = 0,
		WAITING_FOR_ROOM_CREATION = 1,
		WAITING_FOR_PLAYERS = 2,
		DETERMINING_ROOM_CREATOR = 3,
		DETERMINING_LEVEL_IS_UNLOCKED = 4,
		EXCHANGING_ROOMINFO = 5,
		EXCHANGING_CUTOM_PLAYERINFO = 6,
		FINDING_IDEAL_PLAYERS = 7,
		SELECTING_LEVEL = 8,
		STARTING_MATCH = 9,
		IN_A_MATCH = 10
	}

	public enum Method_Names
	{
		ReceiveRoomInfo = 0,
		ReceivePlayerInfo = 1,
		OnNetworkLoadedLevel = 2,
		OnNetworkInstanceObject = 3
	}

	public enum NetworkSync_Method_Type
	{
		UpdateTranslation = 0,
		OnRPCChangeState = 1,
		UpdateGeneric = 2,
		OnRPCDestroyObject = 3,
		OnRPCBind = 4,
		OnNetworkHurt = 5,
		OnRPCPlayEffect = 6,
		OnRPCShowShield = 7,
		OnRPCSetNextBossState = 8,
		OnRPCSetBossIsGod = 9
	}

	private enum PlayerMatching_Issue_Type
	{
		Unknown = 0,
		VersionNamePlusDeviceLevel = 1,
		RoomCreatorIDNull = 2,
		LevelLocked = 3
	}

	public enum EW2_TimeOutType
	{
		CONNECTING_TO_SERVER = 0,
		DISCONNECTING_FROM_SERVER = 1,
		CREATEING_ROOM = 2,
		JOINING_ROOM = 3,
		LEAVING_ROOM = 4,
		MATCHING = 5
	}

	public const string gameObjectName = "PGSNetworkManager_GO";

	public const int MIN_PLAYERS = 1;

	public const int MAX_PLAYERS = 2;

	public static List<string> NetworkSync_Methods = new List<string> { "UpdateTranslation", "OnRPCChangeState", "UpdateGeneric", "OnRPCDestroyObject", "OnRPCBind", "OnNetworkHurt", "OnRPCPlayEffect", "OnRPCShowShield", "OnRPCSetNextBossState", "OnRPCSetBossIsGod" };

	private static PGSNetworkManager instance = null;

	private bool _isCreateRoom;

	public bool _isAutoMatchMode;

	private Lobby_Status _status;

	public Hashtable RoomInfo;

	public Hashtable PlayerInfo;

	public Hashtable ParticipantsInfo;

	private bool isServer;

	private int loadedPlayersCount;

	private bool isResolvingCloudDataConflict;

	private bool signInFailed;

	private List<GameObject> gameObjectsForMessaging;

	private int lastLevelPrefix;

	private static int counter = 0;

	private static float animTimer = 0f;

	private Glu.Plugins.AMiscUtils.Logger Log;

	private Dictionary<string, string> GameObjectTags;

	public Hashtable GUIDToActionControllerMap;

	private Hashtable PreviouslyFoundGameObjects;

	private Hashtable MessagesPendingProcessing;

	private bool invitationSender;

	private string otherPlayersSelectedLevelID;

	private int connectionFailCount;

	public static PGSNetworkManager Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject gameObject = new GameObject("PGSNetworkManager_GO");
				EW2U4DontDestroy.Apply(gameObject);   // CD-050: Unity 4 DontDestroyOnLoad rule (EW2U4DontDestroy)
				gameObject.AddComponent<PGSNetworkManager>();
				instance = gameObject.GetComponent<PGSNetworkManager>();
			}
			return instance;
		}
	}

	public static bool UsingPGS
	{
		get
		{
			return true;
		}
	}

	public bool IsMultiplayerMode
	{
		get
		{
			return _status > Lobby_Status.CHILLING;
		}
	}

	public bool IsPVPEnabled { get; set; }

	public bool IsAutoMatchMode
	{
		get
		{
			return _isAutoMatchMode;
		}
		set
		{
			_isAutoMatchMode = value;
		}
	}

	public Lobby_Status MP_Lobby_Status
	{
		get
		{
			return _status;
		}
	}

	public int PlayerCountStartLevel
	{
		get
		{
			return PlayGameServices.Participants.Count;
		}
	}

	public PlayGameServices.Participant LocalParticipant
	{
		get
		{
			return PlayGameServices.GetLocalParticipant();
		}
	}

	public bool IsServer
	{
		get
		{
			return LocalParticipant.IsRoomCreator;
		}
	}

	public int LoadedPlayersCount
	{
		get
		{
			return loadedPlayersCount;
		}
	}

	public bool IsResolvingCloudDataConflict
	{
		get
		{
			return isResolvingCloudDataConflict;
		}
	}

	public bool SiginToPGSFailed
	{
		get
		{
			return signInFailed;
		}
	}

	public void Init()
	{
		PlayGameServices.Init();
		MultiplayerPacketManager.Instance.Init();
		RoomInfo = new Hashtable();
		PlayerInfo = new Hashtable();
		ParticipantsInfo = new Hashtable();
		gameObjectsForMessaging = new List<GameObject>();
		GameObjectTags = new Dictionary<string, string>();
		PreviouslyFoundGameObjects = new Hashtable();
		GUIDToActionControllerMap = new Hashtable();
		MessagesPendingProcessing = new Hashtable();
		Log = new Glu.Plugins.AMiscUtils.Logger("PGSNetworkManager");
		Reset();
	}

	public void ResetLoadedPlayersCount()
	{
		loadedPlayersCount = 0;
	}

	public void Reset()
	{
		PlayGameServices.LeaveMatch();
		Logger.log(LOG_TYPE.Normal, "PGS Version Num " + EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex]);
		PlayGameServices.SetRoomVariant(EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex]);
		_status = Lobby_Status.CHILLING;
		_isAutoMatchMode = false;
		_isCreateRoom = false;
		invitationSender = false;
		RoomInfo.Clear();
		PlayerInfo.Clear();
		ParticipantsInfo.Clear();
		gameObjectsForMessaging.Clear();
		GameObjectTags.Clear();
		PreviouslyFoundGameObjects.Clear();
		MessagesPendingProcessing.Clear();
		MultiplayerPacketManager.Instance.Reset();
		GUIDToActionControllerMap.Clear();
		NetworkManager.Instance.NID = 0;
		if (PopupManager.Instance != null)
		{
			PopupManager.Instance.Close();
		}
	}

	public void ResetRoom()
	{
		PlayGameServices.LeaveMatch();
		Logger.log(LOG_TYPE.Normal, "PGS Version Num " + EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex]);
		PlayGameServices.SetRoomVariant(EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex]);
		RoomInfo.Clear();
		PlayerInfo.Clear();
		ParticipantsInfo.Clear();
		gameObjectsForMessaging.Clear();
		GameObjectTags.Clear();
		PreviouslyFoundGameObjects.Clear();
		MessagesPendingProcessing.Clear();
		MultiplayerPacketManager.Instance.Reset();
		GUIDToActionControllerMap.Clear();
		NetworkManager.Instance.NID = 0;
		if (PopupManager.Instance != null)
		{
			PopupManager.Instance.Close();
		}
	}

	public void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			if (IsPVPEnabled)
			{
				PvPManager.Instance.OnSelfDisconnected();
			}
			else
			{
				HandlePlayerDisconnection();
			}
		}
	}

	public void AutoMatch()
	{
		Logger.log(LOG_TYPE.Normal, "AutoMatch");
		Reset();
		PlayGameServices.AutoMatch(1, 2);
		invitationSender = false;
		if (PlayGameServices.IsSignedIn)
		{
			SetPlayerInfo();
			string message = LanguageTextManager.GetString("IDS_GAMECENTER_CREATE_ROOM");
			PopupManager.Instance.ShowTextPopup(message);
			_isAutoMatchMode = true;
			_status = Lobby_Status.WAITING_FOR_ROOM_CREATION;
			animTimer = Time.realtimeSinceStartup;
		}
	}

	public void InviteFriends()
	{
		Logger.log(LOG_TYPE.Normal, "InviteFriends");
		Reset();
		LevelData item = GameManager.Instance.LevelManager[GameManager.Instance.SelectedStageId];
		List<LevelData> sortedLevelList = GameManager.Instance.LevelManager.GetSortedLevelList();
		int num = sortedLevelList.IndexOf(item) + 1;
		Logger.log(LOG_TYPE.Normal, "PGS Version Num " + EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex] + "InviteVariant = " + num);
		PlayGameServices.SetRoomVariant(EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex] + num);
		PlayGameServices.SendInvites(1, 1);
		_isAutoMatchMode = false;
		_isCreateRoom = false;
		invitationSender = true;
	}

	public void CreateRoom()
	{
		Logger.log(LOG_TYPE.Normal, "CreateRoom");
		Reset();
		LevelData item = GameManager.Instance.LevelManager[GameManager.Instance.SelectedStageId];
		List<LevelData> sortedLevelList = GameManager.Instance.LevelManager.GetSortedLevelList();
		int num = sortedLevelList.IndexOf(item) + 1;
		Logger.log(LOG_TYPE.Normal, "PGS Version Num " + EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex] + "InviteVariant = " + num);
		PlayGameServices.SetRoomVariant(EW_CONST.PGS_CONNECT_VERSION[GameManager.Instance.DeviceLevelToIndex] + num);
		PlayGameServices.AutoMatch(1, 2);
		invitationSender = false;
		if (PlayGameServices.IsSignedIn)
		{
			SetPlayerInfo();
			string text = LanguageTextManager.GetString("IDS_GAMECENTER_CREATE_ROOM");
			_isAutoMatchMode = true;
			_isCreateRoom = true;
			_status = Lobby_Status.WAITING_FOR_ROOM_CREATION;
			animTimer = Time.realtimeSinceStartup;
		}
	}

	public void CreateRoomForPvP(bool inviteFriends = false)
	{
		Logger.log(LOG_TYPE.Normal, "CreateRoomForPvP()");
		Reset();
		PlayGameServices.SetRoomVariant(GetRoomVariantForPvP(PvPManager.Instance.IsPractice));
		PlayGameServices.AutoMatch(1, 2);
		invitationSender = false;
		if (PlayGameServices.IsSignedIn)
		{
			_isAutoMatchMode = true;
			_status = Lobby_Status.WAITING_FOR_ROOM_CREATION;
		}
	}

	public void InviteFriendsForPvP()
	{
		Logger.log(LOG_TYPE.Normal, "CreateRoomForPvP()");
		Reset();
		PlayGameServices.SetRoomVariant(GetRoomVariantForPvP(PvPManager.Instance.IsPractice));
		PlayGameServices.SendInvites(1, 1);
		invitationSender = true;
		if (PlayGameServices.IsSignedIn)
		{
			_status = Lobby_Status.WAITING_FOR_PLAYERS;
		}
	}

	public int GetRoomVariantForPvP(bool isPractice)
	{
		bool flag = PvPManager.Instance.UsePowerScoreForPvP();
		Logger.log(LOG_TYPE.Normal, "GetRoomVariantForPvP(isPractice) | usePowerScore?" + flag + " |PvPManager.Instance.PowerScore=" + PvPManager.Instance.PowerScore + " |PvPManager.Instance.Score=" + PvPManager.Instance.Score);
		int num = 0;
		int num2 = (isPractice ? EW_CONST.PGS_PVP_POWERSCORE_START_IDX_FOR_PRACTICE : ((!flag) ? EW_CONST.PGS_PVP_SCORE_START_IDX_FOR_TOURNEMENT : EW_CONST.PGS_PVP_POWERSCORE_START_IDX_FOR_TOURNEMENT));
		Logger.log(LOG_TYPE.Normal, "initial start index = " + num2);
		float num3 = ((!flag) ? ((float)PvPManager.Instance.Score / 2.1474836E+09f * (float)EW_CONST.PGS_PVP_SCALE_FACTOR) : ((float)PvPManager.Instance.PowerScore / (float)EW_CONST.PGS_PVP_MAX_POWERSCORE * (float)EW_CONST.PGS_PVP_SCALE_FACTOR));
		Logger.log(LOG_TYPE.Normal, "scaledPowerVariant = " + num3);
		num = (int)Math.Round(num3, 0);
		return num + num2;
	}

	public void SetRoomInfo()
	{
		RoomInfo.Clear();
		if (_isAutoMatchMode && !_isCreateRoom)
		{
			GameManager.Instance.SelectedStageId = PickRandomRoom();
		}
		RoomInfo[NetworkManager.RoomCustomPropertiesType.LevelID.ToString()] = GameManager.Instance.SelectedStageId;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		RoomInfo[NetworkManager.RoomCustomPropertiesType.PLAYER_LV.ToString()] = currentLevel;
		RoomInfo[NetworkManager.RoomCustomPropertiesType.Title.ToString()] = GameManager.Instance.GetCurrentTitleData()._id;
	}

	public string GetNewGameObjectTag(string _gameObjectName)
	{
		if (!GameObjectTags.ContainsKey(_gameObjectName))
		{
			GameObjectTags.Add(_gameObjectName, "tag" + GameObjectTags.Count);
		}
		return GameObjectTags[_gameObjectName];
	}

	private void SetPlayerInfo()
	{
		PlayerInfo.Clear();
		PlayerInfo.Add(NetworkManager.PlayerCustomPropertiesType.Level.ToString(), GameManager.Instance.PlayerProfile.CurrentLevel.ToString());
		PlayerInfo.Add(NetworkManager.PlayerCustomPropertiesType.Title.ToString(), GameManager.Instance.GetCurrentTitleData()._id);
	}

	private StringBuilder GetStatus()
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (_status)
		{
		case Lobby_Status.WAITING_FOR_ROOM_CREATION:
			stringBuilder.Append(LanguageTextManager.GetString("IDS_GAMECENTER_CREATE_ROOM"));
			break;
		case Lobby_Status.WAITING_FOR_PLAYERS:
			stringBuilder.Append(LanguageTextManager.GetString("IDS_GAMECENTER_WAITING_ROOM"));
			break;
		case Lobby_Status.EXCHANGING_ROOMINFO:
			stringBuilder.Append(LanguageTextManager.GetString("IDS_ROOM_INFO"));
			break;
		case Lobby_Status.EXCHANGING_CUTOM_PLAYERINFO:
			stringBuilder.Append(LanguageTextManager.GetString("IDS_PLAYER_INFO"));
			break;
		}
		return stringBuilder;
	}

	private void Update()
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			return;
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (_status > Lobby_Status.CHILLING && Input.GetKeyUp(KeyCode.Escape) && RoomController.Instance != null)
#else
		if (_status > Lobby_Status.CHILLING && EW2Keys.GetKeyUp(KeyCode.Escape) && RoomController.Instance != null)
#endif
		{
			RoomController.Instance.BackToLobby();
		}
		if (!_isAutoMatchMode || _isCreateRoom)
		{
			return;
		}
		StringBuilder status = GetStatus();
		if (_status == Lobby_Status.WAITING_FOR_ROOM_CREATION)
		{
		}
		if (_status == Lobby_Status.WAITING_FOR_PLAYERS)
		{
		}
		if (status.Length > 0 && Time.realtimeSinceStartup - animTimer > 0.1f)
		{
			animTimer = Time.realtimeSinceStartup;
			if (counter > 3)
			{
				counter = 0;
			}
			if (counter == 1)
			{
				status.Append(" .  ");
			}
			else if (counter == 2)
			{
				status.Append(" .. ");
			}
			else
			{
				status.Append(" ...");
			}
			PopupManager.Instance.Close();
			PopupManager.Instance.ShowTextPopup(status.ToString());
			counter++;
		}
	}

	private void Awake()
	{
		IsPVPEnabled = false;
		PlayGameServices.onConnectedToPGSHandler += onConnectedToPGS;
		PlayGameServices.onConnectionToPGSFailed += onConnectionToPGSFailed;
		PlayGameServices.onRoomCreatedHandler += onRoomCreated;
		PlayGameServices.onRoomConnectedHandler += onConnectedToMatch;
		PlayGameServices.onLeftRoomHandler += onMatchEnded;
		PlayGameServices.onPeerLeftHandler += onPeersLeft;
		PlayGameServices.onCloudConflictHandler += onCloudConflict;
		MultiplayerPacketManager.onPacketReceived += onReveivedPacket;
		PlayGameServices.onConnectedToRoomHandler += onConnectedToRoom;
		PlayGameServices.onDisconnectedFromPGSHandler += onDisconnectedFromPGS;
		PlayGameServices.onDisconnectedFromRoomHandler += onDisconnectedFromRoom;
		PlayGameServices.onPeersConnectedHandler += onPeersConnected;
		PlayGameServices.onPeersDisconnectedHandler += onPeersDisconnected;
		PlayGameServices.onJoinedRoomHandler += onJoinedRoom;
		PlayGameServices.onUserCancelledInvitingFriendsHandler += onUserCancelledInvitingFriends;
		PlayGameServices.onUserCancelledAccpetingInviteHandler += onUserCancelledAccpetingInvite;
		PlayGameServices.onPoorConnectivityDiconnectFromMatchHandler += onTriggerDisconnectionDueToPoorConnectivity;
	}

	private void onDestroy()
	{
		PlayGameServices.onConnectedToPGSHandler -= onConnectedToPGS;
		PlayGameServices.onConnectionToPGSFailed -= onConnectionToPGSFailed;
		PlayGameServices.onRoomCreatedHandler -= onRoomCreated;
		PlayGameServices.onRoomConnectedHandler -= onConnectedToMatch;
		PlayGameServices.onLeftRoomHandler -= onMatchEnded;
		PlayGameServices.onPeerLeftHandler -= onPeersLeft;
		PlayGameServices.onCloudConflictHandler -= onCloudConflict;
		MultiplayerPacketManager.onPacketReceived -= onReveivedPacket;
		PlayGameServices.onConnectedToRoomHandler -= onConnectedToRoom;
		PlayGameServices.onDisconnectedFromPGSHandler -= onDisconnectedFromPGS;
		PlayGameServices.onDisconnectedFromRoomHandler -= onDisconnectedFromRoom;
		PlayGameServices.onPeersConnectedHandler -= onPeersConnected;
		PlayGameServices.onPeersDisconnectedHandler -= onPeersDisconnected;
		PlayGameServices.onJoinedRoomHandler -= onJoinedRoom;
		PlayGameServices.onUserCancelledInvitingFriendsHandler -= onUserCancelledInvitingFriends;
		PlayGameServices.onUserCancelledAccpetingInviteHandler -= onUserCancelledAccpetingInvite;
		PlayGameServices.onPoorConnectivityDiconnectFromMatchHandler -= onTriggerDisconnectionDueToPoorConnectivity;
		if (_status > Lobby_Status.WAITING_FOR_ROOM_CREATION)
		{
			PlayGameServices.LeaveMatch();
		}
	}

	private void onDisconnectedFromPGS(object sender, EventArgs args)
	{
	}

	private void onConnectedToRoom(object sender, EventArgs args)
	{
	}

	private void onDisconnectedFromRoom(object sender, EventArgs args)
	{
	}

	private void onPeersConnected(object sender, EventArgs args)
	{
	}

	private void onPeersDisconnected(object sender, EventArgs args)
	{
	}

	private void onJoinedRoom(object sender, EventArgs args)
	{
	}

	private void onUserCancelledInvitingFriends(object sender, EventArgs args)
	{
		Reset();
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.Reset();
		}
	}

	private void onUserCancelledAccpetingInvite(object sender, EventArgs args)
	{
		Reset();
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.Reset();
		}
	}

	private void onTriggerDisconnectionDueToPoorConnectivity(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onTriggerDisconnectionDueToPoorConnectivity");
		HandleDisconnectionFromServer();
	}

	private void onConnectedToPGS(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onConnectedToPGS");
		signInFailed = false;
		if ((bool)MainMenuController.Instance)
		{
			MainMenuController.Instance.onGPlusSignInSuccess();
		}
		if (_status == Lobby_Status.WAITING_FOR_ROOM_CREATION)
		{
			if (_isAutoMatchMode)
			{
				AutoMatch();
			}
			else
			{
				InviteFriends();
			}
		}
	}

	private void onCloudConflict(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onCloudConflict");
		if (AJavaTools.Util.IsFirstLaunch())
		{
			ResolveUsingServerData();
			return;
		}
		isResolvingCloudDataConflict = true;
		byte[] array = PlayGameServices.GetcloudSave();
		byte[] cloudSaveServerData = PlayGameServices.GetCloudSaveServerData();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = "Server Data";
		buttonConfig.script = this;
		buttonConfig._method = "ResolveUsingServerData";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = "Local Data";
		buttonConfig2.script = this;
		buttonConfig2._method = "ResolveUsingLocalData";
		PopupManager.Instance.ShowPopup("Cloud Data and Local Data Conflicted!", LanguageTextManager.GetString("IDS_LOCAL_DATA_SIZE") + "=" + ((array != null) ? array.Length.ToString() : "0") + LanguageTextManager.GetString("IDS_BYTES") + "\n" + LanguageTextManager.GetString("IDS_DATA_SIZE") + "=" + ((cloudSaveServerData != null) ? cloudSaveServerData.Length.ToString() : "0") + LanguageTextManager.GetString("IDS_BYTES") + "\n" + LanguageTextManager.GetString("IDS_RESOLVE_USING") + "\n", string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	private void ResolveUsingServerData()
	{
		Logger.log(LOG_TYPE.Normal, "ResolveUsingServerData");
		PlayGameServices.ResolveConflict(true);
		isResolvingCloudDataConflict = false;
		PopupManager.Instance.Close();
		PlayGameServices.LoadFromCloud();
	}

	private void ResolveUsingLocalData()
	{
		Logger.log(LOG_TYPE.Normal, "ResolveUsingLocalData");
		PlayGameServices.ResolveConflict(false);
		isResolvingCloudDataConflict = false;
		PopupManager.Instance.Close();
	}

	private void onPeersLeft(object sender, EventArgs args)
	{
		Logger.logError(LOG_TYPE.Normal, "onPeersLeft()");
		if (_status >= Lobby_Status.STARTING_MATCH)
		{
			HandlePlayerDisconnection();
		}
		else if (_status >= Lobby_Status.DETERMINING_ROOM_CREATOR)
		{
			RestartLobbyFlow(PlayerMatching_Issue_Type.Unknown);
		}
	}

	private void onConnectionToPGSFailed(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onConnectionToPGSFailed");
		if (connectionFailCount > 0)
		{
			signInFailed = true;
		}
		if (connectionFailCount == 0)
		{
			connectionFailCount++;
		}
		if ((bool)MainMenuController.Instance)
		{
			MainMenuController.Instance.onGPlusSignInFailed();
		}
	}

	private void onRoomCreated(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onRoomCreated");
		_status = Lobby_Status.WAITING_FOR_PLAYERS;
	}

	private void onConnectedToMatch(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onConnectedToMatch() CreatorID = " + PlayGameServices.GetRoomCreatorID() + "Local Participant RoomCreator? " + LocalParticipant.IsRoomCreator + "NetworkManager.Instance.IsPVPEnabled? " + NetworkManager.Instance.IsPVPEnabled);
		int roomVariant = PlayGameServices.GetRoomVariant();
		if (NetworkManager.Instance.IsPVPEnabled || (roomVariant >= EW_CONST.PGS_PVP_POWERSCORE_START_IDX_FOR_PRACTICE && roomVariant < EW_CONST.PGS_PVP_SCORE_START_IDX_FOR_TOURNEMENT))
		{
			Logger.log(LOG_TYPE.Normal, "Playing PvP and is it Parctice? " + PvPManager.Instance.IsPractice);
			if (!NetworkManager.Instance.IsPVPEnabled || !IsMultiplayerMode)
			{
				Logger.log(LOG_TYPE.Normal, "Handling accepting invites from outside the game for PvP Invites!!!");
				if (HomeUIController.Instance == null || HomeUIController.Instance.IsGameLoaded)
				{
					SendMessageToPauseHeartBeatUpdate(7f);
				}
				StartCoroutine(WaitForGameToBeReady());
				return;
			}
			_status = Lobby_Status.STARTING_MATCH;
			if (GameCenterLobbyController.Instance.IsShowing)
			{
				Logger.log(LOG_TYPE.Normal, "GameCenterLobbyController.Instance.IsShowing");
				SendMessageToShowBattleButton();
				GameCenterLobbyController.Instance.onPlayersJoinedMatch();
				PvPUIController.Instance.onJoinRoomPGS();
			}
			else
			{
				PvPUIController.Instance.onJoinRoomPGS();
				if (LocalParticipant.IsRoomCreator)
				{
					PvPUIController.Instance.startPvPLevel();
				}
			}
		}
		else
		{
			Packet packet = Packet.BuildPacketToWrite(LocalParticipant.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "OnDeterminePlayerCompatibility", GameManager.Instance.SelectedStageId, IsAutoMatchMode);
			packet.SendPacket(true);
			_status = Lobby_Status.DETERMINING_ROOM_CREATOR;
		}
	}

	private void SendMessageToShowBattleButton()
	{
		if (!Instance.LocalParticipant.IsRoomCreator)
		{
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "ShowGameLobbyControllerBattleButton", string.Empty);
			packet.SendPacket(true);
		}
	}

	private void SendMessageToPauseHeartBeatUpdate(float seconds)
	{
		Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "ReceivedPauseHeartBeatUpdate", seconds);
		packet.SendPacket(true);
	}

	public void ReceivedPauseHeartBeatUpdate(float seconds)
	{
		Logger.log(LOG_TYPE.Normal, "ReceivedPauseHeartBeatUpdate(" + seconds + ")");
		MultiplayerPacketManager.Instance.ToggleHeartBeatUpdate(seconds);
	}

	private IEnumerator WaitForGameToBeReady()
	{
		while (HomeUIController.Instance == null || !HomeUIController.Instance.IsGameLoaded)
		{
			Logger.log(LOG_TYPE.Normal, "WaitForGameToBeReady()...");
			yield return null;
		}
		NetworkManager.Instance.IsPVPEnabled = true;
		PvPManager.Instance.IsPractice = true;
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		_status = Lobby_Status.STARTING_MATCH;
		if (!GameCenterLobbyController.Instance.IsShowing)
		{
			PvPUIController.Instance.LaunchGCPanel();
		}
		GameCenterLobbyController.Instance.onPlayersJoinedMatch();
		PvPUIController.Instance.onJoinRoomPGS();
		SendMessageToShowBattleButton();
		SceneManager._instance.HideAll();
	}

	public void ShowGameLobbyControllerBattleButton(object data)
	{
		Logger.log(LOG_TYPE.Normal, "ShowGameLobbyControllerBattleButton()");
		StartCoroutine(WaitForGCLobbyControllerToOpen());
	}

	private IEnumerator WaitForGCLobbyControllerToOpen()
	{
		while (GameCenterLobbyController.Instance == null || !GameCenterLobbyController.Instance.IsShowing)
		{
			Logger.log(LOG_TYPE.Normal, "WaitForGCLobbyControllerToOpen()...");
			yield return null;
		}
		GameCenterLobbyController.Instance.ShowBattleButton();
	}

	public void RestartLobbyFlow(Packet p)
	{
		Logger.log(LOG_TYPE.Normal, "RestartLobbyFlow(Packet)");
		RestartLobbyFlow((PlayerMatching_Issue_Type)(int)p.GetParameters()[0], false);
	}

	private void DisconnectOtherPlayer(PlayerMatching_Issue_Type issue)
	{
		Logger.log(LOG_TYPE.Normal, "DisconnectOtherPlayer issue " + issue);
		Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "RestartLobbyFlow", issue);
		packet.SendPacket(true);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup < realtimeSinceStartup + 0.05f)
		{
			Logger.log(LOG_TYPE.Normal, "Waiting to send packet!");
		}
	}

	private void RestartLobbyFlow(PlayerMatching_Issue_Type issue, bool calledMySelf = true)
	{
		Logger.log(LOG_TYPE.Normal, "RestartLobbyFlow issue " + issue);
		if (IsAutoMatchMode)
		{
			AutoMatch();
			return;
		}
		string midMessage = string.Empty;
		switch (issue)
		{
		case PlayerMatching_Issue_Type.RoomCreatorIDNull:
			midMessage = LanguageTextManager.GetString("IDS_ERROR_ROOM");
			break;
		case PlayerMatching_Issue_Type.VersionNamePlusDeviceLevel:
			midMessage = LanguageTextManager.GetString("IDS_GAME_NO_COMPATIBLE");
			break;
		case PlayerMatching_Issue_Type.LevelLocked:
			midMessage = ((!LocalParticipant.IsRoomCreator) ? LanguageTextManager.GetString("IDS_LEVEL_NOT_UNLOCKED") : LanguageTextManager.GetString("IDS_OP_LEVEL_NOT_UNLOCKED"));
			break;
		}
		_status = Lobby_Status.CHILLING;
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig.script = this;
		buttonConfig._method = "Reset";
		PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, null, buttonConfig, null, null);
	}

	private void onReveivedPacket(object sender, ReceivedPacketEventArgs args)
	{
		ProcessPacket(args.GetPacket());
	}

	private void onMatchEnded(object sender, EventArgs args)
	{
		Logger.log(LOG_TYPE.Normal, "onMatchEnded");
		_status = Lobby_Status.CHILLING;
	}

	private void OnHandleDisconnected()
	{
		NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		NetworkManager.Instance.isDisconnectedShown = false;
		StateMessagePopupManager.Instance.Close();
		PopupManager.Instance.Close();
		if (GameCenterLobbyController.Instance != null && GameCenterLobbyController.Instance.IsShowing)
		{
			GameCenterLobbyController.Instance.BackToMainMenu();
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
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
			if (IsPVPEnabled && !PvPManager.Instance.IsUsingGameCenter)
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

	public void OnLeftRoom()
	{
		Logger.log(LOG_TYPE.Normal, "OnLeftRoom");
		NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		if ((bool)StateMessagePopupManager.Instance)
		{
			StateMessagePopupManager.Instance.Close();
		}
	}

	public void HandleDisconnectionFromServer()
	{
		if (PvpSummaryController.Instance != null && PvpSummaryController.Instance.IsShowing)
		{
			return;
		}
		Logger.log(LOG_TYPE.Normal, "HandleDisconnectionFromServer");
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			if (NetworkManager.Instance.IsPVPEnabled)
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
				PvPManager.Instance.CurRound = 0;
				PvPManager.Instance.OnSelfDisconnected();
			}
			else
			{
				if (!NetworkManager.Instance.IsShowDisconnectMsg)
				{
					return;
				}
				if ((bool)StateMessagePopupManager.Instance)
				{
					StateMessagePopupManager.Instance.Close();
				}
				if (NetworkManager.Instance.IsShowDisconnectMsg)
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
	}

	public void HandlePlayerDisconnection()
	{
		if (PvpSummaryController.Instance != null && PvpSummaryController.Instance.IsShowing)
		{
			return;
		}
		Logger.log(LOG_TYPE.Normal, "HandlePlayerDisconnection()");
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			PlayerWarrior component = gameObject.GetComponent<PlayerWarrior>();
			if ((bool)component && !component.IsMine)
			{
				BufferEffect.StopAllBuffer(component);
				CombatController.Instance.PlayerControllers.Remove(component);
				GameManager.Instance.DestoryObject(gameObject);
			}
		}
		Debug.Log("jrane: In HandlePlayerDisconnection");
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			Debug.Log("jrane : Selected Multiplay");
			if (IsMultiplayerMode)
			{
				Debug.Log("jrane : IsMultiplayerMode true");
				if (!IsPVPEnabled)
				{
					if (LocalParticipant.ParticipantIndex == 1)
					{
						string message = LanguageTextManager.GetString("IDS_POPUP_DISCONNECTED_WITH_HOST");
						ButtonConfig buttonConfig = new ButtonConfig();
						buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_CLOSE");
						buttonConfig.script = this;
						buttonConfig._method = "OnHandleDisconnected";
						GameManager.Instance.ShowStateMessagePopup(message, buttonConfig, null);
						NetworkManager.Instance.isDisconnectedShown = true;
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
					Logger.log(LOG_TYPE.Normal, "jrane : PvP true");
					if (GameManager.Instance.CurrentState != GameManager.State.COMBAT && GameCenterLobbyController.Instance != null && !GameCenterLobbyController.Instance.IsShowing)
					{
						return;
					}
					Logger.log(LOG_TYPE.Normal, "jrane: Combat true");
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
			}
		}
		Reset();
	}

	public void OnDeterminePlayerCompatibility(Packet p)
	{
		if (_status == Lobby_Status.CHILLING)
		{
			return;
		}
		string text = (otherPlayersSelectedLevelID = (string)p.GetParameters()[0]);
		bool flag = (bool)p.GetParameters()[1];
		Logger.log(LOG_TYPE.Normal, "OnDeterminePlayerCompatibility() selectedStageID = " + text + " otherPlayerIsAutoMatch = " + flag + "LocalParticipant RoomCreator?" + LocalParticipant.IsRoomCreator);
		LevelData level_data = null;
		if (!GameManager.Instance.ResolveLevelData(text, out level_data))
		{
			SendMessageLevelIsUnloacked(false, flag);
			return;
		}
		bool flag2 = GameManager.Instance.PlayerProfile.IsTowerUnLocked(level_data._towerId);
		bool flag3 = GameManager.Instance.PlayerProfile.IsLevelUnLocked(level_data._levelId);
		if (!flag2 || !flag3)
		{
			SendMessageLevelIsUnloacked(false, flag);
			return;
		}
		if (invitationSender)
		{
			Logger.log(LOG_TYPE.Normal, "Sending message to setlevelID");
			p = null;
			p = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "SetSelectedLevel", GameManager.Instance.SelectedStageId);
			p.SendPacket(true);
		}
		if (!LocalParticipant.IsRoomCreator)
		{
			SendMessageLevelIsUnloacked(true);
		}
		_status = Lobby_Status.DETERMINING_LEVEL_IS_UNLOCKED;
	}

	public void SendMessageLevelIsUnloacked(bool isUnlocked, bool otherPlayerIsAutoMatch = false)
	{
		Logger.log(LOG_TYPE.Normal, "SendMessageLevelIsUnloacked() isUnlocked = " + isUnlocked + " otherPlayerIsAutoMatch = " + otherPlayerIsAutoMatch);
		Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "LevelIsUnlocked", isUnlocked, IsAutoMatchMode);
		packet.SendPacket(true);
		if (!isUnlocked && !otherPlayerIsAutoMatch && !IsAutoMatchMode)
		{
			RestartLobbyFlow(PlayerMatching_Issue_Type.LevelLocked);
		}
	}

	public void LevelIsUnlocked(Packet p)
	{
		bool flag = (bool)p.GetParameters()[0];
		bool flag2 = (bool)p.GetParameters()[1];
		Logger.log(LOG_TYPE.Normal, "LevelIsUnlocked() isUnlocked " + flag + ", otherPlayerAuto = " + flag2);
		if (!flag)
		{
			if (IsAutoMatchMode && flag2)
			{
				Packet packet = Packet.BuildPacketToWrite(LocalParticipant.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, "OnDeterminePlayerCompatibility", PickRandomRoom(), IsAutoMatchMode);
				packet.SendPacket(true);
			}
			else
			{
				RestartLobbyFlow(PlayerMatching_Issue_Type.LevelLocked);
			}
		}
		else
		{
			if (LocalParticipant.IsRoomCreator)
			{
				SetRoomInfo();
				SendRoomInfo();
			}
			_status = Lobby_Status.EXCHANGING_ROOMINFO;
		}
	}

	public void SetSelectedLevel(Packet p)
	{
		Logger.log(LOG_TYPE.Normal, "SetSelectedLevel() setting it to " + p.GetParameters()[0]);
		GameManager.Instance.SelectedStageId = (string)p.GetParameters()[0];
	}

	public GameObject GetPreviousFoundGameObject(string _gameObjectName)
	{
		return (GameObject)PreviouslyFoundGameObjects[_gameObjectName];
	}

	private void ProcessPacket(Packet p)
	{
		Type type = null;
		MethodInfo methodInfo = null;
		if (p.GetGameObjectName() == "PGSNetworkManager_GO")
		{
			type = GetType();
			methodInfo = type.GetMethod(p.GetMethodName());
			if (methodInfo != null)
			{
				object[] parameters = new object[1] { p };
				Logger.log(LOG_TYPE.Normal, "*** ProcessPacket() Invoking method onself " + p.GetMethodName());
				methodInfo.Invoke(this, parameters);
			}
			else
			{
				Logger.logError(LOG_TYPE.Normal, "*** ProcessPacket() Unable to invoke method onself " + p.GetMethodName());
			}
			return;
		}
		if (NetworkSync_Methods.Contains(p.GetMethodName()) && !string.IsNullOrEmpty(p.NetworkOwnerIdentifier()))
		{
			Queue queue = (Queue)MessagesPendingProcessing[p.NetworkOwnerIdentifier()];
			if (queue == null)
			{
				queue = new Queue();
			}
			queue.Enqueue(p);
			MessagesPendingProcessing[p.NetworkOwnerIdentifier()] = queue;
			return;
		}
		GameObject gameObject = (GameObject)PreviouslyFoundGameObjects[p.GetGameObjectName()];
		if (gameObject == null)
		{
			gameObject = GameObject.Find(p.GetGameObjectName());
			PreviouslyFoundGameObjects[p.GetGameObjectName()] = gameObject;
		}
		if (gameObject == null)
		{
			Logger.logError(LOG_TYPE.Normal, "Couldn't find gameObject " + p.GetGameObjectName() + " will not be invoking method " + p.GetMethodName());
			return;
		}
		ActionController component = gameObject.GetComponent<ActionController>();
		if (component != null)
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(gameObject.tag);
			if (array.Length == 0)
			{
				Logger.logError(LOG_TYPE.Normal, "*** ProcessPacket() Looking for gameobjects with Tag " + gameObject.tag + " and found " + array.Length + " for " + p.GetGameObjectName() + ", " + p.GetMethodName());
				return;
			}
			GameObject[] array2 = array;
			foreach (GameObject gameObject2 in array2)
			{
				component = gameObject2.GetComponent<ActionController>();
				if (component == null)
				{
					Logger.logError(LOG_TYPE.Normal, "*** ProcessPacket() Unable to find ActionController for gameobject " + gameObject2.name);
					break;
				}
				InvokeMethod(gameObject2, p);
			}
			return;
		}
		RndBuffMgr component2 = gameObject.GetComponent<RndBuffMgr>();
		if (component2 != null)
		{
			RndBuffMgr[] array3 = UnityEngine.Object.FindObjectsByType(typeof(RndBuffMgr), UnityEngine.FindObjectsInactive.Exclude, UnityEngine.FindObjectsSortMode.InstanceID) as RndBuffMgr[];
			RndBuffMgr[] array4 = array3;
			foreach (RndBuffMgr rndBuffMgr in array4)
			{
				InvokeMethod(rndBuffMgr.gameObject, p);
			}
		}
		else
		{
			InvokeMethod(gameObject, p);
		}
	}

	private void InvokeMethod(GameObject go, Packet p)
	{
		MonoBehaviour monoBehaviour = (MonoBehaviour)go.GetComponent(p.GetComponentName());
		if (monoBehaviour == null)
		{
			Logger.logError(LOG_TYPE.Normal, "*** InvokeMethod() unable to find Mono for  ComponentName = " + p.GetComponentName() + " methodName " + p.GetMethodName() + ", gmaeObject = " + go.name);
			return;
		}
		Type type = monoBehaviour.GetType();
		if (type != null)
		{
			try
			{
				type.InvokeMember(p.GetMethodName(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, Type.DefaultBinder, monoBehaviour, p.GetParameters());
				return;
			}
			catch (Exception ex)
			{
				Log.E(ex.ToString());
			}
		}
		Logger.logError(LOG_TYPE.Normal, "*** InvokeMethod() unable to invoke method on gameobject " + p.GetGameObjectName() + ", ComponentName = " + p.GetComponentName() + ", methodName " + p.GetMethodName() + ", gmaeObject = " + go.name);
	}

	public void ProcessNetworkSyncPacketImmediately(Packet p)
	{
		try
		{
			ActionController actionController = (ActionController)GUIDToActionControllerMap[p.NetworkOwnerIdentifier()];
			if (actionController == null)
			{
				Logger.logError(LOG_TYPE.Normal, "AC is null for " + p.GetMethodName() + " for Component " + p.GetComponentName() + " for gameobject " + p.GetGameObjectName() + " GUID =" + p.NetworkOwnerIdentifier());
			}
			else
			{
				Type type = actionController.GetType();
				type.InvokeMember(p.GetMethodName(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, Type.DefaultBinder, actionController, p.GetParameters());
			}
		}
		catch (Exception ex)
		{
			Logger.logError(LOG_TYPE.Normal, "ERROR while invoking method " + p.GetMethodName() + " for Component " + p.GetComponentName() + " for gameobject " + p.GetGameObjectName() + " ERROR: " + ex.ToString());
		}
	}

	public void ProcessNetworkSyncPacket(ActionController controller)
	{
		Queue queue = (Queue)MessagesPendingProcessing[controller.Networkcontroller.guid];
		if (queue == null || queue.Count == 0)
		{
			return;
		}
		for (int i = 0; i < queue.Count; i++)
		{
			Packet packet = (Packet)queue.Dequeue();
			if (packet == null)
			{
				Logger.logError(LOG_TYPE.Normal, "*** ProcessNetworkSyncPacket() packet dequeued is NULL, for gameobject " + controller.name);
				break;
			}
			if (NetworkSync_Methods.Contains(packet.GetMethodName()))
			{
				try
				{
					ActionController component = controller.GetComponent<ActionController>();
					Type type = component.GetType();
					type.InvokeMember(packet.GetMethodName(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, Type.DefaultBinder, component, packet.GetParameters());
				}
				catch (Exception ex)
				{
					Logger.logError(LOG_TYPE.Normal, "ERROR while invoking method " + packet.GetMethodName() + " for Component " + packet.GetComponentName() + " for gameobject " + packet.GetGameObjectName() + " ERROR: " + ex.ToString());
				}
			}
		}
	}

	public void SendRoomInfo()
	{
		Logger.log(LOG_TYPE.Normal, "***SendRoomInfo()");
		Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, Method_Names.ReceiveRoomInfo.ToString(), RoomInfo);
		packet.SendPacket(true);
	}

	public void ReceiveRoomInfo(Packet p)
	{
		Logger.log(LOG_TYPE.Normal, "*** ReceiveRoomInfo()");
		RoomInfo = (Hashtable)p.GetParameters()[0];
		if (RoomInfo == null)
		{
			Log.E("*** ReceiveRoomInfo() RoomInfo NULL!!!");
			return;
		}
		SetPlayerInfo();
		SendLocalPlayerInfo();
		_status = Lobby_Status.EXCHANGING_CUTOM_PLAYERINFO;
	}

	private void SendLocalPlayerInfo()
	{
		if (_status != Lobby_Status.CHILLING)
		{
			Logger.log(LOG_TYPE.Normal, "***SendLocalPlayerInfo()");
			Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, "PGSNetworkManager_GO", GetType().FullName, Method_Names.ReceivePlayerInfo.ToString(), PlayerInfo);
			packet.SendPacket(true);
		}
	}

	public void ReceivePlayerInfo(Packet p)
	{
		if (_status != Lobby_Status.CHILLING)
		{
			Logger.log(LOG_TYPE.Normal, "*** ReceivePlayerInfo()");
			if (PlayGameServices.GetLocalParticipant().IsRoomCreator)
			{
				SetPlayerInfo();
				SendLocalPlayerInfo();
			}
			ParticipantsInfo[p.GetParticipantsID()] = (Hashtable)p.GetParameters()[0];
			if (ParticipantsInfo.Count == 1)
			{
				_status = Lobby_Status.STARTING_MATCH;
				StateMessagePopupManager.Instance.Close();
				HomeUIController.Instance.GoToRoom();
				RoomController.Instance.Show();
				PopupManager.Instance.Close();
			}
		}
	}

	public string PickRandomRoom()
	{
		return GameManager.Instance.PlayerProfile.GetRandomUnlockedLevel();
	}

	public void OnNetworkLoadedLevel(Packet p)
	{
		Instance.ResetLoadedPlayersCount();
		string text = (string)p.GetParameters()[0];
		float num = (float)p.GetParameters()[1];
		_status = Lobby_Status.IN_A_MATCH;
		Logger.log(LOG_TYPE.Normal, "OnNetworkLoadedLevel() stageID = " + text + " bullet_random_seed = " + num);
		GameManager.Instance.SelectedStageId = text.ToString();
		char c = '_';
		string[] array = text.Split(c);
		int num2 = int.Parse(array[3]);
		Logger.log(LOG_TYPE.Normal, "Loading level " + array[1] + " with prefix " + num2);
		lastLevelPrefix = num2;
		Logger.log(LOG_TYPE.Normal, "lastLevelPrefix = " + lastLevelPrefix);
		if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
		else
		{
			GameManager.Instance.GotoState(GameManager.State.COMBAT, true);
		}
	}

	public void OnNetworkPlayerLoadedInLevel(Packet p)
	{
		Logger.log(LOG_TYPE.Normal, "OnNetworkPlayerLoadedInLevel() loadedPlayersCount " + loadedPlayersCount);
		loadedPlayersCount++;
	}

	public static string GetNewGUID()
	{
		return Guid.NewGuid().ToString();
	}
}
