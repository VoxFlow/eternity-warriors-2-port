using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PauseWindow : MonoBehaviour
{
	public SpriteText _title;

	public UIButton _button1;

	public SpriteText _button1Text;

	public UIButton _button2;

	public SpriteText _button2Text;

	public UIButton _button3;

	public SpriteText _button3Text;

	public UIButton _button4;

	public SpriteText _button4Text;

	private Vector3 _oldPos;

	private string soundOn = string.Empty;

	private string soundOff = string.Empty;

	private string musicOn = string.Empty;

	private string musicOff = string.Empty;

	public bool isShowingAnyPopUp;

	public SpriteText _buffTitle;

	public SpriteText _buffTip;

	public SpriteText _buffAttackTip;

	public SpriteText _buffAttackNumber;

	public SpriteText _buffAttackBuy;

	public SpriteText _buffAttackUsed;

	public UIButton _buffAttackButton;

	public SpriteText _buffDefendTip;

	public SpriteText _buffDefendNumber;

	public SpriteText _buffDefendBuy;

	public SpriteText _buffDefendUsed;

	public UIButton _buffDefendButton;

	private PromotionUI _promotionUIAtt;

	private PromotionUI _promotionUIDef;

	public SpriteBase _saleOffBgAtt;

	public SpriteBase _saleOffFlashAtt;

	public SpriteText _saleOffTextAtt;

	public SpriteBase _saleOffBgDef;

	public SpriteBase _saleOffFlashDef;

	public SpriteText _saleOffTextDef;

	public HandControl _handControl;

	private void Awake()
	{
		_promotionUIAtt = new PromotionUI(GameManager.Instance.LateGameConst.AttackBuffPrice, 0f, false, _buffAttackNumber);
		_promotionUIDef = new PromotionUI(GameManager.Instance.LateGameConst.DefendBuffPrice, 0f, false, _buffDefendNumber);
		_promotionUIAtt._addtionStr = "# ";
		_promotionUIDef._addtionStr = "# ";
		_promotionUIAtt._offText = _saleOffTextAtt;
		_promotionUIAtt.addFlag(_saleOffBgAtt);
		_promotionUIAtt.addFlag(_saleOffFlashAtt);
		_promotionUIDef._offText = _saleOffTextDef;
		_promotionUIDef.addFlag(_saleOffBgDef);
		_promotionUIDef.addFlag(_saleOffFlashDef);
	}

	private void Start()
	{
		_buffTitle.Text = LanguageTextManager.GetString("IDS_BUFF_TITLE");
		_buffTip.Text = LanguageTextManager.GetString("IDS_BUFF_TIP");
		_buffAttackTip.Text = string.Format(LanguageTextManager.GetString("IDS_BUFF_ATTACK_TIP"), GameManager.Instance.LateGameConst.AttackBuffEffect.ToString());
		_buffAttackBuy.Text = LanguageTextManager.GetString("IDS_BUFF_BUY");
		_buffAttackUsed.Text = LanguageTextManager.GetString("IDS_BUFF_USED");
		_buffDefendTip.Text = string.Format(LanguageTextManager.GetString("IDS_BUFF_DEFEND_TIP"), GameManager.Instance.LateGameConst.DefendBuffEffect.ToString());
		_buffDefendBuy.Text = LanguageTextManager.GetString("IDS_BUFF_BUY");
		_buffDefendUsed.Text = LanguageTextManager.GetString("IDS_BUFF_USED");
		_buffAttackUsed.Hide(true);
		_buffDefendUsed.Hide(true);
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			_buffAttackButton.controlIsEnabled = false;
			_buffDefendButton.controlIsEnabled = false;
		}
		_buffAttackButton.scriptWithMethodToInvoke = this;
		_buffAttackButton.methodToInvoke = "OnBuyAttackBuff";
		_buffDefendButton.scriptWithMethodToInvoke = this;
		_buffDefendButton.methodToInvoke = "OnBuyDefendBuff";
		_oldPos = base.transform.position;
		_button1.scriptWithMethodToInvoke = this;
		_button1.methodToInvoke = "OnResume";
		_button2.scriptWithMethodToInvoke = this;
		_button2.methodToInvoke = "ShowExitConfirm";
		_button3.scriptWithMethodToInvoke = this;
		_button3.methodToInvoke = "ChangeMusic";
		_button4.scriptWithMethodToInvoke = this;
		_button4.methodToInvoke = "ChangeSound";
		_title.Text = LanguageTextManager.GetString("IDS_PAUSE_TITLE");
		_button1Text.Text = LanguageTextManager.GetString("IDS_PAUSE_BUTTON_RESUME");
		_button2Text.Text = LanguageTextManager.GetString("IDS_PAUSE_BUTTON_MAIN_MENU");
		soundOn = LanguageTextManager.GetString("IDS_SOUND") + " " + LanguageTextManager.GetString("IDS_ON");
		soundOff = LanguageTextManager.GetString("IDS_SOUND") + " " + LanguageTextManager.GetString("IDS_OFF");
		musicOn = LanguageTextManager.GetString("IDS_MUSIC") + " " + LanguageTextManager.GetString("IDS_ON");
		musicOff = LanguageTextManager.GetString("IDS_MUSIC") + " " + LanguageTextManager.GetString("IDS_OFF");
		UpdateMusicAndSoundText();
		MoveOut();
	}

	private void updateInput()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && !CombatController.Instance.isShowingResurgeWindow)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && !CombatController.Instance.isShowingResurgeWindow)
