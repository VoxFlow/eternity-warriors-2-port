using System;
using System.Collections;
using System.Collections.Generic;
using Glu.Plugins.AAds;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
	private int[] inventoryFilter = new int[9];

	public Color _buttonEnableColor;

	public Color _buttonDisableColor;

	public UIPageScrollList _list;

	public UIButton _buttonEquip;

	public UIButton _buttonUpgrade;

	public UIButton _buttonSell;

	public UIButton _buttonBack;

	public UIButton _tapjoyButton;

	public SpriteText _buttonEquipText;

	public SpriteText _buttonUpgradeText;

	public SpriteText _buttonSellText;

	public UIButton _buttonMoreGame;

	public PackedSprite _moreGameBadgeBg;

	public SpriteText _moreGameBadgeText;

	public GameObject _itemCardPrefab;

	public UIButton _mboxButton;

	public SpriteText _mboxButtonText;

	public ParticleSystem _mboxEffect;

	public Color[] _rareColors;

	private bool _blockInput;


	public bool maskNetworkReachable;

	private List<ItemInventory> _inventoryList;

	private ItemInventory _selectItemInventory;

	private bool _directBackToLevelSelect;

	public HandControl handCtrl;

	private static InventoryController _instance;

	public int[] InventoryFilter
	{
		get
		{
			return inventoryFilter;
		}
	}

	public ItemInventory SelectItemInventory
	{
		get
		{
			return _selectItemInventory;
		}
	}

	public bool DirectBackToLevelSelect
	{
		get
		{
			return _directBackToLevelSelect;
		}
		set
		{
			_directBackToLevelSelect = value;
		}
	}

	public static InventoryController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(InventoryController)) as InventoryController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		UIPageScrollList list = _list;
		list.EventFillData = (Action<IUIListObject, int>)Delegate.Remove(list.EventFillData, new Action<IUIListObject, int>(FillData));
		UIPageScrollList list2 = _list;
		list2.EventFreeData = (Action<IUIListObject, int>)Delegate.Remove(list2.EventFreeData, new Action<IUIListObject, int>(FreeData));
		_selectItemInventory = null;
		_instance = null;
		StopAllCoroutines();
	}

	private void Start()
	{
		float y = _list.viewableArea.y;
		_list.viewableArea.x = Screen.width;
		_list.viewableArea.y = (float)Screen.height * y / 640f;
		_list.SetupCameraAndSizes();
		InventoryController instance = Instance;
		SetupList();
		SetupMoreGamesButton();
		instance.RefreshButtons();
		_buttonBack.scriptWithMethodToInvoke = this;
		_buttonBack.methodToInvoke = "BackButtonTapped";
		_mboxButton.scriptWithMethodToInvoke = this;
		_mboxButton.methodToInvoke = "showMBox";
		_buttonEquipText.Text = LanguageTextManager.GetString("IDS_BUTTON_EQUIP");
		_buttonSellText.Text = LanguageTextManager.GetString("IDS_BUTTON_SELL");
		_buttonUpgradeText.Text = LanguageTextManager.GetString("IDS_BUTTON_UPGRADE");
		_mboxButtonText.Text = LanguageTextManager.GetString("IDS_MBOX_NAME");
		if (null != _tapjoyButton)
		{
			_tapjoyButton.scriptWithMethodToInvoke = this;
			_tapjoyButton.methodToInvoke = "FreeGemTapped";
			_tapjoyButton.Text = LanguageTextManager.GetString("IDS_FREE_GEMS_ANDROID");
		}
		if (!TutorialManager.Instance.IsTutorialUIFInish)
		{
			hideMboxButton(true);
		}
	}

	public void hideMboxButton(bool isHide)
	{
		_mboxButton.Hide(isHide);
		if (isHide)
		{
			_mboxEffect.Stop();
		}
		else
		{
			Glu.EngineCompat.EW2U4Shuriken.Play(_mboxEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		}
		_mboxButtonText.Hide(isHide);
	}

	public void SetupMoreGamesButton()
	{
		_buttonMoreGame.scriptWithMethodToInvoke = this;
		_buttonMoreGame.methodToInvoke = "OnMoreGamesButtonTapped";
		_buttonMoreGame.Text = LanguageTextManager.GetString("IDS_MORE_GAME");
		int badgeNumber = PluginManager.Instance.GetBadgeNumber();
		if (badgeNumber > 0)
		{
			_moreGameBadgeBg.Hide(false);
			_moreGameBadgeText.Hide(false);
			_moreGameBadgeText.Text = badgeNumber.ToString();
		}
		else
		{
			_moreGameBadgeBg.Hide(true);
			_moreGameBadgeText.Hide(true);
		}
	}

	public void OnMoreGamesButtonTapped()
	{
		GameManager.Instance.AttemptNetworkAction(global::Glu.EngineCompat.EW2U4Delegate.Of(PluginManager.Instance, __ew2t => new Action(__ew2t.ShowPlayHaven_MoreGame), "ShowPlayHaven_MoreGame"));
	}

	private void showMBox()
	{
		if (!PluginManager.Instance.IsTapJoyOpen())
		{
			MBoxUIController.Instance.From = 2;
			HomeUIController.Instance.GoToMBox();
			SoundManager.Instance.PlaySoundEffect("ui_inventory_open");
			HomeStatesBarController.Instance.Show(true);
			GameManager.Instance.Save();
		}
	}

	public void BackButtonTapped()
	{
		if (PluginManager.Instance.IsTapJoyOpen())
		{
			return;
		}
		HomeUIController.Instance.isShowingInventory = false;
		AAds.Custom.HideAll();
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		Instance.ResetNewInfo();
		PluginManager.Instance.ShowAd(false);
		if (DirectBackToLevelSelect)
		{
			DirectBackToLevelSelect = false;
			if (GameManager.Instance.FromMultiPlayer)
			{
				GameManager.Instance.FromMultiPlayer = false;
				HomeUIController.Instance.GoToHome();
			}
			else
			{
				HomeUIController.Instance.GoToLevelSelect();
			}
		}
		else
		{
			HomeUIController.Instance.GoToHome();
		}
		GameManager.Instance.Save();
	}

	public void TutorialUnlockScroll()
	{
		_list.touchScroll = true;
		_tapjoyButton.controlIsEnabled = true;
	}

	public void TutorialLockScroll()
	{
		_list.touchScroll = false;
		_tapjoyButton.controlIsEnabled = false;
		handCtrl.SelectedBtn = _buttonUpgrade.GetComponent<ButtonLink>();
	}

	public void FillData(IUIListObject listObj, int index)
	{
		ItemInventory item = _inventoryList[index];
		ItemCardBoxController component = listObj.gameObject.GetComponent<ItemCardBoxController>();
		if (null != component)
		{
			component.FillData(ItemCardBoxController.CardMode.INVENTORY, item, null);
		}
	}

	public void FreeData(IUIListObject listObj, int index)
	{
	}

	public void ReFreshList()
	{
		_list.ClearList(true);
		SetupList();
	}

	public void SetupList()
	{
		if (TutorialManager.Instance.IsTutorialUI)
		{
			_list.touchScroll = false;
		}
		else
		{
			_list.touchScroll = true;
		}
		if (null != GameManager.Instance)
		{
			PlayerInventory playerInventory = GameManager.Instance.PlayerProfile.PlayerInventory;
			playerInventory.Sort();
			if (_inventoryList != null)
			{
				_inventoryList.Clear();
				_inventoryList = null;
			}
			_inventoryList = new List<ItemInventory>();
			List<ItemInventory> inventory = playerInventory.Inventory;
			foreach (ItemInventory item in inventory)
			{
				if (item.ItemData._class != 9)
				{
					_inventoryList.Add(item);
				}
			}
			_list.Init(_inventoryList.Count, _itemCardPrefab);
			_list.EventFillData = FillData;
			_list.EventFreeData = FreeData;
			ResetFilter();
			int num = 0;
			foreach (ItemInventory inventory2 in _inventoryList)
			{
				ItemData itemData = inventory2.ItemData;
				int num2 = itemData._type * 10 + itemData._class;
				if (num2 >= 30 && num2 < 40)
				{
					num2 = 30;
				}
				else if (num2 >= 40)
				{
					num2 = 40;
				}
				switch (num2)
				{
				case 15:
					if (inventoryFilter[0] == -1)
					{
						inventoryFilter[0] = num;
					}
					break;
				case 16:
					if (inventoryFilter[1] == -1)
					{
						inventoryFilter[1] = num;
					}
					break;
				case 20:
					if (inventoryFilter[2] == -1)
					{
						inventoryFilter[2] = num;
					}
					break;
				case 21:
					if (inventoryFilter[3] == -1)
					{
						inventoryFilter[3] = num;
					}
					break;
				case 22:
					if (inventoryFilter[4] == -1)
					{
						inventoryFilter[4] = num;
					}
					break;
				case 23:
					if (inventoryFilter[5] == -1)
					{
						inventoryFilter[5] = num;
					}
					break;
				case 24:
					if (inventoryFilter[6] == -1)
					{
						inventoryFilter[6] = num;
					}
					break;
				case 30:
					if (inventoryFilter[8] == -1)
					{
						inventoryFilter[8] = num;
					}
					break;
				case 40:
					if (inventoryFilter[7] == -1)
					{
						inventoryFilter[7] = num;
					}
					break;
				}
				num++;
			}
		}
		RefreshButtons();
	}

	public void SetBtnLinks()
	{
		ButtonLink component = _buttonEquip.GetComponent<ButtonLink>();
		ButtonLink component2 = _buttonUpgrade.GetComponent<ButtonLink>();
		ButtonLink component3 = _buttonSell.GetComponent<ButtonLink>();
		component._upToItem = true;
		component2._upToItem = true;
		component3._upToItem = true;
	}

	public void OnItemSelected(ItemCardBoxController controller, ItemInventory item)
	{
		if (!TutorialManager.Instance.IsTutorialUI)
		{
			OnItemSelectedForce(controller, item);
		}
	}

	private IEnumerator BlockInput()
	{
		_blockInput = true;
		int i = 0;
		// CD-033 v4: 5 shipped 30 fps frames, not 5 rendered frames. The original's loop test (i < 5) ran once per frame and failed on
		// the 6th; here it runs once per shipped frame, so the block ends on the 6th shipped frame (at the shipped pacing: unchanged)
		float ew2Window = Glu.EngineCompat.EW2FrameRate.Start;
		while (true)
		{
			if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDueFrom(ref ew2Window))
			{
				if (i >= 5) break;
				i++;
			}
			yield return null;
		}
		_blockInput = false;
	}

	private void SetSelectItemInventory(ItemInventory item)
	{
		_selectItemInventory = item;
	}

	public void OnItemSelectedForce(ItemCardBoxController controller, ItemInventory item)
	{
		if (item == _selectItemInventory || _blockInput)
		{
			return;
		}
		StartCoroutine(BlockInput());
		if (null != controller)
		{
			ItemCardBoxController itemCardBoxController = FindSelectedCard();
			if (null != itemCardBoxController)
			{
				itemCardBoxController.Selected = false;
			}
			_selectItemInventory = item;
			controller.Selected = true;
			SoundManager.Instance.PlaySoundEffect("ui_inventory_click");
			RefreshButtons();
		}
	}

	public ItemCardBoxController FindSelectedCard()
	{
		ItemCardBoxController result = null;
		if (_selectItemInventory != null)
		{
			for (int i = 0; i < _list.Count; i++)
			{
				ItemCardBoxController component = _list.GetItem(i).gameObject.GetComponent<ItemCardBoxController>();
				if (component.ItemInventory == _selectItemInventory)
				{
					return component;
				}
			}
		}
		return result;
	}

	public void Tutorial_click_store()
	{
		if (_selectItemInventory != null)
		{
			_selectItemInventory = null;
			RefreshButtons();
		}
	}

	public void RefreshButtons()
	{
		if (_selectItemInventory == null)
		{
			_buttonEquip.controlIsEnabled = false;
			_buttonEquipText.Color = _buttonDisableColor;
			_buttonUpgrade.controlIsEnabled = false;
			_buttonUpgradeText.Color = _buttonDisableColor;
			_buttonSell.controlIsEnabled = false;
			_buttonSellText.Color = _buttonDisableColor;
			return;
		}
		ItemData itemData = _selectItemInventory.ItemData;
		ItemData.ItemType itemType = ItemData.GetItemType(itemData);
		switch (itemType)
		{
		case ItemData.ItemType.Weapon:
		case ItemData.ItemType.Armor:
		{
			bool flag = false;
			if (itemData._nameId == "DH_warrior0")
			{
				flag = true;
			}
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			bool flag2 = false;
			if (itemType == ItemData.ItemType.Weapon)
			{
				WeaponData weaponData = (WeaponData)itemData;
				if (currentLevel < weaponData._enableLevel)
				{
					flag2 = true;
				}
			}
			else
			{
				ArmorData armorData = (ArmorData)itemData;
				if (currentLevel < armorData._enableLevel)
				{
					flag2 = true;
				}
			}
			ItemInfo itemInfo = _selectItemInventory.ItemInfo;
			if (itemInfo.IsEquiped)
			{
				_buttonEquip.controlIsEnabled = false;
				_buttonEquipText.Color = _buttonDisableColor;
				_buttonSell.controlIsEnabled = false;
				_buttonSellText.Color = _buttonDisableColor;
			}
			else
			{
				if (flag2)
				{
					_buttonEquip.controlIsEnabled = false;
					_buttonEquipText.Color = _buttonDisableColor;
				}
				else
				{
					_buttonEquip.controlIsEnabled = true;
					_buttonEquipText.Color = _buttonEnableColor;
				}
				if (flag)
				{
					_buttonSell.controlIsEnabled = true;
					_buttonSellText.Color = _buttonEnableColor;
				}
				else
				{
					_buttonSell.controlIsEnabled = true;
					_buttonSellText.Color = _buttonEnableColor;
				}
			}
			int level = itemData._level;
			EquipAttList equipAttList = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemInfo).EquipAttList;
			int num2 = 0;
			EquipAttributes[] equipAttributes = equipAttList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				if (!equipAttributes2.IsNature)
				{
					num2++;
				}
			}
			if (num2 < level + 2)
			{
				if (itemType != ItemData.ItemType.Armor)
				{
					WeaponData weaponData2 = (WeaponData)itemData;
					if (weaponData2._enableLevel <= currentLevel)
					{
						_buttonUpgrade.controlIsEnabled = true;
						_buttonUpgradeText.Color = _buttonEnableColor;
					}
					else
					{
						_buttonUpgrade.controlIsEnabled = false;
						_buttonUpgradeText.Color = _buttonDisableColor;
					}
				}
				else
				{
					ArmorData armorData2 = (ArmorData)itemData;
					if (armorData2._enableLevel <= currentLevel && !flag)
					{
						_buttonUpgrade.controlIsEnabled = true;
						_buttonUpgradeText.Color = _buttonEnableColor;
					}
					else
					{
						_buttonUpgrade.controlIsEnabled = false;
						_buttonUpgradeText.Color = _buttonDisableColor;
					}
				}
			}
			else
			{
				_buttonUpgrade.controlIsEnabled = false;
				_buttonUpgradeText.Color = _buttonDisableColor;
			}
			if (TutorialManager.Instance.IsTutorialUI)
			{
				if (!itemInfo.IsEquiped)
				{
					_buttonEquip.controlIsEnabled = false;
					_buttonEquipText.Color = _buttonDisableColor;
					_buttonUpgrade.controlIsEnabled = false;
					_buttonUpgradeText.Color = _buttonDisableColor;
					_buttonSell.controlIsEnabled = false;
					_buttonSellText.Color = _buttonDisableColor;
				}
				else
				{
					_buttonEquip.controlIsEnabled = false;
					_buttonEquipText.Color = _buttonDisableColor;
					_buttonUpgrade.controlIsEnabled = true;
					_buttonUpgradeText.Color = _buttonEnableColor;
					_buttonSell.controlIsEnabled = false;
					_buttonSellText.Color = _buttonDisableColor;
				}
			}
			break;
		}
		case ItemData.ItemType.Element:
		{
			ElementConstructionData elementConstructionData = CraftManager.GetElementConstructionData(itemData._nameId);
			int num = 0;
			if (elementConstructionData != null)
			{
				num = elementConstructionData._elementCount1 + elementConstructionData._elementCount2;
			}
			int amount = _selectItemInventory.Amount;
			_buttonEquip.controlIsEnabled = false;
			_buttonEquipText.Color = _buttonDisableColor;
			if (elementConstructionData != null && amount >= num && itemData._nameId != "element_dragon")
			{
				_buttonUpgrade.controlIsEnabled = true;
				_buttonUpgradeText.Color = _buttonEnableColor;
			}
			else
			{
				_buttonUpgrade.controlIsEnabled = false;
				_buttonUpgradeText.Color = _buttonDisableColor;
			}
			_buttonSell.controlIsEnabled = false;
			_buttonSellText.Color = _buttonDisableColor;
			break;
		}
		default:
			_buttonEquip.controlIsEnabled = false;
			_buttonEquipText.Color = _buttonDisableColor;
			_buttonUpgrade.controlIsEnabled = false;
			_buttonUpgradeText.Color = _buttonDisableColor;
			_buttonSell.controlIsEnabled = false;
			_buttonSellText.Color = _buttonDisableColor;
			break;
		}
	}

	public void OnItemRemoved()
	{
		_selectItemInventory = null;
		RefreshButtons();
	}

	private void Update()
	{
	}

	public void Equip()
	{
		if (PluginManager.Instance.IsTapJoyOpen() || _blockInput || _selectItemInventory == null)
		{
			return;
		}
		StartCoroutine(BlockInput());
		if (_selectItemInventory != null)
		{
			ItemData itemData = _selectItemInventory.ItemData;
			ItemInfo itemInfo = _selectItemInventory.ItemInfo;
			if (null != itemData)
			{
				switch (ItemData.GetItemType(itemData))
				{
				case ItemData.ItemType.Weapon:
					GameManager.Instance.PlayerProfile.EquipItem(itemData, itemInfo);
					break;
				case ItemData.ItemType.Armor:
					GameManager.Instance.PlayerProfile.EquipItem(itemData, itemInfo);
					break;
				}
				SoundManager.Instance.PlaySoundEffect("ui_equip");
			}
		}
		RefreshEquipInfo();
		RefreshButtons();
		PlayerSimple.Instance.UpdateEquips();
		StoreUIController.Instance.RefreshBasicValue();
	}

	public void UpGrade()
	{
		if (PluginManager.Instance.IsTapJoyOpen() || _blockInput || _selectItemInventory == null)
		{
			return;
		}
		ItemData.ItemType itemType = ItemData.GetItemType(_selectItemInventory.ItemData);
		if ((itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon || itemType == ItemData.ItemType.Element) && ((itemType != ItemData.ItemType.Armor && itemType != ItemData.ItemType.Weapon) || _selectItemInventory.GetForgedTime() < _selectItemInventory.ItemData._level + 2))
		{
			StartCoroutine(BlockInput());
			if (TutorialManager.Instance.IsTutorialUI)
			{
				TutorialManager.Instance.ExitTutorialUI("click_upgrade_60");
				TutorialManager.Instance.EnterTutorialUI("show_upgrade_70");
			}
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			EquipmentUpgradeController.Instance.SetupPanel();
			HomeUIController.Instance.GoToEquipmentUpgrade();
		}
	}

	public void Sell()
	{
		if (!PluginManager.Instance.IsTapJoyOpen() && !_blockInput && _selectItemInventory != null)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(_selectItemInventory.ItemData);
			if ((itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon) && !_selectItemInventory.ItemInfo.IsEquiped)
			{
				StartCoroutine(BlockInput());
				ItemData itemData = _selectItemInventory.ItemData;
				ItemInfo itemInfo = _selectItemInventory.ItemInfo;
				int score = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemInfo).GetScore();
				int num = (int)((float)score * itemData._sellPrice);
				GameManager.Instance.PlayerProfile.AddSoftCurrency(num);
				PluginManager.Instance.trackGainSc("Equipment_Sold", num);
				GameManager.Instance.PlayerProfile.RemoveItemInventory(itemInfo);
				RefreshInventoryList();
				_list.ResetListCount(_inventoryList.Count);
				OnItemRemoved();
				SoundManager.Instance.PlaySoundEffect("ui_inventory_sell");
				PopupManager.Instance.ShowHcScPopup(0, num, _buttonSell.transform.position);
				HomeUIController.Instance.RefreshInventoryCountText();
			}
		}
	}

	public void RefreshInventoryList()
	{
		if (_inventoryList != null)
		{
			_inventoryList.Clear();
			_inventoryList = null;
		}
		PlayerInventory playerInventory = GameManager.Instance.PlayerProfile.PlayerInventory;
		_inventoryList = new List<ItemInventory>();
		List<ItemInventory> inventory = playerInventory.Inventory;
		foreach (ItemInventory item in inventory)
		{
			if (item.ItemData._class != 9)
			{
				_inventoryList.Add(item);
			}
		}
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public void EnterTutorialUpgrade()
	{
		if (TutorialManager.Instance.IsTutorialUI)
		{
			TutorialManager.Instance.EnterTutorialUI("click_upgrade_60");
			GameObject gameObject = _list.GetItem(0).gameObject;
			if (null != gameObject)
			{
				ItemCardBoxController component = gameObject.GetComponent<ItemCardBoxController>();
				OnItemSelectedForce(component, component.ItemInventory);
			}
		}
	}

	public void RefreshEquipInfo()
	{
		for (int i = 0; i < _list.Count; i++)
		{
			_list.GetItem(i).gameObject.GetComponent<ItemCardBoxController>().RefreshEquipInfo();
		}
	}

	public void RefreshCountInfo()
	{
		for (int i = 0; i < _list.Count; i++)
		{
			_list.GetItem(i).gameObject.GetComponent<ItemCardBoxController>().RefreshCountInfo();
		}
	}

	public void ResetNewInfo()
	{
		PlayerInventory playerInventory = GameManager.Instance.PlayerProfile.PlayerInventory;
		List<ItemInventory> inventory = playerInventory.Inventory;
		foreach (ItemInventory item in inventory)
		{
			item.IsNew = false;
		}
	}

	public void JumpTo(InventoryFilterType filter)
	{
		if (!PluginManager.Instance.IsTapJoyOpen())
		{
			if (inventoryFilter[(int)filter] != -1)
			{
				SoundManager.Instance.PlaySoundEffect("ui_button_normal03");
				_list.ScrollToItemIndex(inventoryFilter[(int)filter], 1f);
			}
			InventoryFilterController.Instance.HideFilter();
		}
	}

	public void JumpToSingleWeapon()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_SINGLE_WEAPON);
	}

	public void JumpToDoubleWeapon()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_DOUBLE_WEAPON);
	}

	public void JumpToHead()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_HELM);
	}

	public void JumpToBreast()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_BREAST);
	}

	public void JumpToShoulder()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_SHOULDER);
	}

	public void JumpToArm()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_ARM);
	}

	public void JumpToLeg()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_LEG);
	}

	public void JumpToElement()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_ELEMENT);
	}

	public void JumpToDrug()
	{
		JumpTo(InventoryFilterType.EW_INVENTORY_FILTER_DRUG);
	}

	public void ResetFilter()
	{
		int num = inventoryFilter.Length;
		for (int i = 0; i < num; i++)
		{
			inventoryFilter[i] = -1;
		}
	}

	public int GetItemTypeInventory(ItemData data)
	{
		int num = data._type * 10 + data._class;
		if (num >= 30 && num < 40)
		{
			num = 30;
		}
		else if (num >= 40)
		{
			num = 40;
		}
		return num;
	}

	public void FreeGemTapped()
	{
		PopupManager.Instance.Close();
		TapJoyTapped();
	}

	public void TapJoyTapped()
	{
		GameManager.Instance.AttemptNetworkAction(Advertising.LaunchGetFreeCredits);
	}

	public void AdColonyTapped()
	{
		PopupManager.Instance.Close();
		PluginManager.Instance.ShowAdColony();
	}
}
