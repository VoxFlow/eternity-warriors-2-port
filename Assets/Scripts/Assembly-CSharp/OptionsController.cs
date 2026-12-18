using System;
using Glu.Plugins.AJavaTools_Private;
using UnityEngine;

public class OptionsController : MonoBehaviour
{
	public UIPanelTab _soundTab;

	public UIPanelTab _serverTab;

	public UIPanelTab _aboutTab;

	public UIPanelTab _iCloudTab;

	public UIButton _backButton;

	public UIButton _moreGame;

	public UIButton _saveGame;

	public UIButton _loadGame;

	public UIStateToggleBtn _musicButton;

	public UIStateToggleBtn _soundButton;

	public UIStateToggleBtn _hideItemInStoreButton;

	public UIButton _privacyButton;

	public UIButton _unbindBtn;

	public SpriteText _unbindText;

	public SpriteText _uidText;

	public SpriteText _uid;

	public SpriteText _hideItemInStoreText;

	public UIStateToggleBtn _notificationButton;

	public SpriteText _notificationText;

	public SpriteText _aboutText;

	public SpriteText _iCloudText1;

	public SpriteText _iCloudText2;

	public SpriteText _soundText1;

	public SpriteText _soundText2;

	public GameObject _itemCardPrefab;

	public UIScrollList _aboutList;

	public PackedSprite _moreGameBadgeBg;

	public SpriteText _moreGameBadgeText;

	public HandControl handCtrl;

	private bool _inAbout;

	private float _scrollPos;

	private ServerCfgController _serverCfgController;

	private static OptionsController _instance;

