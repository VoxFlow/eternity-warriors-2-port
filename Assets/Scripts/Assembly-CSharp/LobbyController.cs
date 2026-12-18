using System.Collections;
using System.Collections.Generic;
using EW2;
using UnityEngine;

public class LobbyController : MonoBehaviour
{
	private static LobbyController _instance;

	private EW2.LobbyInfo _selectedLobbyInfo;

	private int _matchTotalStep;


	private string[] _multiplayerConditions;


	private ArrayList levelIdsUnlocked = new ArrayList();

	public UIButton _backButton;

	private Dictionary<string, int> _lobbyPlayerOnlineDic;

	public HandControl handCtrl;


	public SpriteText _message;

	public SpriteText _title;

	public SpriteText _playerCountOnline;

	public SpriteText _server;

	public LobbyCardBoxController[] lobbyCards = new LobbyCardBoxController[10];

	public UIStateToggleBtn _voiceButton;

	public string SelectedLobbyID
	{
		get
		{
			return _selectedLobbyInfo._lobbyID;
		}
	}

	public static LobbyController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(LobbyController)) as LobbyController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		Hide();
		_lobbyPlayerOnlineDic.Clear();
		_lobbyPlayerOnlineDic = null;
		levelIdsUnlocked.Clear();
		levelIdsUnlocked = null;
		_instance = null;
	}

	private void Start()
	{
		_lobbyPlayerOnlineDic = new Dictionary<string, int>();
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "Back";
		_message.Text = LanguageTextManager.GetString("IDS_PVE_LOBBY_MATCH_INTRO");
	}

	public void Show()
	{
		HomeUIController.Instance.isShowingMatchPlayer = true;
		if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
		{
			PhotonNetwork.JoinLobby(GameManager.Instance.SelectedTowerId, LobbyType.Default);
			_message.Hide(false);
		}
		else
		{
			_message.Hide(true);
		}
		_voiceButton.methodToInvoke = "OnTapVoiceButton";
		_voiceButton.scriptWithMethodToInvoke = this;
		_voiceButton.Hide(true);
		NetworkManager.Instance.LeaveRoom();
		NetworkManager.Instance.LoadLevelSuccessPlayerList.Clear();
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		_title.Text = LanguageTextManager.GetString(GameManager.Instance.GetTowerData(selectedTowerId)._towerName);
		MatchMakingData matchMakingData = GameManager.Instance.GetMatchMakingData(selectedTowerId);
		if (matchMakingData != null)
		{
			for (int i = 0; i < lobbyCards.Length; i++)
			{
				if (lobbyCards[i] != null && i < matchMakingData._lobbyInfo.Length)
				{
					lobbyCards[i].Init(matchMakingData._lobbyInfo[i]);
				}
				else
				{
					lobbyCards[i].ClearLobbyInfo();
				}
			}
		}
		_backButton.SetControlState(UIButton.CONTROL_STATE.NORMAL);
		StartCoroutine("UpdatePlayerCountInLobbies");
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
	}

	public void Hide()
	{
		if ((bool)GameManager.Instance && (bool)NetworkManager.Instance && GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE && PhotonNetwork.connected && PhotonNetwork.connectionStateDetailed != PeerState.Disconnected)
		{
			PhotonNetwork.LeaveLobby();
		}
		_lobbyPlayerOnlineDic.Clear();
		StopCoroutine("UpdatePlayerCountInLobbies");
	}

	private void OnEventDisconnectFromServer()
	{
		Hide();
	}

	private IEnumerator UpdatePlayerCountInLobbies()
	{
		yield break;
	}

	private void Update()
	{
	}

	public void Back()
	{
		HomeUIController.Instance.isShowingMatchPlayer = false;
		HomeUIController.Instance.isShowingMatchPlayerCancel = false;
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.inLevelSelect;
		PluginManager.Instance.trackMatchMenuBack();
		Hide();
		HomeUIController.Instance.DoToStageSelect();
	}

	public void GoToCreateRoom()
	{
		AAds.Custom.Hide("goVip");
		Hide();
		RoomController.Instance.Clear();
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		HomeUIController.Instance.GoToStageSelect();
	}

	private void RandomJoin()
	{
		AAds.Custom.Hide("goVip");
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		Hide();
		NetworkManager.Instance.JoinRandomRoom();
	}

	public void StartMatching(EW2.LobbyInfo lobbyInfo)
	{
		PhotonNetwork.LeaveLobby();
		_selectedLobbyInfo = lobbyInfo;
		_multiplayerConditions = lobbyInfo._multiplayerConditions;
		_matchTotalStep = _multiplayerConditions.Length;
		levelIdsUnlocked.Clear();
		for (int i = 0; i < lobbyInfo._levelIdArr.Length; i++)
		{
			LevelData level_data = null;
			if (!GameManager.Instance.ResolveLevelData(lobbyInfo._levelIdArr[i], out level_data))
			{
				break;
			}
			if (GameManager.Instance.PlayerProfile.IsLevelUnLocked(level_data._levelId))
			{
				levelIdsUnlocked.Add(lobbyInfo._levelIdArr[i]);
			}
		}
		if (levelIdsUnlocked.Count < lobbyInfo._levelIdArr.Length)
		{
		}
		else
		{
		}
		int index = Random.Range(0, levelIdsUnlocked.Count);
		GameManager.Instance.SelectedStageId = levelIdsUnlocked[index].ToString();
		HandleMatching();
		_backButton.SetControlState(UIButton.CONTROL_STATE.DISABLED);
		DisableAllLobbyButtons();
	}

	public void HandleMatching()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance._isAutoMatchMode)
			{
				PGSNetworkManager.Instance.CreateRoom();
			}
			else
			{
				PGSNetworkManager.Instance.InviteFriends();
			}
		}
	}

	public void DisableAllLobbyButtons()
	{
		for (int i = 0; i < lobbyCards.Length; i++)
		{
			if (lobbyCards[i] != null)
			{
				lobbyCards[i]._matchButton.SetControlState(UIButton.CONTROL_STATE.DISABLED);
			}
		}
	}

	public void StopMatching()
	{
		NetworkManager.Instance.LeaveRoom();
		DisableAllLobbyButtons();
	}

	private void OnTapVoiceButton()
	{
		GameCenterLobbyController.OnVoiceEnableChanged(ref _voiceButton);
	}
}
