using System;
using System.Collections.Generic;
using Glu.Kontagent;
using UnityEngine;

public class FlurryManager : MonoBehaviour
{
	private const string PLAYER_LEVEL = "player_level";

	private const string CURRENT_SC = "current_sc";

	private const string CURRENT_HC = "current_hc";

	private const string IAP_ID = "iap_id";

	private const string STORE_ID = "store_id";

	private const string ITEM_ID = "item_id";

	private const string LEVEL_ID = "level_id";

	private const string ENEMY_ID = "enemy_id";

	private const string MULTI_PLAYER_COUNT = "multi_player_count";

	private const string WEAPON_ID = "weapon_id";

	private const string UNLOCKED_LEVEL_ID = "unlocked_level_id";

	private const string DUNGEON_01 = "dungeon_01";

	private const string DUNGEON_02 = "dungeon_02";

	private const string WEAPON_UPGRADED_TIMES = "weapon_upgraded_times";

	private const string TOTAL_SC = "total_sc";

	private const string WAVE = "wave";

	private const string WAVE_EXIT = "exit";

	private const string SKILL_ID = "skill_id";

	private const string QUEST_ID = "quest_id";

	private const string NETWORK = "network";

	private const string MULTI_EXIT = "multi_exit";

	private const string HC_COST = "hc_cost";

	private const string SC_COST = "sc_cost";

	private const string ELEMENT_ID = "element_id";

	private const string IAP_SYMBOL = "Currency_Symbol";

	private const string PLAYER_TITLE_ID = "player_title_id";

	private const string YES_OR_NO = "yes_or_no";

	private const string SMALL_OR_USUAL = "samll_or_usual";

	private const string kKeyValueSeparator = "|";

	private const string kCustomEventInfo = "info";

	private const string kCustomEventEventValue = "eventValue";

	private const string kCustomEventExternalRef = "externalRef";

	public static bool _isCrack;

	private static FlurryManager _instance;

	private Dictionary<string, object> dict = new Dictionary<string, object>();

	private Dictionary<string, string> advancedParams = new Dictionary<string, string>();

	public static bool _isSaveBroken;

	private float _downloadingVersionStartTime;

	private float _downloadingBundleStartTime;

