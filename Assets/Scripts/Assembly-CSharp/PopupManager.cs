using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PopupManager : MonoBehaviour
{
	private static PopupManager _instance;

	private bool waitAFrame;

	public GameObject _generalPopupPrefab;

	private UIPanelBase _generalPopupPanel;

	private GeneralPopupControl _generalControl;

	public GameObject _levelRecommendPopupPrefab;

	private UIPanelBase _levelRecommendPopupPanel;

	private LevelRecommendPopupController _levelRecommendPopupController;

	public GameObject _hcScPopPrefab;

	public GameObject _textFlowUpPrefab;

	public GameObject _hcIconPrefab;

	private HandControl _saveControl;

	private bool _isSaveControl;

	public static PopupManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(PopupManager)) as PopupManager;
			}
			return _instance;
		}
	}

	public HandControl SaveControl
	{
		get
		{
			return _saveControl;
		}
		set
		{
			_saveControl = value;
		}
	}

	public bool IsSaveControl
	{
		get
		{
			return _isSaveControl;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		Instance.Close();
		GameObject gameObject = Object.Instantiate(_generalPopupPrefab) as GameObject;
		_generalPopupPanel = gameObject.GetComponent<UIPanelBase>();
		_generalControl = gameObject.GetComponent<GeneralPopupControl>();
		if (_levelRecommendPopupPrefab != null && GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			GameObject gameObject2 = Object.Instantiate(_levelRecommendPopupPrefab) as GameObject;
			_levelRecommendPopupPanel = gameObject2.GetComponent<UIPanelBase>();
			_levelRecommendPopupController = gameObject2.GetComponent<LevelRecommendPopupController>();
		}
	}

	private void Update()
	{
		if ((bool)HomeUIController.Instance)
		{
			if (waitAFrame)
			{
				waitAFrame = false;
				HomeUIController.Instance.isShowingMessageClose = false;
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.Escape) && HomeUIController.Instance.isShowingMessageClose)
#else
			if (EW2Keys.GetKeyUp(KeyCode.Escape) && HomeUIController.Instance.isShowingMessageClose)
#endif
			{
				Close();
			}
		}
	}

	public void DisableLevelRecommendRightButton()
	{
		_levelRecommendPopupController.DisableRightButton();
	}

	public void ShowLevelRecommendWeapon(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		_levelRecommendPopupController.SetupRecommendWeapon(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, data);
		ShowLevelRecommend();
	}

	public void ShowLevelRecommendArmor(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		_levelRecommendPopupController.SetupRecommendArmor(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, data);
		ShowLevelRecommend();
	}

	public void ShowLevelRecommendHpPotion(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		_levelRecommendPopupController.SetupRecommendHp(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, data);
		ShowLevelRecommend();
	}

	public void ShowLevelRecommendRagePotion(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		_levelRecommendPopupController.SetupRecommendRage(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, data);
		ShowLevelRecommend();
	}

	public void ShowLevelRecommend()
	{
		Close();
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + _saveControl.gameObject.name);
		_isSaveControl = true;
		IGMPadCtrlManager.Instance.CurPadCtrl = _levelRecommendPopupController.handCtrl;
		_levelRecommendPopupPanel.BringIn();
	}

	public void ShowShopBuyItemCountPopup(int count, Vector3 pos)
	{
		if (count > 0)
		{
			string message = "+" + count;
			GameObject gameObject = Object.Instantiate(_hcScPopPrefab) as GameObject;
			gameObject.transform.position = new Vector3(pos.x, pos.y + 30f, gameObject.transform.position.z + pos.z);
			gameObject.GetComponent<HcScPopupController>().setMessage(message);
		}
	}

	public void ShowHcScPopup(int hcCount, int scCount, Vector3 pos)
	{
		ShowHcScPopup(hcCount, scCount, pos, false);
	}

	public void ShowHcScPopup(int hcCount, int scCount, Vector3 pos, bool isLoot)
	{
		if (hcCount != 0)
		{
			string text = string.Empty;
			if (hcCount > 0)
			{
				text = "+";
			}
			string message = text + hcCount + "#";
			GameObject gameObject = null;
			gameObject = ((GameManager.Instance.CurrentState != GameManager.State.COMBAT) ? (Object.Instantiate(_hcScPopPrefab) as GameObject) : GameObjectPool.Instance.AcquireLocal(_hcScPopPrefab, pos, Quaternion.identity));
			gameObject.transform.position = new Vector3(pos.x, pos.y + 30f, gameObject.transform.position.z);
			gameObject.GetComponent<HcScPopupController>().setMessage(message);
		}
		if (scCount != 0)
		{
			string text2 = string.Empty;
			if (scCount > 0)
			{
				text2 = "+";
			}
			string message2 = text2 + scCount + "@";
			if (isLoot && GameManager.Instance.IsCoinBuffOn)
			{
				message2 = text2 + scCount / 2 + "@ x2";
			}
			GameObject gameObject2 = null;
			gameObject2 = ((GameManager.Instance.CurrentState != GameManager.State.COMBAT) ? (Object.Instantiate(_hcScPopPrefab) as GameObject) : GameObjectPool.Instance.AcquireLocal(_hcScPopPrefab, pos, Quaternion.identity));
			gameObject2.transform.position = new Vector3(pos.x, pos.y + 8f, gameObject2.transform.position.z);
			gameObject2.GetComponent<HcScPopupController>().setMessage(message2);
		}
	}

	public void ShowTextFloatUp(string textFormat, float value, Vector3 pos)
	{
		textFormat = string.Format(textFormat, value);
		if (value > 0f)
		{
			GameObject gameObject = null;
			gameObject = ((GameManager.Instance.CurrentState != GameManager.State.COMBAT) ? (Object.Instantiate(_textFlowUpPrefab) as GameObject) : GameObjectPool.Instance.AcquireLocal(_textFlowUpPrefab, pos, Quaternion.identity));
			gameObject.transform.position = new Vector3(pos.x, pos.y + 30f, gameObject.transform.position.z + pos.z);
			gameObject.GetComponent<HcScPopupController>().setMessage(textFormat);
		}
	}

	public void ShowGeneralPopup(string message, string buttonText, MonoBehaviour script, string method)
	{
		Close();
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + _saveControl.gameObject.name);
		_isSaveControl = true;
		IGMPadCtrlManager.Instance.CurPadCtrl = _generalControl._handControl;
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_generalControl.ConfigPopUp(message, buttonText, script, method);
			_generalPopupPanel.BringIn();
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingAnyPopUp = true;
			}
		}
	}

	public void showMessClosePopup(string message)
	{
		Close();
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + _saveControl.gameObject.name);
		_isSaveControl = true;
		IGMPadCtrlManager.Instance.CurPadCtrl = _generalControl._handControl;
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_generalControl.ConfigPopUp(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "Close");
			_generalPopupPanel.BringIn();
		}
	}

	public void ShowTextPopup(string message)
	{
		Close();
		_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + _saveControl.gameObject.name);
		_isSaveControl = true;
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = _generalControl._handControl;
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_generalControl.ConfigPopUp(message);
			_generalPopupPanel.BringIn();
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingAnyPopUp = true;
			}
		}
	}

	public void ShowDeconstructPopup(string message, string itemCount, string lowMessage, GameObject itemIcon, ButtonConfig actionConfig, ButtonConfig closeConfig)
	{
		Close();
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
			Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + _saveControl.gameObject.name);
			_isSaveControl = true;
			if ((bool)CombatController.Instance)
			{
				CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
			}
			IGMPadCtrlManager.Instance.CurPadCtrl = _generalControl._handControl;
			_generalControl.ConfigPopUp(message, string.Empty, lowMessage, itemCount, itemIcon, null, actionConfig, null, null);
			_generalPopupPanel.BringIn();
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingAnyPopUp = true;
			}
		}
	}

	public void ShowPopup(string upperMessage, string midMessage, string lowMessage, string itemCount, GameObject itemIcon, ButtonConfig buttonLeft, ButtonConfig buttonMid, ButtonConfig buttonRight, ButtonConfig closeButton)
	{
		Close();
		_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		if (_saveControl != null && _saveControl.gameObject != null)
		{
			Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + _saveControl.gameObject.name);
		}
		_isSaveControl = true;
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = _generalControl._handControl;
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_generalControl.ConfigPopUp(upperMessage, midMessage, lowMessage, itemCount, itemIcon, buttonLeft, buttonMid, buttonRight, closeButton);
			_generalPopupPanel.BringIn();
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingAnyPopUp = true;
			}
		}
	}

	public void Close()
	{
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			if (_isSaveControl)
			{
				if ((bool)CombatController.Instance)
				{
					CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
				}
				IGMPadCtrlManager.Instance.CurPadCtrl = _saveControl;
				_isSaveControl = false;
			}
			_generalControl._handControl.SetIcon();
			_generalPopupPanel.Dismiss();
			if ((bool)HomeUIController.Instance)
			{
				if (_generalControl._message.text.Equals(LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_GC_ANDROID")) || _generalControl._message.text.Equals(LanguageTextManager.GetString("IDS_PVP_DAILY_REWARD_POPUP")) || _generalControl._message.text.Equals(LanguageTextManager.GetString("IDS_PVP_GC_UNBIND_SUCCESS")))
				{
					waitAFrame = true;
				}
				HomeUIController.Instance.isShowingAnyPopUp = false;
				if (HomeUIController.Instance.isShowingStageSelect)
				{
					HomeUIController.Instance.isShowingHcNotEnough = false;
					HomeUIController.Instance.isShowingStageSelect = true;
					HomeUIController.Instance.isShowingTowerSelect = true;
				}
			}
		}
		if ((bool)_levelRecommendPopupController && (bool)_levelRecommendPopupPanel)
		{
			_levelRecommendPopupPanel.Dismiss();
		}
	}

	public void ShowHcNotEnough()
	{
		HomeUIController.Instance.isShowingHcNotEnough = true;
		string midMessage = LanguageTextManager.GetString("IDS_POPUP_BU_HC_ANDROID");
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			buttonConfig._method = "GoToBuyHc";
		}
		else
		{
			HomeUIController.Instance.isShowingHcNotEnough = false;
			buttonConfig._method = "GoToBankHc";
		}
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "Close";
		ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void ShowUpgradeFailBuyHcTip()
	{
		string midMessage = LanguageTextManager.GetString("IDS_TUTORIAL_UPGRADE_WEAPON_HC_ANDROID");
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "UpgradeFailBuyHcTipYesTapped";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "UpgradeFailBuyHcTipNoTapped";
		ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void UpgradeFailBuyHcTipYesTapped()
	{
		GoToBankHc();
		string nameId = InventoryController.Instance.SelectItemInventory.ItemData._nameId;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		FlurryManager.Instance.SendEvent_EquipmentUpgradeFailIapPopup(nameId, "yes", currentLevel);
	}

	public void UpgradeFailBuyHcTipNoTapped()
	{
		Close();
		string nameId = InventoryController.Instance.SelectItemInventory.ItemData._nameId;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		FlurryManager.Instance.SendEvent_EquipmentUpgradeFailIapPopup(nameId, "no", currentLevel);
	}

	public void GoToBuyHc()
	{
		Close();
		IAPManager.Instance.ShowIapPurchaseConfirmHc();
	}

	public void GoToBankHc()
	{
		if (HomeUIController.Instance.isShowingStageSelect)
		{
			AAds.Custom.Hide("goVip");
			HomeUIController.Instance.isShowingHcNotEnough = false;
			HomeUIController.Instance.isShowingStageSelect = false;
			HomeUIController.Instance.isShowingTowerSelect = false;
		}
		Close();
		HomeUIController.Instance.DoGoToStore();
		StoreUIController.Instance.GoToHc();
		if (ItemPackDetailController.Instance.Showing)
		{
			ItemPackDetailController.Instance.ClosePackDetail();
		}
	}

	public void GoToBankSc()
	{
		if (HomeUIController.Instance.isShowingStageSelect)
		{
			AAds.Custom.Hide("goVip");
			HomeUIController.Instance.isShowingHcNotEnough = false;
			HomeUIController.Instance.isShowingStageSelect = false;
			HomeUIController.Instance.isShowingTowerSelect = false;
		}
		Close();
		HomeUIController.Instance.DoGoToStore();
		StoreUIController.Instance.GoToSc();
		if (ItemPackDetailController.Instance.Showing)
		{
			ItemPackDetailController.Instance.ClosePackDetail();
		}
	}

	public void ShowScNotEnough()
	{
		HomeUIController.Instance.isShowingHcNotEnough = true;
		string midMessage = LanguageTextManager.GetString("IDS_POPUP_BU_SC");
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			buttonConfig._method = "GoToBuyHc";
		}
		else
		{
			buttonConfig._method = "GoToBankSc";
		}
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "Close";
		ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void GoToBuySc()
	{
		Close();
		IAPManager.Instance.ShowIapPurchaseConfirmSc();
	}
}
