using System;
using System.Collections.Generic;
using Glu.Kontagent;
using Glu.Plugins.AAds;
using UnityEngine;

public class PluginManager : MonoBehaviour
{
	public enum HcSource
	{
		E_HCS_IN_GAME = 0,
		E_HCS_STORE = 1,
		E_HCS_UPGRADE = 2,
		E_HCS_RECOMMEND = 3,
		E_HCS_SKILL = 4,
		E_HCS_ADD_TIME = 5,
		E_MBOX = 6
	}

	public enum HcConsumeType2
	{
		equipment = 0,
		element = 1,
		rage = 2,
		pack = 3,
		health = 4,
		revive = 5,
		upgradeEquipment = 6,
		elementInUpgrade = 7,
		stageSelect = 8,
		popup = 9,
		skillUpgradeAll = 10,
		skillUPgrade = 11,
		damageBuff = 12,
		defenceBuff = 13,
		mboxContinue = 14,
		mboxOpen = 15,
		mboxOpen5 = 16,
		none = 17
	}

	public enum HcConsumeType3
	{
		weapon = 0,
		armor = 1,
		rage = 2,
		none = 3
	}

	public string _AdmarvalSiteIdForIphone;

	public string _AdmarvalSiteIdForIpad;

	public string _AdmarvalPartnerId;

	public string _StagePushKey;

	public string _StageSecretKey;

	public string _LivePushKey;

	public string _LiveSecretKey;

	public string _ratingURL;

	public string _StagePlayHavenToken;

	public string _StagePlayHavenSecretKey;

	public string _LivePlayHavenToken;

	public string _LivePlayHavenSecretKey;

	public string _PlayHavenPlacementMoregame;

	public string _PlayHavenPlacementLaunchgame;

	public string _PlayHavenPlacementStoreLaunch;

	public string _PlayHavenPlacementTjclosed;

	public string _PlayHavenPlacementIapCancelledInStore;

	public string _PlayHavenPlacementTutorialStart;

	public string _PlayHavenPlacementTutorialEnd;

	public string _PlayHavenPlacementLevelCompleted;

	public string _stageChartBoostAppId;

	public string _stageChartBoostAppSignature;

	public string _liveChartBoostAppId;

	public string _liveChartBoostAppSignature;

	public string _TapjoyAppKey;

	public string _TapjoySecretKey;

	public string _TapjoyPPE_ID;

	private static PluginManager _instance;

	public static bool _localPushNotification = true;

	private float _timer;

