using System.Collections.Generic;
using UnityEngine;

public class DownloadController : MonoBehaviour
{
	public UIProgressBar _progress;

	public SpriteText _text;

	public SpriteText _title;

	public UIButton _cancelButton;

	private int _totalDownloadSize;

	private int _totalBundlesToLoad;

	public string checkingVersionText;

	public string popupAppUpdateRequiredTitle;

	public string popupAppUpdateRequiredText;

	public string popupAppUpdateRequiredButtonOne;

	public string downloadingText;

	public string loadingText;

	public void Awake()
	{
		UIManager.mainCamera.cullingMask = 0;
		_cancelButton.Hide(true);
	}

	public void SendEvent_DownloadingStart()
	{
		FlurryManager.Instance.trackDebug("DCP_BUNDLES_START");
		FlurryManager.Instance.trackDebug("DCP_CONFIGS_START");
		FlurryManager.Instance.trackDebug("DCP_UPDATE_START");
		FlurryManager.Instance.SendEvent_DownloadingStart();
	}

	public void SendEvent_DownloadingFinish()
	{
		FlurryManager.Instance.trackDebug("DCP_BUNDLES_END");
		FlurryManager.Instance.trackDebug("DCP_CONFIGS_END");
		FlurryManager.Instance.trackDebug("DCP_UPDATE_END");
		FlurryManager.Instance.SendEvent_DownloadingFinish();
	}

	public void SendEvent_LoadingStart()
	{
		FlurryManager.Instance.SendEvent_LoadingStart();
	}

	public void SendEvent_LoadingFinish()
	{
		FlurryManager.Instance.SendEvent_LoadingFinish();
	}

	public void SendEvent_DownloadingVersionStart()
	{
		FlurryManager.Instance.SendEvent_DownloadingVersionStart();
	}

	public void SendEvent_DownloadingVersionEnd(string result)
	{
		FlurryManager.Instance.SendEvent_DownloadingVersionEnd(result);
	}

	public void SendEvent_DownloadingBundleStart()
	{
		FlurryManager.Instance.SendEvent_DownloadingBundleStart();
	}

	public void SendEvent_DownloadingBundleEnd(string result, string url)
	{
		FlurryManager.Instance.SendEvent_DownloadingBundleEnd(result, url);
	}

	public void Start()
	{
		PopupManager.Instance.Close();
		AppManager.Instance.DownloadingStart += SendEvent_DownloadingStart;
		AppManager.Instance.DownloadingFinish += SendEvent_DownloadingFinish;
		AppManager.Instance.LoadingStart += SendEvent_LoadingStart;
		AppManager.Instance.LoadingFinish += SendEvent_LoadingFinish;
		AppManager.Instance.DownloadingVersionStart += SendEvent_DownloadingVersionStart;
		AppManager.Instance.DownloadingVersionEnd += SendEvent_DownloadingVersionEnd;
		AppManager.Instance.DownloadingBundleStart += SendEvent_DownloadingBundleStart;
		AppManager.Instance.DownloadingBundleEnd += SendEvent_DownloadingBundleEnd;
		AppManager.Instance.CheckingVersion += CheckingVersion;
		AppManager.Instance.AppUpdate += AppUpdate;
		AppManager.Instance.DownloadingDatabase += DownloadingDatabase;
		AppManager.Instance.DownloadStart += DownloadStart;
		AppManager.Instance.DownloadProgress += DownloadProgress;
		AppManager.Instance.LoadStart += LoadStart;
		AppManager.Instance.LoadProgress += LoadProgress;
		UIManager.mainCamera.cullingMask = 1 << UIManager.mainCamera.gameObject.layer;
	}

	public void OnDestroy()
	{
		if (AppManager.Instance != null)
		{
			AppManager.Instance.DownloadingStart -= SendEvent_DownloadingStart;
			AppManager.Instance.DownloadingFinish -= SendEvent_DownloadingFinish;
			AppManager.Instance.LoadingStart -= SendEvent_LoadingStart;
			AppManager.Instance.LoadingFinish -= SendEvent_LoadingFinish;
			AppManager.Instance.DownloadingVersionStart -= SendEvent_DownloadingVersionStart;
			AppManager.Instance.DownloadingVersionEnd -= SendEvent_DownloadingVersionEnd;
			AppManager.Instance.DownloadingBundleStart -= SendEvent_DownloadingBundleStart;
			AppManager.Instance.DownloadingBundleEnd -= SendEvent_DownloadingBundleEnd;
			AppManager.Instance.CheckingVersion -= CheckingVersion;
			AppManager.Instance.AppUpdate -= AppUpdate;
			AppManager.Instance.DownloadingDatabase -= DownloadingDatabase;
			AppManager.Instance.DownloadStart -= DownloadStart;
			AppManager.Instance.DownloadProgress -= DownloadProgress;
			AppManager.Instance.LoadStart -= LoadStart;
			AppManager.Instance.LoadProgress -= LoadProgress;
		}
	}

