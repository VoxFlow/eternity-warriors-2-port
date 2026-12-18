using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillUpgradeController : MonoBehaviour
{
	public PackedSprite _dashIcon;

	public PackedSprite _defenseIcon;

	public PackedSprite _chargeIcon;

	public SpriteText _skillUpgradeTitle;

	public UIPanelTab _dashTab;

	public UIPanelTab _defenseTab;

	public UIPanelTab _chargeTab;

	public SpriteBase _dashNewIcon;

	public SpriteBase _defenseNewIcon;

	public SpriteBase _chargeNewIcon;

	public SpriteText _damageRouteText;

	public SpriteText _rageRouteText;

	public SpriteText _specialRouteText;

	public SpriteText _upgradeDescription;

	public UIPanel _descPanel;

	public UIButton _upgradeButtonSc;

	public SpriteText _upgradeButtonScUpgradeText;

	public SpriteText _upgradeButtonScPriceText;

	public SpriteBase _upgradeButtonScLevelLockBg;

	public SpriteText _upgradeButtonScLevelLockText;

	public UIButton _upgradeButtonHc;

	public SpriteText _upgradeButtonHcUpgradeText;

	public SpriteText _upgradeButtonHcPriceText;

	public UIButton _upgradeAllButton;

	public SpriteBase _upgradeAllSaleOffBg;

	public SpriteText _upgradeAllSaleOffNumberText;

	public SpriteText _upgradeAllSaleOffText;

	public SpriteText _upgradeAllButtonText;

	public SpriteText _upgradeAllButtonPriceText;

	public UIButton _backButton;

	public SkillUpgradeItemController[] _itemDamageControllers;

	public SkillUpgradeItemController[] _itemRageControllers;

	public SkillUpgradeItemController[] _itemSpecialControllers;

	private float _buttonOldZ;

	public SkillUpgradeDataBase[] _skillUpgradeDataBase;

	public float _timeAfterFlash;

	public float _timeAfterUnlock;

	public BoxCollider _animationInputBlocker;

	private Dictionary<string, SkillUpgradeData> _skillUpgradeDataDictionary;

	private string _selectedSkillName = EW_CONST.SKILL_UPGRADE_TYPE_DASH;

	private bool _blockInput;

	private SkillUpgradeItemController _itemSelected;

	private PromotionUI _promotionSC;

	private PromotionUI _promotionHC;

	private PromotionUI _promotionAll;

	public SpriteBase _saleOffBgSc;

	public SpriteBase _saleOffFlashSc;

	public SpriteText _saleOffTextSc;

	public SpriteBase _saleOffBgHc;

	public SpriteBase _saleOffFlashHc;

	public SpriteText _saleOffTextHc;

	public SpriteBase _saleOffBgAll;

	public SpriteText _saleOffTextOff;

	public SpriteText _saleOffTextAll;

	public HandControl handCtrl;

	private static SkillUpgradeController _instance;

	private bool _dontActiveHcButton;

	public static SkillUpgradeController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(SkillUpgradeController)) as SkillUpgradeController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void CheckSkillState()
	{
		bool flag = GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE");
		_defenseTab.controlIsEnabled = flag;
		_defenseIcon.Hide(!flag);
		flag = GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE");
		_chargeTab.controlIsEnabled = flag;
		_chargeIcon.Hide(!flag);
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

	public void RefreshNewIcons()
	{
		if (GameManager.Instance.IsNewDashSkillUpgradeTip())
		{
			_dashNewIcon.Hide(false);
		}
		else
		{
			_dashNewIcon.Hide(true);
		}
		if (GameManager.Instance.IsNewBlockSkillUpgradeTip())
		{
			_defenseNewIcon.Hide(false);
		}
		else
		{
			_defenseNewIcon.Hide(true);
		}
		if (GameManager.Instance.IsNewChargeSkillUpgradeTip())
		{
			_chargeNewIcon.Hide(false);
		}
		else
		{
			_chargeNewIcon.Hide(true);
		}
	}

	private void Awake()
	{
		_promotionHC = new PromotionUI(0, 0f, false, _upgradeButtonHcPriceText);
		_promotionHC._addtionStr = "#";
		_promotionHC.addFlag(_saleOffBgHc);
		_promotionHC.addFlag(_saleOffFlashHc);
		_promotionHC._offText = _saleOffTextHc;
		_promotionSC = new PromotionUI(0, 0f, false, _upgradeButtonScPriceText);
		_promotionSC._addtionStr = "@";
		_promotionSC.addFlag(_saleOffBgSc);
		_promotionSC.addFlag(_saleOffFlashSc);
		_promotionSC._offText = _saleOffTextSc;
		_promotionAll = new PromotionUI(0, 0f, false, _upgradeAllButtonPriceText);
		_promotionAll._addtionStr = "#";
		_promotionAll._offText = _saleOffTextAll;
		_promotionAll._isSpaciel = true;
		_promotionAll._additionalOffText = string.Empty;
		_buttonOldZ = _upgradeButtonHc.transform.localPosition.z;
	}

	private void Start()
	{
		_skillUpgradeTitle.Text = LanguageTextManager.GetString("IDS_SKILL");
		SetupTabs();
		SetupRouteText();
		SetupUpgradeButtons();
		RefreshItems();
		RefreshUpgradeButtons();
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "BackButtonTapped";
		FindDefaultSelectedItem();
		CheckSkillState();
		CheckTutorialSkill();
	}

	public void CheckTutorialSkill()
	{
		if (!TutorialManager.Instance.IsTutorialSkillFinish && TutorialManager.Instance.IsTutorialSkill)
		{
			StartTutorialSkill();
			TutorialManager.Instance.EnterTutorialUI("skill_10");
		}
	}

	public void StartTutorialSkill()
	{
		_dontActiveHcButton = false;
		_upgradeButtonSc.controlIsEnabled = true;
		handCtrl.SelectedBtn = _upgradeButtonSc.GetComponent<ButtonLink>();
		_upgradeButtonHc.controlIsEnabled = false;
		_backButton.controlIsEnabled = false;
		_upgradeAllButton.controlIsEnabled = false;
		SetButtonState(false);
		HomeStatesBarController.Instance.DisableBuyButton();
	}

	public void FinishTutorialSkill()
	{
		_dontActiveHcButton = false;
		_upgradeButtonHc.controlIsEnabled = true;
		_backButton.controlIsEnabled = true;
		_upgradeAllButton.controlIsEnabled = true;
		SetButtonState(true);
		HomeStatesBarController.Instance.EnableBuyButton();
	}

	private void Update()
	{
	}

	private void SetupRouteText()
	{
		_damageRouteText.Text = LanguageTextManager.GetString("IDS_SKILL_DAMAGE");
		_rageRouteText.Text = LanguageTextManager.GetString("IDS_SKILL_RAGE");
		_specialRouteText.Text = LanguageTextManager.GetString("IDS_SKILL_SPECIAL");
	}

	private void SetupTabs()
	{
		_dashTab.scriptWithMethodToInvoke = this;
		_dashTab.methodToInvoke = "DashTabTapped";
		_defenseTab.scriptWithMethodToInvoke = this;
		_defenseTab.methodToInvoke = "DefenseTabTapped";
		_chargeTab.scriptWithMethodToInvoke = this;
		_chargeTab.methodToInvoke = "ChargeTabTapped";
		_dashTab.Text = LanguageTextManager.GetString("IDS_SKILL_DASH");
		_defenseTab.Text = LanguageTextManager.GetString("IDS_SKILL_DEFENSE");
		_chargeTab.Text = LanguageTextManager.GetString("IDS_SKILL_CHARGE");
	}

	private void SetupUpgradeButtons()
	{
		_upgradeButtonSc.scriptWithMethodToInvoke = this;
		_upgradeButtonSc.methodToInvoke = "ScButtonTapped";
		_upgradeButtonScUpgradeText.Text = LanguageTextManager.GetString("IDS_BUTTON_UPGRADE");
		_upgradeButtonHc.scriptWithMethodToInvoke = this;
		_upgradeButtonHc.methodToInvoke = "HcButtonTapped";
		_upgradeButtonHcUpgradeText.Text = LanguageTextManager.GetString("IDS_BUTTON_UPGRADE");
		_upgradeAllButton.scriptWithMethodToInvoke = this;
		_upgradeAllButton.methodToInvoke = "UpgradeAllButtonTapped";
		_upgradeAllButtonText.Text = LanguageTextManager.GetString("IDS_BUTTON_UPGRADE");
	}

	public void RefreshItems()
	{
		RefreshDamageItems();
		RefreshRageItems();
		RefreshSpecialItems();
		RefreshNewIcons();
		RefreshUpgradeAllButton();
	}

	public void RefreshUpgradeAllButton()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_hc");
		if (TutorialManager.Instance.IsTutorialSkill)
		{
			if (IsUpgradeAllButtonEnabled())
			{
				_upgradeAllButtonPriceText.Hide(false);
				_upgradeAllButtonText.Hide(false);
				_upgradeAllButtonText.Text = LanguageTextManager.GetString("IDS_UPGRADE_ALL");
				if (GameManager.Instance.LateGameConst._upgradeAllHcCostPercent < 1f)
				{
					_upgradeAllSaleOffBg.Hide(false);
					_upgradeAllSaleOffNumberText.Hide(false);
					_upgradeAllSaleOffText.Hide(false);
					_upgradeAllSaleOffText.Text = LanguageTextManager.GetString("IDS_SALE_OFF");
					int upgradeAllHcCost = GetUpgradeAllHcCost();
					_promotionAll._originalInt = upgradeAllHcCost;
					_promotionAll._additonalOff = GameManager.Instance.LateGameConst._upgradeAllHcCostPercent;
					promotionData.addUI(_promotionAll);
				}
				else
				{
					_upgradeAllSaleOffBg.Hide(true);
					_upgradeAllSaleOffNumberText.Hide(true);
					_upgradeAllSaleOffText.Hide(true);
				}
			}
		}
		else if (IsUpgradeAllButtonEnabled())
		{
			_upgradeAllButton.controlIsEnabled = true;
			hideUpgradeAllButton(false);
			int upgradeAllHcCost2 = GetUpgradeAllHcCost();
			_promotionAll._originalInt = upgradeAllHcCost2;
			promotionData.addUI(_promotionAll);
			_promotionAll._originalInt = upgradeAllHcCost2;
			_promotionAll._additonalOff = GameManager.Instance.LateGameConst._upgradeAllHcCostPercent;
			promotionData.addUI(_promotionAll);
			_upgradeAllButtonText.Text = LanguageTextManager.GetString("IDS_UPGRADE_ALL");
			if (GameManager.Instance.LateGameConst._upgradeAllHcCostPercent < 1f)
			{
				_upgradeAllSaleOffBg.Hide(false);
				_upgradeAllSaleOffNumberText.Hide(false);
				_upgradeAllSaleOffText.Hide(false);
				_upgradeAllSaleOffText.Text = LanguageTextManager.GetString("IDS_SALE_OFF");
			}
			else
			{
				_upgradeAllSaleOffBg.Hide(true);
				_upgradeAllSaleOffNumberText.Hide(true);
				_upgradeAllSaleOffText.Hide(true);
			}
		}
		else
		{
			_upgradeAllButton.controlIsEnabled = false;
			hideUpgradeAllButton(true);
			_upgradeAllSaleOffBg.Hide(true);
			_upgradeAllSaleOffNumberText.Hide(true);
			_upgradeAllSaleOffText.Hide(true);
		}
	}

	public void RefreshDamageItems()
	{
		string skillUpgradeKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_DAMAGE);
		List<SkillUpgradeData> list = new List<SkillUpgradeData>();
		SkillUpgradeDataBase[] skillUpgradeDataBase = _skillUpgradeDataBase;
		foreach (SkillUpgradeDataBase skillUpgradeDataBase2 in skillUpgradeDataBase)
		{
			SkillUpgradeData[] dataTable = skillUpgradeDataBase2._dataTable;
			foreach (SkillUpgradeData skillUpgradeData in dataTable)
			{
				if (skillUpgradeData._attributeId.Equals(skillUpgradeKey))
				{
					list.Add(skillUpgradeData);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			_itemDamageControllers[k].FillData(list[k]);
		}
		for (int l = list.Count; l < _itemDamageControllers.Length; l++)
		{
			_itemDamageControllers[l].FillData(null);
		}
	}

	public void RefreshRageItems()
	{
		string skillUpgradeKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_RAGE);
		List<SkillUpgradeData> list = new List<SkillUpgradeData>();
		SkillUpgradeDataBase[] skillUpgradeDataBase = _skillUpgradeDataBase;
		foreach (SkillUpgradeDataBase skillUpgradeDataBase2 in skillUpgradeDataBase)
		{
			SkillUpgradeData[] dataTable = skillUpgradeDataBase2._dataTable;
			foreach (SkillUpgradeData skillUpgradeData in dataTable)
			{
				if (skillUpgradeData._attributeId.Equals(skillUpgradeKey))
				{
					list.Add(skillUpgradeData);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			_itemRageControllers[k].FillData(list[k]);
		}
		for (int l = list.Count; l < _itemRageControllers.Length; l++)
		{
			_itemRageControllers[l].FillData(null);
		}
	}

	public void RefreshSpecialItems()
	{
		string skillUpgradeKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_SPECIAL);
		List<SkillUpgradeData> list = new List<SkillUpgradeData>();
		SkillUpgradeDataBase[] skillUpgradeDataBase = _skillUpgradeDataBase;
		foreach (SkillUpgradeDataBase skillUpgradeDataBase2 in skillUpgradeDataBase)
		{
			SkillUpgradeData[] dataTable = skillUpgradeDataBase2._dataTable;
			foreach (SkillUpgradeData skillUpgradeData in dataTable)
			{
				if (skillUpgradeData._attributeId.Equals(skillUpgradeKey))
				{
					list.Add(skillUpgradeData);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			_itemSpecialControllers[k].FillData(list[k]);
		}
		for (int l = list.Count; l < _itemSpecialControllers.Length; l++)
		{
			_itemSpecialControllers[l].FillData(null);
		}
	}

	public void SetButtonState(bool active)
	{
		SkillUpgradeItemController[] itemSpecialControllers = _itemSpecialControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController in itemSpecialControllers)
		{
			skillUpgradeItemController._touchButton.controlIsEnabled = active;
		}
		SkillUpgradeItemController[] itemDamageControllers = _itemDamageControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController2 in itemDamageControllers)
		{
			skillUpgradeItemController2._touchButton.controlIsEnabled = active;
		}
		SkillUpgradeItemController[] itemRageControllers = _itemRageControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController3 in itemRageControllers)
		{
			skillUpgradeItemController3._touchButton.controlIsEnabled = active;
		}
	}

	public void FindDefaultSelectedItem()
	{
		SkillUpgradeItemController skillUpgradeItemController = null;
		SkillUpgradeItemController[] itemSpecialControllers = _itemSpecialControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController2 in itemSpecialControllers)
		{
			if (skillUpgradeItemController2.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE || skillUpgradeItemController2.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT)
			{
				skillUpgradeItemController = skillUpgradeItemController2;
				OnItemSelected(skillUpgradeItemController);
				return;
			}
		}
		SkillUpgradeItemController[] itemDamageControllers = _itemDamageControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController3 in itemDamageControllers)
		{
			if (skillUpgradeItemController3.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE || skillUpgradeItemController3.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT)
			{
				skillUpgradeItemController = skillUpgradeItemController3;
				OnItemSelected(skillUpgradeItemController);
				return;
			}
		}
		SkillUpgradeItemController[] itemRageControllers = _itemRageControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController4 in itemRageControllers)
		{
			if (skillUpgradeItemController4.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE || skillUpgradeItemController4.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT)
			{
				skillUpgradeItemController = skillUpgradeItemController4;
				OnItemSelected(skillUpgradeItemController);
				return;
			}
		}
		skillUpgradeItemController = _itemSpecialControllers[0];
		OnItemSelected(skillUpgradeItemController);
	}

	public string GetSkillUpgradeKey(string skillName, string upgradeRoute)
	{
		return skillName + "_" + upgradeRoute;
	}

	public void OnItemSelected(SkillUpgradeItemController controller)
	{
		if (!_blockInput)
		{
			StartCoroutine(BlockInput());
			if (null != _itemSelected)
			{
				_itemSelected.Selected = false;
			}
			_itemSelected = controller;
			_itemSelected.Selected = true;
			if (_dashTab.Value)
			{
				handCtrl.SelectedBtn = _itemSelected.GetComponent<ButtonLink>();
			}
			else if (_defenseTab.Value)
			{
				handCtrl._nextHandCtrl.SelectedBtn = _itemSelected.GetComponent<ButtonLink>();
			}
			else if (_chargeTab.Value)
			{
				handCtrl._nextHandCtrl._nextHandCtrl.SelectedBtn = _itemSelected.GetComponent<ButtonLink>();
			}
			string text = LanguageTextManager.GetString(_itemSelected.Data._descriptionStrId);
			_upgradeDescription.Text = text;
			_descPanel.Dismiss();
			_descPanel.BringIn();
			RefreshUpgradeButtons();
		}
	}

	private void hideUpgradeButtonSc(bool isHide)
	{
		Vector3 localPosition = _upgradeButtonSc.transform.localPosition;
		Vector3 localPosition2 = new Vector3(localPosition.x, localPosition.y, (!isHide) ? _buttonOldZ : (_buttonOldZ - 200f));
		_upgradeButtonSc.transform.localPosition = localPosition2;
	}

	private void hideUpgradeButtonHc(bool isHide)
	{
		Vector3 localPosition = _upgradeButtonHc.transform.localPosition;
		Vector3 localPosition2 = new Vector3(localPosition.x, localPosition.y, (!isHide) ? _buttonOldZ : (_buttonOldZ - 200f));
		_upgradeButtonHc.transform.localPosition = localPosition2;
	}

	private void hideUpgradeAllButton(bool isHide)
	{
		Vector3 localPosition = _upgradeAllButton.transform.localPosition;
		Vector3 localPosition2 = new Vector3(localPosition.x, localPosition.y, (!isHide) ? _buttonOldZ : (_buttonOldZ - 200f));
		_upgradeAllButton.transform.localPosition = localPosition2;
	}

	public void RefreshUpgradeButtons()
	{
		if (null == _itemSelected || _itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_LOCKED || _itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_NULL || _itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_UPGRADED)
		{
			EnableUpgradeScButton(false);
			EnableUpgradeHcButton(false);
			_upgradeButtonScLevelLockBg.Hide(true);
			_upgradeButtonScLevelLockText.Hide(true);
		}
		else if (_itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE)
		{
			EnableUpgradeScButton(true);
			EnableUpgradeHcButton(true);
			_upgradeButtonScLevelLockBg.Hide(true);
			_upgradeButtonScLevelLockText.Hide(true);
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_hc");
			_promotionHC._originalInt = _itemSelected.Data._costHc;
			promotionData.addUI(_promotionHC);
			promotionData = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_sc");
			_promotionSC._originalInt = _itemSelected.Data._costSc;
			promotionData.addUI(_promotionSC);
		}
		else if (_itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT)
		{
			EnableUpgradeScButton(true);
			_upgradeButtonSc.controlIsEnabled = false;
			_upgradeButtonScLevelLockBg.Hide(false);
			_upgradeButtonScLevelLockText.Hide(false);
			_upgradeButtonScLevelLockText.Text = _itemSelected.Data._levelLock.ToString();
			EnableUpgradeHcButton(true);
			PromotionData promotionData2 = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_hc");
			_promotionHC._originalInt = _itemSelected.Data._costSpecialHc;
			promotionData2.addUI(_promotionHC);
			promotionData2 = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_sc");
			_promotionSC._originalInt = _itemSelected.Data._costSc;
			promotionData2.addUI(_promotionSC);
		}
	}

	private bool IsUpgradeAllButtonEnabled()
	{
		int num = 0;
		string skillUpgradeKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_DAMAGE);
		int skillUpgradLevel = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(skillUpgradeKey);
		string skillUpgradeKey2 = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_RAGE);
		int skillUpgradLevel2 = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(skillUpgradeKey2);
		string skillUpgradeKey3 = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_SPECIAL);
		int skillUpgradLevel3 = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(skillUpgradeKey3);
		num = 4 - skillUpgradLevel + (4 - skillUpgradLevel2) + (4 - skillUpgradLevel3);
		if (num <= 1)
		{
			return false;
		}
		return true;
	}

	public int GetUpgradeAllHcCost()
	{
		int num = 0;
		string skillUpgradeKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_DAMAGE);
		int skillUpgradLevel = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(skillUpgradeKey);
		string skillUpgradeKey2 = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_RAGE);
		int skillUpgradLevel2 = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(skillUpgradeKey2);
		string skillUpgradeKey3 = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_SPECIAL);
		int skillUpgradLevel3 = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(skillUpgradeKey3);
		SkillUpgradeDataBase[] skillUpgradeDataBase = _skillUpgradeDataBase;
		foreach (SkillUpgradeDataBase skillUpgradeDataBase2 in skillUpgradeDataBase)
		{
			SkillUpgradeData[] dataTable = skillUpgradeDataBase2._dataTable;
			foreach (SkillUpgradeData skillUpgradeData in dataTable)
			{
				if (skillUpgradeKey == skillUpgradeData._attributeId)
				{
					if (skillUpgradeData._index > skillUpgradLevel)
					{
						num += skillUpgradeData._costSpecialHc;
					}
				}
				else if (skillUpgradeKey2 == skillUpgradeData._attributeId)
				{
					if (skillUpgradeData._index > skillUpgradLevel2)
					{
						num += skillUpgradeData._costSpecialHc;
					}
				}
				else if (skillUpgradeKey3 == skillUpgradeData._attributeId && skillUpgradeData._index > skillUpgradLevel3)
				{
					num += skillUpgradeData._costSpecialHc;
				}
			}
		}
		return (int)(GameManager.Instance.LateGameConst._upgradeAllHcCostPercent * (float)num);
	}

	public void EnableUpgradeScButton(bool enable)
	{
		_upgradeButtonSc.controlIsEnabled = enable;
		hideUpgradeButtonSc(!enable);
	}

	public void EnableUpgradeHcButton(bool enable)
	{
		if (TutorialManager.Instance.IsTutorialSkill && _dontActiveHcButton)
		{
			_upgradeButtonHc.controlIsEnabled = false;
		}
		else
		{
			_upgradeButtonHc.controlIsEnabled = enable;
		}
		_upgradeButtonHc.controlIsEnabled = enable;
		hideUpgradeButtonHc(!enable);
	}

	public void DashTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_selectedSkillName = EW_CONST.SKILL_UPGRADE_TYPE_DASH;
		RefreshItems();
		FindDefaultSelectedItem();
	}

	public void DefenseTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_selectedSkillName = EW_CONST.SKILL_UPGRADE_TYPE_DEFENSE;
		RefreshItems();
		FindDefaultSelectedItem();
	}

	public void ChargeTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_selectedSkillName = EW_CONST.SKILL_UPGRADE_TYPE_CHARGE;
		RefreshItems();
		FindDefaultSelectedItem();
	}

	private IEnumerator TutorialSkill3(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		TutorialManager.Instance.ExitTutorialUI("skill_20");
		TutorialManager.Instance.EnterTutorialUI("skill_30");
		_backButton.controlIsEnabled = true;
		_upgradeButtonHc.controlIsEnabled = false;
		_upgradeButtonSc.controlIsEnabled = false;
		_dontActiveHcButton = true;
	}

	public void ScButtonTapped()
	{
		if (_blockInput)
		{
			return;
		}
		StartCoroutine(BlockInput());
		if (null != _itemSelected && _itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE)
		{
			int num = _itemSelected.Data._costSc;
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_sc");
			if (promotionData.isInTime())
			{
				num = promotionData.scaleInt(num);
			}
			int currentSoftCurrency = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
			if (num > currentSoftCurrency)
			{
				PopupManager.Instance.ShowScNotEnough();
				return;
			}
			SoundManager.Instance.PlaySoundEffect("ui_upgrade_skill_s");
			GWalletHelper.SubtractSoftCurrency(num, "DEBIT_SC", "EW2_" + _itemSelected.Data._descriptionStrId);
			GameManager.Instance.PlayerProfile.AddSoftCurrency(-num);
			int index = _itemSelected.Data._index;
			string id = _itemSelected.Data._attributeId + "_" + index;
			PluginManager.Instance.trackScConsume("Skill", num, id);
			UpgradeSelectedSkill();
			GameManager.Instance.PlayerProfile.UpgradeSkillTimes++;
		}
		if (TutorialManager.Instance.IsTutorialSkill)
		{
			TutorialManager.Instance.ExitTutorialUI("skill_10");
			TutorialManager.Instance.EnterTutorialUI("skill_20");
			_upgradeButtonSc.controlIsEnabled = false;
			_upgradeButtonHc.controlIsEnabled = false;
			handCtrl.SelectedBtn = _backButton.GetComponent<ButtonLink>();
			StartCoroutine(TutorialSkill3(2.5f));
		}
	}

	public void UpgradeAllButtonTapped()
	{
		if (!_blockInput)
		{
			StartCoroutine(BlockInput());
			int num = GetUpgradeAllHcCost();
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_hc");
			if (promotionData.isInTime())
			{
				num = promotionData.scaleInt(num);
			}
			int currentHardCurrency = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
			if (currentHardCurrency >= num)
			{
				GWalletHelper.SubtractCurrency(num, "DEBIT_IN_APP_PURCHASE", "Skills Upgrade");
				UpgradeAll();
				PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_SKILL, _selectedSkillName, PluginManager.HcConsumeType2.skillUpgradeAll, num);
			}
			else
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
		}
	}

	public void UpgradeAll()
	{
		StartCoroutine(DoUpgradeAllAnimation());
	}

	private IEnumerator DoUpgradeAllAnimation()
	{
		BlockInput(true);
		string damageKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_DAMAGE);
		int damageLevel = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(damageKey);
		string rageKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_RAGE);
		int rageLevel = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(rageKey);
		string specialKey = GetSkillUpgradeKey(_selectedSkillName, EW_CONST.SKILL_UPGRADE_ROUTE_SPECIAL);
		int specialLevel = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(specialKey);
		int newUpgradeTimes = 0;
		SkillUpgradeItemController[] itemDamageControllers = _itemDamageControllers;
		foreach (SkillUpgradeItemController itemController in itemDamageControllers)
		{
			if (itemController.Data._index > damageLevel)
			{
				itemController.PlayUpgradeEffect();
				newUpgradeTimes++;
			}
		}
		SkillUpgradeItemController[] itemRageControllers = _itemRageControllers;
		foreach (SkillUpgradeItemController itemController2 in itemRageControllers)
		{
			if (itemController2.Data._index > rageLevel)
			{
				itemController2.PlayUpgradeEffect();
				newUpgradeTimes++;
			}
		}
		SkillUpgradeItemController[] itemSpecialControllers = _itemSpecialControllers;
		foreach (SkillUpgradeItemController itemController3 in itemSpecialControllers)
		{
			if (itemController3.Data._index > specialLevel)
			{
				itemController3.PlayUpgradeEffect();
				newUpgradeTimes++;
			}
		}
		yield return new EW2U4WaitForSeconds(_timeAfterFlash); // CD-041: Unity 4.2.1 WaitForSeconds frame
		GameManager.Instance.PlayerProfile.SetSkillUpgradeLevel(damageKey, 4);
		GameManager.Instance.PlayerProfile.SetSkillUpgradeLevel(rageKey, 4);
		GameManager.Instance.PlayerProfile.SetSkillUpgradeLevel(specialKey, 4);
		GameManager.Instance.PlayerProfile.UpgradeSkillTimes += newUpgradeTimes;
		RefreshItems();
		FindDefaultSelectedItem();
		BlockInput(false);
	}

	public void HcButtonTapped()
	{
		if (_blockInput)
		{
			return;
		}
		StartCoroutine(BlockInput());
		if (!(null != _itemSelected))
		{
			return;
		}
		int currentHardCurrency = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
		if (_itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE)
		{
			int num = _itemSelected.Data._costHc;
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_hc");
			if (promotionData.isInTime())
			{
				num = promotionData.scaleInt(num);
			}
			if (num > currentHardCurrency)
			{
				PopupManager.Instance.ShowHcNotEnough();
				return;
			}
			SoundManager.Instance.PlaySoundEffect("ui_upgrade_skill_s");
			GWalletHelper.SubtractCurrency(num, "DEBIT_IN_APP_PURCHASE", "Skills Upgrade");
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			int index = _itemSelected.Data._index;
			string text = _itemSelected.Data._attributeId + "_" + index;
			FlurryManager.Instance.SendEvent_SkillUpgrade_hc(currentLevel, text);
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_SKILL, text, PluginManager.HcConsumeType2.skillUPgrade, num);
			UpgradeSelectedSkill();
			GameManager.Instance.PlayerProfile.UpgradeSkillTimes++;
		}
		else if (_itemSelected.State == SkillUpgradeItemController.SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT)
		{
			int num2 = _itemSelected.Data._costSpecialHc;
			PromotionData promotionData2 = PromotionManager.Instance.getPromotionData("Upgrade_skill_discount_hc");
			if (promotionData2.isInTime())
			{
				num2 = promotionData2.scaleInt(num2);
			}
			if (num2 > currentHardCurrency)
			{
				PopupManager.Instance.ShowHcNotEnough();
				return;
			}
			SoundManager.Instance.PlaySoundEffect("ui_upgrade_skill_s");
			GWalletHelper.SubtractCurrency(num2, "DEBIT_IN_APP_PURCHASE", "Skills Upgrade");
			int currentLevel2 = GameManager.Instance.PlayerProfile.CurrentLevel;
			int index2 = _itemSelected.Data._index;
			string text2 = _itemSelected.Data._attributeId + "_" + index2;
			FlurryManager.Instance.SendEvent_SkillUpgrade_hc(currentLevel2, text2);
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_SKILL, text2, PluginManager.HcConsumeType2.skillUPgrade, num2);
			UpgradeSelectedSkill();
			GameManager.Instance.PlayerProfile.UpgradeSkillTimes++;
		}
	}

	public void UpgradeSelectedSkill()
	{
		int index = _itemSelected.Data._index;
		string attributeId = _itemSelected.Data._attributeId;
		GameManager.Instance.PlayerProfile.SetSkillUpgradeLevel(attributeId, index);
		StartCoroutine(DoUpgradeAnimation());
	}

	private IEnumerator DoUpgradeAnimation()
	{
		BlockInput(true);
		yield return StartCoroutine(PlayUpgradeFlashEffect());
		SkillUpgradeItemController itemNext = null;
		if (!TutorialManager.Instance.IsTutorialSkill)
		{
			itemNext = FindNextItem();
		}
		if (null != itemNext)
		{
			_itemSelected = itemNext;
			yield return StartCoroutine(PlayUnlockAnimation());
		}
		RefreshItems();
		OnItemSelected(_itemSelected);
		BlockInput(false);
	}

	private IEnumerator PlayUpgradeFlashEffect()
	{
		_itemSelected.PlayUpgradeEffect();
		yield return new EW2U4WaitForSeconds(_timeAfterFlash); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_itemSelected.SetUpgraded();
	}

	private IEnumerator PlayUnlockAnimation()
	{
		_itemSelected.PlayUnlockAnimation();
		SoundManager.Instance.PlaySoundEffect("ui_upgrade_skill_lock");
		yield return new EW2U4WaitForSeconds(_timeAfterUnlock); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_itemSelected.StopUnlockAnimation();
	}

	public void BackButtonTapped()
	{
		GameManager.Instance.Save();
		if (!TutorialManager.Instance.IsTutorialSkillFinish && TutorialManager.Instance.IsTutorialSkill)
		{
			TutorialManager.Instance.ExitTutorialUI("skill_30");
			FinishTutorialSkill();
			TutorialManager.Instance.IsTutorialSkillFinish = true;
			TutorialManager.Instance.IsTutorialSkill = false;
		}
		if (GameManager.Instance.BackToLevelSelect)
		{
			GameManager.Instance.BackToLevelSelect = false;
			if (GameManager.Instance.FromMultiPlayer)
			{
				HomeUIController.Instance.GoToHome();
				GameManager.Instance.FromMultiPlayer = false;
			}
			else
			{
				HomeUIController.Instance.GoToLevelSelect();
			}
		}
		else
		{
			HomeUIController.Instance.isShowingSkills = false;
			HomeUIController.Instance.GoToHome();
		}
	}

	private SkillUpgradeItemController FindNextItem()
	{
		SkillUpgradeItemController result = null;
		SkillUpgradeItemController[] itemDamageControllers = _itemDamageControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController in itemDamageControllers)
		{
			if (_itemSelected.Data._attributeId.Equals(skillUpgradeItemController.Data._attributeId) && _itemSelected.Data._index + 1 == skillUpgradeItemController.Data._index)
			{
				return skillUpgradeItemController;
			}
		}
		SkillUpgradeItemController[] itemRageControllers = _itemRageControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController2 in itemRageControllers)
		{
			if (_itemSelected.Data._attributeId.Equals(skillUpgradeItemController2.Data._attributeId) && _itemSelected.Data._index + 1 == skillUpgradeItemController2.Data._index)
			{
				return skillUpgradeItemController2;
			}
		}
		SkillUpgradeItemController[] itemSpecialControllers = _itemSpecialControllers;
		foreach (SkillUpgradeItemController skillUpgradeItemController3 in itemSpecialControllers)
		{
			if (_itemSelected.Data._attributeId.Equals(skillUpgradeItemController3.Data._attributeId) && _itemSelected.Data._index + 1 == skillUpgradeItemController3.Data._index)
			{
				return skillUpgradeItemController3;
			}
		}
		return result;
	}

	public void BlockInput(bool block)
	{
		_animationInputBlocker.enabled = block;
	}
}
