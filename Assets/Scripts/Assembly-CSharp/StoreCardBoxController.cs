using System;
using System.Collections;
using UnityEngine;

public class StoreCardBoxController : MonoBehaviour
{
	public SpriteText pvpSpec;

	public SpriteText _itemName;

	public SpriteText _itemScore;

	public SpriteText _itemBasicValue;

	public SpriteText _maxValue;

	public UIButton _detailButton;

	public SpriteText _sellPrice;

	public SpriteText _freeText;

	public Transform _itemIconAnchor;

	public SpriteBase _locked;

	public SpriteText _lockText;

	public SpriteBase _attIcon;

	public SpriteBase _defIcon;

	public SpriteText _itemCount;

	public SpriteText _itemUsageDes;

	public SpriteBase _featuredBar;

	public SpriteText _featuredText;

	public UIButton _buyButton;

	public SpriteText _ownCountText;

	public SpriteText _attributeCountText;

	public SpriteBase _timeLimitBg;

	public SpriteText _timeLimitTextLimit;

	public SpriteText _timeLimitTextTime;

	public SpriteBase _iapRecommendTimeLimitBg;

	public SpriteText _iapRecommendLimitText;

	public SpriteText _iapRecommendTimeText;

	public SpriteBase _onSaleBg;

	public SpriteText _onSaleNumberText;

	public SpriteText _onSaleText;

	public SpriteText _onSaleOldPriceText;

	public SpriteBase _newBg;

	public SpriteText _newText;

	public Transform _itemPackIconAnchorOne;

	public Transform _itemPackIconAnchorTwo;

	public Transform _itemPackIconAnchorThree;

	public SpriteText _itemPackCountTextOne;

	public SpriteText _itemPackCountTextTwo;

	public SpriteText _itemPackCountTextThree;

	public float _itemPackOneScale = 0.7f;

	public float _itemPackTwoScale = 0.6f;

	public float _itemPackThreeScale = 0.6f;

	public SpriteText _iapCountText;

	public SpriteText _iapBonusText;

	public UIButton _iapGiftButton;

	public SpriteText _iapGiftText;

	public Transform _iapGiftIconAnchor;

	public string _priceColorTag;

	public string _oldPriceColorTag;

	public string _onSalePriceColorTag;

	public PackedSprite _fancyHatIcon;

	private StoreData _storeData;

	private ItemData _itemData;

	private EquipAttList _attList;

	private EW_STORE_ITEM_TYPE _type;

	private int _ownCount;

	private bool _isSaleOff;

	private bool _isSaleOffLimit;

	private DateTime _saleStartTime;

	private DateTime _saleEndTime;

	private bool _isVisibleLimit;

	private DateTime _visibleEndTime;

	public StoreData StoreData
	{
		get
		{
			return _storeData;
		}
	}

