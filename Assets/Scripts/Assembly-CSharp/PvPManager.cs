using System;
using System.Collections;
using UnityEngine;

public class PvPManager : MonoBehaviour, TimerCallBack, CountDownCallBack
{
	public enum PvPState
	{
		E_NO_INIT = 0,
		E_NO_GAME_CENTER = 1,
		E_GAME_CENTER_USED = 2,
		E_OK = 3,
		E_SERVER_FAILED = 4,
		E_CHECK_ENERGY = 5
	}

	public enum Result
	{
		E_LOSE = 0,
		E_DRAW = 1,
		E_WIN = 2
	}

	public enum PVP_GameMode
	{
		PVP_1VS1 = 0,
		PVP_DEATHMARCH = 1
	}

	public const int WIN_POINT = 2;

	public const int DRAW_POINT = 1;

	public const int LOSE_POINT = 0;

	private const int DAILY_END_ID = 1;

	private const int NEXT_SCORE_ID = 2;

	private const int NEXT_RANK_ID = 4;

	private const int PVP_RANK_ID = 5;

	private const int REST_STATE_ID = 6;

	private const int RESET_LOGIN_ID = 7;

	private const int MAX_RANK_TIME = 300;

	private const float TIME_OUT = 30f;

	private const int scBonus_Win = 300;

	private const int scBonus_Lose = 100;

	private const int scBonus_Draw = 70;

	private int _practicePopupTime = -1;

	private static PvPManager _instance;

	private string _userID = string.Empty;

	private int _rankRewardNumber;

	private int _currentPoint;

	private string _playerID;

	private bool _needRequestRank = true;

	private bool _isPractice;

	private bool _isPvPFighting;

	private bool _lock;

	private int _preLoseScore;

	private bool _isGoToLobby;

	private bool _isGoToPractice;

	private int _playerCount = 2;

	private PVP_GameMode _pvpGameMode;

	private int _leftTimes = -1;

	private int _nextRecoverPowerTime;

	private int _nextReceiveScoreTime;

	private string _tokenInRank = string.Empty;

	private bool _showScorePopup;

	public PvPDataList _dataList;

	private int _winTimes;

	private int _loseTimes;

	private int _drawTimes;

	private int _pvpTimesThisWeek = -1;

	public int orgnScore;

	private int _score;

	private int _rank;

	private int _allTimeScore;

	private int _allTimeRank;

	private int[] _scores;

	private int[] _lastWeekScores;

	private int[] _allTimeScores;

	private string[] _ids;

	private string[] _lastIds;

	private string[] _allTimeIds;

	private int[] _allTimeRewardDemandScore;

	private int[] _allTimeRewardDemandRank;

	private int[] _allTimeRewardCount;

	private int _allTimeRewardCurIndex = -1;

	private int[] _allTimeRewardRcvIndexes;

	private string _topRewardItem;

	private int _topRewardMax;

	private int _topRewardMin;

	private int _topRewardRate;

	private int _topRateReward;

	private int _rankLength;

	private PvPState _state;

	private string _token;

	private int _powerScore = 100;

	private bool _canGetDaillyScore = true;

	private TimerSpan _powerSpan;

	private int _otherRankScore;

	private string _otherNickname;

	private int _otherPowerScore;

	private int _otherOrgnScore;

	private int _otherWinningStreak;

	private int _selfStreakBonus;

	private int _otherStreakBonus;

	private bool _isWeekEnded;

	private int _selfScore;

	private int _currentPvPTimeIndex;

	private bool _isUsingGameCenter;

	private bool _isPlayerQuitPvP;

	private string _currentMatchConditionID;

	private bool _localCalc;

	public bool settleReady;

	public int roundWinTimes;

	public int roundLoseTimes;

	public int roundDrawTimes;

	private bool _showBindPopup;

	private bool isPopup;

	private int _addPowerCost;

	private string _promoId = "pvpenergy_discount_hc";

	private PromotionData _promoData;

	private bool _inPromo;

	public TimerController _promoTimer;

	private bool test;

	private int selffinal = -1;

	private int otherfinal = -1;

	private int settletimes = 1;

	private bool _isRankClose;

	public int scBonus;

	public int otherScBonus;

	private int scBonusPractice_Win = 15;

	private int scBonusPractice_Lose = 5;

	private int scBonusPractice_Draw = 10;

	public bool shortRound;

	public bool infiniteMode;

	public Result curRoundResult;

	private int _currentRound;

	public TimerController timerPVP;

	public int PracticePopupTime
	{
		get
		{
			_practicePopupTime++;
			if (_practicePopupTime > 5)
			{
				_practicePopupTime = 0;
			}
			return _practicePopupTime;
		}
	}

	public bool IsPvPFighting
	{
		get
		{
			return _isPvPFighting;
		}
	}

	public string UserID
	{
		get
		{
			return _userID;
		}
	}

	public bool HasEnterPvP
	{
		get
		{
			return _state == PvPState.E_OK;
		}
	}

	public int RankRewardNumber
	{
		get
		{
			return _rankRewardNumber;
		}
	}

	public int PreLoseScore
	{
		get
		{
			return _preLoseScore;
		}
		set
		{
			_preLoseScore = value;
		}
	}

	public bool IsPractice
	{
		get
		{
			return _isPractice;
		}
		set
		{
			_isPractice = value;
		}
	}

	public PVP_GameMode PvPGameMode
	{
		get
		{
			return _pvpGameMode;
		}
		set
		{
			_pvpGameMode = value;
		}
	}

	public string TokenInRank
	{
		get
		{
			return _tokenInRank;
		}
	}

	public bool ShouldShowScorePopup
	{
		get
		{
			return _showScorePopup;
		}
		set
		{
			_showScorePopup = value;
		}
	}

	public int PlayerCount
	{
		get
		{
			return _playerCount;
		}
		set
		{
			_playerCount = value;
		}
	}

	public int LeftTimes
	{
		get
		{
			return _leftTimes;
		}
	}

	public int MaxTimes
	{
		get
		{
			return _dataList._maxPower;
		}
	}

	public static PvPManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public int PvPTimes
	{
		get
		{
			return _drawTimes + _winTimes + _loseTimes;
		}
	}

	public int PvPTimesThisWeek
	{
		get
		{
			if (_pvpTimesThisWeek == -1)
			{
				return GameManager.Instance.PlayerProfile.PvPTimeThisRank;
			}
			return _pvpTimesThisWeek;
		}
		set
		{
			_pvpTimesThisWeek = value;
		}
	}

	public int AllTimeScore
	{
		get
		{
			return _allTimeScore;
		}
		set
		{
			_allTimeScore = value;
		}
	}

	public int AllTimeRank
	{
		get
		{
			return _allTimeRank;
		}
		set
		{
			_allTimeRank = value;
		}
	}

	public int Score
	{
		get
		{
			return _score;
		}
		set
		{
			_score = value;
		}
	}

	public int[] Scores
	{
		get
		{
			return _scores;
		}
	}

	public int[] LastWeekScores
	{
		get
		{
			return _lastWeekScores;
		}
	}

	public int[] AllTimeScores
	{
		get
		{
			return _allTimeScores;
		}
	}

	public int[] AllTimeRewardDemandScore
	{
		get
		{
			return _allTimeRewardDemandScore;
		}
	}

	public int[] AllTimeRewardDemandRank
	{
		get
		{
			return _allTimeRewardDemandRank;
		}
	}

	public int[] AllTimeRewardCount
	{
		get
		{
			return _allTimeRewardCount;
		}
	}

	public int AllTimeRewardCurIndex
	{
		get
		{
			return _allTimeRewardCurIndex;
		}
	}

	public int[] AllTimeRewardRcvIndexes
	{
		get
		{
			return _allTimeRewardRcvIndexes;
		}
	}

	public string TopRewardItem
	{
		get
		{
			return _topRewardItem;
		}
	}

	public int RankLength
	{
		get
		{
			return _rankLength;
		}
	}

	public int OtherRankScore
	{
		get
		{
			return _otherRankScore;
		}
		set
		{
			_otherRankScore = value;
		}
	}

	public string OtherNickname
	{
		get
		{
			return _otherNickname;
		}
		set
		{
			_otherNickname = value;
		}
	}

	public int OtherPowerScore
	{
		get
		{
			return _otherPowerScore;
		}
		set
		{
			_otherPowerScore = value;
		}
	}

	public int OtherOrgnScore
	{
		get
		{
			return _otherOrgnScore;
		}
		set
		{
			_otherOrgnScore = value;
		}
	}

	public int OtherWinningStreak
	{
		get
		{
			return _otherWinningStreak;
		}
		set
		{
			_otherWinningStreak = value;
		}
	}

	public int SelfStreakBonus
	{
		get
		{
			return _selfStreakBonus;
		}
		set
		{
			_selfStreakBonus = value;
		}
	}

