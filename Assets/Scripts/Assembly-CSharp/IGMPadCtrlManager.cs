using UnityEngine;

public class IGMPadCtrlManager : MonoBehaviour
{
	private static IGMPadCtrlManager _instance;

	private bool _padCtrlEnabled;

	private bool _gamepadEnabled;

	private HandControl _curPadCtrl;

	private bool _moveUp;

	private bool _moveDown;

	private bool _moveLeft;

	private bool _moveRight;

	public static IGMPadCtrlManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public bool PadCtrlEnabled
	{
		get
		{
			return _padCtrlEnabled;
		}
	}

	public HandControl CurPadCtrl
	{
		get
		{
			return _curPadCtrl;
		}
		set
		{
			if (AirPlayManager.Instance.CurLvl == 0 || AirPlayManager.Instance.CurLvl == -2)
			{
				return;
			}
			if (_curPadCtrl != null)
			{
				_curPadCtrl.OnUnselected();
			}
			_curPadCtrl = value;
			if (_curPadCtrl != null)
			{
				Logger.log(LOG_TYPE.HandCtrl, "curhandctrl set to " + _curPadCtrl.gameObject.name);
				_curPadCtrl.OnSelected();
			}
			else
			{
				Logger.log(LOG_TYPE.HandCtrl, "curhandctrl set to null");
			}
			if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				if (_curPadCtrl != null)
				{
					if (AirPlayManager.Instance.SplitScreenEnabled)
					{
						CombatController.Instance._buttonInput.SetBtnInvokeToAP();
					}
					if (!TutorialManager.Instance.IsTutorialAPFinished)
					{
						CombatController.Instance._buttonInput.ShowJoyPadTutorial();
					}
				}
				else if (AirPlayManager.Instance.SplitScreenEnabled)
				{
					CombatController.Instance._buttonInput.SetBtnInvokeToDefault();
				}
			}
			else if (GameManager.Instance.CurrentState == GameManager.State.HOME && !(_curPadCtrl != null))
			{
			}
		}
	}

	public bool moveUp
	{
		get
		{
			return _moveUp;
		}
		set
		{
			_moveUp = value;
		}
	}

	public bool moveDown
	{
		get
		{
			return _moveDown;
		}
		set
		{
			_moveDown = value;
		}
	}

	public bool moveLeft
	{
		get
		{
			return _moveLeft;
		}
		set
		{
			_moveLeft = value;
		}
	}

	public bool moveRight
	{
		get
		{
			return _moveRight;
		}
		set
		{
			_moveRight = value;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
		CheckState();
	}

	private void LateUpdate()
	{
		InputHandler();
	}

	private void CheckState()
	{
		if (GamePadManager.Instance == null)
		{
			return;
		}
		if (GamePadManager.Instance.GamePadEnabled || AirPlayManager.Instance.SplitScreenEnabled)
		{
			if (!_padCtrlEnabled)
			{
				EnablePadCtrl();
			}
		}
		else if (_padCtrlEnabled)
		{
			DisablePadCtrl();
		}
		if (GamePadManager.Instance.GamePadEnabled)
		{
			if (!_gamepadEnabled)
			{
				if (_curPadCtrl != null)
				{
					_curPadCtrl.SetIcon(true);
				}
				if (GamepadInstructionController.Instance != null)
				{
					GamepadInstructionController.Instance.Show();
				}
				if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
				{
					CombatController.Instance._buttonInput.hpGamepadIcon.SetActive(true);
					CombatController.Instance._buttonInput.rageGamepadIcon.SetActive(true);
				}
				_gamepadEnabled = true;
			}
		}
		else if (_gamepadEnabled)
		{
			if (_curPadCtrl != null)
			{
				_curPadCtrl.SetIcon(false);
			}
			if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				CombatController.Instance._buttonInput.hpGamepadIcon.SetActive(false);
				CombatController.Instance._buttonInput.rageGamepadIcon.SetActive(false);
			}
			_gamepadEnabled = false;
		}
	}

	private void InputHandler()
	{
		if (GamePadManager.Instance == null || !_padCtrlEnabled || _curPadCtrl == null)
		{
			return;
		}
		if (_moveUp)
		{
			if (PvPRankController.Instance != null && _curPadCtrl == PvPRankController.Instance.handCtrl)
			{
				PvPRankController.Instance.changePage(false);
			}
			_curPadCtrl.ChangeBtnV(true);
		}
		else if (_moveDown)
		{
			if (PvPRankController.Instance != null && _curPadCtrl == PvPRankController.Instance.handCtrl)
			{
				PvPRankController.Instance.changePage(true);
			}
			_curPadCtrl.ChangeBtnV(false);
		}
		else if (_moveLeft)
		{
			_curPadCtrl.ChangeBtnH(true);
		}
		else if (_moveRight)
		{
			_curPadCtrl.ChangeBtnH(false);
		}
		_moveUp = false;
		_moveDown = false;
		_moveLeft = false;
		_moveRight = false;
	}

	public void EnablePadCtrl()
	{
		UIManager._padCtrlEnabled = true;
		_padCtrlEnabled = true;
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			if (_curPadCtrl != null)
			{
				_curPadCtrl.SetIcon(true);
				if (_curPadCtrl._selectedBtn != null)
				{
					_curPadCtrl._selectedBtn.Selected = true;
				}
				if (AirPlayManager.Instance.SplitScreenEnabled)
				{
					CombatController.Instance._buttonInput.SetBtnInvokeToAP();
				}
			}
			CombatController.Instance._buttonInput.SetBtnPosWhenGamepad();
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.HOME && _curPadCtrl != null)
		{
			_curPadCtrl.SetIcon(true);
			if (_curPadCtrl._selectedBtn != null)
			{
				_curPadCtrl._selectedBtn.Selected = true;
			}
		}
	}

	public void DisablePadCtrl()
	{
		UIManager._padCtrlEnabled = false;
		_padCtrlEnabled = false;
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			if (_curPadCtrl != null)
			{
				_curPadCtrl.SetIcon(false);
				if (_curPadCtrl._selectedBtn != null)
				{
					_curPadCtrl._selectedBtn.Selected = false;
				}
			}
			CombatController.Instance._buttonInput.SetBtnPosWhenGamepad();
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.HOME && _curPadCtrl != null)
		{
			_curPadCtrl.SetIcon(false);
			if (_curPadCtrl._selectedBtn != null)
			{
				_curPadCtrl._selectedBtn.Selected = false;
			}
		}
	}

	public void ChangeTab(bool next)
	{
		if (next && _curPadCtrl._nextHandCtrl != null && _curPadCtrl._nextHandCtrl._tab.controlIsEnabled && _curPadCtrl._nextHandCtrl._tab.gameObject.activeSelf && !_curPadCtrl._nextHandCtrl._tab.IsHidden())
		{
			CurPadCtrl = _curPadCtrl._nextHandCtrl;
		}
		else if (!next && _curPadCtrl._prevHandCtrl != null && _curPadCtrl._prevHandCtrl._tab.controlIsEnabled && _curPadCtrl._prevHandCtrl._tab.gameObject.activeSelf && !_curPadCtrl._prevHandCtrl._tab.IsHidden())
		{
			CurPadCtrl = _curPadCtrl._prevHandCtrl;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}
}