	public static FlurryManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(FlurryManager)) as FlurryManager;
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("FlurryManager");
					_instance = gameObject.AddComponent<FlurryManager>();
					EW2U4DontDestroy.Apply(gameObject);
				}
			}
			return _instance;
		}
	}

	private void Awake()
	{
		CFlurry.SetDebugLogEnabled(false);
		if (AppManager.Instance != null && AppManager.Instance.BuildInfo != null)
		{
			CFlurry.SetAppVersion(AppManager.Instance.BuildInfo.AppVersion);
		}
		string text = "XXXXXXXXXXXXXXXXXXXX";
		text = AJavaTools.Properties.GetFlurryKey();
		AStats.Init();
		AStats.Flurry.StartSession();
		AJavaTools.Util.LogEventOBB();
		AJavaTools.Util.LogEventDataRestored();
		AStats.Kontagent.StartSession();
		_isCrack = false;
		SendEvent_JailBroken();
		_isCrack = AJavaTools.DeviceInfo.IsDeviceRooted();
		_instance = this;
	}

	private void Start()
	{
		string groupString = AppManager.Instance.getGroupString();
		groupString = ((!string.IsNullOrEmpty(groupString)) ? groupString.Substring(0, 1) : "C");
		Kontagent.LogEvent("Game_Launch", "AppStart", groupString, string.Empty, 0, 0);
	}

	private string getDebugTime()
	{
		DateTime now = DateTime.Now;
		return string.Format("{0}{1:D2}{2:D2}{3:D2}{4:D2}{5:D2}{6:D3}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, now.Millisecond);
	}

	public void trackDebug(string type)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("DebugTime", getDebugTime());
		Kontagent.LogEvent(Instance.GetNetWork(), "Debug", type, string.Empty, 0, 0, dictionary);
	}

	public void SendEvent_JailBroken()
	{
		AStats.Flurry.LogEvent("ew2_jailbroken_detect", AJavaTools.DeviceInfo.IsDeviceRooted().ToString());
	}

	public void SendEvent_DownloadingStart()
	{
		LogEvent("ew2_bundle_downloading_start");
	}

	public void SendEvent_DownloadingFinish()
	{
		LogEvent("ew2_bundle_downloading_finish");
	}

	public void SendEvent_LoadingStart()
	{
		LogEvent("ew2_bundle_loading_start");
	}

	public void SendEvent_LoadingFinish()
	{
		LogEvent("ew2_bundle_loading_finish");
	}

	public string GetNetWork()
	{
		if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
		{
			return "wifi";
		}
		if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
		{
			return "3g";
		}
		return "noInternet";
	}

	public void SendEvent_DownloadingVersionStart()
	{
		_downloadingVersionStartTime = Time.realtimeSinceStartup;
		LogEvent("ew2_Downloading_Version_Start");
	}

	public void SendEvent_DownloadingVersionEnd(string result)
	{
		int num = (int)(Time.realtimeSinceStartup - _downloadingVersionStartTime);
		dict.Clear();
		dict.Add("Result", result);
		dict.Add("Time", num);
		dict.Add("network", GetNetWork());
		LogEvent("ew2_Downloading_Version_End", dict);
	}

	public void SendEvent_DownloadingBundleStart()
	{
		_downloadingBundleStartTime = Time.realtimeSinceStartup;
		LogEvent("ew2_Downloading_Bundle_Start");
	}

	public void SendEvent_DownloadingBundleEnd(string result, string url)
	{
		int num = (int)(Time.realtimeSinceStartup - _downloadingBundleStartTime);
		dict.Clear();
		dict.Add("Result", result);
		dict.Add("Time", num);
		dict.Add("network", GetNetWork());
		dict.Add("URL", url);
		LogEvent("ew2_Downloading_Bundle_End", dict);
	}

	public void SendEvent_IAP_VerifySuccess(int time, string result)
	{
		dict.Clear();
		dict.Add("Time", time);
		dict.Add("Result", result);
		LogEvent_Force("ew2_IAP_VerifySuccess", dict);
	}

	public void SendEvent_IAP_VerifyFail(int time, string result)
	{
		dict.Clear();
		dict.Add("Time", time);
		dict.Add("Result", result);
		LogEvent_Force("ew2_IAP_VerifyFail", dict);
	}

	public void SendEvent_IAP_NetworkFail(int time, string result)
	{
		dict.Clear();
		dict.Add("Time", time);
		dict.Add("Result", result);
		LogEvent_Force("ew2_IAP_NetworkFail", dict);
	}

	public void SendEvent_TutorialUI(string tutorialId)
	{
		string eventTypeId = "ew2_tutorial_ui_" + tutorialId;
		LogEvent(eventTypeId);
	}

	public void SendEvent_TutorialLevel(string tutorialId)
	{
		string eventTypeId = "ew2_tutorial_level_" + tutorialId;
		LogEvent(eventTypeId);
	}

	public void SendEvent_enterpointScene_loaded()
	{
		LogEvent("ew2_enterpoint_loaded");
	}

	public void SendEvent_mainmenu()
	{
		LogEvent("ew2_game_main_menu");
	}

	public void SendEvent_SkillUpgrade_sc(int playerLevel, string skill_id)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("skill_id", skill_id);
		LogEvent("ew2_sc_consume_skill_upgrade", dict);
	}

	public void SendEvent_SkillUpgrade_hc(int playerLevel, string skill_id)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("skill_id", skill_id);
		LogEvent("ew2_hc_consume_skill_upgrade", dict);
	}

	public void SendEvent_buff_attack(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_buff_attack", dict);
	}

	public void SendEvent_buff_defend(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_buff_defend", dict);
	}

	public void SendEvent_UseHealth(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_posion_health", dict);
	}

	public void SendEvent_UseRage(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_posion_rage", dict);
	}

	public void SendEvent_Network(string netWork, bool useGameCenter)
	{
		dict.Clear();
		dict.Add("network", netWork);
		dict.Add("JailBroken", _isCrack);
		LogEvent_Force("ew2_multiplayer_network", dict);
	}

	public void SendEvent_MultiplayerStart(string levelId)
	{
		dict.Clear();
		dict.Add("JailBroken", _isCrack);
		dict.Add("level_id", levelId);
		LogEvent_Force("ew2_multiplayer_start", dict);
	}

	public void SendEvent_MultiplayerEnd(string levelId, string exit)
	{
		dict.Clear();
		dict.Add("JailBroken", _isCrack);
		dict.Add("level_id", levelId);
		dict.Add("multi_exit", exit);
		LogEvent_Force("ew2_multiplayer_end", dict);
	}

	public void SendEvent_DungeonWave(int waveNumber, string exit, string levelId)
	{
		dict.Clear();
		dict.Add("wave", waveNumber);
		dict.Add("exit", exit);
		dict.Add("level_id", levelId);
		LogEvent("ew2_dungeon_wave", dict);
	}

	public void SendEvent_FloorStart(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_floor_start", dict);
	}

	public void SendEvent_FloorClear(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_floor_Clear", dict);
	}

	public void SendEvent_FloorFailed(int playerLevel, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		LogEvent("ew2_floor_failed", dict);
	}

	public void SendEvent_PlayerLevelUp(int playerLevel, int sc, int totalSc)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_player_LevelUp", dict);
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("current_sc", sc);
		dict.Add("total_sc", totalSc);
		LogEvent("ew2_sc_inflation", dict);
	}

	public void SendEvent_PlayerDie(int playerLevel, int playerCount, string levelId, string enemyId)
	{
		dict.Clear();
		dict.Add("player_level", playerLevel);
		dict.Add("multi_player_count", playerCount);
		dict.Add("level_id", levelId);
		dict.Add("enemy_id", enemyId);
		LogEvent("ew2_player_die", dict);
	}

	public void SendEvent_IapVerifyFail(string iapId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		LogEvent_IAP("ew2_iap_verify_fail", dict);
	}

	public void SendEvent_IAPCompleted(int eventValue, string Info, string externalRef)
	{
		dict.Clear();
		dict.Add("IAP_number", eventValue);
		dict.Add("Price", Info);
		dict.Add("IAP_id", externalRef);
		LogEvent_IAP("IAP_Completed", dict);
	}

	public void SendEvent_IapStoreHcPurchaseSuccess(int playerLvl, string iapId, string unlockedLevelId, string dungeon_01, string dungeon_02)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("unlocked_level_id", unlockedLevelId);
		dict.Add("player_level", playerLvl);
		dict.Add("dungeon_01", dungeon_01);
		dict.Add("dungeon_02", dungeon_02);
		LogEvent_IAP("ew2_iap_store_hc_purchase_succeed", dict);
	}

	public void SendEvent_IapStoreScPurchaseSuccess(int playerLvl, string iapId, string unlockedLevelId, string dungeon_01, string dungeon_02)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("unlocked_level_id", unlockedLevelId);
		dict.Add("player_level", playerLvl);
		dict.Add("dungeon_01", dungeon_01);
		dict.Add("dungeon_02", dungeon_02);
		LogEvent_IAP("ew2_iap_store_sc_purchase_succeed", dict);
	}

	public void SendEvent_IapInGameHcPurchaseSuccess(int playerLvl, string iapId, string levelId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLvl);
		LogEvent_IAP("ew2_iap_popup_hc_purchase_succeed", dict);
	}

	public void SendEvent_IapInGameScPurchaseSuccess(int playerLvl, string iapId, string levelId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLvl);
		LogEvent_IAP("ew2_iap_popup_sc_purchase_succeed", dict);
	}

	public void SendEvent_WeaponUpgradeSuccess(int playerLvl, int weaponUpgradedTime, string weaponId)
	{
		dict.Clear();
		dict.Add("weapon_id", weaponId);
		dict.Add("weapon_upgraded_times", weaponUpgradedTime);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_weapon_upgrade_succeed", dict);
	}

	public void SendEvent_IapStoreScPurchaseAttempt(int playerLvl, string iapId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_iap_sc_purchase_attempt", dict);
	}

	public void SendEvent_IapStoreHcPurchaseAttempt(int playerLvl, string iapId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_iap_hc_purchase_attempt", dict);
	}

	public void SendEvent_IapHudScPurchaseAttempt(int playerLvl, string iapId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_iap_hud_sc_purchase_attempt", dict);
	}

	public void SendEvent_IapHudHcPurchaseAttempt(int playerLvl, string iapId)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_iap_hud_hc_purchase_attempt", dict);
	}

	public void SendEvent_IapInGameHcPurchaseAttempt(int playerLvl, int playerCount, string iapId, string levelId)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("multi_player_count", playerCount);
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_iap_popup_hc_purchase_attempt", dict);
	}

	public void SendEvent_IapInGameScPurchaseAttempt(int playerLvl, int playerCount, string iapId, string levelId)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("multi_player_count", playerCount);
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_iap_popup_sc_purchase_attempt", dict);
	}

	public void SendEvent_HcConsumeInStore(int playerLvl, string storeId, int hcCost)
	{
		dict.Clear();
		dict.Add("store_id", storeId);
		dict.Add("player_level", playerLvl);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_hc_consume_in_store", dict);
	}

	public void SendEvent_ScConsumeInStore(int playerLvl, string storeId)
	{
		dict.Clear();
		dict.Add("store_id", storeId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_sc_consume_in_store", dict);
	}

	public void SendEvent_HcConsumeHealthPotion(int playerLvl, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("multi_player_count", playerCount);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_hc_consume_health_potion", dict);
	}

	public void SendEvent_HcConsumeRagePotion(int playerLvl, int playerCount, string levelId)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("multi_player_count", playerCount);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_hc_consume_rage_potion", dict);
	}

	public void SendEvent_HcConsumeRevive(int playerLvl, int playerCount, string levelId, int hcCost)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("multi_player_count", playerCount);
		dict.Add("player_level", playerLvl);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_hc_consume_revive", dict);
	}

	public void SendEvent_HcConsumeWeaponUpgradeAttempt(int playerLvl, int hcCost, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("hc_cost", hcCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_hc_consume_weapon_upgrade_attempt", dict);
	}

	public void SendEvent_HcConsumeArmorUpgrade(int playerLvl, int hcCost, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("hc_cost", hcCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_hc_consume_armor_upgrade", dict);
	}

	public void SendEvent_HcConsumeElementUpgrade(int playerLvl, int hcCost, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("hc_cost", hcCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_hc_consume_element_upgrade", dict);
	}

	public void SendEvent_ScConsumeWeaponUpgradeAttempt(int playerLvl, int scCost, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("sc_cost", scCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_sc_consume_weapon_upgrade_attempt", dict);
	}

	public void SendEvent_ScConsumeArmorUpgrade(int playerLvl, int scCost, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("sc_cost", scCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_sc_consume_armor_upgrade", dict);
	}

	public void SendEvent_ScConsumeElementUpgrade(int playerLvl, int scCost, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("sc_cost", scCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_sc_consume_element_upgrade", dict);
	}

	public void SendEvent_HcConsumePurchaseElementInUpgrading(int playerLvl, int hcCost, string elementId)
	{
		dict.Clear();
		dict.Add("element_id", elementId);
		dict.Add("hc_cost", hcCost);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_hc_consume_purchase_element_in_upgrading", dict);
	}

	public void SendEvent_SendEvent_HcConsumeBuyRecommendWeapon(int playerLevel, string itemId)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_hc_consume_buy_reconmmend_weapon", dict);
	}

	public void SendEvent_QuestGetReward(int playerLvl, string questId)
	{
		dict.Clear();
		dict.Add("quest_id", questId);
		dict.Add("player_level", playerLvl);
		LogEvent("ew2_quest_get_reward", dict);
	}

	public void SendEvent_IapCurrencySymbol(string symbol)
	{
		dict.Clear();
		dict.Add("Currency_Symbol", symbol);
		LogEvent("IAP_Currency_Symbol", dict);
	}

	public void SendEvent_RenownGetReward(int playerLvl, string titleId)
	{
		dict.Clear();
		dict.Add("player_level", playerLvl);
		dict.Add("player_title_id", titleId);
		LogEvent("ew2_renown_get_reward", dict);
	}

	public void SendEvent_BuyRecommendWeaponInPopup(string itemId, string levelId, int playerLevel, int hcCost)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLevel);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_buy_recommended_weapon_in_popup", dict);
	}

	public void SendEvent_BuyRecommendArmorInPopup(string itemId, string levelId, int playerLevel, int hcCost)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLevel);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_buy_recommended_armor_in_popup", dict);
	}

	public void SendEvent_BuyRecommendHpPotionInPopup(string levelId, int playerLevel)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_buy_recommended_HP_in_popup", dict);
	}

	public void SendEvent_BuyRecommendRagePotionInPopup(string levelId, int playerLevel, int hcCost)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLevel);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_buy_recommended_RP_in_popup", dict);
	}

	public void SendEvent_FancyHatRevive(string levelId, int playerLevel)
	{
		dict.Clear();
		dict.Add("level_id", levelId);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_fancy_hat_revive", dict);
	}

	public void SendEvent_ElementFreeUpgrade(string itemId, int hcCost)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_hc_element_free_upgrade", dict);
	}

	public void SendEvent_HcConsumeSkillUpgradeAll(string skillId, int playerLevel, int hcCost)
	{
		dict.Clear();
		dict.Add("skill_id", skillId);
		dict.Add("player_level", playerLevel);
		dict.Add("hc_cost", hcCost);
		LogEvent("ew2_hc_consume_skill_upgrade_all", dict);
	}

	public void SendEvent_EquipmentUpgradeFailIapPopup(string itemId, string yesOrNo, int playerLevel)
	{
		dict.Clear();
		dict.Add("item_id", itemId);
		dict.Add("yes_or_no", yesOrNo);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_iap_upgare_failure_popup_hc_attemp", dict);
	}

	public void SendEvent_IngameIAPPopupChoice(string iapId, string smallOrUsual, int playerLevel)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("samll_or_usual", smallOrUsual);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_iap_ingame_IAP_popup_small_attempt", dict);
	}

	public void SendEvent_RecommendedIapPopup(string iapId, int playerLevel)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_iap_recommend_IAP_popup", dict);
	}

	public void SendEvent_RecommendedIapPopupBuyAttempt(string iapId, int playerLevel)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_iap_recommend_popup_buy_attempt", dict);
	}

	public void SendEvent_RecommendedIapPopupBuySucceed(string iapId, int playerLevel)
	{
		dict.Clear();
		dict.Add("iap_id", iapId);
		dict.Add("player_level", playerLevel);
		LogEvent("ew2_iap_recommend_popup_buy_succeed", dict);
	}

	private void OnDestroy()
	{
		AStats.Flurry.EndSession();
		AStats.Kontagent.EndSession();
		_instance = null;
	}

	private void AddEventParameter(string parameterKey, object parameterValue)
	{
		dict.Add(parameterKey, parameterValue);
	}

	private void LogCustomEvent(string eventTypeId, string info)
	{
		dict.Clear();
		dict.Add("info", info);
		dict.Add("eventValue", 0);
		dict.Add("externalRef", 0);
		LogEvent(eventTypeId, dict);
	}

	private void LogCustomEvent(string eventTypeId, string info, int eventValue)
	{
		dict.Clear();
		dict.Add("info", info);
		dict.Add("eventValue", eventValue);
		dict.Add("externalRef", 0);
		LogEvent(eventTypeId, dict);
	}

	private void LogCustomEvent(string eventTypeId, string info, int eventValue, int externalReference)
	{
		dict.Clear();
		dict.Add("info", info);
		dict.Add("eventValue", eventValue);
		dict.Add("externalRef", externalReference);
		LogEvent(eventTypeId, dict);
	}

	private void LogEvent(string eventTypeId, int eventValue)
	{
		LogCustomEvent(eventTypeId, string.Empty, eventValue, 0);
	}

	private void LogEvent(string eventTypeId)
	{
		LogCustomEvent(eventTypeId, string.Empty, 0, 0);
	}

	private void LogEvent_IAP(string eventTypeId, Dictionary<string, object> eventParams)
	{
		if (GameManager.Instance.LateGameConst.EnableIAPVerifyReceipt)
		{
			LogEvent_Force(eventTypeId, eventParams);
		}
		else
		{
			LogEvent(eventTypeId, eventParams);
		}
	}

	private void LogEvent_Force(string eventTypeId, Dictionary<string, object> eventParams)
	{
		if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
		{
			string text = eventTypeId;
			foreach (string key in eventParams.Keys)
			{
				string text2 = text;
				text = text2 + " / " + key + "=" + eventParams[key].ToString();
			}
			if (!_isCrack && !_isSaveBroken)
			{
				ConsoleManager.Instance.OutputToConsole(text, EW_OUTPUT_TYPE.FLURRY);
			}
			else
			{
				ConsoleManager.Instance.OutputToConsole("JB_" + text, EW_OUTPUT_TYPE.FLURRY);
			}
		}
		advancedParams.Clear();
		foreach (KeyValuePair<string, object> eventParam in eventParams)
		{
			advancedParams.Add(eventParam.Key, eventParam.Value.ToString());
		}
		AStats.Flurry.LogEvent(eventTypeId, advancedParams);
		dict.Clear();
	}

	private void LogEvent(string eventTypeId, Dictionary<string, object> eventParams)
	{
		if (ConsoleManager.Instance != null && ConsoleManager.Instance.IsActive)
		{
			string text = eventTypeId;
			foreach (string key in eventParams.Keys)
			{
				string text2 = text;
				text = text2 + " / " + key + "=" + eventParams[key].ToString();
			}
			if (!_isCrack && !_isSaveBroken)
			{
				ConsoleManager.Instance.OutputToConsole(text, EW_OUTPUT_TYPE.FLURRY);
			}
			else
			{
				ConsoleManager.Instance.OutputToConsole("JB_" + text, EW_OUTPUT_TYPE.FLURRY);
			}
		}
		advancedParams.Clear();
		foreach (KeyValuePair<string, object> eventParam in eventParams)
		{
			advancedParams.Add(eventParam.Key, eventParam.Value.ToString());
		}
		if (!_isCrack && !_isSaveBroken)
		{
			AStats.Flurry.LogEvent(eventTypeId, advancedParams);
		}
		else
		{
			AStats.Flurry.LogEvent("ZJB_" + eventTypeId, advancedParams);
		}
		dict.Clear();
	}
}
