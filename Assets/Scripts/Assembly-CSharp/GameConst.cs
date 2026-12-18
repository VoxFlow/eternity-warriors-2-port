using UnityEngine;

public class GameConst : ScriptableObject
{
	public int GSPerHitReduce;

	public int GSPerComboIncrease;

	public int GSPerSecond;

	public float GSFullTimeScore;

	public int GSMaxComboCount;

	public int GS_SSS_STANDARD;

	public int GS_SS_STANDARD;

	public int GS_S_STANDARD;

	public int GS_A_STANDARD;

	public int GS_B_STANDARD;

	public float HARD_MODE_REWARD_TIMES = 1.25f;

	public float HARD_MODE_BOSS_RUSH_SC_TIMES = 1.25f;

	public float HARD_MODE_XP_TIMES = 1.25f;

	public float HARD_MODE_HC_TIMES = 1.25f;

	public float HARD_MODE_REWAN_TIMES = 1.25f;

	public int ConsoleMaxShowLine;

	public float MPGetWhenHurt;

	public float MPGetWhenAttack;

	public float MPMaxForPlayer;

	public float StMaxForPlayer;

	public float StCost;

	public float StRecoverPerSec;

	public string GS_RANK_1 = "S";

	public string GS_RANK_2 = "A";

	public string GS_RANK_3 = "B";

	public string GS_RANK_4 = "C";

	public string GS_RANK_5 = "D";

	public string GS_RANK_6 = "E";

	public int SUMMARY_AWARD_MONEY_RANK_S = 100;

	public int SUMMARY_AWARD_MONEY_RANK_A = 70;

	public int SUMMARY_AWARD_MONEY_RANK_B = 50;

	public int SUMMARY_AWARD_MONEY_RANK_C = 25;

	public int SUMMARY_AWARD_MONEY_RANK_D = 15;

	public float FovFactorForHightRes = 1f;

	public float FovFactorForLowRes = 0.9f;

	public float InWebTime = 0.2f;

	public float InWebSpeed = 0.3f;

	public float HurtFlashTime = 0.1f;

	public Color HurtFlashColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	public Color HurtDotColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	public Color HurtDotBloodColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	public Color HurtDotFreezeColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	public Color HurtDotFireColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	public Color HurtDotPoisonColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	public Color HurtCriticalFlashColor = new Color(0f, 0.8f, 0.8f, 1f);

	public float DualDumpingSUp = 30f;

	public float DualDumpingSDown = 30f;

	public float DualDumpingSMin = 0.02f;

	public float DualDumpingSMinTime = 0.05f;

	public float HeavyDumpingSUp = 30f;

	public float HeavyDumpingSDown = 30f;

	public float HeavyDumpingSMin = 0.02f;

	public float HeavyDumpingSMinTime = 0.05f;

	public bool EnableIAPVerifyReceipt = true;

	public bool EnableGluVerifyServer = true;

	public bool EnableStatistics = true;

	public string IAPVerifyCaInfo = string.Empty;

	public string IAPVerifyUrl_V = string.Empty;

	public string IAPVerifyUrl_GT = string.Empty;

	public float ChargeThreshold = 0.5f;

	public string StatisticsServerUrl = string.Empty;

	public string APP_ID = string.Empty;

	public string SECRET_KEY = string.Empty;

	public string MappingTable_Key = string.Empty;

	public string MappingTable_Value = string.Empty;

	public string PVPServerAddrStage = "http://bjapp-1.aws.glu.com:8282/v1/private/pvp";

	public string PVPServerAddrLive = "http://ew2rankandroid.glu.com/v1/private/pvp";

	public float HpTipValue = 0.2f;

	public float RageTipValue = 0.2f;

	public float FlashValue = 0.2f;

	public float FlashValue2 = 0.2f;

	public float BlockUnlockLevel = 3f;

	public float ChargeUnlockLevel = 7f;

	public int LowerDeviceLodLevel = 2;

	public int LowerDeviceMaxEnemy = 8;

	public int LowerDeviceMaxSoundClip = 3;

	public float HpPotionPercent = 0.5f;

	public float RagePotionPercent = 1f;

	public string GiftDataUrl = string.Empty;

	public string GiftDataClearUrl_Stage = string.Empty;

	public string GiftDataClearUrl_Live = string.Empty;

	public string IAPPurchasedDataUrl = string.Empty;

	public string registerPush_Url_Stage = string.Empty;

	public string registerPush_Url_Live = string.Empty;

	public int InventorySize = 50;

	public int InventoryYellowLine = 40;

	public int InventoryALertLine = 45;

	public int AdmarvelLevel = 8;

	public int PlayHavenLevel = 4;

	public float FancyHatHpRecoverPercent = 0.1f;

	public int BossRushAddTimeCost = 5;

	public int BossRushTimerHeightLimit = 20;

	public int MBoxOpenCost = 5;

	public int MBoxOpenAllCost = 10;

	public int MBoxHalfMaxTime = 4;

	public int PVPMessageShowTime = 5;

	public int PVPPowerScoreMatchCountInTour = 5;

