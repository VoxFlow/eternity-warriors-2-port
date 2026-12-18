using System.Collections;
using Glu.Plugins.ASocial;
using UnityEngine;

public class MultiSummaryController : MonoBehaviour
{
	public UIPanel _panel;

	public UIPanel _titlePanel;

	public UIPanel _rankPanel;

	public UIPanel _rankPanel2;

	public UIPanel _bonusPanel;

	public UIPanel _bonusPanel2;

	public UIPanel _rankTextPanel;

	public UIPanel _rankTextPanel2;

	public UIPanel _namePanel;

	public UIPanel _namePanel2;

	public SpriteText _idText;

	public SpriteText _idText2;

	public SpriteText _nickName;

	public SpriteText _nickName2;

	public GameObject _gcAlias;

	public GameObject _gcAlias2;

	public float _titleSetpTime;

	public float _rankStepTime;

	public float _rankTextAniTime;

	public float _bonusAppearTime;

	public float _bonusOpenAniTime;

	public float _moneyAniTime;

	public SpriteText _rankText;

	public SpriteText _rankText2;

	public PackedSprite _boxAni;

	public PackedSprite _boxAni2;

	public PackedSprite _dragonPointBoxAni;

	public PackedSprite _dragonPointBoxAni2;

	public float _rankAniTime;

	public SpriteText _moneyCount;

	public SpriteText _moneyCount2;

	public PackedSprite _arenaBonus;

	public PackedSprite _arenaBonus2;

	public PackedSprite _bonusHcIcon;

	public PackedSprite _bonusScIcon;

	public PackedSprite _bonusHcIcon2;

	public PackedSprite _bonusScIcon2;

	public SpriteText _titleText;

	public SpriteText _rankTitle;

	public SpriteText _rankTitle2;

	public ParticleSystem _boxFlash;

	public ParticleSystem _boxFlash2;

	private int _bonusMoneyCount;

	private int _bonusMoneyCount2;

	private string _rank = string.Empty;

	private string _rank2 = string.Empty;

	private int _totalScore;

	public UIButton _leftButton;

	public UIButton _middleButton;

	public HandControl _handControl;

	public SpriteText _tipsText;

	public PackedSprite _waitingIcon;

	private bool _allStageCleared;

	private bool _isShowing;

	private static MultiSummaryController _instance;

	public bool IsShowing
	{
		get
		{
			return _isShowing;
		}
	}

