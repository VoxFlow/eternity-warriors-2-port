using System;
using System.Collections;
using System.Collections.Generic;
using Glu.Plugins.ASocial;
using UnityEngine;

public class HttpManager : MonoBehaviour, TimerCallBack
{
	public enum HttpError
	{
		server_error = 0,
		connect_error = 1,
		time_out = 2,
		none = 3
	}

	private const string URL_TEST = "";   // public release: Glu's internal stage address blanked (stage builds only; R7)

	private const int TIME_OUT_TIME = 60;

	private const int DELAYID_GETPVPTIME = 10;

	private const int DELAYID_GETREWARD = 11;

	private const int DELAYID_SETTLE = 12;

	private const int DELAYID_TOKEN = 13;

	private const int DELAYTIME_GETPVPTIME = 1;

	private const int DELAYTIME_GETREWARD = 1;

	private const int DELAYTIME_SETTLE = 1;

	private const int DELAYTIME_TOKEN = 1;

	private const int TIMEOUTID_GETPVPTIME = 20;

	private const int TIMEOUTID_GETREWARD = 21;

	private const int TIMEOUTID_SETTLE = 22;

	private const int TIMEOUTID_TOKEN = 23;

	private const int TIMEOUTTIME_GETPVPTIME = 30;

	private const int TIMEOUTTIME_GETREWARD = 30;

	private const int TIMEOUTTIME_SETTLE = 15;

	private const int TIMEOUTTIME_TOKEN = 5;

	public Action<string, HttpError> onError;

	private LinkedList<HttpMeta> _queue = new LinkedList<HttpMeta>();

	private Dictionary<int, HttpMeta> _resendDict = new Dictionary<int, HttpMeta>();

	private Dictionary<int, HttpMeta> _waitTimeoutDict = new Dictionary<int, HttpMeta>();

#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
	private WWW _currentWWW;
#pragma warning restore 0618

	private string _version = string.Empty;

	private static HttpManager _instance;

	private HttpError _error = HttpError.none;

	private string _macAddr;

	private string _gcID = string.Empty;

	private bool _isSending;

	private bool _isTimeOut;

	public static Dictionary<char, char> _encodeMap;

	public static Dictionary<char, char> _decodeMap;

	private float _timeOutTimer;

	private HttpMeta _lastMeta;

	private string URL
	{
		get
		{
			if (AppManager._isStageBuild)
			{
				if (CheatManager._useURLTest)
				{
					return "";
				}
				return GameManager.Instance.LateGameConst.PVPServerAddrStage;
			}
			return GameManager.Instance.LateGameConst.PVPServerAddrLive;
		}
	}

	public static HttpManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public string MacAddr
	{
		get
		{
			return _macAddr;
		}
	}

	public string GCID
	{
		get
		{
			if (_gcID == string.Empty)
			{
				_gcID = PlayGameServices.GetPlayerID();
				if (string.IsNullOrEmpty(_gcID))
				{
					_gcID = string.Empty;
				}
			}
			return _gcID;
		}
		set
		{
			_gcID = value;
		}
	}

	public string Version
	{
		get
		{
			if (string.IsNullOrEmpty(_version))
			{
				if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
				{
					_version = AppManager.Instance.BuildInfo.AppVersion;
				}
				else
				{
					_version = EW_CONST.PVP_SERVER_STAGE_VERSION;
				}
			}
			return _version;
		}
	}

