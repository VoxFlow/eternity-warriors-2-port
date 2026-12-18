using UnityEngine;

public class IAPPackDetailController : MonoBehaviour
{
	private static IAPPackDetailController _instance;

	public UIPanel _panel;

	public UIButton _okButton;

	public PackedSprite _attIcon;

	public PackedSprite _defIcon;

	public Transform _extraItemIconAnchor;

	public SpriteText _basicValue;

	public SpriteText _maxValue;

	public SpriteText _attDescText;

	public SpriteText _extraItemCount;

	public Transform _iapItemIconAnchor;

	public SpriteText _iapCurrencyCount;

	public SpriteText _iapCurrencyExtraCount;

	public SpriteText _iapItemCount;

	public PackedSprite _saleOffBg;

	public SpriteText _saleOffNumber;

	public SpriteText _saleOffText;

	public SpriteText _titleText;

	public SpriteText _descText;

	public HandControl handCtrl;

	private HandControl _lastHandCtrl;

	public static IAPPackDetailController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void ShowIAPPackDetail(StoreData data)
	{
		FillData(data);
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
		_panel.BringIn();
		HomeUIController.Instance.isShowingIAPPackDetails = true;
	}

	public void CloseIAPPackDetail()
	{
		if (_lastHandCtrl != null)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = _lastHandCtrl;
			_lastHandCtrl = null;
		}
		_panel.Dismiss();
		HomeUIController.Instance.isShowingIAPPackDetails = false;
	}

	private void FillData(StoreData data)
	{
		_titleText.Text = LanguageTextManager.GetString(data._displayName);
		SetupIAPItem(data);
		SetupExtraItem(data);
		SetupSaleOff(data);
		_okButton.Text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		_okButton.scriptWithMethodToInvoke = this;
		_okButton.methodToInvoke = "CloseIAPPackDetail";
	}

	private void SetupIAPItem(StoreData data)
	{
		Transform transform = _iapItemIconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
		}
		GameObject gameObject = Object.Instantiate(data.StoreIcon) as GameObject;
		gameObject.name = "icon";
		Transform transform2 = gameObject.transform;
		Glu.EngineCompat.EW2U4Parent.Set(transform2, _iapItemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		transform2.localPosition = new Vector3(0f, 0f, -1f);
		string format = string.Empty;
		if (data.IapCost._hcCount > 0)
		{
			format = LanguageTextManager.GetString("IDS_NAME_GEMS");
		}
		else if (data.IapCost._scCount > 0)
		{
			format = LanguageTextManager.GetString("IDS_NAME_COINS");
		}
		int number = data.IapCost._hcCount + data.IapCost._scCount;
		string splitNumberString = StringUtils.GetSplitNumberString(number);
		_iapCurrencyCount.Text = string.Format(format, splitNumberString);
		int bonusAdd = data.IapCost._bonusAdd;
		if (bonusAdd > 0)
		{
			string splitNumberString2 = StringUtils.GetSplitNumberString(data.IapCost._bonusAdd);
			string format2 = LanguageTextManager.GetString("IDS_FREE_IAP");
			_iapCurrencyExtraCount.Text = string.Format(format2, splitNumberString2);
		}
	}

	private void SetupExtraItem(StoreData data)
	{
		string itemID = data.Items[0].ItemID;
		ItemData itemData = GameManager.Instance.ItemDatabase[itemID];
		ItemData.ItemType itemType = ItemData.GetItemType(itemData);
		if (itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon)
		{
			Transform transform = _extraItemIconAnchor.Find("icon");
			if (null != transform)
			{
				Object.Destroy(transform.gameObject);
			}
			GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
			gameObject.name = "icon";
			Transform transform2 = gameObject.transform;
			GameObject gameObject2 = Object.Instantiate(itemData.MaskPrefab) as GameObject;
			Transform transform3 = gameObject2.transform;
			gameObject2.GetComponent<PackedSprite>().Color = itemData._maskColor;
			Glu.EngineCompat.EW2U4Parent.Set(transform3, transform2); // PORT (CD-039): Unity 4.2.1 sibling order
			transform3.localPosition = new Vector3(0f, 0f, -1f);
			Glu.EngineCompat.EW2U4Parent.Set(transform2, _extraItemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			transform2.localPosition = new Vector3(0f, 0f, -1f);
			EquipAttList attList = UiUtils.GetAttList(itemData);
			if (itemType == ItemData.ItemType.Weapon)
			{
				_attIcon.Hide(false);
				_defIcon.Hide(true);
				_attDescText.Text = StringUtils.GetEquipmentForgeStr(itemData._level, attList);
			}
			else
			{
				_attIcon.Hide(true);
				_defIcon.Hide(false);
				_attDescText.Text = StringUtils.GetArmorAttributeStr(itemData._level, attList);
			}
			_basicValue.Text = UiUtils.GetStoreItemScore(itemData).ToString();
			_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetStoreItemMaxValue(itemData);
			_descText.Text = GameManager.Instance.GetSpecialEquipmentDesc(itemID);
		}
	}

	private void SetupSaleOff(StoreData data)
	{
		if (UiUtils.IsStoreItemOnSale(data))
		{
			_saleOffBg.Hide(false);
			_saleOffNumber.Hide(false);
			_saleOffNumber.Text = (int)((data._saleOff + 0.0001f) * 100f) + "%";
			_saleOffText.Hide(false);
			_saleOffText.Text = LanguageTextManager.GetString("IDS_SALE_OFF");
		}
		else
		{
			_saleOffBg.Hide(true);
			_saleOffNumber.Hide(true);
			_saleOffText.Hide(true);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
