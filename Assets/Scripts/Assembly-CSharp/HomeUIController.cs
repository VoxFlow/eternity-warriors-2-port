using System.Collections;
using Glu.Plugins.AInAppPurchase;
using Glu.Plugins.ASocial;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class HomeUIController : MonoBehaviour
{
	public UIPanelManager _panelManager;

	public UIButton _inventoryBack;

	public UIButton _storeBack;

	public UIButton _upgradeBack;

	public UIPanelTab _storeTab;

	public UIPanelTab _inventoryTab;

	public SpriteText _inventoryCountText;

	public Color _inventoryColorSafe;

	public Color _inventoryColorWarnning;

	public Color _inventoryColorFull;

	public UIPanel _serverCfg;

	private ServerCfgController _serverCfgController;

	private GameObject _shopFlash;

	public Animation _moveToTowerAnimation;

	public AnimationClip _moveToTowerAnimClip;

	public float _moveToTowerAnimSpeed = 1f;

	private static HomeUIController _instance;

	private bool _gotoInventory;

	private bool _gotoStore;

	private bool _gotoLevelSelect;

	private bool _gotoLobby;

	private bool _gotoGCLobby;

	private bool _gotoSkill;

	private bool _gotoTowerSelect;

	private bool _gotoOption;

	public bool isShowingHcNotEnough;

	public bool isShowingAnyPopUp;

	public bool isShowingStore;

	public bool isShowingInventory;

	public bool isShowingSkills;

	public bool isShowingQuest;

	public bool isShowingStageSelect;

	public bool isShowingTowerSelect;

	public bool isShowingMultiplayLobby;

	public bool isShowingMultiplayerRoom;

	public bool isShowingMatchPlayer;

	public bool isShowingMatchPlayerCancel;

	public bool isShowingOptions;

	public bool isShowingCompare;

	public bool isShowingPackDetails;

	public bool isShowingEquipmentUpgrade;

	public bool isShowingDailyBonus;

	public bool GangnumIsShown;

	public bool isRenownPointsShown;

	public bool isShowingIAPPackDetails;

	public bool isSowingLevelRecommendWeapon;

	public bool isShowingMysteryBox;

	public bool ignoreBackKey;

	public bool isShowingMessageClose;

	public bool isShowingPVP;

	public bool isShowingLeaderBoards;

	public bool isShowingRewards;

	public bool isShowingChallengeFriends;

	public bool isShowingCancel;

	public bool isShowingTournamentReward;

	private bool waitingAFrame;

	public bool IsGameLoaded;

	public bool IAPPromotionIsShown;

	private bool _gotoDragonTitle;

	private bool _firstGotoInventory = true;

	private bool _gotoPvpLobby;

	private bool _gotoPracticeLobby;

	private bool _gotoPromotionIAP;

	private bool _isThereNewInInventory;

	private bool _dontChcekForceUpdate;

	public ServerCfgController ServerController
	{
		get
		{
			return _serverCfgController;
		}
	}

	public static HomeUIController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(HomeUIController)) as HomeUIController;
			}
			return _instance;
		}
	}

	public bool IsThereNewInInventory
	{
		get
		{
			return _isThereNewInInventory;
		}
		set
		{
			_isThereNewInInventory = value;
		}
	}

	public bool IsAtMainMenu
	{
		get
		{
			if (!isShowingAnyPopUp && !isShowingStore && !isShowingInventory && !isShowingSkills && !isShowingQuest && !isShowingStageSelect && !isShowingTowerSelect && !isShowingMultiplayLobby && !isShowingOptions && !isShowingMysteryBox)
			{
				return true;
			}
			return false;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		EnableTab(false);
		HomeStatesBarController.Instance.Show(false);
		_panelManager = GetComponent<UIPanelManager>();
		_serverCfgController = _serverCfg.GetComponent<ServerCfgController>();
		if (!GWalletHelper.IsGWalletDisplayActive())
		{
			GWalletHelper.ShowNotification("LAUNCH");
		}
		_firstGotoInventory = true;
		Transform[] componentsInChildren = this.GetComponentsInChildrenU4<Transform>();
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if ((transform.name == "PlayerCount" || transform.name == "ServerText") && (bool)transform.gameObject && transform.gameObject.activeSelf && (bool)transform.parent && (bool)transform.parent.gameObject && transform.parent.gameObject.name == "LobbyPanel")
			{
				transform.gameObject.SetActive(false);
			}
			if (AJavaTools.Properties.IsBuildTStore() && (transform.name == "ButtonMoreGames" || transform.name == "MoreGameButton") && (bool)transform.gameObject && transform.gameObject.activeSelf)
			{
				transform.gameObject.SetActive(false);
			}
		}
	}

	private void Start()
	{
		if (null != GameManager.Instance)
		{
			_gotoInventory = GameManager.Instance.GoToInventory;
			_gotoStore = GameManager.Instance.GoToStore;
			_gotoLevelSelect = GameManager.Instance.GoToLevelSelect;
			_gotoLobby = GameManager.Instance.GoToLobby;
			_gotoSkill = GameManager.Instance.GoToSkill;
			_gotoTowerSelect = GameManager.Instance.GotoTowerSelect;
			_gotoOption = GameManager.Instance.GoToOption;
			_gotoGCLobby = GameManager.Instance.GoToGCLobby;
			_gotoDragonTitle = GameManager.Instance.GoToDratonTitle;
			_gotoPvpLobby = GameManager.Instance.GoToPvpLobby;
			_gotoPracticeLobby = GameManager.Instance.GoToPracticeLobby;
			_gotoPromotionIAP = GameManager.Instance.GoToPromotionIAP;
			if (!_gotoInventory && !_gotoStore && !_gotoLevelSelect && !_gotoLobby && !_gotoGCLobby && !_gotoSkill && !_gotoTowerSelect && !_gotoPvpLobby && !_gotoPracticeLobby && !_gotoPromotionIAP && TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish)
			{
				if (GameManager.Instance.FirstEnterMainMenu)
				{
					GameManager.Instance.FirstEnterMainMenu = false;
					if (GameManager.Instance.NeedShowPlayHaven)
					{
						GameManager.Instance.NeedShowPlayHaven = false;
						PluginManager.Instance.ShowPlayHaven_LaunchGame();
					}
					if (MissionManager.Instance != null)
					{
						MissionManager.Instance.ReportAllReportAchievements();
					}
				}
				else
				{
					DailyBonusManager.Instance.CheckDailyBonus();
					AAds.Tapjoy.GetPoints();
					AAds.Tapjoy.ClearPoints();
				}
			}
			IAPManager._isIapOn = true;
		}
		InitTabs();
		AInAppPurchase.QueryOwnedItems();
		IsGameLoaded = true;
	}

	private void InitTabs()
	{
		_storeTab.Text = LanguageTextManager.GetString("IDS_BUTTON_SHOP");
		_storeTab.scriptWithMethodToInvoke = this;
		_storeTab.methodToInvoke = "OnTabStoreTapped";
		_inventoryTab.Text = LanguageTextManager.GetString("IDS_BUTTON_INVENTORY");
		_inventoryTab.scriptWithMethodToInvoke = this;
		_inventoryTab.methodToInvoke = "OnTabInventoryTapped";
	}

	private void updateInput()
	{
		if (waitingAFrame)
		{
			waitingAFrame = false;
			isShowingCompare = false;
			if (!isShowingPVP)
			{
				ItemDetailController.Instance.Hide();
				EnableTab(false);
			}
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (!Input.GetKeyUp(KeyCode.Escape))
#else
		if (!EW2Keys.GetKeyUp(KeyCode.Escape))
#endif
		{
			return;
		}
		if (isShowingHcNotEnough)
		{
			isShowingHcNotEnough = false;
			PopupManager.Instance.Close();
			if (isShowingEquipmentUpgrade)
			{
				GoToEquipmentUpgrade();
			}
			if (isShowingPackDetails)
			{
				DoGoToStore();
			}
			else if (isShowingCompare)
			{
				DoGoToStore();
			}
			else if (isShowingStore)
			{
				DoGoToStore();
			}
			else if (isShowingInventory)
			{
				DoGoToInventory();
			}
			else if (isShowingSkills)
			{
				GoToSkillUpgrade();
			}
			else if (isShowingStageSelect)
			{
				GoToLevelSelect();
			}
			else if (isShowingTowerSelect)
			{
				GoToStageSelect();
			}
			else if (isShowingSkills)
			{
				GoToSkillUpgrade();
			}
			else
			{
				EnableTab(false);
			}
		}
		else
		{
			if (GangnumIsShown)
			{
				return;
			}
			if (IAPPromotionIsShown)
			{
				IAPPromotionIsShown = false;
				PromotionIAPController.Instance.OnBackToHome();
			}
			else if (isShowingIAPPackDetails)
			{
				IAPPackDetailController.Instance.CloseIAPPackDetail();
			}
			else if (isShowingAnyPopUp)
			{
				isShowingAnyPopUp = false;
				PopupManager.Instance.Close();
				if (isShowingStore)
				{
					GoToStore();
				}
				else if (!isShowingStageSelect)
				{
				}
			}
			else if (isShowingMysteryBox)
			{
				if (isShowingCompare)
				{
					ItemDetailController.Instance.Hide();
					isShowingCompare = false;
				}
				else if (!ignoreBackKey)
				{
					isShowingMysteryBox = false;
					MBoxUIController.Instance.back();
				}
			}
			else if (isShowingStore && !isShowingCompare && !isShowingPackDetails && !isShowingDailyBonus)
			{
				if (StoreUIController.Instance.isShowingCurreny)
				{
					StoreUIController.Instance.isShowingCurreny = false;
				}
				StoreUIController.Instance.BackButtonTapped();
			}
			else if (isShowingInventory && !isShowingCompare && !isShowingEquipmentUpgrade && !isShowingDailyBonus)
			{
				InventoryController.Instance.BackButtonTapped();
			}
			else if (isShowingSkills)
			{
				SkillUpgradeController.Instance.BackButtonTapped();
			}
			else if (isShowingQuest)
			{
				MissionUIController.Instance.CloseMissionPanel();
			}
			else if (isShowingStageSelect && !isShowingMultiplayLobby)
			{
				if (isShowingCompare)
				{
					isShowingCompare = false;
					ItemDetailController.Instance.Hide();
				}
				else if (!isSowingLevelRecommendWeapon && !LevelSelectController.Instance.BlockButton)
				{
					LevelSelectController.Instance.BackToTowerSelect();
					isShowingStageSelect = false;
					AAds.Custom.Hide("goVip");
				}
			}
			else if (isShowingTowerSelect && !isShowingMultiplayLobby)
			{
				GoToHome();
				isShowingTowerSelect = false;
			}
			else if (isShowingMultiplayLobby)
			{
				if (!isShowingCompare)
				{
					if (isShowingMatchPlayer)
					{
						if (!isShowingMatchPlayerCancel)
						{
							isShowingMatchPlayer = false;
							LobbyController.Instance.Back();
						}
					}
					else if (isShowingStageSelect)
					{
						if (!LevelSelectController.Instance.BlockButton)
						{
							isShowingStageSelect = false;
							isShowingTowerSelect = true;
							LevelSelectController.Instance.BackToTowerSelect();
						}
					}
					else if (isShowingTowerSelect && !isShowingMultiplayerRoom)
					{
						isShowingTowerSelect = false;
						isShowingStageSelect = false;
						isShowingMatchPlayerCancel = false;
						isShowingMatchPlayer = false;
						StageSelectController.Instance.BackToHome();
						DoGoToLobby();
					}
					else if (isShowingMultiplayerRoom)
					{
						isShowingTowerSelect = false;
						isShowingStageSelect = false;
						isShowingMultiplayerRoom = false;
						isShowingMatchPlayerCancel = false;
						isShowingMatchPlayer = false;
						RoomController.Instance.BackToLobby();
					}
					else
					{
						isShowingTowerSelect = false;
						isShowingStageSelect = false;
						isShowingMultiplayerRoom = false;
						isShowingMultiplayLobby = false;
						isShowingMatchPlayerCancel = false;
						isShowingMatchPlayer = false;
						GoToHome();
					}
				}
				else
				{
					waitingAFrame = true;
				}
			}
			else if (isShowingOptions)
			{
				isShowingOptions = false;
				OptionsController.Instance.BackButtonTapped();
			}
			else if (isShowingEquipmentUpgrade)
			{
				InventoryController.Instance.BackButtonTapped();
				DoGoToInventory();
			}
			else if (isShowingCompare)
			{
				ItemDetailController.Instance.Hide();
				EnableTab(false);
				isShowingCompare = false;
				if (!isShowingPVP)
				{
					if (isShowingInventory)
					{
						DoGoToInventory();
					}
					else
					{
						DoGoToStore();
					}
				}
			}
			else if (isShowingPackDetails)
			{
				ItemPackDetailController.Instance.ClosePackDetail();
				EnableTab(false);
				isShowingPackDetails = false;
				if (isShowingStore)
				{
					DoGoToStore();
				}
			}
			else if (isShowingDailyBonus)
			{
				isShowingDailyBonus = false;
				DailyBonusUIControler.Instance.CloseDailyBonus();
			}
			else if (isRenownPointsShown)
			{
				isRenownPointsShown = false;
				GoToHome();
				MainMenuController.Instance.CheckDragonTitleTip();
			}
			else if (!isShowingMessageClose && !isShowingPVP && !isShowingRewards && !GWalletHelper.IsGWalletDisplayActive())
			{
				isShowingAnyPopUp = true;
				ButtonConfig buttonConfig = new ButtonConfig();
				buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
				buttonConfig.script = this;
				buttonConfig._method = "DoExit";
				ButtonConfig buttonConfig2 = new ButtonConfig();
				buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
				buttonConfig2.script = this;
				buttonConfig2._method = "DoClosePopup";
				PopupManager.Instance.ShowPopup(LanguageTextManager.GetString("IDS_EXIT_TITLE"), LanguageTextManager.GetString("IDS_EXIT_PROMPT"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
			}
		}
	}

	private void DoClosePopup()
	{
		isShowingAnyPopUp = false;
		PopupManager.Instance.Close();
	}

	private void DoExit()
	{
		ANotificationManager.ClearScheduledNotifications();
		PluginPushNotifications.AddLocalPushNotication();
		AStats.Flurry.EndSession();
		StartCoroutine(CoQuit());
	}

	private IEnumerator CoQuit()
	{
		yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Application.Quit();
	}

	private void resumeGame()
	{
		Time.timeScale = 1f;
	}

	private void Update()
	{
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			updateInput();
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		else if (Input.GetKeyUp(KeyCode.Escape))
#else
		else if (EW2Keys.GetKeyUp(KeyCode.Escape))
#endif
		{
			if (Time.timeScale > 0.001f)
			{
				Time.timeScale = 0f;
			}
			AJavaTools.UI.ShowExitPrompt(base.gameObject.name, "resumeGame");
		}
		if (_gotoInventory)
		{
			GameManager.Instance.GoToInventory = false;
			_gotoInventory = false;
			InventoryController.Instance.DirectBackToLevelSelect = true;
			DoGoToInventory();
			if (TutorialManager.Instance.IsTutorialUI)
			{
				BeginTutorialUI();
			}
		}
		else if (_gotoStore)
		{
			GameManager.Instance.GoToStore = false;
			_gotoStore = false;
			DoGoToStore();
			if (GameManager.Instance.NeedTryShowFailRecommendInStore)
			{
				GameManager.Instance.NeedTryShowFailRecommendInStore = false;
				string selectedStageId = GameManager.Instance.SelectedStageId;
				LevelRecommendData levelRecommendData = GameManager.Instance.GetLevelRecommendData(selectedStageId);
				int drugCount = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0);
				int drugCount2 = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(1);
				EW_EQUIP_TYPE armorTypeNeedImproveMost = GameManager.Instance.PlayerProfile.GetArmorTypeNeedImproveMost(levelRecommendData._armorScore);
				if (armorTypeNeedImproveMost != EW_EQUIP_TYPE.MAX)
				{
					StoreData storeData = null;
					switch (armorTypeNeedImproveMost)
					{
					case EW_EQUIP_TYPE.ARM:
						storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorArm);
						break;
					case EW_EQUIP_TYPE.BREAST:
						storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorBreast);
						break;
					case EW_EQUIP_TYPE.HELM:
						storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorHead);
						break;
					case EW_EQUIP_TYPE.LEG:
						storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorLeg);
						break;
					case EW_EQUIP_TYPE.SHOUDER:
						storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorShoulder);
						break;
					}
					if (storeData != null)
					{
						ButtonConfig buttonConfig = new ButtonConfig();
						buttonConfig.script = this;
						buttonConfig._method = "ClosePopup";
						buttonConfig._text = LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE");
						ButtonConfig buttonConfig2 = new ButtonConfig();
						buttonConfig2.script = this;
						buttonConfig2._method = "BuyAndEquipLevelRecommendArmor";
						buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_BUY_EQUIP");
						PopupManager.Instance.ShowLevelRecommendArmor(null, buttonConfig, buttonConfig2, storeData);
					}
				}
				else if (drugCount < GameManager.Instance.LateGameConst.hpPotionRecommendLine)
				{
					ButtonConfig buttonConfig3 = new ButtonConfig();
					buttonConfig3.script = this;
					buttonConfig3._method = "ClosePopup";
					buttonConfig3._text = LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE");
					ButtonConfig buttonConfig4 = new ButtonConfig();
					buttonConfig4.script = this;
					buttonConfig4._method = "BuyRecommendHpPotion";
					buttonConfig4._text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
					string hpRecommendStoreId = GameManager.Instance.LateGameConst.hpRecommendStoreId;
					StoreData storeData2 = StoreDataManager.Instance.GetStoreData(hpRecommendStoreId);
					PopupManager.Instance.ShowLevelRecommendHpPotion(null, buttonConfig3, buttonConfig4, storeData2);
				}
				else if (drugCount2 < GameManager.Instance.LateGameConst.ragePotionRecommendLine)
				{
					ButtonConfig buttonConfig5 = new ButtonConfig();
					buttonConfig5.script = this;
					buttonConfig5._method = "ClosePopup";
					buttonConfig5._text = LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE");
					ButtonConfig buttonConfig6 = new ButtonConfig();
					buttonConfig6.script = this;
					buttonConfig6._method = "BuyRecommendRagePotion";
					buttonConfig6._text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
					string rageRecommendStoreId = GameManager.Instance.LateGameConst.rageRecommendStoreId;
					StoreData storeData3 = StoreDataManager.Instance.GetStoreData(rageRecommendStoreId);
					PopupManager.Instance.ShowLevelRecommendRagePotion(null, buttonConfig5, buttonConfig6, storeData3);
				}
			}
		}
		else if (_gotoGCLobby)
		{
			GameManager.Instance.GoToGCLobby = false;
			_gotoGCLobby = false;
			GoToGCLobby();
		}
		else if (_gotoLevelSelect)
		{
			GameManager.Instance.GoToLevelSelect = false;
			_gotoLevelSelect = false;
			string selectedStageId2 = GameManager.Instance.SelectedStageId;
			if (!GameManager.Instance.LevelManager.IsEndLessModeUnlockMessageShowed(selectedStageId2) && GameManager.Instance.LevelManager.IsNormalModeLast(selectedStageId2))
			{
				GameManager.Instance.LevelManager.SetEndlessModeUnlockShowed(selectedStageId2);
			}
			GoToLevelSelect();
		}
		else if (_gotoLobby)
		{
			GameManager.Instance.GoToLobby = false;
			_gotoLobby = false;
			DoGoToLobby();
		}
		else if (_gotoSkill)
		{
			GameManager.Instance.GoToSkill = false;
			_gotoSkill = false;
			GoToSkillUpgrade();
		}
		else if (_gotoTowerSelect)
		{
			GameManager.Instance.GotoTowerSelect = false;
			_gotoTowerSelect = false;
			GoToSinglePlay();
		}
		else if (_gotoOption)
		{
			GoToOption();
		}
		else if (_gotoDragonTitle)
		{
			GameManager.Instance.GoToDratonTitle = false;
			_gotoDragonTitle = false;
			GoToDragonTitle();
		}
		else if (_gotoPvpLobby)
		{
			GameManager.Instance.GoToPvpLobby = false;
			_gotoPvpLobby = false;
			if (PvPManager.Instance.IsPractice)
			{
				PvPManager.Instance.EnterPracticeLobby(false);
			}
			else
			{
				PvPManager.Instance.enterPvPLobby();
			}
		}
		else if (_gotoPracticeLobby)
		{
			GameManager.Instance.GoToPracticeLobby = false;
			_gotoPracticeLobby = false;
			PvPManager.Instance.EnterPracticeLobby(false);
		}
		else if (_gotoPromotionIAP)
		{
			GameManager.Instance.GoToPromotionIAP = false;
			_gotoPromotionIAP = false;
			GoToPromotionIAP();
		}
		if (GameManager.Instance.GCInviteState != 0)
		{
			GameManager.Instance.GCInviteState = 0;
			StartCoroutine(DelayHandleGCInvite(2f));
		}
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public void BuyRecommendRagePotion()
	{
		string rageRecommendStoreId = GameManager.Instance.LateGameConst.rageRecommendStoreId;
		StoreData storeData = StoreDataManager.Instance.GetStoreData(rageRecommendStoreId);
		ItemData itemData = GameManager.Instance.ItemDatabase[storeData.Items[0].ItemID];
		Cost storeItemBuyCost = UiUtils.GetStoreItemBuyCost(storeData);
		if (GameManager.Instance.PlayerProfile.TryApplyCost(storeItemBuyCost, "Buy Recommended Rage Potion", "DEBIT_IN_APP_PURCHASE", "Buy Recommended Rage Potion"))
		{
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, storeData.Items[0].Count);
			string message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePopup");
			StoreUIController.Instance.RefreshOwnCount();
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_RECOMMEND, " ", PluginManager.HcConsumeType2.popup, PluginManager.HcConsumeType3.rage, storeItemBuyCost.HardCurrency);
		}
		else
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (storeItemBuyCost.HardCurrency > 0)
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
			else
			{
				PopupManager.Instance.ShowScNotEnough();
			}
		}
	}

	public void BuyRecommendHpPotion()
	{
		int drugCount = GameManager.Instance.PlayerProfile.PlayerInventory.GetDrugCount(0);
		int num = GameManager.Instance.LateGameConst.hpPotionRecommendLine - drugCount;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		int hpPotionPrice = PotionManager.Instance.GetHpPotionPrice(currentLevel);
		int num2 = num * hpPotionPrice;
		int currentSoftCurrency = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
		if (currentSoftCurrency > num2)
		{
			string hpRecommendStoreId = GameManager.Instance.LateGameConst.hpRecommendStoreId;
			StoreData storeData = StoreDataManager.Instance.GetStoreData(hpRecommendStoreId);
			ItemData itemData = GameManager.Instance.ItemDatabase[storeData.Items[0].ItemID];
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, num);
			string message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePopup");
			StoreUIController.Instance.RefreshOwnCount();
			string selectedStageId = GameManager.Instance.SelectedStageId;
			FlurryManager.Instance.SendEvent_BuyRecommendHpPotionInPopup(selectedStageId, currentLevel);
		}
		else
		{
			PopupManager.Instance.ShowScNotEnough();
		}
	}

	public void BuyAndEquipLevelRecommendArmor()
	{
		string selectedStageId = GameManager.Instance.SelectedStageId;
		LevelRecommendData levelRecommendData = GameManager.Instance.GetLevelRecommendData(selectedStageId);
		EW_EQUIP_TYPE armorTypeNeedImproveMost = GameManager.Instance.PlayerProfile.GetArmorTypeNeedImproveMost(levelRecommendData._armorScore);
		StoreData storeData = null;
		switch (armorTypeNeedImproveMost)
		{
		case EW_EQUIP_TYPE.ARM:
			storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorArm);
			break;
		case EW_EQUIP_TYPE.BREAST:
			storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorBreast);
			break;
		case EW_EQUIP_TYPE.HELM:
			storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorHead);
			break;
		case EW_EQUIP_TYPE.LEG:
			storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorLeg);
			break;
		case EW_EQUIP_TYPE.SHOUDER:
			storeData = StoreDataManager.Instance.GetStoreData(levelRecommendData._recommendArmorShoulder);
			break;
		}
		if (GameManager.Instance.PlayerProfile.TryApplyCost(storeData.BuyCost, "EquipRecommendArmor " + storeData._displayName, "DEBIT_IN_APP_PURCHASE", "EquipRecommendArmor " + storeData._displayName))
		{
			SoundManager.Instance.PlaySoundEffect("ui_equip");
			ItemData itemData = GameManager.Instance.ItemDatabase[storeData._items[0].ItemID];
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			EquipAttList attList = UiUtils.GetAttList(itemData);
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
			string message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_HUGE_SUCCESSFUL");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePopup");
			PluginManager.Instance.trackHcConsume(PluginManager.HcSource.E_HCS_RECOMMEND, itemData._nameId, PluginManager.HcConsumeType2.popup, PluginManager.HcConsumeType3.armor, storeData.BuyCost.HardCurrency);
		}
		else
		{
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

	private IEnumerator DelayHandleGCInvite(float time)
	{
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE;
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Debug.Log("DelayHandleGCInvite:" + time);
	}

	private void GoToPanel(string name)
	{
		if (null != _panelManager)
		{
			_panelManager.BringIn(name);
		}
	}

	private void GoToPanel(int index)
	{
		if (null != _panelManager)
		{
			_panelManager.BringIn(index);
		}
	}

	public void GoToBlackSmith()
	{
		_panelManager.Dismiss();
		_panelManager.BringIn("BlackSmithPanel");
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
	}

	public void GoToMBox()
	{
		isShowingMysteryBox = true;
		SoundManager.Instance.PlaySoundEffect("ui_inventory_open");
		HomeStatesBarController.Instance.Show(true);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = MBoxUIController.Instance.handCtrl;
		_panelManager.BringIn("MBoxPanel");
		MBoxUIController.Instance.show();
		EnableTab(false);
	}

	public void GoToHome()
	{
		isShowingAnyPopUp = false;
		isShowingStore = false;
		isShowingInventory = false;
		isShowingSkills = false;
		isShowingQuest = false;
		isShowingStageSelect = false;
		isShowingTowerSelect = false;
		isShowingMultiplayLobby = false;
		isShowingOptions = false;
		isShowingMysteryBox = false;
		NetworkManager.Instance.IsPVPEnabled = false;
		if ((bool)AndroidSessionMButton.Instance)
		{
			AndroidSessionMButton.Instance.UpdateAchievements();
		}
		GameManager.Instance.SelectedTowerId = null;
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		NetworkManager.Instance.Disconnect();
		if (PhotonNetwork.connectionState == ConnectionState.Disconnected)
		{
			PhotonNetwork.offlineMode = true;
		}
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		StageSelectController.Instance.Show(false);
		EnableTab(false);
		MainMenuController.Instance.hideMultiPanel(true);
		MainMenuController.Instance.hideSinglePanel(true);
		MainMenuController.Instance.hideMissionPanel(true);
		_moveToTowerAnimation.clip = _moveToTowerAnimClip;
		_moveToTowerAnimation[_moveToTowerAnimClip.name].speed = -1f;
		_moveToTowerAnimation[_moveToTowerAnimClip.name].time = _moveToTowerAnimation[_moveToTowerAnimClip.name].length;
		_moveToTowerAnimation.Play();
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = MainMenuController.Instance.handCtrl;
		_panelManager.BringIn("HomePanel");
		SoundManager.Instance.PlaySoundEffect("ui_button_back");
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.SinglePlay;
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		PluginManager.Instance.ShowAd(false);
		AAds.Tapjoy.GetPoints();
		AAds.Tapjoy.ClearPoints();
		DailyBonusManager.Instance.CheckDailyBonus();
		MissionManager.Instance.CheckMission();
		MainMenuController.Instance.CheckPvpPromoState();
		MainMenuController.Instance.CheckQuestTipState();
		MainMenuController.Instance.CheckMBoxHintState();
		MainMenuController.Instance.CheckNewSkillTip();
		MainMenuController.Instance.CheckICloudButton();
		MainMenuController.Instance.CheckDailyQuest();
		PvPManager.Instance.IsUsingGameCenter = false;
	}

	public void GoToHome(bool needPlayCameraAni)
	{
		NetworkManager.Instance.Disconnect();
		if (PhotonNetwork.connectionState == ConnectionState.Disconnected)
		{
			PhotonNetwork.offlineMode = true;
		}
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		StageSelectController.Instance.Show(false);
		if (needPlayCameraAni)
		{
			_moveToTowerAnimation.clip = _moveToTowerAnimClip;
			_moveToTowerAnimation[_moveToTowerAnimClip.name].speed = -1f;
			_moveToTowerAnimation[_moveToTowerAnimClip.name].time = _moveToTowerAnimation[_moveToTowerAnimClip.name].length;
			_moveToTowerAnimation.Play();
		}
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = MainMenuController.Instance.handCtrl;
		_panelManager.BringIn("HomePanel");
		SoundManager.Instance.PlaySoundEffect("ui_button_back");
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.SinglePlay;
		PluginManager.Instance.ShowAd(false);
		AAds.Tapjoy.GetPoints();
		AAds.Tapjoy.ClearPoints();
		if ((bool)AndroidSessionMButton.Instance)
		{
			AndroidSessionMButton.Instance.UpdateAchievements();
		}
		PvPManager.Instance.IsUsingGameCenter = false;
	}

	public void DoGoToInventory()
	{
		isShowingEquipmentUpgrade = false;
		isShowingInventory = true;
		if (!TutorialManager.Instance.IsTutorialUIFInish || GWalletHelper.IsDeviceSupported())
		{
		}
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
		}
		SoundManager.Instance.PlaySoundEffect("ui_inventory_tab");
		HomeStatesBarController.Instance.Show(true);
		EnableTab(true);
		_inventoryTab.Value = true;
		InventoryFilterController.Instance.HideFilter();
		if (!_firstGotoInventory && !IsThereNewInInventory)
		{
			InventoryController.Instance.ResetNewInfo();
		}
		IsThereNewInInventory = false;
		_firstGotoInventory = false;
		InventoryController.Instance.SetupList();
		InventoryController.Instance.SetupMoreGamesButton();
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = InventoryController.Instance.handCtrl;
		InventoryController.Instance.SetBtnLinks();
		_panelManager.BringIn("InventoryPanel");
		if (TutorialManager.Instance.IsTutorialUI)
		{
			PluginManager.Instance.ShowAd(false);
			return;
		}
		CheckGangnamPopup();
		PluginManager.Instance.ShowAd(true);
		PluginManager.Instance.ShowPlayHaven("inventory_open");
	}

	public void GoToInventory()
	{
		DoGoToInventory();
		if (!TutorialManager.Instance.IsTutorialUIFInish)
		{
			TutorialManager.Instance.IsTutorialUI = true;
			BeginTutorialUI();
			InventoryController.Instance.hideMboxButton(true);
		}
		else
		{
			InventoryController.Instance.hideMboxButton(false);
		}
	}

	public void GoToWeaponUpgrade()
	{
		PluginManager.Instance.ShowAd(false);
		EnableTab(false);
		_panelManager.Dismiss();
		_panelManager.BringIn("WeaponUpgradePanel");
	}

	public void GoToEquipmentUpgradeSuccess()
	{
		PluginManager.Instance.ShowAd(false);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = EquipmentUpgradeSuccessUIController.Instance.handCtrl;
		_panelManager.BringIn("UpgradeSuccessPanel");
		if (TutorialManager.Instance.IsTutorialUI)
		{
			TutorialManager.Instance.EnterTutorialUI("show_upgrade_success_80");
		}
	}

	public void GoToWeaponDeconstruct()
	{
		_panelManager.Dismiss();
		_panelManager.BringIn("DeconstructPanel");
	}

	public void GoToEquipmentUpgrade()
	{
		isShowingEquipmentUpgrade = true;
		PluginManager.Instance.ShowAd(false);
		EnableTab(false);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = EquipmentUpgradeController.Instance.handCtrl;
		if (TutorialManager.Instance.IsTutorialUI)
		{
			EquipmentUpgradeController.Instance.TutorialDisableButton();
		}
		_panelManager.BringIn("EquipmentUpgradePanel");
	}

	public void GoToFight()
	{
		if ((bool)GameManager.Instance)
		{
			if ((bool)NetworkManager.Instance)
			{
				GameManager.Instance.IsSinglePlayer = true;
				NetworkManager.Instance._isServer = false;
			}
			GameManager.Instance.SelectedStageId = GameManager.Instance._levelDataBase._dataTable[0]._levelId;
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
	}

	public void GoToFightStage2()
	{
		if ((bool)GameManager.Instance)
		{
			if ((bool)NetworkManager.Instance)
			{
				GameManager.Instance.IsSinglePlayer = true;
				NetworkManager.Instance._isServer = false;
			}
			GameManager.Instance.SelectedStageId = GameManager.Instance._levelDataBase._dataTable[1]._levelId;
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
	}

	public void GoToSinglePlay()
	{
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.SinglePlay;
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
		GoToStageSelect();
	}

	public void gotoPvPLobby()
	{
		PvPManager.Instance.IsPractice = false;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled && !_dontChcekForceUpdate)
		{
			ShowWaitingCheck();
		}
		else
		{
			DoGotoPVPLobby();
		}
	}

	public void DoGotoPVPLobby()
	{
		NetworkManager.Instance.TestConnection();
		PluginManager.Instance.ShowAd(false);
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		if (!GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
		{
			DoGoToServerSelect();
			return;
		}
		PhotonNetwork.PhotonServerSettings.ServerAddress = NetworkManager.Instance.GetStoragedServerAddress();
		if (!GameManager.Instance.IsAllDataValid)
		{
			NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
			return;
		}
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		NetworkManager.Instance.IsShowDisconnectMsg = true;
		PhotonNetwork.offlineMode = false;
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		if (!PhotonNetwork.connected)
		{
			NetworkManager.Instance.ConnectToPhotonCloudServer();
		}
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		EnableTab(false);
		_panelManager.Dismiss();
		PvPUIController.Instance.show();
	}

	public void GotoPVPLobbyPractice(bool isPopup)
	{
		Logger.log(LOG_TYPE.Normal, "GotoPVPLobbyPractice(" + isPopup + ")");
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		PvPManager.Instance.IsPractice = true;
		PGSNetworkManager.Instance.Reset();
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled && !_dontChcekForceUpdate)
		{
			ShowWaitingCheck();
		}
		else
		{
			DoToPVPLobbyPractice(isPopup);
		}
	}

	public void DoToPVPLobbyPractice(bool isPopup)
	{
		if (!PGSNetworkManager.UsingPGS)
		{
			NetworkManager.Instance.TestConnection();
			PluginManager.Instance.ShowAd(false);
			if (!PGSNetworkManager.UsingPGS && !GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
			{
				DoGoToServerSelect();
				return;
			}
			PhotonNetwork.PhotonServerSettings.ServerAddress = NetworkManager.Instance.GetStoragedServerAddress();
			PhotonNetwork.offlineMode = false;
			if (!PhotonNetwork.connected)
			{
				NetworkManager.Instance.ConnectToPhotonCloudServer();
			}
		}
		NetworkManager.Instance.IsShowDisconnectMsg = true;
		PhotonNetwork.offlineMode = false;
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		if (!GameManager.Instance.IsAllDataValid)
		{
			NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
			return;
		}
		if (!PhotonNetwork.connected)
		{
			NetworkManager.Instance.ConnectToPhotonCloudServer();
		}
		NetworkManager.Instance.IsShowDisconnectMsg = true;
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		EnableTab(false);
		_panelManager.Dismiss();
		SceneManager._instance.HideAll();
		PvPUIController.Instance.showPractice(isPopup);
	}

	public void GoToStageSelect()
	{
		isShowingTowerSelect = true;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		DoToStageSelect();
	}

	public void DoToStageSelect()
	{
		PluginManager.Instance.ShowAd(false);
		HomeStatesBarController.Instance.Show(false);
		EnableTab(false);
		StageSelectController.Instance.Show(true);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = StageSelectController.Instance.handCtrl;
		_panelManager.BringIn("StageSelect");
		PlayerSimple.Instance.Show(true);
		GameObject gameObject = GameObject.Find("CameraAnchors/towerSelection");
		TowerViewAnimation component = gameObject.GetComponent<TowerViewAnimation>();
		component.ResetPosition();
		_moveToTowerAnimation.clip = _moveToTowerAnimClip;
		_moveToTowerAnimation[_moveToTowerAnimClip.name].speed = _moveToTowerAnimSpeed;
		_moveToTowerAnimation.Play();
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			IntentionManager.Instance.NetState = IntentionManager.NetworkState.inLevelSelect;
		}
	}

	public void GoToHost()
	{
		PluginManager.Instance.ShowAd(false);
		if ((bool)GameManager.Instance)
		{
			if ((bool)NetworkManager.Instance)
			{
				GameManager.Instance.IsSinglePlayer = false;
				NetworkManager.Instance._isServer = true;
			}
			GameManager.Instance.SelectedStageId = GameManager.Instance._levelDataBase._dataTable[0]._levelId;
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
	}

	public void DoGoToStore()
	{
		isShowingStore = true;
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			if (GWalletHelper.IsDeviceSupported())
			{
			}
			if (AJavaTools.Properties.GetBuildType() == "amazon")
			{
				AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
			}
		}
		SoundManager.Instance.PlaySoundEffect("ui_inventory_tab");
		HomeStatesBarController.Instance.Show(true);
		StoreUIController.Instance.HideFilter();
		StoreUIController.Instance.SetupMoreGamesButton();
		EnableTab(true);
		_panelManager.Dismiss();
		StoreUIController.Instance.SetBtnLinks();
		IGMPadCtrlManager.Instance.CurPadCtrl = StoreUIController.Instance.handCtrl;
		_panelManager.BringIn("StorePanel");
		if (MBoxUIController.Instance != null && MBoxUIController.Instance.isShow())
		{
			MBoxUIController.Instance.hide();
		}
		if (PvPUIController.Instance != null && PvPUIController.Instance.IsShowing)
		{
			PvPUIController.Instance.hide(false);
		}
		if (TutorialManager.Instance.IsTutorialUI)
		{
			PluginManager.Instance.ShowAd(false);
		}
		else
		{
			if (!IAPManager.Instance.TryShowIapOneTimeRecommend())
			{
				CheckGangnamPopup();
			}
			PluginManager.Instance.ShowAd(true);
		}
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			PluginManager.Instance.ShowPlayHaven(PluginManager.Instance._PlayHavenPlacementStoreLaunch);
		}
	}

	public void GoToStore()
	{
		if (!TutorialManager.Instance.IsTutorialUIFInish)
		{
			TutorialManager.Instance.IsTutorialUI = true;
			BeginTutorialUI();
			DoGoToInventory();
			StoreUIController.Instance.hideMboxButton(true);
		}
		else
		{
			StoreUIController.Instance.hideMboxButton(false);
			DoGoToStore();
		}
	}

	public void GoToSkillUpgrade()
	{
		isShowingSkills = true;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		PluginManager.Instance.ShowAd(false);
		HomeStatesBarController.Instance.Show(true);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = SkillUpgradeController.Instance.handCtrl;
		_panelManager.BringIn("SkillUpgradePanel");
	}

	public void GoToOption()
	{
		isShowingOptions = true;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		HomeStatesBarController.Instance.Show(false);
		_panelManager.Dismiss();
		OptionsController.Instance.EnableSound();
		OptionsController.Instance.SetupMoreGamesButton();
		IGMPadCtrlManager.Instance.CurPadCtrl = OptionsController.Instance.handCtrl;
		_panelManager.BringIn("Options");
		OptionsController.Instance._unbindBtn.controlIsEnabled = PvPManager.Instance.HasEnterPvP;
		OptionsController.Instance._uidText.Hide(!PvPManager.Instance.HasEnterPvP);
		if (PvPManager.Instance.HasEnterPvP)
		{
			OptionsController.Instance._uid.Text = PvPManager.Instance.UserID;
		}
		else
		{
			OptionsController.Instance._uid.Text = string.Empty;
		}
	}

	public void GoToICloud()
	{
		isShowingOptions = true;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		HomeStatesBarController.Instance.Show(false);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = OptionsController.Instance.handCtrl._prevHandCtrl;
		OptionsController.Instance.EnableICloud();
		_panelManager.BringIn("Options");
	}

	private void BeginTutorialUI()
	{
		StartCoroutine(BeginTutorialDelay(0.1f));
	}

	private IEnumerator BeginTutorialDelay(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		GameManager.Instance.DontSave = true;
		InventoryController.Instance.EnterTutorialUpgrade();
		HomeStatesBarController.Instance.DisableBuyButton();
		InventoryController.Instance.TutorialLockScroll();
		StoreUIController.Instance.BeginTutorial();
		EquipmentUpgradeController.Instance.TutorialDisableButton();
		_storeTab.controlIsEnabled = false;
		_inventoryTab.controlIsEnabled = false;
		_inventoryBack.controlIsEnabled = false;
		_storeBack.controlIsEnabled = false;
		_upgradeBack.controlIsEnabled = false;
	}

	public void FinishTutorial()
	{
		GameManager.Instance.DontSave = false;
		TutorialManager.Instance.ExitTutorialUI("after_buy_110");
		TutorialManager.Instance.IsTutorialUIFInish = true;
		TutorialManager.Instance.IsTutorialUI = false;
		HomeStatesBarController.Instance.EnableBuyButton();
		InventoryController.Instance.TutorialUnlockScroll();
		StoreUIController.Instance.FinishTutorial();
		EquipmentUpgradeController.Instance.TutorialEnableButton();
		_storeTab.controlIsEnabled = true;
		_inventoryTab.controlIsEnabled = true;
		_storeBack.controlIsEnabled = true;
		_inventoryBack.controlIsEnabled = true;
		_upgradeBack.controlIsEnabled = true;
		TutorialManager.Instance.FinishTutorialUI();
		AStats.MobileAppTracking.TrackAction("TUTORIAL_COMPLETED");
		AAds.Tapjoy.ActionComplete(AJavaTools.Properties.GetProperty("TAPJOY_PPA_TUTORIAL_COMPLETE"));
		PluginManager.Instance.ShowPlayHaven(PluginManager.Instance._PlayHavenPlacementTutorialEnd);
	}

	public void GoToJoin()
	{
		if ((bool)GameManager.Instance)
		{
			if ((bool)NetworkManager.Instance)
			{
				GameManager.Instance.IsSinglePlayer = false;
				NetworkManager.Instance._isServer = false;
			}
			GameManager.Instance.SelectedStageId = GameManager.Instance._levelDataBase._dataTable[0]._levelId;
			GameManager.Instance.GotoState(GameManager.State.COMBAT);
		}
	}

	public void ShowDownloadVersionFail()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_MULTI_RETRY");
		buttonConfig.script = this;
		buttonConfig._method = "DoRetry";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE");
		buttonConfig2.script = this;
		buttonConfig2._method = "DoCancel";
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_MULTI_FAILED_CONNECT_NETWORK"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void DoRetry()
	{
		ShowWaitingCheck();
	}

	public void DoCancel()
	{
		PopupManager.Instance.Close();
		if (NetworkManager.Instance != null && NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance != null && PvPManager.Instance.IsPractice && PvPManager.Instance.IsUsingGameCenter)
		{
			GoToHome();
		}
	}

	public void ShowNeedUpdate()
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "DoUpdateYes";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "DoUpdateNo";
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_MULTI_NEW_UPDATE"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void DoUpdateYes()
	{
		PopupManager.Instance.Close();
		AppManager.Instance.Restart();
	}

	public void DoUpdateNo()
	{
		PopupManager.Instance.Close();
	}

	public void ShowWaitingCheck()
	{
		PopupManager.Instance.Close();
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_MULTI_CHECK_NETWORK"), string.Empty, string.Empty, null, null, null, null, null);
		AppManager.Instance.ForceDownloadVersionInfo();
		StartCoroutine(CheckDownloadFinish());
	}

	private IEnumerator CheckDownloadFinish()
	{
		do
		{
			yield return null;
		}
		while (!AppManager.Instance.DownloadVersionInfoFinish);
		if (AppManager.Instance.IsVersionDownloadSuccess())
		{
			if (AppManager.Instance.RestartNeeded)
			{
				ShowNeedUpdate();
				yield break;
			}
			PopupManager.Instance.Close();
			if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
			{
				if (!NetworkManager.Instance.IsPVPEnabled)
				{
					DoGoToLobby();
				}
				else if (PvPManager.Instance.IsPractice)
				{
					DoToPVPLobbyPractice(true);
				}
				else
				{
					DoGotoPVPLobby();
				}
			}
			else
			{
				NetworkManager.Instance._isGCHost = true;
				DoToGCLobby();
			}
		}
		else
		{
			ShowDownloadVersionFail();
		}
	}

	public void GoToLobby()
	{
		if (!PGSNetworkManager.UsingPGS)
		{
			NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		}
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled && !_dontChcekForceUpdate)
		{
			ShowWaitingCheck();
		}
		else
		{
			DoGoToLobby();
		}
	}

	private void MultiplayerErrorMessageDone()
	{
		PopupManager.Instance.Close();
	}

	public void DoGoToLobby()
	{
		if (PGSNetworkManager.UsingPGS && !PlayGameServices.IsPlayServicesSupportedOnDevice())
		{
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "MultiplayerErrorMessageDone";
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_MULTIPLAYER_NOT_SUPPORTED"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			return;
		}
		isShowingMultiplayLobby = true;
		AAds.Custom.Hide("goVip");
		if (PGSNetworkManager.UsingPGS)
		{
			GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
			PluginManager.Instance.ShowAd(false);
			HomeStatesBarController.Instance.Show(false);
			PlayerSimple.Instance.Show(true);
			EnableTab(false);
			PGSLobbyController.Instance.Show();
			_panelManager.Dismiss();
			_panelManager.BringIn("PGSLobbyPanel(Clone)");
			RoomController.Instance.Hide();
			return;
		}
		NetworkManager.Instance.TestConnection();
		PluginManager.Instance.ShowAd(false);
		if (!GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
		{
			DoGoToServerSelect();
			return;
		}
		PhotonNetwork.PhotonServerSettings.ServerAddress = NetworkManager.Instance.GetStoragedServerAddress();
		if (!GameManager.Instance.IsAllDataValid)
		{
			NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
			return;
		}
		NetworkManager.Instance.IsShowDisconnectMsg = true;
		PhotonNetwork.offlineMode = false;
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.goingToLobby;
		if (!PhotonNetwork.connected)
		{
			NetworkManager.Instance.ConnectToPhotonCloudServer();
		}
		else
		{
			DoToStageSelect();
		}
	}

	public void OnShowLobbyUI()
	{
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		EnableTab(false);
		_panelManager.Dismiss();
		_panelManager.BringIn("LobbyPanel");
		RoomController.Instance.Hide();
		LobbyController.Instance.Show();
		PluginManager.Instance.trackMultiLobby();
		PluginManager.Instance.trackConnectToPhoton("Attempt", string.Empty);
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.inLobby;
	}

	public void GoToGCLobby()
	{
		PluginManager.Instance.trackGCLobby();
		NetworkManager.Instance.TestConnection();
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled && !_dontChcekForceUpdate)
		{
			ShowWaitingCheck();
			return;
		}
		if (!GameManager.Instance.IsAllDataValid)
		{
			NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
			return;
		}
		NetworkManager.Instance._isGCHost = true;
		DoToGCLobby();
	}

	public void DoToGCLobby()
	{
		PopupManager.Instance.Close();
		if (!GameManager.Instance.IsAllDataValid)
		{
			NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
			return;
		}
		NetworkManager.Instance.IsShowDisconnectMsg = true;
		PhotonNetwork.offlineMode = false;
		GameManager.Instance.SelectedGameMode = GameManager.GameMode.Multiplay;
		OnShowGCLobbyUI();
	}

	public void OnShowGCLobbyUI()
	{
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		EnableTab(false);
		_panelManager.Dismiss();
		_panelManager.BringIn("GameCenterLobbyPanel");
		RoomController.Instance.Hide();
		GameCenterLobbyController.Instance.Show();
	}

	public void DoGoToServerSelect()
	{
		PluginManager.Instance.ShowAd(false);
		_panelManager.Dismiss();
		if (!GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = ServerCfgController.instanceServerPanel.handCtrl;
			_panelManager.BringIn("ServerPanel");
			_serverCfgController.Refresh();
		}
	}

	public void GoToRoom()
	{
		Instance.isShowingStageSelect = false;
		Instance.isShowingMultiplayerRoom = true;
		AAds.Custom.Hide("goVip");
		PluginManager.Instance.ShowAd(false);
		RoomController.Instance.Clear();
		HomeStatesBarController.Instance.Show(false);
		PlayerSimple.Instance.Show(true);
		EnableTab(false);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = RoomController.Instance.handCtrl;
		_panelManager.BringIn("RoomPanel");
		RoomController.Instance._startButton.SetActive(false);
	}

	public void GoToLevelSelect()
	{
		isShowingStageSelect = true;
		if (!isShowingMultiplayLobby)
		{
		}
		PluginManager.Instance.ShowAd(false);
		HomeStatesBarController.Instance.Show(true);
		EnableTab(false);
		StageSelectController.Instance.Show(false);
		LevelSelectController.Instance.Setup();
		_panelManager.Dismiss();
		if ((bool)PopupManager.Instance.SaveControl && StageSelectController.Instance.handCtrl == PopupManager.Instance.SaveControl)
		{
			PopupManager.Instance.SaveControl = LevelSelectController.Instance.handCtrl;
		}
		else
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = LevelSelectController.Instance.handCtrl;
		}
		_panelManager.BringIn("LevelSelectPanel");
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
	}

	public void GoToQuest()
	{
		isShowingQuest = true;
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
		}
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		PluginManager.Instance.ShowAd(true);
		MissionUIController.Instance.OpenMissionPanel();
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = MissionUIController.Instance.handCtrl;
		_panelManager.BringIn("MissionPanel");
	}

	public void GoToDragonTitle()
	{
		isRenownPointsShown = true;
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		HomeStatesBarController.Instance.Show(true);
		PluginManager.Instance.ShowAd(false);
		_panelManager.Dismiss();
		IGMPadCtrlManager.Instance.CurPadCtrl = DragonTitleUIController.instance.handCtrl;
		_panelManager.BringIn("DragonTitlePanel");
	}

	public void GoToPromotionIAP()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		HomeStatesBarController.Instance.Show(false);
		PluginManager.Instance.ShowAd(false);
		_panelManager.Dismiss();
		_panelManager.BringIn("PromotionIAPPanel");
		PromotionIAPController.Instance.Show();
	}

	public void RefreshInventoryCountText()
	{
		if (!PromotionIAPController.Instance.IsPurchasing)
		{
			int inventorySize = GameManager.Instance.LateGameConst.InventorySize;
			int weaponAndArmorCount = GameManager.Instance.PlayerProfile.PlayerInventory.GetWeaponAndArmorCount();
			int inventoryYellowLine = GameManager.Instance.LateGameConst.InventoryYellowLine;
			if (weaponAndArmorCount >= inventorySize)
			{
				_inventoryCountText.Color = _inventoryColorFull;
			}
			else if (weaponAndArmorCount >= inventoryYellowLine)
			{
				_inventoryCountText.Color = _inventoryColorWarnning;
			}
			else
			{
				_inventoryCountText.Color = _inventoryColorSafe;
			}
			_inventoryCountText.Text = weaponAndArmorCount + "/" + inventorySize;
		}
	}

	public void EnableTab(bool enable)
	{
		if (enable)
		{
			_storeTab.controlIsEnabled = true;
			_storeTab.Hide(false);
			_storeTab.Value = true;
			_inventoryTab.controlIsEnabled = true;
			_inventoryTab.Hide(false);
			_inventoryTab.Value = false;
			RefreshInventoryCountText();
			if (!TutorialManager.Instance.IsTutorialUIFInish && TutorialManager.Instance.IsTutorialUI)
			{
				_inventoryTab.controlIsEnabled = false;
			}
		}
		else
		{
			_storeTab.controlIsEnabled = false;
			_storeTab.Hide(true);
			_inventoryTab.controlIsEnabled = false;
			_inventoryTab.Hide(true);
			_inventoryCountText.Text = string.Empty;
		}
	}

	public void OnTabStoreTapped()
	{
		isShowingStore = true;
		isShowingInventory = false;
		SoundManager.Instance.PlaySoundEffect("ui_inventory_open");
		InventoryFilterController.Instance.HideFilter();
		StoreUIController.Instance.HideFilter();
		StoreUIController.Instance.SetBtnLinks();
		StoreUIController.Instance.SetupMoreGamesButton();
		if (!TutorialManager.Instance.IsTutorialUI && !IAPManager.Instance.TryShowIapOneTimeRecommend())
		{
			CheckGangnamPopup();
		}
		if (TutorialManager.Instance.IsTutorialUI)
		{
			TutorialManager.Instance.ExitTutorialUI("click_store_90");
			TutorialManager.Instance.EnterTutorialUI("show_store_100");
			Instance._storeTab.controlIsEnabled = false;
		}
		if (TutorialManager.Instance.IsTutorialUIFInish)
		{
			PluginManager.Instance.ShowPlayHaven(PluginManager.Instance._PlayHavenPlacementStoreLaunch);
		}
	}

	public void OnTabInventoryTapped()
	{
		isShowingInventory = true;
		isShowingStore = false;
		SoundManager.Instance.PlaySoundEffect("ui_inventory_open");
		StoreUIController.Instance.HideFilter();
		InventoryFilterController.Instance.HideFilter();
		InventoryController.Instance.SetBtnLinks();
		if (!_firstGotoInventory && !IsThereNewInInventory)
		{
			InventoryController.Instance.ResetNewInfo();
		}
		IsThereNewInInventory = false;
		_firstGotoInventory = false;
		InventoryController.Instance.SetupList();
		InventoryController.Instance.SetupMoreGamesButton();
		CheckGangnamPopup();
		PluginManager.Instance.ShowPlayHaven("inventory_open");
	}

	public void CheckGangnamPopup()
	{
		if (!GameManager.Instance.IsOwnGangumEquipment() && TutorialManager.Instance.IsTutorialLevelFinish && TutorialManager.Instance.IsTutorialUIFInish && !GameManager.Instance.PlayerProfile.HavePopupGuangnum && GameManager.Instance.LateGameConst.isGangnamPopupOn)
		{
			AAds.Custom.HideAll();
			if (AJavaTools.Properties.GetBuildType() == "amazon")
			{
				AAds.Amazon.Hide();
			}
			GangnamPopupController.Instance.Show();
		}
	}
}
