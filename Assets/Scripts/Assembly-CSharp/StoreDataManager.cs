using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class StoreDataManager : MonoBehaviour
{
	private const string k_store_bundle_name = "056a68f";

	private const float k_connection_timeout = 10f;

	public StoreDataConfig _storeDataConfig;

	private static StoreDataManager _instance;

	public StoreIconList _iconList;

	private DateTime _lastUpdateCheck;

	public int _updateCheckPeriod = 600;

	public int _developmentUpdateCheckPeriod = 30;

	private bool _isFirstRun = true;

	private AppManager.UpdateErrorType _updateError;

	public static StoreDataManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public bool IsReady
	{
		get
		{
			return _storeDataConfig != null;
		}
	}

	private string BundleFileName
	{
		get
		{
			return "056a68f" + ((!(AppManager.Instance.BuildInfo == null)) ? ('_' + AppManager.Instance.BuildInfo.AppVersion.Replace(".", string.Empty)) : "_none");
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
		StartCoroutine(DoBackgroundLoad());
	}

	private void Start()
	{
	}

	public StoreDataList GetStoreDataListByLang()
	{
		string curSystemLang = LanguageTextManager.CurSystemLang;
		StoreDataPair[] storeDataPairTable = _storeDataConfig._StoreDataPairTable;
		foreach (StoreDataPair storeDataPair in storeDataPairTable)
		{
			if (storeDataPair.key.ToUpper().Equals(curSystemLang.ToUpper()))
			{
				return storeDataPair._storeDataList;
			}
		}
		return _storeDataConfig._globalStoreDataList;
	}

	public StoreData GetStoreData(string storeId)
	{
		StoreDataList storeDataListByLang = GetStoreDataListByLang();
		StoreData[] dataTable = storeDataListByLang._dataTable;
		foreach (StoreData storeData in dataTable)
		{
			if (storeData.Id == storeId)
			{
				return storeData;
			}
		}
		return null;
	}

	public IEnumerator DoBackgroundLoad()
	{
		while (true)
		{
			if (_isFirstRun || GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				DateTime now = DateTime.UtcNow;
				TimeSpan lastCheckPeriod = now - _lastUpdateCheck;
				if (lastCheckPeriod > TimeSpan.FromSeconds((!EW2Shipped.DebugBuild) ? _updateCheckPeriod : _developmentUpdateCheckPeriod))
				{
					_lastUpdateCheck = now;
					yield return StartCoroutine(LoadStoreData());
				}
				_isFirstRun = false;
			}
			yield return new EW2U4WaitForSeconds((!EW2Shipped.DebugBuild) ? 60f : 5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private IEnumerator LoadStoreData()
	{
		if (AppManager.Instance == null || !AppManager.Instance.BundlesEnabled)
		{
			yield break;
		}
		_storeDataConfig = null;
		string bundleUrl = AppManager.Instance.UpdateUrl + "/" + AppManager.Instance.getGroupString() + BundleFileName;
		string cacheFileName = Path.Combine(Application.temporaryCachePath, BundleFileName);
		_updateError = AppManager.UpdateErrorType.None;
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www = new WWW(EW2DeadHost.Url(bundleUrl)))   // CD-011 / public release R7: shipped Glu host answered as a dead host off-device (EW2DeadHost)
#pragma warning restore 0618
		{
			yield return StartCoroutine(WwwDone(www));
			if (_updateError != AppManager.UpdateErrorType.None)
			{
				Logger.log(LOG_TYPE.StoreData, "==== online update failed. Error = " + _updateError.ToString() + "\turl = " + bundleUrl);
			}
			else if (!string.IsNullOrEmpty(www.error))
			{
				Logger.log(LOG_TYPE.StoreData, "==== online update failed. Error = " + www.error);
			}
			else
			{
				if (www.assetBundle != null)
				{
					_storeDataConfig = EW2BundleCompat.MainAsset(www.assetBundle) as StoreDataConfig;
					FileStream fs = new FileStream(cacheFileName, FileMode.Create);
					fs.Write(www.bytes, 0, www.bytes.Length);
					fs.Flush();
					fs.Close();
					www.assetBundle.Unload(false);
					Logger.log(LOG_TYPE.StoreData, "==== online update succeeded. File saved to " + cacheFileName);
					yield break;
				}
				Logger.log(LOG_TYPE.StoreData, "==== online update failed with no reason. url = " + bundleUrl);
			}
		}
		bundleUrl = (File.Exists(cacheFileName) ? ("file://" + cacheFileName) : Path.Combine(Application.streamingAssetsPath, BundleFileName));
		_updateError = AppManager.UpdateErrorType.None;
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www2 = new WWW(bundleUrl))
#pragma warning restore 0618
		{
			yield return StartCoroutine(WwwDone(www2));
			if (_updateError != AppManager.UpdateErrorType.None)
			{
				Logger.log(LOG_TYPE.StoreData, "==== local update failed. Error = " + _updateError);
			}
			else if (!string.IsNullOrEmpty(www2.error))
			{
				Logger.log(LOG_TYPE.StoreData, "==== local update failed: Error = " + www2.error);
			}
			else if (www2.assetBundle != null)
			{
				_storeDataConfig = EW2BundleCompat.MainAsset(www2.assetBundle) as StoreDataConfig;
				www2.assetBundle.Unload(false);
				Logger.log(LOG_TYPE.StoreData, "==== local update OK.");
			}
		}
		if (_storeDataConfig == null)
		{
			Logger.logError(LOG_TYPE.StoreData, "==== error: load from cache failed.");
		}
	}

#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
	public IEnumerator WwwDone(WWW www)
#pragma warning restore 0618
	{
		Logger.log(LOG_TYPE.StoreData, "==== Loading Store data from: " + www.url);
		AppManager.CountdownTimer timer = new AppManager.CountdownTimer(10f);
		float lastProgress = -1f;
		do
		{
			if (!string.IsNullOrEmpty(www.error))
			{
				_updateError = AppManager.UpdateErrorType.ConnectionError;
				Logger.log(LOG_TYPE.StoreData, "==== download Store data error :  " + _updateError);
				yield break;
			}
			if (!Mathf.Approximately(www.progress, lastProgress))
			{
				timer.Reset();
				lastProgress = www.progress;
			}
			if (timer.Finished())
			{
				Logger.log(LOG_TYPE.StoreData, "==== update error: time out.");
				_updateError = AppManager.UpdateErrorType.ServerError;
				yield break;
			}
			yield return null;
		}
		while (!www.isDone && www.progress != 1f);
		yield return www;
	}
}
