using System;
using System.Collections;
using UnityEngine;

public class ItemPackDetailController : MonoBehaviour
{
	private static ItemPackDetailController _instance;

	public SpriteText _itemName;

	public SpriteBase _attIcon;

	public SpriteBase _defIcon;

	public UIButton _buyButton;

	public SpriteText _buyButtonText;

	public SpriteText _attributeCountText;

	public SpriteText _itemBasicValue;

	public SpriteText _maxValue;

	public SpriteText _sellPrice;

	public SpriteText _itemUsageDes;

	public SpriteText _timeLimitTextLimit;

	public SpriteText _timeLimitTextTime;

	public SpriteBase _onSaleBg;

	public SpriteText _onSaleNumberText;

	public SpriteText _onSaleText;

	public SpriteText _onSaleOldPriceText;

	public SpriteText _limitText;

	public Transform _itemPackIconAnchorOne;

	public Transform _itemPackIconAnchorTwo;

	public Transform _itemPackIconAnchorThree;

	public SpriteText _itemPackCountTextOne;

	public SpriteText _itemPackCountTextTwo;

	public SpriteText _itemPackCountTextThree;

	public float _itemPackOneScale = 0.7f;

	public float _itemPackTwoScale = 0.6f;

	public float _itemPackThreeScale = 0.6f;

	public HandControl handCtrl;

	private GameObject _itemPackIconOne;

	private GameObject _itemPackIconOneMask;

	private GameObject _itemPackIconTwo;

	private GameObject _itemPackIconThree;

	public UIPanel _panel;

	public UIButton _btnClose;

	public string _priceColorTag;

	public string _oldPriceColorTag;

	public string _onSalePriceColorTag;

	private bool _isSaleOff;

	private bool _isSaleOffLimit;

	private DateTime _saleStartTime;

	private DateTime _saleEndTime;

	private bool _isVisibleLimit;

	private DateTime _visibleEndTime;

	private ItemData _itemData;

	private EquipAttList _attList;

	private EW_STORE_ITEM_TYPE _type;

	private StoreData _storeData;

	private bool _showing;