	private void ShowPopup(string title, string message, string buttonOneLabel, string buttonOneAction, string buttonTwoLabel, string buttonTwoAction)
	{
		PopupManager.Instance.Close();
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = buttonOneLabel;
		buttonConfig.script = this;
		buttonConfig._method = buttonOneAction;
		PopupManager.Instance.ShowPopup(title, message, string.Empty, string.Empty, null, null, buttonConfig, null, null);
	}

	private void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	private void OnOK()
	{
		ClosePopup();
		if (AppManager.Instance.IsWaitingUserConfirmation)
		{
			AppManager.Instance.Confirm(AppManager.UserConfirmation.Accepted);
		}
	}

	private void OnCancel()
	{
		ClosePopup();
		if (AppManager.Instance.IsWaitingUserConfirmation)
		{
			AppManager.Instance.Confirm(AppManager.UserConfirmation.Cancelled);
		}
	}

	private void OnDownloadCancelConfirm()
	{
		ClosePopup();
		AppManager.Instance.CancelDownload();
	}

	private void OnDownloadCancelReject()
	{
		ClosePopup();
	}

	private void CheckingVersion()
	{
		_title.Text = LanguageTextManager.GetString(checkingVersionText);
		_text.Text = string.Empty;
		if (AppManager.Instance.CanCancelDownload)
		{
			_cancelButton.Hide(false);
		}
	}

	private void AppUpdate(string newVersion, bool required)
	{
		AppManager.Instance.RequestConfirmation();
		ShowPopup(LanguageTextManager.GetString(popupAppUpdateRequiredTitle), LanguageTextManager.GetString(popupAppUpdateRequiredText), LanguageTextManager.GetString(popupAppUpdateRequiredButtonOne), "OnOK", null, null);
		PlayerPrefs.SetInt("IsForceUpdate", 1);
		PlayerPrefs.Save();
		FlurryManager.Instance.trackDebug("DCP_FORCED_UPDATE_START");
	}

	private void DownloadingDatabase(string databaseId)
	{
		_title.Text = LanguageTextManager.GetString(downloadingText);
		if (AppManager.Instance.CanCancelDownload)
		{
			_cancelButton.Hide(false);
		}
	}

	private void DownloadStart(AssetBundlesDatabase database, List<AssetBundlesDatabase.BundleData> bundlesToDownload, int totalDownloadSize)
	{
		_text.Text = FormatBytes(totalDownloadSize);
		_totalDownloadSize = totalDownloadSize;
		if (PlayerPrefs.HasKey("IsForceUpdate") && PlayerPrefs.GetInt("IsForceUpdate") == 1)
		{
			FlurryManager.Instance.trackDebug("DCP_FORCED_UPDATE_END");
		}
	}

	private void DownloadProgress(int bundleCounter, int totalDownloadedBytes)
	{
		if (_totalDownloadSize > 0)
		{
			_progress.Value = (float)totalDownloadedBytes / (float)_totalDownloadSize;
		}
	}

	private void LoadStart(AssetBundlesDatabase database)
	{
		_title.Text = LanguageTextManager.GetString(loadingText);
		_text.Text = string.Empty;
		_totalBundlesToLoad = database.Bundles.Count;
		_cancelButton.Hide(true);
	}

	private void LoadProgress(int bundleCounter)
	{
		if (_totalBundlesToLoad > 0)
		{
			_progress.Value = (float)bundleCounter / (float)_totalBundlesToLoad;
		}
	}

	private string FormatBytes(int b)
	{
		if (b < 0)
		{
			return string.Empty;
		}
		if (b < 512)
		{
			return string.Format("{0} B", b);
		}
		if (b < 524288)
		{
			return string.Format("{0:0.0} KB", (double)b / 1024.0);
		}
		b /= 1024;
		if (b < 524288)
		{
			return string.Format("{0:0.0} MB", (double)b / 1024.0);
		}
		b /= 1024;
		return string.Format("{0:0.00} GB", (double)b / 1024.0);
	}
}