	public int OtherStreakBonus
	{
		get
		{
			return _otherStreakBonus;
		}
		set
		{
			_otherStreakBonus = value;
		}
	}

	public bool IsWeekEnded
	{
		get
		{
			return _isWeekEnded;
		}
	}

	public int Rank
	{
		get
		{
			return _rank;
		}
	}

	public int WinTimes
	{
		get
		{
			return _winTimes;
		}
	}

	public int PowerScore
	{
		get
		{
			return _powerScore;
		}
	}

	public int RankScore
	{
		get
		{
			return _selfScore;
		}
	}

	public int DailyRewardTimes
	{
		get
		{
			return _dataList._dailyTimes;
		}
	}

	public int DailyReward
	{
		get
		{
			return _dataList._dailyReward;
		}
	}

	public int NextPvPTimeLevel
	{
		get
		{
			if (_currentPvPTimeIndex >= _dataList._pvpTimes.Length - 1)
			{
				return -1;
			}
			return _dataList._pvpTimes[_currentPvPTimeIndex + 1];
		}
	}

	public int CurrentPvPTimesReward
	{
		get
		{
			if (_currentPvPTimeIndex < 0)
			{
				return 0;
			}
			return _dataList._pvpTimeRewards[_currentPvPTimeIndex];
		}
	}

	public int NextPvPTimesReward
	{
		get
		{
			if (_currentPvPTimeIndex >= _dataList._pvpTimes.Length - 1)
			{
				return -1;
			}
			return _dataList._pvpTimeRewards[_currentPvPTimeIndex + 1];
		}
	}

	public bool IsUsingGameCenter
	{
		get
		{
			return _isUsingGameCenter;
		}
		set
		{
			_isUsingGameCenter = value;
		}
	}

	public bool IsPlayerQuitPvP
	{
		get
		{
			return _isPlayerQuitPvP;
		}
		set
		{
			_isPlayerQuitPvP = value;
		}
	}

	public string CurrentMatchConditionID
	{
		get
		{
			return _currentMatchConditionID;
		}
	}

	public bool LocalCalc
	{
		get
		{
			return _localCalc;
		}
	}

	public Result matchResult
	{
		get
		{
			if (roundWinTimes > roundLoseTimes)
			{
				return Result.E_WIN;
			}
			if (roundWinTimes < roundLoseTimes)
			{
				return Result.E_LOSE;
			}
			return Result.E_DRAW;
		}
	}

	public string MatchReultString
	{
		get
		{
			if (roundWinTimes > roundLoseTimes)
			{
				return "win";
			}
			if (roundWinTimes < roundLoseTimes)
			{
				return "lose";
			}
			return "draw";
		}
	}

	public bool showBindPopup
	{
		get
		{
			return _showBindPopup;
		}
		set
		{
			_showBindPopup = value;
		}
	}

	public PromotionData PromoData
	{
		get
		{
			return _promoData;
		}
	}

	public bool InPromo
	{
		get
		{
			return _inPromo;
		}
	}

	public bool IsRankClose
	{
		get
		{
			return _isRankClose;
		}
	}

	public int CurRound
	{
		get
		{
			return _currentRound;
		}
		set
		{
			_currentRound = value;
			setRoundText();
		}
	}

	public void setScore(int score)
	{
		_score = score;
	}

	public void setPowerScore(int powerScore)
	{
		_powerScore = powerScore;
	}

	public void addPowerScore(int score)
	{
		_powerScore += _score;
	}

	private void Awake()
	{
		_instance = this;
	}

	private void OnDestroy()
	{
		_instance = null;
		HttpManager instance = HttpManager.Instance;
		instance.onError = (Action<string, HttpManager.HttpError>)Delegate.Remove(instance.onError, new Action<string, HttpManager.HttpError>(onError));
		if (TimerManager.Instance != null)
		{
			TimerManager.Instance.removeAllOfOne(this);
		}
	}

	private void Start()
	{
		_promoData = PromotionManager.Instance.getPromotionData(_promoId);
		_inPromo = _promoData.isInTime();
		_promoTimer = base.gameObject.AddComponent<TimerController>();
		int leftTime = _promoData.getLeftTime();
		if (leftTime != 0)
		{
			_promoTimer.Format = TimerController.TimeFormat.hour_min_second;
			_promoTimer.ConnectCallbackScript(this);
			_promoTimer._useRealTime = true;
			_promoTimer.startTimer(Mathf.Abs(leftTime));
		}
		HttpManager instance = HttpManager.Instance;
		instance.onError = (Action<string, HttpManager.HttpError>)Delegate.Combine(instance.onError, new Action<string, HttpManager.HttpError>(onError));
	}

	public void unInit()
	{
		_state = PvPState.E_NO_INIT;
		OptionsController.Instance._unbindBtn.controlIsEnabled = false;
		OptionsController.Instance._uidText.Hide(true);
		OptionsController.Instance._uid.Text = string.Empty;
		HttpManager.Instance.GCID = string.Empty;
	}

	private void init(bool showPopup)
	{
		if (showPopup)
		{
			PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_PLAYER_INFO"));
		}
		_state = PvPState.E_NO_INIT;
		HttpManager.Instance.requestIsBindID(!showPopup);
	}

	private void Update()
	{
		if (_state == PvPState.E_OK)
		{
			if (_isGoToLobby)
			{
				_isGoToLobby = false;
				PopupManager.Instance.Close();
				HomeUIController.Instance.gotoPvPLobby();
				HttpManager.Instance.requestRecevieScore();
			}
			else if (_isGoToPractice)
			{
				_isGoToPractice = false;
				PopupManager.Instance.Close();
				HomeUIController.Instance.GotoPVPLobbyPractice(isPopup);
			}
		}
	}

