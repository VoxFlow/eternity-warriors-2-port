using System.Collections.Generic;
using UnityEngine;

public class LevelSelectController : MonoBehaviour
{
	private const string _hpPotionStoreId = "potion_hp";

	private const string _ragePotionStoreId = "potion_rage";

	public SpriteText _towerName;

	public UIButton _backButton;

	public UIPanel _panel;

	public Transform _recommondWeapon;

	public Transform _recommondHp;

	public Transform _recommondRage;

	public Transform _hpAnchor;

	public Transform _rageAnchor;

	public Transform _hpAnchorBossRush;

	public Transform _rageAnchorBossRush;

	public UIButton[] _levelSelectButtons;

	public SpriteBase[] _levelFinishedIcon;

	public SpriteText[] _levelRankText;

	public SpriteText[] _dungeonTexts;

	public UIButton[] _dragonLevelSelectButtons;

	public SpriteBase[] _dragonLevelFinishedIcons;

	public SpriteText[] _dragonLevelRankText;

	public SpriteText[] _dragonLevelRecommendLevels;

	public BossRushSelectButtonController[] _bossRushButtonControllers;

	public SpriteText _bossRushDesText;

	public SpriteBase[] _bossRushLines;

	public SpriteBase[] _notBossRushLines;

	public SpriteText _dragonLevelDescText;

	public SpriteBase[] _dragonLevelBG;

	private PromotionUI _promontionUI;

	public SpriteBase _saleOffBg;

	public SpriteBase _saleOffFlash;

	public SpriteText _saleOffText;

	public SpriteBase _bonusBg;

	public SpriteText _bonusOff;

	public SpriteText _bounsNumber;

	public UIButton _changeMode;

	public UIButton _changeModeEasy;

	public SpriteText _changeModeText;

	public SpriteText _modeText;

	public SpriteText _hardXPText;

	public SpriteText _hardCoinText;

	public SpriteText _hardRewanText;

	public SpriteText _hardHCText;

	public UIMove _uiMove;

	public UIMove _uiTextMove;

	public HandControl handCtrl;

	private PromotionUI _bossRushPromotion;

	public SpriteText _recommendWeaponTitle;

	public SpriteText _weaponScore;

	public SpriteText _weaponPrice;

	public SpriteText _weaponForgeDesc;

	public UIButton _buyAndEquipButton;

	public UIButton _detailButton;

	public SpriteBase[] _weaponBg;

	public Transform _weaponIconAnchor;

	public PackedSprite _attIcon;

	public PackedSprite _defIcon;

	public SpriteText _maxValue;

	public Transform _hpPotionIconAnchor;

	public SpriteText _hpPotionOwnText;

	public UIButton _hpBuyButton;

	public SpriteText _hpBuyText;

	public SpriteText _hpPrice;

	public Transform _ragePotionIconAnchor;

	public SpriteText _ragePotionOwnText;

	public UIButton _rageBuyButton;

	public SpriteText _rageBuyText;

	public SpriteText _ragePrice;

	public SpriteText _selectText;

	public ParticleSystem _flashEffect;

	public UIButton _storeButton;

	public UIButton _skillButton;

	private StoreData _weaponStoreData;

	private StoreData _hpPotionStoreData;

	private StoreData _ragePotionStoreData;

	private bool _blockButton;

	private static LevelSelectController _instance;

	public bool BlockButton
	{
		get
		{
			return _blockButton;
		}
	}