	public static ItemPackDetailController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(ItemPackDetailController)) as ItemPackDetailController;
			}
			return _instance;
		}
	}

	public StoreData StoreData
	{
		get
		{
			return _storeData;
		}
	}

	public bool Showing
	{
		get
		{
			return _showing;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_buyButtonText.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
		_limitText.Text = LanguageTextManager.GetString("IDS_LIMIT");
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void OnDisable()
	{
		if (_isVisibleLimit)
		{
			StopCoroutine("CountDownVisibleLimit");
		}
		if (_isSaleOffLimit)
		{
			StopCoroutine("CountDownSaleOffLimit");
		}
	}

	private void OnEnable()
	{
		if (_showing)
		{
			if (_isVisibleLimit)
			{
				StartCoroutine(CountDownVisibleLimit());
			}
			if (_isSaleOffLimit)
			{
				StopCoroutine("CountDownSaleOffLimit");
				StartCoroutine("CountDownSaleOffLimit");
			}
		}
	}

	public void ShowItemPackDetail(StoreData data)
	{
		HomeUIController.Instance.isShowingPackDetails = true;
		_showing = true;
		FillData(data);
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		_panel.BringIn();
	}

	public void ClosePackDetail()
	{
		_showing = false;
		IGMPadCtrlManager.Instance.CurPadCtrl = StoreUIController.Instance.handCtrl;
		_panel.Dismiss();
	}

	private void FillData(StoreData data)
	{
		_type = GetStoreItemType(data);
		_storeData = data;
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_PACK || (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_BANK && _storeData.Items.Length == 3))
		{
			ItemData item = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType == ItemData.ItemType.Weapon || itemType == ItemData.ItemType.Armor)
			{
				_itemData = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
				_attList = GetAttList(_itemData);
			}
			else
			{
				_itemData = null;
			}
			SetupStoreCard();
		}
	}

	private void SetupStoreCard()
	{
		SetupCommon();
		switch (_type)
		{
		case EW_STORE_ITEM_TYPE.STORE_ITEM_PACK:
			SetupPack();
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_BANK:
			SetupPack();
			break;
		}
		SetupSaleInfo();
		SetupTimeLimit();
	}

	private void SetBasicValue()
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
		ItemData.ItemType itemType = ItemData.GetItemType(_itemData);
		if (itemType == ItemData.ItemType.Weapon || itemType == ItemData.ItemType.Armor)
		{
			ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(itemData._class);
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
			int score = itemInventory.GetScore();
			int storeItemScore = GetStoreItemScore(_attList, itemData);
			if (storeItemScore > score)
			{
				_itemBasicValue.Text = storeItemScore + " U";
				_itemBasicValue.Color = Color.green;
			}
			else if (storeItemScore == score)
			{
				_itemBasicValue.Text = storeItemScore.ToString();
				_itemBasicValue.Color = new Color(71f / 85f, 0.77254903f, 0.6f);
			}
			else
			{
				_itemBasicValue.Text = storeItemScore + " D";
				_itemBasicValue.Color = Color.red;
			}
		}
		else
		{
			_itemBasicValue.Text = string.Empty;
		}
	}

	private void SetupCommon()
	{
		_itemName.Text = LanguageTextManager.GetString(_storeData._displayName);
		Cost buyCost = _storeData.BuyCost;
		if (buyCost.HardCurrency == 0 && buyCost.SoftCurrency == 0)
		{
			_sellPrice.Text = string.Empty;
		}
		else if (buyCost.HardCurrency > 0)
		{
			_sellPrice.Text = "# " + _priceColorTag + buyCost.HardCurrency;
		}
		else if (buyCost.SoftCurrency > 0)
		{
			_sellPrice.Text = "@ " + _priceColorTag + buyCost.SoftCurrency;
		}
		_buyButton.scriptWithMethodToInvoke = this;
		_buyButton.methodToInvoke = "Buy";
		_btnClose.scriptWithMethodToInvoke = this;
		_btnClose.methodToInvoke = "ClosePackDetail";
		SetAttributeCount();
		if (_storeData._visibleStartTime != "0")
		{
			_isVisibleLimit = true;
			_visibleEndTime = TimeUtils.ConvertFromStringWithSplit(_storeData._visibleEndTime, ",");
			StartCoroutine(CountDownVisibleLimit());
		}
		else
		{
			_isVisibleLimit = false;
		}
		_itemPackCountTextOne.Text = string.Empty;
		_itemPackCountTextTwo.Text = string.Empty;
		_itemPackCountTextThree.Text = string.Empty;
	}

	private void SetAttributeCount()
	{
		ItemData item = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
		ItemData.ItemType itemType = ItemData.GetItemType(item);
		if (itemType == ItemData.ItemType.Weapon || itemType == ItemData.ItemType.Armor)
		{
			int attCount = _attList.GetAttCount();
			if (attCount > 0)
			{
				_attributeCountText.Text = string.Empty;
			}
			else
			{
				_attributeCountText.Text = string.Empty;
			}
		}
		else
		{
			_attributeCountText.Text = string.Empty;
		}
	}

	private void SetupPack()
	{
		_defIcon.Hide(true);
		_attIcon.Hide(true);
		_itemBasicValue.Text = string.Empty;
		_itemUsageDes.Text = string.Empty;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		gameObject2 = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID].PicPrefab;
		if (gameObject2 != null)
		{
			ItemData item = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (_itemPackIconOneMask != null)
			{
				UnityEngine.Object.Destroy(_itemPackIconOneMask);
			}
			switch (itemType)
			{
			case ItemData.ItemType.Weapon:
			{
				_attIcon.Hide(false);
				SetBasicValue();
				_itemUsageDes.Text = StringUtils.GetEquipmentForgeStr(_itemData, _attList);
				GameObject gameObject3 = UnityEngine.Object.Instantiate(_itemData.MaskPrefab) as GameObject;
				Glu.EngineCompat.EW2U4Parent.Set(gameObject3.transform, _itemPackIconAnchorOne); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject3.transform.localPosition = new Vector3(0f, 0f, -1.1f);
				gameObject3.transform.localScale = new Vector3(_itemPackOneScale, _itemPackOneScale, _itemPackOneScale);
				gameObject3.GetComponent<PackedSprite>().Color = _itemData._maskColor;
				_itemPackIconOneMask = gameObject3;
				break;
			}
			case ItemData.ItemType.Armor:
				_defIcon.Hide(false);
				SetBasicValue();
				break;
			}
			if (_itemPackIconOne != null)
			{
				UnityEngine.Object.Destroy(_itemPackIconOne);
			}
			gameObject = (_itemPackIconOne = UnityEngine.Object.Instantiate(gameObject2) as GameObject);
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemPackIconAnchorOne); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(_itemPackOneScale, _itemPackOneScale, _itemPackOneScale);
			if (_storeData.Items[0].Count > 1)
			{
				_itemPackCountTextOne.Text = "x" + _storeData.Items[0].Count;
			}
		}
		gameObject2 = GameManager.Instance.ItemDatabase[_storeData.Items[1].ItemID].PicPrefab;
		if (gameObject2 != null)
		{
			if (_itemPackIconTwo != null)
			{
				UnityEngine.Object.Destroy(_itemPackIconTwo);
			}
			gameObject = (_itemPackIconTwo = UnityEngine.Object.Instantiate(gameObject2) as GameObject);
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemPackIconAnchorTwo); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(_itemPackTwoScale, _itemPackTwoScale, _itemPackTwoScale);
			if (_storeData.Items[1].Count > 1)
			{
				_itemPackCountTextTwo.Text = "x" + _storeData.Items[1].Count;
			}
		}
		gameObject2 = GameManager.Instance.ItemDatabase[_storeData.Items[2].ItemID].PicPrefab;
		if (gameObject2 != null)
		{
			if (_itemPackIconThree != null)
			{
				UnityEngine.Object.Destroy(_itemPackIconThree);
			}
			gameObject = (_itemPackIconThree = UnityEngine.Object.Instantiate(gameObject2) as GameObject);
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemPackIconAnchorThree); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(_itemPackThreeScale, _itemPackThreeScale, _itemPackThreeScale);
			if (_storeData.Items[2].Count > 1)
			{
				_itemPackCountTextThree.Text = "x" + _storeData.Items[2].Count;
			}
		}
		_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetStoreItemMaxValue(_itemData);
	}

	private void SetupTimeLimit()
	{
		if (!_isSaleOffLimit && !_isVisibleLimit)
		{
			_timeLimitTextLimit.Text = string.Empty;
			_timeLimitTextTime.Text = string.Empty;
		}
	}

	private IEnumerator CountDownVisibleLimit()
	{
		while (TimeUtils.GetPSTDateTime().CompareTo(_visibleEndTime) <= 0)
		{
			TimeSpan span = _visibleEndTime.Subtract(TimeUtils.GetPSTDateTime());
			_timeLimitTextTime.Text = TimeUtils.GetTimeString(span);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private IEnumerator CountDownSaleOffLimit()
	{
		DateTime dtNow = TimeUtils.GetPSTDateTime();
		while (dtNow.CompareTo(_saleEndTime) <= 0 && dtNow.CompareTo(_saleStartTime) >= 0)
		{
			dtNow = TimeUtils.GetPSTDateTime();
			TimeSpan span = _saleEndTime.Subtract(dtNow);
			_timeLimitTextTime.Text = TimeUtils.GetTimeString(span);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		SetupSaleInfo();
	}

	private void SetupSaleInfo()
	{
		DateTime pSTDateTime = TimeUtils.GetPSTDateTime();
		_isSaleOffLimit = false;
		bool flag = false;
		if (_storeData._saleOff >= 1E-05f)
		{
			if (_storeData._saleStartTime != "0" && _storeData._saleEndTime != "0")
			{
				_saleStartTime = TimeUtils.ConvertFromStringWithSplit(_storeData._saleStartTime, ",");
				_saleEndTime = TimeUtils.ConvertFromStringWithSplit(_storeData._saleEndTime, ",");
				if (pSTDateTime.CompareTo(_saleStartTime) >= 0 && pSTDateTime.CompareTo(_saleEndTime) <= 0)
				{
					flag = true;
					_isSaleOffLimit = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (_isSaleOffLimit)
		{
			StopCoroutine("CountDownSaleOffLimit");
			StartCoroutine("CountDownSaleOffLimit");
		}
		if (flag)
		{
			_isSaleOff = true;
			_onSaleBg.Hide(false);
			_onSaleNumberText.Text = (int)((_storeData._saleOff + 0.0001f) * 100f) + "%";
			_onSaleText.Text = LanguageTextManager.GetString("IDS_SALE_OFF");
			if (_storeData.BuyCost.HardCurrency > 0)
			{
				_onSaleOldPriceText.Text = "# " + _oldPriceColorTag + _storeData.BuyCost.HardCurrency;
			}
			else
			{
				_onSaleOldPriceText.Text = "@ " + _oldPriceColorTag + _storeData.BuyCost.SoftCurrency;
			}
		}
		else
		{
			_isSaleOff = false;
			_onSaleBg.Hide(true);
			_onSaleNumberText.Text = string.Empty;
			_onSaleText.Text = string.Empty;
			_onSaleOldPriceText.Text = string.Empty;
		}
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

	private EW_STORE_ITEM_TYPE GetStoreItemType(StoreData data)
	{
		EW_STORE_ITEM_TYPE result = EW_STORE_ITEM_TYPE.STORE_ITEM_NONE;
		if (data._isIap)
		{
			result = EW_STORE_ITEM_TYPE.STORE_ITEM_BANK;
		}
		else if (data.Items.Length > 1)
		{
			result = EW_STORE_ITEM_TYPE.STORE_ITEM_PACK;
		}
		else
		{
			ItemData item = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
			switch (ItemData.GetItemType(item))
			{
			case ItemData.ItemType.Weapon:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON;
				break;
			case ItemData.ItemType.Armor:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR;
				break;
			case ItemData.ItemType.Element:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT;
				break;
			case ItemData.ItemType.Drug:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG;
				break;
			}
		}
		return result;
	}

	private void Buy()
	{
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_PACK)
		{
			Cost cost = new Cost();
			if (_isSaleOff)
			{
				cost.HardCurrency = _storeData._saleOffBuyCost.HardCurrency;
				cost.SoftCurrency = _storeData._saleOffBuyCost.SoftCurrency;
			}
			else
			{
				cost.HardCurrency = _storeData.BuyCost.HardCurrency;
				cost.SoftCurrency = _storeData.BuyCost.SoftCurrency;
			}
			if (GameManager.Instance.PlayerProfile.TryApplyCost(cost, "Store Item Pack", "DEBIT_IN_APP_PURCHASE", "Store Item Pack"))
			{
				for (int i = 0; i < _storeData.Items.Length; i++)
				{
					ItemData itemData = GameManager.Instance.ItemDatabase[_storeData.Items[i].ItemID];
					switch (ItemData.GetItemType(itemData))
					{
					case ItemData.ItemType.Weapon:
					case ItemData.ItemType.Armor:
					{
						ItemInfo info2 = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
						EquipAttList attList = GetAttList(itemData);
						GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info2, attList, _storeData.Items[i].Count);
						break;
					}
					case ItemData.ItemType.Drug:
					case ItemData.ItemType.Element:
					{
						ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
						GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, _storeData.Items[i].Count);
						StoreUIController.Instance.RefreshOwnCount();
						break;
					}
					}
				}
				string message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
				string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePopup");
				SoundManager.Instance.PlaySoundEffect("ui_buy_sc");
				if (_storeData.BuyCost.SoftCurrency <= 0)
				{
					PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_STORE, _storeData.Id, PluginManager.HcConsumeType2.pack, cost.HardCurrency);
					PluginManager.Instance.trackCompareBuy(_storeData.Id);
				}
				else
				{
					PluginManager.Instance.trackScConsume("Health_Potion_In_Store", _storeData.BuyCost.SoftCurrency, _storeData.Id);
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
		}
		else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
		{
			ClosePopup();
			if (!ICInAppPurchase.GetInstance().IsTurnedOn())
			{
				string message2 = LanguageTextManager.GetString("IDS_APP_TEXT1");
				string buttonText2 = LanguageTextManager.GetString("IDS_BUTTON_OK");
				PopupManager.Instance.ShowGeneralPopup(message2, buttonText2, StoreUIController.Instance, "ClosePopup");
				return;
			}
			if (GameManager.Instance.checkIsHCWillFull(_storeData.IapCost._hcCount))
			{
				return;
			}
			IAPManager.Instance.BuyProduct(_storeData.IapCost.IapId);
			bool flag = _storeData.IapCost._hcCount > 0;
			int amount = ((!flag) ? _storeData.IapCost._scCount : _storeData.IapCost._hcCount);
			PluginManager.Instance.trackIAPPurchaseAttempt(PluginManager.HcSource.E_HCS_STORE, flag, _storeData.IapCost.IapId, amount, 0);
		}
		HomeUIController.Instance.RefreshInventoryCountText();
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
		if (Instance.Showing)
		{
			Instance.ClosePackDetail();
		}
	}
}
