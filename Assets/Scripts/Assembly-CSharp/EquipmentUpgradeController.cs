using System.Collections;
using UnityEngine;

public class EquipmentUpgradeController : MonoBehaviour
{
	public UIPanel _itemPanel;

	public UIPanel _elementPanel;

	public ParticleSystem _flashEffect;

	public float _panelAnimationTime;

	public float _flashEffectTime;

	public Transform _itemCardIconAnchor;

	public Transform _elementCardIconAnchor;

	public SpriteText _successNumber;

	public SpriteBase _itemAttIcon;

	public SpriteBase _itemDefIcon;

	public SpriteText _baseValue;

	public SpriteText _itemDesc;

	public SpriteText _itemCountText;

	public SpriteText _elementCountText;

	public UIButton _buyMoreElementButton;

	public SpriteText _buyMoreElementButtonText;

	public SpriteText _elementLackCountText;

	public SpriteText _elementHcCostText;

	public SpriteText _elementLackDescText;

	public UIButton _upgradeButton;

	public SpriteText _upgradeButtonText;

	public SpriteText _upgradeCostText;

	public SpriteText _itemUpgradeText;

	public SpriteText _elementUpgradeTip;

	public SpriteText _addValue;

	public PackedSprite _upgradeSaleOffBgSc;

	public PackedSprite _upgradeSaleOffFlashSc;

	public SpriteText _upgradeSaleOffTextSc;

	public UIButton _upgradeHcButton;

	public SpriteText _upgradeHcButtonText;

	public SpriteText _upgradeHcCostText;

	public PackedSprite _upgradeSaleOffBgHc;

	public PackedSprite _upgradeSaleOffFlashHc;

	public SpriteText _upgradeSaleOffTextHc;

	public SpriteText _titleText;

	public SpriteText _successRateText1;

	public SpriteText _successRateText2;

	private PromotionUI _promotionSc;

	private PromotionUI _promotionHc;

	public UIButton _backButton;

	private float _oldButtonZ;

	private bool _forceSuccess;

	private int _cost = 5000;

	private int _elementCost = 1;

	private int _elementLevel = 1;

	private int _addSuccessRateHcToCost;

	private int _elementToBuy;

	private bool _blockInput;

	private ItemData.ItemType _upgradeItemType;

	public GameObject[] _elementIconPrefab;

	public GameObject _dustIconPrefab;

	private bool _isDragonEquipment;

	private ItemInventory _upgradeItemInventory;

	public HandControl handCtrl;

	private static EquipmentUpgradeController _instance;