	private IEnumerator StartFightTest()
	{
		int times = 10000;
		float interval = 5f;
		test = true;
		int i = 0;
		_otherRankScore = 700;
		_score = 800;
		while (i < times)
		{
			yield return StartCoroutine(TestFight(i % 2 == 0));
			i++;
			yield return new EW2U4WaitForSeconds(interval); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		test = false;
	}

	private IEnumerator TestFight(int result)
	{
		HttpManager.Instance.requestToken(false, _score, false);
		yield return new EW2U4WaitForSeconds(30f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		MonoBehaviour.print(OtherRankScore);
		orgnScore = _score;
		_otherOrgnScore = OtherRankScore;
		HttpManager.Instance.requestSettleRemote(result, OtherRankScore, _token, 0, 0);
	}

	private IEnumerator TestFight(bool selfwin)
	{
		string p1_gcid = "380488";
		string p2_gcid = "900693";
		float interval1 = 5f;
		float interval2 = 5f;
		HttpManager.Instance.requestToken1(false, _score, false, p1_gcid, _otherRankScore);
		HttpManager.Instance.requestToken1(false, _score, false, p2_gcid, _score);
		yield return new EW2U4WaitForSeconds(interval1); // CD-041: Unity 4.2.1 WaitForSeconds frame
		int selfscore = _score;
		int otherscore = _otherRankScore;
		HttpManager.Instance.requestSettleRemote1((!selfwin) ? 2 : 0, selfscore, _token, 0, 0, p2_gcid);
		yield return new EW2U4WaitForSeconds(interval2); // CD-041: Unity 4.2.1 WaitForSeconds frame
		HttpManager.Instance.requestSettleRemote1(selfwin ? 2 : 0, otherscore, _token, 0, 0, p1_gcid);
	}

	public void requestRank()
	{
		if (_needRequestRank)
		{
			HttpManager.Instance.requestRank();
			if (PvPUIController.Instance != null)
			{
				PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_RANK"));
			}
			_needRequestRank = false;
			TimerManager.Instance.register(300f, this, 4, false);
		}
		else
		{
			_isWeekEnded = _ids == null;
			PvPUIController.Instance.onReceiveRank(false);
		}
	}

	public void startBattle()
	{
		if (_isPvPFighting)
		{
			return;
		}
		_isPvPFighting = true;
		if (!IsPractice)
		{
			if (_localCalc)
			{
				int selfChangeScore = 0;
				int otherChangeScore = 0;
				_otherWinningStreak++;
				computeScore(Result.E_LOSE, _score, _otherRankScore, ref selfChangeScore, ref otherChangeScore, ref _selfStreakBonus, ref _otherStreakBonus);
				_otherWinningStreak--;
				_preLoseScore = selfChangeScore;
				_tokenInRank = string.Empty;
				_token = string.Empty;
				HttpManager.Instance.requestToken(false, selfChangeScore, false);
			}
			else
			{
				_tokenInRank = string.Empty;
				_token = string.Empty;
				HttpManager.Instance.requestToken(false, _score, false);
			}
		}
		else if (_localCalc)
		{
			int score = 0;
			HttpManager.Instance.requestToken(false, score, true);
		}
		else
		{
			HttpManager.Instance.requestToken(false, _score, true);
		}
		PluginManager.Instance.trackStartPvP();
	}

	public void showPopup()
	{
		PopupManager.Instance.Close();
		if (!(PvPUIController.Instance == null) && showBindPopup && GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			string key = null;
			if (_state == PvPState.E_NO_GAME_CENTER)
			{
				key = "IDS_PLAYER_NAME_GC_LOGIN_ANDROID";
			}
			else if (_state == PvPState.E_GAME_CENTER_USED)
			{
				key = "IDS_PLAYER_NAME_GC_USED_ANDROID";
			}
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "onClosePopup";
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString(key), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			showBindPopup = false;
		}
	}

	private void onClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public PvPRewardData getPvPRewardData(int index)
	{
		return _dataList._rewardData[index];
	}

	public void onTimeUp(int id, float passTime)
	{
		switch (id)
		{
		case 2:
			_canGetDaillyScore = true;
			break;
		case 1:
			onDailyEnd();
			GameManager.Instance.PlayerProfile.TodayEndTime += 86400;
			GameManager.Instance.Save();
			TimerManager.Instance.register(86400f, this, 1, false);
			break;
		case 4:
			_needRequestRank = true;
			break;
		case 5:
			_isRankClose = !_isRankClose;
			_needRequestRank = true;
			_state = PvPState.E_NO_INIT;
			if (MainMenuController.Instance == null)
			{
				requestRankTime(false);
			}
			break;
		case 6:
			_state = PvPState.E_NO_INIT;
			break;
		case 7:
			Debug.Log("resetttttt");
			_state = PvPState.E_NO_INIT;
			break;
		}
	}

	private void onDailyEnd()
	{
		GameManager.Instance.PlayerProfile.DailyPvPTime = 0;
		GameManager.Instance.PlayerProfile.HasGetPvPTimeReward = false;
		GameManager.Instance.PlayerProfile.AddPowerTimes = 0;
		GameManager.Instance.PlayerProfile.HasGetPvPDailyReward = false;
	}

	public void recoverPower(int passTime)
	{
		if (passTime > 0)
		{
			_leftTimes += passTime / _dataList._powerRecoverTime;
			passTime %= _dataList._maxPower;
		}
		_leftTimes++;
		if (_leftTimes >= _dataList._maxPower)
		{
			_leftTimes = _dataList._maxPower;
			PvPUIController.Instance._timer.hide(true);
		}
		else
		{
			PvPUIController.Instance._timer.startTimer(_dataList._powerRecoverTime - passTime);
		}
	}

	public string getLevelId()
	{
		PvPData pvPData = _dataList._levels[UnityEngine.Random.Range(0, _dataList._levels.Length)];
		return pvPData._levelID;
	}

	public int GetLevelsCount()
	{
		return _dataList._levels.Length;
	}

	public int GetIndexOfSelectedLevel(string id)
	{
		int num = 0;
		PvPData[] levels = _dataList._levels;
		foreach (PvPData pvPData in levels)
		{
			if (id == pvPData._levelID)
			{
				return num;
			}
			num++;
		}
		Logger.logError(LOG_TYPE.Normal, "GetIndexOfSelectedLevel(): DID NOT FIND DATA for " + id);
		return -1;
	}

	public PvPData getPvPData(string id)
	{
		PvPData[] levels = _dataList._levels;
		foreach (PvPData pvPData in levels)
		{
			if (id == pvPData._levelID)
			{
				return pvPData;
			}
		}
		Logger.logError(LOG_TYPE.Normal, "getPvPData():DID NOT FIND DATA for " + id);
		return null;
	}

	public bool UsePowerScoreForPvP()
	{
		return PvPTimes <= 5 || CheatManager._isPvPUsePowerToSearch || IsPractice;
	}

	public string GetMatchCondition(int currMatchStep)
	{
		string format = "C5 <> \"{0}\" AND C6 = \"{1}\" AND {2}";
		if (IsPractice)
		{
			_currentMatchConditionID = _dataList._matchConditionPractice[currMatchStep]._id;
			string condition = _dataList._matchConditionPractice[currMatchStep]._condition;
			condition = condition.ToUpper();
			condition = condition.Replace("POWERVALUE", PowerScore.ToString());
			condition = condition.Replace("POWER", "C0");
			return string.Format(format, HttpManager.Instance.GCID, "Practice", condition);
		}
		_currentMatchConditionID = _dataList._matchConditionTournament[currMatchStep]._id;
		string condition2 = _dataList._matchConditionTournament[currMatchStep]._condition;
		condition2 = condition2.ToUpper();
		condition2 = condition2.Replace("SCOREVALUE", Score.ToString());
		condition2 = condition2.Replace("POWERVALUE", PowerScore.ToString());
		condition2 = condition2.Replace("SCORE", "C0");
		condition2 = condition2.Replace("POWER", "C1");
		return string.Format(format, HttpManager.Instance.GCID, "Tournament", condition2);
	}

	public int getNextRoundTime()
	{
		return GameManager.Instance.LateGameConst.PVPMessageShowTime;
	}

	public void checkPowerScore()
	{
		int armourScore = 0;
		int weaponScore = 0;
		GameManager.Instance.PlayerProfile.getEquippedItemScore(out weaponScore, out armourScore);
		_powerScore = (int)((float)armourScore / 5f + (float)weaponScore + (float)(GameManager.Instance.PlayerProfile.CurrentLevel * 5) + (float)GameManager.Instance.PlayerProfile.getAllSkillLevel() / 400f * (float)weaponScore);
	}

	public void enterPvPLobby()
	{
		if (PlayerPrefs.HasKey("isPvPServerOnLine") && PlayerPrefs.GetInt("isPvPServerOnLine") != 1)
		{
			PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_SERVER_DOWN"));
			return;
		}
		NetworkManager.Instance.IsPVPEnabled = true;
		showBindPopup = true;
		if (string.IsNullOrEmpty(GameManager.Instance.PlayerProfile.OpenUDID))
		{
			GameManager.Instance.PlayerProfile.OpenUDID = GetUserInfo.GetOpenUDID();
			GameManager.Instance.Save();
		}
		checkPowerScore();
		PvPUIController.Instance.preShow();
		if (_state == PvPState.E_OK)
		{
			if (_canGetDaillyScore)
			{
				HttpManager.Instance.requestRecevieScore();
			}
			if (PvPUIController.Instance._needToCheckEnergy)
			{
				_isGoToLobby = true;
				_state = PvPState.E_CHECK_ENERGY;
				PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_PLAYER_INFO"));
				HttpManager.Instance.requestEnergyInfo();
			}
			else
			{
				HomeUIController.Instance.gotoPvPLobby();
			}
		}
		else
		{
			_isGoToLobby = true;
			init(true);
		}
	}

	public void EnterPracticeLobby(bool isPopup)
	{
		if (PlayerPrefs.HasKey("isPvPServerOnLine") && PlayerPrefs.GetInt("isPvPServerOnLine") != 1)
		{
			PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_SERVER_DOWN"));
			return;
		}
		NetworkManager.Instance.IsPVPEnabled = true;
		showBindPopup = true;
		this.isPopup = isPopup;
		if (string.IsNullOrEmpty(GameManager.Instance.PlayerProfile.OpenUDID))
		{
			GameManager.Instance.PlayerProfile.OpenUDID = GetUserInfo.GetOpenUDID();
			GameManager.Instance.Save();
		}
		if (_state == PvPState.E_OK)
		{
			if (PvPUIController.Instance._needToCheckEnergy)
			{
				_isGoToPractice = true;
				_state = PvPState.E_CHECK_ENERGY;
				PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_PLAYER_INFO"));
				HttpManager.Instance.requestEnergyInfo();
			}
			else
			{
				HomeUIController.Instance.GotoPVPLobbyPractice(isPopup);
			}
		}
		else
		{
			_isGoToPractice = true;
			init(true);
		}
	}

	private void requestBind()
	{
		string gCID = HttpManager.Instance.GCID;
		if (string.IsNullOrEmpty(gCID))
		{
			_state = PvPState.E_NO_GAME_CENTER;
			showBindPopup = true;
			showPopup();
		}
		else
		{
			PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_PLAYER_INFO"));
			HttpManager.Instance.requestBindID();
		}
	}

	public void onRevIsBind(HttpMeta hm)
	{
		if (!GameManager.Instance.PlayerProfile.IsValid)
		{
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "closePopup";
			if (!hm.InBg)
			{
				PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			}
			return;
		}
		if (hm.hasKey("rc"))
		{
			string text = hm.getString("rc");
			if (text == "-1")
			{
				GameManager.Instance.PlayerProfile.IsValid = false;
				ButtonConfig buttonConfig2 = new ButtonConfig();
				buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
				buttonConfig2.script = this;
				buttonConfig2._method = "closePopup";
				if (!hm.InBg)
				{
					PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_DATA_INVALID_POPUP"), string.Empty, string.Empty, null, null, buttonConfig2, null, null);
				}
				return;
			}
		}
		if (hm.hasKey("bind"))
		{
			if (!(PvPUIController.Instance == null) && showBindPopup && GameManager.Instance.CurrentState == GameManager.State.HOME)
			{
				ButtonConfig buttonConfig3 = new ButtonConfig();
				buttonConfig3.script = this;
				buttonConfig3._method = "requestBind";
				buttonConfig3._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
				ButtonConfig buttonConfig4 = new ButtonConfig();
				buttonConfig4.script = this;
				buttonConfig4._method = "closePopup";
				buttonConfig4._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
				PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_PLAYER_NAME_GC_CONFIRM_ANDROID"), string.Empty, string.Empty, null, buttonConfig3, null, buttonConfig4, null);
				showBindPopup = false;
				if (_pvpTimesThisWeek != -1)
				{
					_pvpTimesThisWeek = 0;
				}
				GameManager.Instance.PlayerProfile.PvPTimeThisRank = 0;
				GameManager.Instance.PlayerProfile.PvPWinningStreak = 0;
				GameManager.Instance.PlayerProfile.DailyPvPTime = 0;
				GameManager.Instance.PlayerProfile.PvPBattleFinishedSinceV420 = 0;
				GameManager.Instance.Save();
			}
		}
		else
		{
			onRevBindMac(hm);
		}
	}

	private void onError(string method, HttpManager.HttpError error)
	{
		if (method == "get_info" || method == "bind_mac")
		{
			if (_isGoToLobby)
			{
				_state = PvPState.E_NO_INIT;
				_isGoToLobby = false;
			}
			if (_isGoToPractice)
			{
				_state = PvPState.E_NO_INIT;
				_isGoToPractice = false;
			}
		}
	}

	private void closePopup()
	{
		PopupManager.Instance.Close();
	}

	public EquipAttList GetAttList(ItemData data)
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

	public void onRevBindMac(HttpMeta hm)
	{
		if (hm.hasKey("bind"))
		{
			_state = PvPState.E_GAME_CENTER_USED;
			showBindPopup = true;
			showPopup();
			HttpManager.Instance.GCID = string.Empty;
			return;
		}
		_winTimes = hm.getInt("win");
		_loseTimes = hm.getInt("lose");
		_drawTimes = hm.getInt("draw");
		_score = hm.getInt("scores");
		_rank = hm.getInt("rank");
		_leftTimes = hm.getInt("power");
		_userID = hm.getString("uid");
		if (hm.hasKey("thisweek_pvptime"))
		{
			_pvpTimesThisWeek = hm.getInt("thisweek_pvptime");
		}
		HttpManager.Instance.GCID = hm.getString("gc_id");
		initPvPTimesIndex();
		Hashtable hashTable = hm.getHashTable("award");
		int num = hm.getInt("today_remain_time");
		int num2 = hm.getInt("daily_time");
		if (num2 > GameManager.Instance.PlayerProfile.TodayEndTime)
		{
			GameManager.Instance.PlayerProfile.TodayEndTime = num2;
			onDailyEnd();
		}
		TimerManager.Instance.register(num, this, 1, false);
		if (hashTable.ContainsKey("hc_num"))
		{
			int num3 = hm.getInt("hc_num", hashTable);
			if (num3 > 0)
			{
				int num4 = hm.getInt("sc_num", hashTable);
				int num5 = 0;
				if (hashTable.ContainsKey("free_times"))
				{
					num5 = hm.getInt("free_times", hashTable);
				}
				GWalletHelper.AddCurrency(num3, "CREDIT_IN_GAME_AWARD", "PVP Reward");
				GameManager.Instance.PlayerProfile.AddSoftCurrency(num4);
				GameManager.Instance.PlayerProfile.FreeMboxTime += num5;
				PvPRewardPanelControl.Instance.setHC(num3);
				PvPRewardPanelControl.Instance.setSC(num4);
				PvPRewardPanelControl.Instance.setRank(_rank);
				PvPRewardPanelControl.Instance.setFreeTime(num5);
				if (hashTable.ContainsKey("equipment_id"))
				{
					string text = hm.getString("equipment_id", hashTable);
					if (!string.IsNullOrEmpty(text))
					{
						ItemData itemData = GameManager.Instance.ItemDatabase[text];
						ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
						EquipAttList attList = GetAttList(itemData);
						GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, attList, 1);
						PluginManager.Instance.trackPvPRewardReceived("weekly_" + text, num3);
					}
					PvPRewardPanelControl.Instance.setIcon(text);
				}
				else
				{
					PluginManager.Instance.trackPvPRewardReceived("weekly_", num3);
					PvPRewardPanelControl.Instance.setIcon(string.Empty);
				}
				PvPUIController.Instance._isShowReward = true;
				GameManager.Instance.Save();
				HttpManager.Instance.requestGetReward();
			}
		}
		int second = hm.getInt("pvp_remain_time");
		PvPRankController.Instance._timer.startTimer(second);
		_nextRecoverPowerTime = hm.getInt("remain_recover_time");
		_canGetDaillyScore = _nextReceiveScoreTime <= 0;
		showBindPopup = false;
		if (!hm.isError())
		{
			_state = PvPState.E_OK;
			StoreUIController.Instance.SetupList();
			PvPUIController.Instance._needToCheckEnergy = false;
			if (hm.hasKey("remain_receive_time"))
			{
				_nextReceiveScoreTime = hm.getInt("remain_receive_time");
				TimerManager.Instance.removeEventReal(this, 2);
				TimerManager.Instance.register(_nextReceiveScoreTime, this, 2, false);
			}
			if (_leftTimes < _dataList._maxPower)
			{
				PvPUIController.Instance._timer.hide(false);
				PvPUIController.Instance._timer.startTimer(_nextRecoverPowerTime);
			}
			else
			{
				PvPUIController.Instance._timer.hide(true);
			}
			if (PvPUIController.Instance != null)
			{
				PvPUIController.Instance.setEnergyPrograss();
			}
			if (hm.isError())
			{
				_state = PvPState.E_SERVER_FAILED;
			}
		}
	}

	private void initPvPTimesIndex()
	{
		int pvPTimes = PvPTimes;
		for (int i = 0; i < _dataList._pvpTimes.Length; i++)
		{
			if (pvPTimes < _dataList._pvpTimes[i])
			{
				_currentPvPTimeIndex = i - 1;
				return;
			}
		}
		_currentPvPTimeIndex = _dataList._pvpTimes.Length - 1;
	}

	public void onRevToken(HttpMeta hm)
	{
		if (!hm.hasKey("hash_key"))
		{
			return;
		}
		_token = hm.getString("hash_key");
		if (hm.getString("power") == "1")
		{
			if (hm.isError())
			{
				PopupManager.Instance.Close();
			}
			else
			{
				HttpManager.Instance.requestAddPower(_token);
			}
		}
		else
		{
			_leftTimes = hm.getInt("energy");
			_tokenInRank = hm.getString("t");
			_preLoseScore = hm.getInt("prelosescore");
			MonoBehaviour.print("prelose: " + _preLoseScore);
		}
	}

	public void onRevRequestAddPower(HttpMeta hm)
	{
		PopupManager.Instance.Close();
		if (hm.getString("rc") == "1")
		{
			GWalletHelper.SubtractCurrency(_addPowerCost, "DEBIT_IN_APP_PURCHASE", "Power Recover Cost");
			_leftTimes = _dataList._maxPower;
			PvPUIController.Instance._timer.stop();
			PvPUIController.Instance._timer.hide(true);
			PvPUIController.Instance.setEnergyPrograss();
			PluginManager.Instance.trackPvPBuyEnergy(GameManager.Instance.PlayerProfile.AddPowerTimes);
			GameManager.Instance.PlayerProfile.AddPowerTimes++;
			GameManager.Instance.Save();
		}
	}

	public void onRecGetEnergyInfo(HttpMeta hm)
	{
		PopupManager.Instance.Close();
		if (hm.getString("rc") == "1")
		{
			_leftTimes = hm.getInt("power");
			_nextRecoverPowerTime = hm.getInt("remain_receive_time");
			int second = hm.getInt("pvp_remain_time");
			PvPRankController.Instance._timer.startTimer(second);
			if (_leftTimes < _dataList._maxPower)
			{
				PvPUIController.Instance._timer.hide(false);
				PvPUIController.Instance._timer.startTimer(_nextRecoverPowerTime);
			}
			else
			{
				PvPUIController.Instance._timer.hide(true);
			}
			if (!hm.isError())
			{
				PvPUIController.Instance._needToCheckEnergy = false;
				_state = PvPState.E_OK;
			}
		}
		else
		{
			_state = PvPState.E_SERVER_FAILED;
		}
	}

	public void onRevGetPvPTimesReward(HttpMeta hm)
	{
		PopupManager.Instance.Close();
		if (hm.getString("rc") == "1")
		{
			_winTimes = hm.getInt("win");
			_drawTimes = hm.getInt("draw");
			_loseTimes = hm.getInt("lose");
			PvPRewardListController.Instance.onGetPvPTimeReward(true);
		}
		else
		{
			PvPRewardListController.Instance.onGetPvPTimeReward(false);
		}
	}

	public int getAddPowerCost()
	{
		_addPowerCost = _dataList._powerRecoverCost;
		if (_inPromo)
		{
			float ratio = _promoData._ratio;
			float num = (float)_addPowerCost * ratio;
			_addPowerCost = (int)num;
		}
		return _addPowerCost;
	}

	public void addPower()
	{
		if (_leftTimes < Instance.MaxTimes)
		{
			getAddPowerCost();
			if (GameManager.Instance.PlayerProfile.CurrentHardCurrency < _addPowerCost)
			{
				PopupManager.Instance.ShowHcNotEnough();
				return;
			}
			PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_CONNECTING"));
			HttpManager.Instance.requestToken(true, 0, false);
		}
	}

	public void onRevSettle(HttpMeta hm)
	{
		if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			if (hm.hasKey("rc") && hm.getString("rc") == "ok")
			{
				scBonus = hm.getInt("selfscbonus");
				GameManager.Instance.PlayerProfile.AddSoftCurrency(scBonus);
				GameManager.Instance.Save();
			}
			else if (test)
			{
				if (hm.hasKey("rc"))
				{
					Debug.LogError("settle rc is not ok: " + hm.getString("rc"));
				}
				else
				{
					Debug.LogError("settle rc is null");
				}
			}
			if (!test)
			{
				return;
			}
		}
		if (_localCalc)
		{
			if (hm.hasKey("rc") && hm.getString("rc") == "2")
			{
				_leftTimes = hm.getInt("power");
				_score = hm.getInt("scores");
				if (PvPUIController.Instance != null)
				{
					PvPUIController.Instance.setEnergyPrograss();
				}
			}
		}
		else if (hm.hasKey("rc") && hm.getString("rc") == "ok")
		{
			_leftTimes = hm.getInt("power");
			_score = hm.getInt("selffinalscore");
			_selfScore = _score;
			_otherRankScore = hm.getInt("otherfinalscore");
			settletimes++;
			if (selffinal != -1 && test && settletimes % 2 != 0 && (selffinal != _otherRankScore || otherfinal != _selfScore))
			{
				Debug.LogError("total times: " + settletimes + " " + selffinal + ((selffinal == _otherRankScore) ? " == " : " != ") + _otherRankScore + " " + otherfinal + ((otherfinal == _selfScore) ? " == " : " != ") + _selfScore);
			}
			selffinal = _score;
			otherfinal = _otherRankScore;
			scBonus = hm.getInt("selfscbonus");
			otherScBonus = hm.getInt("otherscbonus");
			_selfStreakBonus = hm.getInt("selfstreakbonus");
			_otherStreakBonus = hm.getInt("otherstreakbonus");
			if (hm.isError())
			{
				return;
			}
			GameManager.Instance.PlayerProfile.AddSoftCurrency(scBonus);
			GameManager.Instance.Save();
			if (PvPUIController.Instance != null)
			{
				PvPUIController.Instance.setEnergyPrograss();
			}
			settleReady = true;
			Logger.log(LOG_TYPE.PvPBattle, "my streak: " + GameManager.Instance.PlayerProfile.PvPWinningStreak);
			Logger.log(LOG_TYPE.PvPBattle, "my score: " + _score + " - " + _selfStreakBonus + " - " + orgnScore + " = " + (_score - orgnScore - _selfStreakBonus));
			Logger.log(LOG_TYPE.PvPBattle, "other streak: " + _otherWinningStreak);
			Logger.log(LOG_TYPE.PvPBattle, "other score: " + _otherRankScore + " - " + _otherStreakBonus + " - " + _otherOrgnScore + " = " + (_otherRankScore - _otherOrgnScore - _otherStreakBonus));
		}
		_needRequestRank = true;
	}

