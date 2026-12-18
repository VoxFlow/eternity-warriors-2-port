using System.Collections;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class SummaryUIController : MonoBehaviour
{
	public bool isShowingNewTitleUnlocked;

	public UIPanel _panel;

	public UIPanel _titlePanel;

	public UIPanel _rankPanel;

	public UIPanel _bonusPanel;

	public UIPanel _rankTextPanel;

	public float _titleSetpTime;

	public float _rankStepTime;

	public float _rankTextAniTime;

	public float _bonusAppearTime;

	public float _bonusOpenAniTime;

	public float _moneyAniTime;

	public float _lootTitleAniTime;

	public float _lootAppearAniTime;

	public SpriteText _rankText;

	public PackedSprite _boxAni;

	public PackedSprite _dragonPointAni;

	public PackedSprite _bonusHcIcon;

	public PackedSprite _bonusScIcon;

	public PackedSprite _arenaBonus;

	public UIButton _leftButton;

	public UIButton _middleButton;

	public UIButton _rightButton;

	public float _rankAniTime;

	public SpriteText _moneyCount;

	public SpriteText _titleText;

	public SpriteText _rankTitle;

	public PackedSprite _newItemAlertIcon;

	public PackedSprite _skillAlertIcon;

	public HandControl _handControl;

	public ParticleSystem _boxFlash;

	private int _bonusMoneyCount;

	private string _rank;

	private int _totalScore;

	private bool _hasNewItem;

	private bool _newTitle;

	private GameObject _arrowObj;

	private static SummaryUIController _instance;

	public bool NewTitle
	{
		set
		{
			_newTitle = value;
		}
	}

	public static SummaryUIController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void OnDestroy()
	{
		DestroyArrow();
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_rankTitle.Text = LanguageTextManager.GetString("IDS_RANK");
		_titleText.Text = LanguageTextManager.GetString("IDS_SUMMARY_TITLE");
	}

	private void updateInput()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && isShowingNewTitleUnlocked)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && isShowingNewTitleUnlocked)
