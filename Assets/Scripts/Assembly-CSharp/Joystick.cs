using System;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif

public class Joystick : MonoBehaviour
{
	public delegate void PadPress(bool isPress, Vector3 dir);

	private const float holdtimeThreshold = 0.25f;

	private const float invokeInterval = 0.25f;

	private Vector3 scaleBase = new Vector3(1f, 1f, 1f);

	public float scaleDefault;

	public float scalePhoneAP;

	public float scalePadAP;

	public Transform fixedPosition;

	private bool _isActiceMove;

	private int _fingerId = -1;

	private Vector3 _position = Vector3.zero;

	private Vector3 _guiCenter = Vector3.zero;

	private Transform _transform;

	private Camera _uiCamera;

	private PackedSprite _sprite;

	private static int _zPos = 200;

	public PadPress PadPressAction;

	private bool _tutorial;

	private Vector3 _screenPos = Vector3.zero;

	private bool fixedPos;

	private bool hasJoystickInput;

	private float holdStartTime;

	private HOLDDIR lastHoldDir = HOLDDIR.NONE;

	private float holdDistThreshold = 1f;

	private float lastInvokeTime;

	public GameObject tutorialHintAP_movepad;

	public GameObject tutorialHintAP_devicebg;

	private GameObject pulsepartcleDefault;

	private GameObject pulsepartcleOnTVWhenAP;

	private GameObject pulsepartcleOnDeviceWhenAP;

	private int _pid;

	private int _pid_ap;

	private int _pid_ap1;

	public GameObject gamepadTutorial;

