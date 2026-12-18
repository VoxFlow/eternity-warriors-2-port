using UnityEngine;

public class GamepadInstructionController : MonoBehaviour
{
	public UIPanel _panel;

	public UIButton _btnOk;

	public HandControl handCtrl;

	private HandControl saveControl;

	private bool _isSaveControl;

	private bool isShowing;

	public SpriteText txt_gamepadA;

	public SpriteText txt_gamepadB;

	public SpriteText txt_gamepadX;

	public SpriteText txt_gamepadY;

	public SpriteText txt_gamepadLT;

	public SpriteText txt_gamepadRT;

	public SpriteText txt_gamepadPAUSE;

	public SpriteText txt_gamepadDPAD;

	public SpriteText txt_gamepadSELECT;

	public SpriteText txt_gamepadLS;

	public SpriteText txt_gamepadRS;

	private static GamepadInstructionController _instance;

	public static GamepadInstructionController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_btnOk.scriptWithMethodToInvoke = this;
		_btnOk.methodToInvoke = "Hide";
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void SetupText()
	{
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			txt_gamepadA.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_A_KEY");
			txt_gamepadB.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_B_KEY");
			txt_gamepadX.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_X_KEY");
			txt_gamepadY.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_Y_KEY");
			txt_gamepadLT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_LEFT_KEY");
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				txt_gamepadRT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_RIGHT_KEY_PVP");
			}
			else
			{
				txt_gamepadRT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_RIGHT_KEY_PVE");
			}
			txt_gamepadPAUSE.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_PAUSE_KEY");
			txt_gamepadDPAD.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_DIRECTION_KEY");
			txt_gamepadSELECT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_X_KEY_MENU");
			txt_gamepadLS.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_DIRECTION_KEY");
			txt_gamepadRS.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_X_KEY_MENU");
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			txt_gamepadA.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_A_KEY_MENU");
			txt_gamepadB.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_B_KEY_MENU");
			txt_gamepadX.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_X_KEY_MENU");
			txt_gamepadY.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_Y_KEY_MENU");
			txt_gamepadLT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_LEFT_KEY_MENU");
			txt_gamepadRT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_RIGHT_KEY_MENU");
			txt_gamepadPAUSE.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_PAUSE_KEY_MENU");
			txt_gamepadDPAD.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_DIRECTION_KEY");
			txt_gamepadSELECT.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_X_KEY_MENU");
			txt_gamepadLS.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_DIRECTION_KEY");
			txt_gamepadRS.Text = LanguageTextManager.GetString("IDS_CONTROLLER_BUTTON_X_KEY_MENU");
		}
	}

	public void Show()
	{
		Show(true);
	}

	public void Show(bool forceShow)
	{
		if ((((GameManager.Instance.CurrentState != GameManager.State.HOME || !GamePadManager.Instance.mmShowed) && (GameManager.Instance.CurrentState != GameManager.State.COMBAT || !GamePadManager.Instance.combatShowed)) || forceShow) && !isShowing)
		{
			SetupText();
			if (IGMPadCtrlManager.Instance.CurPadCtrl != null)
			{
				saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
				Logger.log(LOG_TYPE.HandCtrl, "_saveControl set to " + saveControl.gameObject.name);
				_isSaveControl = true;
			}
			IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
			_panel.BringIn();
			isShowing = true;
			if (GameManager.Instance.CurrentState == GameManager.State.HOME)
			{
				GamePadManager.Instance.mmShowed = true;
			}
			else if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				GamePadManager.Instance.combatShowed = true;
			}
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				Time.timeScale = 0f;
			}
		}
	}

	public void Hide()
	{
		if (isShowing)
		{
			if (_isSaveControl)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = saveControl;
				_isSaveControl = false;
			}
			else
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = null;
			}
			_panel.Dismiss();
			isShowing = false;
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				Time.timeScale = 1f;
			}
		}
	}
}