	public int PVPPowerScoreVerify = 20000;

	public int HcLimited = 999999;

	public bool IsTcpProtocolEnabled = true;

	public string[] LoadingTips = new string[12]
	{
		"IDS_LOADING_REMIND_1", "IDS_LOADING_REMIND_2", "IDS_LOADING_REMIND_3", "IDS_LOADING_REMIND_4", "IDS_LOADING_REMIND_5", "IDS_LOADING_REMIND_6_ANDROID", "IDS_LOADING_REMIND_7", "IDS_LOADING_REMIND_8", "IDS_LOADING_REMIND_9", "IDS_LOADING_REMIND_10",
		"IDS_LOADING_REMIND_11", "IDS_LOADING_REMIND_12"
	};

	public int MAX_GUEST_NAME_COUNT = 99999;

	public string[] PHOTON_SERVER_ADDRESS = new string[3] { "glu-us.exitgamescloud.com", "glu-asia.exitgamescloud.com", "glu-eu.exitgamescloud.com" };

	public string[] PHOTON_SERVER_ADDRESS_PVP = new string[3] { "glu-us.exitgamescloud.com", "glu-asia.exitgamescloud.com", "glu-eu.exitgamescloud.com" };

	public string[] PHOTON_SERVER_NAME_IDS = new string[3] { "IDS_US", "IDS_ASIA", "IDS_EU" };

	public bool IsMaxRoomListLimited;

	public int MAX_ROOM_LIST;

	public int LOBBY_REFEASH_INTERVAL = 5;

	public int GET_RANDOM_ROOMS_COUNT = 10;

	public bool IsTransferDataInLoading = true;

	public int BladeSlideEnableLevel;

	public int DefenseCost;

	public bool StartDefenseFromRelease;

	public string RecommendIAPHcId = "com.glu.ewarriors2.HC_10";

	public string RecommendIAPHcId_2 = "com.glu.ewarriors2.HC_20";

	public string RecommnedIAPScId = "com.glu.ewarriors2.SC_10";

	public string RecommnedIAPScId_2 = "com.glu.ewarriors2.SC_20";

	public int MAX_HP_POTION_COUNT = 10;

	public bool ShowTapjoyVideo = true;

	public string _versionUrl = "http://bjstudio.s3.amazonaws.com/ew2/{0}/{1}/generic/{2}/version";

	public bool _useVersionUrl;

	public string _bundleS3Url = "http://bjstudio.s3.amazonaws.com/ew2/{0}";

	public string _bundleCDNUrl = "http://d2fo9k0pax5pvp.cloudfront.net/ew2/{0}";

	public bool _useS3WhenCdnFail;

	public int AttackBuffEffect = 60;

	public int AttackBuffPrice = 5;

	public int DefendBuffEffect = 60;

	public int DefendBuffPrice = 5;

	public bool isCoinBuffOn;

	public int coinBuffEffect = 200;

	public string coinBuffStartTime = "2012,10,10,0,0,0";

	public string coinBuffEndTime = "2012,10,12,0,0,0";

	public bool isGangnamPopupOn = true;

	public float GangnamCDTime;

	public int GangnamAniLoopCount;

	public float ReviveDamage = 10f;

	public float ReviveDamageForDragon = 1f;

	public float ReviveDamageForAutoRevive = 1f;

	public DragonLevelData[] DragonData;

	public int[] weaponUpgradeAttValues;

	public int[] armorUpgradeAttValues;

	public int[] dragonWeaponUpgradeAttValues;

	public int[] dragonArmorUpgradeAttValues;

	public int hpPotionRecommendLine;

	public int ragePotionRecommendLine;

	public string hpRecommendStoreId;

	public string rageRecommendStoreId;

	public float _upgradeAllHcCostPercent = 0.8f;

	public bool _upgradeItemOnSale_Sc;

	public float _upgradeItemSalePercent_Sc = 0.8f;

	public string _upgradeItemOnSaleStartTime_Sc;

	public string _upgradeItemOnSaleEndTime_Sc;

	public bool _upgradeItemOnSale_Hc;

	public float _upgradeItemSalePercent_Hc = 0.8f;

	public string _upgradeItemOnSaleStartTime_Hc;

	public string _upgradeItemOnSaleEndTime_Hc;

	public bool _iCloudLoadLimited = true;

	public int _iCloudLoadCDTimeSeconds = 32400;

	public bool _iCloudAutoSaveWhenGameSave;

	public float pvpScoreScale1 = 1.5f;

	public float pvpScoreScale2 = 3f;

	public float pvpScoreClamp = 500f;

	public float pvpScoreThrshMin = 100f;

	public float pvpScoreThrshMaxWin = 500f;

	public float pvpScoreThrshMaxLose = 500f;

	public int pvpPracticeScBonusWin = 15;

	public int pvpPracticeScBonusLose = 5;

	public int pvpPracticeScBonusDraw = 10;

	public int hpPotionCountMax = 10;

	public int ragePotionCountMax = 10;

	public int pvpLvlMin = 15;
}
