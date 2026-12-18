using UnityEngine;

public class MBoxItemController : MonoBehaviour
{
	public SpriteBase _attIcon;

	public SpriteBase _defIcon;

	public SpriteText _name;

	public SpriteText _amount;

	public SpriteText _attribute;

	public SpriteText _maxScore;

	public SpriteText _basicScore;

	public Transform _iconAnchor;

	public UIButton _detialButton;

	public SpriteBase _bg;

	public SpriteBase _selectBg;

	private StoreData _data;

	private EW_STORE_ITEM_TYPE _type;

	private ItemData _itemData;

	private EquipAttList _attrList;

	public static Color[] _rareColors = new Color[4]
	{
		new Color(1f, 1f, 1f, 1f),
		new Color(0.16078432f, 0.5137255f, 0.9411765f, 1f),
		new Color(1f, 8f / 15f, 14f / 85f, 1f),
		new Color(0.57254905f, 0.19215687f, 1f, 1f)
	};

	public static Color _itemNameDefaultColor = new Color(1f, 1f, 1f, 1f);

	private void hideAll()
	{
		_attIcon.Hide(true);
		_defIcon.Hide(true);
		_amount.Hide(true);
		_attribute.Hide(true);
		_maxScore.Hide(true);
		_detialButton.Hide(true);
		_detialButton.scriptWithMethodToInvoke = null;
		_basicScore.Hide(true);
	}

	private void Start()
	{
		_detialButton.scriptWithMethodToInvoke = this;
		_detialButton.methodToInvoke = "ShowDetail";
		_detialButton.controlIsEnabled = true;
		setNotSelect();
	}

	private void OnDestroy()
	{
		_data = null;
		_itemData = null;
		_attrList = null;
	}

	public void setSelect(StoreData data)
	{
		if (data == _data)
		{
			_bg.Hide(true);
			_selectBg.Hide(false);
		}
	}

	public void disableButton(bool isDisable)
	{
		_detialButton.controlIsEnabled = !isDisable;
		_detialButton.GetComponent<Collider>().enabled = !isDisable;
	}

	public void setNotSelect()
	{
		_bg.Hide(false);
		_selectBg.Hide(true);
	}

	private void Update()
	{
	}

	private void ShowDetail()
	{
		ItemDetailController.Instance.ShowDetail(_data, _itemData, _attrList, MBoxManager.Instance.GetStoreItemScore(_attrList, _itemData), ItemDetailController.ItemDetailMode.MODE_MBOX, false);
	}

	public void fillData(StoreData data)
	{
		_data = data;
		_itemData = GameManager.Instance.ItemDatabase[_data.Items[0].ItemID];
		_type = MBoxManager.Instance.GetStoreItemType(_data, _itemData);
		_attrList = MBoxManager.Instance.GetAttList(_itemData, _type);
		hideAll();
		setupCommon();
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR || _type == EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
		{
			setupEquipment();
		}
		else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG)
		{
			setupDrug();
		}
		else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_BANK)
		{
			setupIAP();
		}
		else if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT)
		{
			setupElement();
		}
	}

	private void setupCommon()
	{
		Transform transform = _iconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		Transform transform2 = _iconAnchor.Find("mask");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform2.gameObject);
		}
		GameObject gameObject = Object.Instantiate(_data.StoreIcon) as GameObject;
		gameObject.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		_name.Text = LanguageTextManager.GetString(_data._displayName);
		_name.Color = _itemNameDefaultColor;
	}

	private void setupEquipment()
	{
		GameObject gameObject = Object.Instantiate(_itemData.MaskPrefab) as GameObject;
		gameObject.name = "mask";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1.1f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject.GetComponent<PackedSprite>().Color = _itemData._maskColor;
		_maxScore.Hide(false);
		_basicScore.Hide(false);
		_detialButton.Hide(false);
		_attribute.Hide(false);
		if (_type == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR)
		{
			_defIcon.Hide(false);
			ArmorData armorData = (ArmorData)_itemData;
			_name.Color = _rareColors[armorData._rareColor - 1];
		}
		else
		{
			_attIcon.Hide(false);
			WeaponData weaponData = (WeaponData)_itemData;
			_name.Color = _rareColors[weaponData._rareColor - 1];
		}
		_attribute.Text = StringUtils.GetEquipmentForgeStr(_itemData, _attrList);
		_basicScore.Text = MBoxManager.Instance.GetStoreItemScore(_attrList, _itemData).ToString();
		_detialButton.scriptWithMethodToInvoke = this;
		_detialButton.methodToInvoke = "ShowDetail";
		_maxScore.Text = LanguageTextManager.GetString("IDS_MAX") + " " + CraftManager.GetStoreItemMaxValue(_itemData);
	}

	private void setupDrug()
	{
		_amount.Hide(false);
		_amount.Text = "x" + _data.Items[0].Count;
	}

	private void setupElement()
	{
		_amount.Hide(false);
		_amount.Text = "x" + _data.Items[0].Count;
	}

	private void setupIAP()
	{
		_amount.Hide(false);
		if (_data._iapCost._hcCount > 0)
		{
			_amount.Text = string.Format(LanguageTextManager.GetString("IDS_NAME_GEMS"), _data._iapCost._hcCount);
		}
		else
		{
			_amount.Text = string.Format(LanguageTextManager.GetString("IDS_NAME_COINS"), _data._iapCost._scCount);
		}
	}

	public void freeData()
	{
	}
}
