using System.Collections;
using System.Collections.Generic;
using Glu.Plugins.ASocial;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PvPUIController : MonoBehaviour, CountDownCallBack
{
	public UIButton _startBtn;

	public SpriteText _rankText;

	public SpriteText _rankNum;

	public SpriteText _powerText;

	public SpriteText _winText;

	public SpriteText _powerNum;

	public SpriteText _practicePowerNum;

	public SpriteText _winNum;

	public SpriteText _startBtnText;

	public SpriteText _txtWinStreak;

	public UIButton _backBtn;

	public SpriteText _title;

	public UIButton _rankBtn;

	public UIPanel _panel;

	public SpriteText _stateText;

	public PackedSprite _bg;

	public TimerController _timer;

	public UIButton _addPower;

	public SpriteText _addPowerText;

	public UIButton _changeMode;

	public SpriteText _changeModeText;

	public SpriteText _energyText;

	public UIMove[] _energys;

	public SpriteText _maxText;

	public SpriteText _practiceDes;

	public SpriteText _scoreNum;

	public UIButton _rewardBtn;

	public SpriteBase _rewardSign;

	public SpriteText _promoDiscount;

	public SpriteText _promoTimerText;

	private bool waitAFrame;

	private bool onceIsEnough;

	public GCUI _gcUI;

	public UIButton _gcButton;

	public SpriteText _playerCountOnline;

	public GameObject _lobbyObj;

	public GameObject _practiceObj;

	public HandControl handCtrl;

	[HideInInspector]
	public bool _needToCheckEnergy = true;

	private static PvPUIController _instance;

	private List<RoomInfo> _rooms = new List<RoomInfo>();

	private RoomInfo _selectedRoom;

	private bool _isInRoom;


	private bool _isShowing;

	private bool _isSearching;

	public bool _isShowReward;

	private int _matchTotalStep;

	private int _currMatchStep;

	private float waitStartTime = -1f;

	private float waitEventTime = 120f;

	private GameObject pvp_view_invites;

	private UIButton pvp_view_invites_btn;

	public static bool IsPvPChallengeFriends;

	private bool _isChallengingFriends;

	private bool _isViewingInvites;

	public static PvPUIController Instance
	{
		get
		{
			return _instance;
		}
	}

	public bool IsSearching
	{
		get
		{
			return _isSearching;
		}
	}

	public bool IsInRoom
	{
		get
		{
			return _isInRoom;
		}
	}

	public bool IsShowing
	{
		get
		{
			return _isShowing;
		}
	}

	public string LobbyID
	{
		get
		{
			if (PvPManager.Instance.IsPractice)
			{
				return "PVP_PRACTICE";
			}
			return "PVP";
		}
	}

	public bool IsChanllengingFriends
	{
		get
		{
			return _isChallengingFriends;
		}
	}

	public bool IsViewingInvites
	{
		get
		{
			return _isViewingInvites;
		}
	}

	private void Awake()
	{
		_instance = this;
		_rankText.Text = LanguageTextManager.GetString("IDS_PVP_PERSONAL_RANK");
		_powerText.Text = LanguageTextManager.GetString("IDS_PERSONAL_POWER_POINTS");
		_winText.Text = LanguageTextManager.GetString("IDS_PVP_WINNING_RATE");
		_energyText.Text = LanguageTextManager.GetString("IDS_PVP_BATTLE_ENERGY");
		_maxText.Text = LanguageTextManager.GetString("IDS_MAX");
		_addPowerText.Text = LanguageTextManager.GetString("IDS_PVP_ADD_ENERGY");
		_rewardBtn.scriptWithMethodToInvoke = this;
		_rewardBtn.methodToInvoke = "openReward";
		_rankBtn.scriptWithMethodToInvoke = this;
		_rankBtn.methodToInvoke = "onCheckRank";
		_backBtn.scriptWithMethodToInvoke = this;
		_backBtn.methodToInvoke = "hide";
		_startBtn.scriptWithMethodToInvoke = this;
		_addPower.scriptWithMethodToInvoke = this;
		_addPower.methodToInvoke = "addPower";
		_changeMode.scriptWithMethodToInvoke = this;
		_changeMode.methodToInvoke = "changeMode";
		_gcButton.scriptWithMethodToInvoke = this;
		_gcButton.methodToInvoke = "onClickGC";
		_changeModeText.Text = LanguageTextManager.GetString("IDS_PVP_ONE_ON_ONE");
		pvp_view_invites = Object.Instantiate(Resources.Load("pvp_view_invites")) as GameObject;
		Glu.EngineCompat.EW2U4Parent.Set(pvp_view_invites.transform, base.gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		ButtonLink component = pvp_view_invites.GetComponent<ButtonLink>();
		_gcButton.methodToInvoke = "InviteFriends";
		Transform[] componentsInChildren = this.GetComponentsInChildrenU4<Transform>();
		ButtonLink buttonLink = null;
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if ((transform.name == "gcIcon" || transform.name == "playerCount") && (bool)transform.gameObject && transform.gameObject.activeSelf)
			{
				transform.gameObject.SetActive(false);
			}
			else if (transform.name == "gcButton")
			{
				pvp_view_invites_btn = pvp_view_invites.GetComponent<UIButton>();
				pvp_view_invites_btn.width = 250f;
				SpriteText componentInChildren = pvp_view_invites.GetComponentInChildrenU4<SpriteText>();
				componentInChildren.Text = LanguageTextManager.GetString("IDS_VIEW_INVITES");
				componentInChildren.SetCharacterSize(30f);
				componentInChildren = _gcButton.gameObject.GetComponentInChildrenU4<SpriteText>();
				componentInChildren.SetCharacterSize(30f);
				_gcButton.width = 300f;
				pvp_view_invites_btn.methodToInvoke = "ViewInvites";
				pvp_view_invites_btn.scriptWithMethodToInvoke = this;
				pvp_view_invites_btn.width *= 0.9f;
				transform.transform.localPosition = new Vector3(_startBtn.transform.localPosition.x + pvp_view_invites_btn.width, transform.transform.localPosition.y, transform.transform.localPosition.z);
				pvp_view_invites.transform.localPosition = new Vector3(_startBtn.transform.localPosition.x - (pvp_view_invites_btn.width - 10f), transform.transform.localPosition.y, transform.transform.localPosition.z);
				Transform[] componentsInChildren2 = transform.GetComponentsInChildrenU4<Transform>();
				Transform[] array2 = componentsInChildren2;
				foreach (Transform transform2 in array2)
				{
					if (transform2.name == "text")
					{
						transform2.position = new Vector3(transform2.position.x - 23f, transform2.position.y, transform2.position.z);
						break;
					}
				}
			}
			else if (transform.name == "startBtn")
			{
				buttonLink = transform.gameObject.GetComponent<ButtonLink>();
				if ((bool)component)
				{
					component._right = buttonLink;
					buttonLink._left = component;
				}
			}
			else if (transform.name == "BackButton")
			{
				buttonLink = transform.gameObject.GetComponent<ButtonLink>();
				if ((bool)component)
				{
					component._left = buttonLink;
					buttonLink._right = component;
				}
			}
		}
		if ((bool)handCtrl)
		{
			handCtrl._allBtns = this.GetComponentsInChildrenU4<ButtonLink>();
			handCtrl.SetBtnLinksOwner();
		}
	}

	private void changeMode()
	{
	}

	private void onClickGC()
	{
		if (!_isSearching)
		{
			if (PvPManager.Instance.LeftTimes <= 0)
			{
				addPower(true);
			}
			else
			{
				StartCoroutine("doStartGC");
			}
		}
	}

	private IEnumerator doStartGC()
	{
		PvPManager.Instance.IsUsingGameCenter = true;
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		NetworkManager.Instance.Disconnect();
		if (PhotonNetwork.connectionState == ConnectionState.Disconnected)
		{
			PhotonNetwork.offlineMode = true;
		}
		yield return new EW2U4WaitForSeconds(0.3f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		hide(false);
		yield return new EW2U4WaitForSeconds(0.3f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		HomeUIController.Instance.GoToGCLobby();
	}

	private void Start()
	{
		PvPManager.Instance.PvPGameMode = PvPManager.PVP_GameMode.PVP_1VS1;
		PvPManager.Instance._promoTimer._text = _promoTimerText;
		_promoDiscount.gameObject.SetActive(PvPManager.Instance.InPromo);
		string format = "{0}";
		Instance._promoDiscount.Text = string.Format(format, Mathf.RoundToInt(PvPManager.Instance.PromoData._ratio * 100f) + "%");
	}

	private void openReward()
	{
		PvPRewardListController.Instance.show();
	}

	private void addPower()
	{
		addPower(false);
	}

	private void addPower(bool hasTitle)
	{
		if (!_isSearching)
		{
			showAddPowerPopup(hasTitle);
		}
	}

	public void showAddPowerPopup(bool hasTitle)
	{
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "doAddPower";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = PopupManager.Instance;
		buttonConfig2._method = "Close";
		string empty = string.Empty;
		empty = LanguageTextManager.GetString("IDS_PVP_ADD_ENERGY_POPUP_ANDROID");
		int addPowerCost = PvPManager.Instance.getAddPowerCost();
		empty = string.Format(empty, addPowerCost);
		PopupManager.Instance.ShowPopup((!hasTitle) ? string.Empty : LanguageTextManager.GetString("IDS_PVP_NO_ENERGY"), empty, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	private void doAddPower()
	{
		PopupManager.Instance.Close();
		PvPManager.Instance.addPower();
	}

	public void setEnergyPrograss()
	{
		for (int i = 0; i < _energys.Length; i++)
		{
			if (i < PvPManager.Instance.LeftTimes)
			{
				_energys[i].play(0, false);
			}
			else
			{
				_energys[i].play(0, true);
			}
		}
		if (PvPManager.Instance.LeftTimes != PvPManager.Instance.MaxTimes)
		{
			_addPower.controlIsEnabled = true;
		}
		else
		{
			_addPower.controlIsEnabled = false;
		}
		_maxText.gameObject.SetActive(PvPManager.Instance.LeftTimes == PvPManager.Instance.MaxTimes);
	}

	public void onCountDownTimeUp(TimerController sender, int passTime)
	{
		PvPManager.Instance.recoverPower(passTime);
		setEnergyPrograss();
	}

	private void onCheckRank()
	{
		if (!PvPRankController.Instance.isShow())
		{
			PvPManager.Instance.requestRank();
		}
	}

	private void closePopup()
	{
		PopupManager.Instance.Close();
	}

	public void onReceiveRank(bool isRankClose)
	{
		if (isRankClose)
		{
			PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_TOURNAMENT_END"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "closePopup");
			return;
		}
		HomeStatesBarController.Instance.Show(false);
		PvPRankController.Instance.show(PvPManager.Instance.RankRewardNumber);
	}

	public void preShow()
	{
	}

	private IEnumerator timeOutPvPLobby()
	{
		yield return new EW2U4WaitForSeconds(20f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		NetworkManager.Instance.Disconnect();
	}

	public void show()
	{
		if (PopupManager.Instance.IsSaveControl)
		{
			PopupManager.Instance.SaveControl = handCtrl;
		}
		else
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		}
		if (!_isShowing)
		{
			_isSearching = false;
			_isShowing = true;
			HomeStatesBarController.Instance.EnableBuyButton();
			_panel.BringIn();
			reset();
			_gcUI.GCIds = new string[1] { HttpManager.Instance.GCID };
			_gcUI.load();
			_scoreNum.Text = PvPManager.Instance.Score + string.Empty;
			if (PvPManager.Instance.Rank < 0)
			{
				_rankNum.Text = "--";
			}
			else
			{
				_rankNum.Text = "# " + (PvPManager.Instance.Rank + 1);
			}
			int pvPWinningStreak = GameManager.Instance.PlayerProfile.PvPWinningStreak;
			_txtWinStreak.Text = string.Format(LanguageTextManager.GetString("IDS_PVPSTREAKCOUNT"), pvPWinningStreak);
			if (pvPWinningStreak > 1)
			{
				_txtWinStreak.Hide(false);
			}
			else
			{
				_txtWinStreak.Hide(true);
			}
			float f = 0f;
			if (PvPManager.Instance.PvPTimes > 0)
			{
				f = (float)PvPManager.Instance.WinTimes / (float)PvPManager.Instance.PvPTimes * 100f;
			}
			_winNum.Text = Mathf.RoundToInt(f) + "%";
			_powerNum.Text = PvPManager.Instance.PowerScore + string.Empty;
			_practicePowerNum.Text = PvPManager.Instance.PowerScore + string.Empty;
			setEnergyPrograss();
			_startBtn.controlIsEnabled = false;
			if (!PvPManager.Instance.IsRankClose)
			{
				_stateText.Text = LanguageTextManager.GetString("IDS_PVP_LOBBY_CONNECTING");
				StartCoroutine(waitForRoom());
			}
			else
			{
				_stateText.Text = LanguageTextManager.GetString("IDS_PVP_TOURNAMENT_END");
			}
			HomeStatesBarController.Instance.Show(true);
			onSetDaily();
			if (PvPManager.Instance.ShouldShowScorePopup)
			{
				PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_DAILY_REWARD_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "closePopup");
				PvPManager.Instance.ShouldShowScorePopup = false;
			}
			if (_isShowReward)
			{
				PvPRewardPanelControl.Instance.show();
				_isShowReward = false;
			}
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingPVP = true;
			}
		}
	}

	public void showPractice(bool isPopup)
	{
		if (PopupManager.Instance.IsSaveControl)
		{
			PopupManager.Instance.SaveControl = handCtrl;
		}
		else
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		}
		_isSearching = false;
		HomeStatesBarController.Instance.EnableBuyButton();
		_isShowing = true;
		PvPManager.Instance.checkPowerScore();
		_panel.BringIn();
		reset();
		_lobbyObj.SetActive(false);
		_practiceObj.SetActive(true);
		StartCoroutine(waitForRoom());
		HomeStatesBarController.Instance.Show(true);
		_title.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_LOBBY");
		_practicePowerNum.Text = PvPManager.Instance.PowerScore + string.Empty;
		_txtWinStreak.Hide(true);
		setEnergyPrograss();
		if (!GameManager.Instance.PlayerProfile.IsValid)
		{
			_practiceDes.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_JB_ANDROID");
			return;
		}
		string gCID = HttpManager.Instance.GCID;
		if (gCID == null || gCID.Length == 0)
		{
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingPVP = true;
			}
			_practiceDes.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_NOGC_ANDROID");
			if (isPopup && PvPManager.Instance.PracticePopupTime == 0)
			{
				if ((bool)HomeUIController.Instance)
				{
					HomeUIController.Instance.isShowingMessageClose = true;
				}
				PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_NOGC_ANDROID"));
			}
			return;
		}
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingPVP = true;
		}
		_practiceDes.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_GC_ANDROID");
		if (isPopup && PvPManager.Instance.PracticePopupTime == 0)
		{
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingMessageClose = true;
			}
			PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_GC_ANDROID"));
		}
	}

	public void onSetDaily()
	{
		PvPRewardListController.Instance.setup();
	}

	private IEnumerator waitForRoom()
	{
		yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_startBtn.controlIsEnabled = true;
		_stateText.Text = string.Empty;
		waitStartTime = -1f;
	}

	public void hide()
	{
		hide(true);
	}

	public void hide(bool isBackHome)
	{
		if (!PvPRankController.Instance.isShow())
		{
			Logger.log(LOG_TYPE.Normal, "onCancel()");
			_isShowing = false;
			_panel.Dismiss();
			_rooms.Clear();
			onCancel();
			if (isBackHome)
			{
				onceIsEnough = false;
				waitAFrame = true;
				NetworkManager.Instance.IsPVPEnabled = false;
				HomeUIController.Instance.GoToHome();
			}
		}
	}

	private void onStart()
	{
		if (!PvPRankController.Instance.isShow())
		{
			if (PlayerPrefs.HasKey("isPvPServerOnLine") && PlayerPrefs.GetInt("isPvPServerOnLine") != 1)
			{
				NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_PVP_SERVER_DOWN"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
				return;
			}
			if (PvPManager.Instance.LeftTimes <= 0)
			{
				addPower(true);
				return;
			}
			StartCoroutine("timeOutPvPLobby");
			HomeStatesBarController.Instance.DisableBuyButton();
			_isSearching = true;
			_stateText.Text = LanguageTextManager.GetString("IDS_PVP_CONNECTING");
			_rooms.Clear();
			_rankBtn.controlIsEnabled = false;
			_rewardBtn.controlIsEnabled = false;
			_backBtn.gameObject.SetActive(false);
			_startBtnText.Text = LanguageTextManager.GetString("IDS_PVP_CANCEL");
			_startBtn.methodToInvoke = "onCancel";
			_gcButton.gameObject.SetActive(false);
			pvp_view_invites_btn.gameObject.SetActive(false);
			HomeUIController.Instance.isShowingCancel = true;
			GameManager.Instance.SelectedStageId = PvPManager.Instance.getLevelId();
			PGSNetworkManager.Instance.Reset();
			PGSNetworkManager.Instance.CreateRoomForPvP();
		}
	}

	public void HandleMatching()
	{
		if (_currMatchStep < _matchTotalStep)
		{
			string matchCondition = PvPManager.Instance.GetMatchCondition(_currMatchStep);
			ConsoleManager.Instance.OutputToConsole("pvp match condition : " + matchCondition, EW_OUTPUT_TYPE.NETWORK);
			PhotonNetwork.JoinRandomRoom(LobbyID, LobbyType.SqlLobby, matchCondition);
			_currMatchStep++;
		}
		else
		{
			ConsoleManager.Instance.OutputToConsole("Not Found Match ! Create a new pvp room .", EW_OUTPUT_TYPE.NETWORK);
			GameManager.Instance.SelectedStageId = PvPManager.Instance.getLevelId();
			NetworkManager.Instance.LaunchServer();
		}
	}

	private void Update()
	{
		if (_isChallengingFriends || _isViewingInvites)
		{
			return;
		}
		if (waitAFrame)
		{
			waitAFrame = false;
			HomeUIController.Instance.isShowingPVP = false;
		}
		if (PvPManager.Instance.IsPractice)
		{
			if (!_backBtn.IsHidden())
			{
				_gcButton.gameObject.SetActive(true);
				if (pvp_view_invites != null)
				{
					pvp_view_invites.SetActive(true);
				}
			}
		}
		else
		{
			_gcButton.gameObject.SetActive(false);
			if (pvp_view_invites != null)
			{
				pvp_view_invites.SetActive(false);
			}
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && !HomeUIController.Instance.isShowingTournamentReward)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && !HomeUIController.Instance.isShowingTournamentReward)
#endif
		{
			if (HomeUIController.Instance.isShowingCancel)
			{
				onCancel();
			}
			else if (!_backBtn.IsHidden() && (bool)HomeUIController.Instance && HomeUIController.Instance.isShowingPVP && !HomeUIController.Instance.isShowingMessageClose && !HomeUIController.Instance.isShowingLeaderBoards && !HomeUIController.Instance.isShowingRewards)
			{
				hide();
			}
		}
		if (waitStartTime != -1f && Time.time - waitStartTime > waitEventTime)
		{
			PluginManager.Instance.trackPvPWait();
			waitStartTime = -1f;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private int CompareIndices(PhotonPlayer p1, PhotonPlayer p2)
	{
		return p1.ID - p2.ID;
	}

	private void startLevel()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_fight");
		PhotonNetwork.room.open = false;
		PhotonNetwork.room.visible = false;
		_startBtn.controlIsEnabled = false;
	}

	private void onCancel()
	{
		HomeUIController.Instance.isShowingCancel = false;
		if (!PvPRankController.Instance.isShow())
		{
			Logger.log(LOG_TYPE.Normal, "onCancel()");
			NetworkManager.Instance.LeaveRoom();
			if (!_isChallengingFriends || !_isViewingInvites)
			{
				PGSNetworkManager.Instance.Reset();
			}
			_startBtn.controlIsEnabled = false;
			_stateText.Text = string.Empty;
			StopCoroutine("timeOutPvPLobby");
		}
	}

	public void onCreatedRoom()
	{
		_stateText.Text = LanguageTextManager.GetString("IDS_PVP_SEARCHING");
		waitStartTime = Time.time;
	}

	private void reset()
	{
		_startBtnText.Text = LanguageTextManager.GetString("IDS_PVP_BATTLE_START");
		_stateText.Text = string.Empty;
		waitStartTime = -1f;
		_startBtn.methodToInvoke = "onStart";
		_isInRoom = false;
		_startBtn.controlIsEnabled = true;
		_rankBtn.controlIsEnabled = true;
		_rewardBtn.controlIsEnabled = true;
		_backBtn.gameObject.SetActive(true);
		_lobbyObj.SetActive(!PvPManager.Instance.IsPractice);
		_practiceObj.SetActive(PvPManager.Instance.IsPractice);
		_changeMode.gameObject.SetActive(false);
		IsPvPChallengeFriends = false;
		if (PvPManager.Instance.IsPractice)
		{
			_title.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_LOBBY");
		}
		else
		{
			_title.Text = LanguageTextManager.GetString("IDS_PVP_LOBBY");
		}
		onSetDaily();
	}

	public void onError()
	{
		if (NetworkManager.Instance.IsPVPEnabled && (!PvPManager.Instance.IsPractice || !PvPManager.Instance.IsUsingGameCenter))
		{
			NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
			NetworkManager.Instance.Disconnect();
			if (IsShowing)
			{
				reset();
			}
		}
	}

	public void onJoinRoom()
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			StopCoroutine("timeOutPvPLobby");
			_stateText.Text = LanguageTextManager.GetString("IDS_PVP_SEARCHING");
			_startBtnText.Text = LanguageTextManager.GetString("IDS_PVP_CANCEL");
			_startBtn.methodToInvoke = "onCancel";
			if (PhotonNetwork.room.playerCount < PhotonNetwork.room.maxPlayers)
			{
				_startBtn.SetControlState(UIButton.CONTROL_STATE.NORMAL);
			}
			_isInRoom = true;
			waitStartTime = Time.time;
			NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		}
	}

	public void onJoinRoomPGS()
	{
		Logger.log(LOG_TYPE.Normal, "onJoinRoomPGS()");
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			Logger.log(LOG_TYPE.Normal, "onJoinRoomPGS() bailing out as its not PVP.");
			return;
		}
		StopCoroutine("timeOutPvPLobby");
		_stateText.Text = LanguageTextManager.GetString("IDS_PVP_SEARCHING");
		_startBtnText.Text = LanguageTextManager.GetString("IDS_PVP_CANCEL");
		_startBtn.methodToInvoke = "onCancel";
		_isInRoom = true;
		NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		setNID_PGS();
	}

	public void startPvPLevel()
	{
		Logger.log(LOG_TYPE.Normal, "startPvPLevel()");
		setNID_PGS();
		SoundManager.Instance.PlaySoundEffect("ui_button_fight");
		NetworkManager.Instance.StartLevel();
		_startBtn.controlIsEnabled = false;
	}

	public void setNID_PGS()
	{
		Logger.log(LOG_TYPE.Normal, "setNID_PGS() going to be " + ((!PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator) ? 1 : 0));
		NetworkManager.Instance.NID = ((!PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator) ? 1 : 0);
	}

	public void onJoinRoomFailed()
	{
		if (NetworkManager.Instance.IsPVPEnabled && (!PvPManager.Instance.IsPractice || !PvPManager.Instance.IsUsingGameCenter))
		{
			StopCoroutine("timeOutPvPLobby");
			GameManager.Instance.SelectedStageId = PvPManager.Instance.getLevelId();
			NetworkManager.Instance.LaunchServer();
		}
	}

	public void onConnectedToServer()
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
		}
	}

	public void onLeaveRoom()
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			Logger.log(LOG_TYPE.Normal, "onLeaveRoom");
			if (!_startBtn.controlIsEnabled && !onceIsEnough)
			{
				StartCoroutine(showStartBtn(2f));
				onceIsEnough = true;
			}
		}
	}

	private IEnumerator showStartBtn(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		reset();
		_isSearching = false;
		HomeStatesBarController.Instance.EnableBuyButton();
		if (PvPManager.Instance.IsPractice)
		{
			showPractice(false);
		}
	}

	private void InviteFriends()
	{
		_gcButton.enabled = false;
		hide(false);
		StartCoroutine("InviteFriendsCR");
	}

	private IEnumerator InviteFriendsCR()
	{
		Logger.log(LOG_TYPE.Normal, "InviteFriendsCR");
		PGSNetworkManager.Instance.Reset();
		PGSNetworkManager.Instance._isAutoMatchMode = false;
		_isChallengingFriends = true;
		LaunchGCPanel();
		yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		PGSNetworkManager.Instance.InviteFriendsForPvP();
		_gcButton.enabled = true;
	}

	private void ViewInvites()
	{
		pvp_view_invites_btn.enabled = false;
		hide(false);
		StartCoroutine("ViewInvitesCR");
	}

	private IEnumerator ViewInvitesCR()
	{
		Logger.log(LOG_TYPE.Normal, "ViewInvitesCR");
		_isViewingInvites = true;
		LaunchGCPanel();
		yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		PlayGameServices.ViewInvites();
		pvp_view_invites_btn.enabled = true;
	}

	public void LaunchGCPanel()
	{
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		HomeUIController.Instance.DoToGCLobby();
	}

	public void onJoinedRoom()
	{
		Logger.log(LOG_TYPE.Normal, "onJoinedRoom");
		hide(false);
		LaunchGCPanel();
	}

	public void ResetFlags()
	{
		Logger.log(LOG_TYPE.Normal, "ResetFlags()");
		_isChallengingFriends = false;
		_isViewingInvites = false;
	}

	public void Reset()
	{
		Logger.log(LOG_TYPE.Normal, "Reset()");
		ResetFlags();
		if (GameCenterLobbyController.Instance.IsShowing)
		{
			GameCenterLobbyController.Instance.BackToMainMenu();
		}
	}
}
