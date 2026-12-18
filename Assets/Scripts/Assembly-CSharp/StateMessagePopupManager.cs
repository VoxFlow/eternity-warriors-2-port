using UnityEngine;

public class StateMessagePopupManager : MonoBehaviour
{
	public GameObject _generalPopupPrefab;

	private UIPanelBase _generalPopupPanel;

	private GeneralPopupControl _generalControl;

	private HandControl _storeControl;

	private static StateMessagePopupManager _instance;

	private bool _started;

	public static StateMessagePopupManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(StateMessagePopupManager)) as StateMessagePopupManager;
			}
			return _instance;
		}
	}

	public bool Started
	{
		get
		{
			return _started;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		Instance.Close();
		GameObject gameObject = Object.Instantiate(_generalPopupPrefab) as GameObject;
		_generalPopupPanel = gameObject.GetComponent<UIPanelBase>();
		_generalControl = gameObject.GetComponent<GeneralPopupControl>();
		_started = true;
	}

	private void Update()
	{
	}

	public void ShowGeneralPopup(string message, ButtonConfig midButtonConfig, ButtonConfig closeButtonConfig)
	{
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_storeControl = IGMPadCtrlManager.Instance.CurPadCtrl;
			if (_storeControl != null)
			{
				Logger.log(LOG_TYPE.HandCtrl, _storeControl.gameObject.name);
			}
			else
			{
				Logger.log(LOG_TYPE.HandCtrl, "_storeControl set to null");
			}
			if ((bool)CombatController.Instance)
			{
				CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
			}
			IGMPadCtrlManager.Instance.CurPadCtrl = _generalControl._handControl;
			_generalControl.ConfigPopUp(message, midButtonConfig, closeButtonConfig);
			_generalPopupPanel.BringIn();
		}
	}

	public void Close()
	{
		if (!_generalControl || !_generalPopupPanel)
		{
			return;
		}
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		if (PvpSummaryController.Instance == null)
		{
			if (_storeControl != null)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = _storeControl;
				_storeControl = null;
			}
		}
		else if (!PvpSummaryController.Instance.IsShowing && _storeControl != null)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = _storeControl;
			_storeControl = null;
		}
		_generalPopupPanel.Dismiss();
	}

	public void SetText(string text)
	{
		if ((bool)_generalControl && (bool)_generalPopupPanel)
		{
			_generalControl.SetMidText(text);
		}
	}
}
