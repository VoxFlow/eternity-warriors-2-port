using UnityEngine;

public class ItemCardBoxController : MonoBehaviour
{
	public enum CardMode
	{
		INVENTORY = 0,
		STORE = 1,
		NONE = 2
	}

	public SpriteText _itemName;

	public SpriteText _itemScore;

	public SpriteText _itemBasicValue;

	public SpriteText _maxValue;

	public UIButton _detailButton;

	public Transform _itemIconAnchor;

	public SpriteBase _itemBasicValueIconAtt;

	public SpriteBase _itemBasicValueIconDef;

	public SpriteText _sellPrice;

	public SpriteText _sellButtonText;

	public SpriteBase _locked;

	public SpriteBase _attIcon;

	public SpriteBase _defIcon;

	public SpriteText _lockText;

	public SpriteText _itemCount;

	public SpriteText _itemUsageDes;

	public SpriteText _itemAttributesCountText;

	public SpriteBase _highlight;

	public SpriteBase _equippedBar;

	public SpriteText _equippedText;

	public SpriteBase _newBar;

	public SpriteText _newText;

	public Animation _hightLightAnimation;

	public SpriteBase[] _upgradeEffectTip;

	public PackedSprite _fancyHatIcon;

	private ItemInventory _itemInventory;

	private ItemData _itemData;

	private ItemInfo _itemInfo;

	private StoreData _storeData;

	private EquipAttList _attList;

	private CardMode _mode;

	private bool _equipted;

	private ItemData.ItemType _itemType;

	private bool _selected;

	private bool _isLocked;

	private bool _isNew;

	public string _priceColorTag = "[#FF0000]";