	public static EquipmentUpgradeController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(EquipmentUpgradeController)) as EquipmentUpgradeController;
			}
			return _instance;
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

	private void OnDestroy()
	{
		_instance = null;
	}

	public void TutorialDisableButton()
	{
		_upgradeHcButton.controlIsEnabled = false;
		_backButton.controlIsEnabled = false;
		handCtrl.SelectedBtn = _upgradeButton.GetComponent<ButtonLink>();
	}

	public void TutorialEnableButton()
	{
		_upgradeHcButton.controlIsEnabled = true;
		_backButton.controlIsEnabled = true;
	}

	public void HideItems(bool hide)
	{
		_elementCountText.Hide(hide);
		_elementLackCountText.Hide(hide);
		_elementLackDescText.Hide(hide);
		hideUpgradeButtonSc(hide);
		hideUpgradeButtonHc(hide);
		if (TutorialManager.Instance.IsTutorialUI)
		{
			_backButton.controlIsEnabled = false;
		}
		else
		{
			_backButton.controlIsEnabled = !hide;
		}
	}

	private void Start()
	{
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "BackToInventory";
	}

	private void Awake()
	{
		_oldButtonZ = _upgradeButton.transform.localPosition.z;
		_promotionHc = new PromotionUI(0, 0f, false, _upgradeHcCostText);
		_promotionSc = new PromotionUI(0, 0f, false, _upgradeCostText);
		_promotionHc._addtionStr = "# ";
		_promotionSc._addtionStr = "@ ";
		_promotionSc.addFlag(_upgradeSaleOffBgSc);
		_promotionSc._offText = _upgradeSaleOffTextSc;
		_promotionSc.addFlag(_upgradeSaleOffFlashSc);
		_promotionHc.addFlag(_upgradeSaleOffBgHc);
		_promotionHc._offText = _upgradeSaleOffTextHc;
		_promotionHc.addFlag(_upgradeSaleOffFlashHc);
	}

	private void Update()
	{
		_buyMoreElementButton.SetSize(_buyMoreElementButton.width, _buyMoreElementButton.height);
		_upgradeSaleOffFlashHc.SetColor(_upgradeSaleOffFlashHc.Color);
		_upgradeSaleOffFlashSc.SetColor(_upgradeSaleOffFlashSc.Color);
	}

	private void hideUpgradeButtonSc(bool isHide)
	{
		Vector3 localPosition = _upgradeButton.transform.localPosition;
		_upgradeButton.transform.localPosition = new Vector3(localPosition.x, localPosition.y, (!isHide) ? _oldButtonZ : (_oldButtonZ - 200f));
	}

	private void hideUpgradeButtonHc(bool isHide)
	{
		Vector3 localPosition = _upgradeHcButton.transform.localPosition;
		_upgradeHcButton.transform.localPosition = new Vector3(localPosition.x, localPosition.y, (!isHide) ? _oldButtonZ : (_oldButtonZ - 200f));
	}

	public void SetupPanel()
	{
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		ResetItems();
		SetupItemCard();
		SetupElementCard();
		SetupUpgradeButton();
		SetupSuccessDetail();
		ReCheckStates();
		SetupTitleAndText();
	}

	public void ResetItems()
	{
		_itemPanel.Dismiss();
		_elementPanel.Dismiss();
		HideItems(false);
	}

	private void SetupTitleAndText()
	{
		_titleText.Text = LanguageTextManager.GetString("IDS_UPGRADE");
		_successRateText1.Text = LanguageTextManager.GetString("IDS_SUCCESS_RATE");
		if (_upgradeItemType == ItemData.ItemType.Element)
		{
			_successRateText2.Text = LanguageTextManager.GetString("IDS_SUCCESS_RATE");
		}
		else
		{
			_successRateText2.Text = LanguageTextManager.GetString("IDS_SUCCESS_RATE");
		}
	}

	private void SetupItemCard()
	{
		_upgradeItemInventory = InventoryController.Instance.SelectItemInventory;
		ItemData itemData = InventoryController.Instance.SelectItemInventory.ItemData;
		_upgradeItemType = ItemData.GetItemType(itemData);
		if (_upgradeItemType == ItemData.ItemType.Armor || _upgradeItemType == ItemData.ItemType.Weapon)
		{
			SetupItemCardEquipment();
		}
		else if (_upgradeItemType == ItemData.ItemType.Element)
		{
			SetupItemCardElement();
		}
	}

	private void SetupItemCardElement()
	{
		_isDragonEquipment = false;
		ItemData itemData = InventoryController.Instance.SelectItemInventory.ItemData;
		ElementConstructionData elementConstructionData = CraftManager.GetElementConstructionData(itemData._nameId);
		_elementCost = elementConstructionData._elementCount1 + elementConstructionData._elementCount2;
		_itemCountText.Text = string.Empty;
		int num = elementConstructionData._elementCount1 + elementConstructionData._elementCount2;
		string format = LanguageTextManager.GetString("IDS_ELEMENT_UPGRADE_BEFORE");
		_elementUpgradeTip.Text = string.Format(format, num, 1);
		if (GameManager.Instance.IsUpgradeItemScOnSale())
		{
			_cost = (int)(GameManager.Instance.LateGameConst._upgradeItemSalePercent_Sc * (float)elementConstructionData._scCost + 0.5f);
		}
		else
		{
			_cost = elementConstructionData._scCost;
		}
		_elementLevel = itemData._level;
		if (GameManager.Instance.IsUpgradeItemHcOnSale())
		{
			_addSuccessRateHcToCost = (int)((float)elementConstructionData._hcCost * GameManager.Instance.LateGameConst._upgradeItemSalePercent_Hc + 0.5f);
		}
		else
		{
			_addSuccessRateHcToCost = elementConstructionData._hcCost;
		}
		_baseValue.Text = string.Empty;
		_itemDesc.Text = string.Empty;
		_addValue.Text = string.Empty;
		if (LanguageTextManager.CurSystemLang == "de")
		{
			_itemUpgradeText.Text = LanguageTextManager.GetString(itemData._displayName) + " " + LanguageTextManager.GetString("IDS_UPGRADE");
		}
		else
		{
			_itemUpgradeText.Text = LanguageTextManager.GetString("IDS_UPGRADE") + " " + LanguageTextManager.GetString(itemData._displayName);
		}
		_itemAttIcon.Hide(true);
		_itemDefIcon.Hide(true);
		Transform transform = _itemCardIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		Transform transform2 = _itemCardIconAnchor.Find("mask");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform2.gameObject);
		}
		if (null != itemData.PicPrefab)
		{
			GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemCardIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.name = "icon";
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	private void SetupItemCardEquipment()
	{
		_elementUpgradeTip.Text = string.Empty;
		ItemData itemData = InventoryController.Instance.SelectItemInventory.ItemData;
		ItemInfo itemInfo = InventoryController.Instance.SelectItemInventory.ItemInfo;
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemInfo);
		EquipAttList equipAttList = InventoryController.Instance.SelectItemInventory.EquipAttList;
		int num = 1;
		bool flag = false;
		if (_upgradeItemType == ItemData.ItemType.Weapon)
		{
			WeaponData weaponData = (WeaponData)itemData;
			num = weaponData._rareColor;
			_isDragonEquipment = weaponData._isDragon;
			flag = true;
		}
		else
		{
			ArmorData armorData = (ArmorData)itemData;
			_isDragonEquipment = armorData._isDragon;
			num = armorData._rareColor;
		}
		if (!_isDragonEquipment)
		{
			ForgeCostData forgeCost = CraftManager.GetForgeCost(itemInventory.GetForgedTime() + 1, flag);
			_elementCost = forgeCost._elementCost;
			_itemCountText.Text = string.Empty;
			Cost cost = null;
			cost = ((!flag) ? GameManager.Instance.ArmorEquipmentUpdateCostDataBase.GetCostData(itemData._level, num, itemInventory.GetForgedTime()) : GameManager.Instance.EquipmentUpdateCostDataBase.GetCostData(itemData._level, num, itemInventory.GetForgedTime()));
			if (GameManager.Instance.IsUpgradeItemScOnSale())
			{
				_cost = (int)((float)cost.SoftCurrency * GameManager.Instance.LateGameConst._upgradeItemSalePercent_Sc + 0.5f);
			}
			else
			{
				_cost = cost.SoftCurrency;
			}
			_elementLevel = itemData._level;
			if (GameManager.Instance.IsUpgradeItemHcOnSale())
			{
				_addSuccessRateHcToCost = (int)((float)cost.HardCurrency * GameManager.Instance.LateGameConst._upgradeItemSalePercent_Hc + 0.5f);
			}
			else
			{
				_addSuccessRateHcToCost = cost.HardCurrency;
			}
		}
		else
		{
			DragonEquipmentUpgradeCostData dragonEquipmentUpgradeCostData = GameManager.Instance.GetDragonEquipmentUpgradeCostData(itemInventory.GetForgedTime(), flag);
			_itemCountText.Text = string.Empty;
			_elementCost = dragonEquipmentUpgradeCostData.ElementCost;
			if (GameManager.Instance.IsUpgradeItemScOnSale())
			{
				_cost = (int)((float)dragonEquipmentUpgradeCostData.Price.SoftCurrency * GameManager.Instance.LateGameConst._upgradeItemSalePercent_Sc + 0.5f);
			}
			else
			{
				_cost = dragonEquipmentUpgradeCostData.Price.SoftCurrency;
			}
			_elementLevel = dragonEquipmentUpgradeCostData._elementLevel;
			if (GameManager.Instance.IsUpgradeItemHcOnSale())
			{
				_addSuccessRateHcToCost = (int)((float)dragonEquipmentUpgradeCostData.Price.HardCurrency * GameManager.Instance.LateGameConst._upgradeItemSalePercent_Hc + 0.5f);
			}
			else
			{
				_addSuccessRateHcToCost = dragonEquipmentUpgradeCostData.Price.HardCurrency;
			}
		}
		int score = itemInventory.GetScore();
		_baseValue.Text = score.ToString();
		int num2 = 0;
		num2 = (int)(equipAttList._equipAttributes[0].HitValues * CraftManager.GetForgeEffect(itemInventory.GetForgedTime() + 1, flag, _isDragonEquipment) + CraftManager.GetForgeExtraAttack(itemInventory.GetForgedTime() + 1, flag, _isDragonEquipment));
		int min = 0;
		int max = 0;
		if (CraftManager.GetForgeHasNewAttribute(itemInventory.GetForgedTime() + 1, flag, _isDragonEquipment))
		{
			if (flag)
			{
				CraftManager.GetWeaponUpgradeAttRange(itemData._level, _isDragonEquipment, out min, out max);
			}
			else
			{
				CraftManager.GetArmorUpgradeAttRange(itemData._level, _isDragonEquipment, out min, out max);
			}
		}
		min += num2;
		max += num2;
		_addValue.Text = "+ " + min + "-" + max;
		int level = itemData._level;
		string text = StringUtils.GetEquipmentForgeStr(level, equipAttList);
		if (!flag)
		{
			text = StringUtils.GetArmorAttributeStr(level, equipAttList);
		}
		_itemDesc.Text = text;
		if (LanguageTextManager.CurSystemLang == "de")
		{
			_itemUpgradeText.Text = LanguageTextManager.GetString(itemData._displayName) + " " + LanguageTextManager.GetString("IDS_UPGRADE");
		}
		else
		{
			_itemUpgradeText.Text = LanguageTextManager.GetString("IDS_UPGRADE") + " " + LanguageTextManager.GetString(itemData._displayName);
		}
		switch (ItemData.GetItemType(itemData))
		{
		case ItemData.ItemType.Weapon:
			_itemAttIcon.Hide(false);
			_itemDefIcon.Hide(true);
			break;
		case ItemData.ItemType.Armor:
			_itemAttIcon.Hide(true);
			_itemDefIcon.Hide(false);
			break;
		}
		Transform transform = _itemCardIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		Transform transform2 = _itemCardIconAnchor.Find("mask");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform2.gameObject);
		}
		if (null != itemData.PicPrefab)
		{
			GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _itemCardIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.transform.name = "icon";
		}
		if (null != itemData.MaskPrefab)
		{
			GameObject gameObject2 = Object.Instantiate(itemData.MaskPrefab) as GameObject;
			gameObject2.name = "mask";
			Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _itemCardIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject2.transform.localPosition = new Vector3(0f, 0f, -1.1f);
			gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject2.GetComponent<PackedSprite>().Color = itemData._maskColor;
		}
	}

	private void SetupElementCard()
	{
		ItemData itemData = null;
		itemData = GameManager.Instance.GetElementData(_elementLevel);
		if (_upgradeItemType == ItemData.ItemType.Element)
		{
			_elementCountText.Text = string.Empty;
		}
		else if (_upgradeItemType == ItemData.ItemType.Armor || _upgradeItemType == ItemData.ItemType.Weapon)
		{
			_elementCountText.Text = string.Empty;
		}
		Transform transform = _elementCardIconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
			transform = null;
		}
		GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _elementCardIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.name = "icon";
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	private void SetupUpgradeButton()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_equipment_discount_hc");
		PromotionData promotionData2 = PromotionManager.Instance.getPromotionData("Upgrade_equipment_discount_sc");
		_upgradeButtonText.Text = LanguageTextManager.GetString("IDS_BUTTON_UPGRADE");
		_promotionSc._originalInt = _cost;
		promotionData2.addUI(_promotionSc);
		_upgradeHcButtonText.Text = LanguageTextManager.GetString("IDS_BUTTON_UPGRADE");
		_promotionHc._originalInt = _addSuccessRateHcToCost;
		promotionData.addUI(_promotionHc);
	}

	private void SetupSuccessDetail()
	{
		ItemInfo itemInfo = InventoryController.Instance.SelectItemInventory.ItemInfo;
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemInfo);
		if (_upgradeItemType == ItemData.ItemType.Weapon || _upgradeItemType == ItemData.ItemType.Armor)
		{
			if (!_isDragonEquipment)
			{
				int num = (int)(CraftManager.GetForgeCost(itemInventory.GetForgedTime() + 1, _upgradeItemType == ItemData.ItemType.Weapon)._successRate * 100f + 0.001f);
				_successNumber.Text = num + "%";
				return;
			}
			bool isWeapon = false;
			if (_upgradeItemType == ItemData.ItemType.Weapon)
			{
				isWeapon = true;
			}
			int num2 = (int)(GameManager.Instance.GetDragonEquipmentUpgradeCostData(itemInventory.GetForgedTime(), isWeapon).SuccessRate * 100f + 0.001f);
			_successNumber.Text = num2 + "%";
		}
		else
		{
			ItemData itemData = InventoryController.Instance.SelectItemInventory.ItemData;
			ElementConstructionData elementConstructionData = CraftManager.GetElementConstructionData(itemData._nameId);
			int num3 = (int)(elementConstructionData._successRate * 100f + 0.001f);
			_successNumber.Text = num3 + "%";
		}
	}

	private void BackToInventory()
	{
		FinishTutorialUpgradeFail();
		HomeUIController.Instance.DoGoToInventory();
		SoundManager.Instance.PlaySoundEffect("ui_button_back");
	}

	private bool ElementIsEnough()
	{
		int num = 0;
		num = GameManager.Instance.PlayerProfile.PlayerInventory.GetElementCount(_elementLevel);
		if (_upgradeItemType == ItemData.ItemType.Weapon || _upgradeItemType == ItemData.ItemType.Armor)
		{
			_elementLackCountText.Text = num + "/" + _elementCost;
			if (num >= _elementCost)
			{
				_elementLackDescText.Hide(true);
				_elementLackCountText.Color = Color.green;
				_elementToBuy = 0;
				return true;
			}
			_elementLackDescText.Hide(false);
			string format = LanguageTextManager.GetString("IDS_UPGRADE_ELEMENT_PROMPT");
			_elementLackDescText.Text = string.Format(format, (_elementCost - num).ToString());
			_elementLackDescText.Color = Color.red;
			_elementLackCountText.Color = Color.red;
			_elementToBuy = _elementCost - num;
			return false;
		}
		if (_upgradeItemType == ItemData.ItemType.Element)
		{
			_elementLackDescText.Hide(true);
			_elementLackCountText.Text = string.Empty;
			_elementCountText.Color = Color.green;
			_elementToBuy = 0;
			return true;
		}
		return false;
	}

	private bool MoneyIsEnough()
	{
		int currentSoftCurrency = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
		int num = _cost;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_equipment_discount_sc");
		if (promotionData.isInTime())
		{
			num = promotionData.scaleInt(num);
		}
		if (currentSoftCurrency >= num)
		{
			return true;
		}
		return false;
	}

	public void FinishTutorialUpgradeFail()
	{
		if (TutorialManager.Instance.IsTutorialUpgradeFail && !TutorialManager.Instance.IsTutorialUpgradeFailFinish)
		{
			TutorialManager.Instance.ExitTutorialUI("upgradeFail_20");
			TutorialManager.Instance.IsTutorialUpgradeFailFinish = true;
			TutorialManager.Instance.IsTutorialUpgradeFail = false;
		}
	}

	private void ReCheckStates()
	{
		if (!ElementIsEnough())
		{
			_buyMoreElementButton.Hide(false);
			_buyMoreElementButtonText.Hide(false);
			_buyMoreElementButton.controlIsEnabled = true;
			_buyMoreElementButton.scriptWithMethodToInvoke = this;
			_buyMoreElementButton.methodToInvoke = "BuyElement";
			_buyMoreElementButtonText.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
			_elementHcCostText.Hide(false);
			int num = 0;
			num = GameManager.Instance.GetElementHcPrice(_elementLevel);
			int num2 = num * _elementToBuy;
			_elementHcCostText.Text = "#" + num2;
			handCtrl.SelectedBtn = _buyMoreElementButton.GetComponent<ButtonLink>();
			_upgradeButton.controlIsEnabled = false;
			_upgradeHcButton.controlIsEnabled = false;
			_upgradeHcButton.scriptWithMethodToInvoke = this;
			_upgradeHcButton.methodToInvoke = "UpgradeWithHc";
		}
		else
		{
			_buyMoreElementButton.Hide(true);
			_buyMoreElementButtonText.Hide(true);
			_buyMoreElementButton.controlIsEnabled = false;
			_elementHcCostText.Hide(true);
			_upgradeButton.controlIsEnabled = true;
			_upgradeButton.scriptWithMethodToInvoke = this;
			_upgradeButton.methodToInvoke = "UpgradeWithSc";
			_upgradeHcButton.controlIsEnabled = true;
			_upgradeHcButton.scriptWithMethodToInvoke = this;
			_upgradeHcButton.methodToInvoke = "UpgradeWithHc";
			handCtrl.SelectedBtn = _upgradeHcButton.GetComponent<ButtonLink>();
			if (TutorialManager.Instance.IsTutorialUI)
			{
				_upgradeHcButton.controlIsEnabled = false;
			}
		}
	}

	public void Upgrade()
	{
		HomeUIController.Instance.isShowingEquipmentUpgrade = false;
		if (_upgradeItemInventory == InventoryController.Instance.SelectItemInventory)
		{
			HideItems(true);
			StartCoroutine(StartUpgradeProcess());
		}
	}

	public IEnumerator StartUpgradeProcess()
	{
		yield return StartCoroutine(StartUpgradeAnimation());
		if (_upgradeItemType == ItemData.ItemType.Armor || _upgradeItemType == ItemData.ItemType.Weapon)
		{
			UpgradeWeaponOrArmor();
		}
		else if (_upgradeItemType == ItemData.ItemType.Element)
		{
			UpgradeElement();
		}
	}

	private void UpgradeElement()
	{
		ItemData itemData = InventoryController.Instance.SelectItemInventory.ItemData;
		ElementConstructionData elementConstructionData = CraftManager.GetElementConstructionData(itemData._nameId);
		string targetElementId = elementConstructionData._targetElementId;
		ElementData elementData = (ElementData)GameManager.Instance.ItemDatabase[targetElementId];
		int level = itemData._level;
		bool flag = false;
		if (_forceSuccess || RollUtility.IsHit(elementConstructionData._successRate))
		{
			flag = true;
		}
		if (_upgradeItemInventory != InventoryController.Instance.SelectItemInventory)
		{
			flag = false;
		}
		if (_forceSuccess)
		{
			GWalletHelper.SubtractCurrency(_addSuccessRateHcToCost, "DEBIT_IN_APP_PURCHASE", itemData._nameId + "Upgrade");
			PluginManager.Instance.trackUpgradeItem(true, true, false, _addSuccessRateHcToCost, itemData._nameId, level, _upgradeItemType);
		}
		else
		{
			GWalletHelper.SubtractSoftCurrency(_cost, "DEBIT_SC", "EW2_" + itemData._nameId + "Upgrade");
			GameManager.Instance.PlayerProfile.AddSoftCurrency(-_cost);
			PluginManager.Instance.trackScConsume("Upgrade", _cost);
			PluginManager.Instance.trackUpgradeItem(flag, false, false, _cost, itemData._nameId, level, _upgradeItemType);
		}
		GameManager.Instance.PlayerProfile.PlayerInventory.ChangeElementCount(_elementLevel, -_elementCost);
		InventoryController.Instance.RefreshCountInfo();
		StoreUIController.Instance.RefreshOwnCount();
		GameObject icon = null;
		if (flag)
		{
			if (null != elementData.PicPrefab)
			{
				icon = Object.Instantiate(elementData.PicPrefab) as GameObject;
			}
		}
		else
		{
			icon = Object.Instantiate(_dustIconPrefab) as GameObject;
		}
		if (flag)
		{
			GameManager.Instance.PlayerProfile.PlayerInventory.ChangeElementCount(elementData._level, 1);
		}
		EquipmentUpgradeSuccessUIController.Instance.SetupItem(_upgradeItemType, itemData._displayName, 0, 0, string.Empty, string.Empty, icon, null, false, flag);
		HomeUIController.Instance.GoToEquipmentUpgradeSuccess();
	}

	private void UpgradeWeaponOrArmor()
	{
		if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
		{
			_forceSuccess = true;
		}
		ItemData itemData = InventoryController.Instance.SelectItemInventory.ItemData;
		EquipAttList equipAttList = InventoryController.Instance.SelectItemInventory.EquipAttList;
		ItemInfo itemInfo = InventoryController.Instance.SelectItemInventory.ItemInfo;
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemInfo);
		EquipAttributes equipAttributes = null;
		bool flag = false;
		bool isDragon = false;
		switch (ItemData.GetItemType(itemData))
		{
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)itemData;
			equipAttributes = CraftManager.GenerateWeaponCraft(itemData._level, null, weaponData._isDragon);
			isDragon = weaponData._isDragon;
			flag = true;
			break;
		}
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)itemData;
			equipAttributes = CraftManager.GenerateArmorUpgradeCraft(itemData._level, armorData._isDragon);
			isDragon = armorData._isDragon;
			break;
		}
		}
		bool flag2 = false;
		if (_forceSuccess)
		{
			flag2 = true;
		}
		else
		{
			float num = 0f;
			if (!_isDragonEquipment)
			{
				num = CraftManager.GetForgeCost(itemInventory.GetForgedTime() + 1, flag)._successRate;
			}
			else
			{
				DragonEquipmentUpgradeCostData dragonEquipmentUpgradeCostData = GameManager.Instance.GetDragonEquipmentUpgradeCostData(itemInventory.GetForgedTime(), flag);
				num = dragonEquipmentUpgradeCostData.SuccessRate;
			}
			flag2 = RollUtility.IsHit(num);
		}
		if (_upgradeItemInventory != InventoryController.Instance.SelectItemInventory)
		{
			flag2 = false;
		}
		if (TutorialManager.Instance.IsTutorialUI)
		{
			flag2 = true;
		}
		string attAddText = string.Empty;
		int forgedTime = itemInventory.GetForgedTime();
		int score = itemInventory.GetScore();
		if (flag2)
		{
			float forgeEffect = CraftManager.GetForgeEffect(itemInventory.GetForgedTime() + 1, flag, _isDragonEquipment);
			float forgeExtraAttack = CraftManager.GetForgeExtraAttack(itemInventory.GetForgedTime() + 1, flag, _isDragonEquipment);
			equipAttList._equipAttributes[0].HitValues += equipAttList._equipAttributes[0].HitValues * forgeEffect;
			equipAttList._equipAttributes[0].HitValues += forgeExtraAttack;
			bool forgeHasNewAttribute = CraftManager.GetForgeHasNewAttribute(itemInventory.GetForgedTime() + 1, flag, _isDragonEquipment);
			float paramValue = 0f;
			if (forgeHasNewAttribute)
			{
				paramValue = equipAttributes.HitValues;
			}
			equipAttList.AddParam(equipAttributes.HitParames.ToString(), paramValue, false);
			if (forgeHasNewAttribute)
			{
				string format = LanguageTextManager.GetString(CraftManager._attStr);
				attAddText = string.Format(format, equipAttributes.HitValues.ToString());
			}
		}
		if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled && _forceSuccess)
		{
			InventoryController.Instance.RefreshCountInfo();
			StoreUIController.Instance.RefreshOwnCount();
			return;
		}
		if (_forceSuccess)
		{
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_equipment_discount_hc");
			int num2 = _addSuccessRateHcToCost;
			if (promotionData.isInTime())
			{
				num2 = promotionData.scaleInt(num2);
			}
			GWalletHelper.SubtractCurrency(num2, "DEBIT_IN_APP_PURCHASE", itemData._nameId);
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_UPGRADE, itemData._nameId, PluginManager.HcConsumeType2.upgradeEquipment, num2, forgedTime);
			PluginManager.Instance.trackUpgradeItem(true, true, isDragon, num2, itemData._nameId, forgedTime, _upgradeItemType);
		}
		else
		{
			PromotionData promotionData2 = PromotionManager.Instance.getPromotionData("Upgrade_equipment_discount_sc");
			int num3 = _cost;
			if (promotionData2.isInTime())
			{
				num3 = promotionData2.scaleInt(num3);
			}
			GWalletHelper.SubtractSoftCurrency(num3, "DEBIT_SC", "EW2_" + itemData._nameId);
			GameManager.Instance.PlayerProfile.AddSoftCurrency(-num3);
			PluginManager.Instance.trackUpgradeItem(flag2, false, isDragon, num3, itemData._nameId, forgedTime, _upgradeItemType);
			PluginManager.Instance.trackScConsume("Upgrade", num3);
		}
		GameManager.Instance.PlayerProfile.PlayerInventory.ChangeElementCount(_elementLevel, -_elementCost);
		InventoryController.Instance.RefreshCountInfo();
		StoreUIController.Instance.RefreshOwnCount();
		if (flag && flag2)
		{
			PlayerSimple.Instance.UpdateEquips();
		}
		if (_forceSuccess)
		{
			PopupManager.Instance.ShowHcScPopup(-_addSuccessRateHcToCost, 0, _upgradeHcButton.transform.position);
		}
		else
		{
			PopupManager.Instance.ShowHcScPopup(0, -_cost, _upgradeButton.transform.position);
		}
		int score2 = itemInventory.GetScore();
		string forgeText = StringUtils.GetEquipmentForgeStr(itemData._level, equipAttList);
		if (!flag)
		{
			forgeText = StringUtils.GetArmorAttributeStr(itemData._level, equipAttList);
		}
		GameObject icon = null;
		if (null != itemData.PicPrefab)
		{
			icon = Object.Instantiate(itemData.PicPrefab) as GameObject;
		}
		GameObject gameObject = null;
		if (null != itemData.MaskPrefab)
		{
			gameObject = Object.Instantiate(itemData.MaskPrefab) as GameObject;
			gameObject.GetComponent<PackedSprite>().Color = itemData._maskColor;
		}
		EquipmentUpgradeSuccessUIController.Instance.SetupItem(_upgradeItemType, itemData._displayName, score2, score, forgeText, attAddText, icon, gameObject, flag, flag2);
		HomeUIController.Instance.GoToEquipmentUpgradeSuccess();
		if (!flag2)
		{
			return;
		}
		int num4 = 0;
		EquipAttributes[] equipAttributes2 = equipAttList._equipAttributes;
		foreach (EquipAttributes equipAttributes3 in equipAttributes2)
		{
			if (!equipAttributes3.IsNature)
			{
				num4++;
			}
		}
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		if (_upgradeItemType == ItemData.ItemType.Weapon)
		{
			FlurryManager.Instance.SendEvent_WeaponUpgradeSuccess(currentLevel, num4, itemData._nameId);
			GameManager.Instance.PlayerProfile.UpgradeWeaponTimes++;
		}
	}

	private IEnumerator StartUpgradeAnimation()
	{
		_itemPanel.BringIn();
		_elementPanel.BringIn();
		yield return new EW2U4WaitForSeconds(_panelAnimationTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Glu.EngineCompat.EW2U4Shuriken.Play(_flashEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		yield return new EW2U4WaitForSeconds(_flashEffectTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	public void UpgradeWithHc()
	{
		if (!_blockInput)
		{
			StartCoroutine(BlockInput());
			FinishTutorialUpgradeFail();
			if (IsHcEnough())
			{
				_buyMoreElementButton.Hide(true);
				_buyMoreElementButtonText.Hide(true);
				_buyMoreElementButton.controlIsEnabled = false;
				_elementHcCostText.Hide(true);
				_forceSuccess = true;
				SoundManager.Instance.PlaySoundEffect("ui_upgrade_flow");
				Upgrade();
			}
			else
			{
				ShowHcNotEnough();
			}
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		}
	}

	public void UpgradeWithSc()
	{
		if (_blockInput)
		{
			return;
		}
		StartCoroutine(BlockInput());
		FinishTutorialUpgradeFail();
		if (MoneyIsEnough())
		{
			SoundManager.Instance.PlaySoundEffect("ui_upgrade_flow");
			_forceSuccess = false;
			Upgrade();
			if (TutorialManager.Instance.IsTutorialUI)
			{
				TutorialManager.Instance.ExitTutorialUI("show_upgrade_70");
			}
		}
		else
		{
			ShowScNotEnough();
		}
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
	}

	private bool IsHcEnough()
	{
		bool result = false;
		int currentHardCurrency = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
		int num = _addSuccessRateHcToCost;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_equipment_discount_hc");
		if (promotionData.isInTime())
		{
			num = promotionData.scaleInt(num);
		}
		if (currentHardCurrency >= num)
		{
			result = true;
		}
		return result;
	}

	public void ShowHcNotEnough()
	{
		PopupManager.Instance.Close();
		PopupManager.Instance.ShowHcNotEnough();
	}

	public void ShowScNotEnough()
	{
		PopupManager.Instance.Close();
		PopupManager.Instance.ShowScNotEnough();
	}

	public void BuyElement()
	{
		FinishTutorialUpgradeFail();
		int currentHardCurrency = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
		int num = 0;
		num = GameManager.Instance.GetElementHcPrice(_elementLevel);
		int num2 = num * _elementToBuy;
		if (currentHardCurrency >= num2)
		{
			GWalletHelper.SubtractCurrency(num2, "DEBIT_IN_APP_PURCHASE", "Buy Element");
			GameManager.Instance.PlayerProfile.PlayerInventory.ChangeElementCount(_elementLevel, _elementToBuy);
			ReCheckStates();
			PopupManager.Instance.ShowHcScPopup(-num2, 0, _buyMoreElementButton.transform.position);
			string nameId = GameManager.Instance.GetElementData(_elementLevel)._nameId;
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_UPGRADE, nameId, PluginManager.HcConsumeType2.elementInUpgrade, num2);
		}
		else
		{
			PopupManager.Instance.Close();
			PopupManager.Instance.ShowHcNotEnough();
		}
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
	}
}
