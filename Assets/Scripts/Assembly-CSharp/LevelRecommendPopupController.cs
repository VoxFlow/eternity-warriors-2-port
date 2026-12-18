using UnityEngine;

public class LevelRecommendPopupController : MonoBehaviour
{
	public UIButton _leftButtonUp;

	public UIButton _leftButtonDown;

	public UIButton _rightButton;

	public SpriteBase _attIcon;

	public SpriteBase _defIcon;

	public SpriteText _basicValue;

	public SpriteText _attText;

	public SpriteText _priceText;

	public SpriteText _itemCountText;

	public SpriteText _recommendItemText;

	public SpriteText _descText;

	public Transform _iconAnchor;

	public PromotionUI _promotionUI;

	public SpriteBase _saleOffBg;

	public SpriteBase _saleOffFlash;

	public SpriteText _saleOffText;

	public HandControl handCtrl;

	private void Awake()
	{
		_promotionUI = new PromotionUI(0, 0f, false, _priceText);
		_promotionUI._addtionStr = "# ";
		_promotionUI.addFlag(_saleOffBg);
		_promotionUI._offText = _saleOffText;
		_promotionUI.addFlag(_saleOffFlash);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetupRecommendWeapon(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		string itemID = data.Items[0]._itemID;
		ItemData itemData = GameManager.Instance.ItemDatabase[itemID];
		WeaponData weaponData = (WeaponData)itemData;
		GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
		GameObject gameObject2 = Object.Instantiate(itemData.MaskPrefab) as GameObject;
		gameObject2.GetComponent<PackedSprite>().Color = weaponData._maskColor;
		Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject2.transform.localPosition = new Vector3(0f, 0f, -1f);
		string empty = string.Empty;
		Cost buyCost = data.BuyCost;
		if (buyCost.HardCurrency > 0)
		{
			empty = "# " + buyCost.HardCurrency;
			_promotionUI._originalInt = buyCost.HardCurrency;
		}
		else
		{
			empty = "@ " + buyCost.SoftCurrency;
			_promotionUI._originalInt = buyCost.SoftCurrency;
		}
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
		promotionData.addUI(_promotionUI);
		string basicValue = UiUtils.GetStoreItemScore(data).ToString();
		EquipAttList storeEquipmentAttList = UiUtils.GetStoreEquipmentAttList(data);
		string equipmentForgeStr = StringUtils.GetEquipmentForgeStr(itemData._level, storeEquipmentAttList);
		string recommendItemText = LanguageTextManager.GetString("IDS_RECOMMEND_WEAPON");
		string descText = LanguageTextManager.GetString("IDS_RECOMMEND_WEAPON_ENTER_STAGE");
		Setup(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, true, false, basicValue, equipmentForgeStr, empty, string.Empty, recommendItemText, descText, gameObject);
	}

	public void SetupRecommendArmor(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		string itemID = data.Items[0]._itemID;
		ItemData itemData = GameManager.Instance.ItemDatabase[itemID];
		ArmorData armorData = (ArmorData)itemData;
		GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
		GameObject gameObject2 = Object.Instantiate(itemData.MaskPrefab) as GameObject;
		gameObject2.GetComponent<PackedSprite>().Color = armorData._maskColor;
		Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject2.transform.localPosition = new Vector3(0f, 0f, -1f);
		string empty = string.Empty;
		Cost buyCost = data.BuyCost;
		empty = ((buyCost.HardCurrency <= 0) ? ("@ " + buyCost.SoftCurrency) : ("# " + buyCost.HardCurrency));
		string basicValue = UiUtils.GetStoreItemScore(data).ToString();
		EquipAttList storeEquipmentAttList = UiUtils.GetStoreEquipmentAttList(data);
		string equipmentForgeStr = StringUtils.GetEquipmentForgeStr(itemData._level, storeEquipmentAttList);
		string recommendItemText = LanguageTextManager.GetString(itemData._displayName);
		string descText = LanguageTextManager.GetString("IDS_RECOMMEND_ARMOR_LEAVE_STAGE");
		Setup(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, false, true, basicValue, equipmentForgeStr, empty, string.Empty, recommendItemText, descText, gameObject);
	}

	public void SetupRecommendHp(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		GameObject icon = Object.Instantiate(data.StoreIcon) as GameObject;
		string empty = string.Empty;
		int drugCount = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0);
		int num = GameManager.Instance.LateGameConst.hpPotionRecommendLine - drugCount;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		int hpPotionPrice = PotionManager.Instance.GetHpPotionPrice(currentLevel);
		int num2 = num * hpPotionPrice;
		string itemCountText = "x " + num;
		empty = "@ " + num2;
		string recommendItemText = LanguageTextManager.GetString(data._displayName);
		string descText = LanguageTextManager.GetString("IDS_RECOMMEND_HP_LEAVE_STAGE");
		Setup(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, false, false, string.Empty, string.Empty, empty, itemCountText, recommendItemText, descText, icon);
	}

	public void SetupRecommendRage(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, StoreData data)
	{
		GameObject icon = Object.Instantiate(data.StoreIcon) as GameObject;
		string empty = string.Empty;
		Cost buyCost = data.BuyCost;
		empty = ((buyCost.HardCurrency <= 0) ? ("@ " + buyCost.SoftCurrency) : ("# " + buyCost.HardCurrency));
		string itemCountText = "x " + data.Items[0].Count;
		string recommendItemText = LanguageTextManager.GetString(data._displayName);
		string descText = LanguageTextManager.GetString("IDS_RECOMMEND_RP_LEAVE_STAGE");
		Setup(leftButtonUpConfig, leftButtonDownConfig, rightButtonConfig, false, false, string.Empty, string.Empty, empty, itemCountText, recommendItemText, descText, icon);
	}

	public void Setup(ButtonConfig leftButtonUpConfig, ButtonConfig leftButtonDownConfig, ButtonConfig rightButtonConfig, bool showAttIcon, bool showDefIcon, string basicValue, string attText, string priceText, string itemCountText, string recommendItemText, string descText, GameObject icon)
	{
		ConfigButton(_leftButtonUp, leftButtonUpConfig);
		ConfigButton(_leftButtonDown, leftButtonDownConfig);
		ConfigButton(_rightButton, rightButtonConfig);
		_rightButton.controlIsEnabled = true;
		_attIcon.Hide(!showAttIcon);
		_defIcon.Hide(!showDefIcon);
		_basicValue.Text = basicValue;
		_attText.Text = attText;
		if (!showAttIcon)
		{
			_saleOffBg.Hide(true);
			_saleOffFlash.Hide(true);
			_saleOffText.Hide(true);
			_priceText.Text = priceText;
		}
		_itemCountText.Text = itemCountText;
		_recommendItemText.Text = recommendItemText;
		_descText.Text = descText;
		Transform transform = _iconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
		}
		if (null != icon)
		{
			icon.name = "icon";
			Transform transform2 = icon.transform;
			Glu.EngineCompat.EW2U4Parent.Set(transform2, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			transform2.localPosition = new Vector3(0f, -1f);
		}
	}

	public void close()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
		promotionData.removeUI(_promotionUI);
	}

	public void DisableRightButton()
	{
		_rightButton.controlIsEnabled = false;
	}

	private void ConfigButton(UIButton button, ButtonConfig config)
	{
		if (config != null)
		{
			button.controlIsEnabled = true;
			button.Hide(false);
			button.scriptWithMethodToInvoke = config.script;
			button.methodToInvoke = config._method;
			button.Text = config._text;
		}
		else
		{
			button.controlIsEnabled = false;
			button.Hide(true);
		}
	}
}