	private void Start()
	{
		_buyButton.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void OnEnable()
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

	public void FillData(StoreData data)
	{
		_storeData = data;
		_type = GetStoreItemType(data);
		_itemData = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
		_attList = GetAttList(_itemData);
		SetupStoreCard();
	}

	private void SetAttributeCount()
	{
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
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

	private IEnumerator CountDownVisibleLimit()
	{
		while (TimeUtils.GetPSTDateTime().CompareTo(_visibleEndTime) <= 0)
		{
			TimeSpan span = _visibleEndTime.Subtract(TimeUtils.GetPSTDateTime());
			_timeLimitTextTime.Text = TimeUtils.GetTimeString(span);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		StoreUIController.Instance.RemoveItem(this);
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
		SetupTimeLimit();
	}

	private IEnumerator CountDownOneTimeRecommendIapTimeLimit()
	{
		while (_storeData._isIap && _storeData._isJustOneTimeRecommendIap && !GameManager.Instance.PlayerProfile.IsIapRecommendBought && string.Empty != GameManager.Instance.PlayerProfile.IapRecommendStartTime && _storeData.IapCost.IapId.Equals(GameManager.Instance.PlayerProfile.IapRecommendId))
		{
			DateTime localNow = DateTime.Now;
			DateTime startTime = TimeUtils.ConvertFromStringWithSplit(GameManager.Instance.PlayerProfile.IapRecommendStartTime, ",");
			DateTime endTime = TimeUtils.ConvertFromStringWithSplit(GameManager.Instance.PlayerProfile.IapRecommendStartTime, ",");
			TimeSpan span = TimeUtils.GetTimeSpanFromString(_storeData._justOneTimeRecommendIapDuration);
			endTime = endTime.Add(span);
			if (localNow.CompareTo(startTime) < 0 || localNow.CompareTo(endTime) > 0)
			{
				break;
			}
			TimeSpan leftTimeSpan = endTime.Subtract(localNow);
			_iapRecommendTimeText.Text = TimeUtils.GetTimeString(leftTimeSpan);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		_iapRecommendTimeLimitBg.Hide(true);
		_iapRecommendLimitText.Hide(true);
		_iapRecommendTimeText.Hide(true);
	}

	private void SetupOneTimeRecommendIapTimeLimit()
	{
		if (_storeData._isJustOneTimeRecommendIap && _storeData._isIap)
		{
			DateTime now = DateTime.Now;
			DateTime value = TimeUtils.ConvertFromStringWithSplit(GameManager.Instance.PlayerProfile.IapRecommendStartTime, ",");
			DateTime dateTime = TimeUtils.ConvertFromStringWithSplit(GameManager.Instance.PlayerProfile.IapRecommendStartTime, ",");
			TimeSpan timeSpanFromString = TimeUtils.GetTimeSpanFromString(_storeData._justOneTimeRecommendIapDuration);
			dateTime = dateTime.Add(timeSpanFromString);
			if (now.CompareTo(value) >= 0 && now.CompareTo(dateTime) <= 0 && !GameManager.Instance.PlayerProfile.IsIapRecommendBought && string.Empty != GameManager.Instance.PlayerProfile.IapRecommendStartTime && _storeData.IapCost.IapId.Equals(GameManager.Instance.PlayerProfile.IapRecommendId))
			{
				StopCoroutine("CountDownOneTimeRecommendIapTimeLimit");
				StartCoroutine("CountDownOneTimeRecommendIapTimeLimit");
				_iapRecommendTimeLimitBg.Hide(false);
				_iapRecommendLimitText.Hide(false);
				_iapRecommendTimeText.Hide(false);
			}
			else
			{
				StopCoroutine("CountDownOneTimeRecommendIapTimeLimit");
				_iapRecommendTimeLimitBg.Hide(true);
				_iapRecommendLimitText.Hide(true);
				_iapRecommendTimeText.Hide(true);
			}
		}
		else
		{
			StopCoroutine("CountDownOneTimeRecommendIapTimeLimit");
			_iapRecommendTimeLimitBg.Hide(true);
			_iapRecommendLimitText.Hide(true);
			_iapRecommendTimeText.Hide(true);
		}
	}

	private void SetupStoreCard()
	{
		SetupCommon();
		switch (_type)
		{
		case EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON:
			SetupWeapon();
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR:
			SetupArmor();
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT:
			SetupElement();
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG:
			SetupDrug();
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_PACK:
			SetupPack();
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_BANK:
			SetupBank();
			break;
		}
		SetBasicValue();
		SetupSaleInfo();
		SetupTimeLimit();
		SetupOneTimeRecommendIapTimeLimit();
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
			if (_type != EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
			{
				_onSaleText.Text = LanguageTextManager.GetString("IDS_SALE_OFF");
			}
			else
			{
				_onSaleText.Text = LanguageTextManager.GetString("IDS_IAP_SELL_BONUS");
			}
			if (_type != EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
			{
				if (_storeData.BuyCost.HardCurrency > 0)
				{
					_onSaleOldPriceText.Text = "# " + _oldPriceColorTag + StringUtils.GetSplitNumberString(_storeData.BuyCost.HardCurrency);
				}
				else
				{
					_onSaleOldPriceText.Text = "@ " + _oldPriceColorTag + StringUtils.GetSplitNumberString(_storeData.BuyCost.SoftCurrency);
				}
				if (null != _itemData && _itemData._nameId == "potion_hp")
				{
					int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
					int hpPotionPrice = PotionManager.Instance.GetHpPotionPrice(currentLevel);
					_onSaleOldPriceText.Text = "@ " + _oldPriceColorTag + StringUtils.GetSplitNumberString(hpPotionPrice);
				}
			}
			else
			{
				_onSaleOldPriceText.Text = string.Empty;
			}
			Cost saleOffBuyCost = _storeData._saleOffBuyCost;
			if (_type != EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
			{
				if (saleOffBuyCost.HardCurrency == 0 && saleOffBuyCost.SoftCurrency == 0)
				{
					_sellPrice.Text = string.Empty;
					_freeText.Text = LanguageTextManager.GetString("IDS_FREE");
				}
				else if (saleOffBuyCost.HardCurrency > 0)
				{
					_freeText.Text = string.Empty;
					_sellPrice.Text = "# " + _onSalePriceColorTag + StringUtils.GetSplitNumberString(saleOffBuyCost.HardCurrency);
				}
				else if (saleOffBuyCost.SoftCurrency > 0)
				{
					_freeText.Text = string.Empty;
					_sellPrice.Text = "@ " + _onSalePriceColorTag + StringUtils.GetSplitNumberString(saleOffBuyCost.SoftCurrency);
				}
			}
			else
			{
				string format = string.Empty;
				if (_storeData.IapCost._hcCount > 0)
				{
					format = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_HC_ANDROID");
				}
				else if (_storeData.IapCost._scCount > 0)
				{
					format = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_SC");
				}
				int number = _storeData.SaleOffIapCost._hcCount + _storeData.SaleOffIapCost._scCount;
				string splitNumberString = StringUtils.GetSplitNumberString(number);
				_iapCountText.Text = string.Format(format, splitNumberString);
				_sellPrice.Text = string.Empty;
				_freeText.Text = string.Empty;
			}
			if (null != _itemData && _itemData._nameId == "potion_hp")
			{
				int currentLevel2 = GameManager.Instance.PlayerProfile.CurrentLevel;
				int number2 = (int)((float)PotionManager.Instance.GetHpPotionPrice(currentLevel2) * _storeData._saleOff + 0.5f);
				_sellPrice.Text = "@ " + _onSalePriceColorTag + StringUtils.GetSplitNumberString(number2);
				_freeText.Text = string.Empty;
			}
			return;
		}
		_isSaleOff = false;
		_onSaleBg.Hide(true);
		_onSaleNumberText.Text = string.Empty;
		_onSaleText.Text = string.Empty;
		_onSaleOldPriceText.Text = string.Empty;
		Cost buyCost = _storeData.BuyCost;
		if (_type != EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
		{
			if (buyCost.HardCurrency == 0 && buyCost.SoftCurrency == 0)
			{
				_sellPrice.Text = string.Empty;
				_freeText.Text = LanguageTextManager.GetString("IDS_FREE");
			}
			else if (buyCost.HardCurrency > 0)
			{
				_freeText.Text = string.Empty;
				_sellPrice.Text = "# " + _priceColorTag + StringUtils.GetSplitNumberString(buyCost.HardCurrency);
			}
			else if (buyCost.SoftCurrency > 0)
			{
				_freeText.Text = string.Empty;
				_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(buyCost.SoftCurrency);
			}
		}
		else
		{
			string format2 = string.Empty;
			if (_storeData.IapCost._hcCount > 0)
			{
				format2 = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_HC_ANDROID");
			}
			else if (_storeData.IapCost._scCount > 0)
			{
				format2 = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_SC");
			}
			int number3 = _storeData.IapCost._hcCount + _storeData.IapCost._scCount;
			string splitNumberString2 = StringUtils.GetSplitNumberString(number3);
			_iapCountText.Text = string.Format(format2, splitNumberString2);
		}
		if (null != _itemData && _itemData._nameId == "potion_hp")
		{
			int currentLevel3 = GameManager.Instance.PlayerProfile.CurrentLevel;
			int hpPotionPrice2 = PotionManager.Instance.GetHpPotionPrice(currentLevel3);
			_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(hpPotionPrice2);
			_freeText.Text = string.Empty;
		}
	}

	private void SetupTimeLimit()
	{
		if (_isSaleOffLimit || _isVisibleLimit)
		{
			_timeLimitBg.Hide(false);
			_timeLimitTextLimit.Text = LanguageTextManager.GetString("IDS_LIMIT");
			return;
		}
		StopAllCoroutines();
		_timeLimitBg.Hide(true);
		_timeLimitTextLimit.Text = string.Empty;
		_timeLimitTextTime.Text = string.Empty;
	}

	private void SetupCommon()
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
		_fancyHatIcon.Hide(true);
		_iapRecommendTimeLimitBg.Hide(true);
		_iapRecommendLimitText.Hide(true);
		_iapRecommendTimeText.Hide(true);
		_iapGiftButton.controlIsEnabled = false;
		_iapGiftButton.Hide(true);
		_iapGiftText.Hide(true);
		Transform transform = _iapGiftIconAnchor.Find("icon");
		if (null != transform)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		_maxValue.Text = string.Empty;
		_itemName.Text = LanguageTextManager.GetString(_storeData._displayName);
		if (_storeData._id.Equals("iap_hc_1_sub") || _storeData._id.Equals("iap_hc_2_sub") || _storeData._id.Equals("iap_hc_3_sub") || _storeData._id.Equals("iap_hc_4_sub") || _storeData._id.Equals("iap_hc_5_sub") || _storeData._id.Equals("iap_hc_6_sub"))
		{
			_itemName.Color = MBoxItemController._rareColors[2];
		}
		else
		{
			_itemName.Color = MBoxItemController._itemNameDefaultColor;
		}
		_iapCountText.Text = string.Empty;
		_iapBonusText.Text = string.Empty;
		Cost buyCost = _storeData.BuyCost;
		if (buyCost.HardCurrency == 0 && buyCost.SoftCurrency == 0)
		{
			_sellPrice.Text = string.Empty;
			_freeText.Text = LanguageTextManager.GetString("IDS_FREE");
		}
		else if (buyCost.HardCurrency > 0)
		{
			_freeText.Text = string.Empty;
			_sellPrice.Text = "# " + _priceColorTag + StringUtils.GetSplitNumberString(buyCost.HardCurrency);
		}
		else if (buyCost.SoftCurrency > 0)
		{
			_freeText.Text = string.Empty;
			_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(buyCost.SoftCurrency);
		}
		Transform transform2 = _itemIconAnchor.Find("icon");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		Transform transform3 = _itemIconAnchor.Find("mask");
		if (null != transform3)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform3, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform3.gameObject);
		}
		transform2 = _itemPackIconAnchorOne.Find("bundleIcon1");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		transform2 = _itemPackIconAnchorOne.Find("bundleMark");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		transform2 = _itemPackIconAnchorTwo.Find("bundleIcon2");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		transform2 = _itemPackIconAnchorThree.Find("bundleIcon3");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(_storeData.StoreIcon) as GameObject;
		gameObject.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		if (_storeData.SugestedItem)
		{
			_featuredBar.Hide(false);
			_featuredText.Text = LanguageTextManager.GetString("IDS_FEATURED");
		}
		else
		{
			_featuredBar.Hide(true);
			_featuredText.Text = string.Empty;
		}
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
		string text = string.Empty;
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
				flag = true;
			}
			else
			{
				text = string.Format(LanguageTextManager.GetString("IDS_SHOP_PVPITEM_UNLOCK"), num3);
			}
		}
		else if (GameManager.Instance.PlayerProfile.IsDragonBossKilled(dragonUnlockBossId))
		{
			flag = true;
		}
		else
		{
			string key = GameManager.Instance.EnemyDataManager[dragonUnlockBossId]._name;
			string arg = LanguageTextManager.GetString(key);
			text = LanguageTextManager.GetString("IDS_SHOP_DRAGON_WEAPON_UNLOCK");
			string newValue = "\n";
			text = text.Replace("\\n", newValue);
			text = string.Format(text, arg);
		}
		if (flag)
		{
			_locked.Hide(true);
			_lockText.Text = string.Empty;
			_buyButton.controlIsEnabled = true;
			ItemData.ItemType itemType = ItemData.GetItemType(_itemData);
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			string format = LanguageTextManager.GetString("IDS_LEVEL_LIMIT");
			switch (itemType)
			{
			case ItemData.ItemType.Weapon:
			{
				WeaponData weaponData = (WeaponData)_itemData;
				if (currentLevel < weaponData._enableLevel)
				{
					_lockText.Text = string.Format(format, weaponData._enableLevel);
					_locked.Hide(false);
				}
				break;
			}
			case ItemData.ItemType.Armor:
			{
				ArmorData armorData = (ArmorData)_itemData;
				if (currentLevel < armorData._enableLevel)
				{
					_lockText.Text = string.Format(format, armorData._enableLevel);
					_locked.Hide(false);
				}
				break;
			}
			}
		}
		else
		{
			_locked.Hide(false);
			_lockText.Text = text;
			_buyButton.controlIsEnabled = false;
		}
		_buyButton.scriptWithMethodToInvoke = this;
		_buyButton.methodToInvoke = "Buy";
		_ownCountText.Text = string.Empty;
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
		if (_storeData._isNew)
		{
			_newBg.Hide(false);
			_newText.Text = LanguageTextManager.GetString("IDS_NEW");
		}
		else
		{
			_newBg.Hide(true);
			_newText.Text = string.Empty;
		}
		_itemPackCountTextOne.Text = string.Empty;
		_itemPackCountTextTwo.Text = string.Empty;
		_itemPackCountTextThree.Text = string.Empty;
	}

	private void SetupWeapon()
	{
		if (GameManager.Instance.IsSpecialEquipment(_itemData._nameId))
		{
			_fancyHatIcon.Hide(false);
		}
		else
		{
			_fancyHatIcon.Hide(true);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(_itemData.MaskPrefab) as GameObject;
		gameObject.name = "mask";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1.1f);
		gameObject.GetComponent<PackedSprite>().Color = _itemData._maskColor;
		_defIcon.Hide(true);
		_attIcon.Hide(false);
		_itemBasicValue.Text = GetStoreItemScore(_attList, _itemData).ToString();
		_itemScore.Text = string.Empty;
		_detailButton.controlIsEnabled = true;
		_detailButton.Hide(false);
		_detailButton.scriptWithMethodToInvoke = this;
		_detailButton.methodToInvoke = "ShowDetail";
		_itemCount.Text = string.Empty;
		_itemUsageDes.Text = StringUtils.GetEquipmentForgeStr(_itemData, _attList);
		WeaponData weaponData = (WeaponData)_itemData;
		_itemName.Color = MBoxItemController._rareColors[weaponData._rareColor - 1];
		_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetStoreItemMaxValue(_itemData);
	}

	private void SetupArmor()
	{
		if (GameManager.Instance.IsSpecialEquipment(_itemData._nameId))
		{
			_fancyHatIcon.Hide(false);
		}
		else
		{
			_fancyHatIcon.Hide(true);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(_itemData.MaskPrefab) as GameObject;
		gameObject.name = "mask";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1.1f);
		gameObject.GetComponent<PackedSprite>().Color = _itemData._maskColor;
		_defIcon.Hide(false);
		_attIcon.Hide(true);
		_itemBasicValue.Text = GetStoreItemScore(_attList, _itemData).ToString();
		_itemScore.Text = string.Empty;
		_detailButton.controlIsEnabled = true;
		_detailButton.Hide(false);
		_detailButton.scriptWithMethodToInvoke = this;
		_detailButton.methodToInvoke = "ShowDetail";
		_itemCount.Text = string.Empty;
		_itemUsageDes.Text = StringUtils.GetArmorAttributeStr(_itemData._level, _attList);
		ArmorData armorData = (ArmorData)_itemData;
		_itemName.Color = MBoxItemController._rareColors[armorData._rareColor - 1];
		_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetStoreItemMaxValue(_itemData);
	}

	private void SetupDrug()
	{
		if (_itemData._nameId == "potion_hp")
		{
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			int hpPotionPrice = PotionManager.Instance.GetHpPotionPrice(currentLevel);
			_sellPrice.Text = "@ " + _priceColorTag + StringUtils.GetSplitNumberString(hpPotionPrice);
		}
		_defIcon.Hide(true);
		_attIcon.Hide(true);
		_itemBasicValue.Text = string.Empty;
		_itemScore.Text = string.Empty;
		_detailButton.controlIsEnabled = false;
		_detailButton.Hide(true);
		_itemCount.Text = "x" + _storeData.Items[0].Count;
		_itemUsageDes.Text = string.Empty;
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemData);
		if (itemInventory != null)
		{
			_ownCount = itemInventory.Amount;
		}
		else
		{
			_ownCount = 0;
		}
		_ownCountText.Text = LanguageTextManager.GetString("IDS_OWN") + _ownCount;
	}

	private void SetupElement()
	{
		_defIcon.Hide(true);
		_attIcon.Hide(true);
		_itemBasicValue.Text = string.Empty;
		_itemScore.Text = string.Empty;
		_detailButton.controlIsEnabled = false;
		_detailButton.Hide(true);
		_itemCount.Text = "x" + _storeData.Items[0].Count;
		_itemUsageDes.Text = string.Empty;
		_ownCountText.Text = string.Empty;
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemData);
		if (itemInventory != null)
		{
			_ownCount = itemInventory.Amount;
		}
		else
		{
			_ownCount = 0;
		}
		_ownCountText.Text = LanguageTextManager.GetString("IDS_OWN") + _ownCount;
	}