#endif
		{
			DragonPopupController.Instance.Close();
		}
	}

	public void ShowArrow(Vector3 pos)
	{
		_arrowObj = Object.Instantiate(CombatController.Instance._buttonInput._blockArrow) as GameObject;
		_arrowObj.transform.position = pos + new Vector3(0f, 100f, -20f);
	}

	public void ShowArrowAP()
	{
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.ShowArrowAP();
		}
	}

	public void DestroyArrow()
	{
		if (_arrowObj != null)
		{
			Object.Destroy(_arrowObj);
		}
		_arrowObj = null;
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.DestroyArrow();
		}
	}

	private void Update()
	{
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			updateInput();
		}
	}

	public void ShowVictory(ButtonConfig leftButton, ButtonConfig middleButton, ButtonConfig rightButton, bool hasNewItem)
	{
		_hasNewItem = hasNewItem;
		_panel.AddTempTransitionDelegate(AfterBringIn);
		SetupVictory(leftButton, middleButton, rightButton);
		_panel.BringIn();
		CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.SUMMPVE;
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
		_handControl.SetIcon();
	}

	private void TurorialUICheckBegin()
	{
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			TutorialManager.Instance.IsTutorialUI = false;
			if (GameManager.Instance.PlayerProfile.UpgradeSkillTimes > 0)
			{
				TutorialManager.Instance.IsTutorialSkillFinish = true;
			}
			if (TutorialManager.Instance.IsTutorialSkillFinish)
			{
				TutorialManager.Instance.IsTutorialSkill = false;
			}
			else if (GameManager.Instance.SelectedStageId == "tower_01_level_01_normal")
			{
				TutorialManager.Instance.IsTutorialSkill = true;
				_leftButton.controlIsEnabled = false;
				_rightButton.controlIsEnabled = false;
				_newItemAlertIcon.Hide(true);
				_skillAlertIcon.Hide(false);
				_handControl.DefaultBtn = _middleButton.gameObject.GetComponent<ButtonLink>();
				_handControl.SetIcon();
				GWalletHelper.AddSoftCurrency(150, "CREDIT_SC", "Completed Eternity Warriors 2 Tutorial");
				GameManager.Instance.PlayerProfile.AddSoftCurrency(150);
				ShowArrow(_middleButton.transform.position);
				ShowArrowAP();
			}
		}
		else
		{
			TutorialManager.Instance.IsTutorialUI = true;
			_rightButton.controlIsEnabled = false;
			_middleButton.controlIsEnabled = false;
			_handControl.DefaultBtn = _leftButton.gameObject.GetComponent<ButtonLink>();
			_handControl.SetIcon();
			TutorialManager.Instance.EnterTutorialUI("show_summary_10");
			ShowArrow(_leftButton.transform.position);
			ShowArrowAP();
		}
	}

	public void Hide()
	{
		StopAllCoroutines();
		_panel.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = null;
	}

	public void SetupVictory(ButtonConfig leftButton, ButtonConfig middleButton, ButtonConfig rightButton)
	{
		_titlePanel.Dismiss();
		_rankPanel.Dismiss();
		_bonusPanel.Dismiss();
		_rankTextPanel.Dismiss();
		_moneyCount.Text = string.Empty;
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		bool flag = false;
		bool flag2 = false;
		if ("dungeon_04" == selectedTowerId || "dungeon_04_h" == selectedTowerId)
		{
			flag = true;
		}
		else if ("dungeon_05" == selectedTowerId || "dungeon_05_h" == selectedTowerId)
		{
			flag2 = true;
		}
		_arenaBonus.Hide(true);
		if (!flag)
		{
			_dragonPointAni.Hide(true);
			if (flag2)
			{
				_boxAni.Hide(true);
				_arenaBonus.Hide(false);
			}
			else
			{
				_boxAni.Hide(false);
			}
		}
		else
		{
			_dragonPointAni.Hide(false);
			_boxAni.Hide(true);
		}
		_bonusScIcon.Hide(true);
		_bonusHcIcon.Hide(true);
		_rankText.Text = string.Empty;
		_boxAni.StopAnim();
		_dragonPointAni.StopAnim();
		int timeScore = 0;
		int combatScore = 0;
		int lvlScore = 0;
		int comboScore = 0;
		int lvlPassTime = 0;
		GameManager.Instance.CountFinalScore(out timeScore, out combatScore, out lvlScore, out comboScore, out _totalScore, out _rank, out lvlPassTime);
		GameManager.Instance.PlayerProfile.ChangeLevelRank(GameManager.Instance.SelectedStageId, _rank);
		if (null != _leftButton)
		{
			if (leftButton != null)
			{
				_leftButton.controlIsEnabled = true;
				_leftButton.scriptWithMethodToInvoke = leftButton.script;
				_leftButton.methodToInvoke = leftButton._method;
				_leftButton.Text = leftButton._text;
				_leftButton.Hide(false);
			}
			else
			{
				_leftButton.controlIsEnabled = false;
				_leftButton.Hide(true);
			}
		}
		if (null != _middleButton && middleButton != null)
		{
			_middleButton.controlIsEnabled = true;
			_middleButton.scriptWithMethodToInvoke = middleButton.script;
			_middleButton.methodToInvoke = middleButton._method;
			_middleButton.Text = middleButton._text;
			_middleButton.Hide(false);
		}
		if (null != _rightButton)
		{
			if (rightButton != null)
			{
				_rightButton.controlIsEnabled = true;
				_rightButton.scriptWithMethodToInvoke = rightButton.script;
				_rightButton.methodToInvoke = rightButton._method;
				_rightButton.Text = rightButton._text;
				_rightButton.Hide(false);
			}
			else
			{
				_rightButton.controlIsEnabled = false;
				_rightButton.Hide(true);
			}
		}
		EnableButtons(false);
	}

	public void AfterBringIn(UIPanelBase panel, EZTransition transition)
	{
		StartCoroutine(StartSummaryAni());
	}

	private IEnumerator StartSummaryAni()
	{
		SoundManager.Instance.PlaySoundEffect("ui_summary_victory");
		yield return StartCoroutine(StartTitleAni());
		yield return StartCoroutine(StartRankAni());
		SoundManager.Instance.PlaySoundEffect("ui_summary_rank");
		yield return StartCoroutine(StartRankTextAni());
		yield return StartCoroutine(StartBonusAppearAni());
		SoundManager.Instance.PlaySoundEffect("ui_summary_bonus");
		yield return StartCoroutine(StartBonusOpenAni());
		yield return StartCoroutine(StartLootTitleAni());
		yield return StartCoroutine(StartLootAppearAni());
		EnableButtons(true);
		_handControl.SetIcon();
		TurorialUICheckBegin();
		if (_middleButton.controlIsEnabled && GameManager.Instance.IsShowNewSkillUpgradeTip())
		{
			_skillAlertIcon.Hide(false);
		}
		IntentionManager.Instance.isCombatFinish = true;
		IntentionManager.Instance.onExitCombat();
		if (!GameManager.Instance.PlayerProfile.Rate && GameManager.Instance.SelectedStageId == "tower_01_level_02_normal")
		{
			GameManager.Instance.PlayerProfile.Rate = true;
			GameManager.Instance.Save();
			ShowRateConfirm();
		}
		else if (_newTitle)
		{
			ShowNewTitleUnlocked();
		}
	}

	public void ShowNewTitleUnlocked()
	{
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig.script = this;
		buttonConfig._method = "GoToTitle";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE");
		buttonConfig2.script = this;
		buttonConfig2._method = "TitleCancel";
		DragonPopupController.Instance.Show(buttonConfig, buttonConfig2);
	}

	public void GoToTitle()
	{
		CombatController.Instance.ClearCrashHc();
		GameManager.Instance.Save();
		GameManager.Instance.GoToDratonTitle = true;
		GameManager.Instance.GotoState(GameManager.State.HOME);
	}

	public void TitleCancel()
	{
		DragonPopupController.Instance.Close();
	}

	public void ShowRateConfirm()
	{
		PopupManager.Instance.Close();
		if (!AJavaTools.Properties.IsBuildTStore())
		{
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "DoRate";
			ButtonConfig buttonConfig2 = new ButtonConfig();
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_LATER");
			buttonConfig2.script = this;
			buttonConfig2._method = "OnSelectNo";
			if ("google" == AJavaTools.Properties.GetBuildType())
			{
				PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_RATE_ETERNITY_WARRIOR_2_ANDROID"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
			}
			else
			{
				PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_RATE_ETERNITY_WARRIOR_2"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
			}
		}
	}

	public void DoRate()
	{
		PopupManager.Instance.Close();
		if (AJavaTools.Properties.GetBuildType() == "google")
		{
			GWalletHelper.AddCurrency(5, "CREDIT_IN_GAME_AWARD", " Incentivized Rate Me");
		}
		Application.OpenURL(LocalizationHelper.getRateGameURL);
	}

	public void OnSelectNo()
	{
		PopupManager.Instance.Close();
	}

	private IEnumerator StartTitleAni()
	{
		_titlePanel.BringIn();
		yield return new EW2U4WaitForSeconds(_titleSetpTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartRankAni()
	{
		_rankPanel.BringIn();
		yield return new EW2U4WaitForSeconds(_rankStepTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartRankTextAni()
	{
		_rankText.Text = _rank;
		_rankTextPanel.BringIn();
		yield return new EW2U4WaitForSeconds(_rankTextAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartBonusAppearAni()
	{
		_bonusPanel.BringIn();
		yield return new EW2U4WaitForSeconds(_bonusAppearTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartBonusOpenAni()
	{
		string towerId = GameManager.Instance.SelectedTowerId;
		bool isDragon = false;
		bool isArena = false;
		if ("dungeon_04" == towerId || "dungeon_04_h" == towerId)
		{
			isDragon = true;
		}
		else if ("dungeon_05" == towerId || "dungeon_05_h" == towerId)
		{
			isArena = true;
		}
		if (!isDragon)
		{
			_dragonPointAni.Hide(true);
			if (isArena)
			{
				_boxAni.Hide(true);
				_arenaBonus.Hide(false);
			}
			else
			{
				_boxAni.Hide(false);
				_boxAni.PlayAnim(0);
			}
		}
		else
		{
			_boxAni.Hide(true);
			_dragonPointAni.Hide(false);
			_dragonPointAni.PlayAnim(0);
		}
		Glu.EngineCompat.EW2U4Shuriken.Play(_boxFlash); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		yield return new EW2U4WaitForSeconds(_bonusOpenAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		switch (_rank)
		{
		case "D":
			_bonusMoneyCount = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_D;
			break;
		case "C":
			_bonusMoneyCount = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_C;
			break;
		case "B":
			_bonusMoneyCount = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_B;
			break;
		case "A":
			_bonusMoneyCount = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_A;
			break;
		case "S":
			_bonusMoneyCount = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_S;
			break;
		default:
			_bonusMoneyCount = 0;
			break;
		}
		_newTitle = false;
		if (!isDragon)
		{
			if (isArena)
			{
				bool isHc = false;
				int index = BossRushManager.Instance.getIndex(GameManager.Instance.SelectedStageId);
				_bonusMoneyCount = BossRushManager.Instance.getReward(out isHc, index);
				PromotionData pd = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
				if (GameManager.Instance.IsArenaPromotion)
				{
					_bonusMoneyCount = pd.scaleInt(_bonusMoneyCount);
				}
				if (isHc)
				{
					_bonusHcIcon.Hide(false);
					if (GameManager.Instance.IsHardMode)
					{
						_bonusMoneyCount = (int)((float)_bonusMoneyCount * GameManager.Instance.LateGameConst.HARD_MODE_HC_TIMES);
					}
					_moneyCount.Text = _bonusMoneyCount.ToString();
					PopupManager.Instance.ShowHcScPopup(_bonusMoneyCount, 0, _boxAni.transform.position);
					GWalletHelper.AddCurrency(_bonusMoneyCount, "CREDIT_IN_GAME_AWARD", "Boss Rush Bonus");
					PluginManager.Instance.trackGainHc("HC_GAME", _bonusMoneyCount);
				}
				else
				{
					_bonusScIcon.Hide(false);
					if (GameManager.Instance.IsHardMode)
					{
						_bonusMoneyCount = (int)((float)_bonusMoneyCount * GameManager.Instance.LateGameConst.HARD_MODE_BOSS_RUSH_SC_TIMES);
					}
					_moneyCount.Text = _bonusMoneyCount.ToString();
					PopupManager.Instance.ShowHcScPopup(0, _bonusMoneyCount, _boxAni.transform.position);
					GameManager.Instance.PlayerProfile.AddSoftCurrency(_bonusMoneyCount, false);
					PluginManager.Instance.trackGainSc("boss_rush", _bonusMoneyCount);
				}
			}
			else
			{
				if (GameManager.Instance.IsHardMode)
				{
					_bonusMoneyCount = (int)((float)_bonusMoneyCount * GameManager.Instance.LateGameConst.HARD_MODE_REWARD_TIMES);
				}
				_moneyCount.Text = LanguageTextManager.GetString("IDS_BONUS") + _bonusMoneyCount;
				PopupManager.Instance.ShowHcScPopup(0, _bonusMoneyCount, _boxAni.transform.position);
				GameManager.Instance.PlayerProfile.AddSoftCurrency(_bonusMoneyCount, false);
			}
		}
		else
		{
			string levelId = GameManager.Instance.SelectedStageId;
			int dragonPointAwarded = GameManager.Instance.GetDragonPointAward(levelId, _rank, false);
			if (GameManager.Instance.IsHardMode)
			{
				dragonPointAwarded = (int)((float)dragonPointAwarded * GameManager.Instance.LateGameConst.HARD_MODE_REWAN_TIMES);
			}
			_moneyCount.Text = LanguageTextManager.GetString("IDS_DRAGON_POINT_SUMMARY") + " " + dragonPointAwarded;
			if (GameManager.Instance.IsNewTitleUnlocked(dragonPointAwarded))
			{
				_newTitle = true;
			}
			GameManager.Instance.PlayerProfile.DragonPoint += dragonPointAwarded;
			CombatController.Instance.ReportDragonPointLeaderboard();
		}
	}

	private IEnumerator StartLootTitleAni()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (!PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				yield return new EW2U4WaitForSeconds(_lootTitleAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
			}
		}
		else if (!NetworkManager.Instance.IsMultiplayerEnabled)
		{
			yield return new EW2U4WaitForSeconds(_lootTitleAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private IEnumerator StartLootAppearAni()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (!PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				CombatController.Instance.ShowCombatBag();
				yield return new EW2U4WaitForSeconds(_lootAppearAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
				CombatController.Instance.AlertAddItemToInventory();
			}
		}
		else if (!NetworkManager.Instance.IsMultiplayerEnabled)
		{
			CombatController.Instance.ShowCombatBag();
			yield return new EW2U4WaitForSeconds(_lootAppearAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
			CombatController.Instance.AlertAddItemToInventory();
		}
	}

	private IEnumerator StartBoxAni()
	{
		_boxAni.PlayAnim(0);
		while (_boxAni.IsAnimating())
		{
			yield return null;
		}
		switch (_rank)
		{
		case "D":
			_bonusMoneyCount = 15;
			break;
		case "C":
			_bonusMoneyCount = 25;
			break;
		case "B":
			_bonusMoneyCount = 50;
			break;
		case "A":
			_bonusMoneyCount = 70;
			break;
		case "S":
			_bonusMoneyCount = 100;
			break;
		}
		_boxAni.Hide(true);
		_moneyCount.Text = _bonusMoneyCount.ToString();
		PopupManager.Instance.ShowHcScPopup(0, _bonusMoneyCount, _boxAni.transform.position);
		GameManager.Instance.PlayerProfile.AddSoftCurrency(_bonusMoneyCount);
		CombatController.Instance.AlertAddItemToInventory();
	}

	private void EnableButtons(bool enable)
	{
		_leftButton.Hide(!enable);
		_middleButton.Hide(!enable);
		_rightButton.Hide(!enable);
		_leftButton.controlIsEnabled = enable;
		_middleButton.controlIsEnabled = enable;
		_rightButton.controlIsEnabled = enable;
		if (null != _newItemAlertIcon)
		{
			if (enable)
			{
				_newItemAlertIcon.Hide(!_hasNewItem);
			}
			else
			{
				_newItemAlertIcon.Hide(true);
			}
		}
		_skillAlertIcon.Hide(true);
	}
}