	public static PluginManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(PluginManager)) as PluginManager;
			}
			return _instance;
		}
	}

	public bool IsLastCloudProcessComplete
	{
		get
		{
			return PluginICloud.IsQueryCompleted;
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
		if (GameManager.Instance.PlayerProfile != null)
		{
			_timer = GameManager.Instance.PlayerProfile.PlayTime;
		}
		if (_timer >= 3600f)
		{
			_timer = -1f;
		}
	}

	private void Update()
	{
		if (!(_timer >= 0f))
		{
			return;
		}
		_timer += Time.deltaTime;
		if (GameManager.Instance.PlayerProfile != null)
		{
			GameManager.Instance.PlayerProfile.PlayTime = _timer;
		}
		if (_timer >= 3600f)
		{
			if (GameManager.Instance.PlayerProfile.PlayTimeStep == 2)
			{
				AStats.MobileAppTracking.TrackAction("event_60");
				_timer = -1f;
				GameManager.Instance.PlayerProfile.PlayTimeStep++;
			}
		}
		else if (_timer >= 1800f)
		{
			if (GameManager.Instance.PlayerProfile.PlayTimeStep == 1)
			{
				AStats.MobileAppTracking.TrackAction("event_30");
				GameManager.Instance.PlayerProfile.PlayTimeStep++;
			}
		}
		else if (_timer >= 900f && GameManager.Instance.PlayerProfile.PlayTimeStep == 0)
		{
			AStats.MobileAppTracking.TrackAction("event_15");
			GameManager.Instance.PlayerProfile.PlayTimeStep++;
		}
	}

	private void FixedUpdate()
	{
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			AStats.Kontagent.StartSession();
			AStats.Flurry.StartSession();
			ANotificationManager.ClearActiveNotifications();
			ANotificationManager.ClearScheduledNotifications();
		}
		else
		{
			AStats.Flurry.EndSession();
			AStats.Kontagent.EndSession();
		}
	}

	private void OnApplicationQuit()
	{
	}

	public void ShowAd(bool isShow)
	{
		if (!isShow && AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
	}

	public void GoToRate()
	{
		Application.OpenURL(_ratingURL);
	}

	public void ShowPlayHaven_MoreGame()
	{
		if (!GamePadManager.Instance.GamePadEnabled)
		{
			Advertising.LaunchGetMoreGames();
		}
	}

	public void ShowPlayHaven_LaunchGame()
	{
		if (GameManager.Instance.PlayerProfile.CurrentLevel > GameManager.Instance.LateGameConst.PlayHavenLevel && !PGSNetworkManager.Instance.IsMultiplayerMode && !PGSNetworkManager.Instance.IsPVPEnabled && !GamePadManager.Instance.GamePadEnabled)
		{
			Advertising.ShowInterstitial("game_launch");
		}
	}

	public void ShowPlayHaven(string placement)
	{
		if (!PGSNetworkManager.Instance.IsMultiplayerMode && !PGSNetworkManager.Instance.IsPVPEnabled && !GamePadManager.Instance.GamePadEnabled)
		{
			Advertising.ShowInterstitial(placement);
		}
	}

	public int GetBadgeNumber()
	{
		return 0;
	}

	public void OnTapjoyVideo(bool videoEnabled)
	{
	}

	public void RegisterTapjoyPointHandle(PluginTapjoy.TapjoyPointHandler handler)
	{
	}

	public void ShowTapjoy()
	{
	}

	public void PPE()
	{
		PluginTapjoy.ActionComplete(_TapjoyPPE_ID);
	}

	public void ActionComplete(string id)
	{
		PluginTapjoy.ActionComplete(id);
	}

	public bool IsTapJoyOpen()
	{
		return PluginTapjoy.IsTapJoyOpen();
	}

	public void ShowAdColony()
	{
	}

	public void LoadFileFromCloud(string localFileName)
	{
		PluginICloud.StartLoadFileInCloud(localFileName);
	}

	public byte[] GetCloudFile()
	{
		return PluginICloud.CloudFile;
	}

	public void SaveFileToCloud(string localFileName, byte[] data)
	{
		PluginICloud.SaveFileToCloud(localFileName, data);
	}

	public void trackFinishDailyQuest(string id, int difficulty, bool isFail)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string st = "Daily_Quest_Finish";
		if (isFail)
		{
			st = "Daily_Quest_Fail";
		}
		string st2 = null;
		switch (difficulty)
		{
		case 1:
			st2 = "Easy";
			break;
		case 2:
			st2 = "Normal";
			break;
		case 3:
			st2 = "Hard";
			break;
		}
		Kontagent.LogEvent(id, st, st2, string.Empty, currentLevel, 0);
	}

	public void trackPvPWait()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bp1", PvPManager.Instance.Score.ToString());
		dictionary.Add("pwr1", PvPManager.Instance.PowerScore.ToString());
		string st = "PVP";
		string st2 = "Hard_To_Find_Matches";
		string empty = string.Empty;
		empty = (PvPManager.Instance.IsPractice ? "Host_Wait_Too_Long_Prac" : "Host_Wait_Too_Long_Tour");
		Kontagent.LogEvent(" ", st, st2, empty, null, dictionary);
	}

	public void trackStartPvP()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bp1", PvPManager.Instance.Score.ToString());
		dictionary.Add("pwr1", PvPManager.Instance.PowerScore.ToString());
		dictionary.Add("bp2", PvPManager.Instance.OtherRankScore.ToString());
		dictionary.Add("pwr2", PvPManager.Instance.OtherPowerScore.ToString());
		string text = "_Rank";
		if (PvPManager.Instance.IsPractice)
		{
			text = ((!PvPUIController.IsPvPChallengeFriends) ? "_Practice" : "_GC");
		}
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Rank_Attraction", "Game_Starts" + text, GameManager.Instance.PlayerProfile.ServerAreaId, dictionary);
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Game_Ending" + text, "PVP_Game_Starts" + text, GameManager.Instance.PlayerProfile.ServerAreaId, dictionary);
		if (!PhotonNetwork.isMasterClient && !PvPManager.Instance.IsPractice)
		{
			trackPvPMatchMakingSucceedRule(dictionary);
			int num = ((PvPManager.Instance.PowerScore <= PvPManager.Instance.OtherPowerScore) ? PvPManager.Instance.OtherPowerScore : PvPManager.Instance.PowerScore);
			int num2 = Math.Abs(PvPManager.Instance.PowerScore - PvPManager.Instance.OtherPowerScore);
			trackPvPMatchMakingUE(((float)num2 <= 0.2f * (float)num) ? true : false, dictionary);
		}
	}

	public void trackPvPPotion()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Potions", "PVP_Rage_Potion", GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackPvPRewardReceived(string itemId, int hc)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bp", PvPManager.Instance.Score.ToString());
		dictionary.Add("pwr", PvPManager.Instance.PowerScore.ToString());
		Kontagent.LogEvent(itemId, "PVP", "PVP_Reward_Received", string.Empty, hc, dictionary);
		Kontagent.LogEvent(itemId, "SINK_SOURCE", "PVP_Reward_Received", string.Empty, hc, dictionary);
	}

	public void trackPvPDailyReward(int hcValue, bool total)
	{
		string empty = string.Empty;
		empty = ((!total) ? "Daily" : "Total");
		Kontagent.LogEvent("HC_Amount", "PVP", "PVP_Daily_Reward", empty, hcValue);
		Kontagent.LogEvent("HC_Amount", "SINK_SOURCE", "PVP_Daily_Reward", empty, hcValue);
	}

	public void trackPvPDrop()
	{
		string st = "Player_Drop_Rank";
		if (PvPManager.Instance.IsPractice)
		{
			st = ((!PvPUIController.IsPvPChallengeFriends) ? "Player_Drop_Practice" : "Player_Drop_GC");
		}
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Player_Drop", st, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackPressPvP(bool isPractice)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bp1", PvPManager.Instance.Score.ToString());
		dictionary.Add("pwr1", PvPManager.Instance.PowerScore.ToString());
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Player_Choice", (!isPractice) ? "PVP_Rank" : "PVP_Practice", GameManager.Instance.PlayerProfile.ServerAreaId, dictionary);
	}

	public void trackPvPEnd(PvPManager.Result res, bool isPractice)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = "_Rank";
		if (isPractice)
		{
			dictionary.Add("bp1", PvPManager.Instance.Score.ToString());
			dictionary.Add("pwr1", PvPManager.Instance.PowerScore.ToString());
			dictionary.Add("bp2", PvPManager.Instance.OtherRankScore.ToString());
			dictionary.Add("pwr2", PvPManager.Instance.OtherPowerScore.ToString());
			text = (PvPUIController.IsPvPChallengeFriends ? "_GC" : "_Practice");
		}
		else
		{
			dictionary.Add("bp1", PvPManager.Instance.Score.ToString());
			dictionary.Add("pwr1", PvPManager.Instance.PowerScore.ToString());
			dictionary.Add("bp_diff1", (PvPManager.Instance.Score - PvPManager.Instance.orgnScore).ToString());
			dictionary.Add("bp2", PvPManager.Instance.OtherRankScore.ToString());
			dictionary.Add("pwr2", PvPManager.Instance.OtherPowerScore.ToString());
			dictionary.Add("bp_diff2", (PvPManager.Instance.OtherRankScore - PvPManager.Instance.OtherOrgnScore).ToString());
		}
		string empty = string.Empty;
		if (PvPManager.Instance.IsPlayerQuitPvP)
		{
			PvPManager.Instance.IsPlayerQuitPvP = false;
			empty = "PVP_Game_Player_Quit";
		}
		else
		{
			switch (res)
			{
			case PvPManager.Result.E_LOSE:
				empty = "PVP_Game_Lose";
				break;
			case PvPManager.Result.E_WIN:
				empty = "PVP_Game_Win";
				break;
			default:
				empty = "PVP_Game_Draw";
				break;
			}
		}
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Game_Ending" + text, empty + text, GameManager.Instance.PlayerProfile.ServerAreaId, dictionary);
	}

	public void trackPvPDie(int leftTime)
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "Numberical_Player_Die", "Player_Die_Left_Time", leftTime);
	}

	public void trackPvPDailyTimes(int times)
	{
		string st = "Player_PVP_Times_1";
		switch (times)
		{
		default:
			return;
		case 5:
			st = "Player_PVP_Times_5";
			break;
		case 10:
			st = "Player_PVP_Times_10";
			break;
		case 25:
			st = "Player_PVP_Times_25";
			break;
		case 1:
			break;
		}
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Times_Per_Day", st, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackPvPTime(int times)
	{
		string st = "Player_PVP_Times_Total_5";
		switch (times)
		{
		default:
			return;
		case 25:
			st = "Player_PVP_Times_Total_25";
			break;
		case 40:
			st = "Player_PVP_Times_Total_40";
			break;
		case 65:
			st = "Player_PVP_Times_Total_65";
			break;
		case 200:
			st = "Player_PVP_Times_Total_200";
			break;
		case 400:
			st = "Player_PVP_Times_Total_400";
			break;
		case 800:
			st = "Player_PVP_Times_Total_800";
			break;
		case 1300:
			st = "Player_PVP_Times_Total_1300";
			break;
		case 2600:
			st = "Player_PVP_Times_Total_2600";
			break;
		case 10000:
			st = "Player_PVP_Times_Total_10000";
			break;
		case 5:
			break;
		}
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Times_Total", st, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackPvPBuyEnergy(int times)
	{
		string st = ((!PvPManager.Instance.IsPractice) ? "Purchase_In_Tournament" : "Purchase_In_Practice");
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "PVP", "PVP_Energy_Purchase", st, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackArenaStart(bool isMult)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("levelId", GameManager.Instance.SelectedStageId);
		string st = ((!isMult) ? "Single_Player" : "Multi_Player");
		Kontagent.LogEvent(" ", "Arena_Start", st, string.Empty, currentLevel, 0, dictionary);
	}

	public void trackArenaFinish(bool isMult)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("levelId", GameManager.Instance.SelectedStageId);
		string st = ((!isMult) ? "Single_Player" : "Multi_Player");
		Kontagent.LogEvent(" ", "Arena_Finish", st, string.Empty, currentLevel, 0, dictionary);
	}

	public void trackArenaFail(bool isMult, bool isDie)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("levelId", GameManager.Instance.SelectedStageId);
		string st = ((!isMult) ? "Single_Player" : "Multi_Player");
		string st2 = ((!isDie) ? "Time_Up" : "Die");
		Kontagent.LogEvent(" ", "Arena_Fail", st, st2, currentLevel, 0, dictionary);
	}

	public void trackGift(string id)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent("SHOWED", "FREE_GIFT", "0", string.Empty, currentLevel, 0);
		Kontagent.LogEvent("CLICKED", "FREE_GIFT", string.Empty, string.Empty, currentLevel, 0);
		Kontagent.LogEvent("COMPLETED", "FREE_GIFT", id, string.Empty, currentLevel, 0);
	}

	public void trackInMissionAction(string action)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		Kontagent.LogEvent(selectedStageId, "IN_MISSION_ACTION", action, string.Empty, currentLevel, 0);
	}

	public void trackTutorial(string stepId, bool isUI)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent(stepId, "TUTORIAL_STEP_COMPLETED", string.Empty, string.Empty, currentLevel, 0);
		if (isUI)
		{
			FlurryManager.Instance.SendEvent_TutorialUI(stepId);
		}
		else
		{
			FlurryManager.Instance.SendEvent_TutorialLevel(stepId);
		}
	}

	public void trackLevelUp()
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent("Player_Level", "LEVEL_UP", string.Empty, string.Empty, currentLevel, 0);
		FlurryManager.Instance.SendEvent_PlayerLevelUp(currentLevel, GameManager.Instance.PlayerProfile.CurrentSoftCurrency, GameManager.Instance.PlayerProfile.TotalSc);
	}

	public void trackStartMission(string weapon)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("weaponName", weapon);
		Kontagent.LogEvent(selectedStageId, "MISSION_STARTED", "DIFFICULTY", string.Empty, currentLevel, 0, dictionary);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		if (AppManager.Instance.BundlesEnabled)
		{
			dictionary2.Add("app_version", AppManager.Instance.BuildInfo.AppVersion);
		}
		string empty = string.Empty;
		if (GameManager.Instance.IsHardMode)
		{
			Kontagent.LogEvent(selectedStageId, "Hard_Mode", "Difficulty", "Start_Hard", currentLevel, 0, dictionary2);
			empty = "Hard";
		}
		else
		{
			Kontagent.LogEvent(selectedStageId, "Normal_Mode_Single", "Difficulty", "Start_Normal", currentLevel, 0, dictionary2);
			empty = "Normal";
		}
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		dictionary3.Add("pwr", PvPManager.Instance.PowerScore.ToString());
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
			{
				Kontagent.LogEvent(selectedStageId, "COOP_STARTED", empty, string.Empty, currentLevel, 0, dictionary3);
			}
			else if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				Kontagent.LogEvent(selectedStageId, "SINGLEPLAYER_STARTED", empty, string.Empty, currentLevel, 0, dictionary3);
			}
		}
	}

	public void trackPlayerDie(string enemy, int playerCount)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		FlurryManager.Instance.SendEvent_PlayerDie(currentLevel, playerCount, selectedStageId, enemy);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (AppManager.Instance.BundlesEnabled)
		{
			dictionary.Add("app_version", AppManager.Instance.BuildInfo.AppVersion);
			dictionary.Add("Enemy_Id", enemy);
		}
		if (GameManager.Instance.IsHardMode)
		{
			Kontagent.LogEvent(selectedStageId, "Hard_Mode", "Difficulty", "Player_Die_Hard", currentLevel, 0, dictionary);
		}
		else
		{
			Kontagent.LogEvent(selectedStageId, "Normal_Mode_Single", "Difficulty", "Player_Die_Normal", currentLevel, 0, dictionary);
		}
	}

	public void trackQuitMission()
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (AppManager.Instance.BundlesEnabled)
		{
			dictionary.Add("app_version", AppManager.Instance.BuildInfo.AppVersion);
		}
		if (GameManager.Instance.IsHardMode)
		{
			Kontagent.LogEvent(selectedStageId, "Hard_Mode", "Difficulty", "Quit_To_Main_Hard", currentLevel, 0, dictionary);
		}
		else
		{
			Kontagent.LogEvent(selectedStageId, "Normal_Mode_Single", "Difficulty", "Quit_To_Main_Normal", currentLevel, 0, dictionary);
		}
	}

	public void trackFailMission(string weapon)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("weaponName", weapon);
		Kontagent.LogEvent(selectedStageId, "MISSION_FAILED", "DIFFICULTY", string.Empty, currentLevel, 0, dictionary);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		if (AppManager.Instance.BundlesEnabled)
		{
			dictionary2.Add("app_version", AppManager.Instance.BuildInfo.AppVersion);
		}
		string empty = string.Empty;
		if (GameManager.Instance.IsHardMode)
		{
			Kontagent.LogEvent(selectedStageId, "Hard_Mode", "Difficulty", "Fail_Hard", currentLevel, 0, dictionary2);
			empty = "Hard";
		}
		else
		{
			Kontagent.LogEvent(selectedStageId, "Normal_Mode_Single", "Difficulty", "Fail_Normal", currentLevel, 0, dictionary2);
			empty = "Normal";
		}
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		dictionary3.Add("pwr", PvPManager.Instance.PowerScore.ToString());
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
			{
				Kontagent.LogEvent(selectedStageId, "COOP_FAILED", empty, string.Empty, currentLevel, 0, dictionary3);
			}
			else if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				Kontagent.LogEvent(selectedStageId, "SINGLEPLAYER_FAILED", empty, string.Empty, currentLevel, 0, dictionary3);
			}
		}
	}

	public void trackFinishMission(string weapon)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("weaponName", weapon);
		Kontagent.LogEvent(selectedStageId, "MISSION_COMPLETED", "DIFFICULTY", string.Empty, currentLevel, 0, dictionary);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		if (AppManager.Instance.BundlesEnabled)
		{
			dictionary2.Add("app_version", AppManager.Instance.BuildInfo.AppVersion);
		}
		string empty = string.Empty;
		if (GameManager.Instance.IsHardMode)
		{
			Kontagent.LogEvent(selectedStageId, "Hard_Mode", "Difficulty", "Finish_Hard", currentLevel, 0, dictionary2);
			empty = "Hard";
		}
		else
		{
			Kontagent.LogEvent(selectedStageId, "Normal_Mode_Single", "Difficulty", "Finish_Normal", currentLevel, 0, dictionary2);
			empty = "Normal";
		}
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		dictionary3.Add("pwr", PvPManager.Instance.PowerScore.ToString());
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
			{
				Kontagent.LogEvent(selectedStageId, "COOP_COMPLETED", empty, string.Empty, currentLevel, 0, dictionary3);
			}
			else if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				Kontagent.LogEvent(selectedStageId, "SINGLEPLAYER_COMPLETED", empty, string.Empty, currentLevel, 0, dictionary3);
			}
		}
	}

	public void trackStoreFilter(string category)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent(category, "STORE_FILTER", string.Empty, string.Empty, currentLevel, 0);
	}

	public void trackCompareBuy(string id)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent(id, "STORE_COMPARE_BUY", string.Empty, string.Empty, currentLevel, 0);
	}

	public void trackExitIap(bool isInGame)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string st = ((!isInGame) ? "In_Store" : "In_Game");
		Kontagent.LogEvent("IAP_EXIT", "ADD_CURRENCY", st, string.Empty, currentLevel, 0);
	}

	public void trackScConsume(string source, int amount)
	{
		trackScConsume(source, amount, null);
	}

	public void trackScConsume(string source, int amount, string id)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SourceName", source);
		if (id != null)
		{
			if (source == "Health_Potion_In_Store")
			{
				FlurryManager.Instance.SendEvent_ScConsumeInStore(currentLevel, id);
				Kontagent.LogEvent("Health_Potion", "SC_CONSUMABLE_PURCHASED", "Health_Potion", string.Empty, currentLevel, amount);
			}
			else if (source == "Skill")
			{
				FlurryManager.Instance.SendEvent_SkillUpgrade_sc(currentLevel, id);
			}
		}
		Kontagent.LogEvent("Sink", "SINK_SOURCE", "SC", string.Empty, currentLevel, -amount, dictionary);
	}

	public void trackGainHc(string source, int amount)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent("Source", "SINK_SOURCE", source, string.Empty, currentLevel, amount);
	}

	public void trackGainSc(string source, int amount)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SourceName", source);
		Kontagent.LogEvent("Source", "SINK_SOURCE", "SC", string.Empty, currentLevel, amount, dictionary);
	}

	public void trackNotBuyRecommend(string id)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Kontagent.LogEvent(id, "WEAPON_RECOMMENDED", "NOT_PURCHASED", string.Empty, currentLevel, 0);
	}

	public void trackIapFailed(HcSource source, string id)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		int iapDollar = IAPManager.Instance.getIapDollar(id);
		Kontagent.LogEvent(id, "Economy", "IAP_FAILED", string.Empty, currentLevel, iapDollar);
		if ((bool)PromotionIAPController.Instance && PromotionIAPController.Instance.IsPurchasing)
		{
			trackPromotionIAPPurchase(id, "IAP_Purchase_Fail");
		}
	}

	public void trackIapCancel(HcSource source, string id)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		int iapDollar = IAPManager.Instance.getIapDollar(id);
		Kontagent.LogEvent(id, "Economy", "IAP_CANCELLED", string.Empty, currentLevel, iapDollar);
		if ((bool)PromotionIAPController.Instance && PromotionIAPController.Instance.IsPurchasing)
		{
			trackPromotionIAPPurchase(id, "IAP_Purchase_Cancel");
		}
	}

	public void trackHcConsume(HcSource source, string id, HcConsumeType2 type2, int amount, int itemLevel)
	{
		trackHcConsume(source, id, type2, HcConsumeType3.none, amount, 1, itemLevel);
	}

	public void trackHcConsume(HcSource source, HcConsumeType2 type2, int amount, int playerCount)
	{
		trackHcConsume(source, " ", type2, HcConsumeType3.none, amount, playerCount, 0);
	}

	public void trackHcConsume(HcSource source, string id, HcConsumeType2 type2, int amount)
	{
		trackHcConsume(source, id, type2, HcConsumeType3.none, amount, 1, 0);
	}

	public void trackHcConsume(HcSource source, string id, HcConsumeType2 type2, HcConsumeType3 type3, int amount)
	{
		trackHcConsume(source, id, type2, type3, amount, 1, 0);
	}

	public void trackHcConsume(HcSource source, int amount, int playerCount)
	{
		trackHcConsume(source, string.Empty, HcConsumeType2.none, HcConsumeType3.none, amount, playerCount, 0);
	}

	public void trackMBox(string st2, int cost, string[] items)
	{
		string text = " ";
		string st3 = string.Empty;
		switch (st2)
		{
		case "Mbox_Give_Up_1":
			text = "Give_Up_1_" + GameManager.Instance.PlayerProfile.MBoxHalfTime;
			st3 = "Give_Up_1_" + GameManager.Instance.PlayerProfile.MBoxHalfTime;
			break;
		case "Mbox_Give_Up_3":
			text = "Give_Up_3_" + GameManager.Instance.PlayerProfile.MBox5HalfTime;
			st3 = "Give_Up_3_" + GameManager.Instance.PlayerProfile.MBox5HalfTime;
			break;
		case "Mbox_Open_1":
			text = "Open_1";
			st3 = "Open_1";
			break;
		case "Mbox_Open_3":
			text = "Open_3";
			st3 = "Open_3";
			break;
		}
		Dictionary<string, string> dictionary = null;
		if (items != null)
		{
			dictionary = new Dictionary<string, string>();
			for (int i = 0; i < items.Length; i++)
			{
				dictionary.Add("Item" + i, items[i]);
			}
		}
		Kontagent.LogEvent(text, "Mbox", st2, st3, GameManager.Instance.PlayerProfile.CurrentLevel, cost, dictionary);
	}

	public void trackHcConsume(HcSource source, string id, HcConsumeType2 type2, HcConsumeType3 type3, int amount, int playerCount, int itemLevel)
	{
		int num = GameManager.Instance.PlayerProfile.CurrentLevel;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		string st = string.Empty;
		string st2 = string.Empty;
		string st3 = string.Empty;
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		switch (source)
		{
		case HcSource.E_HCS_IN_GAME:
			st = "In_Game";
			flag = true;
			flag3 = true;
			break;
		case HcSource.E_HCS_STORE:
			st = "In_Store";
			break;
		case HcSource.E_HCS_SKILL:
			st = "Skill";
			break;
		case HcSource.E_HCS_RECOMMEND:
			st = "Recommend";
			flag2 = true;
			break;
		case HcSource.E_HCS_UPGRADE:
			st = "Upgrade";
			break;
		case HcSource.E_HCS_ADD_TIME:
			st = "Add_Time";
			break;
		case HcSource.E_MBOX:
			st = "Mbox";
			break;
		}
		switch (type2)
		{
		case HcConsumeType2.equipment:
			FlurryManager.Instance.SendEvent_HcConsumeInStore(num, id, amount);
			st2 = "Equipment";
			flag2 = true;
			switch (type3)
			{
			case HcConsumeType3.armor:
				text = "Armor";
				break;
			case HcConsumeType3.weapon:
				text = "Weapon";
				break;
			}
			break;
		case HcConsumeType2.health:
			st2 = "Health_Potion";
			text2 = "Health_Potion";
			text = "Health_Potion_In_Game";
			FlurryManager.Instance.SendEvent_HcConsumeHealthPotion(num, playerCount, selectedStageId);
			break;
		case HcConsumeType2.popup:
			switch (type3)
			{
			case HcConsumeType3.weapon:
				FlurryManager.Instance.SendEvent_BuyRecommendWeaponInPopup(id, selectedStageId, num, amount);
				st3 = "weapon";
				flag2 = true;
				text = "Weapon";
				break;
			case HcConsumeType3.armor:
				FlurryManager.Instance.SendEvent_BuyRecommendArmorInPopup(id, selectedStageId, num, amount);
				st3 = "armor";
				text = "Armor";
				flag2 = true;
				break;
			case HcConsumeType3.rage:
				FlurryManager.Instance.SendEvent_BuyRecommendRagePotionInPopup(selectedStageId, num, amount);
				st3 = "Rage_Potion";
				break;
			}
			st2 = "Recommended_Popup";
			break;
		case HcConsumeType2.rage:
			st2 = "Rage_Potion";
			text2 = "Rage_Potion";
			text = "Rage_Potion";
			flag = true;
			switch (source)
			{
			case HcSource.E_HCS_STORE:
				FlurryManager.Instance.SendEvent_HcConsumeInStore(num, id, amount);
				break;
			case HcSource.E_HCS_IN_GAME:
				FlurryManager.Instance.SendEvent_HcConsumeRagePotion(num, playerCount, selectedStageId);
				break;
			}
			break;
		case HcConsumeType2.revive:
			FlurryManager.Instance.SendEvent_HcConsumeRevive(num, playerCount, selectedStageId, amount);
			st2 = "Revive";
			text2 = "Revive";
			text = "Revive";
			break;
		case HcConsumeType2.skillUPgrade:
			st2 = "Single_Upgrade";
			flag2 = true;
			text = "Skill_Single";
			break;
		case HcConsumeType2.skillUpgradeAll:
			FlurryManager.Instance.SendEvent_HcConsumeSkillUpgradeAll(id, num, amount);
			id = "Skill_Unlock_All";
			st2 = "Upgrade_All";
			text = "Skill_All";
			flag2 = true;
			break;
		case HcConsumeType2.stageSelect:
			FlurryManager.Instance.SendEvent_SendEvent_HcConsumeBuyRecommendWeapon(num, id);
			st2 = "Stage_Select_Menu";
			flag4 = true;
			IntentionManager.Instance.IsBuyRecommned = true;
			break;
		case HcConsumeType2.elementInUpgrade:
			FlurryManager.Instance.SendEvent_HcConsumePurchaseElementInUpgrading(num, amount, id);
			st2 = "Element_in_upgrading";
			num = itemLevel;
			break;
		case HcConsumeType2.upgradeEquipment:
			st2 = "Upgrade_Attempt_HC";
			num = itemLevel;
			break;
		case HcConsumeType2.element:
			FlurryManager.Instance.SendEvent_HcConsumeInStore(num, id, amount);
			st2 = "Element";
			text = "Element";
			flag = true;
			text2 = id;
			break;
		case HcConsumeType2.pack:
			FlurryManager.Instance.SendEvent_HcConsumeInStore(num, id, amount);
			st2 = "Package";
			flag2 = true;
			text = "Package";
			break;
		case HcConsumeType2.damageBuff:
			text2 = "Damage_Buff";
			text = "Damage_Buff";
			FlurryManager.Instance.SendEvent_buff_attack(num, playerCount, selectedStageId);
			break;
		case HcConsumeType2.defenceBuff:
			text2 = "Defense_Buff";
			text = "Defense_Buff";
			FlurryManager.Instance.SendEvent_buff_defend(num, playerCount, selectedStageId);
			break;
		case HcConsumeType2.mboxContinue:
			st2 = "Mbox_Continue";
			break;
		case HcConsumeType2.mboxOpen:
			st2 = "Mbox_Open_1";
			break;
		case HcConsumeType2.mboxOpen5:
			st2 = "Mbox_Opne_5";
			break;
		}
		if (source == HcSource.E_HCS_ADD_TIME)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("levelId", selectedStageId);
			st2 = ((playerCount <= 1) ? "Single_Player" : "Multi_Player");
			Kontagent.LogEvent("Add_Time", st, st2, string.Empty, num, amount, dictionary);
		}
		else
		{
			Kontagent.LogEvent(id, st, st2, st3, num, amount);
		}
		Kontagent.LogEvent("Sink", "SINK_SOURCE", "HC", string.Empty, num, -amount);
		if (flag)
		{
			Kontagent.LogEvent(text2, "HC_CONSUMABLE_PURCHASED", text, string.Empty, num, amount);
		}
		else if (flag2)
		{
			Kontagent.LogEvent(id, "HC_DURABLE_PURCHASED", text, string.Empty, num, amount);
		}
		if (flag3)
		{
			if (text.CompareTo("Rage_Potion") == 0)
			{
				text = "Rage_Potion_In_Game";
			}
			Kontagent.LogEvent(text2, "IN_MISSION_PURCHASE", text, string.Empty, num, amount);
		}
		if (flag4)
		{
			Kontagent.LogEvent(id, "WEAPON_RECOMMENDED", "PURCHASED", string.Empty, num, amount);
		}
	}

	public void trackIAPPurchaseAttempt(HcSource source, bool isHc, string id, int amount, int playerCount)
	{
		string st = string.Empty;
		string selectedStageId = GameManager.Instance.SelectedStageId;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string st2 = ((!isHc) ? "SC" : "HC");
		string st3 = string.Empty;
		string st4 = string.Empty;
		int iapDollar = IAPManager.Instance.getIapDollar(id);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		switch (source)
		{
		case HcSource.E_HCS_IN_GAME:
			st = "IAP_Attempt_In_Game";
			dictionary.Add("Level_Id", selectedStageId);
			st3 = ((playerCount <= 1) ? "Single_Player" : "Multi_Player");
			st4 = "In_Game";
			if (isHc)
			{
				FlurryManager.Instance.SendEvent_IapInGameHcPurchaseAttempt(currentLevel, playerCount, id, selectedStageId);
			}
			else
			{
				FlurryManager.Instance.SendEvent_IapInGameScPurchaseAttempt(currentLevel, playerCount, id, selectedStageId);
			}
			break;
		case HcSource.E_HCS_STORE:
			st = "IAP_Attempt_In_Store";
			st4 = "In_Store";
			if (isHc)
			{
				FlurryManager.Instance.SendEvent_IapStoreHcPurchaseAttempt(currentLevel, id);
			}
			else
			{
				FlurryManager.Instance.SendEvent_IapStoreScPurchaseAttempt(currentLevel, id);
			}
			break;
		}
		Kontagent.LogEvent(id, st, st2, st3, currentLevel, amount, dictionary);
		Kontagent.LogEvent("IAP_CLICKED", "ADD_CURRENCY", st4, string.Empty, currentLevel, 0);
		Kontagent.LogEvent(id, "Economy", "IAP_CLICKED", string.Empty, currentLevel, iapDollar);
		if ((bool)PromotionIAPController.Instance && PromotionIAPController.Instance.IsPurchasing)
		{
			trackPromotionIAPPurchase(id, "IAP_Purchase_Attempt");
		}
	}

	public void trackIAPPurchase(HcSource source, bool isHc, string id, int amonut, string price)
	{
		string st = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		string lastLockedLevel = GameManager.Instance.LevelManager.GetLastLockedLevel();
		string lastLockedLevel_Dungeon = GameManager.Instance.LevelManager.GetLastLockedLevel_Dungeon("dungeon_01");
		string lastLockedLevel_Dungeon2 = GameManager.Instance.LevelManager.GetLastLockedLevel_Dungeon("dungeon_02");
		string selectedStageId = GameManager.Instance.SelectedStageId;
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		string st2 = ((!isHc) ? "SC" : "HC");
		int iapDollar = IAPManager.Instance.getIapDollar(id);
		FlurryManager.Instance.SendEvent_IAPCompleted(amonut, price, id);
		switch (source)
		{
		case HcSource.E_HCS_IN_GAME:
			st = "IAP_Purchase_In_Game";
			dictionary2.Add("Menu", "In_Game");
			dictionary.Add("Level_Id", selectedStageId);
			if (isHc)
			{
				FlurryManager.Instance.SendEvent_IapInGameHcPurchaseSuccess(currentLevel, id, selectedStageId);
			}
			else
			{
				FlurryManager.Instance.SendEvent_IapInGameScPurchaseSuccess(currentLevel, id, selectedStageId);
			}
			break;
		case HcSource.E_HCS_STORE:
			st = "IAP_Purchase_In_Store";
			dictionary2.Add("Menu", "In_Store");
			dictionary.Add("unlocked_tower_level_id", lastLockedLevel);
			dictionary.Add("unlocked_dungeon1_level_id", lastLockedLevel_Dungeon);
			dictionary.Add("unlocked_dungeon2_level_id", lastLockedLevel_Dungeon2);
			if (isHc)
			{
				FlurryManager.Instance.SendEvent_IapStoreHcPurchaseSuccess(currentLevel, id, lastLockedLevel, lastLockedLevel_Dungeon, lastLockedLevel_Dungeon2);
			}
			else
			{
				FlurryManager.Instance.SendEvent_IapStoreScPurchaseSuccess(currentLevel, id, lastLockedLevel, lastLockedLevel_Dungeon, lastLockedLevel_Dungeon2);
			}
			break;
		}
		string groupString = AppManager.Instance.getGroupString();
		groupString = ((!string.IsNullOrEmpty(groupString)) ? groupString.Substring(0, 1) : "C");
		Kontagent.LogEvent(id, st, st2, string.Empty, currentLevel, amonut, dictionary);
		Kontagent.LogEvent(id, "Economy", "IAP_SUCCESS", groupString, currentLevel, iapDollar, dictionary2);
		Kontagent.LogEvent("monetization_transaction", "Monetization", "Transaction", "Default", currentLevel, iapDollar);
		Kontagent.RevenueTracking(iapDollar);
		if ((bool)PromotionIAPController.Instance && PromotionIAPController.Instance.IsPurchasing)
		{
			trackPromotionIAPPurchase(id, "IAP_Purchase_Succeed");
		}
	}

	public void trackUpgradeItem(bool isSuccess, bool isHc, bool isDragon, int cost, string itemID, int itemLevel, ItemData.ItemType type)
	{
		string st = ((!isSuccess) ? "Upgrade_Failure" : "Upgrade_Success");
		string st2 = ((!isHc) ? "Cosume_SC" : "Cosume_HC");
		string st3 = (isDragon ? "Dragon_Equipment" : ((type != ItemData.ItemType.Element) ? "Normal_Equipment" : "Element"));
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("upgrade_level", string.Empty + itemLevel);
		Kontagent.LogEvent(itemID, st, st2, st3, currentLevel, cost, dictionary);
		Kontagent.LogEvent(itemID, "STORE_UPGRADE", string.Empty, string.Empty, currentLevel, 0);
		bool flag = false;
		string st4 = string.Empty;
		if (isHc)
		{
			switch (type)
			{
			case ItemData.ItemType.Weapon:
				FlurryManager.Instance.SendEvent_HcConsumeWeaponUpgradeAttempt(currentLevel, cost, itemID);
				flag = true;
				st4 = "HC_UPGRADE_PURCHASED";
				break;
			case ItemData.ItemType.Armor:
				FlurryManager.Instance.SendEvent_HcConsumeArmorUpgrade(currentLevel, cost, itemID);
				break;
			case ItemData.ItemType.Element:
				FlurryManager.Instance.SendEvent_HcConsumeElementUpgrade(currentLevel, cost, itemID);
				break;
			}
		}
		else
		{
			switch (type)
			{
			case ItemData.ItemType.Weapon:
				FlurryManager.Instance.SendEvent_ScConsumeWeaponUpgradeAttempt(currentLevel, cost, itemID);
				flag = true;
				st4 = "SC_UPGRADE_PURCHASED";
				break;
			case ItemData.ItemType.Armor:
				FlurryManager.Instance.SendEvent_ScConsumeArmorUpgrade(currentLevel, cost, itemID);
				break;
			case ItemData.ItemType.Element:
				FlurryManager.Instance.SendEvent_ScConsumeElementUpgrade(currentLevel, cost, itemID);
				break;
			}
		}
		if (flag)
		{
			Kontagent.LogEvent(itemLevel + string.Empty, st4, itemID, string.Empty, currentLevel, cost);
		}
	}

	public void trackGCLobby()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Multiplay_GameCenter", "Attempt", string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackMultiLobby()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Multiplay_Lobby", "Attempt", string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackConnectToPhoton(string result, string reason)
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Lobby_Join_Ratio", result, reason, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackBackLobby()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Lobby_Back", string.Empty, string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackLobbyFail(string when, string why)
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Lobby_Fail", when, why, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackLobbySuccess(bool isJoin)
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Lobby_Succeed", "Match_Succeed", (!isJoin) ? "Lobby_Create_Succeed" : "Lobby_Join_Succeed", GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackBackRoom()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Room_Back", string.Empty, string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackRoomFail(string why)
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Room_Fail", "Room_Drop", why, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackMathStart()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Lobby_Succeed", "Match_Succeed", "Match_Start", GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackInGameFail(string why, string st3)
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "In_Game_Fail", why, st3, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackInGameSuccess()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "In_Game_Succeed", "In_Game_Mission_Succeed", string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackLevelSelectBack()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Level_Select_Back", "Level_Select_Back", string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackMatchMenuBack()
	{
		Kontagent.LogEvent(FlurryManager.Instance.GetNetWork(), "Match_Menu_Back", "Match_Menu_Back", string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackPVEMatchMakingRules(string eventType)
	{
		string selectedStageId = GameManager.Instance.SelectedStageId;
		Kontagent.LogEvent(selectedStageId, "PVE_Matchmaking_Rules_Check", eventType, string.Empty, GameManager.Instance.PlayerProfile.ServerAreaId);
	}

	public void trackGamepadConnected(bool conn)
	{
		string empty = string.Empty;
		empty = ((!conn) ? "Controller_Disconnected" : "ControllerDetected");
		Kontagent.LogEvent(" ", "CONTROLLER", empty, string.Empty, null);
	}

	public void trackPromotionIAPTrigger(string eventType)
	{
		Kontagent.LogEvent(" ", "IAP_PROMOTION", "IAP_Promotion_Triggered", eventType, null);
	}

	public void trackPromotionIAPConflicted(string confliced_ID, int remainingTime)
	{
		Kontagent.LogEvent(confliced_ID, "IAP_PROMOTION", "IAP_Promotion_Conflicted", confliced_ID, remainingTime);
	}

	public void trackPromotionIAPPurchase(string pack_id, string eventType)
	{
		Kontagent.LogEvent(pack_id, "IAP_PROMOTION", "IAP_Promotion_Purchase", eventType, null);
	}

	public void trackPvPMatchMakingSucceedRule(Dictionary<string, string> param)
	{
		Kontagent.LogEvent(PvPManager.Instance.CurrentMatchConditionID, "PVP", "PVP_MATCH", "MATCH_SUCCEED_AT_RULE", null, param);
	}

	public void trackPvPMatchMakingUE(bool isFair, Dictionary<string, string> param)
	{
		if (isFair)
		{
			Kontagent.LogEvent(" ", "PVP", "PVP_USER_EXPERIENCE", "Fair", null, param);
		}
		else
		{
			Kontagent.LogEvent(" ", "PVP", "PVP_USER_EXPERIENCE", "Bad", null, param);
		}
	}
}