	private void Awake()
	{
		_instance = this;
		_encodeMap = new Dictionary<char, char>();
		_decodeMap = new Dictionary<char, char>();
		for (int i = 0; i < "+/ACBEDGFIHKJMLONQPSRUTWVYXZacbedgfihkjmlonqpsrutwvyxz".Length; i++)
		{
			_encodeMap["+/ACBEDGFIHKJMLONQPSRUTWVYXZacbedgfihkjmlonqpsrutwvyxz"[i]] = "._LydeYoXAuspvwxkOhTZMHCDmfNPVJBtEGUaqIgQzlRFcbijnWSrK"[i];
			_decodeMap["._LydeYoXAuspvwxkOhTZMHCDmfNPVJBtEGUaqIgQzlRFcbijnWSrK"[i]] = "+/ACBEDGFIHKJMLONQPSRUTWVYXZacbedgfihkjmlonqpsrutwvyxz"[i];
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		_macAddr = GetUserInfo.GetMacaddress();
		_gcID = PlayGameServices.GetPlayerID();
	}

	private void Update()
	{
		if (_queue.Count != 0 && !_isSending)
		{
			LinkedListNode<HttpMeta> first = _queue.First;
			_isSending = true;
			_isTimeOut = false;
			StartCoroutine(send(first.Value));
			_queue.RemoveFirst();
		}
	}

	private void LateUpdate()
	{
		if (_error != HttpError.none)
		{
			if (_lastMeta.ResendDelayID <= 0)
			{
				if (GameManager.Instance.CurrentState != GameManager.State.COMBAT)
				{
					string key = string.Empty;
					switch (_error)
					{
					case HttpError.connect_error:
						key = "IDS_PVP_SERVER_UNABLE";
						break;
					case HttpError.server_error:
						key = "IDS_PVP_SERVER_DOWN";
						break;
					case HttpError.time_out:
						key = "IDS_CONNECTING_TIME_OUT";
						break;
					}
					Logger.log(LOG_TYPE.PvPLobby, string.Concat(_error, "  ", _lastMeta.getParam("method")));
					if (!_lastMeta.InBg && PopupManager.Instance != null)
					{
						ButtonConfig buttonConfig = new ButtonConfig();
						buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
						buttonConfig.script = this;
						buttonConfig._method = "onClosePopup";
						PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString(key), string.Empty, string.Empty, null, null, buttonConfig, null, null);
					}
				}
			}
			else
			{
				Logger.log(LOG_TYPE.PvPLobby, string.Concat(_error, "  ", _lastMeta.getParam("method")));
				AddHttpToResendDict(_lastMeta);
			}
			if (onError != null)
			{
				onError(_lastMeta.getParam("method"), _error);
			}
			if (_lastMeta.OP == "get_time")
			{
				EW2_ServerTimeStandIn(); // CD-057 (user decision 2026-11-27): the device clock stands in for the dead server's time
			}
		}
		_error = HttpError.none;
	}

	// CD-057 (COMPAT_DEBT.md, PLATFORM_ADAPTER): a get_time request ended without a server answer (connect_error, time_out or
	// server_error); with no server time held, the PC clock's UTC seconds stand in for current_time, set as onRevServerTime sets them
	private void EW2_ServerTimeStandIn()
	{
		if (GameManager.Instance == null || GameManager.Instance.IsServerTimeValid())
		{
			return;
		}
		GameManager.Instance.ServerTime = Glu.Plugins.OffDevice.EW2ServerTimeStandIn.UtcSecondsNow();
		GameManager.Instance.RealtimeSinceStartupForServerTime = Mathf.FloorToInt(Time.realtimeSinceStartup);
	}