	private void SetupPack()
	{
		_defIcon.Hide(true);
		_attIcon.Hide(true);
		_itemBasicValue.Text = string.Empty;
		_itemCount.Text = string.Empty;
		_itemUsageDes.Text = string.Empty;
		_itemScore.Text = string.Empty;
		_detailButton.controlIsEnabled = true;
		_detailButton.Hide(false);
		_detailButton.scriptWithMethodToInvoke = this;
		_detailButton.methodToInvoke = "ShowDetail";
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		gameObject2 = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID].PicPrefab;
		if (gameObject2 != null)
		{
			ItemData item = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
			if (ItemData.GetItemType(item) == ItemData.ItemType.Weapon)
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate(_itemData.MaskPrefab) as GameObject;
				gameObject3.name = "bundleMark";
				Glu.EngineCompat.EW2U4Parent.Set(gameObject3.transform, _itemPackIconAnchorOne); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject3.transform.localPosition = new Vector3(0f, 0f, -1.1f);
				gameObject3.transform.localScale = new Vector3(_itemPackOneScale, _itemPackOneScale, _itemPackOneScale);
				gameObject3.GetComponent<PackedSprite>().Color = _itemData._maskColor;
			}
			gameObject = UnityEngine.Object.Instantiate(gameObject2) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemPackIconAnchorOne); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(_itemPackOneScale, _itemPackOneScale, _itemPackOneScale);
			gameObject.name = "bundleIcon1";
			if (_storeData.Items[0].Count > 1)
			{
				_itemPackCountTextOne.Text = "x" + _storeData.Items[0].Count;
			}
		}
		gameObject2 = GameManager.Instance.ItemDatabase[_storeData.Items[1].ItemID].PicPrefab;
		if (gameObject2 != null)
		{
			gameObject = UnityEngine.Object.Instantiate(gameObject2) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemPackIconAnchorTwo); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(_itemPackTwoScale, _itemPackTwoScale, _itemPackTwoScale);
			gameObject.name = "bundleIcon2";
			if (_storeData.Items[1].Count > 1)
			{
				_itemPackCountTextTwo.Text = "x" + _storeData.Items[1].Count;
			}
		}
		gameObject2 = GameManager.Instance.ItemDatabase[_storeData.Items[2].ItemID].PicPrefab;
		if (gameObject2 != null)
		{
			gameObject = UnityEngine.Object.Instantiate(gameObject2) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemPackIconAnchorThree); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(_itemPackThreeScale, _itemPackThreeScale, _itemPackThreeScale);
			gameObject.name = "bundleIcon3";
			if (_storeData.Items[2].Count > 1)
			{
				_itemPackCountTextThree.Text = "x" + _storeData.Items[2].Count;
			}
		}
	}

	private void SetupBank()
	{
		if (null != _itemData)
		{
			_iapGiftText.Hide(false);
			_iapGiftText.Text = LanguageTextManager.GetString("IDS_IAP_CARD_GIFT");
			if (_storeData.Items.Length != 0)
			{
				if (_storeData.Items.Length == 1)
				{
					_iapGiftButton.controlIsEnabled = true;
					_iapGiftButton.Hide(false);
					_iapGiftButton.scriptWithMethodToInvoke = this;
					_iapGiftButton.methodToInvoke = "ShowIapPackDetail";
					Transform transform = _iapGiftIconAnchor.Find("icon");
					if (null != transform)
					{
						Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
						UnityEngine.Object.Destroy(transform.gameObject);
					}
					ButtonLink component = GetComponent<ButtonLink>();
					component._detailBtn = _iapGiftButton;
					GameObject gameObject = UnityEngine.Object.Instantiate(_itemData.PicPrefab) as GameObject;
					gameObject.name = "icon";
					Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iapGiftIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
					gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
					gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
					string format = string.Empty;
					if (_storeData.IapCost._hcCount > 0)
					{
						format = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_HC");
					}
					else if (_storeData.IapCost._scCount > 0)
					{
						format = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_SC");
					}
					int number = _storeData.IapCost._hcCount + _storeData.IapCost._scCount;
					string splitNumberString = StringUtils.GetSplitNumberString(number);
					_iapCountText.Text = string.Format(format, splitNumberString);
					int bonusAdd = _storeData.IapCost._bonusAdd;
					if (bonusAdd > 0)
					{
						string splitNumberString2 = StringUtils.GetSplitNumberString(_storeData.IapCost._bonusAdd);
						string format2 = LanguageTextManager.GetString("IDS_FREE_IAP");
						_iapBonusText.Text = string.Format(format2, splitNumberString2);
					}
					_detailButton.controlIsEnabled = false;
					_detailButton.Hide(true);
				}
				else if (_storeData.Items.Length == 3)
				{
					PackedSprite componentInChildren = _itemIconAnchor.GetComponentInChildrenU4<PackedSprite>();
					componentInChildren.Hide(true);
					_detailButton.controlIsEnabled = true;
					_detailButton.Hide(false);
					_detailButton.scriptWithMethodToInvoke = this;
					_detailButton.methodToInvoke = "ShowDetail";
					ButtonLink component2 = GetComponent<ButtonLink>();
					component2._detailBtn = _detailButton;
					GameObject gameObject2 = null;
					GameObject gameObject3 = null;
					gameObject3 = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID].PicPrefab;
					if (gameObject3 != null)
					{
						ItemData item = GameManager.Instance.ItemDatabase[_storeData.Items[0].ItemID];
						if (ItemData.GetItemType(item) == ItemData.ItemType.Weapon)
						{
							GameObject gameObject4 = UnityEngine.Object.Instantiate(_itemData.MaskPrefab) as GameObject;
							gameObject4.name = "bundleMark";
							Glu.EngineCompat.EW2U4Parent.Set(gameObject4.transform, _itemPackIconAnchorOne); // PORT (CD-039): Unity 4.2.1 sibling order
							gameObject4.transform.localPosition = new Vector3(0f, 0f, -1.1f);
							gameObject4.transform.localScale = new Vector3(_itemPackOneScale, _itemPackOneScale, _itemPackOneScale);
							gameObject4.GetComponent<PackedSprite>().Color = _itemData._maskColor;
						}
						gameObject2 = UnityEngine.Object.Instantiate(gameObject3) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _itemPackIconAnchorOne); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject2.transform.localPosition = new Vector3(0f, 0f, -1f);
						gameObject2.transform.localScale = new Vector3(_itemPackOneScale, _itemPackOneScale, _itemPackOneScale);
						gameObject2.name = "bundleIcon1";
						if (_storeData.Items[0].Count > 1)
						{
							_itemPackCountTextOne.Text = "x" + _storeData.Items[0].Count;
						}
					}
					gameObject3 = GameManager.Instance.ItemDatabase[_storeData.Items[1].ItemID].PicPrefab;
					if (gameObject3 != null)
					{
						gameObject2 = UnityEngine.Object.Instantiate(gameObject3) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _itemPackIconAnchorTwo); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject2.transform.localPosition = new Vector3(0f, 0f, -1f);
						gameObject2.transform.localScale = new Vector3(_itemPackTwoScale, _itemPackTwoScale, _itemPackTwoScale);
						gameObject2.name = "bundleIcon2";
						if (_storeData.Items[1].Count > 1)
						{
							_itemPackCountTextTwo.Text = "x" + _storeData.Items[1].Count;
						}
					}
					gameObject3 = GameManager.Instance.ItemDatabase[_storeData.Items[2].ItemID].PicPrefab;
					if (gameObject3 != null)
					{
						gameObject2 = UnityEngine.Object.Instantiate(gameObject3) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _itemPackIconAnchorThree); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject2.transform.localPosition = new Vector3(0f, 0f, -1f);
						gameObject2.transform.localScale = new Vector3(_itemPackThreeScale, _itemPackThreeScale, _itemPackThreeScale);
						gameObject2.name = "bundleIcon3";
						if (_storeData.Items[2].Count > 1)
						{
							_itemPackCountTextThree.Text = "x" + _storeData.Items[2].Count;
						}
					}
				}
			}
		}
		else
		{
			string format3 = string.Empty;
			if (_storeData.IapCost._hcCount > 0)
			{
				format3 = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_HC_ANDROID");
			}
			else if (_storeData.IapCost._scCount > 0)
			{
				format3 = LanguageTextManager.GetString("IDS_IAP_CARD_AMOUNT_SC");
			}
			int number2 = _storeData.IapCost._hcCount + _storeData.IapCost._scCount;
			string splitNumberString3 = StringUtils.GetSplitNumberString(number2);
			_iapCountText.Text = string.Format(format3, splitNumberString3);
			int bonusAdd2 = _storeData.IapCost._bonusAdd;
			if (bonusAdd2 > 0)
			{
				string splitNumberString4 = StringUtils.GetSplitNumberString(_storeData.IapCost._bonusAdd);
				string format4 = LanguageTextManager.GetString("IDS_FREE_IAP");
				if (_storeData._id.Equals("iap_hc_1_sub") || _storeData._id.Equals("iap_hc_2_sub") || _storeData._id.Equals("iap_hc_3_sub") || _storeData._id.Equals("iap_hc_4_sub") || _storeData._id.Equals("iap_hc_5_sub") || _storeData._id.Equals("iap_hc_6_sub"))
				{
					_iapBonusText.Text = _storeData._iapCost.Description + " " + LanguageTextManager.GetString("IDS_FREE");
				}
				else
				{
					_iapBonusText.Text = string.Format(format4, splitNumberString4);
				}
			}
			_detailButton.controlIsEnabled = false;
			_detailButton.Hide(true);
		}
		if (_storeData._isJustOneTimeRecommendIap)
		{
		}
		_itemName.Text = LanguageTextManager.GetString(_storeData._displayName);
		_sellPrice.Text = _priceColorTag + IAPManager.Instance.GetProductPriceStr(_storeData.IapCost.IapId);
		_freeText.Text = string.Empty;
		_defIcon.Hide(true);
		_attIcon.Hide(true);
		_itemBasicValue.Text = string.Empty;
		_itemScore.Text = string.Empty;
		_itemCount.Text = string.Empty;
		_itemUsageDes.Text = string.Empty;
		_ownCountText.Text = string.Empty;
	}

	private void ShowIapPackDetail()
	{
		IAPPackDetailController.Instance.ShowIAPPackDetail(_storeData);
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

	public void Buy()
	{
		if (PluginManager.Instance.IsTapJoyOpen())
		{
			return;
		}
		if (TutorialManager.Instance.IsTutorialUI)
		{
			if (TutorialManager.Instance.CurTutorialUIId.Equals("after_buy_110"))
			{
				HomeUIController.Instance.FinishTutorial();
				return;
			}
			if (!_storeData.Id.Equals("potion_hp"))
			{
				return;
			}
		}
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
		{
			if (!ICInAppPurchase.GetInstance().IsTurnedOn())
			{
				string message = LanguageTextManager.GetString("IDS_APP_TEXT1");
				string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, StoreUIController.Instance, "ClosePopup");
				return;
			}
			if (GameManager.Instance.checkIsHCWillFull(_storeData.IapCost._hcCount))
			{
				return;
			}
			Debug.Log("Purcahse: " + _storeData._id);
			if (_storeData._id.Equals("iap_hc_1_sub") || _storeData._id.Equals("iap_hc_2_sub") || _storeData._id.Equals("iap_hc_3_sub") || _storeData._id.Equals("iap_hc_4_sub") || _storeData._id.Equals("iap_hc_5_sub") || _storeData._id.Equals("iap_hc_6_sub"))
			{
				IAPManager.Instance.BuyProduct(_storeData.IapCost.IapId, true);
			}
			else
			{
				IAPManager.Instance.BuyProduct(_storeData.IapCost.IapId);
			}
			bool flag = _storeData.IapCost._hcCount > 0;
			int amount = ((!flag) ? _storeData.IapCost._scCount : _storeData.IapCost._hcCount);
			PluginManager.Instance.trackIAPPurchaseAttempt(PluginManager.HcSource.E_HCS_STORE, flag, _storeData.IapCost.IapId, amount, 0);
		}
		else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_PACK)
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
			if (GameManager.Instance.PlayerProfile.TryApplyCost(cost, "Buy " + _storeData._displayName, "DEBIT_IN_APP_PURCHASE", "Buy " + _storeData._displayName))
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
				string message2 = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
				string buttonText2 = LanguageTextManager.GetString("IDS_BUTTON_OK");
				PopupManager.Instance.ShowGeneralPopup(message2, buttonText2, StoreUIController.Instance, "ClosePopup");
				SoundManager.Instance.PlaySoundEffect("ui_buy_sc");
				if (cost.SoftCurrency <= 0)
				{
					PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_STORE, _storeData.Id, PluginManager.HcConsumeType2.pack, cost.HardCurrency);
				}
				else
				{
					PluginManager.Instance.trackScConsume("Health_Potion_In_Store", cost.SoftCurrency, _storeData.Id);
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
		else
		{
			if (_itemData._nameId == "potion_hp" && _ownCount >= GameManager.Instance.LateGameConst.MAX_HP_POTION_COUNT)
			{
				string format = LanguageTextManager.GetString("IDS_ONLY_BUY");
				string message3 = string.Format(format, GameManager.Instance.LateGameConst.MAX_HP_POTION_COUNT);
				string buttonText3 = LanguageTextManager.GetString("IDS_BUTTON_OK");
				PopupManager.Instance.ShowGeneralPopup(message3, buttonText3, StoreUIController.Instance, "ClosePopup");
				return;
			}
			Cost cost2 = new Cost();
			if (_isSaleOff)
			{
				cost2.HardCurrency = _storeData._saleOffBuyCost.HardCurrency;
			}
			else
			{
				cost2.HardCurrency = _storeData.BuyCost.HardCurrency;
			}
			if (_itemData._nameId == "potion_hp")
			{
				int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
				cost2.SoftCurrency = PotionManager.Instance.GetHpPotionPrice(currentLevel);
				if (_isSaleOff)
				{
					cost2.SoftCurrency = (int)((float)cost2.SoftCurrency * _storeData._saleOff + 0.5f);
				}
			}
			else if (_isSaleOff)
			{
				cost2.SoftCurrency = _storeData._saleOffBuyCost.SoftCurrency;
			}
			else
			{
				cost2.SoftCurrency = _storeData.BuyCost.SoftCurrency;
			}
			if (GameManager.Instance.PlayerProfile.TryApplyCost(cost2, "Buy " + _storeData._displayName, "DEBIT_IN_APP_PURCHASE", "Buy " + _storeData._displayName))
			{
				if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
				{
					ItemInfo info3 = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
					EquipAttList attList2 = GetAttList(_itemData);
					GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(_itemData, info3, attList2, _storeData.Items[0].Count);
					string message4 = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
					string buttonText4 = LanguageTextManager.GetString("IDS_BUTTON_OK");
					PopupManager.Instance.ShowGeneralPopup(message4, buttonText4, StoreUIController.Instance, "ClosePopup");
				}
				else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG)
				{
					ItemInfo info4 = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
					GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(_itemData, info4, _storeData.Items[0].Count);
					StoreUIController.Instance.RefreshOwnCount();
				}
				PopupManager.Instance.ShowShopBuyItemCountPopup(_storeData.Items[0].Count, _buyButton.transform.position);
				SoundManager.Instance.PlaySoundEffect("ui_buy_sc");
				if (TutorialManager.Instance.IsTutorialUI)
				{
					TutorialManager.Instance.ExitTutorialUI("show_store_100");
					TutorialManager.Instance.EnterTutorialUI("after_buy_110");
					HomeUIController.Instance._storeBack.controlIsEnabled = true;
					StoreUIController.Instance.handCtrl.SelectedBtn = HomeUIController.Instance._storeBack.GetComponent<ButtonLink>();
				}
				if (cost2.SoftCurrency <= 0)
				{
					PluginManager.HcConsumeType2 type = PluginManager.HcConsumeType2.element;
					PluginManager.HcConsumeType3 type2 = PluginManager.HcConsumeType3.none;
					if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
					{
						type = PluginManager.HcConsumeType2.equipment;
						type2 = ((_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR) ? PluginManager.HcConsumeType3.armor : PluginManager.HcConsumeType3.weapon);
					}
					else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT)
					{
						type = PluginManager.HcConsumeType2.element;
					}
					else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG)
					{
						type = PluginManager.HcConsumeType2.rage;
					}
					PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_STORE, _storeData.Id, type, type2, cost2.HardCurrency);
				}
				else
				{
					PluginManager.Instance.trackScConsume("Health_Potion_In_Store", cost2.SoftCurrency, _storeData.Id);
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
		HomeUIController.Instance.RefreshInventoryCountText();
	}

	public void ShowDetail()
	{
		if (!PluginManager.Instance.IsTapJoyOpen() && (TutorialManager.Instance.IsTutorialUIFInish || !TutorialManager.Instance.IsTutorialUI))
		{
			if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_PACK || (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_BANK && _storeData.Items.Length == 3))
			{
				ItemPackDetailController.Instance.ShowItemPackDetail(_storeData);
				return;
			}
			PluginManager.Instance.ShowAd(false);
			ItemDetailController.Instance.ShowDetail(_storeData, _itemData, _attList, GetStoreItemScore(_attList, _itemData), ItemDetailController.ItemDetailMode.MODE_STORE, _isSaleOff);
		}
	}

	public void RefreshIAPPrice()
	{
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
		{
			_sellPrice.Text = _priceColorTag + IAPManager.Instance.GetProductPriceStr(_storeData.IapCost.IapId.ToLower());
		}
	}

	public void RefreshOwnCount()
	{
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT)
		{
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(_itemData);
			if (itemInventory != null)
			{
				_ownCount = itemInventory.Amount;
			}
			_ownCountText.Text = LanguageTextManager.GetString("IDS_OWN") + _ownCount;
		}
	}

	private void SetBasicValue()
	{
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
		{
			ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(_itemData._class);
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
			int score = itemInventory.GetScore();
			int storeItemScore = GetStoreItemScore(_attList, _itemData);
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

	public void RefreshBasicValue()
	{
		SetBasicValue();
	}
}