	public void onRevUnbind(HttpMeta hm)
	{
		PopupManager.Instance.Close();
		string text = hm.getString("rc");
		if (text == "1")
		{
			if ((bool)HomeUIController.Instance)
			{
				HomeUIController.Instance.isShowingMessageClose = true;
			}
			Instance.unInit();
			PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_GC_UNBIND_SUCCESS"));
		}
		else
		{
			PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_PVP_UNLOCK_GC_DIFF_ID"));
		}
	}

	public void onReciveScore(HttpMeta hm)
	{
		_canGetDaillyScore = false;
		string text = hm.getString("rc");
		if (hm.isError())
		{
			return;
		}
		if (text == "1")
		{
			_score += 50;
			_needRequestRank = true;
			if (PvPUIController.Instance != null && PvPUIController.Instance.IsShowing)
			{
				PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_DAILY_REWARD_POPUP"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "closePopup");
				PvPUIController.Instance._scoreNum.Text = _score + string.Empty;
			}
			else
			{
				_showScorePopup = true;
			}
		}
		else if (text != "3")
		{
			_nextReceiveScoreTime = hm.getInt("remain_receive_time");
			TimerManager.Instance.register(_nextReceiveScoreTime, this, 2, false);
		}
	}

	public void requestRankTime(bool inBg)
	{
		if (_isRankClose)
		{
			TimerManager.Instance.registerReal(1800f, this, 6, false);
		}
		else
		{
			_state = PvPState.E_NO_INIT;
		}
		HttpManager.Instance.requestRankTime(inBg);
	}