	public Vector3 Position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
		}
	}

	public bool IsActiveMove
	{
		get
		{
			return _isActiceMove;
		}
		set
		{
			_isActiceMove = value;
			if (!fixedPos)
			{
				if (_isActiceMove)
				{
					_sprite.Hide(false);
				}
				else
				{
					_sprite.Hide(true);
				}
			}
		}
	}

	public void SetUIToAP()
	{
		base.transform.position = fixedPosition.position;
		MoveIn();
		IsActiveMove = true;
		fixedPos = true;
		switch (AirPlayManager.Instance.DeviceType)
		{
		case AirPlayManager.DEVICETYPE.Phone4:
		case AirPlayManager.DEVICETYPE.Phone5:
		case AirPlayManager.DEVICETYPE.Phone5S:
		case AirPlayManager.DEVICETYPE.Pod4:
		case AirPlayManager.DEVICETYPE.Pod5:
			base.transform.localScale = scaleBase * scalePhoneAP;
			break;
		case AirPlayManager.DEVICETYPE.Pad12:
		case AirPlayManager.DEVICETYPE.Pad34:
			base.transform.localScale = scaleBase * scalePadAP;
			break;
		default:
			Logger.log(LOG_TYPE.AirPlay, "unknown device type.");
			break;
		}
		SetPartPos();
	}

	public void SetUIToDefault()
	{
		fixedPos = false;
		if (!_tutorial)
		{
			IsActiveMove = false;
		}
		else
		{
			Vector3 position = new Vector3(-280f, -190f, 110f);
			base.transform.position = position;
		}
		base.transform.localScale = scaleBase * scaleDefault;
		SetPartPos();
	}

	public void SetPartPos()
	{
		Vector3 zero = Vector3.zero;
		zero = tutorialHintAP_movepad.transform.position;
		zero += new Vector3(0f, 0f, -1f);
		if ((bool)pulsepartcleOnTVWhenAP)
		{
			pulsepartcleOnTVWhenAP.transform.position = zero;
		}
		Vector3 zero2 = Vector3.zero;
		zero2 = base.transform.position;
		zero2 += new Vector3(0f, 0f, -1f);
		if ((bool)pulsepartcleDefault)
		{
			pulsepartcleDefault.transform.position = zero2;
		}
		if ((bool)pulsepartcleOnDeviceWhenAP)
		{
			pulsepartcleOnDeviceWhenAP.transform.position = zero2;
		}
	}

	public void ConnectionFunction(PadPress pp)
	{
		PadPressAction = (PadPress)Delegate.Combine(PadPressAction, pp);
	}

	public void MovePad(bool isPress, Vector3 dir)
	{
		if (GamePadManager.Instance.GamePadEnabled && GamePadManager.Instance._position != Vector3.zero)
		{
			if (CombatController.Instance.PlayerAcceptInput)
			{
				if (GamePadManager.Instance.stickPressed)
				{
					TutorialManager.Instance.OnPressButton(0);
				}
				if (PadPressAction != null)
				{
					Vector3 dir2 = EW2U4Xf.TransformDirection(CameraController.Inst().MainCamera.transform, GamePadManager.Instance._position);
					dir2.y = 0f;
					EW2U4Xf.Normalize(ref dir2);
					PadPressAction(GamePadManager.Instance.stickPressed, dir2);
				}
			}
		}
		else if (_zPos >= 0 && (!isPress || CombatController.Instance.PlayerAcceptInput))
		{
			if (isPress)
			{
				TutorialManager.Instance.OnPressButton(0);
			}
			Logger.log(LOG_TYPE.AllInput, isPress + dir.ToString());
			if (PadPressAction != null)
			{
				Vector3 dir3 = EW2U4Xf.TransformDirection(CameraController.Inst().MainCamera.transform, dir);
				dir3.y = 0f;
				EW2U4Xf.Normalize(ref dir3);
				PadPressAction(isPress, dir3);
			}
		}
	}

	private void OnDestroy()
	{
		PadPressAction = null;
	}

	public void MoveIn()
	{
		_zPos = 200;
	}

	public void MoveOut()
	{
		IsActiveMove = false;
		_position = Vector3.zero;
		MovePad(false, _position);
		_zPos = -200;
	}

	public void Awake()
	{
		_transform = base.transform;
		_uiCamera = UIManager.mainCamera;
		_sprite = GetComponent<PackedSprite>();
		IsActiveMove = false;
		_tutorial = false;
		_zPos = 200;
		AdjustButtonSizeAndPos();
	}

	public void AdjustButtonSizeAndPos()
	{
	}

	public void Disable()
	{
	}

	private void validCenter()
	{
		float num = Screen.width / 10;
		if (_guiCenter.x < num)
		{
			_guiCenter.x = num;
		}
		if (_guiCenter.z < num)
		{
			_guiCenter.z = num;
		}
	}

	public void Update()
	{
		if (CombatController._inPause && !AirPlayManager.Instance.SplitScreenEnabled)
		{
			return;
		}
		float axis = Input.GetAxis("Horizontal");
		float axis2 = Input.GetAxis("Vertical");
		if (axis == 0f && axis2 == 0f)
		{
			if (hasJoystickInput)
			{
				hasJoystickInput = false;
				_position = Vector3.zero;
				MovePad(false, _position);
			}
			InputHandlerTouchScreen();
		}
		else
		{
			hasJoystickInput = true;
			_position.x = axis;
			_position.z = axis2;
			MovePad(true, _position);
		}
	}

	private void InputHandlerMouseKeyboard()
	{
		bool flag = false;
		bool flag2 = false;
		if (_isActiceMove)
		{
			if (Input.GetMouseButtonUp(0))
			{
				IsActiveMove = false;
				_position = Vector3.zero;
				flag2 = false;
				if (IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
				{
					holdStartTime = Time.realtimeSinceStartup;
				}
				flag = true;
			}
			else if (Input.GetMouseButton(0))
			{
				_position.x = Input.mousePosition.x - _guiCenter.x;
				_position.z = Input.mousePosition.y - _guiCenter.z;
				if (IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
				{
					IGMPadCtrlHandler();
				}
				else
				{
					flag2 = true;
				}
				flag = true;
			}
		}
		else
		{
			bool flag3 = false;
			if (AirPlayManager.Instance.SplitScreenEnabled)
			{
				if ((bool)CameraController.Inst())
				{
					Rect pixelRect = CameraController.Inst().apCam.pixelRect;
					if (Input.GetMouseButtonDown(0) && Input.mousePosition.x < pixelRect.x + pixelRect.width / 2f && Input.mousePosition.y < pixelRect.y + pixelRect.height)
					{
						flag3 = true;
					}
				}
			}
			else if (Input.GetMouseButtonDown(0) && Input.mousePosition.x < (float)(Screen.width / 2) && Input.mousePosition.y < (float)(Screen.height * 3 / 4))
			{
				flag3 = true;
			}
			if (flag3)
			{
				_guiCenter.x = Input.mousePosition.x;
				_guiCenter.z = Input.mousePosition.y;
				validCenter();
				_position = Vector3.zero;
				IsActiveMove = true;
				flag = true;
			}
		}
		if ((flag && !GamePadManager.Instance.GamePadEnabled) || GamePadManager.Instance.GamePadEnabled)
		{
			MovePad(flag2, _position);
		}
		else if (!GamePadManager.Instance.GamePadEnabled)
		{
			if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
			{
				_position.x = -1f;
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
			else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
			{
				_position.x = 1f;
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
			else
			{
				_position.x = 0f;
			}
			if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
			{
				_position.z = -1f;
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
			else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
			{
				_position.z = 1f;
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
			else
			{
				_position.z = 0f;
			}
			MovePad(flag2, _position);
		}
	}

	private void InputHandlerTouchScreen()
	{
		bool isPress = false;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		int touchCount = Input.touchCount;
#else
		int touchCount = EW2Touch.touchCount;
#endif
		bool flag = false;
		for (int i = 0; i < touchCount; i++)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			Touch touch = Input.GetTouch(i);
#else
			Touch touch = EW2Touch.GetTouch(i);
#endif
			if (touch.position.x < (float)(Screen.width / 2) && touch.position.y < (float)(Screen.height * 3 / 4))
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			if (_isActiceMove)
			{
				if (_tutorial)
				{
					TutorialManager.Instance.OnPressButton(0);
				}
				if (touch.fingerId != _fingerId)
				{
					break;
				}
				if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
				{
					IsActiveMove = false;
					_position = Vector3.zero;
					if (IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
					{
						holdStartTime = Time.realtimeSinceStartup;
					}
					else
					{
						isPress = false;
					}
				}
				else
				{
					_position.x = touch.position.x - _guiCenter.x;
					_position.z = touch.position.y - _guiCenter.z;
					if (IGMPadCtrlManager.Instance.CurPadCtrl != null && IGMPadCtrlManager.Instance.PadCtrlEnabled)
					{
						IGMPadCtrlHandler();
					}
					else
					{
						isPress = true;
					}
				}
			}
			else
			{
				IsActiveMove = true;
				_fingerId = touch.fingerId;
				_guiCenter.x = touch.position.x;
				_guiCenter.z = touch.position.y;
				validCenter();
				_position = Vector3.zero;
			}
			break;
		}
		if (!flag)
		{
			_fingerId = -1;
			if (!_tutorial)
			{
				IsActiveMove = false;
			}
			_position = Vector3.zero;
			isPress = false;
		}
		MovePad(isPress, _position);
	}

	private void IGMPadCtrlHandler()
	{
		if (Mathf.Abs(_position.x) > holdDistThreshold || Mathf.Abs(_position.z) > holdDistThreshold)
		{
			HOLDDIR hOLDDIR = HOLDDIR.RELEASE;
			hOLDDIR = ((Mathf.Abs(_position.x) > Mathf.Abs(_position.z)) ? ((_position.x < 0f) ? HOLDDIR.LEFT : HOLDDIR.RIGHT) : ((!(_position.z < 0f)) ? HOLDDIR.UP : HOLDDIR.DOWN));
			if (hOLDDIR == lastHoldDir && Time.realtimeSinceStartup - holdStartTime > 0.25f && Time.realtimeSinceStartup - lastInvokeTime > 0.25f)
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

	public void OnGamePause()
	{
		if (!AirPlayManager.Instance.SplitScreenEnabled)
		{
			ReleaseMove();
		}
	}

	public void ReleaseMove()
	{
		_fingerId = -1;
		_position = Vector3.zero;
		MovePad(false, _position);
		IsActiveMove = false;
	}

	private void LateUpdate()
	{
		if (_uiCamera != null && _isActiceMove && !_tutorial)
		{
			_screenPos.x = _guiCenter.x;
			_screenPos.y = _guiCenter.z;
			_screenPos.z = _zPos;
			Camera rayCamera = UIManager.instance.rayCamera;
			if (!fixedPos)
			{
				_transform.position = rayCamera.ScreenToWorldPoint(_screenPos);
			}
		}
	}

	[ContextMenu("TutorialShow")]
	public void TutorialShow()
	{
		IsActiveMove = true;
		_tutorial = true;
		tutorialHintAP_movepad.SetActive(true);
		tutorialHintAP_devicebg.SetActive(true);
		if (GamePadManager.Instance.GamePadEnabled)
		{
			gamepadTutorial.SetActive(true);
		}
		Vector3 pos = new Vector3(-280f, -190f, 110f);
		_transform.position = pos;
		pos += new Vector3(0f, 0f, -1f);
		ParticleManager.Instance.InitPlayer(CombatController.Instance._buttonInput._particle, -1f, ref pos, out _pid, ref pulsepartcleDefault);
		ParticleManager.Instance.PlayDirectly(_pid);
		if ((bool)pulsepartcleDefault)
		{
			if (AirPlayManager.Instance.SplitScreenEnabled)
			{
				pulsepartcleDefault.SetActive(false);
			}
			CombatController.Instance._buttonInput.uiObj_HideInTV.Add(pulsepartcleDefault);
		}
		Vector3 pos2 = tutorialHintAP_movepad.transform.position;
		pos2 += new Vector3(0f, 0f, -1f);
		ParticleManager.Instance.InitPlayer(CombatController.Instance._buttonInput._particle, -1f, ref pos2, out _pid_ap1, ref pulsepartcleOnTVWhenAP);
		ParticleManager.Instance.PlayDirectly(_pid_ap1);
		if ((bool)pulsepartcleOnTVWhenAP)
		{
			if (!AirPlayManager.Instance.SplitScreenEnabled)
			{
				pulsepartcleOnTVWhenAP.SetActive(false);
			}
			CombatController.Instance._buttonInput.uiObj_ShowInTV.Add(pulsepartcleOnTVWhenAP);
		}
		ParticleManager.Instance.InitPlayer(CombatController.Instance._buttonInput._particle, -1f, ref pos, out _pid_ap, ref pulsepartcleOnDeviceWhenAP);
		ParticleManager.Instance.PlayDirectly(_pid_ap);
		if ((bool)pulsepartcleOnDeviceWhenAP)
		{
			Utils.ChangeLayerAllByName(pulsepartcleOnDeviceWhenAP, "UI2");
		}
	}

	[ContextMenu("TutourialHide")]
	public void TutourialHide()
	{
		_tutorial = false;
		IsActiveMove = false;
		_position = Vector3.zero;
		if (AirPlayManager.Instance.SplitScreenEnabled)
		{
			base.transform.position = fixedPosition.position;
		}
		gamepadTutorial.SetActive(false);
		tutorialHintAP_movepad.SetActive(false);
		tutorialHintAP_devicebg.SetActive(false);
		if ((bool)pulsepartcleDefault)
		{
			CombatController.Instance._buttonInput.uiObj_HideInTV.Remove(pulsepartcleDefault);
		}
		if ((bool)pulsepartcleOnTVWhenAP)
		{
			CombatController.Instance._buttonInput.uiObj_ShowInTV.Remove(pulsepartcleOnTVWhenAP);
		}
		ParticleManager.Instance.StopParticle(_pid, 0f);
		ParticleManager.Instance.StopParticle(_pid_ap, 0f);
		ParticleManager.Instance.StopParticle(_pid_ap1, 0f);
		pulsepartcleDefault = null;
		pulsepartcleOnTVWhenAP = null;
		pulsepartcleOnDeviceWhenAP = null;
	}
}