	private bool AddHttpToWaitTimeoutDict(HttpMeta hm)
	{
		if (!_waitTimeoutDict.ContainsKey(hm.ResendTimeoutID))
		{
			TimerManager.Instance.registerReal(hm.ResendTimeout, this, hm.ResendTimeoutID, false);
			_waitTimeoutDict.Add(hm.ResendTimeoutID, hm);
			Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] added to waitTimeoutDict and will be added to resendDict in " + hm.ResendTimeout + " seconds");
			return true;
		}
		Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] is already in waitTimeoutDict");
		return false;
	}

	private bool RemoveHttpFromWaitTimeoutDict(HttpMeta hm)
	{
		if (_waitTimeoutDict.ContainsKey(hm.ResendTimeoutID))
		{
			TimerManager.Instance.removeEventReal(this, hm.ResendTimeoutID);
			_waitTimeoutDict.Remove(hm.ResendTimeoutID);
			Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] removed from waitTimeoutDict");
			return true;
		}
		Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] is not in waitTimeoutDict");
		return false;
	}

	private bool AddHttpToResendDict(HttpMeta hm)
	{
		if (!_resendDict.ContainsKey(hm.ResendDelayID))
		{
			TimerManager.Instance.registerReal(hm.ResendDelay, this, hm.ResendDelayID, false);
			_resendDict.Add(hm.ResendDelayID, hm);
			Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] added to resendDict and will be added to queue in " + hm.ResendDelay + " seconds");
			return true;
		}
		if (hm.ResendTimes < hm.ResendTimesMax)
		{
			Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] has been resent " + hm.ResendTimes + " times, and max resent times is " + hm.ResendTimesMax);
			TimerManager.Instance.registerReal(hm.ResendDelay, this, hm.ResendDelayID, false);
			hm.ResendTimes++;
			Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] is already in resendDict, and will be added to queue in " + hm.ResendDelay + " seconds");
			return false;
		}
		Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] has been reached max resent times: " + hm.ResendTimesMax);
		RemoveHttpFromResendDict(hm);
		return false;
	}

	private bool RemoveHttpFromResendDict(HttpMeta hm)
	{
		if (_resendDict.ContainsKey(hm.ResendDelayID))
		{
			TimerManager.Instance.removeEventReal(this, hm.ResendDelayID);
			_resendDict.Remove(hm.ResendDelayID);
			Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] removed from resendDict");
			return true;
		}
		Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.getParam("method") + "] is not in resendDict");
		return false;
	}

	private void onClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public void cheatClearServer()
	{
		requestPvP(new HttpMeta("clear", false));
	}

	public void requestIsBindID(bool inBg)
	{
		HttpMeta httpMeta = new HttpMeta("get_info", false);
		if (inBg)
		{
			httpMeta.InBg = true;
		}
		requestPvP(httpMeta);
	}

	public void requestBindID()
	{
		requestPvP(new HttpMeta("bind_mac", false));
	}

	public void requestToken(bool isPower, int score, bool isPractice)
	{
		HttpMeta httpMeta = new HttpMeta("get_token", false);
		if (isPower)
		{
			httpMeta.addParam("power", "1");
		}
		else
		{
			httpMeta.addParam("scores", score.ToString());
			if (isPractice)
			{
				httpMeta.addParam("practice", "1");
			}
			else
			{
				httpMeta.addParam("practice", "0");
			}
			if (!PvPManager.Instance.LocalCalc)
			{
				httpMeta.addParam("otherscore", PvPManager.Instance.OtherRankScore.ToString());
			}
			httpMeta.ResendDelayID = 13;
			httpMeta.ResendDelay = 1;
			httpMeta.ResendTimeoutID = 23;
			httpMeta.ResendTimeout = 5;
		}
		requestPvP(httpMeta);
	}

	public void requestToken1(bool isPower, int score, bool isPractice, string gcid, int otherscore)
	{
		HttpMeta httpMeta = new HttpMeta("get_token", false);
		if (isPower)
		{
			httpMeta.addParam("power", "1");
		}
		else
		{
			httpMeta.addParam("scores", score.ToString());
			if (isPractice)
			{
				httpMeta.addParam("practice", "1");
			}
			else
			{
				httpMeta.addParam("practice", "0");
			}
			if (!PvPManager.Instance.LocalCalc)
			{
				httpMeta.addParam("otherscore", otherscore.ToString());
			}
			httpMeta.ResendDelayID = 13;
			httpMeta.ResendDelay = 1;
			httpMeta.ResendTimeoutID = 23;
			httpMeta.ResendTimeout = 5;
		}
		requestPvP(httpMeta, gcid);
	}

	private IEnumerator SimRcvTokenData()
	{
		int score = 0;
		int other = 0;
		int selfstreakbonus = 0;
		int otherstreakbonus = 0;
		MonoBehaviour.print(string.Concat(PvPManager.Result.E_LOSE, " ", PvPManager.Instance.Score, " ", PvPManager.Instance.OtherRankScore));
		PvPManager.Instance.SimCalc(PvPManager.Result.E_LOSE, PvPManager.Instance.Score, PvPManager.Instance.OtherRankScore, ref score, ref other, ref selfstreakbonus, ref otherstreakbonus);
		int preLoseScore = score;
		HttpMeta hm = new HttpMeta("get_token", false)
		{
			RcvTable = new Hashtable
			{
				{ "hash_key", "test_token" },
				{ "power", "0" },
				{
					"energy",
					PvPManager.Instance.LeftTimes.ToString()
				},
				{ "t", "test_tokeninrank" },
				{
					"prelosescore",
					preLoseScore.ToString()
				}
			}
		};
		float delay = UnityEngine.Random.Range(0f, 10f);
		MonoBehaviour.print("simulate " + delay + " seconds delay");
		yield return new EW2U4WaitForSeconds(delay); // CD-041: Unity 4.2.1 WaitForSeconds frame
		onReceive(hm);
	}

	public void requestSettleLocal(int result, int score, string token)
	{
		HttpMeta httpMeta = new HttpMeta("settle", false);
		httpMeta.addParam("result", result.ToString());
		httpMeta.addParam("scores", score.ToString());
		httpMeta.addParam("token", token);
		httpMeta.addParam("t", PvPManager.Instance.TokenInRank);
		httpMeta.addParam("powerscore", PvPManager.Instance.PowerScore.ToString());
		httpMeta.ResendDelayID = 12;
		httpMeta.ResendDelay = 1;
		httpMeta.ResendTimeoutID = 22;
		httpMeta.ResendTimeout = 15;
		httpMeta.ResendTimesMax = 10;
		requestPvP(httpMeta);
	}

	public void requestSettleRemote(int result, int otherScore, string token, int selfStreak, int otherStreak)
	{
		HttpMeta httpMeta = new HttpMeta("settle", false);
		httpMeta.addParam("result", result.ToString());
		httpMeta.addParam("otherscore", otherScore.ToString());
		httpMeta.addParam("token", token);
		httpMeta.addParam("selfstreak", selfStreak.ToString());
		httpMeta.addParam("otherstreak", otherStreak.ToString());
		httpMeta.addParam("t", PvPManager.Instance.TokenInRank);
		httpMeta.addParam("powerscore", PvPManager.Instance.PowerScore.ToString());
		httpMeta.ResendDelayID = 12;
		httpMeta.ResendDelay = 1;
		httpMeta.ResendTimeoutID = 22;
		httpMeta.ResendTimeout = 15;
		httpMeta.ResendTimesMax = 10;
		requestPvP(httpMeta);
	}

	public void requestSettleRemote1(int result, int otherScore, string token, int selfStreak, int otherStreak, string gcid)
	{
		HttpMeta httpMeta = new HttpMeta("settle", false);
		httpMeta.addParam("result", result.ToString());
		httpMeta.addParam("otherscore", otherScore.ToString());
		httpMeta.addParam("token", token);
		httpMeta.addParam("selfstreak", selfStreak.ToString());
		httpMeta.addParam("otherstreak", otherStreak.ToString());
		httpMeta.addParam("t", PvPManager.Instance.TokenInRank);
		httpMeta.addParam("powerscore", PvPManager.Instance.PowerScore.ToString());
		httpMeta.ResendDelayID = 12;
		httpMeta.ResendDelay = 1;
		httpMeta.ResendTimeoutID = 22;
		httpMeta.ResendTimeout = 15;
		httpMeta.ResendTimesMax = 10;
		requestPvP(httpMeta, gcid);
	}

	private IEnumerator SimRcvSettleData()
	{
		PvPManager.Result result = PvPManager.Instance.matchResult;
		int selfStartScore = PvPManager.Instance.Score;
		int otherStartScore = PvPManager.Instance.OtherRankScore;
		int selfChangeScore = 0;
		int otherChangeScore = 0;
		int selfStreakBonus = PvPManager.Instance.SelfStreakBonus;
		int otherStreakBonus = PvPManager.Instance.OtherStreakBonus;
		PvPManager.Instance.SimCalc(result, PvPManager.Instance.Score, PvPManager.Instance.OtherRankScore, ref selfChangeScore, ref otherChangeScore, ref selfStreakBonus, ref otherStreakBonus);
		selfStartScore += selfChangeScore;
		otherStartScore += otherChangeScore;
		int energy = PvPManager.Instance.LeftTimes;
		energy--;
		int scBonus_Win = 300;
		int scBonus_Lose = 100;
		int scBonus_Draw = 70;
		int selfScBonus = 0;
		int otherScBonus = 0;
		switch (result)
		{
		case PvPManager.Result.E_WIN:
			selfScBonus = scBonus_Win;
			otherScBonus = scBonus_Lose;
			break;
		case PvPManager.Result.E_DRAW:
			selfScBonus = scBonus_Draw;
			otherScBonus = scBonus_Draw;
			break;
		case PvPManager.Result.E_LOSE:
			selfScBonus = scBonus_Lose;
			otherScBonus = scBonus_Win;
			break;
		}
		HttpMeta hm = new HttpMeta("settle", false)
		{
			RcvTable = new Hashtable
			{
				{ "rc", "2" },
				{
					"power",
					energy.ToString()
				},
				{
					"selffinalscore",
					selfStartScore.ToString()
				},
				{
					"otherfinalscore",
					otherStartScore.ToString()
				},
				{
					"selfscbonus",
					selfScBonus.ToString()
				},
				{
					"otherscbonus",
					otherScBonus.ToString()
				},
				{
					"selfstreakbonus",
					selfStreakBonus.ToString()
				},
				{
					"otherstreakbonus",
					otherStreakBonus.ToString()
				}
			}
		};
		float delay = UnityEngine.Random.Range(0f, 10f);
		MonoBehaviour.print("simulate " + delay + " seconds delay");
		yield return new EW2U4WaitForSeconds(delay); // CD-041: Unity 4.2.1 WaitForSeconds frame
		onReceive(hm);
	}

	public void requestEnergyInfo()
	{
		HttpMeta hm = new HttpMeta("get_power_info", false);
		requestPvP(hm);
	}

	public void requestRank()
	{
		Logger.log(LOG_TYPE.PvPLobby, "requestRank");
		HttpMeta httpMeta = new HttpMeta("rank", false);
		httpMeta.addParam("num", "100");
		requestPvP(httpMeta);
	}

	public void requestAddPower(string token)
	{
		HttpMeta httpMeta = new HttpMeta("add_power", false);
		httpMeta.addParam("token", token);
		requestPvP(httpMeta);
	}

	public void requestUnbind()
	{
		requestPvP(new HttpMeta("unbind", false));
	}

	public void requestRecevieScore()
	{
		requestPvP(new HttpMeta("receive_scores", false));
	}

	public void requestRankTime(bool inBg)
	{
		HttpMeta httpMeta = new HttpMeta("get_pvp_time", false);
		if (inBg)
		{
			httpMeta.InBg = true;
		}
		httpMeta.ResendDelayID = 10;
		httpMeta.ResendDelay = 1;
		httpMeta.ResendTimeoutID = 20;
		httpMeta.ResendTimeout = 30;
		httpMeta.ResendTimesMax = 10;
		requestPvP(httpMeta);
	}

	public void requestGetReward()
	{
		HttpMeta httpMeta = new HttpMeta("verify_award", false);
		httpMeta.ResendDelayID = 11;
		httpMeta.ResendDelay = 1;
		httpMeta.ResendTimeoutID = 21;
		httpMeta.ResendTimeout = 30;
		httpMeta.ResendTimesMax = 10;
		requestPvP(httpMeta);
	}

	public void requestPvPTimesReward()
	{
		HttpMeta httpMeta = new HttpMeta("verify_battle_times", false);
		httpMeta.addParam("times", PvPManager.Instance.PvPTimes + string.Empty);
		requestPvP(httpMeta);
	}

	public void RequestAllTimeReward(int index)
	{
		Logger.log(LOG_TYPE.PvPLobby, "RequestAllTimeReward " + index);
		HttpMeta httpMeta = new HttpMeta("get_alltimebonus", false);
		httpMeta.addParam("award_rank", index.ToString());
		requestPvP(httpMeta);
	}

	public void requestServerTime()
	{
		HttpMeta httpMeta = new HttpMeta("get_time", false);
		httpMeta.InBg = true;
		request(httpMeta);
	}

	private void requestPvP(HttpMeta hm)
	{
		Debug.Log("jrane: gc_id " + _gcID);
		hm.addParam("gc_id", _gcID);
		Debug.Log("jrane: mac_id " + GameManager.Instance.PlayerProfile.OpenUDID);
		hm.addParam("mac_id", GameManager.Instance.PlayerProfile.OpenUDID);
		hm.addParam("version", Version);
		request(hm);
	}

	private void requestPvP(HttpMeta hm, string gcid)
	{
		hm.addParam("gc_id", gcid);
		hm.addParam("mac_id", GameManager.Instance.PlayerProfile.OpenUDID);
		hm.addParam("version", Version);
		request(hm);
	}

	private void request(HttpMeta hm)
	{
		_queue.AddLast(hm);
		Logger.log(LOG_TYPE.PvPLobby, "http [" + hm.OP + "] added to queue");
	}

	public void onTimeUp(int id, float passTime)
	{
		if (id == 0)
		{
			if (_isSending)
			{
				_error = HttpError.time_out;
				_isSending = false;
				_isTimeOut = true;
			}
		}
		else if (_resendDict.ContainsKey(id))
		{
			request(_resendDict[id]);
		}
		else if (_waitTimeoutDict.ContainsKey(id))
		{
			AddHttpToResendDict(_waitTimeoutDict[id]);
			RemoveHttpFromWaitTimeoutDict(_waitTimeoutDict[id]);
		}
	}

	public void cancel()
	{
		_isSending = false;
	}

	private IEnumerator send(HttpMeta hm)
	{
		_lastMeta = hm;
		TimerManager.Instance.registerReal(60f, this, false);
		string text = hm.encode();
		WWWForm form = new WWWForm();
		form.AddField("data", text);
		Logger.log(LOG_TYPE.PvPLobby, "now sending http [" + hm.OP + "]");
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		WWW _currentWWW = new WWW(EW2DeadHost.Url(URL), form);   // CD-011 v2: dead Glu host -> local failure
#pragma warning restore 0618
		while (!_currentWWW.isDone && !_isTimeOut && _isSending)
		{
			yield return null;
		}
		TimerManager.Instance.removeEventReal(this);
		if (_isTimeOut || !_isSending)
		{
			_currentWWW.Dispose();
			_currentWWW = null;
			yield break;
		}
		_isSending = false;
		if (_currentWWW.error != null)
		{
			_error = HttpError.connect_error;
			Logger.log(LOG_TYPE.PvPLobby, _currentWWW.error);
		}
		else
		{
			if (hm.ResendDelayID > 0 && hm.ResendTimeoutID > 0)
			{
				if (_resendDict.ContainsKey(hm.ResendDelayID))
				{
					RemoveHttpFromResendDict(hm);
				}
				AddHttpToWaitTimeoutDict(hm);
			}
			onReceive(new HttpMeta(_currentWWW.text, true));
		}
		_currentWWW.Dispose();
		_currentWWW = null;
	}

	private void onVersionError(string method)
	{
		if (!(PvPUIController.Instance == null) && PvPManager.Instance.showBindPopup && GameManager.Instance.CurrentState == GameManager.State.HOME && !IAPManager.Instance._isPurchaseTransactionning)
		{
			PvPManager.Instance.showBindPopup = false;
			if (method == "get_info")
			{
				PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_VERSION_UPDATE"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "gotoAppStore");
			}
		}
	}

	private void gotoAppStore()
	{
		PopupManager.Instance.Close();
		Application.OpenURL(LocalizationHelper.getRateGameURL);
	}

	private void onReceive(HttpMeta hm)
	{
		Logger.log(LOG_TYPE.PvPLobby, "received http [" + hm.OP + "]");
		if (hm.Error != HttpError.none)
		{
			_error = hm.Error;
			return;
		}
		if (hm.hasKey("version_error"))
		{
			onVersionError(hm.OP);
			return;
		}
		Logger.log(LOG_TYPE.PvPLobby, "now processing http [" + hm.OP + "]");
		switch (hm.OP)
		{
		case "get_info":
			PvPManager.Instance.onRevIsBind(hm);
			break;
		case "bind_mac":
			PvPManager.Instance.onRevBindMac(hm);
			break;
		case "get_token":
			if (_waitTimeoutDict.ContainsKey(23))
			{
				RemoveHttpFromWaitTimeoutDict(_waitTimeoutDict[23]);
			}
			PvPManager.Instance.onRevToken(hm);
			break;
		case "settle":
			if (_waitTimeoutDict.ContainsKey(22))
			{
				RemoveHttpFromWaitTimeoutDict(_waitTimeoutDict[22]);
			}
			PvPManager.Instance.onRevSettle(hm);
			break;
		case "unbind":
			PvPManager.Instance.onRevUnbind(hm);
			break;
		case "rank":
			PvPManager.Instance.onRevRank(hm);
			break;
		case "receive_scores":
			PvPManager.Instance.onReciveScore(hm);
			break;
		case "add_power":
			PvPManager.Instance.onRevRequestAddPower(hm);
			break;
		case "verify_battle_times":
			PvPManager.Instance.onRevGetPvPTimesReward(hm);
			break;
		case "verify_award":
			if (_waitTimeoutDict.ContainsKey(21))
			{
				RemoveHttpFromWaitTimeoutDict(_waitTimeoutDict[21]);
			}
			break;
		case "get_power_info":
			PvPManager.Instance.onRecGetEnergyInfo(hm);
			break;
		case "get_pvp_time":
			if (_waitTimeoutDict.ContainsKey(20))
			{
				RemoveHttpFromWaitTimeoutDict(_waitTimeoutDict[20]);
			}
			PvPManager.Instance.onRevRankTime(hm);
			break;
		case "get_alltimebonus":
			PvPManager.Instance.OnRcvAllTimeReward(hm);
			break;
		case "get_time":
			GameManager.Instance.onRevServerTime(hm);
			break;
		}
		hm.reportError();
	}

	public void reportError(HttpError error)
	{
		if (_error == HttpError.none)
		{
			_error = error;
		}
	}
}
