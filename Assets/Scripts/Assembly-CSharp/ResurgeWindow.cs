using UnityEngine;

public class ResurgeWindow : MonoBehaviour
{
	public GameObject _box;

	public GameObject _resurgePanel;

	public UIScrollList _scollList;

	public SpriteText _title;

	public SpriteText _context;

	public SpriteText _tipText;

	public SpriteText _button1Text;

	public SpriteText _button2Text;

	public SpriteText _hcValue;

	public SpriteText _hcFree;

	public UIButton _button1;

	public UIButton _button2;

	public UIButton _buttonChangeCamera;

	public SpriteText _buttonChangeCameraText;

	public HandControl _handControl;

	public ButtonLink _cameraBtnLink;

	public ButtonLink _reviveBtnLink;

	public ButtonLink _giveupBtnLink;

	private float _panelW;

	private Vector3 _oldPos;

	private bool _isOutOfScreen;

	private bool _isShowingGiveup;

	private bool _isTimeUp;

	public bool IsShowingGiveUp
	{
		get
		{
			return _isShowingGiveup;
		}
	}

	private void Start()
	{
		_oldPos = base.transform.position;
		_scollList.viewableArea.x = Screen.width;
		_scollList.SetupCameraAndSizes();
		_button1.scriptWithMethodToInvoke = this;
		_button1.methodToInvoke = "OnGiveUp";
		_button2.scriptWithMethodToInvoke = this;
		_buttonChangeCamera.scriptWithMethodToInvoke = this;
		_buttonChangeCamera.methodToInvoke = "OnChangeCamara";
		_buttonChangeCameraText.Text = LanguageTextManager.GetString("IDS_DIED_CAMERA");
		_button1Text.Text = LanguageTextManager.GetString("IDS_BUTTON_GIVE_UP");
		_hcFree.Text = LanguageTextManager.GetString("IDS_FREE");
		MoveOut();
	}

	private void setTimeUp()
	{
		_isTimeUp = true;
		_title.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_TIME_OVER");
		_button2Text.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_ADD_TIME");
		_button2.methodToInvoke = "OnAddTime";
		_tipText.Text = string.Empty;
		_button2.enabled = true;
		_button2.controlIsEnabled = true;
		_context.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_LOOT");
		_buttonChangeCamera.gameObject.SetActive(false);
		_buttonChangeCameraText.gameObject.SetActive(false);
	}