	public static LevelSelectController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(LevelSelectController)) as LevelSelectController;
			}
			return _instance;
		}
	}

	public void HideBossRushLevelItems(bool hide)
	{
		BossRushSelectButtonController[] bossRushButtonControllers = _bossRushButtonControllers;
		foreach (BossRushSelectButtonController bossRushSelectButtonController in bossRushButtonControllers)
		{
			bossRushSelectButtonController.hide(hide);
		}
		SpriteBase[] bossRushLines = _bossRushLines;
		foreach (SpriteBase spriteBase in bossRushLines)
		{
			spriteBase.Hide(hide);
		}
		SpriteBase[] notBossRushLines = _notBossRushLines;
		foreach (SpriteBase spriteBase2 in notBossRushLines)
		{
			spriteBase2.Hide(!hide);
		}
		_bonusBg.Hide(hide);
		_bonusOff.Hide(hide);
		_bounsNumber.Hide(hide);
		_bossRushDesText.Hide(hide);
	}

	public void HideNormalLevelItems(bool hide)
	{
		UIButton[] levelSelectButtons = _levelSelectButtons;
		foreach (UIButton uIButton in levelSelectButtons)
		{
			uIButton.Hide(hide);
			uIButton.controlIsEnabled = !hide;
		}
		SpriteBase[] levelFinishedIcon = _levelFinishedIcon;
		foreach (SpriteBase spriteBase in levelFinishedIcon)
		{
			spriteBase.Hide(hide);
		}
		SpriteText[] levelRankText = _levelRankText;
		foreach (SpriteText spriteText in levelRankText)
		{
			spriteText.Hide(hide);
		}
		SpriteText[] dungeonTexts = _dungeonTexts;
		foreach (SpriteText spriteText2 in dungeonTexts)
		{
			spriteText2.Hide(hide);
		}
	}

	public void HideDragonLevelItems(bool hide)
	{
		UIButton[] dragonLevelSelectButtons = _dragonLevelSelectButtons;
		foreach (UIButton uIButton in dragonLevelSelectButtons)
		{
			uIButton.Hide(hide);
			uIButton.controlIsEnabled = !hide;
		}
		SpriteBase[] dragonLevelFinishedIcons = _dragonLevelFinishedIcons;
		foreach (SpriteBase spriteBase in dragonLevelFinishedIcons)
		{
			spriteBase.Hide(hide);
		}
		SpriteText[] dragonLevelRankText = _dragonLevelRankText;
		foreach (SpriteText spriteText in dragonLevelRankText)
		{
			spriteText.Hide(hide);
		}
		_dragonLevelDescText.Hide(hide);
		SpriteBase[] dragonLevelBG = _dragonLevelBG;
		foreach (SpriteBase spriteBase2 in dragonLevelBG)
		{
			spriteBase2.Hide(hide);
		}
		SpriteText[] dragonLevelRecommendLevels = _dragonLevelRecommendLevels;
		foreach (SpriteText spriteText2 in dragonLevelRecommendLevels)
		{
			spriteText2.Hide(hide);
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_promontionUI = new PromotionUI(0, 0f, false, _weaponPrice);
		_promontionUI._offText = _saleOffText;
		_promontionUI.addFlag(_saleOffBg);
		_promontionUI.addFlag(_saleOffFlash);
		_bossRushPromotion = new PromotionUI(0, 0f, false, null);
		_bossRushPromotion._additionalOffText = string.Empty;
		_bossRushPromotion._offText = _bounsNumber;
		_bossRushPromotion.addFlag(_bonusBg);
		_bossRushPromotion.addText(_bonusOff);
		_changeMode.scriptWithMethodToInvoke = this;
		_changeMode.methodToInvoke = "changeDiffMode";
		_changeModeEasy.scriptWithMethodToInvoke = this;
		_changeModeEasy.methodToInvoke = "changeDiffMode";
		_modeText.Text = ((!GameManager.Instance.IsHardMode) ? LanguageTextManager.GetString("IDS_LEVEL_SELECT_NORMAL_MODE_NAME") : LanguageTextManager.GetString("IDS_LEVEL_SELECT_HARD_MODE_NAME"));
		_hardXPText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_EXP"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_XP_TIMES * 100f));
		_hardRewanText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_RENOWN"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_REWAN_TIMES * 100f));
		_hardHCText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_GEMS_ANDROID"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_HC_TIMES * 100f));
		_hardXPText.Hide(true);
		_hardRewanText.Hide(true);
		_hardCoinText.Hide(true);
		_hardHCText.Hide(true);
		_uiMove.FinishCallBack = onFinshMove;
		_uiTextMove.FinishCallBack = onFinshMove;
	}

	public void onFinshMove(UIMoveType move)
	{
		if (move == _uiMove.getMoveType(0))
		{
			_uiMove.play(1, false);
		}
		else if (move == _uiMove.getMoveType(1))
		{
			_uiTextMove.play(0, false, false);
		}
		else
		{
			_blockButton = false;
		}
	}

	private void Start()
	{
		_blockButton = false;
		InitButtons();
		_bossRushDesText.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_DESCRIPTION");
		_bonusOff.Text = LanguageTextManager.GetString("IDS_REWARD_BOSS_RUSH");
	}

	private void SetupBtnLink()
	{
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		if (selectedTowerId != "dungeon_04")
		{
			if (selectedTowerId == "dungeon_05")
			{
				handCtrl.DefaultBtn = _bossRushButtonControllers[0].Button.GetComponent<ButtonLink>();
				_hpBuyButton.GetComponent<ButtonLink>()._up = _bossRushButtonControllers[0].Button.GetComponent<ButtonLink>();
				_hpBuyButton.GetComponent<ButtonLink>()._left = _backButton.GetComponent<ButtonLink>();
				_hpBuyButton.GetComponent<ButtonLink>()._right = _rageBuyButton.GetComponent<ButtonLink>();
				_rageBuyButton.GetComponent<ButtonLink>()._up = _bossRushButtonControllers[2].Button.GetComponent<ButtonLink>();
				_rageBuyButton.GetComponent<ButtonLink>()._left = _hpBuyButton.GetComponent<ButtonLink>();
				_skillButton.GetComponent<ButtonLink>()._right = _bossRushButtonControllers[0].Button.GetComponent<ButtonLink>();
				_storeButton.GetComponent<ButtonLink>()._right = _bossRushButtonControllers[0].Button.GetComponent<ButtonLink>();
			}
			else
			{
				handCtrl.DefaultBtn = _levelSelectButtons[0].GetComponent<ButtonLink>();
				_buyAndEquipButton.GetComponent<ButtonLink>()._up = _levelSelectButtons[5].GetComponent<ButtonLink>();
				_hpBuyButton.GetComponent<ButtonLink>()._up = _levelSelectButtons[9].GetComponent<ButtonLink>();
				_hpBuyButton.GetComponent<ButtonLink>()._down = _rageBuyButton.GetComponent<ButtonLink>();
				_hpBuyButton.GetComponent<ButtonLink>()._left = _buyAndEquipButton.GetComponent<ButtonLink>();
				_rageBuyButton.GetComponent<ButtonLink>()._up = _hpBuyButton.GetComponent<ButtonLink>();
				_rageBuyButton.GetComponent<ButtonLink>()._left = _buyAndEquipButton.GetComponent<ButtonLink>();
				_skillButton.GetComponent<ButtonLink>()._right = _levelSelectButtons[0].GetComponent<ButtonLink>();
				_storeButton.GetComponent<ButtonLink>()._right = _levelSelectButtons[5].GetComponent<ButtonLink>();
			}
		}
		else
		{
			handCtrl.DefaultBtn = _dragonLevelSelectButtons[0].GetComponent<ButtonLink>();
			_buyAndEquipButton.GetComponent<ButtonLink>()._up = _dragonLevelSelectButtons[0].GetComponent<ButtonLink>();
			_hpBuyButton.GetComponent<ButtonLink>()._up = _dragonLevelSelectButtons[4].GetComponent<ButtonLink>();
			_hpBuyButton.GetComponent<ButtonLink>()._down = _rageBuyButton.GetComponent<ButtonLink>();
			_hpBuyButton.GetComponent<ButtonLink>()._left = _buyAndEquipButton.GetComponent<ButtonLink>();
			_rageBuyButton.GetComponent<ButtonLink>()._up = _hpBuyButton.GetComponent<ButtonLink>();
			_rageBuyButton.GetComponent<ButtonLink>()._left = _buyAndEquipButton.GetComponent<ButtonLink>();
			_skillButton.GetComponent<ButtonLink>()._right = _dragonLevelSelectButtons[0].GetComponent<ButtonLink>();
			_storeButton.GetComponent<ButtonLink>()._right = _dragonLevelSelectButtons[0].GetComponent<ButtonLink>();
		}
		if (selectedTowerId != "dungeon_05")
		{
			_backButton.GetComponent<ButtonLink>()._right = _buyAndEquipButton.GetComponent<ButtonLink>();
		}
		else
		{
			_backButton.GetComponent<ButtonLink>()._right = _hpBuyButton.GetComponent<ButtonLink>();
		}
	}

	private void InitButtons()
	{
		UIButton[] levelSelectButtons = _levelSelectButtons;
		foreach (UIButton uIButton in levelSelectButtons)
		{
			uIButton.AddInputDelegate(OnLevelSelectButtonInput);
		}
		UIButton[] dragonLevelSelectButtons = _dragonLevelSelectButtons;
		foreach (UIButton uIButton2 in dragonLevelSelectButtons)
		{
			uIButton2.AddInputDelegate(OnLevelSelectButtonInput);
		}
		BossRushSelectButtonController[] bossRushButtonControllers = _bossRushButtonControllers;
		foreach (BossRushSelectButtonController bossRushSelectButtonController in bossRushButtonControllers)
		{
			bossRushSelectButtonController.Button.AddInputDelegate(OnBossRushSelectButtonInput);
		}
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "BackToTowerSelect";
		_storeButton.scriptWithMethodToInvoke = this;
		_storeButton.methodToInvoke = "GoToStore";
		_storeButton.Text = LanguageTextManager.GetString("IDS_BUTTON_SHOP");
		_skillButton.scriptWithMethodToInvoke = this;
		_skillButton.methodToInvoke = "GoToSkill";
		_skillButton.Text = LanguageTextManager.GetString("IDS_SKILL");
	}

	private void changeDiffMode()
	{
		if (_blockButton)
		{
			return;
		}
		_blockButton = true;
		_hardCoinText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_COINS"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_REWARD_TIMES * 100f));
		GameManager.Instance.IsHardMode = !GameManager.Instance.IsHardMode;
		_changeModeText.Text = LanguageTextManager.GetString((!GameManager.Instance.IsHardMode) ? "IDS_LEVEL_SELECT_SWITCH_MODE" : "IDS_LEVEL_SELECT_SWITCH_MODE_NORMAL");
		_changeMode.Hide(GameManager.Instance.IsHardMode);
		_changeModeEasy.Hide(!GameManager.Instance.IsHardMode);
		_modeText.Text = ((!GameManager.Instance.IsHardMode) ? LanguageTextManager.GetString("IDS_LEVEL_SELECT_NORMAL_MODE_NAME") : LanguageTextManager.GetString("IDS_LEVEL_SELECT_HARD_MODE_NAME"));
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		if (GameManager.Instance.IsHardMode)
		{
			_hardXPText.Hide(false);
			_hardCoinText.Hide(false);
		}
		else
		{
			_hardXPText.Hide(true);
			_hardRewanText.Hide(true);
			_hardCoinText.Hide(true);
			_hardHCText.Hide(true);
		}
		if (selectedTowerId != "dungeon_04")
		{
			if (selectedTowerId == "dungeon_05")
			{
				_hardCoinText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_COINS"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_BOSS_RUSH_SC_TIMES * 100f));
				setupBossRush();
				if (GameManager.Instance.IsHardMode)
				{
					_hardHCText.Hide(false);
				}
			}
			else
			{
				SetupNormalLevel();
			}
		}
		else
		{
			SetupDragonLevel();
			if (GameManager.Instance.IsHardMode)
			{
				_hardRewanText.Hide(false);
			}
		}
		_uiTextMove.reset();
		_uiMove.play(0, false);
		SoundManager.Instance.PlaySoundEffect("chain_move");
	}

	public void GoToInventory()
	{
		if (!_blockButton)
		{
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
			promotionData.removeUI(_bossRushPromotion);
			PopupManager.Instance.Close();
			HomeUIController.Instance.DoGoToInventory();
		}
	}

	public void GoToStore()
	{
		if (!_blockButton)
		{
			HomeUIController.Instance.isShowingStageSelect = false;
			HomeUIController.Instance.isShowingTowerSelect = false;
			HomeUIController.Instance.isSowingLevelRecommendWeapon = false;
			AAds.Custom.Hide("goVip");
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
			promotionData.removeUI(_bossRushPromotion);
			PopupManager.Instance.Close();
			HomeUIController.Instance.DoGoToStore();
		}
	}

	public void GoToSkill()
	{
		if (!_blockButton)
		{
			AAds.Custom.Hide("goVip");
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
			promotionData.removeUI(_bossRushPromotion);
			HomeUIController.Instance.GoToSkillUpgrade();
		}
	}

	public void setupBossRush()
	{
		HideBossRushLevelItems(false);
		HideNormalLevelItems(true);
		HideDragonLevelItems(true);
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
		promotionData.addUI(_bossRushPromotion);
		int num = 0;
		_selectText.Text = string.Empty;
		_flashEffect.Stop();
		_towerName.Text = GameManager.Instance.GetTowerName(GameManager.Instance.SelectedTowerId);
		BossRushSelectButtonController[] bossRushButtonControllers = _bossRushButtonControllers;
		foreach (BossRushSelectButtonController bossRushSelectButtonController in bossRushButtonControllers)
		{
			bossRushSelectButtonController.Index = num;
			if (GameManager.Instance.IsHardMode)
			{
				bossRushSelectButtonController.setRecommendLevel(0);
			}
			else
			{
				bossRushSelectButtonController.setRecommendLevel(BossRushManager.Instance.getRecommendLevel(num));
			}
			int finishCount = BossRushManager.Instance.getFinishCount(num);
			string levelRank = GameManager.Instance.PlayerProfile.GetLevelRank(BossRushManager.Instance.getLevelId(num));
			if (levelRank != string.Empty || BossRushManager.Instance.getRemainTimes(num) < BossRushManager.Instance.getMaxFinishTimes(num))
			{
				if (BossRushManager.Instance.getRemainTimes(num) > 0 && GameManager.Instance.PlayerProfile.LevelUnlocked.ContainsKey(BossRushManager.Instance.getLevelId(num)))
				{
					bossRushSelectButtonController.setState(BossRushButtonState.E_BRBS_FINISH);
				}
				else
				{
					bossRushSelectButtonController.setState(BossRushButtonState.E_BRBS_DISABLE);
				}
				bossRushSelectButtonController.setRank(levelRank);
			}
			else if (GameManager.Instance.PlayerProfile.IsLevelUnLocked(BossRushManager.Instance.getLevelId(num)))
			{
				bossRushSelectButtonController.setState(BossRushButtonState.E_BRBS_CURRENT);
				_flashEffect.transform.position = bossRushSelectButtonController.getFlashEffectPosition();
				Glu.EngineCompat.EW2U4Shuriken.Play(_flashEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
			}
			else
			{
				bossRushSelectButtonController.setState(BossRushButtonState.E_BRBS_LOCK);
			}
			bossRushSelectButtonController.setNumber(BossRushManager.Instance.getMaxFinishTimes(num) - finishCount);
			bool isHc = false;
			int num2 = BossRushManager.Instance.getReward(out isHc, num);
			if (GameManager.Instance.IsHardMode)
			{
				num2 = ((!isHc) ? ((int)((float)num2 * GameManager.Instance.LateGameConst.HARD_MODE_BOSS_RUSH_SC_TIMES)) : ((int)((float)num2 * GameManager.Instance.LateGameConst.HARD_MODE_HC_TIMES)));
			}
			bossRushSelectButtonController.setReward(num2, isHc);
			num++;
		}
	}

	public void SetupNormalLevel()
	{
		HideNormalLevelItems(false);
		HideDragonLevelItems(true);
		HideBossRushLevelItems(true);
		IntentionManager.Instance.onEnterLevelRecommend();
		Transform transform = null;
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		_towerName.Text = GameManager.Instance.GetTowerName(selectedTowerId);
		TowerData towerData = GameManager.Instance.GetTowerData(selectedTowerId);
		bool isDungeon = towerData._isDungeon;
		LevelManager levelManager = GameManager.Instance.LevelManager;
		Dictionary<string, int> levelUnlocked = GameManager.Instance.PlayerProfile.LevelUnlocked;
		List<LevelData> sortedLevelList = levelManager.GetSortedLevelList(selectedTowerId);
		if (isDungeon)
		{
			_selectText.Text = LanguageTextManager.GetString("IDS_SELECT_ONSLAUGHT");
			_levelSelectButtons[0].Text = string.Empty;
			_dungeonTexts[0].Text = sortedLevelList[0]._floor_Id.ToString();
		}
		else
		{
			_selectText.Text = LanguageTextManager.GetString("IDS_SELECT_LEVEL");
			_levelSelectButtons[0].Text = sortedLevelList[0]._floor_Id.ToString();
			_dungeonTexts[0].Text = string.Empty;
		}
		_weaponStoreData = StoreUIController.Instance.GetStoreData(sortedLevelList[0].recommendWeaponStoreId);
		transform = null;
		int i;
		for (i = 0; i < sortedLevelList.Count; i++)
		{
			_levelSelectButtons[i].Hide(false);
			if (levelUnlocked.ContainsKey(sortedLevelList[i]._levelId))
			{
				_levelSelectButtons[i].controlIsEnabled = true;
				_levelSelectButtons[i].Data = sortedLevelList[i]._levelId;
				if (isDungeon)
				{
					_levelSelectButtons[i].Text = string.Empty;
					if (sortedLevelList[i]._floor_Id == 10)
					{
						_dungeonTexts[i].Text = "0";
					}
					else
					{
						_dungeonTexts[i].Text = sortedLevelList[i]._floor_Id.ToString();
					}
				}
				else
				{
					_levelSelectButtons[i].Text = sortedLevelList[i]._floor_Id.ToString();
					_dungeonTexts[i].Text = string.Empty;
				}
				_weaponStoreData = StoreUIController.Instance.GetStoreData(sortedLevelList[i].recommendWeaponStoreId);
				transform = _levelSelectButtons[i].transform;
				if (i == sortedLevelList.Count - 1)
				{
					transform = null;
				}
			}
			else
			{
				_levelSelectButtons[i].controlIsEnabled = false;
				_levelSelectButtons[i].Text = string.Empty;
				_levelSelectButtons[i].Data = null;
				_dungeonTexts[i].Text = string.Empty;
			}
			string levelRank = GameManager.Instance.PlayerProfile.GetLevelRank(sortedLevelList[i]._levelId);
			if (string.Empty == levelRank)
			{
				_levelFinishedIcon[i].Hide(true);
			}
			else
			{
				_levelFinishedIcon[i].Hide(false);
			}
			_levelRankText[i].Text = levelRank;
		}
		for (int j = sortedLevelList.Count; j < _levelSelectButtons.Length; j++)
		{
			_levelSelectButtons[j].Hide(true);
			_levelSelectButtons[j].controlIsEnabled = false;
			_levelSelectButtons[j].Data = null;
			_levelSelectButtons[j].Text = string.Empty;
			_levelFinishedIcon[i].Hide(true);
			_levelRankText[i].Text = string.Empty;
			_dungeonTexts[i].Text = string.Empty;
		}
		if (null != transform)
		{
			_flashEffect.transform.position = new Vector3(transform.position.x, transform.position.y, _flashEffect.transform.position.z);
			Glu.EngineCompat.EW2U4Shuriken.Play(_flashEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		}
		else
		{
			_flashEffect.Stop();
		}
	}

	public void SetupDragonLevel()
	{
		HideNormalLevelItems(true);
		HideDragonLevelItems(false);
		HideBossRushLevelItems(true);
		_dragonLevelDescText.Text = LanguageTextManager.GetString("IDS_DRAGON_LEVEL_INFO");
		Transform transform = null;
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		_towerName.Text = GameManager.Instance.GetTowerName(selectedTowerId);
		LevelManager levelManager = GameManager.Instance.LevelManager;
		Dictionary<string, int> levelUnlocked = GameManager.Instance.PlayerProfile.LevelUnlocked;
		List<LevelData> sortedLevelList = levelManager.GetSortedLevelList(selectedTowerId);
		_selectText.Text = string.Empty;
		_weaponStoreData = StoreUIController.Instance.GetStoreData(sortedLevelList[0].recommendWeaponStoreId);
		transform = null;
		int i;
		for (i = 0; i < sortedLevelList.Count && i < _dragonLevelSelectButtons.Length; i++)
		{
			_dragonLevelSelectButtons[i].Hide(false);
			if (GameManager.Instance.IsHardMode)
			{
				_dragonLevelRecommendLevels[i].Text = string.Empty;
			}
			else
			{
				_dragonLevelRecommendLevels[i].Text = string.Format(LanguageTextManager.GetString("IDS_RECOMMENDED_LEVEL_IN_DUNGEON"), GameManager.Instance.getDragonRecommendLevel(sortedLevelList[i]._levelId));
			}
			if (levelUnlocked.ContainsKey(sortedLevelList[i]._levelId))
			{
				_dragonLevelSelectButtons[i].controlIsEnabled = true;
				_dragonLevelSelectButtons[i].Data = sortedLevelList[i]._levelId;
				_dragonLevelSelectButtons[i].Text = sortedLevelList[i]._floor_Id.ToString();
				_dungeonTexts[i].Text = string.Empty;
				_weaponStoreData = StoreUIController.Instance.GetStoreData(sortedLevelList[i].recommendWeaponStoreId);
				transform = _dragonLevelSelectButtons[i].transform;
				string levelRank = GameManager.Instance.PlayerProfile.GetLevelRank(sortedLevelList[i]._levelId);
				if (i == sortedLevelList.Count - 1 && levelRank == string.Empty)
				{
					transform = null;
				}
			}
			else
			{
				_dragonLevelSelectButtons[i].controlIsEnabled = false;
				_dragonLevelSelectButtons[i].Text = string.Empty;
				_dragonLevelSelectButtons[i].Data = null;
			}
			string levelRank2 = GameManager.Instance.PlayerProfile.GetLevelRank(sortedLevelList[i]._levelId);
			if (string.Empty == levelRank2)
			{
				_dragonLevelFinishedIcons[i].Hide(true);
			}
			else
			{
				_dragonLevelFinishedIcons[i].Hide(false);
			}
			_dragonLevelRankText[i].Text = levelRank2;
		}
		for (int j = sortedLevelList.Count; j < _dragonLevelSelectButtons.Length; j++)
		{
			_dragonLevelSelectButtons[j].Hide(true);
			_dragonLevelSelectButtons[j].controlIsEnabled = false;
			_dragonLevelSelectButtons[j].Data = null;
			_dragonLevelSelectButtons[j].Text = string.Empty;
			_dragonLevelSelectButtons[i].Hide(true);
			_dragonLevelRankText[i].Text = string.Empty;
		}
		if (null != transform)
		{
			_flashEffect.transform.position = new Vector3(transform.position.x, transform.position.y, _flashEffect.transform.position.z);
			Glu.EngineCompat.EW2U4Shuriken.Play(_flashEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		}
		else
		{
			_flashEffect.Stop();
		}
	}

	private void closePopup()
	{
		PopupManager.Instance.Close();
	}

	public void Setup()
	{
		if (!(GameManager.Instance != null))
		{
			return;
		}
		_changeModeText.Text = LanguageTextManager.GetString((!GameManager.Instance.IsHardMode) ? "IDS_LEVEL_SELECT_SWITCH_MODE" : "IDS_LEVEL_SELECT_SWITCH_MODE_NORMAL");
		_changeMode.Hide(GameManager.Instance.IsHardMode);
		_changeModeEasy.Hide(!GameManager.Instance.IsHardMode);
		_hardCoinText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_COINS"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_REWARD_TIMES * 100f));
		if (!LevelManager.isUnlockHardMode() || GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			GameManager.Instance.IsHardMode = false;
			_changeMode.Hide(true);
			_changeModeText.Hide(true);
			_hardXPText.Hide(true);
			_hardRewanText.Hide(true);
			_hardCoinText.Hide(true);
			_hardHCText.Hide(true);
			_modeText.Hide(true);
		}
		else
		{
			if (GameManager.Instance.PlayerProfile.ShowHardModePopup == 1)
			{
				PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_HARD_MODE_UNLOCK"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "closePopup");
				GameManager.Instance.PlayerProfile.ShowHardModePopup = 2;
				GameManager.Instance.PlayerProfile.FixUnlockTower();
			}
			_changeMode.Hide(false);
			_changeModeText.Hide(false);
			_modeText.Hide(false);
			_modeText.Text = ((!GameManager.Instance.IsHardMode) ? LanguageTextManager.GetString("IDS_LEVEL_SELECT_NORMAL_MODE_NAME") : LanguageTextManager.GetString("IDS_LEVEL_SELECT_HARD_MODE_NAME"));
			_hardHCText.Hide(true);
			_hardRewanText.Hide(true);
			if (GameManager.Instance.IsHardMode)
			{
				_hardXPText.Hide(false);
				_hardCoinText.Hide(false);
				_uiTextMove.getTrans().localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				_hardXPText.Hide(true);
				_hardCoinText.Hide(true);
				_uiTextMove.getTrans().localScale = new Vector3(0f, 0f, 0f);
			}
		}
		string selectedTowerId = GameManager.Instance.SelectedTowerId;
		if (selectedTowerId != "dungeon_04")
		{
			if (selectedTowerId == "dungeon_05")
			{
				_hardCoinText.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL_SELECT_MULTIPLE_COINS"), (int)(GameManager.Instance.LateGameConst.HARD_MODE_BOSS_RUSH_SC_TIMES * 100f));
				BossRushManager.Instance.checkReset();
				setupBossRush();
				if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay && GameManager.Instance.IsHardMode)
				{
					_hardHCText.Hide(false);
				}
			}
			else
			{
				SetupNormalLevel();
			}
		}
		else
		{
			SetupDragonLevel();
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay && GameManager.Instance.IsHardMode)
			{
				_hardRewanText.Hide(false);
			}
		}
		if (selectedTowerId != "dungeon_05")
		{
			_recommondHp.localPosition = _hpAnchor.localPosition;
			_recommondRage.localPosition = _rageAnchor.localPosition;
			_recommondWeapon.localPosition = new Vector3(_recommondWeapon.localPosition.x, _recommondWeapon.localPosition.y, -1f);
			SetupRecommondWeaponOrArmor();
		}
		else
		{
			_recommondHp.localPosition = _hpAnchorBossRush.localPosition;
			_recommondRage.localPosition = _rageAnchorBossRush.localPosition;
			_recommondWeapon.localPosition = new Vector3(_recommondWeapon.localPosition.x, _recommondWeapon.localPosition.y, -200f);
		}
		SetupPotionHp();
		SetupPotionRage();
		SetupBtnLink();
	}

	public void SetupRecommondWeaponOrArmor()
	{
		if (_weaponStoreData != null)
		{
			string itemID = _weaponStoreData.Items[0].ItemID;
			ItemData itemData = GameManager.Instance.ItemDatabase[itemID];
			bool flag = false;
			if (GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemData) != null)
			{
				flag = true;
			}
			int storeItemMaxValue = CraftManager.GetStoreItemMaxValue(itemData);
			_maxValue.Text = LanguageTextManager.GetString("IDS_MAX") + " " + storeItemMaxValue;
			_recommendWeaponTitle.Text = LanguageTextManager.GetString("IDS_RECOMMEND_WEAPON");
			_buyAndEquipButton.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY_EQUIP");
			int num = 1;
			if (ItemData.GetItemType(itemData) == ItemData.ItemType.Weapon)
			{
				_attIcon.Hide(false);
				_defIcon.Hide(true);
				WeaponData weaponData = (WeaponData)itemData;
				num = weaponData._rareColor;
			}
			else if (ItemData.GetItemType(itemData) == ItemData.ItemType.Armor)
			{
				_attIcon.Hide(true);
				_defIcon.Hide(false);
				_recommendWeaponTitle.Text = LanguageTextManager.GetString("IDS_RECOMMEND_ARMOR");
				ArmorData armorData = (ArmorData)itemData;
				num = armorData._rareColor;
			}
			Transform transform = _weaponIconAnchor.Find("icon");
			if (null != transform)
			{
				Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
				Object.Destroy(transform.gameObject);
			}
			Transform transform2 = _weaponIconAnchor.Find("mask");
			if (null != transform2)
			{
				Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
				Object.Destroy(transform2.gameObject);
			}
			GameObject gameObject = Object.Instantiate(_weaponStoreData.StoreIcon) as GameObject;
			gameObject.name = "icon";
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _weaponIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, -1f);
			gameObject.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
			GameObject gameObject2 = Object.Instantiate(itemData.MaskPrefab) as GameObject;
			gameObject2.name = "mask";
			Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _weaponIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject2.transform.localPosition = new Vector3(0f, 0f, -1.1f);
			gameObject2.GetComponent<PackedSprite>().Color = itemData._maskColor;
			gameObject2.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
			Cost cost = new Cost();
			cost += _weaponStoreData.BuyCost;
			if (cost.HardCurrency > 0)
			{
				_weaponPrice.Text = "#" + cost.HardCurrency;
			}
			else
			{
				_weaponPrice.Text = "@" + cost.SoftCurrency;
			}
			if (GameManager.Instance.SelectedTowerId != "dungeon_04")
			{
				PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
				_promontionUI._originalInt = cost.HardCurrency;
				_promontionUI._addtionStr = "#";
				promotionData.addUI(_promontionUI);
			}
			else
			{
				_saleOffBg.Hide(true);
				_saleOffFlash.Hide(true);
				_saleOffText.Hide(true);
			}
			SpriteBase[] weaponBg = _weaponBg;
			foreach (SpriteBase spriteBase in weaponBg)
			{
				spriteBase.Hide(true);
			}
			_weaponBg[num - 1].Hide(false);
			_buyAndEquipButton.scriptWithMethodToInvoke = this;
			_buyAndEquipButton.methodToInvoke = "BuyAndEquipRecommendWeapon";
			if (flag)
			{
				_buyAndEquipButton.methodToInvoke = "EquipRecommendWeapon";
				_buyAndEquipButton.Text = LanguageTextManager.GetString("IDS_BUTTON_EQUIP");
			}
			_weaponForgeDesc.Text = StringUtils.GetEquipmentForgeStr(itemData._level, GetAttList(itemData));
			_weaponScore.Text = GetStoreItemScore(GetAttList(itemData), itemData).ToString();
			_detailButton.scriptWithMethodToInvoke = this;
			_detailButton.methodToInvoke = "ShowDetail";
			ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(itemData._class);
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
			int score = itemInventory.GetScore();
			int storeItemScore = GetStoreItemScore(GetAttList(itemData), itemData);
			if (storeItemScore > score)
			{
				_weaponScore.Text = storeItemScore + " U";
				_weaponScore.Color = Color.green;
			}
			else if (storeItemScore == score)
			{
				_weaponScore.Text = storeItemScore.ToString();
				_weaponScore.Color = Color.white;
			}
			else
			{
				_weaponScore.Text = storeItemScore + " D";
				_weaponScore.Color = Color.red;
			}
		}
	}

	private void ShowDetail()
	{
		if (HomeUIController.Instance.isShowingStageSelect)
		{
			AAds.Custom.Hide("goVip");
		}
		HomeUIController.Instance.isShowingCompare = true;
		PluginManager.Instance.ShowAd(false);
		string itemID = _weaponStoreData.Items[0].ItemID;
		ItemData data = GameManager.Instance.ItemDatabase[itemID];
		EquipAttList attList = GetAttList(data);
		ItemDetailController.Instance.ShowDetail(_weaponStoreData, data, attList, GetStoreItemScore(attList, data), ItemDetailController.ItemDetailMode.MODE_RECOMMEND_WEAPON, false);
	}

	private void SetupPotionHp()
	{
		if (_hpPotionStoreData == null)
		{
			_hpPotionStoreData = StoreUIController.Instance.GetStoreData("potion_hp");
			if (_hpPotionStoreData != null)
			{
				GameObject gameObject = Object.Instantiate(_hpPotionStoreData.StoreIcon) as GameObject;
				Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _hpPotionIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject.transform.localPosition = new Vector3(0f, -1f);
				gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			}
		}
		if (_hpPotionStoreData != null)
		{
			ItemData itemData = GameManager.Instance.ItemDatabase[_hpPotionStoreData._items[0].ItemID];
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemData);
			_hpPotionOwnText.Text = LanguageTextManager.GetString("IDS_OWN") + itemInventory.Amount;
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			_hpPrice.Text = "@ " + PotionManager.Instance.GetHpPotionPrice(currentLevel);
			_hpBuyText.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
			if (itemInventory.Amount >= GameManager.Instance.LateGameConst.MAX_HP_POTION_COUNT)
			{
				_hpBuyButton.controlIsEnabled = false;
				return;
			}
			_hpBuyButton.controlIsEnabled = true;
			_hpBuyButton.scriptWithMethodToInvoke = this;
			_hpBuyButton.methodToInvoke = "BuyPotionHp";
		}
	}

	private void SetupPotionRage()
	{
		if (_ragePotionStoreData == null)
		{
			_ragePotionStoreData = StoreUIController.Instance.GetStoreData("potion_rage");
			if (_ragePotionStoreData != null)
			{
				GameObject gameObject = Object.Instantiate(_ragePotionStoreData.StoreIcon) as GameObject;
				Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _ragePotionIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject.transform.localPosition = new Vector3(0f, -1f);
				gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			}
		}
		if (_ragePotionStoreData != null)
		{
			ItemData itemData = GameManager.Instance.ItemDatabase[_ragePotionStoreData._items[0].ItemID];
			ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemData);
			_ragePotionOwnText.Text = LanguageTextManager.GetString("IDS_OWN") + itemInventory.Amount;
			if (_ragePotionStoreData.BuyCost.HardCurrency > 0)
			{
				_ragePrice.Text = "# " + _ragePotionStoreData.BuyCost.HardCurrency;
			}
			else
			{
				_ragePrice.Text = "@ " + _ragePotionStoreData.BuyCost.SoftCurrency;
			}
			_rageBuyText.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
			_rageBuyButton.scriptWithMethodToInvoke = this;
			_rageBuyButton.methodToInvoke = "BuyPotionRage";
		}
	}

	public void TransitionComplete(UIPanelBase panel, EZTransition transition)
	{
		string message = LanguageTextManager.GetString("IDS_POPUP_UNLOCK_DUNHEON");
		string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
		PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePopup");
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public void GoToCombat()
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
		promotionData.removeUI(_promontionUI);
		if (!ShouldShowLevelRecommendWeapon())
		{
			DoGoToCombat();
			return;
		}
		AAds.Custom.Hide("goVip");
		HomeUIController.Instance.isSowingLevelRecommendWeapon = true;
		HomeUIController.Instance.isShowingStageSelect = true;
		HomeUIController.Instance.isShowingTowerSelect = true;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		LevelRecommendData levelRecommendData = GameManager.Instance.GetLevelRecommendData(selectedStageId);
		StoreData storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendWeaponId);
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_BACK");
		buttonConfig.script = this;
		buttonConfig._method = "DoGoToCombat";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_SHOP");
		buttonConfig2.script = this;
		buttonConfig2._method = "GoToStore";
		ButtonConfig buttonConfig3 = new ButtonConfig();
		buttonConfig3._text = LanguageTextManager.GetString("IDS_BUTTON_BUY_EQUIP");
		buttonConfig3.script = this;
		buttonConfig3._method = "BuyAndEquipLevelRecommendWeaponByPopup";
		PopupManager.Instance.ShowLevelRecommendWeapon(buttonConfig, buttonConfig2, buttonConfig3, storeData);
	}

	public bool ShouldShowLevelRecommendWeapon()
	{
		string selectedStageId = GameManager.Instance.SelectedStageId;
		if (string.Empty != GameManager.Instance.PlayerProfile.GetLevelRank(selectedStageId))
		{
			return false;
		}
		int num = GameManager.Instance.PlayerProfile.GetLevelEnterTime(selectedStageId) + 1;
		if (num % 3 == 1)
		{
			return false;
		}
		LevelRecommendData levelRecommendData = GameManager.Instance.GetLevelRecommendData(selectedStageId);
		if (levelRecommendData == null)
		{
			return false;
		}
		int equippedWeaponScore = GameManager.Instance.PlayerProfile.GetEquippedWeaponScore();
		if (equippedWeaponScore >= levelRecommendData._weaponScore)
		{
			return false;
		}
		return true;
	}

	public void DoGoToCombat()
	{
		AAds.Custom.Hide("goVip");
		HomeUIController.Instance.isSowingLevelRecommendWeapon = false;
		HomeUIController.Instance.isShowingStageSelect = false;
		HomeUIController.Instance.isShowingTowerSelect = false;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
		promotionData.removeUI(_bossRushPromotion);
		string selectedStageId = GameManager.Instance.SelectedStageId;
		GameManager.Instance.PlayerProfile.AddLevelEnterTime(selectedStageId);
		PopupManager.Instance.Close();
		SoundManager.Instance.PlaySoundEffect("ui_button_fight");
		GameManager.Instance.GotoState(GameManager.State.COMBAT);
	}

	private bool tryWarningInventroySpace()
	{
		int weaponAndArmorCount = GameManager.Instance.PlayerProfile.PlayerInventory.GetWeaponAndArmorCount();
		int inventoryALertLine = GameManager.Instance.LateGameConst.InventoryALertLine;
		if (weaponAndArmorCount >= inventoryALertLine)
		{
			string midMessage = LanguageTextManager.GetString("IDS_WARNING_NOT_ENOUGH_INVENTORY");
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
			buttonConfig.script = this;
			buttonConfig._method = "GoToInventory";
			ButtonConfig buttonConfig2 = new ButtonConfig();
			buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_CONTINUE");
			buttonConfig2.script = this;
			buttonConfig2._method = "GoToCombat";
			PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
			return true;
		}
		return false;
	}

	public void OnBossRushSelectButtonInput(ref POINTER_INFO ptr)
	{
		if (_blockButton || ptr.evt != POINTER_INFO.INPUT_EVENT.TAP || ptr.targetObj.Data == null)
		{
			return;
		}
		int num = (int)ptr.targetObj.Data;
		if (!_bossRushButtonControllers[num].canClick())
		{
			return;
		}
		GameManager.Instance.SelectedStageId = BossRushManager.Instance.getLevelId(num);
		bool isHc = false;
		int reward = BossRushManager.Instance.getReward(out isHc, num);
		if (isHc && GameManager.Instance.checkIsHCWillFull(reward))
		{
			return;
		}
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			if (!tryWarningInventroySpace())
			{
				GoToCombat();
			}
			return;
		}
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance._isAutoMatchMode)
			{
				PGSNetworkManager.Instance.CreateRoom();
			}
			else
			{
				PGSNetworkManager.Instance.InviteFriends();
			}
		}
		else
		{
			NetworkManager.Instance.LaunchServer();
		}
	}

	public void OnLevelSelectButtonInput(ref POINTER_INFO ptr)
	{
		if (_blockButton || ptr.evt != POINTER_INFO.INPUT_EVENT.TAP || ptr.targetObj.Data == null)
		{
			return;
		}
		GameManager.Instance.SelectedStageId = (string)ptr.targetObj.Data;
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			if (!tryWarningInventroySpace())
			{
				GoToCombat();
			}
		}
		else
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (PGSNetworkManager.UsingPGS)
			{
				if (PGSNetworkManager.Instance._isAutoMatchMode)
				{
					PGSNetworkManager.Instance.CreateRoom();
				}
				else
				{
					PGSNetworkManager.Instance.InviteFriends();
				}
			}
			else
			{
				NetworkManager.Instance.LaunchServer();
			}
		}
		IntentionManager.Instance.onExitLevelRecommend(_weaponStoreData._items[0].ItemID);
	}

	public void BackToTowerSelect()
	{
		if (!_blockButton)
		{
			PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
			promotionData.removeUI(_bossRushPromotion);
			promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
			promotionData.removeUI(_promontionUI);
			HomeUIController.Instance.GoToStageSelect();
			SoundManager.Instance.PlaySoundEffect("ui_button_back");
			HomeUIController.Instance.isShowingStageSelect = false;
			HomeUIController.Instance.isShowingTowerSelect = true;
			AAds.Custom.Hide("goVip");
		}
	}

	public void EquipRecommendWeapon()
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[_weaponStoreData._items[0].ItemID];
		ItemInfo itemInfo = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemData).ItemInfo;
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
		PlayerSimple.Instance.UpdateEquips();
		StoreUIController.Instance.RefreshBasicValue();
	}

	public void BuyAndEquipLevelRecommendWeaponByPopup()
	{
		BuyAndEquipLevelRecommendWeapon(true);
	}

	public void BuyAndEquipLevelRecommendWeapon()
	{
		BuyAndEquipLevelRecommendWeapon(false);
	}

	public void BuyAndEquipLevelRecommendWeapon(bool isPopup)
	{
		string selectedStageId = GameManager.Instance.SelectedStageId;
		LevelRecommendData levelRecommendData = GameManager.Instance.GetLevelRecommendData(selectedStageId);
		StoreData storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendWeaponId);
		Cost cost = new Cost();
		cost += storeData.BuyCost;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
		if (promotionData.isInTime())
		{
			cost.HardCurrency = promotionData.scaleInt(cost.HardCurrency);
			cost.SoftCurrency = promotionData.scaleInt(cost.SoftCurrency);
		}
		if (GameManager.Instance.PlayerProfile.TryApplyCost(storeData.BuyCost, "EquipRecommendWeapon " + storeData._displayName, "DEBIT_IN_APP_PURCHASE", "EquipRecommendWeapon " + storeData._displayName))
		{
			SoundManager.Instance.PlaySoundEffect("ui_equip");
			ItemData itemData = GameManager.Instance.ItemDatabase[storeData._items[0].ItemID];
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			EquipAttList attList = GetAttList(itemData);
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, attList, 1);
			if (null != itemData)
			{
				switch (ItemData.GetItemType(itemData))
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
			SetupRecommondWeaponOrArmor();
			PopupManager.Instance.DisableLevelRecommendRightButton();
			IntentionManager.Instance.IsBuyRecommned = true;
			PluginManager.HcConsumeType2 type = ((!isPopup) ? PluginManager.HcConsumeType2.stageSelect : PluginManager.HcConsumeType2.popup);
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_RECOMMEND, itemData._nameId, type, PluginManager.HcConsumeType3.weapon, cost.HardCurrency);
		}
		else
		{
			HomeUIController.Instance.isSowingLevelRecommendWeapon = false;
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (storeData.BuyCost.HardCurrency > 0)
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
			else
			{
				PopupManager.Instance.ShowScNotEnough();
			}
		}
	}

	public void BuyAndEquipRecommendWeapon()
	{
		AAds.Custom.Hide("goVip");
		Cost cost = new Cost();
		cost += _weaponStoreData.BuyCost;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Recommended_weapon_discount");
		if (promotionData.isInTime())
		{
			cost.HardCurrency = promotionData.scaleInt(cost.HardCurrency);
			cost.SoftCurrency = promotionData.scaleInt(cost.SoftCurrency);
		}
		if (GameManager.Instance.PlayerProfile.TryApplyCost(_weaponStoreData.BuyCost, "EquipRecommendWeapon " + _weaponStoreData._displayName, "DEBIT_IN_APP_PURCHASE", "EquipRecommendWeapon " + _weaponStoreData._displayName))
		{
			SoundManager.Instance.PlaySoundEffect("ui_equip");
			ItemData itemData = GameManager.Instance.ItemDatabase[_weaponStoreData._items[0].ItemID];
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			EquipAttList attList = GetAttList(itemData);
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, attList, 1);
			if (null != itemData)
			{
				switch (ItemData.GetItemType(itemData))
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
			SetupRecommondWeaponOrArmor();
			string message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePopup");
			IntentionManager.Instance.IsBuyRecommned = true;
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_RECOMMEND, itemData._nameId, PluginManager.HcConsumeType2.stageSelect, cost.HardCurrency);
		}
		else
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (_weaponStoreData.BuyCost.HardCurrency > 0)
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
			else
			{
				PopupManager.Instance.ShowScNotEnough();
			}
		}
	}

	public void BuyPotionHp()
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[_hpPotionStoreData._items[0].ItemID];
		Cost cost = new Cost();
		cost.HardCurrency = 0;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		cost.SoftCurrency = PotionManager.Instance.GetHpPotionPrice(currentLevel);
		if (GameManager.Instance.PlayerProfile.TryApplyCost(cost, "Buy HP Potion", "DEBIT_IN_APP_PURCHASE", "Buy HP Potion"))
		{
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, 1);
			RefreshHpPotionCount();
			SoundManager.Instance.PlaySoundEffect("ui_buy_sc");
		}
		else
		{
			AAds.Custom.Hide("goVip");
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			PopupManager.Instance.ShowScNotEnough();
		}
	}

	public void BuyPotionRage()
	{
		if (GameManager.Instance.PlayerProfile.TryApplyCost(_ragePotionStoreData.BuyCost, "Buy Rage Potion ", "DEBIT_IN_APP_PURCHASE", "Buy Rage Potion"))
		{
			ItemData itemData = GameManager.Instance.ItemDatabase[_ragePotionStoreData._items[0].ItemID];
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, 1);
			RefreshRagePotionCount();
			SoundManager.Instance.PlaySoundEffect("ui_buy_sc");
		}
		else
		{
			AAds.Custom.Hide("goVip");
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (_ragePotionStoreData.BuyCost.HardCurrency > 0)
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
			else
			{
				PopupManager.Instance.ShowScNotEnough();
			}
		}
	}

	public void RefreshHpPotionCount()
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[_hpPotionStoreData._items[0].ItemID];
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemData);
		int amount = itemInventory.Amount;
		_hpPotionOwnText.Text = LanguageTextManager.GetString("IDS_OWN") + amount;
		if (amount >= GameManager.Instance.LateGameConst.MAX_HP_POTION_COUNT)
		{
			_hpBuyButton.controlIsEnabled = false;
		}
	}

	public void RefreshRagePotionCount()
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[_ragePotionStoreData._items[0].ItemID];
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(itemData);
		int amount = itemInventory.Amount;
		_ragePotionOwnText.Text = LanguageTextManager.GetString("IDS_OWN") + amount;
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
}
