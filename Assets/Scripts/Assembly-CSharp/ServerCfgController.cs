using UnityEngine;

public class ServerCfgController : MonoBehaviour
{
	public enum TOGGLE_STATE
	{
		ON = 0,
		OFF = 1
	}

	public SpriteText _message;

	public SpriteText _title;

	private UIStateToggleBtn[] _serverBtn;

	private SpriteText[] _onLineText;

	public UIButton _okButton;

	private UIPageScrollList _serverBtnlist;

	public GameObject _serverBtnPrefab;

	public HandControl handCtrl;

	public static ServerCfgController instanceServerPanel;

	public static ServerCfgController instanceOptionPanel;

	public string CurrentServerText
	{
		get
		{
			int serverAreaId = GameManager.Instance.PlayerProfile.ServerAreaId;
			return _serverBtn[serverAreaId].Text;
		}
	}

	private void Awake()
	{
		if (base.gameObject.name == "ServerPanel")
		{
			instanceServerPanel = this;
		}
		else if (base.gameObject.name == "Panel2")
		{
			instanceOptionPanel = this;
		}
		_serverBtnlist = base.gameObject.GetComponentInChildrenU4<UIPageScrollList>();
		if (_okButton != null)
		{
			_okButton.Text = LanguageTextManager.GetString("IDS_BUTTON_OK");
			_okButton.scriptWithMethodToInvoke = this;
			_okButton.methodToInvoke = "OnOK";
			ButtonLink component = _okButton.GetComponent<ButtonLink>();
			handCtrl._listBtnDown = component;
			component._upToItem = true;
		}
		_title.Text = LanguageTextManager.GetString("IDS_SERVER_SELECT");
		_message.Text = LanguageTextManager.GetString("IDS_SERVER_SELECT_TIPS");
	}

	private void Start()
	{
		int num = GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS.Length;
		_serverBtn = new UIStateToggleBtn[num];
		_onLineText = new SpriteText[num];
		_serverBtnlist.Init(num, _serverBtnPrefab);
		_serverBtnlist.EventFillData = FillData;
		_serverBtnlist.EventFreeData = FreeData;
	}

	public void FillData(IUIListObject listObj, int index)
	{
		GameObject gameObject = listObj.gameObject;
		_serverBtn[index] = gameObject.GetComponentInChildrenU4<UIStateToggleBtn>();
		SpriteText[] componentsInChildren = gameObject.GetComponentsInChildrenU4<SpriteText>();
		SpriteText[] array = componentsInChildren;
		foreach (SpriteText spriteText in array)
		{
			if (spriteText.gameObject.name == "onLine")
			{
				_onLineText[index] = spriteText;
			}
		}
		float num = 0f;
		float num2 = _serverBtnlist.viewableArea.x - 50f;
		for (int j = 0; j < _serverBtn.Length; j++)
		{
			if (!(_serverBtn[j] == null))
			{
				num = ((!(_serverBtn[j].width > num)) ? num : _serverBtn[j].width);
			}
		}
		if (_serverBtn.Length > 1)
		{
			_serverBtnlist.itemSpacing = (num2 - (float)_serverBtn.Length * num) / (float)(_serverBtn.Length - 1);
			_serverBtnlist.SetupCameraAndSizes();
		}
		string key = GameManager.Instance.LateGameConst.PHOTON_SERVER_NAME_IDS[index];
		_serverBtn[index].Text = LanguageTextManager.GetString(key);
		_serverBtn[index].AddInputDelegate(OnSelectServer);
	}

	public void FreeData(IUIListObject listObj, int index)
	{
	}

	private void OnDestroy()
	{
		_serverBtnlist = null;
		_serverBtn = null;
	}

