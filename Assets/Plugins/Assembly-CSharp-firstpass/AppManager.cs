using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class AppManager : MonoBehaviour
{
	public enum UserConfirmation
	{
		None = 0,
		Accepted = 1,
		Cancelled = 2
	}

	public enum UpdateErrorType
	{
		None = 0,
		NoInternetAvailable = 1,
		ConnectionError = 2,
		ServerError = 3,
		Cancelled = 4
	}

	private struct BundleInfo
	{
		public AssetBundlesDatabase.BundleData Data;

		public AssetBundle Bundle;

		public BundleInfo(AssetBundlesDatabase.BundleData data)
		{
			Data = data;
			Bundle = null;
		}
	}

	private class VersionInfo
	{
		public string AppVersion;

		public string AssetBundlesDatabaseId;

		public string ServerOnLine;

		public int isPvPServerOnLine;

		public string groupTable;
	}

	public struct CountdownTimer
	{
		private float _startTime;

		private float _duration;

		public CountdownTimer(float seconds)
		{
			_duration = seconds;
			_startTime = Time.realtimeSinceStartup;
		}

		public void Reset()
		{
			_startTime = Time.realtimeSinceStartup;
		}

		public bool Finished()
		{
			if (Time.realtimeSinceStartup - _startTime > _duration)
			{
				return true;
			}
			return false;
		}
	}

	private static AppManager _instance;

	public static bool _isStageBuild = true;

	public static bool _appManagerExist;

	public string _firstSceneName;

	public string _updateUrlBase;

	public int _updateCheckPeriod = 3600;

	public string _developmentUpdateUrlBase;

	public string _developmentLocalS3;

	public int _developmentUpdateCheckPeriod = 30;

	public float _connectionTimeout = 30f;

	public float _connectionRetryDelay = 8f;

	public bool _allowDownloadCancel;

	public bool _forceUpdateOnFirstRun;

	public bool _autoCancelOnUpdateError = true;

	public string _appUpdateUrl;

	public bool _appUpdateRequired = true;

	public string _defaultVersionUrl = "http://bjstudio.s3.amazonaws.com/ew2/{0}/{1}/generic/{2}/version";

	private string _versionUrl = "http://bjstudio.s3.amazonaws.com/ew2/{0}/{1}/generic/{2}/version";

	private bool _useVersionUrl;

	private string _bundleS3Url = "http://bjstudio.s3.amazonaws.com/ew2/{0}";

	private string _bundleCDNUrl = "http://d2fo9k0pax5pvp.cloudfront.net/ew2/{0}";

	private bool _useS3WhenCdnFail = true;

	private bool _useBundleS3Url;

	private bool _restarted;

	private UpdateErrorType _updateErrorType;

	private bool _waitingUserConfirmation;

	private UserConfirmation _userConfirmation;

	private bool _isCancellableDownload;

	private bool _cancelDownload;

	private AssetBundlesDatabase _shippedDatabase;

	private bool _changeLevelPending;

	private string _latestDatabaseId;

	private string _lastRunDatabaseId;

	private string _latestAppVersion;

	private BuildInfo _buildInfo;

	private Dictionary<string, BundleInfo> _bundlesMap = new Dictionary<string, BundleInfo>();

	private Dictionary<string, BundleInfo> _scenesMap = new Dictionary<string, BundleInfo>();

	private Dictionary<string, BundleInfo> _assetIdMap = new Dictionary<string, BundleInfo>();

	private DateTime _lastUpdateCheck;

	private bool _downloadVersionInfoFinish;

	private VersionInfo _downloadedVersionInfo;

	public static AppManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(AppManager)) as AppManager;
			}
			return _instance;
		}
	}

	public bool IsWaitingUserConfirmation
	{
		get
		{
			return _waitingUserConfirmation;
		}
	}

	public bool CanCancelDownload
	{
		get
		{
			return _allowDownloadCancel && _isCancellableDownload;
		}
	}

	public bool RestartNeeded
	{
		get
		{
			if (!BundlesEnabled)
			{
				return false;
			}
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				return false;
			}
			return AppUpdateAvailable() || BundleUpdateAvailable();
		}
	}

	public BuildInfo BuildInfo
	{
		get
		{
			return _buildInfo;
		}
	}

	public string LatestAssetBundlesId
	{
		get
		{
			return _latestDatabaseId;
		}
	}

	public string LoadedAssetBundlesId
	{
		get
		{
			return _lastRunDatabaseId;
		}
	}

	public bool BundlesEnabled
	{
		get
		{
			if (_buildInfo == null || !_buildInfo.IsBundleBased)
			{
				return false;
			}
			return true;
		}
	}

	private string Platform
	{
		get
		{
			string empty = string.Empty;
			return "android";
		}
	}

	public bool DownloadVersionInfoFinish
	{
		get
		{
			return _downloadVersionInfoFinish;
		}
	}

	public string UpdateUrl
	{
		get
		{
			if (_useS3WhenCdnFail && _useBundleS3Url)
			{
				_updateUrlBase = string.Format(_bundleS3Url, "live");
				_developmentUpdateUrlBase = string.Format(_bundleS3Url, "stage");
			}
			string text = ((!_isStageBuild) ? _updateUrlBase : _developmentUpdateUrlBase);
			string text2 = "android";
			if (AJavaTools.Properties.IsBuildTStore())
			{
				return text + "/" + text2 + "/" + _buildInfo.BuildSubtarget.ToLower() + "/v" + _buildInfo.AppVersion + "/" + AJavaTools.Properties.GetBuildType();
			}
			if (AJavaTools.Properties.IsBuildAmazon())
			{
				return text + "/" + text2 + "/" + _buildInfo.BuildSubtarget.ToLower() + "/v" + _buildInfo.AppVersion + "/" + AJavaTools.Properties.GetBuildType();
			}
			if (AJavaTools.Properties.GetBuildLocale() != null && AJavaTools.Properties.GetBuildLocale().Length > 0)
			{
				return text + "/" + text2 + "/" + _buildInfo.BuildSubtarget.ToLower() + "/v" + _buildInfo.AppVersion + "/" + AJavaTools.Properties.GetBuildLocale();
			}
			return text + "/" + text2 + "/" + _buildInfo.BuildSubtarget.ToLower() + "/v" + _buildInfo.AppVersion;
		}
	}

	private string StreamingAssetsDirectory
	{
		get
		{
			switch (Application.platform)
			{
			case RuntimePlatform.Android:
				return Application.dataPath + "!/assets";
			case RuntimePlatform.IPhonePlayer:
				return Application.dataPath + "/Raw";
			case RuntimePlatform.OSXPlayer:
				return Application.dataPath + "/Data/StreamingAssets";
			default:
				return Application.dataPath + "/StreamingAssets";
			}
		}
	}

	private string StreamingAssetsUrl
	{
		get
		{
			switch (Application.platform)   // PORT (forced Unity 6 change): the shipped OSXWebPlayer / WindowsWebPlayer case (dataPath + "/StreamingAssets") is gone with those platforms; unreachable on PC and Android (IL_PARITY v1.1)
			{
			case RuntimePlatform.Android:
				return "jar:file://" + StreamingAssetsDirectory;
			default:
				return "file://" + StreamingAssetsDirectory;
			}
		}
	}

	public event Action NoInternetConnection;

	public event Action ServerConnectionError;

	public event Action<string, bool> AppUpdate;

	public event Action MissingFiles;

	public event Action CheckingVersion;

	public event Action<string> DownloadingDatabase;

	public event Action<AssetBundlesDatabase, List<AssetBundlesDatabase.BundleData>, int> DownloadStart;

	public event Action<int, int> DownloadProgress;

	public event Action<AssetBundlesDatabase> LoadStart;

	public event Action<int> LoadProgress;

	public event Action DownloadingStart;

	public event Action DownloadingFinish;

	public event Action LoadingStart;

	public event Action LoadingFinish;

	public event Action DownloadingVersionStart;

	public event Action<string> DownloadingVersionEnd;

	public event Action DownloadingBundleStart;

	public event Action<string, string> DownloadingBundleEnd;

	public event Action<string> LogoutMem;

	private void OnDestroy()
	{
	}

	public void RequestConfirmation()
	{
		_waitingUserConfirmation = true;
	}

	public void Confirm(UserConfirmation confirmation)
	{
		_waitingUserConfirmation = false;
		_userConfirmation = confirmation;
	}

	public void CancelDownload()
	{
		if (CanCancelDownload)
		{
			_cancelDownload = true;
		}
	}

	public void RestartIfNeeded()
	{
		if (RestartNeeded && UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != 0)
		{
			RestartApplication();
		}
	}

	public void Restart()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != 0)
		{
			RestartApplication();
		}
	}

	public string GetBuildNumber()
	{
		if (BundlesEnabled)
		{
			return _buildInfo.BuildNumber;
		}
		return string.Empty;
	}

	private void Awake()
	{
		if (_appManagerExist)
		{
			Debug.Log("destroy new AppManager");
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Screen.sleepTimeout = -1;
		_appManagerExist = true;
		EW2U4DontDestroy.Apply(base.gameObject);
		_buildInfo = Resources.Load("BuildInfo") as BuildInfo;
		_shippedDatabase = Resources.Load("AssetBundlesDatabase") as AssetBundlesDatabase;
		if (_buildInfo != null)
		{
			Console_WriteLine(">>>> Build Information <<<<");
			Console_WriteLine("   App Version: " + _buildInfo.AppVersion);
			Console_WriteLine("  Build Number: " + _buildInfo.BuildNumber);
			Console_WriteLine("    Build Date: " + _buildInfo.BuildDate);
			Console_WriteLine("  Bundle Based: " + _buildInfo.IsBundleBased);
			Console_WriteLine("    Shipped Id: " + ((!(_shippedDatabase != null)) ? "(null)" : _shippedDatabase.Id));
			Console_WriteLine("   Development: " + EW2Shipped.DebugBuild);
			Console_WriteLine(" Unity Version: " + Application.unityVersion);
			Console_WriteLine(" Is Stage Build: " + _buildInfo.IsStageBuild);
			AssetId.CurrentResolver = AssetIdResolver;
			_isStageBuild = _buildInfo.IsStageBuild;
		}
		else
		{
			_isStageBuild = EW2Shipped.DebugBuild;
		}
		if (_buildInfo != null)
		{
			string arg = ((!_isStageBuild) ? "live" : "stage");
			string arg2 = "v" + _buildInfo.AppVersion;
			_defaultVersionUrl = string.Format(_defaultVersionUrl, arg, Platform, arg2);
			_useVersionUrl = PlayerPrefs.GetInt("_useVersionUrl", _useVersionUrl ? 1 : 0) == 1;
			_versionUrl = PlayerPrefs.GetString("_versionUrl", _versionUrl);
			_versionUrl = string.Format(_versionUrl, arg, Platform, arg2);
			_useS3WhenCdnFail = PlayerPrefs.GetInt("_useS3WhenCdnFail", _useS3WhenCdnFail ? 1 : 0) == 1;
			_bundleS3Url = PlayerPrefs.GetString("_bundleS3Url", _bundleS3Url);
			_bundleCDNUrl = PlayerPrefs.GetString("_bundleCDNUrl", _bundleCDNUrl);
			if (_useS3WhenCdnFail)
			{
				_updateUrlBase = string.Format(_bundleCDNUrl, "live");
				_developmentUpdateUrlBase = string.Format(_bundleCDNUrl, "stage");
			}
			Console_WriteLine("_versionUrl: " + _versionUrl);
			Console_WriteLine("_useVersionUrl: " + _useVersionUrl);
			Console_WriteLine("_bundleS3Url: " + _bundleS3Url);
			Console_WriteLine("_bundleCDNUrl: " + _bundleCDNUrl);
			Console_WriteLine("_useS3WhenCdnFail: " + _useS3WhenCdnFail);
			Console_WriteLine("_updateUrlBase: " + _updateUrlBase);
			Console_WriteLine("_developmentUpdateUrlBase: " + _developmentUpdateUrlBase);
		}
		if (_isStageBuild && PlayerPrefs.GetInt("_stageS3", 1) != 1)
		{
			_developmentUpdateUrlBase = _developmentLocalS3;
			Console_WriteLine("_developmentUpdateUrlBase: " + _developmentUpdateUrlBase);
		}
	}

	private void OnGUI()
	{
		if (!(_buildInfo != null) || !_isStageBuild)
		{
			return;
		}
		Rect rect = new Rect(5f, Screen.height - 20, Screen.width / 2, 20f);
		GUILabelShadow(rect, "v" + _buildInfo.AppVersion + " (" + _buildInfo.BuildNumber + ")  " + ((!_buildInfo.IsBundleBased) ? string.Empty : _lastRunDatabaseId));
		if (_buildInfo.IsBundleBased && _latestAppVersion != null && _latestDatabaseId != null)
		{
			rect.y -= 20f;
			if (AppUpdateAvailable() || BundleUpdateAvailable())
			{
				GUILabelShadow(rect, "Upd: v" + _latestAppVersion + "  " + _latestDatabaseId);
			}
		}
	}

	private void GUILabelShadow(Rect rect, string text)
	{
		rect.x += 1f;
		rect.y += 1f;
		GUI.color = Color.black;
		GUI.Label(rect, text);
		rect.x -= 1f;
		rect.y -= 1f;
		GUI.color = Color.white;
		GUI.Label(rect, text);
	}

	private IEnumerator Start()
	{
		bool newBuildNumber = false;
		if (_buildInfo != null)
		{
			string storedBuildNumber = PlayerPrefs.GetString("BuildNumber", "-1");
			if (_buildInfo.BuildNumber != storedBuildNumber)
			{
				Console_WriteLine("Build number changed from " + storedBuildNumber + " to " + _buildInfo.BuildNumber);
				PlayerPrefs.SetString("BuildNumber", _buildInfo.BuildNumber);
				PlayerPrefs.DeleteKey("LatestAppVersion");
				PlayerPrefs.DeleteKey("LatestAssetBundleDatabaseId");
				PlayerPrefs.DeleteKey("LastRunAssetBundleDatabaseId");
				PlayerPrefs.Save();
				newBuildNumber = true;
			}
		}
		if (BundlesEnabled)
		{
			Debug.Log("Android: DeleteCache130" + PlayerPrefs.GetInt("DeleteCache130"));
			if (PlayerPrefs.GetInt("DeleteCache130") != 1)
			{
				Debug.Log("Android: Cache130 not exist");
				Debug.Log("Android: Locale" + AJavaTools.Properties.GetBuildLocale());
				Debug.Log("Android: VersionCode" + AJavaTools.GameInfo.GetVersionCode());
				if ((AJavaTools.Properties.GetBuildLocale().Equals("ja") || AJavaTools.Properties.GetBuildLocale().Equals("zh")) && AJavaTools.GameInfo.GetVersionCode() == 131)
				{
					Debug.Log("Android: Resetting the cache");
					Caching.ClearCache();
					CleanDirectory(CachingUtils.CacheDirectory);
					PlayerPrefs.SetInt("DeleteCache130", 1);
					PlayerPrefs.Save();
				}
			}
			_lastRunDatabaseId = PlayerPrefs.GetString("LastRunAssetBundleDatabaseId", _shippedDatabase.Id);
			_latestDatabaseId = PlayerPrefs.GetString("LatestAssetBundleDatabaseId", _lastRunDatabaseId);
			_latestAppVersion = PlayerPrefs.GetString("LatestAppVersion", _buildInfo.AppVersion);
			string str = PlayerPrefs.GetString("LastUpdateCheck", DateTime.UtcNow.Ticks.ToString());
			_lastUpdateCheck = new DateTime(long.Parse(str));
			Console_WriteLine(">> Update Information <<");
			Console_WriteLine("        Last Run Id: " + _lastRunDatabaseId);
			Console_WriteLine("          Latest Id: " + _latestDatabaseId);
			Console_WriteLine(" Latest App Version: " + _latestAppVersion);
			Console_WriteLine("  Last Update Check: " + _lastUpdateCheck);
		}
		yield return null;
		if (!BundlesEnabled)
		{
			yield return StartCoroutine(DoLoadFirstScene());
			yield break;
		}
		if (_forceUpdateOnFirstRun && newBuildNumber)
		{
			yield return StartCoroutine(DoRequiredUpdate());
		}
		yield return StartCoroutine(DoLoad());
		StartCoroutine(DoBackgroundCheckVersion());
	}

	private IEnumerator DoRequiredUpdate()
	{
		_isCancellableDownload = false;
		yield return StartCoroutine(DoUserAwareDownload(() => DoCheckVersion(true)));
		if (AppUpdateAvailable())
		{
			yield return StartCoroutine(DoRequiredAppUpdate());
		}
		yield return StartCoroutine(DoUserAwareDownload(() => DoDownloadBundles(_latestDatabaseId)));
	}

	private bool HasConnectionError()
	{
		if (_updateErrorType == UpdateErrorType.ConnectionError)
		{
			return true;
		}
		if (_updateErrorType == UpdateErrorType.NoInternetAvailable)
		{
			return true;
		}
		if (_updateErrorType == UpdateErrorType.ServerError)
		{
			return true;
		}
		return false;
	}

	private IEnumerator DoUserAwareDownload(Func<IEnumerator> download)
	{
		int retryTimes = 0;
		do
		{
			yield return StartCoroutine(download());
			if (_autoCancelOnUpdateError && _isCancellableDownload && HasConnectionError())
			{
				ThrowUpdateError(UpdateErrorType.Cancelled);
				break;
			}
			switch (_updateErrorType)
			{
			case UpdateErrorType.NoInternetAvailable:
				if (this.NoInternetConnection != null)
				{
					this.NoInternetConnection();
				}
				if (_waitingUserConfirmation)
				{
					yield return StartCoroutine(DoWaitForUserConfirmation());
				}
				yield return new EW2U4WaitForSeconds(_connectionRetryDelay); // CD-041: Unity 4.2.1 WaitForSeconds frame
				yield break;
			case UpdateErrorType.ConnectionError:
			case UpdateErrorType.ServerError:
				if (this.ServerConnectionError != null)
				{
					this.ServerConnectionError();
				}
				if (_waitingUserConfirmation)
				{
					yield return StartCoroutine(DoWaitForUserConfirmation());
				}
				yield return new EW2U4WaitForSeconds(_connectionRetryDelay); // CD-041: Unity 4.2.1 WaitForSeconds frame
				break;
			case UpdateErrorType.Cancelled:
				yield break;
			}
			retryTimes++;
		}
		while (retryTimes < 3 && _updateErrorType != UpdateErrorType.None);
	}

	private IEnumerator DoRequiredAppUpdate()
	{
		while (true)
		{
			yield return StartCoroutine(DoConfirmAppUpdate(true));
		}
	}

	private IEnumerator DoConfirmAppUpdate(bool required)
	{
		_userConfirmation = UserConfirmation.None;
		if (this.AppUpdate != null)
		{
			this.AppUpdate(_latestAppVersion, required);
		}
		if (_waitingUserConfirmation)
		{
			yield return StartCoroutine(DoWaitForUserConfirmation());
		}
		if (required || _userConfirmation == UserConfirmation.Accepted)
		{
			Console_WriteLine("Launching update url...");
			Application.OpenURL(_appUpdateUrl);
			StartCoroutine(CoQuit());
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private IEnumerator DoWaitForUserConfirmation()
	{
		while (_waitingUserConfirmation)
		{
			yield return null;
		}
	}

	private void EW2_OnLevelWasLoaded(int level) // CD-035: sent by EW2U4LevelLoaded in Unity 4.2.1 order
	{
		if (level == 0 && _restarted)
		{
			_restarted = false;
			if (!BundlesEnabled)
			{
				StartCoroutine(DoLoadFirstScene());
			}
			else
			{
				StartCoroutine(DoLoad());
			}
		}
	}

	private IEnumerator DoLoad()
	{
		yield return null;
		UnloadBundles();
		yield return Resources.UnloadUnusedAssets();
		_isCancellableDownload = true;
		yield return StartCoroutine(DoUserAwareDownload(() => DoCheckVersion(true)));
		yield return null;
		if (Application.internetReachability != NetworkReachability.NotReachable && AppUpdateAvailable())
		{
			if (_appUpdateRequired)
			{
				yield return StartCoroutine(DoRequiredAppUpdate());
			}
			else
			{
				yield return StartCoroutine(DoConfirmAppUpdate(false));
			}
		}
		string databaseIdToLoad = _latestDatabaseId;
		if (!IsDatabaseCached(databaseIdToLoad))
		{
			_isCancellableDownload = true;
			yield return StartCoroutine(DoUserAwareDownload(() => DoDownloadBundles(databaseIdToLoad)));
			if (_updateErrorType == UpdateErrorType.Cancelled)
			{
				databaseIdToLoad = _lastRunDatabaseId;
				if (!IsDatabaseCached(databaseIdToLoad))
				{
					if (this.MissingFiles != null)
					{
						this.MissingFiles();
					}
					if (_waitingUserConfirmation)
					{
						yield return StartCoroutine(DoWaitForUserConfirmation());
					}
					yield return StartCoroutine(DoRequiredUpdate());
				}
			}
		}
		yield return StartCoroutine(DoLoadBundles(databaseIdToLoad));
		_lastRunDatabaseId = databaseIdToLoad;
		PlayerPrefs.SetString("LastRunAssetBundleDatabaseId", databaseIdToLoad);
		PlayerPrefs.Save();
		yield return StartCoroutine(DoLoadFirstScene());
	}

	private IEnumerator DoDownloadBundles(string databaseId)
	{
		ResetUpdateError();
		Console_WriteLine("Downloading database " + databaseId + "...");
		if (this.DownloadingStart != null)
		{
			this.DownloadingStart();
		}
		if (this.DownloadingBundleStart != null)
		{
			this.DownloadingBundleStart();
		}
		if (this.DownloadingDatabase != null)
		{
			this.DownloadingDatabase(databaseId);
		}
		AssetBundlesDatabase database = _shippedDatabase;
		if (databaseId != _shippedDatabase.Id)
		{
			if (!Caching.IsVersionCached("index", new UnityEngine.Hash128(0u, 0u, 0u, unchecked((uint)(CachingUtils.GetVersionFromId(databaseId))))) && Application.internetReachability == NetworkReachability.NotReachable)   // CD-052 (p6_api_migrate.py): Unity 6 IsVersionCached takes a Hash128; the shipped int version is its last word
			{
				ThrowUpdateError(UpdateErrorType.NoInternetAvailable);
				yield break;
			}
			int version = CachingUtils.GetVersionFromId(databaseId);
			do
			{
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
				using (WWW www = WWW.LoadFromCacheOrDownload(UpdateUrl + "/" + databaseId + "/index", version))
#pragma warning restore 0618
				{
					yield return StartCoroutine(WwwDone(www));
					if (WwwHasBundleError(www))
					{
						if (!_useS3WhenCdnFail)
						{
							if (this.DownloadingBundleEnd != null)
							{
								this.DownloadingBundleEnd("fail", "cdn");
							}
							yield break;
						}
						if (_useBundleS3Url)
						{
							Console_WriteLine("download fail from s3: " + databaseId + "/index");
							if (this.DownloadingBundleEnd != null)
							{
								this.DownloadingBundleEnd("fail", "s3");
							}
							yield break;
						}
						ResetUpdateError();
						_useBundleS3Url = true;
						Console_WriteLine("change to s3, because download fail: " + databaseId + "/index");
					}
					else
					{
						database = EW2BundleCompat.MainAsset(www.assetBundle) as AssetBundlesDatabase;
						www.assetBundle.Unload(false);
					}
				}
			}
			while (!Caching.IsVersionCached("index", new UnityEngine.Hash128(0u, 0u, 0u, unchecked((uint)(version)))));   // CD-052 (p6_api_migrate.py): Unity 6 IsVersionCached takes a Hash128; the shipped int version is its last word
		}
		else
		{
			database = _shippedDatabase;
		}
		int totalDownloadSize = 0;
		List<AssetBundlesDatabase.BundleData> bundlesToDownload = new List<AssetBundlesDatabase.BundleData>();
		foreach (AssetBundlesDatabase.BundleData bundleData in EnumerateUncachedBundles(database))
		{
			totalDownloadSize += bundleData.Size;
			bundlesToDownload.Add(bundleData);
		}
		if (bundlesToDownload.Count == 0)
		{
			yield break;
		}
		if (this.DownloadStart != null)
		{
			this.DownloadStart(database, bundlesToDownload, totalDownloadSize);
		}
		int totalDownloadedBytes = 0;
		if (bundlesToDownload.Count > 0)
		{
			Console_WriteLine("Will download " + bundlesToDownload.Count + " bundles, with a total of " + totalDownloadSize + " bytes");
			string url = UpdateUrl + "/" + databaseId + "/";
			int i = 0;
			while (i < bundlesToDownload.Count)
			{
				AssetBundlesDatabase.BundleData bundleData2 = bundlesToDownload.ElementAt(i);
				Console_WriteLine("Downloading bundle " + bundleData2.Name + "...");
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
				using (WWW www2 = WWW.LoadFromCacheOrDownload(url + bundleData2.Filename, CachingUtils.GetVersionFromHash(bundleData2.Hash)))
#pragma warning restore 0618
				{
					int previousDownloadedBytes = totalDownloadedBytes;
					yield return StartCoroutine(WwwDone(www2, delegate
					{
						totalDownloadedBytes = previousDownloadedBytes + (int)(www2.progress * (float)bundleData2.Size);
						if (this.DownloadProgress != null)
						{
							this.DownloadProgress(bundlesToDownload.IndexOf(bundleData2), totalDownloadedBytes);
						}
					}));
					if (WwwHasBundleError(www2))
					{
						if (_useS3WhenCdnFail)
						{
							if (_useBundleS3Url)
							{
								Console_WriteLine("download fail from s3: " + bundleData2.Filename);
								if (this.DownloadingBundleEnd != null)
								{
									this.DownloadingBundleEnd("fail", "s3");
								}
								RemoveCache(bundleData2.CacheName);
								yield break;
							}
							ResetUpdateError();
							_useBundleS3Url = true;
							url = UpdateUrl + "/" + databaseId + "/";
							Console_WriteLine("change to s3, because download fail: " + bundleData2.Filename);
							Console_WriteLine("url: " + url);
							continue;
						}
						if (this.DownloadingBundleEnd != null)
						{
							this.DownloadingBundleEnd("fail", "cdn");
						}
						RemoveCache(bundleData2.CacheName);
						yield break;
					}
					www2.assetBundle.Unload(false);
					totalDownloadedBytes = previousDownloadedBytes + bundleData2.Size;
				}
				i++;
			}
		}
		Console_WriteLine("Database downloaded");
		if (this.DownloadingBundleEnd != null)
		{
			this.DownloadingBundleEnd("success", (!_useBundleS3Url) ? "cdn" : "s3");
		}
		if (this.DownloadingFinish != null)
		{
			this.DownloadingFinish();
		}
	}

	public IEnumerator DoLoadOneBundle(string bundleId)
	{
		AssetBundlesDatabase database = LoadAssetBundlesDatabaseFromId(_lastRunDatabaseId);
		AssetBundlesDatabase.BundleData bundleData = null;
		foreach (AssetBundlesDatabase.BundleData bData in database.Bundles)
		{
			if (bData.Name == bundleId)
			{
				bundleData = bData;
				break;
			}
		}
		if (bundleData == null)
		{
			yield break;
		}
		BundleInfo bundleInfo = new BundleInfo(bundleData);
		int version = CachingUtils.GetVersionFromHash(bundleData.Hash);
		string url = string.Concat(str2: _latestDatabaseId, str0: UpdateUrl, str1: "/", str3: "/");
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www = WWW.LoadFromCacheOrDownload(url + bundleData.Filename, version))
#pragma warning restore 0618
		{
			yield return www;
			bundleInfo.Bundle = www.assetBundle;
		}
		string[] sceneNames = bundleData.SceneNames;
		foreach (string sceneName in sceneNames)
		{
			_scenesMap.Add(sceneName, bundleInfo);
		}
		foreach (string assetId in bundleData.AssetsIds)
		{
			_assetIdMap[assetId] = bundleInfo;
		}
		_bundlesMap.Add(bundleData.Name, bundleInfo);
	}

	public void UnloadOneBundle(string bundleId, bool unloadAll)
	{
		if (!_bundlesMap.ContainsKey(bundleId))
		{
			return;
		}
		BundleInfo bundleInfo = _bundlesMap[bundleId];
		if (!(bundleInfo.Bundle != null))
		{
			return;
		}
		AssetBundlesDatabase.BundleData data = bundleInfo.Data;
		string[] sceneNames = data.SceneNames;
		foreach (string key in sceneNames)
		{
			if (bundleInfo.Bundle == _scenesMap[key].Bundle)
			{
				_scenesMap.Remove(key);
			}
		}
		foreach (string assetsId in data.AssetsIds)
		{
			_assetIdMap.Remove(assetsId);
		}
		_bundlesMap.Remove(bundleId);
		bundleInfo.Bundle.Unload(unloadAll);
		bundleInfo.Bundle = null;
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	private IEnumerator DoLoadBundles(string databaseId)
	{
		Console_WriteLine("Loading database " + databaseId + "...");
		if (this.LoadingStart != null)
		{
			this.LoadingStart();
		}
		AssetBundlesDatabase database = LoadAssetBundlesDatabaseFromId(databaseId);
		if (this.LoadStart != null)
		{
			this.LoadStart(database);
		}
		Console.WriteLine("==== Current language: " + LanguageTextManager.CurSystemLang);
		float lastYieldTime = Time.realtimeSinceStartup;
		if (PlayerPrefs.GetInt("unity_version") != 5)
		{
			PlayerPrefs.SetInt("unity_version", 5);
			PlayerPrefs.Save();
			Caching.ClearCache();
		}
		foreach (AssetBundlesDatabase.BundleData bundleData in database.Bundles)
		{
			BundleInfo bundleInfo = new BundleInfo(bundleData);
			if (bundleData.Name.ToLower().StartsWith("font_") && !bundleData.Name.ToLower().StartsWith("font_common"))
			{
				string lang = LanguageTextManager.CurSystemLang;
				string font = "font_" + lang;
				if (font.ToLower() != bundleData.Name.ToLower())
				{
					Console.WriteLine("\t\t==== Loading language pack skipped: " + bundleData.Name);
					continue;
				}
			}
			Console_WriteLine("Loading bundle " + bundleData.Name + "...");
			string url = UpdateUrl + "/" + databaseId + "/";
			int version = CachingUtils.GetVersionFromHash(bundleData.Hash);
			if (!Caching.IsVersionCached(bundleData.Filename, new UnityEngine.Hash128(0u, 0u, 0u, unchecked((uint)(version)))) && IsBundleInShippedDatabase(bundleData.Name, version))   // CD-052 (p6_api_migrate.py): Unity 6 IsVersionCached takes a Hash128; the shipped int version is its last word
			{
				if (_buildInfo.BundlesCacheIncluded)
				{
					Console_WriteLine("Caching " + bundleData.Name);
					CopyToCache(_shippedDatabase[bundleData.Name].CacheName);
				}
				else
				{
					Console_WriteLine("Caching decompressing " + bundleData.Name);
					url = StreamingAssetsUrl + "/Bundles/";
				}
			}
			if (this.LoadProgress != null)
			{
				this.LoadProgress(database.Bundles.IndexOf(bundleData));
			}
			if (Glu.EngineCompat.EW2BundleInPlace.Enabled && IsBundleInShippedDatabase(bundleData.Name, version))   // CD-071: Android reads the APK's bundle in place
			{
				string inPlace = Glu.EngineCompat.EW2BundleInPlace.PathOf(bundleData.Filename);
				AssetBundleCreateRequest req = AssetBundle.LoadFromFileAsync(inPlace);
				yield return req;
				lastYieldTime = Time.realtimeSinceStartup;
				bundleInfo.Bundle = Glu.EngineCompat.EW2BundleInPlace.Check(req.assetBundle, inPlace);
			}
			else
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			using (WWW www = WWW.LoadFromCacheOrDownload(url + bundleData.Filename, version))
#pragma warning restore 0618
			{
				yield return www;
				lastYieldTime = Time.realtimeSinceStartup;
				bundleInfo.Bundle = www.assetBundle;
			}
			string[] sceneNames = bundleData.SceneNames;
			foreach (string sceneName in sceneNames)
			{
				_scenesMap.Add(sceneName, bundleInfo);
			}
			foreach (string assetId in bundleData.AssetsIds)
			{
				_assetIdMap[assetId] = bundleInfo;
			}
			_bundlesMap.Add(bundleData.Name, bundleInfo);
			if (Time.realtimeSinceStartup - lastYieldTime > 0.2f)
			{
				yield return null;
				lastYieldTime = Time.realtimeSinceStartup;
			}
		}
		Console_WriteLine("Database loaded");
		if (this.LoadingFinish != null)
		{
			this.LoadingFinish();
		}
	}

	private void UnloadBundles()
	{
		foreach (BundleInfo value in _bundlesMap.Values)
		{
			value.Bundle.Unload(true);
		}
		_bundlesMap.Clear();
		_assetIdMap.Clear();
		_scenesMap.Clear();
	}

	private IEnumerable<AssetBundlesDatabase.BundleData> EnumerateUncachedBundles(AssetBundlesDatabase database)
	{
		foreach (AssetBundlesDatabase.BundleData bundleData in database.Bundles)
		{
			int version = CachingUtils.GetVersionFromHash(bundleData.Hash);
			if (!Caching.IsVersionCached(bundleData.Filename, new UnityEngine.Hash128(0u, 0u, 0u, unchecked((uint)(version)))) && !IsBundleInShippedDatabase(bundleData.Name, version))   // CD-052 (p6_api_migrate.py): Unity 6 IsVersionCached takes a Hash128; the shipped int version is its last word
			{
				yield return bundleData;
			}
		}
	}

	private AssetBundlesDatabase LoadAssetBundlesDatabaseFromId(string databaseId)
	{
		if (databaseId == _shippedDatabase.Id)
		{
			return _shippedDatabase;
		}
		int versionFromId = CachingUtils.GetVersionFromId(databaseId);
		if (!Caching.IsVersionCached("index", new UnityEngine.Hash128(0u, 0u, 0u, unchecked((uint)(versionFromId)))))   // CD-052 (p6_api_migrate.py): Unity 6 IsVersionCached takes a Hash128; the shipped int version is its last word
		{
			return null;
		}
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW wWW = WWW.LoadFromCacheOrDownload("index", versionFromId))
#pragma warning restore 0618
		{
			AssetBundlesDatabase result = EW2BundleCompat.MainAsset(wWW.assetBundle) as AssetBundlesDatabase;
			wWW.assetBundle.Unload(false);
			return result;
		}
	}

	private bool IsDatabaseCached(string databaseId)
	{
		AssetBundlesDatabase assetBundlesDatabase = LoadAssetBundlesDatabaseFromId(databaseId);
		if (assetBundlesDatabase == null)
		{
			return false;
		}
		return !EnumerateUncachedBundles(assetBundlesDatabase).Any();
	}

	private bool IsBundleInShippedDatabase(string name, int version)
	{
		if (!_buildInfo.BundlesIncluded && !_buildInfo.BundlesCacheIncluded)
		{
			return false;
		}
		if (_shippedDatabase[name] != null)
		{
			int versionFromHash = CachingUtils.GetVersionFromHash(_shippedDatabase[name].Hash);
			if (version == versionFromHash)
			{
				return true;
			}
		}
		return false;
	}

	private void RemoveCache(string cacheName)
	{
		string path = CachingUtils.GetCacheDirectory(_buildInfo.CompanyName, _buildInfo.ProductName) + "/" + cacheName;
		CleanDirectory(path);
		Console_WriteLine("RemoveCache :" + cacheName);
	}

	private void CopyToCache(string cacheName)
	{
		string text = StreamingAssetsDirectory + "/BundlesCache/" + cacheName;
		string text2 = CachingUtils.GetCacheDirectory(_buildInfo.CompanyName, _buildInfo.ProductName) + "/" + cacheName;
		Directory.CreateDirectory(text2);
		string[] files = Directory.GetFiles(text);
		foreach (string text3 in files)
		{
			File.Copy(text3, text3.Replace(text, text2), true);
		}
	}

	private IEnumerator DoLoadFirstScene()
	{
		Console_WriteLine("Loading scene " + _firstSceneName + "...");
		yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_firstSceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
	}

	private IEnumerator DoBackgroundCheckVersion()
	{
		while (true)
		{
			DateTime now = DateTime.UtcNow;
			TimeSpan lastCheckPeriod = now - _lastUpdateCheck;
			if (lastCheckPeriod > TimeSpan.FromSeconds((!EW2Shipped.DebugBuild) ? _updateCheckPeriod : _developmentUpdateCheckPeriod) && !AppUpdateAvailable() && !BundleUpdateAvailable() && Application.internetReachability != NetworkReachability.NotReachable)
			{
				_lastUpdateCheck = now;
				yield return StartCoroutine(DoCheckVersion(false));
			}
			yield return new EW2U4WaitForSeconds((!EW2Shipped.DebugBuild) ? 60f : 5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	public string getGroupString()
	{
		if (PlayerPrefs.HasKey("groupID"))
		{
			string text = "AAAAAAAAAA";
			if (PlayerPrefs.HasKey("groupTable"))
			{
				text = PlayerPrefs.GetString("groupTable");
			}
			return text[PlayerPrefs.GetInt("groupID")] + "/";
		}
		return string.Empty;
	}

	private IEnumerator DoCheckVersion(bool notify)
	{
		Console_WriteLine("Checking version...");
		if (notify && this.CheckingVersion != null)
		{
			this.CheckingVersion();
		}
		yield return StartCoroutine(DownloadVersionInfo());
		if (_downloadedVersionInfo == null)
		{
			yield break;
		}
		_latestAppVersion = _downloadedVersionInfo.AppVersion;
		PlayerPrefs.SetString("LatestAppVersion", _latestAppVersion);
		_latestDatabaseId = _downloadedVersionInfo.AssetBundlesDatabaseId;
		PlayerPrefs.SetString("LatestAssetBundleDatabaseId", _latestDatabaseId);
		PlayerPrefs.SetString("isServerOnLine", _downloadedVersionInfo.ServerOnLine);
		PlayerPrefs.SetInt("isPvPServerOnLine", _downloadedVersionInfo.isPvPServerOnLine);
		PlayerPrefs.SetString("groupTable", _downloadedVersionInfo.groupTable);
		if (LanguageTextManager.CurrentLang == "zh-Hans")
		{
			if (!PlayerPrefs.HasKey("groupID"))
			{
				PlayerPrefs.SetInt("groupID", UnityEngine.Random.Range(0, 10));
			}
		}
		else
		{
			PlayerPrefs.DeleteKey("groupID");
		}
		PlayerPrefs.Save();
		if (_downloadedVersionInfo.AppVersion != _buildInfo.AppVersion)
		{
			Console_WriteLine("New application version available: " + _downloadedVersionInfo.AppVersion);
		}
		else if (_downloadedVersionInfo.AssetBundlesDatabaseId != _lastRunDatabaseId)
		{
			Console_WriteLine("New bundles version available: " + _downloadedVersionInfo.AssetBundlesDatabaseId);
		}
		else
		{
			Console_WriteLine("No new version available");
		}
	}

	public void ForceDownloadVersionInfo()
	{
		_downloadVersionInfoFinish = false;
		StartCoroutine(DoForceDownloadVersionInfo());
	}

	public IEnumerator DoForceDownloadVersionInfo()
	{
		yield return StartCoroutine(DoCheckVersion(false));
		_downloadVersionInfoFinish = true;
	}

	public bool IsVersionDownloadSuccess()
	{
		if (_downloadedVersionInfo == null)
		{
			return false;
		}
		return true;
	}

	private IEnumerator DownloadTest_VersionInfo()
	{
		yield return new EW2U4WaitForSeconds(2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		ResetUpdateError();
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			ThrowUpdateError(UpdateErrorType.NoInternetAvailable);
			StartCoroutine(CoQuit());
			yield break;
		}
		string version_url = _developmentUpdateUrlBase + "/LanguageTestVersion";
		Console_WriteLine("testversion_url: " + version_url);
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www = new WWW(EW2DeadHost.Url(version_url)))   // CD-011 / public release R7: shipped Glu host answered as a dead host off-device (EW2DeadHost)
#pragma warning restore 0618
		{
			www.threadPriority = ThreadPriority.BelowNormal;
			yield return StartCoroutine(WwwDone(www));
			if (_updateErrorType != UpdateErrorType.None)
			{
				Console_WriteLine("testVersion error (_updateErrorType != UpdateErrorType.None)" + version_url);
				StartCoroutine(CoQuit());
				yield break;
			}
			if (!string.IsNullOrEmpty(www.error))
			{
				ThrowUpdateError(UpdateErrorType.ConnectionError);
				Console_WriteLine("testVersion error (!string.IsNullOrEmpty(www.error))" + version_url);
				StartCoroutine(CoQuit());
				yield break;
			}
			Console_WriteLine("www.text: [" + www.text + "]");
			_downloadedVersionInfo = ReadTest_VersionInfo(www.text);
			if (_downloadedVersionInfo == null)
			{
				ThrowUpdateError(UpdateErrorType.ServerError);
				Console_WriteLine("testVersion error (_downloadedVersionInfo == null)" + version_url);
				StartCoroutine(CoQuit());
			}
		}
	}

	private IEnumerator DownloadVersionInfo()
	{
		ResetUpdateError();
		_downloadedVersionInfo = null;
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			ThrowUpdateError(UpdateErrorType.NoInternetAvailable);
			yield break;
		}
		string version_url = UpdateUrl + "/version";
		Console_WriteLine("version_url: " + version_url);
		if (this.DownloadingVersionStart != null)
		{
			this.DownloadingVersionStart();
		}
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www = new WWW(EW2DeadHost.Url(version_url)))   // CD-011 / public release R7: shipped Glu host answered as a dead host off-device (EW2DeadHost)
#pragma warning restore 0618
		{
			www.threadPriority = ThreadPriority.BelowNormal;
			yield return StartCoroutine(WwwDone(www));
			if (_updateErrorType != UpdateErrorType.None)
			{
				if (this.DownloadingVersionEnd != null)
				{
					this.DownloadingVersionEnd("fail");
				}
				yield break;
			}
			if (!string.IsNullOrEmpty(www.error))
			{
				ThrowUpdateError(UpdateErrorType.ConnectionError);
				if (this.DownloadingVersionEnd != null)
				{
					this.DownloadingVersionEnd("fail");
				}
				yield break;
			}
			if (this.DownloadingVersionEnd != null)
			{
				this.DownloadingVersionEnd("success");
			}
			Console_WriteLine("www.text: [" + www.text + "]");
			_downloadedVersionInfo = ReadVersionInfo(www.text);
			if (_downloadedVersionInfo == null)
			{
				ThrowUpdateError(UpdateErrorType.ServerError);
			}
		}
	}

	[ContextMenu("RestartApplication")]
	public void RestartApplication()
	{
		Console_WriteLine("Restarting application...");
		if (AppUpdateAvailable())
		{
			Console_WriteLine("Launching update url... [" + _appUpdateUrl + "]");
			Application.OpenURL(_appUpdateUrl);
		}
		StartCoroutine(CoQuit());
	}

	private IEnumerator CoQuit()
	{
		yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Application.Quit();
	}

	private void Update()
	{
		if (_changeLevelPending)
		{
			_changeLevelPending = false;
			_restarted = true;
			UnityEngine.SceneManagement.SceneManager.LoadScene(0, UnityEngine.SceneManagement.LoadSceneMode.Single);
		}
	}

	private static void CleanDirectory(string path)
	{
		if (Directory.Exists(path))
		{
			string[] files = Directory.GetFiles(path);
			foreach (string path2 in files)
			{
				File.Delete(path2);
			}
			string[] directories = Directory.GetDirectories(path);
			foreach (string text in directories)
			{
			}
		}
	}

	private VersionInfo ReadTest_VersionInfo(string data)
	{
		VersionInfo versionInfo = new VersionInfo();
		using (StringReader stringReader = new StringReader(data))
		{
			if (stringReader.ReadLine() != "Version")
			{
				Console_WriteLine("(Test_Version)read version error");
				if (EW2Shipped.DebugBuild)
				{
					return null;
				}
				return null;
			}
			versionInfo.AppVersion = stringReader.ReadLine();
			Console_WriteLine("(Test_Version)info.AppVersion:" + versionInfo.AppVersion);
			versionInfo.AssetBundlesDatabaseId = stringReader.ReadLine();
			Console_WriteLine("(Test_Version)info.AssetBundlesDatabaseId:" + versionInfo.AssetBundlesDatabaseId);
			return versionInfo;
		}
	}

	private VersionInfo ReadVersionInfo(string data)
	{
		VersionInfo versionInfo = new VersionInfo();
		using (StringReader stringReader = new StringReader(data))
		{
			if (stringReader.ReadLine() != "Version")
			{
				Console_WriteLine("read version error");
				if (EW2Shipped.DebugBuild)
				{
					return null;
				}
				return null;
			}
			versionInfo.AppVersion = stringReader.ReadLine();
			Console_WriteLine("info.AppVersion:" + versionInfo.AppVersion);
			if (versionInfo.AppVersion == "none" || versionInfo.AppVersion == "skip")
			{
				versionInfo.AppVersion = _buildInfo.AppVersion;
			}
			versionInfo.AssetBundlesDatabaseId = stringReader.ReadLine();
			Console_WriteLine("info.AssetBundlesDatabaseId:" + versionInfo.AssetBundlesDatabaseId);
			if (versionInfo.AssetBundlesDatabaseId == "none" || versionInfo.AssetBundlesDatabaseId == "skip")
			{
				versionInfo.AssetBundlesDatabaseId = _shippedDatabase.Id;
			}
			versionInfo.ServerOnLine = stringReader.ReadLine();
			versionInfo.groupTable = stringReader.ReadLine();
			versionInfo.isPvPServerOnLine = Convert.ToInt32(stringReader.ReadLine());
			return versionInfo;
		}
	}

	private void ResetUpdateError()
	{
		_updateErrorType = UpdateErrorType.None;
		_cancelDownload = false;
	}

	private void ThrowUpdateError(UpdateErrorType errorType)
	{
		_updateErrorType = errorType;
		Console_WriteLine("Update error: " + errorType);
	}

#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
	private IEnumerator WwwDone(WWW www)
#pragma warning restore 0618
	{
		return WwwDone(www, null);
	}

#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
	public IEnumerator WwwDone(WWW www, Action onProgress)
#pragma warning restore 0618
	{
		CountdownTimer timer = new CountdownTimer(_connectionTimeout);
		float lastProgress = -1f;
		do
		{
			if (!string.IsNullOrEmpty(www.error))
			{
				ThrowUpdateError(UpdateErrorType.ConnectionError);
				yield break;
			}
			if (!Mathf.Approximately(www.progress, lastProgress))
			{
				if (onProgress != null)
				{
					onProgress();
				}
				timer.Reset();
				lastProgress = www.progress;
			}
			if (_cancelDownload)
			{
				ThrowUpdateError(UpdateErrorType.Cancelled);
				yield break;
			}
			if (timer.Finished())
			{
				ThrowUpdateError(UpdateErrorType.ConnectionError);
				yield break;
			}
			yield return null;
		}
		while (!www.isDone && www.progress != 1f);
		yield return www;
	}

#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
	private bool WwwHasBundleError(WWW www)
#pragma warning restore 0618
	{
		if (_updateErrorType != UpdateErrorType.None)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(www.error))
		{
			ThrowUpdateError(UpdateErrorType.ConnectionError);
			return true;
		}
		if (www.assetBundle == null)
		{
			ThrowUpdateError(UpdateErrorType.ServerError);
			return true;
		}
		return false;
	}

	private bool BundleUpdateAvailable()
	{
		return _lastRunDatabaseId != _latestDatabaseId;
	}

	private bool AppUpdateAvailable()
	{
		return false;
	}

	public static void LogMem(string message)
	{
		if (Instance != null && Instance.LogoutMem != null)
		{
			Instance.LogoutMem(message);
		}
	}

	private UnityEngine.Object AssetIdResolver(string id, Type type)
	{
		BundleInfo value;
		if (_assetIdMap.TryGetValue(id, out value))
		{
			return value.Bundle.LoadAsset(id, type);
		}
		LateResource lateResource = Resources.Load("Late/" + id) as LateResource;
		if (lateResource != null && lateResource.Target.GetType().IsAssignableFrom(type))
		{
			return lateResource.Target;
		}
		return null;
	}

	public void Console_WriteLine(string message)
	{
		Debug.Log(message);
	}
}
