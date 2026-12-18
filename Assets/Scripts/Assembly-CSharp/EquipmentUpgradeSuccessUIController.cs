using UnityEngine;

public class EquipmentUpgradeSuccessUIController : MonoBehaviour
{
	public HandControl handCtrl;

	public SpriteText _itemName;

	public SpriteText _itemValue;

	public SpriteText _itemOldValue;

	public SpriteText _attAddTitleText;

	public SpriteText _attAddText;

	public Transform _itemIconAnchor;

	public SpriteBase _attIcon;

	public SpriteBase _defIcon;

	public UIButton _okButton;

	public GameObject _SuccessFailPopPrefab;

	public Transform _popPosition;

	private TextPopController _popController;

	public SpriteText _forgeText;

	public SpriteText _okButtonText;

	public SpriteText _titleText;

	public SpriteText _elementUpgradeResultText;

	public SpriteText _arrowText;

	public SpriteText _newAttributeText;

	private ItemData.ItemType _upgradeItemType;

	private static EquipmentUpgradeSuccessUIController _instance;

	public static EquipmentUpgradeSuccessUIController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(EquipmentUpgradeSuccessUIController)) as EquipmentUpgradeSuccessUIController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		GameObject gameObject = Object.Instantiate(_SuccessFailPopPrefab) as GameObject;
		_popController = gameObject.GetComponent<TextPopController>();
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _popPosition); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
		_okButtonText.Text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		_titleText.Text = LanguageTextManager.GetString("IDS_UPGRADE");
		_newAttributeText.Text = LanguageTextManager.GetString("IDS_NEW_ATTRIBUTE");
	}

	private void Update()
	{
	}

	public void SetupItem(ItemData.ItemType type, string name, int itemValue, int oldValue, string forgeText, string attAddText, GameObject icon, GameObject mask, bool isWeapon, bool isSuccess)
	{
		_upgradeItemType = type;
		if (string.Empty == attAddText)
		{
			_newAttributeText.Hide(true);
		}
		else
		{
			_newAttributeText.Hide(false);
		}
		_itemValue.Text = itemValue.ToString();
		_attAddText.Text = attAddText;
		_forgeText.Text = forgeText;
		if (_upgradeItemType == ItemData.ItemType.Element)
		{
			_itemValue.Text = string.Empty;
			_itemOldValue.Text = string.Empty;
			if (isSuccess)
			{
				_elementUpgradeResultText.Text = LanguageTextManager.GetString("IDS_ELEMENT_UPGRADE_SUCCESS");
			}
			else
			{
				_elementUpgradeResultText.Text = LanguageTextManager.GetString("IDS_ELEMENT_UPGRADE_FAIL");
			}
			_arrowText.Text = string.Empty;
		}
		else
		{
			_itemValue.Text = itemValue.ToString();
			_itemOldValue.Text = oldValue.ToString();
			_elementUpgradeResultText.Text = string.Empty;
			_arrowText.Text = "D";
		}
		Transform transform = _itemIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		Transform transform2 = _itemIconAnchor.Find("mask");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform2.gameObject);
		}
		if (null != icon)
		{
			Glu.EngineCompat.EW2U4Parent.Set(icon.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			icon.transform.localPosition = new Vector3(0f, 0f, -1f);
			icon.transform.name = "icon";
		}
		if (null != mask)
		{
			Glu.EngineCompat.EW2U4Parent.Set(mask.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			mask.transform.localPosition = new Vector3(0f, 0f, -1.1f);
			mask.transform.name = "mask";
		}
		if (_upgradeItemType == ItemData.ItemType.Element)
		{
			_attIcon.Hide(true);
			_defIcon.Hide(true);
		}
		else if (_upgradeItemType == ItemData.ItemType.Weapon)
		{
			_attIcon.Hide(false);
			_defIcon.Hide(true);
		}
		else
		{
			_attIcon.Hide(true);
			_defIcon.Hide(false);
		}
		_okButton.scriptWithMethodToInvoke = this;
		_okButton.methodToInvoke = "OnTapOKButton";
		if (isSuccess)
		{
			_itemName.Text = LanguageTextManager.GetString("IDS_UPGRADE_SUCCESS");
			_popController._text.Text = LanguageTextManager.GetString("IDS_UPGRADE_SUCCESS");
			SoundManager.Instance.PlaySoundEffect("ui_upgrade_s");
		}
		else
		{
			GameManager.Instance.PlayerProfile.EquipmentUpgradeFailedTimes++;
			_itemName.Text = LanguageTextManager.GetString("IDS_UPGRADE_FAIL");
			_popController._text.Text = LanguageTextManager.GetString("IDS_UPGRADE_FAIL");
			SoundManager.Instance.PlaySoundEffect("ui_upgrade_f");
			if (!TutorialManager.Instance.IsTutorialUpgradeFailFinish && _upgradeItemType != ItemData.ItemType.Element)
			{
				TutorialManager.Instance.IsTutorialUpgradeFail = true;
				TutorialManager.Instance.EnterTutorialUI("upgradeFail_10");
			}
			CheckShouldShowFailTip();
		}
		_popController.BringIn();
	}

	public void CheckShouldShowFailTip()
	{
		int equipmentUpgradeFailedTimes = GameManager.Instance.PlayerProfile.EquipmentUpgradeFailedTimes;
		if (equipmentUpgradeFailedTimes > 0 && equipmentUpgradeFailedTimes % 2 == 0)
		{
			PopupManager.Instance.ShowUpgradeFailBuyHcTip();
		}
	}

	public void OnTapOKButton()
	{
		if (TutorialManager.Instance.IsTutorialUI)
		{
			TutorialManager.Instance.ExitTutorialUI("show_upgrade_success_80");
			TutorialManager.Instance.EnterTutorialUI("click_store_90");
			HomeUIController.Instance._storeTab.controlIsEnabled = true;
		}
		else if (!TutorialManager.Instance.IsTutorialUpgradeFailFinish && TutorialManager.Instance.IsTutorialUpgradeFail)
		{
			TutorialManager.Instance.ExitTutorialUI("upgradeFail_10");
			TutorialManager.Instance.EnterTutorialUI("upgradeFail_20");
		}
		InventoryController.Instance.RefreshButtons();
		InventoryController.Instance.RefreshEquipInfo();
		StoreUIController.Instance.RefreshBasicValue();
		if (!TutorialManager.Instance.IsTutorialUpgradeFailFinish && TutorialManager.Instance.IsTutorialUpgradeFail)
		{
			EquipmentUpgradeController.Instance.SetupPanel();
			HomeUIController.Instance.GoToEquipmentUpgrade();
		}
		else
		{
			ItemInventory selectItemInventory = InventoryController.Instance.SelectItemInventory;
			if (TutorialManager.Instance.IsTutorialUI)
			{
				HomeUIController.Instance.DoGoToInventory();
				if (GamePadManager.Instance.GamePadEnabled)
				{
					POINTER_INFO ptr = new POINTER_INFO
					{
						evt = POINTER_INFO.INPUT_EVENT.TAP
					};
					HomeUIController.Instance._storeTab.OnInput(ptr);
				}
			}
			else if (_upgradeItemType == ItemData.ItemType.Element || selectItemInventory == null || selectItemInventory.GetForgedTime() >= selectItemInventory.ItemData._level + 2)
			{
				HomeUIController.Instance.DoGoToInventory();
			}
			else
			{
				EquipmentUpgradeController.Instance.SetupPanel();
				HomeUIController.Instance.GoToEquipmentUpgrade();
			}
		}
		if (TutorialManager.Instance.IsTutorialUI)
		{
			InventoryController.Instance.Tutorial_click_store();
		}
	}
}