	public static MultiSummaryController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_titleText.Text = LanguageTextManager.GetString("IDS_SUMMARY_TITLE");
		_rankTitle.Text = LanguageTextManager.GetString("IDS_RANK");
		_rankTitle2.Text = LanguageTextManager.GetString("IDS_RANK");
		_tipsText.Text = string.Empty;
		_leftButton.Text = string.Empty;
		_leftButton.scriptWithMethodToInvoke = this;
		_leftButton.methodToInvoke = "GotoLobby";
		_middleButton.Text = LanguageTextManager.GetString("IDS_BUTTON_NEXT_LEVEL");
		_middleButton.scriptWithMethodToInvoke = CombatController.Instance;
		_middleButton.methodToInvoke = "GoToNext";
	}

	private void Update()
	{
		EW2U4Xf.Rotate(_waitingIcon.transform, Vector3.back, Glu.EngineCompat.EW2FrameRate.Step(5f)); // CD-033: 5 deg per shipped frame
	}

	public void GotoInventory()
	{
		Hide();
		CombatController.Instance.BackInventory();
	}

	public void GotoSkill()
	{
		Hide();
		CombatController.Instance.GoToSkill();
	}

	public void GotoLobby()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetType().FullName, "OnRPCRemoteQuit");
				packet.SendPacket(false);
			}
			DoToLobby();
		}
		else
		{
			if (NetworkManager.Instance.IsMultiplayerEnabled)
			{
				CombatController.Instance.PhotonView.RPC("OnRPCRemoteQuit", PhotonTargets.Others);
			}
			DoToLobby();
		}
	}

	public void DoToLobby()
	{
		Hide();
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			CombatController.Instance.BackToGCLobby();
		}
		else
		{
			CombatController.Instance.BackToStore();
		}
	}

	public void ShowVictory()
	{
		CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.SUMMCOOP;
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
		_panel.AddTempTransitionDelegate(AfterBringIn);
		SetupVictory();
		_isShowing = true;
		_panel.BringIn();
	}

	public void Hide()
	{
		IGMPadCtrlManager.Instance.CurPadCtrl = null;
		_isShowing = false;
		StopAllCoroutines();
		_panel.Dismiss();
	}

	public void SetupVictory()
	{
		SetButtonState(false);
		_titlePanel.Dismiss();
		_rankPanel.Dismiss();
		_bonusPanel.Dismiss();
		_rankTextPanel.Dismiss();
		_rankPanel2.Dismiss();
		_bonusPanel2.Dismiss();
		_rankTextPanel2.Dismiss();
		_namePanel.Dismiss();
		_namePanel2.Dismiss();
		_moneyCount.Text = string.Empty;
		_moneyCount2.Text = string.Empty;
		_bonusScIcon.Hide(true);
		_bonusHcIcon.Hide(true);
		_arenaBonus.Hide(true);
		_bonusScIcon2.Hide(true);
		_bonusHcIcon2.Hide(true);
		_arenaBonus2.Hide(true);
		bool flag = CombatController.Instance.IsDragonLevel();
		bool flag2 = CombatController.Instance.IsArenaLevel() && GameManager.Instance.CanSelfGetArenaReward;
		bool flag3 = CombatController.Instance.IsArenaLevel() && GameManager.Instance.CanOtherGetArenaReward;
		if (!flag)
		{
			if (flag2)
			{
				_boxAni.Hide(true);
				_arenaBonus.Hide(false);
			}
			else
			{
				_boxAni.Hide(false);
			}
			_dragonPointBoxAni.Hide(true);
			_dragonPointBoxAni2.Hide(true);
			if (flag3)
			{
				_boxAni2.Hide(true);
				_arenaBonus2.Hide(false);
			}
			else
			{
				_boxAni2.Hide(false);
			}
		}
		else
		{
			_dragonPointBoxAni.Hide(false);
			_boxAni.Hide(true);
			_dragonPointBoxAni2.Hide(false);
			_boxAni2.Hide(true);
		}
		_rankText.Text = string.Empty;
		_rankText2.Text = string.Empty;
		_idText.Text = string.Empty;
		_idText2.Text = string.Empty;
		_nickName.Text = string.Empty;
		_nickName2.Text = string.Empty;
		ResetGCName();
		_boxAni.StopAnim();
		_boxAni2.StopAnim();
		_dragonPointBoxAni.StopAnim();
		_dragonPointBoxAni2.StopAnim();
		int timeScore = 0;
		int combatScore = 0;
		int lvlScore = 0;
		int comboScore = 0;
		int lvlPassTime = 0;
		GameManager.Instance.CountFinalScore(out timeScore, out combatScore, out lvlScore, out comboScore, out _totalScore, out _rank, out lvlPassTime);
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			if (NetworkManager.Instance._isGCHost)
			{
				GameManager.Instance.PlayerProfile.ChangeLevelRank(GameManager.Instance.SelectedStageId, _rank);
			}
		}
		else
		{
			GameManager.Instance.PlayerProfile.ChangeLevelRank(GameManager.Instance.SelectedStageId, _rank);
		}
		GetOtherPlayerInfo();
		string nextLevel = GameManager.Instance.LevelManager.GetNextLevel(GameManager.Instance.SelectedStageId);
		_allStageCleared = GameManager.Instance.SelectedStageId.Equals(nextLevel);
	}

	public void AfterBringIn(UIPanelBase panel, EZTransition transition)
	{
		StartCoroutine(StartSummaryAni());
	}

	private void GetOtherPlayerInfo()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		foreach (GameObject gameObject in array)
		{
			PlayerWarrior component = gameObject.GetComponent<PlayerWarrior>();
			if (!component.IsMine)
			{
				_rank2 = component.Rank;
				_rankText2.Text = _rank2;
				_bonusMoneyCount2 = GetBonus(_rank2);
				_moneyCount2.Text = LanguageTextManager.GetString("IDS_BONUS") + _bonusMoneyCount2;
				if (_gcAlias2 != null)
				{
					_gcAlias2.GetComponent<Renderer>().enabled = false;
				}
				_nickName2.Text = NetworkManager.Instance.GetPlayerNameFull(component._NickName);
			}
		}
	}

	public void SetButtonState(bool show)
	{
		_leftButton.Hide(!show);
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsServer)
			{
				_middleButton.Hide(!show);
				_waitingIcon.Hide(true);
				_tipsText.Text = string.Empty;
			}
			else
			{
				_middleButton.Hide(true);
				_waitingIcon.Hide(!show);
				_tipsText.Text = LanguageTextManager.GetString("IDS_MULTI_WAIT_HOST");
			}
			if (_allStageCleared)
			{
				_middleButton.Hide(true);
				_waitingIcon.Hide(true);
				_tipsText.Text = LanguageTextManager.GetString("IDS_ALL_LEVEL_CLEARED");
			}
		}
		else
		{
			if (NetworkManager.Instance._isServer)
			{
				_middleButton.Hide(!show);
				_waitingIcon.Hide(true);
				_tipsText.Text = string.Empty;
			}
			else
			{
				_middleButton.Hide(true);
				_waitingIcon.Hide(!show);
				_tipsText.Text = LanguageTextManager.GetString("IDS_MULTI_WAIT_HOST");
			}
			if (_allStageCleared)
			{
				_middleButton.Hide(true);
				_waitingIcon.Hide(true);
				_tipsText.Text = LanguageTextManager.GetString("IDS_ALL_LEVEL_CLEARED");
			}
		}
	}

	private IEnumerator StartSummaryAni()
	{
		if ((bool)MultiplayerPacketManager.Instance)
		{
			MultiplayerPacketManager.Instance.Reset();
		}
		SoundManager.Instance.PlaySoundEffect("ui_summary_victory");
		yield return StartCoroutine(StartTitleAni());
		yield return StartCoroutine(StartNameAni());
		yield return StartCoroutine(StartRankAni());
		SoundManager.Instance.PlaySoundEffect("ui_summary_rank");
		yield return StartCoroutine(StartRankTextAni());
		yield return StartCoroutine(StartBonusAppearAni());
		SoundManager.Instance.PlaySoundEffect("ui_summary_bonus");
		yield return StartCoroutine(StartBonusOpenAni());
		CombatController.Instance.AlertAddItemToInventory();
		SetButtonState(true);
		_handControl.SetIcon();
		IntentionManager.Instance.isCombatFinish = true;
		IntentionManager.Instance.onExitCombat();
	}

	private IEnumerator StartNameAni()
	{
		if (CombatController.Instance.PlayerController._NID == 0)
		{
			_idText.Text = "1P";
			_idText2.Text = "2P";
		}
		else
		{
			_idText.Text = "2P";
			_idText2.Text = "1P";
		}
		if (_gcAlias != null)
		{
			_gcAlias.GetComponent<Renderer>().enabled = false;
		}
		_nickName.Text = NetworkManager.Instance.GetPlayerNameFull(CombatController.Instance.PlayerController._NickName);
		_namePanel.BringIn();
		_namePanel2.BringIn();
		yield return new EW2U4WaitForSeconds(_titleSetpTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartTitleAni()
	{
		_titlePanel.BringIn();
		yield return new EW2U4WaitForSeconds(_titleSetpTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartRankAni()
	{
		_rankPanel.BringIn();
		_rankPanel2.BringIn();
		yield return new EW2U4WaitForSeconds(_rankStepTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartRankTextAni()
	{
		_rankText.Text = _rank;
		_rankText2.Text = _rank2;
		_rankTextPanel.BringIn();
		_rankTextPanel2.BringIn();
		yield return new EW2U4WaitForSeconds(_rankTextAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartBonusAppearAni()
	{
		_bonusPanel.BringIn();
		_bonusPanel2.BringIn();
		yield return new EW2U4WaitForSeconds(_bonusAppearTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator StartBonusOpenAni()
	{
		bool isDragon = CombatController.Instance.IsDragonLevel();
		int index = BossRushManager.Instance.getIndex(GameManager.Instance.SelectedStageId);
		bool isArena = CombatController.Instance.IsArenaLevel() && GameManager.Instance.CanSelfGetArenaReward;
		bool isArena2 = CombatController.Instance.IsArenaLevel() && GameManager.Instance.CanOtherGetArenaReward;
		if (!isDragon)
		{
			_dragonPointBoxAni.Hide(true);
			if (isArena)
			{
				_boxAni.Hide(true);
				_arenaBonus.Hide(false);
			}
			else
			{
				_boxAni.Hide(false);
				_boxAni.PlayAnim(0);
				_arenaBonus.Hide(true);
			}
			_dragonPointBoxAni2.Hide(true);
			if (isArena2)
			{
				_boxAni2.Hide(true);
				_arenaBonus2.Hide(false);
			}
			else
			{
				_boxAni2.Hide(false);
				_boxAni2.PlayAnim(0);
				_arenaBonus2.Hide(true);
			}
		}
		else
		{
			_dragonPointBoxAni.Hide(false);
			_boxAni.Hide(true);
			_dragonPointBoxAni.PlayAnim(0);
			_dragonPointBoxAni2.Hide(false);
			_boxAni2.Hide(true);
			_dragonPointBoxAni2.PlayAnim(0);
		}
		Glu.EngineCompat.EW2U4Shuriken.Play(_boxFlash); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		Glu.EngineCompat.EW2U4Shuriken.Play(_boxFlash2); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		yield return new EW2U4WaitForSeconds(_bonusOpenAniTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_bonusMoneyCount = GetBonus(_rank);
		_bonusMoneyCount2 = GetBonus(_rank2);
		if (!isDragon)
		{
			bool isHc = false;
			if (isArena)
			{
				_bonusMoneyCount = BossRushManager.Instance.getReward(out isHc, index);
				PromotionData pd = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
				if (GameManager.Instance.IsArenaPromotion)
				{
					_bonusMoneyCount = pd.scaleInt(_bonusMoneyCount);
				}
				if (GameManager.Instance.IsHardMode)
				{
					_bonusMoneyCount = (int)((float)_bonusMoneyCount * ((!isHc) ? GameManager.Instance.LateGameConst.HARD_MODE_BOSS_RUSH_SC_TIMES : GameManager.Instance.LateGameConst.HARD_MODE_HC_TIMES));
				}
				_moneyCount.Text = _bonusMoneyCount.ToString();
				_bonusScIcon.Hide(isHc);
				_bonusHcIcon.Hide(!isHc);
				if (isHc)
				{
					PopupManager.Instance.ShowHcScPopup(_bonusMoneyCount, 0, _boxAni.transform.position);
					GWalletHelper.AddCurrency(_bonusMoneyCount, "CREDIT_IN_GAME_AWARD", "Boss Rush Bonus");
					PluginManager.Instance.trackGainHc("HC_GAME", _bonusMoneyCount);
				}
				else
				{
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
				GameManager.Instance.PlayerProfile.AddSoftCurrency(_bonusMoneyCount, false);
			}
			if (isArena2)
			{
				_bonusMoneyCount2 = BossRushManager.Instance.getReward(out isHc, index);
				PromotionData pd2 = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
				if (GameManager.Instance.IsArenaPromotion)
				{
					_bonusMoneyCount2 = pd2.scaleInt(_bonusMoneyCount2);
				}
				if (GameManager.Instance.IsHardMode)
				{
					_bonusMoneyCount2 = (int)((float)_bonusMoneyCount2 * ((!isHc) ? GameManager.Instance.LateGameConst.HARD_MODE_BOSS_RUSH_SC_TIMES : GameManager.Instance.LateGameConst.HARD_MODE_HC_TIMES));
				}
				_moneyCount2.Text = _bonusMoneyCount2.ToString();
				_bonusScIcon2.Hide(isHc);
				_bonusHcIcon2.Hide(!isHc);
			}
			else
			{
				if (GameManager.Instance.IsHardMode)
				{
					_bonusMoneyCount2 = (int)((float)_bonusMoneyCount2 * GameManager.Instance.LateGameConst.HARD_MODE_REWARD_TIMES);
				}
				_moneyCount2.Text = LanguageTextManager.GetString("IDS_BONUS") + _bonusMoneyCount2;
			}
		}
		else
		{
			string levelId = GameManager.Instance.SelectedStageId;
			int dragonPointAwarded = GameManager.Instance.GetDragonPointAward(levelId, "A", true);
			int nId = CombatController.Instance.PlayerController._NID;
			float damagePercentSelf = CombatController.Instance.DamagePercentFromPlayer[nId];
			int dragonPointAwardedSelf = (int)((float)dragonPointAwarded * damagePercentSelf);
			int dragonPointAwardedOther = dragonPointAwarded - dragonPointAwardedSelf;
			if (GameManager.Instance.IsHardMode)
			{
				dragonPointAwardedSelf = (int)((float)dragonPointAwardedSelf * GameManager.Instance.LateGameConst.HARD_MODE_REWAN_TIMES);
				dragonPointAwardedOther = (int)((float)dragonPointAwardedOther * GameManager.Instance.LateGameConst.HARD_MODE_REWAN_TIMES);
			}
			_moneyCount.Text = LanguageTextManager.GetString("IDS_DRAGON_POINT_SUMMARY") + " " + dragonPointAwardedSelf;
			_moneyCount2.Text = LanguageTextManager.GetString("IDS_DRAGON_POINT_SUMMARY") + " " + dragonPointAwardedOther;
			GameManager.Instance.PlayerProfile.DragonPoint += dragonPointAwardedSelf;
			CombatController.Instance.ReportDragonPointLeaderboard();
		}
	}

	public int GetBonus(string rank)
	{
		int result = 0;
		switch (rank)
		{
		case "D":
			result = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_D;
			break;
		case "C":
			result = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_C;
			break;
		case "B":
			result = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_B;
			break;
		case "A":
			result = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_A;
			break;
		case "S":
			result = GameManager.Instance.LateGameConst.SUMMARY_AWARD_MONEY_RANK_S;
			break;
		}
		return result;
	}

	private void ResetGCName()
	{
		Texture texture = _gcAlias.GetComponent<Renderer>().sharedMaterial.GetTexture("_MainTex");
		if (texture != null)
		{
			Object.Destroy(texture);
			texture = null;
		}
		texture = _gcAlias2.GetComponent<Renderer>().sharedMaterial.GetTexture("_MainTex");
		if (texture != null)
		{
			Object.Destroy(texture);
			texture = null;
		}
	}
}
