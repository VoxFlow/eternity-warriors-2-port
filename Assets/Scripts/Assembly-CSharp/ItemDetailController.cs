using System;
using UnityEngine;

public class ItemDetailController : MonoBehaviour
{
	public enum ItemDetailMode
	{
		MODE_INVENTORY = 0,
		MODE_STORE = 1,
		MODE_RECOMMEND_WEAPON = 2,
		MODE_MBOX = 3,
		MODE_PVP_RANK = 4
	}

	public UIPanelBase _panel;

	public HandControl handCtrl;

	private HandControl _lastHandCtrl;

	public SpriteText pvpSpec;

	public SpriteText _currentName;

	public SpriteText _currentForgeDesc;

	public SpriteText _currentLevel;

	public SpriteText _currentSellPrice;

	public SpriteText _currentBaseValue;

	public SpriteText _currentScore;

	public SpriteText _currentMaxValue;

	public SpriteText[] _currentAttributeText;

	public PackedSprite _currentAttackIcon;

	public PackedSprite _currentDefenceIcon;

	public SpriteText _currentAttributeTitle;

	public Transform _currentIconAnchor;

	public PackedSprite _currentGangnamIcon;

	public SpriteText _currentGangnamText;

	public UIButton _actionButton;

	public SpriteText _equippedName;

	public SpriteText _equippedForgeDesc;

	public SpriteText _equippedLevel;

	public SpriteText _equippedSellPrice;

	public SpriteText _equippedBaseValue;

	public SpriteText _equippedScore;

	public SpriteText _equippedMaxValue;

	public SpriteText[] _equippedAttributeText;

	public PackedSprite _equippedAttackIcon;

	public PackedSprite _equippedDefenceIcon;

	public SpriteText _equippedAttributeTitle;

	public SpriteText _equippedTagText;

	public Transform _equippedIconAnchor;

	public PackedSprite _equippedGangnamIcon;

	public SpriteText _equippedGangnamText;

	public SpriteText _infoText;

	public SpriteText _titleText;

	private StoreData _storeData;

	private ItemData _itemData;

	private ItemInfo _itemInfo;

	private ItemDetailMode _mode;

	private bool _isSaleOff;

	private PromotionUI _promotionUI;

	private static ItemDetailController _instance;

	public Color _valueAdvanceColor;

	public Color _valueLowColor;

	public Color _natureAttColor;

	public Color _forgeAttColor;

	private bool _isWeapon;

