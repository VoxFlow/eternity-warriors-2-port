using System.Collections;
using System.Collections.Generic;
using Glu.Plugins.ASocial;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class GameCenterLobbyController : MonoBehaviour
{
	public enum TOGGLE_STATE
	{
		ON = 0,
		OFF = 1
	}

	private static GameCenterLobbyController _instance;

	public SpriteText _message;

	public SpriteText _title;

	public SpriteText _hostStatusInfo;

	public SpriteText _clientStatusInfo;

	public UIButton _createButton;

	public UIButton _JoinButton;

	public UIButton _SwitchHostButton;

	public UIButton _backButton;

	public UIStateToggleBtn _voiceButton;

	public GameObject _hostPhoto;

	public GameObject _clientPhoto;

	public Texture2D _defPhotoTexture;

	public GameObject _hostGCName;

	public GameObject _clientName;

	private string _hostId;

	private string _clientId;

	private string _hostAlias;

	private string _clientAlias;

	private string _hostServerAddress;

	private string _matchClientAlias;

	private string _invitedRoomName;

	private bool _showing;

	private bool _isAutoJoinEnabled;

	private bool waitAFrame;

	public GCUI _gcUI;

	public HandControl handCtrl;

	private SpriteText hostName;

	private PackedSprite hostIcon;

	private SpriteText clientName;

	private PackedSprite clientIcon;

	public static GameCenterLobbyController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(GameCenterLobbyController)) as GameCenterLobbyController;
			}
			return _instance;
		}
	}

	public string HostServerAddress
	{
		get
		{
			return _hostServerAddress;
		}
		set
		{
			_hostServerAddress = value;
		}
	}

	public string MatchClientAlias
	{
		get
		{
			return _matchClientAlias;
		}
	}

	public string InvitedRoomName
	{
		get
		{
			return _invitedRoomName;
		}
		set
		{
			_invitedRoomName = value;
		}
	}

	public bool IsShowing
	{
		get
		{
			return _showing;
		}
	}

	public bool IsAutoJoinEnabled
	{
		get
		{
			return _isAutoJoinEnabled;
		}
		set
		{
			_isAutoJoinEnabled = value;
		}
	}

	private void Awake()
	{
		_isAutoJoinEnabled = true;
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void Show()
	{
		_title.Text = LanguageTextManager.GetString("IDS_LOBBY");
		_createButton.Text = LanguageTextManager.GetString("IDS_BUTTON_CREATE");
		_createButton.methodToInvoke = "GoToCreateGCRoom";
		_createButton.scriptWithMethodToInvoke = this;
		_JoinButton.Text = LanguageTextManager.GetString("IDS_PVP_BATTLE_START");
		_JoinButton.methodToInvoke = "Join";
		_JoinButton.scriptWithMethodToInvoke = this;
		_voiceButton.methodToInvoke = "OnTapVoiceButton";
		_voiceButton.scriptWithMethodToInvoke = this;
		_SwitchHostButton.Text = LanguageTextManager.GetString("IDS_BUTTON_SWITCH_HOST");
		_SwitchHostButton.methodToInvoke = "OnSwitchHost";
		_SwitchHostButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "BackToMainMenu";
		_backButton.scriptWithMethodToInvoke = this;
		NetworkManager.Instance.LeaveRoom();
		NetworkManager.Instance.LoadLevelSuccessPlayerList.Clear();
		_showing = true;
		_hostAlias = string.Empty;
		_clientAlias = string.Empty;
		_matchClientAlias = string.Empty;
		NetworkManager.Instance.MatchClientAlias = string.Empty;
		OnHostChanged();
		_voiceButton.SetToggleState(0);
		OnVoiceEnableChanged(ref _voiceButton);
		_voiceButton.gameObject.SetActive(false);
		_message.gameObject.SetActive(false);
		_clientStatusInfo.gameObject.SetActive(false);
		_JoinButton.Hide(true);
		ProcessChildren(this.GetComponentsInChildrenU4<Transform>());
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.IsPractice)
		{
			_SwitchHostButton.gameObject.SetActive(false);
			_createButton.Text = LanguageTextManager.GetString("IDS_START");
			_title.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_LOBBY") + LanguageTextManager.GetString("IDS_PVP_GC_LOBBY");
		}
		hostName.Text = PlayGameServices.GetDisplayName();
		clientName.Text = LanguageTextManager.GetString("IDS_WAITING");
		if (PGSNetworkManager.Instance.LocalParticipant.ProfilePictureThumbnail != null)
		{
			hostIcon.SetTexture(PGSNetworkManager.Instance.LocalParticipant.ProfilePictureThumbnail);
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
	}

	public void Hide()
	{
		_showing = false;
		_hostStatusInfo.Text = string.Empty;
		_clientStatusInfo.Text = string.Empty;
		StopCoroutine("AutoJoinRoom");
	}

	private void Update()
	{
		if (!PvPUIController.Instance.IsChanllengingFriends && !PvPUIController.Instance.IsViewingInvites && (bool)HomeUIController.Instance)
		{
			if (waitAFrame)
			{
				waitAFrame = false;
				HomeUIController.Instance.isShowingChallengeFriends = false;
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.Escape) && HomeUIController.Instance.isShowingChallengeFriends)
#else
			if (EW2Keys.GetKeyUp(KeyCode.Escape) && HomeUIController.Instance.isShowingChallengeFriends)
#endif
			{
				BackToMainMenu();
			}
		}
	}

	public void BackToMainMenu()
	{
		Logger.log(LOG_TYPE.Normal, "BackToMainMenu()");
		waitAFrame = true;
		PGSNetworkManager.Instance.Reset();
		Hide();
		GameCenterMultiplayerBinding.disconnectFromMatch();
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.IsPractice)
		{
			PvPManager.Instance.EnterPracticeLobby(false);
		}
		else
		{
			HomeUIController.Instance.GoToHome();
		}
	}

	private void GoToCreateGCRoom()
	{
		if (!GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
		{
			NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE;
			HomeUIController.Instance.DoGoToServerSelect();
		}
		else
		{
			DoToCreateGCRoom();
		}
	}

	public void DoToCreateGCRoom()
	{
		_hostServerAddress = NetworkManager.Instance.GetStoragedServerAddress();
		if (!PhotonNetwork.connected)
		{
			NetworkManager.Instance.ConnectToPhotonCloudServer(_hostServerAddress);
		}
		Hide();
		RoomController.Instance.Clear();
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE;
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			GameManager.Instance.SelectedStageId = PvPManager.Instance.getLevelId();
			NetworkManager.Instance.LaunchServer();
			if (PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter)
			{
				string message = LanguageTextManager.GetString("IDS_GAMECENTER_CREATE_ROOM");
				GameManager.Instance.ShowStateMessagePopup(message, null, null);
			}
		}
		else
		{
			HomeUIController.Instance.DoToStageSelect();
		}
	}

	public void Join()
	{
		PvPUIController.Instance.startPvPLevel();
	}

	private IEnumerator AutoJoinRoom()
	{
		while (!PhotonNetwork.connected)
		{
			yield return null;
		}
		if (InvitedRoomName.Length >= 0)
		{
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			NetworkManager.Instance.JoinRoom(InvitedRoomName, string.Empty);
		}
	}

	private void OnSwitchHost()
	{
		NetworkManager.Instance._isGCHost = false;
		IsAutoJoinEnabled = true;
		OnHostChanged();
	}

	public void OnHostChanged()
	{
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingChallengeFriends = true;
		}
		if (NetworkManager.Instance._isGCHost)
		{
			_createButton.Hide(false);
			_SwitchHostButton.Hide(false);
			_JoinButton.Hide(true);
			_message.Text = LanguageTextManager.GetString("IDS_GAMECENTER_HOST_MASSAGE_ANDROID");
			_hostStatusInfo.Text = LanguageTextManager.GetString("IDS_GAMECENTER_WAITING_IN_LOBBY");
			_clientStatusInfo.Text = LanguageTextManager.GetString("IDS_GAMECENTER_READY");
			RetrieveGameCenterPhoto(GameCenterBinding.playerIdentifier(), GameCenterMultiplayerBinding.GetFirstMatchPlayId());
			return;
		}
		_createButton.Hide(true);
		_SwitchHostButton.Hide(true);
		if (_isAutoJoinEnabled)
		{
			_hostStatusInfo.Text = LanguageTextManager.GetString("IDS_GAMECENTER_WAITING_IN_LOBBY");
			_JoinButton.Hide(true);
		}
		else
		{
			_JoinButton.Hide(false);
		}
		_message.Text = LanguageTextManager.GetString("IDS_GAMECENTER_GUEST_MASSAGE");
		_clientStatusInfo.Text = LanguageTextManager.GetString("IDS_GAMECENTER_READY");
		RetrieveGameCenterPhoto(GameCenterMultiplayerBinding.GetFirstMatchPlayId(), GameCenterBinding.playerIdentifier());
	}

	private void OnTapVoiceButton()
	{
		OnVoiceEnableChanged(ref _voiceButton);
	}

	public static void OnVoiceEnableChanged(ref UIStateToggleBtn voiceButton)
	{
	}

	public void RetrieveGameCenterPhoto(string hostId, string clientId)
	{
		_hostId = hostId;
		_clientId = clientId;
	}

	private void GameCenterplayerDataLoaded(List<GameCenterPlayer> playerList, int id)
	{
		if (_showing)
		{
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (!paused)
		{
			PvPUIController.Instance.ResetFlags();
		}
	}

	public void onPlayersJoinedMatch()
	{
		PvPUIController.Instance.ResetFlags();
		PGSNetworkManager.Instance.IsAutoMatchMode = false;
		PvPUIController.IsPvPChallengeFriends = true;
		foreach (PlayGameServices.Participant participant in PlayGameServices.Participants)
		{
			if (participant.ParticipantID != PGSNetworkManager.Instance.LocalParticipant.ParticipantID)
			{
				clientName.Text = participant.DisplayName;
				if (participant.ProfilePictureThumbnail != null)
				{
					clientIcon.SetTexture(participant.ProfilePictureThumbnail);
				}
				break;
			}
		}
	}

	public void ShowBattleButton()
	{
		if (PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator)
		{
			GameManager.Instance.SelectedStageId = PvPManager.Instance.getLevelId();
			_JoinButton.Hide(false);
		}
	}

	public void ProcessChildren(Transform[] allChildren)
	{
		foreach (Transform transform in allChildren)
		{
			if (transform.name == "GameCenterIcon")
			{
				GameObject gameObject = Object.Instantiate(Resources.Load("pgs_controllerIcon")) as GameObject;
				Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, transform.gameObject.transform.parent.transform); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject.transform.localPosition = new Vector3(transform.gameObject.transform.localPosition.x - 5f, transform.gameObject.transform.localPosition.y - 5f, transform.gameObject.transform.localPosition.z);
				gameObject.transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
				transform.gameObject.SetActive(false);
			}
			if (transform.name == "StatusText")
			{
				transform.gameObject.SetActive(false);
			}
			if (transform.name == "NameErrorText")
			{
				if (transform.parent.name == "HostInfo")
				{
					hostName = transform.GetComponent<SpriteText>();
					hostName.SetCharacterSize(35f);
				}
				else if (transform.parent.name == "ClientInfo")
				{
					clientName = transform.GetComponent<SpriteText>();
					clientName.SetCharacterSize(35f);
				}
			}
			if (transform.name == "HeadIcon")
			{
				if (transform.parent.name == "HostInfo")
				{
					hostIcon = transform.GetComponent<PackedSprite>();
				}
				else if (transform.parent.name == "ClientInfo")
				{
					clientIcon = transform.GetComponent<PackedSprite>();
				}
			}
		}
	}
}