	public bool Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			_selected = value;
			RefreshHighlight();
		}
	}

	public bool IsLocked
	{
		get
		{
			return _isLocked;
		}
		set
		{
			_isLocked = value;
			RefreshLockedInfo();
		}
	}

	public bool IsNew
	{
		get
		{
			return _isNew;
		}
		set
		{
			_isNew = value;
			RefreshNewInfo();
		}
	}

	public ItemInventory ItemInventory
	{
		get
		{
			return _itemInventory;
		}
	}

	public ItemData ItemData
	{
		get
		{
			return _itemData;
		}
	}

	public ItemInfo ItemInfo
	{
		get
		{
			return _itemInfo;
		}
	}

	public EquipAttList AttList
	{
		get
		{
			return _attList;
		}
	}

	public void RefreshNewInfo()
	{
		if (_isNew)
		{
			_newBar.Hide(false);
			_newText.Text = LanguageTextManager.GetString("IDS_NEW");
		}
		else
		{
			_newBar.Hide(true);
			_newText.Text = string.Empty;
		}
	}

	public void RefreshLockedInfo()
	{
		if (_isLocked)
		{
			_locked.Hide(false);
			_lockText.Hide(false);
		}
		else
		{
			_locked.Hide(true);
			_lockText.Hide(true);
		}
	}

	public void RefreshHighlight()
	{
		_highlight.Hide(!_selected);
		if (_selected)
		{
			_hightLightAnimation.Play();
		}
		else
		{
			_hightLightAnimation.Stop();
		}
	}

	public void RefreshEquipInfo()
	{
		if (_itemInfo.IsEquiped)
		{
			_equippedBar.Hide(false);
			_equippedText.Text = LanguageTextManager.GetString("IDS_EQUIPPED");
			_newBar.Hide(true);
			_newText.Text = string.Empty;
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo);
			itemInventory.IsNew = false;
		}
		else
		{
			_equippedBar.Hide(true);
			_equippedText.Text = string.Empty;
		}
		SetBasicValueText();
	}

	public void RefreshCountInfo()
	{
		if (_itemType == ItemData.ItemType.Drug || _itemType == ItemData.ItemType.Element)
		{
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo);
			_itemCount.Text = "x" + itemInventory.Amount;
		}
	}

	private void SetAttributeCount()
	{
		if (_itemType == ItemData.ItemType.Armor || _itemType == ItemData.ItemType.Weapon)
		{
			int attCount = _attList.GetAttCount();
			if (attCount > 0)
			{
				_itemAttributesCountText.Text = string.Empty;
			}
			else
			{
				_itemAttributesCountText.Text = string.Empty;
			}
		}
		else
		{
			_itemAttributesCountText.Text = string.Empty;
		}
	}

	public void RefreshBasicValueText()
	{
		SetBasicValueText();
	}

	private void SetBasicValueText()
	{
		if (_itemType == ItemData.ItemType.Armor || _itemType == ItemData.ItemType.Weapon)
		{
			ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(_itemData._class);
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
			int score = itemInventory.GetScore();
			int score2 = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo).GetScore();
			if (score2 > score)
			{
				_itemBasicValue.Text = score2 + " U";
				_itemBasicValue.Color = Color.green;
			}
			else if (score2 == score)
			{
				_itemBasicValue.Text = score2.ToString();
				_itemBasicValue.Color = new Color(71f / 85f, 0.77254903f, 0.6f);
			}
			else
			{
				_itemBasicValue.Text = score2 + " D";
				_itemBasicValue.Color = Color.red;
			}
		}
	}

	private void Start()
	{
		ButtonLink component = GetComponent<ButtonLink>();
		if (!component || !(component._down == null) || !component._ownerHandCtrl)
		{
			return;
		}
		for (int i = 0; i < component._ownerHandCtrl._allBtns.Length; i++)
		{
			if (component._ownerHandCtrl._allBtns[i].gameObject.name == "ButtonUpgrade")
			{
				component._down = component._ownerHandCtrl._allBtns[i];
				break;
			}
		}
	}

	private void Update()
	{
		if (_selected)
		{
			_highlight.SetColor(_highlight.color);
		}
	}

	public void FillData(CardMode mode, ItemInventory item, StoreData storeData)
	{
		_mode = mode;
		_itemInventory = item;
		_itemData = item.ItemData;
		_storeData = storeData;
		_itemInfo = item.ItemInfo;
		_attList = item.EquipAttList;
		if (_mode == CardMode.STORE && _storeData == null)
		{
			Logger.logError(LOG_TYPE.ItemCardController, "miss the storeData");
		}
		SetupItemCard();
		if (item == InventoryController.Instance.SelectItemInventory)
		{
			Selected = true;
		}
		else
		{
			Selected = false;
		}
	}

	private void SetupItemCard()
	{
		switch (_mode)
		{
		case CardMode.INVENTORY:
			SetupInventory();
			break;
		case CardMode.STORE:
			SetupStore();
			break;
		}
	}

	public void RefreshAtt()
	{
		_itemBasicValue.Text = ((int)_attList._equipAttributes[0].HitValues).ToString();
		int level = _itemData._level;
		string equipmentForgeStr = StringUtils.GetEquipmentForgeStr(level, _attList);
		_itemUsageDes.Hide(false);
		_itemUsageDes.Text = equipmentForgeStr;
		SetAttributeCount();
	}

	public void RefreshScore()
	{
		int score = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo).GetScore();
		_itemScore.Text = score.ToString();
		_itemScore.Text = string.Empty;
		int number = (int)((float)score * _itemData._sellPrice);
		_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(number);
	}

	private void SetupInventory()
	{
		if (!(null != _itemData))
		{
			return;
		}
		_itemName.Text = LanguageTextManager.GetString(_itemData._displayName);
		_itemName.Color = MBoxItemController._itemNameDefaultColor;
		if (GameManager.Instance.IsSpecialEquipment(_itemData._nameId))
		{
			_fancyHatIcon.Hide(false);
		}
		else
		{
			_fancyHatIcon.Hide(true);
		}
		_highlight.Hide(true);
		_locked.Hide(true);
		_lockText.Hide(true);
		_itemScore.Hide(true);
		_equippedBar.Hide(true);
		_equippedText.Text = string.Empty;
		IsNew = false;
		for (int i = 0; i < _upgradeEffectTip.Length; i++)
		{
			_upgradeEffectTip[i].Hide(true);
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
		if (null != _itemData.PicPrefab)
		{
			GameObject gameObject = Object.Instantiate(_itemData.PicPrefab) as GameObject;
			gameObject.name = "icon";
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		}
		switch (ItemData.GetItemType(_itemData))
		{
		case ItemData.ItemType.Weapon:
		{
			for (int j = 0; j < _upgradeEffectTip.Length; j++)
			{
				if (_itemInventory.IsEffectShouldShine(j))
				{
					_upgradeEffectTip[j].Hide(false);
					_upgradeEffectTip[j].PlayAnim(0);
				}
			}
			GameObject gameObject3 = Object.Instantiate(_itemData.MaskPrefab) as GameObject;
			gameObject3.name = "mask";
			Glu.EngineCompat.EW2U4Parent.Set(gameObject3.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject3.transform.localPosition = new Vector3(0f, 0f, -1.1f);
			gameObject3.GetComponent<PackedSprite>().Color = _itemData._maskColor;
			_itemScore.Hide(false);
			int score2 = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo).GetScore();
			_itemScore.Text = score2.ToString();
			_itemScore.Text = string.Empty;
			WeaponData weaponData = (WeaponData)_itemData;
			int currentLevel2 = GameManager.Instance.PlayerProfile.CurrentLevel;
			if (currentLevel2 >= weaponData._enableLevel)
			{
				IsLocked = false;
			}
			else
			{
				IsLocked = true;
				string format2 = LanguageTextManager.GetString("IDS_LEVEL_LIMIT");
				_lockText.Text = string.Format(format2, weaponData._enableLevel);
			}
			_itemName.Color = MBoxItemController._rareColors[weaponData._rareColor - 1];
			_itemType = ItemData.ItemType.Weapon;
			_attIcon.Hide(false);
			_defIcon.Hide(true);
			if (_itemInfo.IsEquiped)
			{
				_equippedBar.Hide(false);
				_equippedText.Text = LanguageTextManager.GetString("IDS_EQUIPPED");
			}
			else
			{
				_equippedBar.Hide(true);
				_equippedText.Text = string.Empty;
			}
			_sellButtonText.Hide(false);
			_sellPrice.Hide(false);
			int number2 = (int)((float)score2 * _itemData._sellPrice);
			_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(number2);
			_sellPrice.UpdateMesh();
			_detailButton.Hide(false);
			_detailButton.scriptWithMethodToInvoke = this;
			_detailButton.methodToInvoke = "ShowDetail";
			_itemCount.Hide(true);
			_itemBasicValue.Hide(false);
			SetBasicValueText();
			int level = _itemData._level;
			string equipmentForgeStr = StringUtils.GetEquipmentForgeStr(level, _attList);
			_itemUsageDes.Hide(false);
			_itemUsageDes.Text = equipmentForgeStr;
			ItemInventory itemInventory4 = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo);
			if (itemInventory4.IsNew)
			{
				IsNew = true;
			}
			int inventoryItemMaxValue2 = CraftManager.GetInventoryItemMaxValue(_itemInventory);
			_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + inventoryItemMaxValue2;
			break;
		}
		case ItemData.ItemType.Armor:
		{
			GameObject gameObject2 = Object.Instantiate(_itemData.MaskPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject2.name = "mask";
			gameObject2.transform.localPosition = new Vector3(0f, 0f, -1.1f);
			gameObject2.GetComponent<PackedSprite>().Color = _itemData._maskColor;
			ArmorData armorData = (ArmorData)_itemData;
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			if (currentLevel >= armorData._enableLevel)
			{
				IsLocked = false;
			}
			else
			{
				IsLocked = true;
				string format = LanguageTextManager.GetString("IDS_LEVEL_LIMIT");
				_lockText.Text = string.Format(format, armorData._enableLevel);
			}
			_itemName.Color = MBoxItemController._rareColors[armorData._rareColor - 1];
			_itemType = ItemData.ItemType.Armor;
			_attIcon.Hide(true);
			_defIcon.Hide(false);
			if (_itemInfo.IsEquiped)
			{
				_equippedBar.Hide(false);
				_equippedText.Text = LanguageTextManager.GetString("IDS_EQUIPPED");
			}
			else
			{
				_equippedBar.Hide(true);
				_equippedText.Text = string.Empty;
			}
			_sellButtonText.Hide(false);
			_sellPrice.Hide(false);
			int score = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo).GetScore();
			int number = (int)((float)score * _itemData._sellPrice);
			_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(number);
			_detailButton.Hide(false);
			_detailButton.scriptWithMethodToInvoke = this;
			_detailButton.methodToInvoke = "ShowDetail";
			_itemCount.Hide(true);
			_itemBasicValue.Hide(false);
			SetBasicValueText();
			_itemUsageDes.Hide(false);
			if (_itemData._nameId != "DH_warrior0")
			{
				int inventoryItemMaxValue = CraftManager.GetInventoryItemMaxValue(_itemInventory);
				_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + inventoryItemMaxValue;
				_itemUsageDes.Text = StringUtils.GetArmorAttributeStr(armorData._level, _attList);
			}
			else
			{
				_maxValue.Text = string.Empty;
				_itemUsageDes.Text = string.Empty;
			}
			ItemInventory itemInventory3 = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo);
			if (itemInventory3.IsNew)
			{
				IsNew = true;
			}
			break;
		}
		case ItemData.ItemType.Drug:
		{
			_itemType = ItemData.ItemType.Drug;
			_attIcon.Hide(true);
			_defIcon.Hide(true);
			_sellButtonText.Hide(true);
			_sellPrice.Hide(true);
			_sellPrice.Text = string.Empty;
			_detailButton.Hide(true);
			_itemCount.Hide(false);
			ItemInventory itemInventory2 = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo);
			string text2 = LanguageTextManager.GetString("IDS_OWN");
			_itemCount.Text = text2 + itemInventory2.Amount;
			_itemBasicValue.Hide(true);
			_itemBasicValue.Text = string.Empty;
			_itemUsageDes.Hide(false);
			_itemUsageDes.Text = string.Empty;
			_maxValue.Text = string.Empty;
			break;
		}
		case ItemData.ItemType.Element:
		{
			_itemType = ItemData.ItemType.Element;
			_attIcon.Hide(true);
			_defIcon.Hide(true);
			_sellButtonText.Hide(true);
			_sellPrice.Hide(true);
			_sellPrice.Text = string.Empty;
			_detailButton.Hide(true);
			_itemCount.Hide(false);
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemInfo);
			string text = LanguageTextManager.GetString("IDS_OWN");
			_itemCount.Text = text + itemInventory.Amount;
			_itemBasicValue.Hide(true);
			_itemBasicValue.Text = string.Empty;
			_itemUsageDes.Hide(false);
			_itemUsageDes.Text = string.Empty;
			_maxValue.Text = string.Empty;
			break;
		}
		}
		SetAttributeCount();
	}

	private void SetupStore()
	{
		if (_storeData != null)
		{
			_itemName.Text = _storeData._displayName;
			_highlight.Hide(true);
			GameObject gameObject = null;
			if ((bool)_storeData._storeIcon)
			{
				gameObject = _storeData.StoreIcon;
			}
			else if (_storeData.Items.Length == 1)
			{
				string itemID = _storeData.Items[0].ItemID;
				ItemData itemData = GameManager.Instance.ItemDatabase[itemID];
				gameObject = itemData.PicPrefab;
			}
			else
			{
				Logger.logError(LOG_TYPE.ItemCardController, "Store Data Error");
			}
			if (null != gameObject)
			{
				GameObject gameObject2 = Object.Instantiate(gameObject) as GameObject;
				gameObject2.transform.localPosition = new Vector3(0f, 0f, -1f);
				Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			}
		}
	}

	public void OnTap()
	{
		if (!PluginManager.Instance.IsTapJoyOpen() && null != InventoryController.Instance)
		{
			InventoryController.Instance.OnItemSelected(this, ItemInventory);
		}
	}

	private void OnEnable()
	{
		if (_selected)
		{
			_hightLightAnimation.Play();
		}
	}

	public void ShowDetail()
	{
		if (!PluginManager.Instance.IsTapJoyOpen() && (TutorialManager.Instance.IsTutorialUIFInish || !TutorialManager.Instance.IsTutorialUI))
		{
			ItemDetailController.Instance.ShowDetail(_itemData, _itemInfo, ItemDetailController.ItemDetailMode.MODE_INVENTORY);
			PluginManager.Instance.ShowAd(false);
		}
	}
}