	public void onRevRankTime(HttpMeta hm)
	{
		int num = hm.getInt("pvp_remain_time");
		if (num == 0)
		{
			_isRankClose = true;
			if (_pvpTimesThisWeek != -1)
			{
				_pvpTimesThisWeek = 0;
			}
			GameManager.Instance.PlayerProfile.PvPTimeThisRank = 0;
			GameManager.Instance.PlayerProfile.PvPWinningStreak = 0;
			GameManager.Instance.Save();
			num = hm.getInt("next_cycle_remain_time");
			int num2 = hm.getInt("pvp_past_time");
			if (num2 <= 0)
			{
				num2 = 0;
			}
			num2 = 1200 - num2;
			TimerManager.Instance.registerReal(num2, this, 7, false);
		}
		else
		{
			_isRankClose = false;
		}
		if (num != 0)
		{
			TimerManager.Instance.registerReal(num, this, 5, false);
		}
		if (MainMenuController.Instance != null)
		{
			MainMenuController.Instance._pvpTimer.startTimer(num);
			MainMenuController.Instance.setTimerText();
		}
	}

	public void onRevRank(HttpMeta hm)
	{
		_allTimeRewardCurIndex = hm.getInt("current_index");
		Logger.log(LOG_TYPE.PvPLobby, "_allTimeRewardCurIndex " + _allTimeRewardCurIndex);
		ArrayList arrayList = null;
		ArrayList arrayList2 = null;
		ArrayList arrayList3 = null;
		arrayList = hm.getArray("alltime_rank");
		arrayList2 = hm.getArray("alltime_reward");
		arrayList3 = hm.getArray("reward_indexes");
		if (arrayList != null && arrayList2 != null && arrayList3 != null)
		{
			try
			{
				OnRcvRankAllTimeRewardData(arrayList, arrayList2, arrayList3);
			}
			catch (Exception message)
			{
				Debug.Log(message);
				_state = PvPState.E_SERVER_FAILED;
				HttpManager.Instance.reportError(HttpManager.HttpError.server_error);
				return;
			}
		}
		else
		{
			Logger.log(LOG_TYPE.PvPLobby, "all time data null");
		}
		Hashtable hashTable = hm.getHashTable("own");
		_allTimeScore = hm.getInt("alltime_scores", hashTable);
		_allTimeRank = hm.getInt("alltime_rank", hashTable);
		if (hm.isError())
		{
			return;
		}
		if (!hm.hasKey("rank"))
		{
			Logger.log(LOG_TYPE.PvPLobby, "no rank");
			_isWeekEnded = true;
			_isRankClose = true;
			PvPUIController.Instance.onReceiveRank(false);
			return;
		}
		_isWeekEnded = false;
		_isRankClose = false;
		Logger.log(LOG_TYPE.PvPLobby, "has key rank");
		_score = hm.getInt("scores", hashTable);
		_rank = (int)hm.getDouble("rank", hashTable);
		Hashtable hashTable2 = hm.getHashTable("award");
		_topRewardMax = hm.getInt("max_award", hashTable2);
		_topRewardMin = hm.getInt("min_award", hashTable2);
		_topRewardItem = hm.getString("equipment_id", hashTable2);
		_rankLength = hm.getInt("total_user");
		_rankRewardNumber = hm.getInt("award_rank", hashTable2);
		if (hm.isError())
		{
			return;
		}
		ArrayList arrayList4 = null;
		if (hm.hasKey("rank"))
		{
			arrayList4 = hm.getArray("rank");
		}
		if (arrayList4 != null)
		{
			try
			{
				OnRcvRankThisWeekData(arrayList4);
			}
			catch (Exception message2)
			{
				Debug.Log(message2);
				_state = PvPState.E_SERVER_FAILED;
				HttpManager.Instance.reportError(HttpManager.HttpError.server_error);
				return;
			}
		}
		else
		{
			Logger.log(LOG_TYPE.PvPLobby, "this week data null");
		}
		if (hm.isError())
		{
			return;
		}
		ArrayList arrayList5 = null;
		if (hm.hasKey("last_rank"))
		{
			arrayList5 = hm.getArray("last_rank");
		}
		if (arrayList5 != null)
		{
			try
			{
				OnRcvRankLastWeekData(arrayList5);
			}
			catch (Exception message3)
			{
				Debug.Log(message3);
				_state = PvPState.E_SERVER_FAILED;
				HttpManager.Instance.reportError(HttpManager.HttpError.server_error);
				return;
			}
		}
		else
		{
			Logger.log(LOG_TYPE.PvPLobby, "last week data null");
		}
		if (hm.isError())
		{
			return;
		}
		Logger.log(LOG_TYPE.PvPLobby, "no error in rcv rank");
		if (!hm.isError())
		{
			if (PvPUIController.Instance != null)
			{
				PvPUIController.Instance.onReceiveRank(false);
			}
		}
		else
		{
			Logger.log(LOG_TYPE.PvPLobby, "hm error");
		}
	}