	public static OptionsController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
		_unbindBtn.scriptWithMethodToInvoke = this;
		_unbindBtn.methodToInvoke = "onUnbind";
		_unbindText.Text = LanguageTextManager.GetString("IDS_PVP_UNLOCK_GC_BUTTON_ANDROID");
		Transform[] componentsInChildren = this.GetComponentsInChildrenU4<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.name == "Panel1")
			{
				HandControl component = componentsInChildren[i].gameObject.GetComponent<HandControl>();
				component._nextHandCtrl = component._nextHandCtrl._nextHandCtrl;
			}
			else if (componentsInChildren[i].gameObject.name == "Panel3")
			{
				HandControl component = componentsInChildren[i].gameObject.GetComponent<HandControl>();
				component._prevHandCtrl = component._prevHandCtrl._prevHandCtrl;
			}
		}
		_uidText.Text = LanguageTextManager.GetString("IDS_USER_ID");
		_uid.Text = string.Empty;
	}

	public void SetupMoreGamesButton()
	{
		int badgeNumber = PluginManager.Instance.GetBadgeNumber();
		if (badgeNumber > 0)
		{
			_moreGameBadgeBg.Hide(false);
			_moreGameBadgeText.Hide(false);
			_moreGameBadgeText.Text = badgeNumber.ToString();
		}
		else
		{
			_moreGameBadgeBg.Hide(true);
			_moreGameBadgeText.Hide(true);
		}
	}

	public void onUnbind()
	{
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig.script = this;
		buttonConfig._method = "doUnbind";
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2.script = PopupManager.Instance;
		buttonConfig2._method = "Close";
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_PVP_UNLOCK_GC_ANDROID"), string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	private void doUnbind()
	{
		PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_CONNECTING"));
		HttpManager.Instance.requestUnbind();
	}

	private void SetupTabs()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			_serverTab.Hide(true);
			GameObject gameObject = base.transform.Find("TabsOptions/TabICloud").gameObject;
			if (gameObject != null)
			{
				Vector3 vector = new Vector3(-_serverTab.width, 0f, 0f);
				gameObject.transform.position += vector;
			}
			GameObject gameObject2 = base.transform.Find("TabsOptions/TabAbout").gameObject;
			if (gameObject2 != null)
			{
				Vector3 vector2 = new Vector3(-_serverTab.width, 0f, 0f);
				gameObject2.transform.position += vector2;
			}
		}
		else
		{
			_serverCfgController = this.GetComponentInChildrenU4<ServerCfgController>();
			_serverCfgController.Refresh();
		}
		_soundTab.scriptWithMethodToInvoke = this;
		_soundTab.methodToInvoke = "SoundTabTapped";
		_aboutTab.scriptWithMethodToInvoke = this;
		_aboutTab.methodToInvoke = "AboutTabTapped";
		_iCloudTab.scriptWithMethodToInvoke = this;
		_iCloudTab.methodToInvoke = "ICloudTabTapped";
		_soundTab.Text = LanguageTextManager.GetString("IDS_SOUND_OPTIONS");
		Transform transform = base.gameObject.transform.Find("TabsOptions");
		transform = transform.Find("Panel4");
		GameObject gameObject3 = transform.gameObject.transform.Find("iCloudText1").gameObject;
		SpriteText component = gameObject3.GetComponent<SpriteText>();
		component.Text = LanguageTextManager.GetString("IDS_ICLOUD_SAVE_OR_LOAD_ANDROID");
		gameObject3 = transform.gameObject.transform.Find("iCloudText2").gameObject;
		component = gameObject3.GetComponent<SpriteText>();
		component.Text = LanguageTextManager.GetString("IDS_ICLOUD_LOGIN_ANDROID");
		_serverTab.Text = LanguageTextManager.GetString("IDS_SERVER");
		_iCloudTab.Text = LanguageTextManager.GetString("IDS_ICLOUD_ANDROID");
		_aboutTab.Text = LanguageTextManager.GetString("IDS_ABOUT");
		_soundText1.Text = LanguageTextManager.GetString("IDS_SOUND");
		_soundText2.Text = LanguageTextManager.GetString("IDS_MUSIC");
		_notificationText.Text = LanguageTextManager.GetString("IDS_NOTIFICATION");
		_notificationButton.scriptWithMethodToInvoke = this;
		_notificationButton.methodToInvoke = "NotificationButtonTapped";
		_notificationButton.stateLabels[0] = LanguageTextManager.GetString("IDS_ON");
		_notificationButton.stateLabels[1] = LanguageTextManager.GetString("IDS_OFF");
		_hideItemInStoreText.Text = LanguageTextManager.GetString("IDS_NAME_SETTING_EQUIPMENT_DISPLAY");
		if (PluginManager._localPushNotification)
		{
			_notificationButton.SetToggleState(0);
		}
		else
		{
			_notificationButton.SetToggleState(1);
		}
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "BackButtonTapped";
		_musicButton.scriptWithMethodToInvoke = this;
		_musicButton.methodToInvoke = "MusicButtonTapped";
		_hideItemInStoreButton.scriptWithMethodToInvoke = this;
		_hideItemInStoreButton.methodToInvoke = "HideItemButtonTapped";
		_soundButton.scriptWithMethodToInvoke = this;
		_soundButton.methodToInvoke = "SoundButtonTapped";
		_saveGame.spriteText.Text = LanguageTextManager.GetString("IDS_ICLOUD_SAVE");
		_saveGame.scriptWithMethodToInvoke = this;
		_saveGame.methodToInvoke = "SaveButtonTapped";
		_loadGame.spriteText.Text = LanguageTextManager.GetString("IDS_ICLOUD_LOAD");
		_loadGame.scriptWithMethodToInvoke = this;
		_loadGame.methodToInvoke = "LoadButtonTapped";
		_moreGame.Text = LanguageTextManager.GetString("IDS_MORE_GAME");
		_moreGame.scriptWithMethodToInvoke = this;
		_moreGame.methodToInvoke = "MoreGameButtonTapped";
		_privacyButton.Text = LanguageTextManager.GetString("IDS_PRIVACY_BUTTON");
		_privacyButton.scriptWithMethodToInvoke = this;
		_privacyButton.methodToInvoke = "PrivacyButtonTapped";
		_musicButton.stateLabels[0] = LanguageTextManager.GetString("IDS_ON");
		_musicButton.stateLabels[1] = LanguageTextManager.GetString("IDS_OFF");
		_soundButton.stateLabels[0] = LanguageTextManager.GetString("IDS_ON");
		_soundButton.stateLabels[1] = LanguageTextManager.GetString("IDS_OFF");
		_hideItemInStoreButton.stateLabels[0] = LanguageTextManager.GetString("IDS_ON");
		_hideItemInStoreButton.stateLabels[1] = LanguageTextManager.GetString("IDS_OFF");
		if (SoundManager.Instance.EnableBGM)
		{
			_musicButton.SetToggleState(0);
		}
		else
		{
			_musicButton.SetToggleState(1);
		}
		if (SoundManager.Instance.EnableSFX)
		{
			_soundButton.SetToggleState(0);
		}
		else
		{
			_soundButton.SetToggleState(1);
		}
		if (PlayerPrefs.GetString("AndroidNotifications") == "true")
		{
			_notificationButton.SetToggleState(0);
		}
		else
		{
			_notificationButton.SetToggleState(1);
		}
		if (GameManager.Instance.PlayerProfile.IsHideStoreItemByPower)
		{
			_hideItemInStoreButton.SetToggleState(1);
		}
		else
		{
			_hideItemInStoreButton.SetToggleState(0);
		}
		_aboutList.AddItem(_itemCardPrefab);
		string text = string.Format(LanguageTextManager.GetString("IDS_ABOUT_CONTENT_ANDROID"), AJavaTools.GameInfo.GetVersionName());
		text += Licensing.GetPluginsLicenses();
		string newValue = "\n";
		_aboutText.Text = text.Replace("\\n", newValue);
		SpriteText aboutText = _aboutText;
		aboutText.Text = aboutText.Text + "\n\n" + AJavaTools.Properties.GetBuildTag();
		RefreshICloud();
	}

	public void NotificationButtonTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (_notificationButton.ToggleState() == 0)
		{
			_notificationButton.SetToggleState(1);
			PluginManager._localPushNotification = false;
			ANotificationManager.SetEnabled(false);
			PlayerPrefs.SetString("AndroidNotifications", "false");
			PlayerPrefs.Save();
			AStats.Flurry.LogEvent("NOTIFICATIONS_TOGGLED", "false");
		}
		else
		{
			_notificationButton.SetToggleState(0);
			PluginManager._localPushNotification = true;
			ANotificationManager.SetEnabled(true);
			PlayerPrefs.SetString("AndroidNotifications", "true");
			PlayerPrefs.Save();
			AStats.Flurry.LogEvent("NOTIFICATIONS_TOGGLED", "true");
		}
	}

	private void RefreshICloud()
	{
		if (!PluginICloud.IsSystemSupport)
		{
			_iCloudTab.Hide(true);
			_iCloudTab.controlIsEnabled = false;
			return;
		}
		_iCloudTab.controlIsEnabled = true;
		_iCloudTab.Hide(false);
		if (PluginICloud.CheckICloudAvailable())
		{
			_saveGame.controlIsEnabled = true;
			_loadGame.controlIsEnabled = true;
		}
		else
		{
			_saveGame.controlIsEnabled = false;
			_loadGame.controlIsEnabled = false;
		}
	}

	public void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			RefreshICloud();
		}
	}

	public void ICloudTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_inAbout = false;
		RefreshICloud();
		SetupBtnLink();
	}

	public void HideItemButtonTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (_hideItemInStoreButton.ToggleState() == 0)
		{
			_hideItemInStoreButton.SetToggleState(1);
			GameManager.Instance.PlayerProfile.IsHideStoreItemByPower = true;
		}
		else
		{
			_hideItemInStoreButton.SetToggleState(0);
			GameManager.Instance.PlayerProfile.IsHideStoreItemByPower = false;
		}
	}

	public void MusicButtonTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (_musicButton.ToggleState() == 0)
		{
			_musicButton.SetToggleState(1);
			SoundManager.Instance.EnableBGM = false;
		}
		else
		{
			_musicButton.SetToggleState(0);
			SoundManager.Instance.EnableBGM = true;
		}
	}

	public void EnableSound()
	{
		_soundTab.Value = true;
	}

	public void EnableICloud()
	{
		_iCloudTab.Value = true;
	}

	public void SoundButtonTapped()
	{
		if (_soundButton.ToggleState() == 0)
		{
			_soundButton.SetToggleState(1);
			SoundManager.Instance.EnableSFX = false;
		}
		else
		{
			_soundButton.SetToggleState(0);
			SoundManager.Instance.EnableSFX = true;
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		}
	}

	public void SoundTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_inAbout = false;
		_unbindBtn.controlIsEnabled = PvPManager.Instance.HasEnterPvP;
		_uidText.Hide(!PvPManager.Instance.HasEnterPvP);
		if (PvPManager.Instance.HasEnterPvP)
		{
			_uid.Text = PvPManager.Instance.UserID;
		}
		else
		{
			_uid.Text = string.Empty;
		}
		if (SoundManager.Instance.EnableBGM)
		{
			_musicButton.SetToggleState(0);
		}
		else
		{
			_musicButton.SetToggleState(1);
		}
		if (SoundManager.Instance.EnableSFX)
		{
			_soundButton.SetToggleState(0);
		}
		else
		{
			_soundButton.SetToggleState(1);
		}
		SetupBtnLink();
	}

	public void ServerTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_inAbout = false;
		_serverCfgController.Refresh();
		SetupBtnLink();
	}

	public void AboutTabTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		if (!_inAbout)
		{
			_inAbout = true;
			_scrollPos = 0f;
			_aboutList.ScrollListTo(_scrollPos);
		}
		SetupBtnLink();
	}

	public void SaveButtonTapped()
	{
		if (GameManager.Instance.AttemptNetworkAction(delegate
		{
		}) && GameManager.Instance.AttemptSignIn())
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			buttonConfig.script = this;
			buttonConfig._method = "SaveICloudDone";
			if (GameManager.Instance.SaveToICloud())
			{
				PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_ICLOUD_SAVE_FILE_QUEUE_ANDROID"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			}
			else
			{
				PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_POPUP_BU_HC"), string.Empty, string.Empty, null, buttonConfig, null, null, null);
			}
		}
	}

	public void SaveICloudDone()
	{
		PopupManager.Instance.Close();
	}

	public void LoadICloudDone()
	{
		PopupManager.Instance.Close();
	}

	public void LoadICloudResult(GameManager.ICloudResultState rr, int surplusSeconds)
	{
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig.script = this;
		buttonConfig._method = "LoadICloudDone";
		switch (rr)
		{
		case GameManager.ICloudResultState.SUCCESS:
			PopupManager.Instance.Close();
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_ICLOUD_SAVE_FILE_SUCCESSFULLY_LOADED_ANDROID"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			if (null != StageSelectController.Instance)
			{
				StageSelectController.Instance.RefreshTowerLockStats();
			}
			break;
		case GameManager.ICloudResultState.FAILED:
			PopupManager.Instance.Close();
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_ICLOUD_UNABLE_FIND_FILE_ANDROID"), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			break;
		case GameManager.ICloudResultState.COOLDOWNING:
		{
			string format = LanguageTextManager.GetString("IDS_ICLOUD_LOAD_CD");
			TimeSpan timeSpan = new TimeSpan(0, 0, GameManager.Instance.LateGameConst._iCloudLoadCDTimeSeconds);
			PopupManager.Instance.ShowPopup(string.Empty, string.Format(format, timeSpan.ToString()), string.Empty, string.Empty, null, null, buttonConfig, null, null);
			break;
		}
		}
	}

	public void LoadButtonTapped()
	{
		if (GameManager.Instance.AttemptNetworkAction(delegate
		{
		}) && GameManager.Instance.AttemptSignIn())
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			PopupManager.Instance.ShowPopup(string.Empty, LanguageTextManager.GetString("IDS_ICLOUD_LOAD"), string.Empty, string.Empty, null, null, null, null, null);
			StartCoroutine(GameManager.Instance.LoadFromICloud(15f, LoadICloudResult));
		}
	}

	public void MoreGameButtonTapped()
	{
		Debug.Log("MoreGamesTapped");
		GameManager.Instance.AttemptNetworkAction(global::Glu.EngineCompat.EW2U4Delegate.Of(PluginManager.Instance, __ew2t => new Action(__ew2t.ShowPlayHaven_MoreGame), "ShowPlayHaven_MoreGame"));
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	public void PrivacyButtonTapped()
	{
		Application.OpenURL("http://www.glu.com/legal");
	}

	public void BackButtonTapped()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
		_inAbout = false;
		HomeUIController.Instance.GoToHome(false);
		HomeUIController.Instance.isShowingOptions = false;
	}

	private void Start()
	{
		SetupTabs();
		SetupMoreGamesButton();
		if (!GameManager.Instance.IsServerTimeValid())
		{
			GameManager.Instance.requestServerTime();
		}
	}

	private void Update()
	{
		if (_inAbout && _scrollPos < 1.2f)
		{
			_scrollPos += 0.03f * Time.deltaTime;
			if (_scrollPos > 1.2f)
			{
				_scrollPos = -0.05f;
			}
			_aboutList.ScrollListTo(_scrollPos);
		}
	}

	private void SetupBtnLink()
	{
		ButtonLink component = _privacyButton.GetComponent<ButtonLink>();
		ButtonLink component2 = _backButton.GetComponent<ButtonLink>();
		handCtrl._nextHandCtrl._listBtnDown = component;
		component._upToItem = false;
		if (_soundTab.Value)
		{
			ButtonLink component3 = _notificationButton.GetComponent<ButtonLink>();
			ButtonLink component4 = _unbindBtn.GetComponent<ButtonLink>();
			component._up = component3;
			component._left = component4;
			component2._right = component4;
		}
		else if (_aboutTab.Value)
		{
			component._left = component2;
			component2._right = component;
		}
		else if ((bool)_iCloudTab)
		{
			ButtonLink component5 = _loadGame.GetComponent<ButtonLink>();
			component._up = component5;
			component._left = component2;
			component2._right = component;
		}
	}
}
