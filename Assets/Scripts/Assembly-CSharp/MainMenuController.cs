using System.Collections;
using Glu.Plugins.AAds;
using Glu.Plugins.ASocial;
using UnityEngine;

public class MainMenuController : MonoBehaviour, CountDownCallBack
{
	private static MainMenuController _instance;

	public GameObject _btnQuestExclamationGreen;

	public GameObject _btnQuestExclamationYellow;

	public PackedSprite _iconPvpPromo;

	private PackedSprite _exclamationGreen;

	private PackedSprite _exclamationYellow;

	public PackedSprite[] _mBoxHint;

	public PackedSprite _newQuestFlag;

	public PackedSprite _newRewanBtnFlag;

	public PackedSprite _rewardQuestFlag;

	public SpriteText _singlePlayerText;

	public SpriteText _multiPlayerText;

	public SpriteText _shopText;

	public SpriteText _inventoryText;

	public SpriteText _skillText;

	public SpriteText _questText;

	public TimerController _pvpTimer;

	public SpriteText _pvpTimerText;

	public SpriteText _missionText;

	public SpriteText _rewanText;

	public UIButton _missionBtn;

	public UIButton _rewanBtn;

	public SpriteBase _newSkillAlertIcon;

	public PackedSprite _gamecenterIcon;

	public PackedSprite _singleGameCenterIcon;

	public UIButton _iCloudButton;

	public UIStateToggleBtn _storyBtn;

	public UIStateToggleBtn _multiplayerBtn;

	public UIStateToggleBtn _questBtn;

	public UIButton _multiBtnLobby;

	public UIButton _multiBtnGameCenter;

	public UIButton _singleLobby;

	public UIButton _singleGameCenter;

	public UIButton _singlePlayerBtn;

	public PackedSprite _singlePlayerDoubleCoinBG;

	public PackedSprite _multiPlayerDoubleCoinBG;

	public PackedSprite _singlePlayerDoubleXpBG;

	public PackedSprite _multiPlayerDoubleXpBG;

	public PackedSprite _singlePlayerDoubleCoinFlash;

	public PackedSprite _multiPlayerDoubleCoinFlash;

	public PackedSprite _singlePlayerDoubleXpFlash;

	public PackedSprite _multiPlayerDoubleXpFlash;

	public SpriteText _singlePlayerDoubleCoinText;

	public SpriteText _multiPlayerDoubleCoinText;

	public SpriteText _singlePlayerDoubleXpText;

	public SpriteText _multiPlayerDoubleXpText;

	public SpriteText _pvpLvlMinNotReached;

	public UIButton _dragonTitleButton;

	public SpriteText _dragonTitleButtonText;

	public PackedSprite _dragonTitleNewIcon;

	public SpriteBase _dailyMissionTip;

	public SpriteBase _dailyMissionFlash;

	public SpriteText _dailyMissionText;

	public Transform _singleTrans;

	public Transform _multiTrans;

	public Transform _missionTrans;

	public Transform _stopTrans;

	public float _showPanelTime = 0.5f;

	private PromotionUI _xpPromotion;

	private PromotionUI _coinPromotion;

	private int _dailyCountSeconds;

	private float _dailyCountDownTimer = 1f;

	private string _countDownStr;

	private GameObject gPlusPanel;

	private bool gPlusPanelShowing;

	private UIButton realSignInBtn;

	private UIButton googlePlusSigInBtn;

	private UIButton googlePlusSignOutBtn;

	private GameObject androidGiftingGO;

	public GameObject androidSessionMGO;

	private ButtonLink _gSignInBL;

	private ButtonLink _gSignOutBL;

	private HandControl _gPanelHandControl;

	private ButtonLink _questBL;

	private ButtonLink _sessionMBL;

	private float _oldX;

	private float _speed;

	private Transform _selectTrans;

	public GameObject _pvpTourAcitveEffect;

	public SpriteBase _pvpTourEndIcon;

	public HandControl handCtrl;

	public UIButton _promotionIAPBtn;

	private TimerController _promotionIAPTimer;

	private float _lastTime;