#endif
		{
			if (isShowingAnyPopUp)
			{
				isShowingAnyPopUp = false;
				CombatController.Instance.Pause();
				PopupManager.Instance.Close();
			}
			else if (!IsShowing())
			{
				OnResume();
			}
		}
	}

	private void Update()
	{
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			updateInput();
		}
	}

	public void OnBuyAttackBuff()
	{
		int num = GameManager.Instance.LateGameConst.AttackBuffPrice;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
		if (promotionData.isInTime())
		{
			num = promotionData.scaleInt(num);
		}
		if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= num)
		{
			GWalletHelper.SubtractCurrency(num, "DEBIT_IN_APP_PURCHASE", "Buy Attack Buff");
			CombatController.Instance.UseHcInGame(num);
			_buffAttackButton.gameObject.SetActive(false);
			_buffAttackUsed.Hide(false);
			CombatController.Instance.PlayerController.AddPotionAttBuff();
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_IN_GAME, PluginManager.HcConsumeType2.damageBuff, num, GameManager.Instance.GetPlayerCount());
			PluginManager.Instance.trackInMissionAction("Damage_Used");
			CheckBuffButtons();
		}
		else
		{
			CombatController.Instance.GoIAPPopup();
		}
	}

	public void OnBuyDefendBuff()
	{
		int num = GameManager.Instance.LateGameConst.DefendBuffPrice;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
		if (promotionData.isInTime())
		{
			num = promotionData.scaleInt(num);
		}
		if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= num)
		{
			GWalletHelper.SubtractCurrency(num, "DEBIT_IN_APP_PURCHASE", "Buy Defend Buff");
			CombatController.Instance.UseHcInGame(num);
			_buffDefendButton.gameObject.SetActive(false);
			_buffDefendUsed.Hide(false);
			CombatController.Instance.PlayerController.AddPotionDefBuff();
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_IN_GAME, PluginManager.HcConsumeType2.defenceBuff, num, GameManager.Instance.GetPlayerCount());
			PluginManager.Instance.trackInMissionAction("Defense_Used");
			CheckBuffButtons();
		}
		else
		{
			CombatController.Instance.GoIAPPopup();
		}
	}

	private void UpdateMusicAndSoundText()
	{
		if (SoundManager.Instance.EnableBGM)
		{
			_button3Text.Text = musicOn;
		}
		else
		{
			_button3Text.Text = musicOff;
		}
		if (SoundManager.Instance.EnableSFX)
		{
			_button4Text.Text = soundOn;
		}
		else
		{
			_button4Text.Text = soundOff;
		}
	}

	public void ChangeMusic()
	{
		SoundManager.Instance.EnableBGM = !SoundManager.Instance.EnableBGM;
		UpdateMusicAndSoundText();
		if (SoundManager.Instance.EnableBGM)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		}
	}

	public void ChangeSound()
	{
		SoundManager.Instance.EnableSFX = !SoundManager.Instance.EnableSFX;
		UpdateMusicAndSoundText();
		if (SoundManager.Instance.EnableSFX)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		}
	}

	public void ShowExitConfirm()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		PopupManager.Instance.Close();
		isShowingAnyPopUp = true;
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "OnMainMenu";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "OnSelectNo";
		string empty = string.Empty;
		empty = ((!NetworkManager.Instance.IsPVPEnabled) ? LanguageTextManager.GetString("IDS_POPUP_MAINMENUPVE") : (PvPManager.Instance.IsPractice ? LanguageTextManager.GetString("IDS_PVP_PRACTICE_QUIT_POPUP") : LanguageTextManager.GetString("IDS_POPUP_MAINMENUPVP")));
		PopupManager.Instance.ShowPopup(string.Empty, empty, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void OnSelectNo()
	{
		isShowingAnyPopUp = false;
		PopupManager.Instance.Close();
	}

	public void OnMainMenu()
	{
		SoundManager.Instance.StopBGM(0.1f);
		CombatController.Instance.Resume();
		CombatController.Instance.CheckSendWaveEvent("menu");
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			FlurryManager.Instance.SendEvent_MultiplayerEnd(GameManager.Instance.SelectedStageId, "pause");
			if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					PvPManager.Instance.IsPlayerQuitPvP = true;
				}
				CombatController.Instance.BackToGCLobby();
				return;
			}
		}
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			PvPManager.Instance.IsPlayerQuitPvP = true;
			NetworkManager.Instance.IsShowDisconnectMsg = false;
			if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				CombatController.Instance.BackToGCLobby();
			}
			else if (PvPManager.Instance.IsPractice)
			{
				CombatController.Instance.BackToPracticeLobby();
			}
			else
			{
				CombatController.Instance.BackToPvpLobby();
			}
		}
		else
		{
			CombatController.Instance.BackHome();
		}
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			PluginManager.Instance.trackQuitMission();
		}
	}

	public void OnResume()
	{
		CombatController.Instance.Resume();
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		IGMPadCtrlManager.Instance.CurPadCtrl = null;
	}

	public void Show()
	{
		MoveIn();
		CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.PAUSE;
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			CheckBuffButtons();
		}
		PvPManager.Instance.IsPlayerQuitPvP = false;
	}

	public bool IsShowing()
	{
		if (base.transform.position.z > 0f)
		{
			return true;
		}
		return false;
	}

	public void MoveOut()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
		promotionData.removeUI(_promotionUIAtt);
		promotionData.removeUI(_promotionUIDef);
		base.transform.position = new Vector3(0f, 0f, -_oldPos.z);
	}

	public void MoveIn()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
		promotionData.addUI(_promotionUIAtt);
		promotionData.addUI(_promotionUIDef);
		base.transform.position = _oldPos;
	}

	private void onDestroy()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
		promotionData.removeUI(_promotionUIAtt);
		promotionData.removeUI(_promotionUIDef);
	}

	private void CheckBuffButtons()
	{
		if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			int num = GameManager.Instance.LateGameConst.DefendBuffPrice;
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
			if (promotionData.isInTime())
			{
				num = promotionData.scaleInt(num);
			}
			_buffDefendButton.controlIsEnabled = GameManager.Instance.PlayerProfile.CurrentHardCurrency >= num;
			num = GameManager.Instance.LateGameConst.AttackBuffPrice;
			promotionData = PromotionManager.Instance.getPromotionData("Buff_potions_discount");
			if (promotionData.isInTime())
			{
				num = promotionData.scaleInt(num);
			}
			_buffAttackButton.controlIsEnabled = GameManager.Instance.PlayerProfile.CurrentHardCurrency >= num;
		}
	}
}