	public static ItemDetailController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(ItemDetailController)) as ItemDetailController;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_promotionUI = new PromotionUI(0, 0f, false, _currentSellPrice);
	}

	private void Start()
	{
		_infoText.Text = LanguageTextManager.GetString("IDS_TAP_TO_EXIT");
		_titleText.Text = LanguageTextManager.GetString("IDS_COMPARE");
		_equippedTagText.Text = LanguageTextManager.GetString("IDS_EQUIPPED");
		_equippedGangnamText.Text = LanguageTextManager.GetString("IDS_JIANGNAN_STYLE_WEAPON_CONPARE");
		_currentGangnamText.Text = LanguageTextManager.GetString("IDS_JIANGNAN_STYLE_WEAPON_CONPARE");
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void ShowDetail(ItemData data, ItemInfo info, ItemDetailMode mode)
	{
		HomeUIController.Instance.isShowingCompare = true;
		if (GWalletHelper.IsDeviceSupported())
		{
			if (GWallet.IsSubscriber())
			{
				AAds.Custom.Hide("vipViewBenefits");
			}
			else
			{
				AAds.Custom.Hide("vipFreeGluCredits");
			}
		}
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		_mode = mode;
		_itemData = data;
		_itemInfo = info;
		_isSaleOff = false;
		bool isEquiped = info.IsEquiped;
		if (ItemData.GetItemType(data) == ItemData.ItemType.Weapon)
		{
			_isWeapon = true;
		}
		else
		{
			_isWeapon = false;
		}
		_actionButton.scriptWithMethodToInvoke = this;
		_actionButton.methodToInvoke = "Equip";
		_actionButton.Text = LanguageTextManager.GetString("IDS_BUTTON_EQUIP");
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		int num = 0;
		num = ((!_isWeapon) ? ((ArmorData)data)._enableLevel : ((WeaponData)data)._enableLevel);
		if (currentLevel < num)
		{
			_actionButton.controlIsEnabled = false;
		}
		else
		{
			_actionButton.controlIsEnabled = true;
		}
		if (isEquiped)
		{
			_actionButton.Hide(true);
			_actionButton.controlIsEnabled = false;
		}
		else
		{
			_actionButton.Hide(false);
		}
		SetItemInfo(data, info);
		_lastHandCtrl = IGMPadCtrlManager.Instance.CurPadCtrl;
		if (_lastHandCtrl != null)
		{
			Logger.log(LOG_TYPE.HandCtrl, _lastHandCtrl.gameObject.name);
		}
		else
		{
			Logger.log(LOG_TYPE.HandCtrl, "_lastHandCtrl set to null");
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		SoundManager.Instance.PlaySoundEffect("ui_button_info");
		_panel.BringIn();
	}

	public void ShowDetail(StoreData storeData, ItemData data, EquipAttList currentItemAttList, int currentScore, ItemDetailMode mode, bool isSaleOff)
	{
		HomeUIController.Instance.isShowingCompare = true;
		if (GWalletHelper.IsDeviceSupported())
		{
			if (GWallet.IsSubscriber())
			{
				AAds.Custom.Hide("vipViewBenefits");
			}
			else
			{
				AAds.Custom.Hide("vipFreeGluCredits");
			}
		}
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		_mode = mode;
		_storeData = storeData;
		_itemData = data;
		_isSaleOff = isSaleOff;
		string dragonUnlockBossId = _storeData.Requirement._dragonUnlockBossId;
		int num = 0;
		try
		{
			num = Convert.ToInt32(dragonUnlockBossId);
		}
		catch (Exception)
		{
		}
		bool flag = false;
		if (dragonUnlockBossId == "0")
		{
			flag = true;
		}
		else if (num >= 100 && num <= 200)
		{
			int num2 = num - 100;
			int num3 = num2 - GameManager.Instance.PlayerProfile.PvPBattleFinishedSinceV420;
			if (num3 <= 0)
			{
				int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
				int num4 = 0;
				if (ItemData.GetItemType(data) == ItemData.ItemType.Weapon)
				{
					_isWeapon = true;
				}
				else
				{
					_isWeapon = false;
				}
				num4 = ((!_isWeapon) ? ((ArmorData)data)._enableLevel : ((WeaponData)data)._enableLevel);
				flag = ((currentLevel >= num4) ? true : false);
			}
		}
		else if (GameManager.Instance.PlayerProfile.IsDragonBossKilled(dragonUnlockBossId))
		{
			flag = true;
		}
		if (flag)
		{
			_actionButton.scriptWithMethodToInvoke = this;
			_actionButton.methodToInvoke = "BuyAndEquip";
			_actionButton.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY_EQUIP");
			_actionButton.controlIsEnabled = true;
			_actionButton.Hide(false);
		}
		else
		{
			_actionButton.controlIsEnabled = false;
			_actionButton.Hide(true);
		}
		_currentSellPrice.Hide(false);
		if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
		{
			bool flag2 = false;
			if (GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemData) != null)
			{
				flag2 = true;
			}
			if (flag2)
			{
				_actionButton.methodToInvoke = "Equip";
				_actionButton.Text = LanguageTextManager.GetString("IDS_BUTTON_EQUIP");
			}
		}
		else if (_mode == ItemDetailMode.MODE_MBOX || _mode == ItemDetailMode.MODE_PVP_RANK)
		{
			_actionButton.Hide(true);
			_currentSellPrice.Hide(true);
		}
		if (ItemData.GetItemType(data) == ItemData.ItemType.Weapon)
		{
			_isWeapon = true;
		}
		else
		{
			_isWeapon = false;
		}
		ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(data._class);
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
		SetCurrentItemInfo(data, currentItemAttList, itemInventory.EquipAttList, currentScore, itemInventory.GetScore());
		SetEquippedItemInfo(itemInventory.ItemData, equippedItemInfo);
		_lastHandCtrl = IGMPadCtrlManager.Instance.CurPadCtrl;
		if (_lastHandCtrl != null)
		{
			Logger.log(LOG_TYPE.HandCtrl, _lastHandCtrl.gameObject.name);
		}
		else
		{
			Logger.log(LOG_TYPE.HandCtrl, "_lastHandCtrl set to null");
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		SoundManager.Instance.PlaySoundEffect("ui_button_info");
		_panel.BringIn();
	}

	private void SetItemInfo(ItemData data, ItemInfo info)
	{
		ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(data._class);
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
		SetCurrentItemInfo(data, info, itemInventory.EquipAttList, itemInventory.GetScore());
		SetEquippedItemInfo(itemInventory.ItemData, equippedItemInfo);
	}

	private void SetCurrentItemInfo(ItemData data, EquipAttList currentItemAttList, EquipAttList equipedItemAttList, int currentScore, int equippedScore)
	{
		_currentMaxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetStoreItemMaxValue(data);
		if (data._nameId == "DH_warrior0")
		{
			_currentMaxValue.Text = string.Empty;
		}
		SetCurrentEquipmentItem(data);
		_currentName.Text = LanguageTextManager.GetString(data._displayName);
		switch (ItemData.GetItemType(data))
		{
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)data;
			_currentName.Color = MBoxItemController._rareColors[armorData._rareColor - 1];
			break;
		}
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)data;
			_currentName.Color = MBoxItemController._rareColors[weaponData._rareColor - 1];
			break;
		}
		}
		_currentForgeDesc.Text = GenerateForgeText(currentItemAttList, data._level);
		_currentLevel.Text = string.Empty;
		Cost cost = new Cost();
		if (_isSaleOff)
		{
			cost += _storeData._saleOffBuyCost;
		}
		else
		{
			cost += _storeData.BuyCost;
		}
		if (cost.HardCurrency > 0)
		{
			_currentSellPrice.Text = "# " + cost.HardCurrency;
		}
		else
		{
			_currentSellPrice.Text = "@ " + cost.SoftCurrency;
		}
		if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
		{
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
			if (promotionData.isInTime())
			{
				if (cost.HardCurrency > 0)
				{
					_promotionUI._originalInt = cost.HardCurrency;
					_promotionUI._addtionStr = "# ";
				}
				else
				{
					_promotionUI._originalInt = cost.SoftCurrency;
					_promotionUI._addtionStr = "@ ";
				}
				promotionData.addUI(_promotionUI);
			}
		}
		_currentBaseValue.Text = ((int)currentItemAttList._equipAttributes[0].HitValues).ToString();
		_currentScore.Text = currentScore.ToString();
		FillAttList(_currentAttributeText, currentItemAttList);
		SetIcon(_currentIconAnchor, data);
		if (currentScore > equippedScore)
		{
			_currentScore.Text += "U";
			_currentScore.Color = _valueAdvanceColor;
		}
		else if (currentScore < equippedScore)
		{
			_currentScore.Text += "D";
			_currentScore.Color = _valueLowColor;
		}
		else
		{
			_currentScore.Color = new Color(71f / 85f, 0.77254903f, 0.6f);
		}
		if (_isWeapon)
		{
			_currentAttackIcon.Hide(false);
			_currentDefenceIcon.Hide(true);
		}
		else
		{
			_currentForgeDesc.Text = StringUtils.GetArmorAttributeStr(data._level, currentItemAttList);
			_currentAttackIcon.Hide(true);
			_currentDefenceIcon.Hide(false);
		}
		if (currentItemAttList._equipAttributes.Length > 1)
		{
			_currentAttributeTitle.Text = LanguageTextManager.GetString("IDS_ATTRIBUTE_TITLE");
		}
		else
		{
			_currentAttributeTitle.Text = string.Empty;
		}
	}

	private void SetCurrentEquipmentItem(ItemData data)
	{
		if (_itemData != null)
		{
			if (_itemData._nameId == "SHOP_DAS_warrior_16ss_pvp_o_76" || _itemData._nameId == "SHOP_AD_warrior_16axe_pvp_o_76" || _itemData._nameId == "SHOP_DA_warrior16_pvp_o_76" || _itemData._nameId == "SHOP_DB_warrior16_pvp_o_76" || _itemData._nameId == "SHOP_DH_warrior16_pvp_o_76" || _itemData._nameId == "SHOP_DL_warrior16_pvp_o_76" || _itemData._nameId == "SHOP_DS_warrior16_pvp_o_76")
			{
				pvpSpec.Text = LanguageTextManager.GetString("IDS_SHOP_PVP_INFO");
				pvpSpec.Hide(false);
			}
			else
			{
				pvpSpec.Hide(true);
			}
		}
		EQUIPMENT_SKILL_TYPE eST = EQUIPMENT_SKILL_TYPE.NORMAL;
		_currentGangnamText.Hide(true);
		_currentGangnamIcon.Hide(true);
		_currentGangnamText.Hide(true);
		if (GameManager.Instance.IsSpecialEquipment(data._nameId, ref eST))
		{
			_currentGangnamIcon.Hide(false);
			_currentGangnamText.Hide(false);
			_currentGangnamIcon.PlayAnim(0, 0);
			string specialEquipmentDesc = GameManager.Instance.GetSpecialEquipmentDesc(data._nameId);
			_currentGangnamText.Text = specialEquipmentDesc;
		}
	}

	private void SetEquipedEquipmentItem(ItemData data)
	{
		EQUIPMENT_SKILL_TYPE eST = EQUIPMENT_SKILL_TYPE.NORMAL;
		_equippedGangnamIcon.Hide(true);
		_equippedGangnamText.Hide(true);
		if (GameManager.Instance.IsSpecialEquipment(data._nameId, ref eST))
		{
			_equippedGangnamIcon.Hide(false);
			_equippedGangnamText.Hide(false);
			_equippedGangnamIcon.PlayAnim(0, 0);
			string specialEquipmentDesc = GameManager.Instance.GetSpecialEquipmentDesc(data._nameId);
			_equippedGangnamText.Text = specialEquipmentDesc;
		}
	}

	private void SetCurrentItemInfo(ItemData data, ItemInfo info, EquipAttList equipedItemAttList, int equippedScore)
	{
		SetCurrentEquipmentItem(data);
		_currentName.Text = LanguageTextManager.GetString(data._displayName);
		switch (ItemData.GetItemType(data))
		{
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)data;
			_currentName.Color = MBoxItemController._rareColors[armorData._rareColor - 1];
			break;
		}
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)data;
			_currentName.Color = MBoxItemController._rareColors[weaponData._rareColor - 1];
			break;
		}
		}
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(info);
		_currentMaxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetInventoryItemMaxValue(itemInventory);
		if (data._nameId == "DH_warrior0")
		{
			_currentMaxValue.Text = string.Empty;
		}
		EquipAttList equipAttList = itemInventory.EquipAttList;
		_currentForgeDesc.Text = GenerateForgeText(equipAttList, data._level);
		_currentLevel.Text = string.Empty;
		int num = (int)((float)itemInventory.GetScore() * data._sellPrice);
		_currentSellPrice.Text = "@ " + num;
		int score = itemInventory.GetScore();
		_currentBaseValue.Text = ((int)equipAttList._equipAttributes[0].HitValues).ToString();
		_currentScore.Text = score.ToString();
		FillAttList(_currentAttributeText, equipAttList);
		SetIcon(_currentIconAnchor, data);
		if (score > equippedScore)
		{
			_currentScore.Text += "U";
			_currentScore.Color = _valueAdvanceColor;
		}
		else if (score < equippedScore)
		{
			_currentScore.Text += "D";
			_currentScore.Color = _valueLowColor;
		}
		else
		{
			_currentScore.Color = new Color(71f / 85f, 0.77254903f, 0.6f);
		}
		if (_isWeapon)
		{
			_currentAttackIcon.Hide(false);
			_currentDefenceIcon.Hide(true);
		}
		else
		{
			_currentForgeDesc.Text = StringUtils.GetArmorAttributeStr(data._level, equipAttList);
			_currentAttackIcon.Hide(true);
			_currentDefenceIcon.Hide(false);
		}
		if (equipAttList._equipAttributes.Length > 1)
		{
			_currentAttributeTitle.Text = LanguageTextManager.GetString("IDS_ATTRIBUTE_TITLE");
		}
		else
		{
			_currentAttributeTitle.Text = string.Empty;
		}
	}

	private void SetEquippedItemInfo(ItemData data, ItemInfo info)
	{
		_equippedName.Text = LanguageTextManager.GetString(data._displayName);
		switch (ItemData.GetItemType(data))
		{
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)data;
			_equippedName.Color = MBoxItemController._rareColors[armorData._rareColor - 1];
			break;
		}
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)data;
			_equippedName.Color = MBoxItemController._rareColors[weaponData._rareColor - 1];
			break;
		}
		}
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(info);
		_equippedMaxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetInventoryItemMaxValue(itemInventory);
		if (data._nameId == "DH_warrior0")
		{
			_equippedMaxValue.Text = string.Empty;
		}
		EquipAttList equipAttList = itemInventory.EquipAttList;
		SetEquipedEquipmentItem(data);
		_equippedForgeDesc.Text = GenerateForgeText(equipAttList, data._level);
		_equippedLevel.Text = string.Empty;
		int num = (int)((float)itemInventory.GetScore() * data._sellPrice);
		_equippedSellPrice.Text = "@ " + num;
		_equippedBaseValue.Text = ((int)equipAttList._equipAttributes[0].HitValues).ToString();
		_equippedScore.Text = itemInventory.GetScore().ToString();
		FillAttList(_equippedAttributeText, equipAttList);
		SetIcon(_equippedIconAnchor, data);
		if (_isWeapon)
		{
			_equippedAttackIcon.Hide(false);
			_equippedDefenceIcon.Hide(true);
		}
		else
		{
			_equippedForgeDesc.Text = StringUtils.GetArmorAttributeStr(data._level, equipAttList);
			_equippedAttackIcon.Hide(true);
			_equippedDefenceIcon.Hide(false);
		}
		if (equipAttList._equipAttributes.Length > 1)
		{
			_equippedAttributeTitle.Text = LanguageTextManager.GetString("IDS_ATTRIBUTE_TITLE");
		}
		else
		{
			_equippedAttributeTitle.Text = string.Empty;
		}
	}

	private void FillAttList(SpriteText[] des, EquipAttList res)
	{
		ClearAttList(des);
		int num = 0;
		EquipAttributes[] equipAttributes = res._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (num != 0)
			{
				if ((int)equipAttributes2.HitValues <= 0)
				{
					continue;
				}
				string id = CraftManager.ReverseParseAttribute(equipAttributes2.HitParames);
				string empty = string.Empty;
				empty = ((!_isWeapon) ? CraftManager.GetArmorAttName(id) : CraftManager.GetWeaponAttName(id));
				des[num - 1].Text = string.Format(LanguageTextManager.GetString(empty), (int)equipAttributes2.HitValues);
				if (equipAttributes2.IsNature)
				{
					des[num - 1].Color = _natureAttColor;
				}
				else
				{
					des[num - 1].Color = _forgeAttColor;
				}
			}
			num++;
		}
	}

	private string GenerateForgeText(EquipAttList list, int itemLevel)
	{
		return StringUtils.GetEquipmentForgeStr(itemLevel, list);
	}

	private void ClearAttList(SpriteText[] list)
	{
		foreach (SpriteText spriteText in list)
		{
			spriteText.Text = string.Empty;
		}
	}

	public void Hide()
	{
		if (_lastHandCtrl != null && !PopupManager.Instance.IsSaveControl)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = _lastHandCtrl;
			_lastHandCtrl = null;
		}
		else if (PopupManager.Instance.IsSaveControl && PopupManager.Instance.SaveControl == handCtrl)
		{
			if (LevelSelectController.Instance._panel.transform.localPosition.z == 0f)
			{
				PopupManager.Instance.SaveControl = LevelSelectController.Instance.handCtrl;
			}
			else if (StoreUIController.Instance.gameObject.GetComponent<UIPanel>().transform.localPosition.z == 0f)
			{
				PopupManager.Instance.SaveControl = StoreUIController.Instance.handCtrl;
			}
			Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + PopupManager.Instance.SaveControl.gameObject.name);
		}
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
		promotionData.removeUI(_promotionUI);
		_storeData = null;
		_itemData = null;
		_itemInfo = null;
		_panel.Dismiss();
		if (TutorialManager.Instance.IsTutorialUI)
		{
			PluginManager.Instance.ShowAd(false);
		}
		else if (_mode == ItemDetailMode.MODE_INVENTORY || _mode == ItemDetailMode.MODE_STORE)
		{
			PluginManager.Instance.ShowAd(true);
		}
		HomeUIController.Instance.isShowingCompare = false;
		if (HomeUIController.Instance.isShowingStageSelect)
		{
		}
		if (HomeUIController.Instance.isShowingStageSelect || GWalletHelper.IsDeviceSupported())
		{
		}
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
		}
	}

	private void SetIcon(Transform anchor, ItemData data)
	{
		Transform transform = anchor.Find("icon");
		if (null != transform)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		Transform transform2 = anchor.Find("mask");
		if (null != transform2)
		{
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		GameObject picPrefab = data.PicPrefab;
		GameObject gameObject = UnityEngine.Object.Instantiate(picPrefab) as GameObject;
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, anchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.name = "icon";
		gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
		GameObject maskPrefab = data.MaskPrefab;
		GameObject gameObject2 = UnityEngine.Object.Instantiate(maskPrefab) as GameObject;
		Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, anchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject2.name = "mask";
		gameObject2.transform.localPosition = new Vector3(0f, 0f, -0.1f);
		gameObject2.GetComponent<PackedSprite>().Color = data._maskColor;
	}

	private int GetStoreItemScore(EquipAttList attList, ItemData data)
	{
		float num = 0f;
		if (ItemData.GetItemType(data) == ItemData.ItemType.Armor)
		{
			EquipAttributes[] equipAttributes = attList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				num += equipAttributes2.HitValues * CraftManager.GetArmorAttValue(equipAttributes2.HitParames, data._level);
			}
		}
		else if (ItemData.GetItemType(data) == ItemData.ItemType.Weapon)
		{
			EquipAttributes[] equipAttributes3 = attList._equipAttributes;
			foreach (EquipAttributes equipAttributes4 in equipAttributes3)
			{
				num += equipAttributes4.HitValues * CraftManager.GetWeaponAttValue(equipAttributes4.HitParames, data._level);
			}
		}
		return (int)num;
	}

	public void Equip()
	{
		if (null != _itemData)
		{
			if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
			{
				_itemInfo = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemData).ItemInfo;
			}
			switch (ItemData.GetItemType(_itemData))
			{
			case ItemData.ItemType.Weapon:
				GameManager.Instance.PlayerProfile.EquipItem(_itemData, _itemInfo);
				break;
			case ItemData.ItemType.Armor:
				GameManager.Instance.PlayerProfile.EquipItem(_itemData, _itemInfo);
				break;
			}
			SoundManager.Instance.PlaySoundEffect("ui_equip");
		}
		PlayerSimple.Instance.UpdateEquips();
		StoreUIController.Instance.RefreshBasicValue();
		InventoryController.Instance.RefreshEquipInfo();
		InventoryController.Instance.RefreshButtons();
		if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
		{
			LevelSelectController.Instance.SetupRecommondWeaponOrArmor();
		}
		Hide();
	}

	public void BuyAndEquip()
	{
		if (_storeData == null)
		{
			return;
		}
		Cost cost = new Cost();
		if (_isSaleOff)
		{
			cost += _storeData._saleOffBuyCost;
		}
		else
		{
			cost += _storeData.BuyCost;
		}
		if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
		{
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
			if (promotionData.isInTime())
			{
				cost.HardCurrency = promotionData.scaleInt(cost.HardCurrency);
				cost.SoftCurrency = promotionData.scaleInt(cost.SoftCurrency);
			}
		}
		if (GameManager.Instance.PlayerProfile.TryApplyCost(cost, "Equip " + _storeData._displayName, "DEBIT_IN_APP_PURCHASE", "Equip " + _storeData._displayName))
		{
			HomeUIController.Instance.isShowingCompare = false;
			ItemData itemData = GameManager.Instance.ItemDatabase[_storeData._items[0].ItemID];
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			EquipAttList attList = GetAttList(itemData);
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, attList, 1);
			ItemData.ItemType itemType = ItemData.GetItemType(itemData);
			if (null != itemData)
			{
				switch (itemType)
				{
				case ItemData.ItemType.Weapon:
					GameManager.Instance.PlayerProfile.EquipItem(itemData, info);
					break;
				case ItemData.ItemType.Armor:
					GameManager.Instance.PlayerProfile.EquipItem(itemData, info);
					break;
				}
				SoundManager.Instance.PlaySoundEffect("ui_equip");
			}
			PlayerSimple.Instance.UpdateEquips();
			StoreUIController.Instance.RefreshBasicValue();
			if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
			{
				LevelSelectController.Instance.SetupRecommondWeaponOrArmor();
			}
			if (_mode == ItemDetailMode.MODE_RECOMMEND_WEAPON)
			{
				IntentionManager.Instance.IsBuyRecommned = true;
				PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_RECOMMEND, itemData._nameId, PluginManager.HcConsumeType2.stageSelect, cost.HardCurrency);
				PluginManager.Instance.trackCompareBuy(itemData._nameId);
			}
			else if (_mode == ItemDetailMode.MODE_STORE)
			{
				if (cost.SoftCurrency <= 0)
				{
					PluginManager.HcConsumeType3 type = PluginManager.HcConsumeType3.weapon;
					if (itemType == ItemData.ItemType.Armor)
					{
						type = PluginManager.HcConsumeType3.armor;
					}
					PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_STORE, _storeData.Id, PluginManager.HcConsumeType2.equipment, type, cost.HardCurrency);
					PluginManager.Instance.trackCompareBuy(_storeData.Id);
				}
				else
				{
					PluginManager.Instance.trackScConsume("Health_Potion_In_Store", cost.SoftCurrency, _storeData.Id);
				}
			}
		}
		else if (_storeData.BuyCost.HardCurrency > 0)
		{
			PopupManager.Instance.ShowHcNotEnough();
		}
		else
		{
			PopupManager.Instance.ShowScNotEnough();
		}
		HomeUIController.Instance.RefreshInventoryCountText();
		Hide();
	}

	private EquipAttList GetAttList(ItemData data)
	{
		EquipAttList equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
		equipAttList.name = "CreateAttForPurchaseStoreItem";
		switch (ItemData.GetItemType(data))
		{
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)data;
			int basicAttMin = weaponData._basicAttMin;
			equipAttList.AddParam(EW_HIT_PARAMS.PHYSICAL_DAMAGE, basicAttMin, true);
			if (weaponData._attrId1 != null && weaponData._attrId1 != "0")
			{
				EW_HIT_PARAMS type4 = CraftManager.ParseAttribute(weaponData._attrId1);
				equipAttList.AddParam(type4, weaponData._attrMin1, true);
			}
			if (weaponData._attrId2 != null && weaponData._attrId2 != "0")
			{
				EW_HIT_PARAMS type5 = CraftManager.ParseAttribute(weaponData._attrId2);
				equipAttList.AddParam(type5, weaponData._attrMin2, true);
			}
			if (weaponData._attrId3 != null && weaponData._attrId3 != "0")
			{
				EW_HIT_PARAMS type6 = CraftManager.ParseAttribute(weaponData._attrId3);
				equipAttList.AddParam(type6, weaponData._attrMin3, true);
			}
			break;
		}
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)data;
			int basicDefMin = armorData._basicDefMin;
			equipAttList.AddParam(EW_HIT_PARAMS.PHYSICAL_RESIST, basicDefMin, true);
			if (armorData._attrId1 != null && armorData._attrId1 != "0")
			{
				EW_HIT_PARAMS type = CraftManager.ParseAttribute(armorData._attrId1);
				equipAttList.AddParam(type, armorData._attrMin1, true);
			}
			if (armorData._attrId2 != null && armorData._attrId2 != "0")
			{
				EW_HIT_PARAMS type2 = CraftManager.ParseAttribute(armorData._attrId2);
				equipAttList.AddParam(type2, armorData._attrMin2, true);
			}
			if (armorData._attrId3 != null && armorData._attrId3 != "0")
			{
				EW_HIT_PARAMS type3 = CraftManager.ParseAttribute(armorData._attrId3);
				equipAttList.AddParam(type3, armorData._attrMin3, true);
			}
			break;
		}
		}
		return equipAttList;
	}
}