	public static MainMenuController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(MainMenuController)) as MainMenuController;
			}
			return _instance;
		}
	}

	public TimerController PromotionIAPTimer
	{
		get
		{
			return _promotionIAPTimer;
		}
	}

	public bool IsPromotionIAPAcitve
	{
		get
		{
			return _promotionIAPTimer.curTime > 0;
		}
	}

	private void Awake()
	{
		_instance = this;
		_exclamationGreen = _btnQuestExclamationGreen.GetComponent<PackedSprite>();
		_exclamationYellow = _btnQuestExclamationYellow.GetComponent<PackedSprite>();
		_xpPromotion = new PromotionUI(0, 0f, false, null);
		_xpPromotion.addFlag(_singlePlayerDoubleXpFlash);
		_xpPromotion.addFlag(_singlePlayerDoubleXpBG);
		_xpPromotion.addText(_singlePlayerDoubleXpText);
		_xpPromotion.addFlag(_multiPlayerDoubleXpBG);
		_xpPromotion.addFlag(_multiPlayerDoubleXpFlash);
		_xpPromotion.addText(_multiPlayerDoubleXpText);
		_coinPromotion = new PromotionUI(0, 0f, false, null);
		_coinPromotion.addFlag(_singlePlayerDoubleCoinFlash);
		_coinPromotion.addFlag(_singlePlayerDoubleCoinBG);
		_coinPromotion.addText(_singlePlayerDoubleCoinText);
		_coinPromotion.addFlag(_multiPlayerDoubleCoinBG);
		_coinPromotion.addFlag(_multiPlayerDoubleCoinFlash);
		_coinPromotion.addText(_multiPlayerDoubleCoinText);
		_oldX = _singleTrans.localPosition.x;
		float num = _stopTrans.localPosition.x - _oldX;
		_speed = num / _showPanelTime;
		_pvpTimerText.Text = "--:--:--";
		handCtrl = GetComponent<HandControl>();
		_promotionIAPTimer = base.gameObject.AddComponent<TimerController>();
		_promotionIAPTimer._useRealTime = true;
		_promotionIAPTimer._text = _promotionIAPBtn.spriteText;
	}

	public void onCountDownTimeUp(TimerController sender, int passTime)
	{
		if (sender == _pvpTimer)
		{
			_pvpTimerText.Text = "--:--:--";
			PvPManager.Instance.requestRankTime(false);
		}
		else if (sender == _promotionIAPTimer)
		{
			PromotionManager.Instance.OnCloseIAPPromotion();
		}
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
		_instance = null;
		PromotionManager.Instance.XPPromotion.removeUI(_xpPromotion);
		PromotionManager.Instance.CoinPromotion.removeUI(_coinPromotion);
	}

	private void Start()
	{
		PvPManager.Instance.startRankTimer();
		PromotionManager.Instance.XPPromotion.addUI(_xpPromotion);
		PromotionManager.Instance.CoinPromotion.addUI(_coinPromotion);
		_dailyMissionText.Text = LanguageTextManager.GetString("IDS_PVP_LOBBY");
		_dragonTitleButtonText.Text = LanguageTextManager.GetString("IDS_MBOX_NAME");
		string text = " x" + (int)((double)(PromotionManager.Instance.CoinPromotion._ratio * 100f) + 0.1) + "%";
		_singlePlayerDoubleCoinText.Text = LanguageTextManager.GetString("IDS_NAME_COINS_PROMOTION") + text;
		_multiPlayerDoubleCoinText.Text = LanguageTextManager.GetString("IDS_NAME_COINS_PROMOTION") + text;
		text = " x" + (int)((double)(PromotionManager.Instance.XPPromotion._ratio * 100f) + 0.1) + "%";
		_singlePlayerDoubleXpText.Text = LanguageTextManager.GetString("IDS_EXP") + text;
		_multiPlayerDoubleXpText.Text = LanguageTextManager.GetString("IDS_EXP") + text;
		_singlePlayerText.Text = LanguageTextManager.GetString("IDS_BUTTON_STORY");
		_multiPlayerText.Text = LanguageTextManager.GetString("IDS_BUTTON_BATTLE");
		_shopText.Text = LanguageTextManager.GetString("IDS_BUTTON_SHOP");
		_inventoryText.Text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
		_skillText.Text = LanguageTextManager.GetString("IDS_SKILL");
		_questText.Text = LanguageTextManager.GetString("IDS_QUEST");
		_missionText.Text = LanguageTextManager.GetString("IDS_QUEST");
		_rewanText.Text = LanguageTextManager.GetString("IDS_DRAGON_POINT_TITLE");
		_missionBtn.scriptWithMethodToInvoke = HomeUIController.Instance;
		_missionBtn.methodToInvoke = "GoToQuest";
		_rewanBtn.scriptWithMethodToInvoke = this;
		_rewanBtn.methodToInvoke = "GoToDragonTitle";
		_iCloudButton.scriptWithMethodToInvoke = this;
		_iCloudButton.methodToInvoke = "GoToiCloud";
		_dragonTitleButton.scriptWithMethodToInvoke = HomeUIController.Instance;
		_dragonTitleButton.methodToInvoke = "GoToMBox";
		_multiplayerBtn.scriptWithMethodToInvoke = this;
		_multiplayerBtn.methodToInvoke = "OnClick_PVP";
		_multiplayerBtn.SetToggleState(1);
		_questBtn.SetToggleState(1);
		_rewanBtn.Hide(true);
		_storyBtn.scriptWithMethodToInvoke = this;
		_storyBtn.methodToInvoke = "OnClick_Story";
		_storyBtn.SetToggleState(1);
		_multiBtnLobby.Text = LanguageTextManager.GetString("IDS_PVP_LOBBY");
		_multiBtnLobby.scriptWithMethodToInvoke = this;
		_multiBtnLobby.methodToInvoke = "gotoPvPLobby";
		_multiBtnLobby.Hide(true);
		_multiBtnGameCenter.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_LOBBY");
		_multiBtnGameCenter.scriptWithMethodToInvoke = this;
		_multiBtnGameCenter.methodToInvoke = "gotoPvPGameCenter";
		_multiBtnGameCenter.Hide(true);
		_singlePlayerBtn.Text = LanguageTextManager.GetString("IDS_BUTTON_SINGLE_PLAY");
		_singlePlayerBtn.scriptWithMethodToInvoke = HomeUIController.Instance;
		_singlePlayerBtn.methodToInvoke = "GoToSinglePlay";
		_singlePlayerBtn.Hide(true);
		_singleLobby.Text = LanguageTextManager.GetString("IDS_BUTTON_MULTI_PLAY");
		_singleLobby.scriptWithMethodToInvoke = this;
		_singleLobby.methodToInvoke = "OnClick_Multiplayer_Android";
		_singleLobby.Hide(true);
		_singleGameCenter.Text = LanguageTextManager.GetString("IDS_GAMECENTER_ANDROID");
		_singleGameCenter.scriptWithMethodToInvoke = HomeUIController.Instance;
		_singleGameCenter.methodToInvoke = "GoToGCLobby";
		_singleGameCenter.Hide(true);
		_singleGameCenterIcon.Hide(true);
		_gamecenterIcon.Hide(true);
		Transform child = base.gameObject.transform.GetChild(1);
		GameObject gameObject = child.gameObject.transform.Find("OptionButton").gameObject;
		androidGiftingGO = GetButtonGO("AAdsGiftButton");
		Glu.EngineCompat.EW2U4Parent.Set(androidGiftingGO.transform, child); // PORT (CD-039): Unity 4.2.1 sibling order
		androidGiftingGO.transform.position = new Vector3(gameObject.transform.position.x + 135f, gameObject.transform.position.y, gameObject.transform.position.z);
		androidSessionMGO = GetButtonGO("AAdsSessionMButton");
		Glu.EngineCompat.EW2U4Parent.Set(androidSessionMGO.transform, child); // PORT (CD-039): Unity 4.2.1 sibling order
		androidSessionMGO.transform.position = new Vector3(gameObject.transform.position.x + 135f + 70f, gameObject.transform.position.y, gameObject.transform.position.z);
		if (PGSNetworkManager.UsingPGS)
		{
			Transform child2 = base.gameObject.transform.GetChild(1);
			GameObject gameObject2 = child2.gameObject.transform.Find("OptionButton").gameObject;
			GameObject gameObject3 = null;
			gameObject3 = GetButtonGO("gPlusSignOutBtn");
			googlePlusSignOutBtn = gameObject3.GetComponent<UIButton>();
			googlePlusSignOutBtn.scriptWithMethodToInvoke = this;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject3.transform, child2); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject3.transform.position = new Vector3(gameObject2.transform.position.x + 135f + 140f, gameObject2.transform.position.y, gameObject2.transform.position.z);
			GameObject gameObject4 = null;
			gameObject4 = GetButtonGO("gPlusSignInBtn");
			googlePlusSigInBtn = gameObject4.GetComponent<UIButton>();
			googlePlusSigInBtn.scriptWithMethodToInvoke = this;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject4.transform, child2); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject4.transform.position = new Vector3(gameObject2.transform.position.x + 135f + 140f, gameObject2.transform.position.y, gameObject2.transform.position.z);
			gPlusPanel = GetButtonGO("gPlusPanel");
			gPlusPanel.transform.position = new Vector3(gameObject4.transform.position.x - 30f, gameObject4.transform.position.y + 82f, gameObject4.transform.position.z);
			gPlusPanel.SetActive(false);
			Glu.EngineCompat.EW2U4Parent.Set(gPlusPanel.transform, child2); // PORT (CD-039): Unity 4.2.1 sibling order
			UIButton component = gPlusPanel.transform.Find("launchLeaderboardsBtn").GetComponent<UIButton>();
			component.scriptWithMethodToInvoke = this;
			component.Text = LanguageTextManager.GetString("IDS_LEADERBOARDS");
			component = gPlusPanel.transform.Find("launchAchievementsBtn").GetComponent<UIButton>();
			component.scriptWithMethodToInvoke = this;
			component.Text = LanguageTextManager.GetString("IDS_ACHIEVEMENTS");
			if ((bool)_iCloudButton && (bool)_iCloudButton.gameObject && (bool)gameObject)
			{
				ButtonLink component2 = _iCloudButton.gameObject.GetComponent<ButtonLink>();
				ButtonLink component3 = gameObject.GetComponent<ButtonLink>();
				if ((bool)component2 && (bool)component3)
				{
					ButtonLink componentInChildren = androidGiftingGO.GetComponentInChildrenU4<ButtonLink>();
					componentInChildren.gamepadIconObj = androidGiftingGO.transform.Find("gamepadIconObj").gameObject;
					_sessionMBL = androidSessionMGO.GetComponentInChildrenU4<ButtonLink>();
					_sessionMBL.gamepadIconObj = androidSessionMGO.transform.Find("gamepadIconObj").gameObject;
					_gSignInBL = gameObject3.GetComponentInChildrenU4<ButtonLink>();
					_gSignInBL.gamepadIconObj = gameObject3.transform.Find("gamepadIconObj").gameObject;
					_gSignOutBL = gameObject4.GetComponentInChildrenU4<ButtonLink>();
					_gSignOutBL.gamepadIconObj = gameObject4.transform.Find("gamepadIconObj").gameObject;
					component2._up = component3._up;
					_questBL = component2._right;
					component2._right = componentInChildren;
					componentInChildren._up = component3._up;
					componentInChildren._left = component2;
					componentInChildren._right = _sessionMBL;
					_sessionMBL._up = component3._up;
					_sessionMBL._left = componentInChildren;
					_gSignInBL._up = component3._up;
					_gSignInBL._left = _sessionMBL;
					_gSignInBL._right = _questBL;
					_gSignOutBL._up = component3._up;
					_gSignOutBL._left = _sessionMBL;
					_gSignOutBL._right = _questBL;
					component2._ownerHandCtrl._allBtns = component2._ownerHandCtrl.gameObject.GetComponentsInChildrenU4<ButtonLink>();
					component2._ownerHandCtrl.SetBtnLinksOwner();
					if ((bool)gPlusPanel)
					{
						_gPanelHandControl = gPlusPanel.GetComponent<HandControl>();
						_gPanelHandControl._parentHandCtrl = component2._ownerHandCtrl;
						_gSignInBL._childHandCtrl = _gPanelHandControl;
						_gSignOutBL._childHandCtrl = _gPanelHandControl;
					}
				}
			}
			component = gPlusPanel.transform.Find("SignInBtn").GetComponent<UIButton>();
			component.scriptWithMethodToInvoke = this;
			if (PlayGameServices.IsSignedIn)
			{
				component.Text = LanguageTextManager.GetString("IDS_SIGN_OUT");
				GameObject gameObject5 = googlePlusSignOutBtn.gameObject.transform.Find("label").gameObject;
				if (gameObject5 != null)
				{
					SpriteText component4 = gameObject5.GetComponent<SpriteText>();
					if (!string.IsNullOrEmpty(PlayGameServices.GetDisplayName()))
					{
						component4.Text = "[" + PlayGameServices.GetDisplayName() + "]";
					}
					else
					{
						component4.Text = LanguageTextManager.GetString("IDS_DISPLAY_NAME");
					}
					component4.transform.position = new Vector3(googlePlusSigInBtn.transform.position.x + component4.GetWidth(component4.Text) / 2f + googlePlusSigInBtn.width / 2f + 10f, gameObject5.transform.position.y, gameObject5.transform.position.z);
				}
			}
			else
			{
				component.Text = LanguageTextManager.GetString("IDS_SIGN_IN");
				GameObject gameObject6 = googlePlusSigInBtn.gameObject.transform.Find("label").gameObject;
				if (gameObject6 != null)
				{
					SpriteText component5 = gameObject6.GetComponent<SpriteText>();
					component5.Text = "[" + LanguageTextManager.GetString("IDS_SIGN_IN") + "]";
					component5.transform.position = new Vector3(googlePlusSigInBtn.transform.position.x + component5.GetWidth(component5.Text) / 2f + googlePlusSigInBtn.width / 2f, gameObject6.transform.position.y, gameObject6.transform.position.z);
				}
			}
			realSignInBtn = component;
			if (!PlayGameServices.IsPlayServicesSupportedOnDevice())
			{
				ToggleButtonVisibility(googlePlusSigInBtn, false);
				ToggleButtonVisibility(googlePlusSignOutBtn, false);
			}
			else if (PlayGameServices.IsSignedIn)
			{
				ToggleButtonVisibility(googlePlusSigInBtn, false);
				ToggleButtonVisibility(googlePlusSignOutBtn, true);
			}
			else
			{
				ToggleButtonVisibility(googlePlusSigInBtn, true);
				ToggleButtonVisibility(googlePlusSignOutBtn, false);
			}
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		_promotionIAPBtn.Text = LanguageTextManager.GetString("IDS_PROMOTION_IAP_ANDROID");
		_promotionIAPBtn.scriptWithMethodToInvoke = this;
		_promotionIAPBtn.methodToInvoke = "GoToPromotionIAP";
		_promotionIAPTimer.Format = TimerController.TimeFormat.hour_min_second;
		_promotionIAPTimer.ConnectCallbackScript(this);
		PromotionManager.Instance.TryOpenIAPPromotion();
		MissionManager.Instance.setAllCurrentMission();
		MissionManager.Instance.CheckMission();
		CheckPvpPromoState();
		CheckQuestTipState();
		CheckMBoxHintState();
		CheckNewSkillTip();
		CheckDailyQuest();
		CheckICloudButton();
		CheckDragonTitleTip();
		_lastTime = Time.realtimeSinceStartup;
		_pvpTourAcitveEffect.GetComponent<Renderer>().enabled = true;
		if (GamePadManager.Instance.GamePadEnabled)
		{
			StartCoroutine(ShowGamepadInstruction());
		}
	}

	private IEnumerator ShowGamepadInstruction()
	{
		yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (GamepadInstructionController.Instance != null)
		{
			GamepadInstructionController.Instance.Show(false);
		}
	}

	public void CheckPvpPromoState()
	{
		if (PvPManager.Instance.InPromo)
		{
			_iconPvpPromo.Hide(false);
		}
		else
		{
			_iconPvpPromo.Hide(true);
		}
	}

	public void CheckQuestTipState()
	{
		if (MissionManager.Instance != null)
		{
			_exclamationGreen.Hide(true);
			_exclamationYellow.Hide(true);
			_newQuestFlag.Hide(true);
			_rewardQuestFlag.Hide(true);
			if (MissionManager.Instance.HasNewMission())
			{
				_exclamationGreen.Hide(false);
				_newQuestFlag.Hide(false);
			}
			else if (MissionManager.Instance.HasCanGetRewardMission())
			{
				_exclamationYellow.Hide(false);
				_rewardQuestFlag.Hide(false);
			}
		}
	}

	public void CheckMBoxHintState()
	{
		if (!(GameManager.Instance != null) || !(MBoxUIController.Instance._mboxPromotion != null))
		{
			return;
		}
		if (GameManager.Instance.PlayerProfile.FreeMboxTime > 0 || MBoxUIController.Instance._mboxPromotion.IsInTime)
		{
			PackedSprite[] mBoxHint = _mBoxHint;
			foreach (PackedSprite packedSprite in mBoxHint)
			{
				packedSprite.Hide(false);
			}
		}
		else
		{
			PackedSprite[] mBoxHint2 = _mBoxHint;
			foreach (PackedSprite packedSprite2 in mBoxHint2)
			{
				packedSprite2.Hide(true);
			}
		}
	}

	private void onClickQuest()
	{
		bool flag = !_rewanBtn.IsHidden();
		_questBtn.SetState(flag ? 1 : 0);
		hideMissionPanel(flag);
		if (!flag)
		{
			startShowPanel(_missionTrans);
		}
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
	}

	public void CheckDailyQuest()
	{
		if (MissionManager.Instance != null)
		{
			bool flag = !MissionManager.Instance.hasDailyQuest();
			_dailyCountSeconds = MissionManager.Instance.getDailyMissionTime();
			_dailyCountDownTimer = 1f;
			convertToTimerString(_dailyCountSeconds);
		}
	}

	public void setTimerText()
	{
		_dailyMissionText.Text = LanguageTextManager.GetString((!PvPManager.Instance.IsRankClose) ? "IDS_PVP_LOBBY" : "IDS_PVP_TOURNAMENT_START");
	}

	public void CheckNewSkillTip()
	{
		if (GameManager.Instance.IsShowNewSkillUpgradeTip())
		{
			_newSkillAlertIcon.Hide(false);
		}
		else
		{
			_newSkillAlertIcon.Hide(true);
		}
	}

	public void CheckDragonTitleTip()
	{
		if (GameManager.Instance.IsAnyTitleUnAwarded())
		{
			_dragonTitleNewIcon.Hide(false);
			_newRewanBtnFlag.Hide(false);
		}
		else
		{
			_dragonTitleNewIcon.Hide(true);
			_newRewanBtnFlag.Hide(true);
		}
	}

	public void GoToiCloud()
	{
		HomeUIController.Instance.GoToICloud();
	}

	public void GoToDragonTitle()
	{
		HomeUIController.Instance.GoToDragonTitle();
	}

	public void CheckICloudButton()
	{
		if (PluginICloud.IsSystemSupport)
		{
			_iCloudButton.controlIsEnabled = true;
			_iCloudButton.Hide(false);
		}
		else
		{
			_iCloudButton.controlIsEnabled = false;
			_iCloudButton.Hide(true);
		}
	}

	private void Update()
	{
		float num = Time.realtimeSinceStartup - _lastTime;
		_lastTime = Time.realtimeSinceStartup;
		_dailyCountDownTimer -= num;
		if (_dailyCountDownTimer <= 0f)
		{
			while (_dailyCountDownTimer <= 0f)
			{
				_dailyCountDownTimer += 1f;
				_dailyCountSeconds--;
			}
			if (_dailyCountSeconds <= 0)
			{
				MissionManager.Instance.checkRefreash();
				_dailyCountSeconds = MissionManager.Instance.getDailyMissionTime();
			}
			convertToTimerString(_dailyCountSeconds);
		}
		if (_selectTrans != null)
		{
			Vector3 localPosition = new Vector3(_selectTrans.localPosition.x, _selectTrans.localPosition.y, _selectTrans.localPosition.z);
			if (localPosition.x <= _stopTrans.localPosition.x)
			{
				localPosition.x = _stopTrans.localPosition.x;
				_selectTrans.localPosition = localPosition;
				_selectTrans = null;
			}
			else
			{
				localPosition.x += _speed * Time.deltaTime;
				_selectTrans.localPosition = localPosition;
			}
		}
		UpdatePVPTourStatsIcon();
		if ((bool)androidGiftingGO)
		{
			if (Gifting.Supported)
			{
				if (!androidGiftingGO.activeSelf)
				{
					androidGiftingGO.SetActive(true);
				}
			}
			else if (androidGiftingGO.activeSelf)
			{
				androidGiftingGO.SetActive(false);
			}
		}
		if ((bool)androidSessionMGO)
		{
			if (SessionMFacade.Supported)
			{
				if (!androidSessionMGO.activeSelf)
				{
					androidSessionMGO.SetActive(true);
				}
			}
			else if (androidSessionMGO.activeSelf)
			{
				androidSessionMGO.SetActive(false);
			}
		}
		if ((bool)_sessionMBL && (bool)_sessionMBL._right && (bool)_sessionMBL._right.gameObject && !_sessionMBL._right.gameObject.activeSelf)
		{
			if (_sessionMBL._right == _gSignInBL)
			{
				_sessionMBL._right = _gSignOutBL;
			}
			else
			{
				_sessionMBL._right = _gSignInBL;
			}
		}
		else if ((bool)_sessionMBL && !_sessionMBL._right)
		{
			if (_gSignInBL.gameObject.activeSelf)
			{
				_sessionMBL._right = _gSignInBL;
			}
			else if (_gSignOutBL.gameObject.activeSelf)
			{
				_sessionMBL._right = _gSignOutBL;
			}
		}
		if ((bool)_questBL && (bool)_questBL._left && (bool)_questBL._left.gameObject && !_questBL._left.gameObject.activeSelf)
		{
			if (_questBL._left == _gSignInBL)
			{
				_questBL._left = _gSignOutBL;
			}
			else
			{
				_questBL._left = _gSignInBL;
			}
		}
		else if ((bool)_questBL && _questBL._left != _gSignInBL && _questBL._left != _gSignOutBL)
		{
			if (_gSignInBL.gameObject.activeSelf)
			{
				_questBL._left = _gSignInBL;
			}
			else if (_gSignOutBL.gameObject.activeSelf)
			{
				_questBL._left = _gSignOutBL;
			}
		}
		if ((bool)_gPanelHandControl && (bool)_gSignInBL && (bool)_gSignOutBL)
		{
			if ((bool)_gSignInBL.gameObject && _gSignInBL.gameObject.activeSelf && (_gPanelHandControl._parentBtn == _gSignOutBL || _gPanelHandControl._parentBtn == null))
			{
				_gPanelHandControl._parentBtn = _gSignInBL;
			}
			else if ((bool)_gSignOutBL.gameObject && _gSignOutBL.gameObject.activeSelf && (_gPanelHandControl._parentBtn == _gSignInBL || _gPanelHandControl._parentBtn == null))
			{
				_gPanelHandControl._parentBtn = _gSignOutBL;
			}
		}
		UpdatePromotionIAPState();
	}

	public void UpdatePVPTourStatsIcon()
	{
		if (PvPManager.Instance.IsRankClose)
		{
			_pvpTourEndIcon.Hide(false);
			_dailyMissionFlash.Hide(true);
		}
		else
		{
			_pvpTourEndIcon.Hide(true);
			_dailyMissionFlash.Hide(false);
		}
	}

	private string convertToTimerString(int seconds)
	{
		int num = seconds / 3600;
		seconds = seconds % 3600 / 60;
		_countDownStr = string.Format("{0:D2}:{1:D2}", num, seconds);
		return _countDownStr;
	}

	public int getCountDownSecond()
	{
		return _dailyCountSeconds;
	}

	public string getCountDownStr()
	{
		return _countDownStr;
	}

	public void OnClick_Multiplayer()
	{
		HomeUIController.Instance.GoToLobby();
	}

	private void OnClick_Multiplayer_Android()
	{
		if (GameManager.Instance.AttemptSignIn() && PlayGameServices.IsSignedIn)
		{
			HomeUIController.Instance.GoToLobby();
		}
	}

	public void hideMultiPanel(bool isHide)
	{
		if (!PvPManager.Instance.IsRankClose)
		{
			_pvpTourAcitveEffect.GetComponent<Renderer>().enabled = !isHide;
		}
		else
		{
			_pvpTourAcitveEffect.GetComponent<Renderer>().enabled = false;
		}
		_pvpLvlMinNotReached.Hide(isHide);
		_multiBtnLobby.Hide(isHide);
		_multiplayerBtn.SetToggleState(isHide ? 1 : 0);
		_multiBtnGameCenter.Hide(isHide);
	}

	public void hideSinglePanel(bool isHide)
	{
		_singleLobby.Hide(isHide);
		_singlePlayerBtn.Hide(isHide);
		_storyBtn.SetToggleState(isHide ? 1 : 0);
	}

	public void hideMissionPanel(bool isHide)
	{
		if (_rewanBtn.IsHidden() != isHide)
		{
			_rewanBtn.Hide(isHide);
			_missionBtn.Hide(isHide);
			_questBtn.SetToggleState(isHide ? 1 : 0);
			_missionTrans.Translate(0f, 0f, (!isHide) ? 500 : (-500));
		}
	}

	private void startShowPanel(Transform trans)
	{
		Vector3 localPosition = new Vector3(_oldX, trans.localPosition.y, trans.localPosition.z);
		trans.localPosition = localPosition;
		_selectTrans = trans;
	}

	public void OnClick_PVP()
	{
		bool flag = !_multiBtnLobby.IsHidden();
		_multiplayerBtn.SetState(flag ? 1 : 0);
		hideMultiPanel(flag);
		if (!flag)
		{
			if (GameManager.Instance.PlayerProfile.CurrentLevel < GameManager.Instance.LateGameConst.pvpLvlMin)
			{
				_pvpLvlMinNotReached.Text = string.Format(LanguageTextManager.GetString("IDS_DUNGEON_UNLOCK"), GameManager.Instance.LateGameConst.pvpLvlMin);
				_pvpLvlMinNotReached.Hide(false);
				_multiBtnLobby.controlIsEnabled = false;
				_multiBtnGameCenter.controlIsEnabled = false;
				_pvpTourAcitveEffect.GetComponent<Renderer>().enabled = false;
			}
			else
			{
				_pvpLvlMinNotReached.Hide(true);
				_multiBtnLobby.controlIsEnabled = true;
				_multiBtnGameCenter.controlIsEnabled = true;
			}
			startShowPanel(_multiTrans);
		}
		hideSinglePanel(true);
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
	}

	public void gotoPvPLobby()
	{
		if (GameManager.Instance.AttemptSignIn())
		{
			PluginManager.Instance.trackPressPvP(false);
			if (PlayerPrefs.HasKey("isPvPServerOnLine") && PlayerPrefs.GetInt("isPvPServerOnLine") != 1)
			{
				PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_SERVER_DOWN"));
			}
			else if (!GameManager.Instance.PlayerProfile.IsValid)
			{
				PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_JB_ANDROID"));
			}
			else
			{
				PvPManager.Instance.enterPvPLobby();
			}
		}
	}

	public void gotoPvPGameCenter()
	{
		if (GameManager.Instance.AttemptSignIn())
		{
			PluginManager.Instance.trackPressPvP(true);
			PvPManager.Instance.EnterPracticeLobby(true);
		}
	}

	public void OnClick_Story()
	{
		bool flag = !_singleLobby.IsHidden();
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_storyBtn.SetState(flag ? 1 : 0);
		hideSinglePanel(flag);
		if (!flag)
		{
			startShowPanel(_singleTrans);
		}
		hideMultiPanel(true);
		NetworkManager.Instance.IsPVPEnabled = false;
	}

	public void GoToPromotionIAP()
	{
		HomeUIController.Instance.GoToPromotionIAP();
	}

	private void UpdatePromotionIAPState()
	{
		if (IsPromotionIAPAcitve)
		{
			if (_promotionIAPBtn.IsHidden())
			{
				_promotionIAPBtn.gameObject.SetActive(true);
				_promotionIAPBtn.Hide(false);
			}
		}
		else if (!_promotionIAPBtn.IsHidden())
		{
			_promotionIAPBtn.Hide(true);
			_promotionIAPBtn.gameObject.SetActive(false);
		}
	}

	private GameObject GetButtonGO(string prefabName)
	{
		return Object.Instantiate(Resources.Load(prefabName)) as GameObject;
	}

	private void ToggleButtonVisibility(UIButton button, bool visible)
	{
		button.Hide(!visible);
		button.gameObject.SetActive(visible);
	}

	private void googlePlus_SignOut()
	{
		Debug.Log("googlePlus_SignOut");
		PlayGameServices.SignOut();
		ToggleButtonVisibility(googlePlusSigInBtn, true);
		ToggleButtonVisibility(googlePlusSignOutBtn, false);
		GameObject gameObject = googlePlusSigInBtn.gameObject.transform.Find("label").gameObject;
		if (gameObject != null)
		{
			SpriteText component = gameObject.GetComponent<SpriteText>();
			component.Text = "[" + LanguageTextManager.GetString("IDS_SIGN_IN") + "]";
			component.transform.position = new Vector3(googlePlusSigInBtn.transform.position.x + component.GetWidth(component.Text) / 2f + googlePlusSigInBtn.width / 2f, gameObject.transform.position.y, gameObject.transform.position.z);
		}
	}

	private void googlePlus_SignIn()
	{
		Debug.Log("googlePlus_SignIn");
		if (PlayGameServices.IsSignedIn)
		{
			googlePlus_SignOut();
			realSignInBtn.Text = LanguageTextManager.GetString("IDS_SIGN_IN");
		}
		else if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "ClosePopup";
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_ICLOUD_REQUIRE_INTERNET_ANDROID"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
		}
		else
		{
			PlayGameServices.SignIn();
			googlePlusSigInBtn.enabled = false;
		}
	}

	public void ClosePopup()
	{
		HomeUIController.Instance.isShowingAnyPopUp = false;
		PopupManager.Instance.Close();
	}

	private void ShowGPlusPanel()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			Debug.Log("Not Connected to Internet");
			string midMessage = LanguageTextManager.GetString("IDS_ICLOUD_REQUIRE_INTERNET");
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig._method = "ClosePopup";
			buttonConfig.script = this;
			HomeUIController.Instance.isShowingAnyPopUp = true;
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, null, buttonConfig, null, null);
		}
		else
		{
			Debug.Log("ShowGPlusPanel ");
			gPlusPanelShowing = !gPlusPanelShowing;
			gPlusPanel.SetActive(gPlusPanelShowing);
		}
		if (gPlusPanelShowing)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = _gPanelHandControl;
		}
	}

	private void ShowLeaderboards()
	{
		Debug.Log("ShowLeaderboards");
		GameManager.Instance.AttemptNetworkAction(PlayGameServices.ShowLeaderboards);
	}

	private void ShowAchievements()
	{
		Debug.Log("ShowAchievements");
		GameManager.Instance.AttemptNetworkAction(PlayGameServices.ShowAchievements);
	}

	public void onGPlusSignInSuccess()
	{
		ToggleButtonVisibility(googlePlusSigInBtn, false);
		ToggleButtonVisibility(googlePlusSignOutBtn, true);
		googlePlusSigInBtn.enabled = true;
		realSignInBtn.Text = LanguageTextManager.GetString("IDS_SIGN_OUT");
		GameObject gameObject = googlePlusSignOutBtn.gameObject.transform.Find("label").gameObject;
		if (gameObject != null)
		{
			SpriteText component = gameObject.GetComponent<SpriteText>();
			if (!string.IsNullOrEmpty(PlayGameServices.GetDisplayName()))
			{
				component.Text = "[" + PlayGameServices.GetDisplayName() + "]";
			}
			else
			{
				component.Text = LanguageTextManager.GetString("IDS_DISPLAY_NAME");
			}
			component.transform.position = new Vector3(googlePlusSigInBtn.transform.position.x + component.GetWidth(component.Text) / 2f + googlePlusSigInBtn.width / 2f + 10f, gameObject.transform.position.y, gameObject.transform.position.z);
		}
	}

	public void onGPlusSignInFailed()
	{
		googlePlusSigInBtn.enabled = true;
	}
}
