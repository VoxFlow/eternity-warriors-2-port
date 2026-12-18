using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirPlayManager : MonoBehaviour
{
	private enum SCENETYPE
	{
		NONE = -1,
		BOOTSTRAP = 0,
		ENTERPOINT = 1,
		COMBAT = 2,
		EMPTY = 3,
		WORLDMAP = 4
	}

	public enum DEVICETYPE
	{
		None = 0,
		Pad12 = 1,
		Pad34 = 2,
		Phone4 = 3,
		Phone5 = 4,
		Phone5S = 5,
		Pod4 = 6,
		Pod5 = 7,
		Android = 8
	}

	private const int devWidth_Pad12 = 1024;

	private const int devHeight_Pad12 = 768;

	private const int devWidth_Pad34 = 2048;

	private const int devHeight_Pad34 = 1536;

	private const int devWidth_Phone5 = 1136;

	private const int devHeight_Phone5 = 640;

	private const int devWidth_Phone4 = 960;

	private const int devHeight_Phone4 = 640;

	private const int extWidth = 1280;

	private const int extHeight = 720;

	private static AirPlayManager _instance;

	private bool _isDebugEnabled;

	private List<Camera> _tvCams;

	private List<Camera> _deviceCams;

	private bool AirPlayModuleOn = true;

	private bool autoSwitchInEditor;

	private bool splitScreenOn;

	private bool splitScreenEnabled;

	private bool log;

	private bool _inEditor;

	private bool _inIOS;

	public bool uiCtrlShowInDeviceWhenAP;

	public DEVICETYPE fakeDevType = DEVICETYPE.Pad34;

	private int w_dev = 1136;

	private int h_dev = 640;

	private int w_ext = 1280;

	private int h_ext = 720;

	private PackedSprite bg_ap;

	private float waitTime = 0.1f;

	private int curLvl = -2;

	public static AirPlayManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public bool IsDebugEnabled
	{
		get
		{
			return _isDebugEnabled;
		}
		set
		{
			_isDebugEnabled = value;
		}
	}

	public List<Camera> tvCams
	{
		get
		{
			return _tvCams;
		}
		set
		{
			_tvCams = value;
		}
	}

	public List<Camera> deviceCams
	{
		get
		{
			return _deviceCams;
		}
		set
		{
			_deviceCams = value;
		}
	}

	public bool SplitScreenEnabled
	{
		get
		{
			return splitScreenEnabled;
		}
	}

	public bool InEditor
	{
		get
		{
			return _inEditor;
		}
	}

	private bool cameraReady
	{
		get
		{
			if (_tvCams != null && _deviceCams != null)
			{
				if (_tvCams.Count > 0 && _deviceCams.Count > 0)
				{
					foreach (Camera tvCam in _tvCams)
					{
						if (tvCam == null)
						{
							if (log)
							{
								Logger.log(LOG_TYPE.AirPlay, "one of tvCams is null!");
							}
							return false;
						}
					}
					foreach (Camera deviceCam in _deviceCams)
					{
						if (deviceCam == null)
						{
							if (log)
							{
								Logger.log(LOG_TYPE.AirPlay, "one of deviceCams is null!");
							}
							return false;
						}
					}
					return true;
				}
				if (log)
				{
					Logger.log(LOG_TYPE.AirPlay, "tvCams or deviceCams array's Length is 0!");
				}
				return false;
			}
			if (log)
			{
				Logger.log(LOG_TYPE.AirPlay, "tvCams or deviceCams array is null!");
			}
			return false;
		}
	}

	private bool displayReady
	{
		get
		{
			if (EW2U4Display.Count > 1) // PORT (CD-065): Unity 4.2.1's display count on Windows / Android (1)
			{
				return true;
			}
			if (log)
			{
				Logger.log(LOG_TYPE.AirPlay, "No 2nd display connected!");
			}
			return false;
		}
	}

	private bool splitScreenReady
	{
		get
		{
			if (_inEditor)
			{
				return splitScreenOn && cameraReady;
			}
			return splitScreenOn && cameraReady && displayReady;
		}
	}

	public DEVICETYPE DeviceType
	{
		get
		{
			if (_inEditor)
			{
				return fakeDevType;
			}
			if (_inIOS)
			{
				string machineName = DeviceNameChecker.GetMachineName();
				if (machineName.Contains("Phone6"))
				{
					return DEVICETYPE.Phone5S;
				}
				if (machineName.Contains("Phone5"))
				{
					return DEVICETYPE.Phone5;
				}
				if (machineName.Contains("Phone4"))
				{
					return DEVICETYPE.Phone4;
				}
				if (machineName.Contains("Pod5"))
				{
					return DEVICETYPE.Pod5;
				}
				if (machineName.Contains("Pod4"))
				{
					return DEVICETYPE.Pod4;
				}
				if (machineName.Contains("Pad1") || machineName.Contains("Pad2"))
				{
					return DEVICETYPE.Pad12;
				}
				if (machineName.Contains("Pad3") || machineName.Contains("Pad4"))
				{
					return DEVICETYPE.Pad34;
				}
				return DEVICETYPE.None;
			}
			return DEVICETYPE.Android;
		}
	}

	public int CurLvl
	{
		get
		{
			return curLvl;
		}
	}

	private void Enable()
	{
		Logger.log(LOG_TYPE.AirPlay, "now enable splitscreen");
		ConsoleManager.Instance.OutputToConsole("now enable splitscreen", EW_OUTPUT_TYPE.NETWORK);
		InitCamera();
		InitUI();
		splitScreenEnabled = true;
	}

	private void InitCamera()
	{
		Logger.log(LOG_TYPE.AirPlay, "initializing cameras");
		ConsoleManager.Instance.OutputToConsole("initializing cameras", EW_OUTPUT_TYPE.NETWORK);
		foreach (Camera deviceCam in _deviceCams)
		{
			Logger.log(LOG_TYPE.AirPlay, "device cam name: " + deviceCam.gameObject.name);
			ConsoleManager.Instance.OutputToConsole("device cam name: ", EW_OUTPUT_TYPE.NETWORK);
			if (curLvl != 4)
			{
				deviceCam.enabled = true;
			}
		}
		w_dev = 1136;
		h_dev = 640;
		w_ext = 1280;
		h_ext = 720;
		if (_inEditor)
		{
			switch (fakeDevType)
			{
			case DEVICETYPE.Phone4:
			case DEVICETYPE.Pod4:
				w_dev = 960;
				h_dev = 640;
				break;
			case DEVICETYPE.Phone5:
			case DEVICETYPE.Phone5S:
			case DEVICETYPE.Pod5:
				w_dev = 1136;
				h_dev = 640;
				break;
			case DEVICETYPE.Pad12:
				w_dev = 1024;
				h_dev = 768;
				break;
			case DEVICETYPE.Pad34:
				w_dev = 2048;
				h_dev = 1536;
				break;
			default:
				w_dev = 1136;
				h_dev = 640;
				break;
			}
			foreach (Camera tvCam in _tvCams)
			{
				float num = (float)w_ext / (float)h_ext;
				float num2 = tvCam.pixelHeight / 2f;
				float width = tvCam.pixelHeight / 2f * num;
				tvCam.pixelRect = new Rect(0f, num2, width, num2);
			}
			foreach (Camera deviceCam2 in _deviceCams)
			{
				float num3 = (float)w_dev / (float)h_dev;
				float height = deviceCam2.pixelHeight / 2f;
				float width2 = deviceCam2.pixelHeight / 2f * num3;
				deviceCam2.pixelRect = new Rect(0f, 0f, width2, height);
			}
		}
		else if (_inIOS)
		{
			w_ext = Display.displays[1].systemWidth;
			h_ext = Display.displays[1].systemHeight;
			Display.displays[1].SetRenderingResolution(w_ext, h_ext);
			Logger.log(LOG_TYPE.AirPlay, "ext display resolution set to " + w_ext + " x " + h_ext);
			ConsoleManager.Instance.OutputToConsole("ext display resolution set to " + w_ext + " x " + h_ext, EW_OUTPUT_TYPE.NETWORK);
			foreach (Camera tvCam2 in _tvCams)
			{
				Logger.log(LOG_TYPE.AirPlay, "tv cam name: " + tvCam2.gameObject.name);
				ConsoleManager.Instance.OutputToConsole("tv cam name: ", EW_OUTPUT_TYPE.NETWORK);
				tvCam2.SetTargetBuffers(Display.displays[1].colorBuffer, Display.displays[1].depthBuffer);
				tvCam2.aspect = (float)w_ext / (float)h_ext;
			}
		}
		EnableExternalDisplays();
	}

	private void InitUI()
	{
		Logger.log(LOG_TYPE.AirPlay, "initializing ui");
		ConsoleManager.Instance.OutputToConsole("initializing ui", EW_OUTPUT_TYPE.NETWORK);
		if ((bool)UIManager.instance)
		{
			if (CameraController.Inst() != null)
			{
				UIManager.instance.uiCameras[0].mask = 536870912;
				UIManager.instance.ReplaceCamera(0, CameraController.Inst().apCam);
				UIManager.instance.rayCamera = UIManager.instance.uiCameras[0].camera;
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "cameracontroller is null!");
				ConsoleManager.Instance.OutputToConsole("cameracontroller is null!", EW_OUTPUT_TYPE.NETWORK);
			}
		}
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.SetUIToAP();
			CombatController.Instance._joyStick.SetUIToAP();
			if (uiCtrlShowInDeviceWhenAP)
			{
				CombatController.Instance._joyStick.MoveIn();
				CombatController.Instance._buttonInput.MoveIn();
			}
		}
		if ((bool)bg_ap)
		{
			bg_ap.Hide(false);
		}
	}

	private void Disable()
	{
		Logger.log(LOG_TYPE.AirPlay, "now disable splitscreen");
		ConsoleManager.Instance.OutputToConsole("now disable splitscreen", EW_OUTPUT_TYPE.NETWORK);
		log = true;
		DeinitCamera();
		DeinitUI();
		log = false;
		splitScreenEnabled = false;
	}

	private void DeinitCamera()
	{
		Logger.log(LOG_TYPE.AirPlay, "deinitializing cameras");
		ConsoleManager.Instance.OutputToConsole("deinitializing cameras", EW_OUTPUT_TYPE.NETWORK);
		if (cameraReady)
		{
			foreach (Camera deviceCam in _deviceCams)
			{
				Logger.log(LOG_TYPE.AirPlay, "device cam name: " + deviceCam.gameObject.name);
				ConsoleManager.Instance.OutputToConsole("device cam name: ", EW_OUTPUT_TYPE.NETWORK);
				if (curLvl != 4)
				{
					deviceCam.enabled = false;
				}
			}
		}
		if (_inEditor)
		{
			foreach (Camera tvCam in _tvCams)
			{
				tvCam.rect = new Rect(0f, 0f, 1f, 1f);
			}
			foreach (Camera deviceCam2 in _deviceCams)
			{
				deviceCam2.rect = new Rect(0f, 0f, 1f, 1f);
			}
		}
		else if (_inIOS && cameraReady)
		{
			foreach (Camera tvCam2 in _tvCams)
			{
				Logger.log(LOG_TYPE.AirPlay, "device cam name: " + tvCam2.gameObject.name);
				ConsoleManager.Instance.OutputToConsole("device cam name: ", EW_OUTPUT_TYPE.NETWORK);
				tvCam2.SetTargetBuffers(Display.main.colorBuffer, Display.main.depthBuffer);
				tvCam2.ResetAspect();
			}
		}
		DisableExternalDisplays();
	}

	private void DeinitUI()
	{
		Logger.log(LOG_TYPE.AirPlay, "deinitializing ui");
		ConsoleManager.Instance.OutputToConsole("deinitializing ui", EW_OUTPUT_TYPE.NETWORK);
		if ((bool)UIManager.instance)
		{
			if (CameraController.Inst() != null)
			{
				UIManager.instance.uiCameras[0].mask = 1073807360;
				UIManager.instance.ReplaceCamera(0, CameraController.Inst().uiCam);
				UIManager.instance.rayCamera = UIManager.instance.uiCameras[0].camera;
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "cameracontroller is null!");
				ConsoleManager.Instance.OutputToConsole("cameracontroller is null!", EW_OUTPUT_TYPE.NETWORK);
			}
		}
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.SetUIToDefault();
			CombatController.Instance._joyStick.SetUIToDefault();
			CombatController.Instance._buttonInput.SetBtnInvokeToDefault();
			if (uiCtrlShowInDeviceWhenAP)
			{
				CombatController.Instance._joyStick.MoveOut();
				CombatController.Instance._buttonInput.MoveOut();
			}
		}
		if ((bool)bg_ap)
		{
			bg_ap.Hide(true);
		}
	}

	private void DisableExternalDisplays()
	{
	}

	private void EnableExternalDisplays()
	{
	}

	public void EnableSplitScreen()
	{
		if (AirPlayModuleOn)
		{
			if (!splitScreenEnabled && AirPlayModuleOn)
			{
				splitScreenOn = true;
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "splitscreen feature already on!");
			}
		}
	}

	public void DisableSplitScreen()
	{
		if (AirPlayModuleOn)
		{
			if (splitScreenEnabled)
			{
				splitScreenOn = false;
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "splitscreen feature already off!");
			}
		}
	}

	private void Awake()
	{
		_instance = this;
		_inEditor = false;
		_inIOS = false;
		AirPlayModuleOn = false;
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void DisolaysUpdatedDelegate()
	{
		if (EW2U4Display.Count <= 1 || _tvCams == null) // PORT (CD-065): Unity 4.2.1's display count (1)
		{
			return;
		}
		foreach (Camera tvCam in _tvCams)
		{
			tvCam.SetTargetBuffers(Display.displays[1].colorBuffer, Display.displays[1].depthBuffer);
			tvCam.aspect = (float)w_ext / (float)h_ext;
		}
	}

	private void Start()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(5000f, 5000f, 1f, 1f), string.Empty))
		{
		}
		if (!AppManager._isStageBuild || !_isDebugEnabled)
		{
			return;
		}
		GUI.Label(new Rect(10f, 10f, 250f, 20f), "connected displays" + EW2U4Display.Count /* PORT (CD-065) */);
		if (cameraReady)
		{
			GUI.Label(new Rect(10f, 40f, 250f, 20f), "ui camera:" + _deviceCams[0].name);
			GUI.Label(new Rect(10f, 70f, 250f, 20f), "scene camera:" + _tvCams[0].name);
		}
		else
		{
			GUI.Label(new Rect(10f, 40f, 250f, 20f), "ui camera:null");
			GUI.Label(new Rect(10f, 70f, 250f, 20f), "scene camera:null");
		}
		if (GUI.Button(new Rect(10f, 100f, 120f, 30f), "Toggle SplitScreen"))
		{
			if (splitScreenEnabled)
			{
				DisableSplitScreen();
			}
			else
			{
				EnableSplitScreen();
			}
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			if (splitScreenOn)
			{
				DisableSplitScreen();
			}
			else
			{
				EnableSplitScreen();
			}
		}
		if (splitScreenReady)
		{
			if (!splitScreenEnabled)
			{
				Enable();
			}
		}
		else if (splitScreenEnabled)
		{
			Disable();
		}
	}

	public void ActivateBtnAnim(UIButton btn)
	{
	}

	private void SetCamDisplayMapping(int level)
	{
		if (_tvCams == null)
		{
			_tvCams = new List<Camera>();
		}
		else
		{
			_tvCams.Clear();
		}
		if (_deviceCams == null)
		{
			_deviceCams = new List<Camera>();
		}
		else
		{
			_deviceCams.Clear();
		}
		uiCtrlShowInDeviceWhenAP = false;
		switch (level)
		{
		case 0:
			break;
		case 1:
			break;
		case 2:
			if ((bool)CameraController.Inst())
			{
				_deviceCams.Add(CameraController.Inst().apCam);
				_tvCams.Add(CameraController.Inst().MainCamera);
				_tvCams.Add(CameraController.Inst().uiCam);
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "No CameraController in combat!");
			}
			if (_inIOS || (_inEditor && autoSwitchInEditor))
			{
				EnableSplitScreen();
			}
			break;
		case 4:
		{
			GameObject gameObject = GameObject.Find("UICamera");
			GameObject gameObject2 = GameObject.Find("camera_comp");
			GameObject gameObject3 = GameObject.Find("BG_ap");
			if ((bool)gameObject)
			{
				_deviceCams.Add(gameObject.GetComponent<Camera>());
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "uicam null");
			}
			if ((bool)gameObject2)
			{
				_tvCams.Add(gameObject2.GetComponent<Camera>());
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "compcam null");
			}
			if ((bool)gameObject3)
			{
				bg_ap = gameObject3.GetComponent<PackedSprite>();
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "BG_ap null");
			}
			if (_inIOS || (_inEditor && autoSwitchInEditor))
			{
				EnableSplitScreen();
			}
			break;
		}
		case 3:
			DisableSplitScreen();
			break;
		default:
			StartCoroutine(WaitForCombatSceneLoaded());
			break;
		}
	}

	private IEnumerator WaitForCombatSceneLoaded()
	{
		yield return new EW2U4WaitForSeconds(waitTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (SceneManager._instance.LoadStatus != null)
		{
			AsyncOperation[] aos = SceneManager._instance.LoadStatus;
			if (aos.Length > 1)
			{
				bool isDone = true;
				AsyncOperation[] array = aos;
				foreach (AsyncOperation ao in array)
				{
					if (ao != null)
					{
						isDone &= ao.isDone;
					}
					else
					{
						Logger.log(LOG_TYPE.AirPlay, "ao is null");
					}
				}
				if (isDone)
				{
					SetCamDisplayMapping(2);
				}
				else
				{
					StartCoroutine(WaitForCombatSceneLoaded());
				}
			}
			else
			{
				Logger.log(LOG_TYPE.AirPlay, "No combat scene found in additive scene array!");
			}
		}
		else
		{
			Logger.log(LOG_TYPE.AirPlay, "loadstatus is null!");
		}
	}

	private void EW2_OnLevelWasLoaded(int level) // CD-035: sent by EW2U4LevelLoaded in Unity 4.2.1 order
	{
		string mainScene = SceneManager._instance.mainScene;
		Logger.log(LOG_TYPE.AirPlay, "scene: " + mainScene + " loaded");
		curLvl = LevelNameToIndex(mainScene);
		if (AirPlayModuleOn)
		{
			SetCamDisplayMapping(curLvl);
		}
	}

	private int LevelNameToIndex(string name)
	{
		int result = -1;
		switch (name)
		{
		case "bootstrap":
			result = 0;
			break;
		case "enterPointScene":
			result = 1;
			break;
		case "combatScene":
			result = 2;
			break;
		case "emptyScene":
			result = 3;
			break;
		case "WorldMap_first_playable":
			result = 4;
			break;
		}
		return result;
	}
}