	private void OnRcvRankAllTimeRewardData(ArrayList rankTable, ArrayList rewardTable, ArrayList rewardIndexes)
	{
		_allTimeIds = new string[rankTable.Count + 1];
		_allTimeScores = new int[rankTable.Count];
		_allTimeRewardDemandScore = new int[rewardTable.Count];
		_allTimeRewardDemandRank = new int[rewardTable.Count];
		_allTimeRewardCount = new int[rewardTable.Count];
		_allTimeRewardRcvIndexes = new int[rewardIndexes.Count];
		int num = 0;
		if (rankTable.Count == 0)
		{
			_allTimeIds = null;
			_allTimeScores = null;
		}
		else
		{
			num = 0;
			foreach (object item in rankTable)
			{
				ArrayList arrayList = (ArrayList)item;
				_allTimeIds[num] = arrayList[0].ToString();
				_allTimeScores[num] = (int)Convert.ToDouble(arrayList[1]);
				num++;
			}
		}
		if (rewardTable.Count == 0)
		{
			_allTimeRewardCurIndex = -1;
			_allTimeRewardDemandScore = null;
			_allTimeRewardDemandRank = null;
			_allTimeRewardCount = null;
			_allTimeRewardRcvIndexes = null;
			return;
		}
		num = 0;
		foreach (object item2 in rewardTable)
		{
			ArrayList arrayList2 = (ArrayList)item2;
			_allTimeRewardDemandRank[num] = (int)Convert.ToDouble(arrayList2[0]);
			_allTimeRewardDemandScore[num] = (int)Convert.ToDouble(arrayList2[1]);
			_allTimeRewardCount[num] = (int)Convert.ToDouble(arrayList2[2]);
			num++;
		}
		if (rewardIndexes.Count == 0)
		{
			Logger.log(LOG_TYPE.PvPLobby, "reward list count 0");
			_allTimeRewardRcvIndexes = null;
			return;
		}
		num = 0;
		foreach (object rewardIndex in rewardIndexes)
		{
			_allTimeRewardRcvIndexes[num] = (int)Convert.ToDouble(rewardIndex);
			Logger.log(LOG_TYPE.PvPLobby, _allTimeRewardRcvIndexes[num]);
			num++;
		}
	}

	private void OnRcvRankThisWeekData(ArrayList rankTable)
	{
		_ids = new string[rankTable.Count];
		_scores = new int[rankTable.Count];
		int num = 0;
		if (rankTable.Count == 0)
		{
			_ids = null;
			_scores = null;
			return;
		}
		num = 0;
		foreach (object item in rankTable)
		{
			ArrayList arrayList = (ArrayList)item;
			_ids[num] = arrayList[0].ToString();
			_scores[num] = (int)Convert.ToDouble(arrayList[1]);
			num++;
		}
	}

	private void OnRcvRankLastWeekData(ArrayList rankTable)
	{
		_lastIds = new string[rankTable.Count + 1];
		_lastWeekScores = new int[rankTable.Count];
		int num = 0;
		if (rankTable.Count == 0)
		{
			_lastIds = null;
			_lastWeekScores = null;
			return;
		}
		num = 0;
		foreach (object item in rankTable)
		{
			ArrayList arrayList = (ArrayList)item;
			_lastIds[num] = arrayList[0].ToString();
			_lastWeekScores[num] = (int)Convert.ToDouble(arrayList[1]);
			num++;
		}
	}

	public void RequestAllTimeReward(int index)
	{
		HttpManager.Instance.RequestAllTimeReward(index);
	}