	public void Refresh()
	{
		if (_serverBtn == null || _serverBtn.Length == 0 || _serverBtn[0] == null)
		{
			return;
		}
		float num = 0f;
		float num2 = _serverBtnlist.viewableArea.x - 50f;
		string text = string.Empty;
		if (PlayerPrefs.HasKey("isServerOnLine"))
		{
			text = PlayerPrefs.GetString("isServerOnLine");
		}
		for (int i = 0; i < _serverBtn.Length; i++)
		{
			_serverBtn[i].SetToggleState(1);
			num = _serverBtn[i].width;
			if (!string.IsNullOrEmpty(text))
			{
				_onLineText[i].Text = ((text[i] != '1') ? LanguageTextManager.GetString("IDS_SERVER_IN_MAINTENANCE") : string.Empty);
			}
			else
			{
				_onLineText[i].Text = string.Empty;
			}
			if (_serverBtn.Length > 1)
			{
				_serverBtnlist.itemSpacing = (num2 - (float)_serverBtn.Length * num) / (float)(_serverBtn.Length - 1);
			}
		}
		if (!GameManager.Instance.PlayerProfile.ServerAreaHaveSelected)
		{
			_serverBtn[0].SetToggleState(0);
			GameManager.Instance.PlayerProfile.ServerAreaId = 0;
			return;
		}
		int serverAreaId = GameManager.Instance.PlayerProfile.ServerAreaId;
		if (serverAreaId < _serverBtn.Length)
		{
			_serverBtn[serverAreaId].SetToggleState(0);
			return;
		}
		_serverBtn[0].SetToggleState(0);
		GameManager.Instance.PlayerProfile.ServerAreaId = 0;
	}

	public void Hide()
	{
	}

	private void OnOK()
	{
		GameManager.Instance.PlayerProfile.ServerAreaHaveSelected = true;
		if (!string.IsNullOrEmpty(_onLineText[GameManager.Instance.PlayerProfile.ServerAreaId].Text))
		{
			HomeUIController.Instance.GoToHome();
		}
		else if (NetworkManager.Instance.IsPVPEnabled)
		{
			if (PvPManager.Instance.IsPractice)
			{
				HomeUIController.Instance.GotoPVPLobbyPractice(true);
			}
			else
			{
				HomeUIController.Instance.gotoPvPLobby();
			}
		}
		else if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
		{
			NetworkManager.Instance.ConnectToPhotonCloudServer();
		}
		else
		{
			GameCenterLobbyController.Instance.DoToCreateGCRoom();
		}
	}

	private void Update()
	{
		if (_serverBtn == null)
		{
			return;
		}
		string text = string.Empty;
		if (PlayerPrefs.HasKey("isServerOnLine"))
		{
			text = PlayerPrefs.GetString("isServerOnLine");
		}
		for (int i = 0; i < _serverBtn.Length; i++)
		{
			if (!(_serverBtn[i] == null))
			{
				if (!string.IsNullOrEmpty(text))
				{
					_onLineText[i].Text = ((text[i] != '1') ? LanguageTextManager.GetString("IDS_SERVER_IN_MAINTENANCE") : string.Empty);
				}
				else
				{
					_onLineText[i].Text = string.Empty;
				}
			}
		}
	}

	private void GoToCreateRoom()
	{
		Hide();
		RoomController.Instance.Clear();
	}

	public void OnSelectServer(ref POINTER_INFO ptr)
	{
		if (ptr.evt != POINTER_INFO.INPUT_EVENT.TAP)
		{
			return;
		}
		UIStateToggleBtn uIStateToggleBtn = (UIStateToggleBtn)ptr.targetObj;
		uIStateToggleBtn.SetToggleState(1);
		for (int i = 0; i < _serverBtn.Length; i++)
		{
			if (_serverBtn[i] != uIStateToggleBtn)
			{
				_serverBtn[i].SetToggleState(1);
				continue;
			}
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			PhotonNetwork.PhotonServerSettings.ServerAddress = GameManager.Instance.LateGameConst.PHOTON_SERVER_ADDRESS[i];
			if ((bool)ConsoleManager.Instance)
			{
				ConsoleManager.Instance.OutputToConsole("Switch ServerAddress to [" + PhotonNetwork.PhotonServerSettings.ServerAddress + "]", EW_OUTPUT_TYPE.NETWORK);
			}
			GameManager.Instance.PlayerProfile.ServerAreaId = i;
			GameManager.Instance.PlayerProfile.ServerAreaHaveSelected = true;
			uIStateToggleBtn.SetToggleState(0);
		}
	}
}
