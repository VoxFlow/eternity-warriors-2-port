using System.Collections.Generic;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class GamePadManager : MonoBehaviour
{
	private const float holdtimeThreshold = 0.075f;

	private const float invokeInterval = 0.12f;

	private static GamePadManager _instance;

	public bool GamePadEnabled;

	public GamePadInputMappings _pve_mappings;

	private ButtonInput.BUTTONID _pve_gamepad_A;

	private ButtonInput.BUTTONID _pve_gamepad_B;

	private ButtonInput.BUTTONID _pve_gamepad_X;

	private ButtonInput.BUTTONID _pve_gamepad_Y;

	private ButtonInput.BUTTONID _pve_gamepad_LT;

	private ButtonInput.BUTTONID _pve_gamepad_RT;

	public GamePadInputMappings _pvp_mappings;

	private ButtonInput.BUTTONID _pvp_gamepad_A;

	private ButtonInput.BUTTONID _pvp_gamepad_B;

	private ButtonInput.BUTTONID _pvp_gamepad_X;

	private ButtonInput.BUTTONID _pvp_gamepad_Y;

	private ButtonInput.BUTTONID _pvp_gamepad_LT;

	private ButtonInput.BUTTONID _pvp_gamepad_RT;

	private List<AndroidJoystick> _androidJoysticks;

	public bool mmShowed;

	public bool combatShowed;

	private bool eventSent;

	private bool eventSent2;

	private bool gamepadConned;

	private bool sleepEnabled = true;

	private bool prevBtnPressed_A;

	private bool prevBtnPressed_B;

	private bool prevBtnPressed_X;

	private bool prevBtnPressed_Y;

	private bool prevBtnPressed_LT;

	private bool prevBtnPressed_RT;

	private bool prevBtnPressed_PAUSE;

	public Vector3 _position = Vector3.zero;

	public bool stickPressed;

	private float holdStartTime;

	private HOLDDIR lastHoldDir = HOLDDIR.NONE;

	private float lastInvokeTime;

	public static GamePadManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public List<AndroidJoystick> AndroidJoysticks
	{
		get
		{
			return _androidJoysticks;
		}
	}

	private bool DetectGamePad()
	{
		if (_androidJoysticks != null && _androidJoysticks.Count > 0)
		{
			return true;
		}
		return false;
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		CheckMappings();
		GamePadEnabled = DetectGamePad();
		_androidJoysticks = AndroidInputManager.GetConnectedJoysticks();
	}

	private void Update()
	{
		HandleAndroidJoystickInput();
		HandleAndroidButtonInput();
		GamePadEnabled = DetectGamePad();
		CheckSleep();
		if (GamePadEnabled && !eventSent)
		{
			PluginManager.Instance.trackGamepadConnected(true);
			eventSent = true;
			gamepadConned = true;
		}
		else if (!GamePadEnabled && !eventSent2 && gamepadConned)
		{
			PluginManager.Instance.trackGamepadConnected(false);
			eventSent2 = true;
		}
	}

	private void CheckSleep()
	{
		if (GamePadEnabled)
		{
			if (sleepEnabled)
			{
				sleepEnabled = false;
			}
		}
		else if (!sleepEnabled)
		{
			sleepEnabled = true;
		}
	}

	private void CheckMappings()
	{
		GamePadMapping[] mappings = _pve_mappings.mappings;
		foreach (GamePadMapping gamePadMapping in mappings)
		{
			switch (gamePadMapping.input)
			{
			case GCBTNINPUT.A:
				_pve_gamepad_A = gamePadMapping.button;
				break;
			case GCBTNINPUT.B:
				_pve_gamepad_B = gamePadMapping.button;
				break;
			case GCBTNINPUT.X:
				_pve_gamepad_X = gamePadMapping.button;
				break;
			case GCBTNINPUT.Y:
				_pve_gamepad_Y = gamePadMapping.button;
				break;
			case GCBTNINPUT.LT:
				_pve_gamepad_LT = gamePadMapping.button;
				break;
			case GCBTNINPUT.RT:
				_pve_gamepad_RT = gamePadMapping.button;
				break;
			}
		}
		GamePadMapping[] mappings2 = _pvp_mappings.mappings;
		foreach (GamePadMapping gamePadMapping2 in mappings2)
		{
			switch (gamePadMapping2.input)
			{
			case GCBTNINPUT.A:
				_pvp_gamepad_A = gamePadMapping2.button;
				break;
			case GCBTNINPUT.B:
				_pvp_gamepad_B = gamePadMapping2.button;
				break;
			case GCBTNINPUT.X:
				_pvp_gamepad_X = gamePadMapping2.button;
				break;
			case GCBTNINPUT.Y:
				_pvp_gamepad_Y = gamePadMapping2.button;
				break;
			case GCBTNINPUT.LT:
				_pvp_gamepad_LT = gamePadMapping2.button;
				break;
			case GCBTNINPUT.RT:
				_pvp_gamepad_RT = gamePadMapping2.button;
				break;
			}
		}
	}

	private void SimGamePadDPadInput()
	{
		if (GamePadEnabled)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
			{
				num3 = 1;
			}
			if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
			{
				num4 = 1;
			}
			if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
			{
				num2 = 1;
			}
			if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
			{
				num = 1;
			}
			string args = num + "|" + num2 + "|" + num3 + "|" + num4;
			InputDPadHandler(args);
		}
	}

	private void SimGamePadOtherInput()
	{
		if (!GamePadEnabled)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		float num3 = -1f;
		if (Input.GetKeyDown(KeyCode.J))
		{
			num = 2;
			num2 = 1;
			num3 = 0f;
		}
		else if (Input.GetKeyDown(KeyCode.K))
		{
			num = 0;
			num2 = 1;
			num3 = 0f;
		}
		else if (Input.GetKeyDown(KeyCode.L))
		{
			num = 1;
			num2 = 1;
			num3 = 0f;
			if ((bool)IGMPadCtrlManager.Instance && (bool)IGMPadCtrlManager.Instance.CurPadCtrl && IGMPadCtrlManager.Instance.CurPadCtrl.gameObject.name == "PauseWindow")
			{
				PauseWindow component = IGMPadCtrlManager.Instance.CurPadCtrl.gameObject.GetComponent<PauseWindow>();
				if ((bool)component)
				{
					component.OnResume();
					num = -1;
					num2 = -1;
					num3 = -1f;
				}
			}
		}
		else if (Input.GetKeyDown(KeyCode.I))
		{
			num = 3;
			num2 = 1;
			num3 = 0f;
		}
		else if (Input.GetKeyDown(KeyCode.O))
		{
			num = 4;
			num2 = 1;
			num3 = 0f;
		}
		else if (Input.GetKeyDown(KeyCode.H))
		{
			num = 5;
			num2 = 1;
			num3 = 0f;
		}
		if (Input.GetKeyUp(KeyCode.J))
		{
			num = 2;
			num2 = 0;
			num3 = 0f;
		}
		else if (Input.GetKeyUp(KeyCode.K))
		{
			num = 0;
			num2 = 0;
			num3 = 0f;
		}
		else if (Input.GetKeyUp(KeyCode.L))
		{
			num = 1;
			num2 = 0;
			num3 = 0f;
		}
		else if (Input.GetKeyUp(KeyCode.I))
		{
			num = 3;
			num2 = 0;
			num3 = 0f;
		}
		else if (Input.GetKeyUp(KeyCode.O))
		{
			num = 4;
			num2 = 0;
			num3 = 0f;
		}
		else if (Input.GetKeyUp(KeyCode.H))
		{
			num = 5;
			num2 = 0;
			num3 = 0f;
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		else if (Input.GetKeyUp(KeyCode.Escape))
#else
		else if (EW2Keys.GetKeyUp(KeyCode.Escape))
#endif
		{
			PauseHandler(string.Empty);
		}
		if (num != -1)
		{
			string args = num + "|" + num2 + "|" + num3;
			InputHandler(args);
		}
	}

	private void HandleAndroidJoystickInput()
	{
		if (!GamePadEnabled)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (_androidJoysticks.Count > 0)
		{
			float axis = _androidJoysticks[0].GetAxis(AndroidAxis.AXIS_X);
			float axis2 = _androidJoysticks[0].GetAxis(AndroidAxis.AXIS_HAT_X);
			float num5 = 0.3f;
			if (Mathf.Abs(axis) > num5 || Mathf.Abs(axis2) > num5)
			{
				num3 = ((axis2 < -num5 || axis < -num5) ? 1 : 0);
				num4 = ((axis2 > num5 || axis > num5) ? 1 : 0);
			}
			float axis3 = _androidJoysticks[0].GetAxis(AndroidAxis.AXIS_Y);
			float axis4 = _androidJoysticks[0].GetAxis(AndroidAxis.AXIS_HAT_Y);
			if (Mathf.Abs(axis3) > num5 || Mathf.Abs(axis4) > num5)
			{
				num2 = ((axis4 < -num5 || axis3 < -num5) ? 1 : 0);
				num = ((axis4 > num5 || axis3 > num5) ? 1 : 0);
			}
			string args = num + "|" + num2 + "|" + num3 + "|" + num4;
			InputDPadHandler(args);
		}
	}

	private void HandleAndroidButtonInput()
	{
		if (!GamePadEnabled)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		float num3 = -1f;
		if (GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			if (_androidJoysticks.Count > 0)
			{
				if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_A))
				{
					num = 0;
					num2 = 0;
					num3 = 0f;
				}
				else if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_B))
				{
					num = 1;
					num2 = 0;
					num3 = 0f;
				}
				else if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_X))
				{
					num = 2;
					num2 = 0;
					num3 = 0f;
				}
				else if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_Y))
				{
					num = 3;
					num2 = 0;
					num3 = 0f;
				}
				else if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_TL))
				{
					num = 4;
					num2 = 0;
					num3 = 0f;
				}
				else if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_TR))
				{
					num = 5;
					num2 = 0;
					num3 = 0f;
				}
				else if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_START))
				{
					PauseHandler(string.Empty);
				}
			}
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.COMBAT && CombatController.Instance != null && _androidJoysticks.Count > 0)
		{
			if (_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_A))
			{
				num = 0;
				num2 = 1;
				num3 = 0f;
			}
			else if (_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_B))
			{
				num = 1;
				num2 = 1;
				num3 = 0f;
				if ((bool)IGMPadCtrlManager.Instance && (bool)IGMPadCtrlManager.Instance.CurPadCtrl && IGMPadCtrlManager.Instance.CurPadCtrl.gameObject.name == "PauseWindow")
				{
					PauseWindow component = IGMPadCtrlManager.Instance.CurPadCtrl.gameObject.GetComponent<PauseWindow>();
					if ((bool)component)
					{
						component.OnResume();
						num = -1;
						num2 = -1;
						num3 = -1f;
					}
				}
			}
			else if (_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_Y))
			{
				num = 3;
				num2 = 1;
				num3 = 0f;
			}
			else if (_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_X))
			{
				num = 2;
				num2 = 1;
				num3 = 0f;
			}
			else if (_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_TL))
			{
				num = 4;
				num2 = 1;
				num3 = 0f;
			}
			else if (_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_TR))
			{
				num = 5;
				num2 = 1;
				num3 = 0f;
			}
			else if (!_androidJoysticks[0].GetButtonDown(AndroidButton.BUTTON_START))
			{
			}
			// PORT (CD-064, the user 2026-11-30): the shipped code sent ONE event per frame: a release overwrote a press made in
			// the same frame, and a second release was lost (its button stayed pressed: the frozen charge, a held block).
			// The press goes out first, then every release as its own event (InputHandler is the plugin's per-event entry).
			if (num != -1)
			{
				InputHandler(num + "|" + num2 + "|" + num3);
				num = -1;
			}
			num2 = 0;
			num3 = 0f;
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_A))
			{
				InputHandler(0 + "|" + num2 + "|" + num3);
			}
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_B))
			{
				InputHandler(1 + "|" + num2 + "|" + num3);
			}
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_Y))
			{
				InputHandler(3 + "|" + num2 + "|" + num3);
			}
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_X))
			{
				InputHandler(2 + "|" + num2 + "|" + num3);
			}
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_TL))
			{
				InputHandler(4 + "|" + num2 + "|" + num3);
			}
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_TR))
			{
				InputHandler(5 + "|" + num2 + "|" + num3);
			}
			if (_androidJoysticks[0].GetButtonUp(AndroidButton.BUTTON_START))
			{
				PauseHandler(string.Empty);
			}
		}
		if (num != -1)
		{
			string args = num + "|" + num2 + "|" + num3;
			InputHandler(args);
		}
	}

	public void InputHandler(string args)
	{
		int num = args.IndexOf("|");
		int num2 = args.IndexOf("|", num + 1);
		string s = args.Substring(0, num);
		string s2 = args.Substring(num + 1, num2 - num - 1);
		string s3 = args.Substring(num2 + 1);
		GCELEMENT gCELEMENT = (GCELEMENT)int.Parse(s);
		bool flag = int.Parse(s2) == 1;
		float num3 = float.Parse(s3);
		bool flag2 = false;
		if ((gCELEMENT == GCELEMENT.BTN_PRESSED_X && prevBtnPressed_X == flag) || (gCELEMENT == GCELEMENT.BTN_PRESSED_Y && prevBtnPressed_Y == flag) || (gCELEMENT == GCELEMENT.BTN_PRESSED_A && prevBtnPressed_A == flag) || (gCELEMENT == GCELEMENT.BTN_PRESSED_B && prevBtnPressed_B == flag) || (gCELEMENT == GCELEMENT.BTN_PRESSED_LT && prevBtnPressed_LT == flag) || gCELEMENT != GCELEMENT.BTN_PRESSED_RT || prevBtnPressed_RT == flag)
		{
		}
		if (!flag2)
		{
			if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				if (IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
				{
					if (gCELEMENT == GCELEMENT.BTN_PRESSED_A && !flag)
					{
						CombatController.Instance._buttonInput.joypadTutorial.SetActive(false);
						if (!TutorialManager.Instance.IsTutorialAPFinished)
						{
							TutorialManager.Instance.IsTutorialAPFinished = true;
							GameManager.Instance.Save();
						}
						IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn();
					}
				}
				else
				{
					ButtonInput.BUTTONID bUTTONID = ButtonInput.BUTTONID.SPECIAL;
					switch (gCELEMENT)
					{
					case GCELEMENT.BTN_PRESSED_X:
						bUTTONID = (NetworkManager.Instance.IsPVPEnabled ? _pvp_gamepad_X : _pve_gamepad_X);
						break;
					case GCELEMENT.BTN_PRESSED_A:
						bUTTONID = (NetworkManager.Instance.IsPVPEnabled ? _pvp_gamepad_A : _pve_gamepad_A);
						break;
					case GCELEMENT.BTN_PRESSED_LT:
						bUTTONID = (NetworkManager.Instance.IsPVPEnabled ? _pvp_gamepad_LT : _pve_gamepad_LT);
						break;
					case GCELEMENT.BTN_PRESSED_Y:
						bUTTONID = (NetworkManager.Instance.IsPVPEnabled ? _pvp_gamepad_Y : _pve_gamepad_Y);
						break;
					case GCELEMENT.BTN_PRESSED_RT:
						bUTTONID = (NetworkManager.Instance.IsPVPEnabled ? _pvp_gamepad_RT : _pve_gamepad_RT);
						break;
					case GCELEMENT.BTN_PRESSED_B:
						bUTTONID = (NetworkManager.Instance.IsPVPEnabled ? _pvp_gamepad_B : _pve_gamepad_B);
						break;
					}
					if (bUTTONID != ButtonInput.BUTTONID.SPECIAL)
					{
						CombatController.Instance._buttonInput.ButtonAction(flag, bUTTONID);
					}
				}
			}
			else if (GameManager.Instance.CurrentState == GameManager.State.HOME && IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
			{
				if (gCELEMENT == GCELEMENT.BTN_PRESSED_A && !flag)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.A);
				}
				else if (gCELEMENT == GCELEMENT.BTN_PRESSED_B && !flag)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.B);
				}
				else if (gCELEMENT == GCELEMENT.BTN_PRESSED_X && !flag)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.X);
				}
				else if (gCELEMENT == GCELEMENT.BTN_PRESSED_Y && !flag)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.Y);
				}
				else if (gCELEMENT == GCELEMENT.BTN_PRESSED_LT && !flag)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.LT);
				}
				else if (gCELEMENT == GCELEMENT.BTN_PRESSED_RT && !flag)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.RT);
				}
			}
		}
		switch (gCELEMENT)
		{
		case GCELEMENT.BTN_PRESSED_X:
			prevBtnPressed_X = flag;
			break;
		case GCELEMENT.BTN_PRESSED_A:
			prevBtnPressed_A = flag;
			break;
		case GCELEMENT.BTN_PRESSED_LT:
			prevBtnPressed_LT = flag;
			break;
		case GCELEMENT.BTN_PRESSED_Y:
			prevBtnPressed_Y = flag;
			break;
		case GCELEMENT.BTN_PRESSED_RT:
			prevBtnPressed_RT = flag;
			break;
		case GCELEMENT.BTN_PRESSED_B:
			prevBtnPressed_B = flag;
			break;
		}
	}

	public void InputDPadHandler(string args)
	{
		int num = args.IndexOf("|");
		int num2 = args.IndexOf("|", num + 1);
		int num3 = args.IndexOf("|", num2 + 1);
		string s = args.Substring(0, num);
		string s2 = args.Substring(num + 1, num2 - num - 1);
		string s3 = args.Substring(num2 + 1, num3 - num2 - 1);
		string s4 = args.Substring(num3 + 1);
		bool flag = int.Parse(s) == 1;
		bool flag2 = int.Parse(s2) == 1;
		bool flag3 = int.Parse(s3) == 1;
		bool flag4 = int.Parse(s4) == 1;
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			if (IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
			{
				IGMPadCtrlHandler(flag, flag2, flag3, flag4);
				return;
			}
			stickPressed = false;
			if (flag3)
			{
				_position.x = -1f;
				stickPressed |= true;
			}
			else if (flag4)
			{
				_position.x = 1f;
				stickPressed |= true;
			}
			else
			{
				_position.x = 0f;
			}
			if (flag2)
			{
				_position.z = -1f;
				stickPressed |= true;
			}
			else if (flag)
			{
				_position.z = 1f;
				stickPressed |= true;
			}
			else
			{
				_position.z = 0f;
			}
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.HOME && IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
		{
			IGMPadCtrlHandler(flag, flag2, flag3, flag4);
		}
	}

	private void IGMPadCtrlHandler(bool upPressed, bool downPressed, bool leftPressed, bool rightPressed)
	{
		stickPressed = false;
		_position = Vector3.zero;
		if (upPressed || downPressed || leftPressed || rightPressed)
		{
			HOLDDIR hOLDDIR = HOLDDIR.RELEASE;
			if (upPressed)
			{
				hOLDDIR = HOLDDIR.UP;
			}
			else if (downPressed)
			{
				hOLDDIR = HOLDDIR.DOWN;
			}
			else if (leftPressed)
			{
				hOLDDIR = HOLDDIR.LEFT;
			}
			else if (rightPressed)
			{
				hOLDDIR = HOLDDIR.RIGHT;
			}
			if (hOLDDIR == lastHoldDir && Time.realtimeSinceStartup - holdStartTime > 0.075f && Time.realtimeSinceStartup - lastInvokeTime > 0.12f)
			{
				switch (hOLDDIR)
				{
				case HOLDDIR.LEFT:
					IGMPadCtrlManager.Instance.moveLeft = true;
					lastInvokeTime = Time.realtimeSinceStartup;
					break;
				case HOLDDIR.RIGHT:
					IGMPadCtrlManager.Instance.moveRight = true;
					lastInvokeTime = Time.realtimeSinceStartup;
					break;
				case HOLDDIR.UP:
					IGMPadCtrlManager.Instance.moveUp = true;
					lastInvokeTime = Time.realtimeSinceStartup;
					break;
				case HOLDDIR.DOWN:
					IGMPadCtrlManager.Instance.moveDown = true;
					lastInvokeTime = Time.realtimeSinceStartup;
					break;
				}
			}
			lastHoldDir = hOLDDIR;
		}
		else
		{
			holdStartTime = Time.realtimeSinceStartup;
			lastHoldDir = HOLDDIR.NONE;
		}
	}

	public void PauseHandler(string args)
	{
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			if (CombatController.Instance._pauseWindow.IsShowing())
			{
				CombatController.Instance._pauseWindow.OnResume();
			}
			else
			{
				CombatController.Instance._buttonInput.OnReleaseInPauseButton();
			}
		}
		else if (GameManager.Instance.CurrentState == GameManager.State.HOME && IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl.ClickBtn(GCBTNINPUT.PAUSE);
		}
	}
}