	private void setRevive()
	{
		_isTimeUp = false;
		_button2.methodToInvoke = "OnRevive";
		_context.Text = LanguageTextManager.GetString("IDS_INFO_LOSE_WARNING");
		_title.Text = LanguageTextManager.GetString("IDS_INFO_MC_DEAD");
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			_tipText.Text = LanguageTextManager.GetString("IDS_INFO_LOSE_WARNING_MULTI");
		}
		else
		{
			_tipText.Text = string.Empty;
		}
		_button2Text.Text = LanguageTextManager.GetString("IDS_BUTTON_REVIVE");
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				_buttonChangeCamera.gameObject.SetActive(true);
				_buttonChangeCameraText.gameObject.SetActive(true);
			}
			else
			{
				_buttonChangeCamera.gameObject.SetActive(false);
				_buttonChangeCameraText.gameObject.SetActive(false);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			_buttonChangeCamera.gameObject.SetActive(true);
			_buttonChangeCameraText.gameObject.SetActive(true);
			_giveupBtnLink._left = _cameraBtnLink;
			_reviveBtnLink._right = _cameraBtnLink;
			if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= GameManager.Instance.PlayerProfile.GetReviveHc())
			{
				_reviveBtnLink._button.controlIsEnabled = true;
			}
			else
			{
				_reviveBtnLink._button.controlIsEnabled = false;
			}
		}
		else
		{
			_buttonChangeCamera.gameObject.SetActive(false);
			_buttonChangeCameraText.gameObject.SetActive(false);
			_giveupBtnLink._left = _reviveBtnLink;
			_reviveBtnLink._right = _giveupBtnLink;
		}
	}

	public void OnChangeCamara()
	{
		CombatController.Instance.ChangeCameraFollow();
	}

	public void OnGiveUp()
	{
		_isShowingGiveup = false;
		TutorialManager.Instance.OnReviveButton(false);
		if (PopupManager.Instance != null)
		{
			ShowGiveUpPopup();
		}
		else
		{
			DoGiveUp();
		}
		BossRushTimerController.Instance.hide();
	}

	private void DoGiveUp()
	{
		PopupManager.Instance.Close();
		CombatController.Instance.GiveUp();
		IntentionManager.Instance.IsTimeUp = _isTimeUp;
		IntentionManager.Instance.onExitCombat();
	}

	private void OnRevive()
	{
		if (_isOutOfScreen)
		{
			return;
		}
		if (GameManager.Instance != null)
		{
			if (!GameManager.Instance.PlayerProfile.UseRreeHcToRevive)
			{
				GameManager.Instance.PlayerProfile.UseRreeHcToRevive = true;
				DoRevive();
				return;
			}
			int reviveHc = GameManager.Instance.PlayerProfile.GetReviveHc();
			if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= reviveHc)
			{
				GWalletHelper.SubtractCurrency(reviveHc, "DEBIT_IN_APP_PURCHASE", "Revive");
				CombatController.Instance.UseHcInGame(reviveHc);
				int playerCount = GameManager.Instance.GetPlayerCount();
				PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_IN_GAME, PluginManager.HcConsumeType2.revive, reviveHc, playerCount);
				PluginManager.Instance.trackInMissionAction("Revive_Used");
				DoRevive();
			}
			else
			{
				ShowNeedHc();
			}
		}
		else
		{
			DoRevive();
		}
	}

	private void OnAddTime()
	{
		if (!_isOutOfScreen)
		{
			int bossRushAddTimeCost = GameManager.Instance.LateGameConst.BossRushAddTimeCost;
			if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= bossRushAddTimeCost)
			{
				CombatController.Instance.addBossRushTime();
			}
			else
			{
				ShowNeedHc();
			}
		}
	}

	private void DoRevive()
	{
		CombatController.Instance.Revive();
	}

	public void ShowNeedHc()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "DoBuy";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "DoClosePopup";
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_POPUP_BU_HC_ANDROID"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	private void DoBuy()
	{
		PopupManager.Instance.Close();
		IAPManager.Instance.ShowIapPurchaseConfirmHc();
	}

	public void ShowGiveUpPopup()
	{
		CombatController.Instance.isShowingGiveUpPopUp = true;
		_isShowingGiveup = true;
		MoveOut();
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "DoGiveUp";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "DoClosePopup";
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_POPUP_EXIT"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	private void DoClosePopup()
	{
		_isShowingGiveup = false;
		PopupManager.Instance.Close();
		CombatController.Instance.isShowingGiveUpPopUp = false;
		MoveIn();
	}

	public void Show(bool isTimeUp)
	{
		if (isTimeUp)
		{
			setTimeUp();
			_hcValue.Text = "# x5";
			_hcFree.Hide(true);
			_hcValue.Hide(false);
		}
		else
		{
			setRevive();
			if (GameManager.Instance != null)
			{
				_hcValue.Text = "# x" + GameManager.Instance.PlayerProfile.GetReviveHc();
			}
			if (GameManager.Instance.PlayerProfile.UseRreeHcToRevive)
			{
				_hcFree.Hide(true);
				_hcValue.Hide(false);
			}
			else
			{
				_hcFree.Hide(false);
				_hcValue.Hide(true);
			}
		}
		MoveIn();
		_scollList.ClearList(true);
		float num = 0f;
		GameObject gameObject = Object.Instantiate(_resurgePanel) as GameObject;
		_panelW = gameObject.GetComponent<UIListItem>().width;
		GameObject gameObject2 = Object.Instantiate(_box) as GameObject;
		PackedSprite component = gameObject2.GetComponent<PackedSprite>();
		float width = component.width;
		float height = component.height;
		if (!CombatController.Instance.BoxIsOpen)
		{
			Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, gameObject.transform.Find("Icon")); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			num += _panelW;
			_scollList.AddItem(gameObject);
		}
		else
		{
			Object.Destroy(gameObject2);
			Object.Destroy(gameObject);
		}
		GameManager.Instance.PlayerProfile.TempInventory.SortByScore();
		if (GameManager.Instance != null)
		{
			foreach (ItemInventory item in GameManager.Instance.PlayerProfile.TempInventory.Inventory)
			{
				GameObject picPrefab = item.ItemData.PicPrefab;
				if (picPrefab != null)
				{
					GameObject gameObject3 = Object.Instantiate(_resurgePanel) as GameObject;
					num += _panelW;
					Transform parent = gameObject3.transform.Find("Icon");
					GameObject gameObject4 = Object.Instantiate(picPrefab) as GameObject;
					Glu.EngineCompat.EW2U4Parent.Set(gameObject4.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
					gameObject4.transform.localPosition = new Vector3(0f, 0f, -1f);
					gameObject4.transform.localRotation = Quaternion.identity;
					PackedSprite component2 = gameObject4.GetComponent<PackedSprite>();
					component2.SetSize(width, height);
					ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
					switch (itemType)
					{
					case ItemData.ItemType.Armor:
					{
						ArmorData armorData = (ArmorData)item.ItemData;
						GameObject gameObject8 = Object.Instantiate(CombatController.Instance._combatBag.GetBgColorPrefab(armorData._rareColor)) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject8.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject8.transform.localPosition = new Vector3(0f, 0f, 0f);
						gameObject8.transform.localRotation = Quaternion.identity;
						break;
					}
					case ItemData.ItemType.Weapon:
					{
						WeaponData weaponData = (WeaponData)item.ItemData;
						GameObject gameObject6 = Object.Instantiate(CombatController.Instance._combatBag.GetBgColorPrefab(weaponData._rareColor)) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject6.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject6.transform.localPosition = new Vector3(0f, 0f, 0f);
						gameObject6.transform.localRotation = Quaternion.identity;
						GameObject gameObject7 = Object.Instantiate(item.ItemData.MaskPrefab) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject7.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject7.transform.localPosition = new Vector3(0f, 0f, -2f);
						gameObject7.GetComponent<PackedSprite>().Color = item.ItemData._maskColor;
						gameObject7.GetComponent<PackedSprite>().SetSize(width, height);
						break;
					}
					default:
					{
						GameObject gameObject5 = Object.Instantiate(CombatController.Instance._combatBag.GetBgColorPrefab(1)) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject5.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject5.transform.localPosition = new Vector3(0f, 0f, 0f);
						gameObject5.transform.localRotation = Quaternion.identity;
						break;
					}
					}
					if (itemType != ItemData.ItemType.Weapon && itemType != ItemData.ItemType.Armor)
					{
						GameObject gameObject9 = Object.Instantiate(CombatController.Instance._combatBag._textNumber) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject9.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject9.transform.localPosition = new Vector3(35f, -35f, -3f);
						gameObject9.transform.localRotation = Quaternion.identity;
						SpriteText component3 = gameObject9.GetComponent<SpriteText>();
						component3.Text = "x" + item.Amount;
					}
					_scollList.AddItem(gameObject3);
				}
				else
				{
					Debug.LogError("PicPrefab is null");
				}
			}
		}
		float num2 = (float)Screen.width * 1f / (float)Screen.height * 640f;
		if (num < num2)
		{
			Vector3 localPosition = _scollList.transform.localPosition;
			localPosition.x = (num2 - num) / 2f;
			_scollList.transform.localPosition = localPosition;
		}
		else
		{
			Vector3 localPosition2 = _scollList.transform.localPosition;
			localPosition2.x = 0f;
			_scollList.transform.localPosition = localPosition2;
		}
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
		_isOutOfScreen = true;
		base.transform.position = new Vector3(0f, 0f, -_oldPos.z);
		if (!_isShowingGiveup)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = null;
		}
	}

	public bool isShow()
	{
		return !_isOutOfScreen;
	}

	public void MoveIn()
	{
		_isOutOfScreen = false;
		base.transform.position = _oldPos;
		CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.RESURGE;
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
	}
}