	public void OnRcvAllTimeReward(HttpMeta hm)
	{
		string text = hm.getString("rc");
		if (hm.isError())
		{
			return;
		}
		if (text == "1")
		{
			if (_allTimeRewardRcvIndexes == null || _allTimeRewardRcvIndexes.Length == 0)
			{
				return;
			}
			int num = _allTimeRewardCount[_allTimeRewardRcvIndexes[0]];
			GameManager.Instance.PlayerProfile.FreeMboxTime += num;
			GameManager.Instance.Save();
			if (_allTimeRewardRcvIndexes.Length == 1)
			{
				Logger.log(LOG_TYPE.PvPLobby, "_allTimeRewardRcvIndexes = null");
				_allTimeRewardRcvIndexes = null;
			}
			else if (_allTimeRewardRcvIndexes.Length > 1)
			{
				int[] array = new int[_allTimeRewardRcvIndexes.Length - 1];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = _allTimeRewardRcvIndexes[i + 1];
					Logger.log(LOG_TYPE.PvPLobby, array[i]);
				}
				_allTimeRewardRcvIndexes = array;
			}
			PopupManager.Instance.Close();
			PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_RECEIVED_ALLTIMEREWARD"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "closePopup");
			PluginManager.Instance.trackPvPRewardReceived("alltime_mbox_free", num);
			PvPRankController.Instance.SetRewardPanel();
		}
		else if (text == "0")
		{
			PopupManager.Instance.Close();
			PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_GETFAILED_ALLTIMEREWARD"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "closePopup");
		}
	}

	public string getRewardText1()
	{
		return string.Format(LanguageTextManager.GetString("IDS_PVP_TOP_REWARD_100"), _topRewardMax, _topRewardMin);
	}

	public string getRewardText2()
	{
		return string.Format(LanguageTextManager.GetString("IDS_PVP_TOP_REWARD_30"), _topRateReward);
	}

	public void requestGCName(int page, int max)
	{
		int num = page * max;
		int num2 = num + max;
		if (num2 > _ids.Length)
		{
			num2 = _ids.Length;
		}
		string[] array = new string[num2 - num + 1];
		int num3 = 0;
		while (num < num2)
		{
			array[num3] = _ids[num];
			num++;
			num3++;
		}
		PvPRankController.Instance._gcUI.GCIds = array;
		PvPRankController.Instance._gcUI.load();
	}

	public void requestLastGCName()
	{
		PvPRankController.Instance._gcUI.GCIds = _lastIds;
		PvPRankController.Instance._gcUI.load();
	}

	public void requestAllTimeGCName()
	{
		PvPRankController.Instance._gcUI.GCIds = _allTimeIds;
		PvPRankController.Instance._gcUI.load();
	}

	private void ResetSelfData()
	{
		settleReady = false;
		roundWinTimes = 0;
		roundLoseTimes = 0;
		roundDrawTimes = 0;
		scBonus = 0;
		_selfStreakBonus = 0;
	}

	public void ResetOtherData()
	{
		_otherPowerScore = 0;
		_otherRankScore = 0;
		_otherNickname = string.Empty;
		_otherStreakBonus = 0;
		_otherWinningStreak = 0;
	}

	public void StartRound()
	{
		if (NetworkManager.Instance.IsPVPEnabled && PGSNetworkManager.Instance.IsMultiplayerMode)
		{
			Logger.log(LOG_TYPE.PvPBattle, "StartRound");
			ResetSelfData();
			CombatController.Instance.SetNextPVPFightState();
			timerPVP._text = HUD.Instance._pvpRoundTimerText;
			timerPVP._customFormat = "{0}";
			timerPVP._format = TimerController.TimeFormat.min_second;
			timerPVP.ConnectCallbackScript(Instance);
			int num = (int)getPvPData(GameManager.Instance.SelectedStageId)._roundTime;
			if (shortRound)
			{
				num = 20;
			}
			if (NetworkManager.IsMasterClient)
			{
				timerPVP.startTimer(num);
			}
			else
			{
				timerPVP.curTime = num;
			}
			_currentRound = 1;
			setRoundText();
		}
	}

	public void OnRoundOver()
	{
		setRoundResult((int)Instance.curRoundResult);
		if (curRoundResult == Result.E_WIN)
		{
			roundWinTimes++;
		}
		else if (curRoundResult == Result.E_DRAW)
		{
			roundDrawTimes++;
		}
		else
		{
			roundLoseTimes++;
		}
		Logger.log(LOG_TYPE.PvPBattle, string.Concat("cur result: ", curRoundResult, " win: ", roundWinTimes, " lose: ", roundLoseTimes, " draw: ", roundDrawTimes, " total: ", CombatController.Instance.CurPvpRound));
		int roundNumber = getPvPData(GameManager.Instance.SelectedStageId)._roundNumber;
		if (!infiniteMode && (roundWinTimes >= (roundNumber + 1) / 2 || roundLoseTimes >= (roundNumber + 1) / 2 || CombatController.Instance.CurPvpRound >= roundNumber))
		{
			Settle();
		}
		foreach (ActionController playerController in CombatController.Instance.PlayerControllers)
		{
			BufferEffect.StopAllBuffer(playerController);
			if (playerController.IsMine && playerController.CurrentState != 7 && playerController.CurrentState != 2)
			{
				if (playerController.CurrentState == 3 || playerController.CurrentState == 15 || playerController.CurrentState == 10)
				{
					playerController.SetNextState(EW_STATE_LIST.STATE_IDLE);
				}
				else
				{
					StartCoroutine(WaitForSetToIdle(playerController));
				}
			}
		}
		DotManager.Instance.RemoveAllDot();
	}

	private IEnumerator WaitForSetToIdle(ActionController ac)
	{
		string curStateName = ac.AniViewer.CurrentAniState.name;
		while (ac.AniViewer.CurrentAniState.name == curStateName)
		{
			yield return null;
		}
		ac.SetNextState(EW_STATE_LIST.STATE_IDLE);
	}

	public void StartNextRound()
	{
		Logger.log(LOG_TYPE.PvPBattle, "enter start next round");
		CombatController.Instance.onNextRound();
	}

	public IEnumerator nextRound(float sec)
	{
		Logger.log(LOG_TYPE.PvPBattle, "nextRound");
		yield return new WaitForEndOfFrame();
		yield return new EW2U4WaitForSeconds(sec); // CD-041: Unity 4.2.1 WaitForSeconds frame
		CombatController.Instance.PVP_PlayerRespawn();
		yield return new EW2U4WaitForSeconds(2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Logger.log(LOG_TYPE.PvPBattle, "start next round SetNextPVPFightState");
		CombatController.Instance.SetNextPVPFightState();
		timerPVP._text = HUD.Instance._pvpRoundTimerText;
		timerPVP._customFormat = "{0}";
		timerPVP._format = TimerController.TimeFormat.min_second;
		timerPVP.ConnectCallbackScript(Instance);
		int roundTime = (int)getPvPData(GameManager.Instance.SelectedStageId)._roundTime;
		if (shortRound)
		{
			roundTime = 20;
		}
		if (NetworkManager.IsMasterClient)
		{
			timerPVP.startTimer(roundTime);
		}
		else
		{
			timerPVP.curTime = roundTime;
		}
		_currentRound++;
		setRoundText();
	}

	private void setRoundText()
	{
		string format = LanguageTextManager.GetString("IDS_PVP_SUMMARY_ROUND");
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._hud._pvpRoundText.Text = string.Format(format, _currentRound);
		}
	}

	public void setRoundResult(int result)
	{
		int num = (_currentRound - 1) * 3;
		switch (result)
		{
		case 0:
			num += 2;
			break;
		case 1:
			num++;
			break;
		}
		CombatController.Instance._hud.ShowRoundSigns(_currentRound, num);
	}

	public void onCountDownTimeUp(TimerController sender, int passTime)
	{
		if (sender == timerPVP)
		{
			CombatController.Instance.roundTimeUp();
			StartNextRound();
		}
		else if (sender == _promoTimer)
		{
			_inPromo = !_inPromo;
			if (PvPUIController.Instance != null)
			{
				PvPUIController.Instance._promoDiscount.gameObject.SetActive(_inPromo);
				string format = "{0}";
				PvPUIController.Instance._promoDiscount.Text = string.Format(format, Mathf.RoundToInt(_promoData._ratio * 100f) + "%");
			}
			if (_inPromo)
			{
				int second = (int)_promoData.EndTime.Subtract(_promoData.StartTime).TotalSeconds;
				_promoTimer.startTimer(second);
			}
		}
	}

	public void startRankTimer()
	{
		float num = TimerManager.Instance.removeEventReal(this, 5);
		MainMenuController.Instance._pvpTimer.startTimer((int)num);
	}

	public void OnSelfDisconnected()
	{
		if (_isPvPFighting)
		{
			PluginManager.Instance.trackPvPDrop();
		}
		if (_isPvPFighting && !_lock)
		{
			_lock = true;
			int roundNumber = getPvPData(GameManager.Instance.SelectedStageId)._roundNumber;
			roundLoseTimes = roundNumber;
			roundWinTimes = 0;
			roundDrawTimes = 0;
			Settle();
			_score += _preLoseScore;
			_lock = false;
		}
	}

	public void OnOtherDisconnected()
	{
		if (_isPvPFighting && !_lock)
		{
			_lock = true;
			if (timerPVP != null)
			{
				timerPVP.stop();
			}
			CombatController.Instance.PlayerAcceptInput = false;
			int roundNumber = getPvPData(GameManager.Instance.SelectedStageId)._roundNumber;
			roundWinTimes = roundNumber;
			roundLoseTimes = 0;
			roundDrawTimes = 0;
			Settle();
			StartCoroutine(CombatController.Instance.WaitForMissionFinish(3f));
			_lock = false;
		}
	}

	public void SimCalc(Result re, int selfStartScore, int otherStartScore, ref int finalScore, ref int otherFinalScore, ref int selfStreakBonus, ref int otherStreakBonus)
	{
		computeScore(re, selfStartScore, otherStartScore, ref finalScore, ref otherFinalScore, ref selfStreakBonus, ref otherStreakBonus);
	}

	private void computeScore(Result re, int selfStartScore, int otherStartScore, ref int selfChangeScore, ref int otherChangeScore, ref int selfStreakBonus, ref int otherStreakBonus)
	{
		float pvpScoreScale = GameManager.Instance.LateGameConst.pvpScoreScale1;
		float pvpScoreScale2 = GameManager.Instance.LateGameConst.pvpScoreScale2;
		float pvpScoreClamp = GameManager.Instance.LateGameConst.pvpScoreClamp;
		float pvpScoreThrshMin = GameManager.Instance.LateGameConst.pvpScoreThrshMin;
		float pvpScoreThrshMaxWin = GameManager.Instance.LateGameConst.pvpScoreThrshMaxWin;
		float pvpScoreThrshMaxLose = GameManager.Instance.LateGameConst.pvpScoreThrshMaxLose;
		switch (re)
		{
		case Result.E_LOSE:
		{
			float b2 = _otherRankScore - _score;
			b2 = Mathf.Min(pvpScoreClamp, b2);
			b2 = Mathf.Max(-pvpScoreClamp, b2);
			b2 = 51f - b2 / 10f;
			selfChangeScore = -(int)b2;
			if ((float)_score < pvpScoreThrshMin)
			{
				selfChangeScore = -1;
			}
			else if ((float)_score > pvpScoreThrshMaxLose)
			{
				selfChangeScore = -(int)(pvpScoreScale * b2);
			}
			otherChangeScore = (int)b2;
			if ((float)OtherRankScore < pvpScoreThrshMaxWin)
			{
				otherChangeScore = (int)(pvpScoreScale2 * b2);
			}
			otherStreakBonus = CalculateStreakBonus(_otherWinningStreak);
			otherChangeScore += otherStreakBonus;
			break;
		}
		default:
		{
			float b = _score - _otherRankScore;
			b = Mathf.Min(pvpScoreClamp, b);
			b = Mathf.Max(-pvpScoreClamp, b);
			b = 51f - b / 10f;
			selfChangeScore = (int)b;
			if ((float)_score < pvpScoreThrshMaxWin)
			{
				selfChangeScore = (int)(pvpScoreScale2 * b);
			}
			selfStreakBonus = CalculateStreakBonus(GameManager.Instance.PlayerProfile.PvPWinningStreak);
			selfChangeScore += selfStreakBonus;
			otherChangeScore = -(int)b;
			if ((float)OtherRankScore < pvpScoreThrshMin)
			{
				otherChangeScore = -1;
			}
			else if ((float)OtherRankScore > pvpScoreThrshMaxLose)
			{
				otherChangeScore = -(int)(pvpScoreScale * b);
			}
			break;
		}
		case Result.E_DRAW:
			break;
		}
	}

	private int CalculateStreakBonus(int streak)
	{
		PvPWinningStreakData[] pvpWinningSteakData = _dataList._pvpWinningSteakData;
		if (streak < pvpWinningSteakData[0]._streakMin)
		{
			return 0;
		}
		if (streak >= pvpWinningSteakData[0]._streakMin && streak < pvpWinningSteakData[0]._streakMax)
		{
			return pvpWinningSteakData[0]._streakBonus;
		}
		if (streak >= pvpWinningSteakData[1]._streakMin && streak < pvpWinningSteakData[1]._streakMax)
		{
			return pvpWinningSteakData[1]._streakBonus;
		}
		if (streak >= pvpWinningSteakData[2]._streakMin && streak < pvpWinningSteakData[2]._streakMax)
		{
			return pvpWinningSteakData[2]._streakBonus;
		}
		return pvpWinningSteakData[2]._streakBonus;
	}

	public void Settle()
	{
		if (!_isPvPFighting)
		{
			return;
		}
		if (NetworkManager.IsMasterClient)
		{
			NetworkManager.Instance.ResetNickname();
		}
		_currentRound = 0;
		if (IsPractice)
		{
			scBonusPractice_Win = GameManager.Instance.LateGameConst.pvpPracticeScBonusWin;
			scBonusPractice_Lose = GameManager.Instance.LateGameConst.pvpPracticeScBonusLose;
			scBonusPractice_Draw = GameManager.Instance.LateGameConst.pvpPracticeScBonusDraw;
			if (matchResult == Result.E_WIN)
			{
				scBonus = scBonusPractice_Win;
				otherScBonus = scBonusPractice_Lose;
			}
			else if (matchResult == Result.E_DRAW)
			{
				scBonus = scBonusPractice_Draw;
				otherScBonus = scBonusPractice_Draw;
			}
			else if (matchResult == Result.E_LOSE)
			{
				scBonus = scBonusPractice_Lose;
				otherScBonus = scBonusPractice_Win;
			}
			GameManager.Instance.PlayerProfile.AddSoftCurrency(scBonus);
			GameManager.Instance.PlayerProfile.PvPBattleFinishedSinceV420++;
			GameManager.Instance.Save();
			_leftTimes--;
			if (_leftTimes == _dataList._maxPower - 1 && PvPUIController.Instance != null)
			{
				PvPUIController.Instance._timer.startTimer(_dataList._powerRecoverTime);
				PvPUIController.Instance._timer.hide(false);
			}
			_isPvPFighting = false;
			PluginManager.Instance.trackPvPEnd(matchResult, true);
			settleReady = true;
			return;
		}
		orgnScore = _score;
		OtherOrgnScore = _otherRankScore;
		PluginManager.Instance.trackPvPEnd(matchResult, false);
		if (_localCalc)
		{
			if (matchResult == Result.E_WIN)
			{
				scBonus = 300;
				otherScBonus = 100;
				_winTimes++;
				GameManager.Instance.PlayerProfile.PvPWinningStreak++;
				_otherWinningStreak = 0;
			}
			else if (matchResult == Result.E_DRAW)
			{
				scBonus = 70;
				otherScBonus = 70;
				_drawTimes++;
				GameManager.Instance.PlayerProfile.PvPWinningStreak = 0;
				_otherWinningStreak = 0;
			}
			else if (matchResult == Result.E_LOSE)
			{
				scBonus = 100;
				otherScBonus = 300;
				_loseTimes++;
				GameManager.Instance.PlayerProfile.PvPWinningStreak = 0;
				_otherWinningStreak++;
			}
			GameManager.Instance.PlayerProfile.AddSoftCurrency(scBonus);
			GameManager.Instance.Save();
			int selfChangeScore = 0;
			int otherChangeScore = 0;
			if (_tokenInRank != string.Empty)
			{
				computeScore(matchResult, _score, _otherRankScore, ref selfChangeScore, ref otherChangeScore, ref _selfStreakBonus, ref _otherStreakBonus);
				if (_pvpTimesThisWeek != -1)
				{
					_pvpTimesThisWeek++;
				}
				GameManager.Instance.PlayerProfile.PvPTimeThisRank++;
				GameManager.Instance.PlayerProfile.DailyPvPTime++;
			}
			else
			{
				Logger.log(LOG_TYPE.PvPLobby, "token null.");
				if (_pvpTimesThisWeek != -1)
				{
					_pvpTimesThisWeek = 0;
				}
				GameManager.Instance.PlayerProfile.PvPTimeThisRank = 0;
			}
			_score += selfChangeScore;
			_selfScore = _score;
			_otherRankScore += otherChangeScore;
			_leftTimes--;
			if (_leftTimes == _dataList._maxPower - 1 && PvPUIController.Instance != null)
			{
				PvPUIController.Instance._timer.startTimer(_dataList._powerRecoverTime);
				PvPUIController.Instance._timer.hide(false);
			}
			HttpManager.Instance.requestSettleLocal((int)matchResult, selfChangeScore - _preLoseScore, _token);
			Logger.log(LOG_TYPE.PvPBattle, "my streak: " + GameManager.Instance.PlayerProfile.PvPWinningStreak);
			Logger.log(LOG_TYPE.PvPBattle, "my score: " + _score + " - " + _selfStreakBonus + " - " + orgnScore + " = " + (_score - orgnScore - _selfStreakBonus));
			Logger.log(LOG_TYPE.PvPBattle, "other streak: " + _otherWinningStreak);
			Logger.log(LOG_TYPE.PvPBattle, "other score: " + _otherRankScore + " - " + _otherStreakBonus + " - " + _otherOrgnScore + " = " + (_otherRankScore - _otherOrgnScore - _otherStreakBonus));
		}
		else
		{
			if (matchResult == Result.E_WIN)
			{
				_winTimes++;
				GameManager.Instance.PlayerProfile.PvPWinningStreak++;
				_otherWinningStreak = 0;
			}
			else if (matchResult == Result.E_DRAW)
			{
				_drawTimes++;
				GameManager.Instance.PlayerProfile.PvPWinningStreak = 0;
				_otherWinningStreak = 0;
			}
			else if (matchResult == Result.E_LOSE)
			{
				_loseTimes++;
				GameManager.Instance.PlayerProfile.PvPWinningStreak = 0;
				_otherWinningStreak++;
			}
			if (_tokenInRank != string.Empty)
			{
				if (_pvpTimesThisWeek != -1)
				{
					_pvpTimesThisWeek++;
				}
				GameManager.Instance.PlayerProfile.PvPTimeThisRank++;
				GameManager.Instance.PlayerProfile.DailyPvPTime++;
			}
			else
			{
				Logger.log(LOG_TYPE.PvPLobby, "token null.");
				if (_pvpTimesThisWeek != -1)
				{
					_pvpTimesThisWeek = 0;
				}
				GameManager.Instance.PlayerProfile.PvPTimeThisRank = 0;
			}
			HttpManager.Instance.requestSettleRemote((int)matchResult, _otherRankScore, _token, GameManager.Instance.PlayerProfile.PvPWinningStreak, _otherWinningStreak);
		}
		_isPvPFighting = false;
		initPvPTimesIndex();
		GameManager.Instance.PlayerProfile.PvPBattleFinishedSinceV420++;
		GameManager.Instance.Save();
		string leaderboardGameCenterId = LeaderboardIdManager.Instance.GetLeaderboardGameCenterId("EW2_PVP_KILL");
		if (!string.IsNullOrEmpty(leaderboardGameCenterId))
		{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			Social.ReportScore(GameManager.Instance.PlayerProfile.PvPKillCount, leaderboardGameCenterId, delegate(bool success)
#pragma warning restore 0618
			{
				Debug.Log((!success) ? "Failed to report score" : "Reported score successfully");
			});
		}
		if (PvPUIController.Instance != null)
		{
			PvPUIController.Instance.setEnergyPrograss();
		}
		PluginManager.Instance.trackPvPTime(PvPTimes);
		PluginManager.Instance.trackPvPDailyTimes(GameManager.Instance.PlayerProfile.DailyPvPTime);
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause && PvPUIController.Instance != null && GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			Logger.log(LOG_TYPE.PvPLobby, "update timer on resume.");
			init(false);
			requestRankTime(true);
		}
	}
}
