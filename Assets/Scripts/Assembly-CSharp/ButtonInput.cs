using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class ButtonInput : MonoBehaviour
{
	public enum BUTTONID
	{
		ATTACK = 0,
		SKILL1 = 1,
		SKILL2 = 2,
		SKILL3 = 3,
		SKILL4 = 4,
		POWER = 5,
		POWER2 = 6,
		BAG = 7,
		PAUSE = 8,
		SKILL_DASH = 9,
		SPECIAL = 10,
		MAX = 11
	}

	public enum IGM
	{
		NONE = 0,
		PAUSE = 1,
		SUMMPVE = 2,
		SUMMCOOP = 3,
		SUMMPVP = 4,
		RESURGE = 5,
		POPUP = 6
	}

	public delegate void ButtonPress(bool isPress, BUTTONID buttonId);

	public GameObject hpGamepadIcon;

	public GameObject rageGamepadIcon;

	public Transform[] btnPosPvEDefaultPhone;

	public Transform[] btnPosPvPDefaultPhone;

	public Transform[] btnPosPvEAPPhone;

	public Transform[] btnPosPvPAPPhone;

	public Transform[] btnPosPvEDefaultPad;

	public Transform[] btnPosPvPDefaultPad;

	public Transform[] btnPosPvEAPPad;

	public Transform[] btnPosPvPAPPad;

	private float bgoffset = 30f;

	public UIButton[] btns;

	public PackedSprite _hcIcon1;

	public PackedSprite _hcIcon2;

	public SpriteText _hpCount;

	public SpriteText _rageCount;

	public SpriteText _chargeCDTime;

	public PackedSprite _chargeCDMask;

	public SpriteText _specialCDTime;

	public PackedSprite _specialCDMask;

	public SpriteText _defenseCDTime;

	public PackedSprite _defenseCDMask;

	public PackedSprite _apbg;

	public UIButton _btn5_ap;

	public UIButton _btn6_ap;

	public PackedSprite _hcIcon1_ap;

	public PackedSprite _hcIcon2_ap;

	public SpriteText _hpCount_ap;

	public SpriteText _rageCount_ap;

	public GameObject joypadTutorial;

	public IGM igmNowShowing;

	public List<GameObject> uiObj_HideInTV;

	public List<GameObject> uiObj_MoveToDevice;

	public List<GameObject> uiObj_ShowInTV;

	public List<GameObject> uiObj_ShowInDevice;

	public List<EZScreenPlacement> uiObj_AdjustAnchor;

	public GameObject _particle;

	public GameObject _blockArrow;

	private GameObject _blockArrowObj;

	private GameObject _blockArrowObj_ap;

	private bool _latsActive0;

	private bool _latsActive1;

	private bool _latsActive2;

	private bool _latsActive3;

	private bool _latsActive4;

	private bool _latsActive9;

	private bool _forceLock2;

	public SpriteBase _bufferFlash;

	public UIButton _bufferButton;

	public UIButton _positonButton;

	private PromotionUI _promotion;

	private GameObject _arrowObj_ap;

	public GameObject tutorialHintAP_attack;

	public GameObject tutorialHintAP_skill1;

	public GameObject tutorialHintAP_skill2;

	public GameObject tutorialHintAP_skill3;

	public GameObject tutorialHintAP_devicebg;

	private GameObject pulsepartcleDefault;

	private GameObject pulsepartcleOnTVWhenAP;

	private GameObject pulsepartcleOnDeviceWhenAP;

	private BUTTONID curHintBtn = BUTTONID.SPECIAL;

	public Transform pos_gamepad_dash;

	public Transform pos_gamepad_block;

	public Transform pos_gamepad_charge;

	public Transform pos_gamepad_dodge;

	private int _pid;

	private int _pid_ap;

	private int _pid_ap1;

	public ButtonPress ButtonPressAction;

	public void SetBtnPosDefault()
	{
		switch (AirPlayManager.Instance.DeviceType)
		{
		case AirPlayManager.DEVICETYPE.Phone5:
		case AirPlayManager.DEVICETYPE.Phone5S:
		case AirPlayManager.DEVICETYPE.Pod5:
			_apbg.width = 1136f;
			_apbg.height = 640f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPDefaultPhone();
			}
			else
			{
				SetBtnPosPvEDefaultPhone();
			}
			break;
		case AirPlayManager.DEVICETYPE.Phone4:
		case AirPlayManager.DEVICETYPE.Pod4:
			_apbg.width = 960f;
			_apbg.height = 640f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPDefaultPhone();
			}
			else
			{
				SetBtnPosPvEDefaultPhone();
			}
			break;
		case AirPlayManager.DEVICETYPE.Pad12:
			_apbg.width = 1024f;
			_apbg.height = 768f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPDefaultPad();
			}
			else
			{
				SetBtnPosPvEDefaultPad();
			}
			break;
		case AirPlayManager.DEVICETYPE.Pad34:
			_apbg.width = 2048f;
			_apbg.height = 1536f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPDefaultPad();
			}
			else
			{
				SetBtnPosPvEDefaultPad();
			}
			break;
		default:
			Logger.log(LOG_TYPE.AirPlay, "unknown device type.");
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPDefaultPhone();
			}
			else
			{
				SetBtnPosPvEDefaultPhone();
			}
			break;
		}
		if (GamePadManager.Instance.GamePadEnabled)
		{
			btns[1].transform.position = pos_gamepad_dash.position;
			btns[2].transform.position = pos_gamepad_block.position;
			btns[3].transform.position = pos_gamepad_charge.position;
			btns[4].transform.position = pos_gamepad_dodge.position;
			btns[1].transform.localScale = pos_gamepad_dash.localScale;
			btns[2].transform.localScale = pos_gamepad_block.localScale;
			btns[3].transform.localScale = pos_gamepad_charge.localScale;
			btns[4].transform.localScale = pos_gamepad_dodge.localScale;
		}
		btns[0].gameObject.SetActive(!GamePadManager.Instance.GamePadEnabled);
	}

	private void SetBtnPosPvEDefaultPhone()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvEDefaultPhone[i].transform.position;
			btns[i].transform.localScale = btnPosPvEDefaultPhone[i].transform.localScale;
		}
		SetPartPos();
	}

	private void SetBtnPosPvPDefaultPhone()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvPDefaultPhone[i].transform.position;
			btns[i].transform.localScale = btnPosPvPDefaultPhone[i].transform.localScale;
		}
		SetPartPos();
	}

	private void SetBtnPosPvEDefaultPad()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvEDefaultPad[i].transform.position;
			btns[i].transform.localScale = btnPosPvEDefaultPad[i].transform.localScale;
		}
		SetPartPos();
	}

	private void SetBtnPosPvPDefaultPad()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvPDefaultPad[i].transform.position;
			btns[i].transform.localScale = btnPosPvPDefaultPad[i].transform.localScale;
		}
		SetPartPos();
	}

	public void SetBtnPosAP()
	{
		switch (AirPlayManager.Instance.DeviceType)
		{
		case AirPlayManager.DEVICETYPE.Phone5:
		case AirPlayManager.DEVICETYPE.Phone5S:
		case AirPlayManager.DEVICETYPE.Pod5:
			_apbg.width = 1136f;
			_apbg.height = 640f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPAPPhone();
			}
			else
			{
				SetBtnPosPvEAPPhone();
			}
			break;
		case AirPlayManager.DEVICETYPE.Phone4:
		case AirPlayManager.DEVICETYPE.Pod4:
			_apbg.width = 960f;
			_apbg.height = 640f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPAPPhone();
			}
			else
			{
				SetBtnPosPvEAPPhone();
			}
			break;
		case AirPlayManager.DEVICETYPE.Pad12:
			_apbg.width = 1024f;
			_apbg.height = 768f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPAPPad();
			}
			else
			{
				SetBtnPosPvEAPPad();
			}
			break;
		case AirPlayManager.DEVICETYPE.Pad34:
			_apbg.width = 2048f;
			_apbg.height = 1536f;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPAPPad();
			}
			else
			{
				SetBtnPosPvEAPPad();
			}
			break;
		default:
			Logger.log(LOG_TYPE.AirPlay, "unknown device type.");
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				SetBtnPosPvPAPPhone();
			}
			else
			{
				SetBtnPosPvEAPPhone();
			}
			break;
		}
		_apbg.width += bgoffset * 3f;
		_apbg.height += bgoffset;
		SetPartPos();
	}

	private void SetBtnPosPvEAPPhone()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvEAPPhone[i].transform.position;
			btns[i].transform.localScale = btnPosPvEAPPhone[i].transform.localScale;
		}
	}

	private void SetBtnPosPvPAPPhone()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvPAPPhone[i].transform.position;
			btns[i].transform.localScale = btnPosPvPAPPhone[i].transform.localScale;
		}
	}

	private void SetBtnPosPvEAPPad()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvEAPPad[i].transform.position;
			btns[i].transform.localScale = btnPosPvEAPPad[i].transform.localScale;
		}
	}

	private void SetBtnPosPvPAPPad()
	{
		for (int i = 0; i < btns.Length; i++)
		{
			btns[i].transform.position = btnPosPvEAPPad[i].transform.position;
			btns[i].transform.localScale = btnPosPvEAPPad[i].transform.localScale;
		}
	}

	private void SetPartPos()
	{
		if (curHintBtn != BUTTONID.SPECIAL)
		{
			Vector3 position = Vector3.zero;
			Vector3 position2 = Vector3.zero;
			Vector3 position3 = Vector3.zero;
			if (curHintBtn == BUTTONID.ATTACK)
			{
				position = new Vector3(btns[0].transform.position.x, btns[0].transform.position.y, btns[0].transform.position.z - 1f);
				position2 = new Vector3(tutorialHintAP_attack.transform.position.x, tutorialHintAP_attack.transform.position.y, tutorialHintAP_attack.transform.position.z - 1f);
			}
			else if (curHintBtn == BUTTONID.SKILL1)
			{
				position = new Vector3(btns[1].transform.position.x, btns[1].transform.position.y, btns[1].transform.position.z - 1f);
				position2 = new Vector3(tutorialHintAP_skill1.transform.position.x, tutorialHintAP_skill1.transform.position.y, tutorialHintAP_skill1.transform.position.z - 1f);
			}
			else if (curHintBtn == BUTTONID.SKILL2)
			{
				position = new Vector3(btns[2].transform.position.x, btns[2].transform.position.y, btns[2].transform.position.z - 1f);
				position2 = new Vector3(tutorialHintAP_skill2.transform.position.x, tutorialHintAP_skill2.transform.position.y, tutorialHintAP_skill2.transform.position.z - 1f);
				position3 = btns[2].transform.position;
				Vector3 vector = new Vector3(0f, 125f, 0f);
				position3 += vector;
			}
			else if (curHintBtn == BUTTONID.SKILL3)
			{
				position = new Vector3(btns[3].transform.position.x, btns[3].transform.position.y, btns[3].transform.position.z - 1f);
				position2 = new Vector3(tutorialHintAP_skill3.transform.position.x, tutorialHintAP_skill3.transform.position.y, tutorialHintAP_skill3.transform.position.z - 1f);
			}
			if ((bool)pulsepartcleDefault)
			{
				pulsepartcleDefault.transform.position = position;
			}
			if ((bool)pulsepartcleOnDeviceWhenAP)
			{
				pulsepartcleOnDeviceWhenAP.transform.position = position;
			}
			if ((bool)pulsepartcleOnTVWhenAP)
			{
				pulsepartcleOnTVWhenAP.transform.position = position2;
			}
			if ((bool)_blockArrowObj)
			{
				_blockArrowObj.transform.position = position3;
			}
		}
	}

	public void ShowJoyPadTutorial()
	{
		float delay = 0f;
		switch (igmNowShowing)
		{
		case IGM.PAUSE:
		case IGM.RESURGE:
		case IGM.POPUP:
			delay = 0f;
			break;
		case IGM.SUMMPVE:
		case IGM.SUMMCOOP:
		case IGM.SUMMPVP:
			delay = 3f;
			break;
		}
		StartCoroutine(WaitForShowJPT(delay));
	}

	private IEnumerator WaitForShowJPT(float delay)
	{
		yield return new EW2U4WaitForSeconds(delay); // CD-041: Unity 4.2.1 WaitForSeconds frame
		joypadTutorial.SetActive(true);
	}

	public void SetUIToDefault()
	{
		SetAnchor();
		SetBtnPosDefault();
		if (uiObj_HideInTV != null)
		{
			foreach (GameObject item in uiObj_HideInTV)
			{
				item.SetActive(true);
			}
		}
		if (uiObj_MoveToDevice != null)
		{
			foreach (GameObject item2 in uiObj_MoveToDevice)
			{
				Utils.ChangeLayerAllByName(item2, "UI");
			}
		}
		if (uiObj_ShowInDevice != null)
		{
			foreach (GameObject item3 in uiObj_ShowInDevice)
			{
				Utils.ChangeLayerAllByName(item3, "UI2");
				item3.SetActive(false);
			}
		}
		if (uiObj_ShowInTV == null)
		{
			return;
		}
		foreach (GameObject item4 in uiObj_ShowInTV)
		{
			item4.SetActive(false);
		}
	}

	public void SetUIToAP()
	{
		SetAnchor();
		SetBtnPosAP();
		if (uiObj_HideInTV != null)
		{
			foreach (GameObject item in uiObj_HideInTV)
			{
				item.SetActive(false);
			}
		}
		if (uiObj_MoveToDevice != null)
		{
			foreach (GameObject item2 in uiObj_MoveToDevice)
			{
				Utils.ChangeLayerAllByName(item2, "UI2");
			}
		}
		if (uiObj_ShowInDevice != null)
		{
			foreach (GameObject item3 in uiObj_ShowInDevice)
			{
				item3.SetActive(true);
			}
		}
		if (uiObj_ShowInTV == null)
		{
			return;
		}
		foreach (GameObject item4 in uiObj_ShowInTV)
		{
			item4.SetActive(true);
		}
	}

	public void SetAnchor()
	{
		if (uiObj_AdjustAnchor == null)
		{
			return;
		}
		foreach (EZScreenPlacement item in uiObj_AdjustAnchor)
		{
			Camera renderCamera = item.renderCamera;
			if (item.transform.root.gameObject == base.gameObject)
			{
				item.renderCamera = CameraController.Inst().apCam;
			}
			if (item.alwaysRecursive)
			{
				item.PositionOnScreenRecursively();
			}
			else
			{
				item.PositionOnScreen();
			}
			if (item.transform.root.gameObject == base.gameObject)
			{
				item.renderCamera = renderCamera;
			}
		}
	}

	public void ResetUIAP()
	{
		uiObj_HideInTV = (uiObj_MoveToDevice = (uiObj_ShowInTV = null));
	}

	public void SetHudState(HudState hudState)
	{
		btns[0].gameObject.SetActive(hudState._attack && !GamePadManager.Instance.GamePadEnabled);
		btns[1].gameObject.SetActive(hudState._skill_1);
		btns[2].gameObject.SetActive(hudState._skill_2);
		btns[3].gameObject.SetActive(hudState._skill_3);
		btns[4].gameObject.SetActive(hudState._skill_4);
		btns[5].gameObject.SetActive(hudState._hp);
		btns[6].gameObject.SetActive(hudState._mana);
		btns[7].gameObject.SetActive(hudState._bag);
		btns[8].gameObject.SetActive(hudState._pause);
		btns[9].gameObject.SetActive(hudState._special);
	}

	private void OnDestroy()
	{
		ButtonPressAction = null;
		PromotionManager.Instance.getPromotionData("Buff_potions_discount").removeUI(_promotion);
	}

	[ContextMenu("ShowBlockArrow")]
	public void ShowBlockArrow()
	{
		ShowArrow(BUTTONID.SKILL2);
	}

	public void DestroyBlockArrow()
	{
		DestroyArrow();
	}

	public void DestroyArrow()
	{
		if (_blockArrowObj != null)
		{
			uiObj_MoveToDevice.Remove(_blockArrowObj);
			UnityEngine.Object.Destroy(_blockArrowObj);
		}
		if (_blockArrowObj_ap != null)
		{
			uiObj_ShowInTV.Remove(_blockArrowObj_ap);
			UnityEngine.Object.Destroy(_blockArrowObj_ap);
		}
		if (_arrowObj_ap != null)
		{
			uiObj_ShowInDevice.Remove(_arrowObj_ap);
			UnityEngine.Object.Destroy(_arrowObj_ap);
		}
	}

	public void ShowArrow(BUTTONID id)
	{
		Vector3 vector = Vector3.zero;
		UIButton uIButton = null;
		switch (id)
		{
		case BUTTONID.SKILL1:
			uIButton = btns[1];
			vector = tutorialHintAP_skill1.transform.position;
			break;
		case BUTTONID.SKILL2:
			uIButton = btns[2];
			vector = tutorialHintAP_skill2.transform.position;
			break;
		case BUTTONID.SKILL3:
			uIButton = btns[3];
			vector = tutorialHintAP_skill3.transform.position;
			break;
		}
		if (uIButton != null)
		{
			_blockArrowObj = UnityEngine.Object.Instantiate(_blockArrow) as GameObject;
			_blockArrowObj.transform.position = uIButton.gameObject.transform.position + new Vector3(0f, 125f, 0f);
			uiObj_MoveToDevice.Add(_blockArrowObj);
			_blockArrowObj_ap = UnityEngine.Object.Instantiate(_blockArrow) as GameObject;
			_blockArrowObj_ap.transform.position = vector + new Vector3(0f, 125f, 0f);
			uiObj_ShowInTV.Add(_blockArrowObj_ap);
			if (AirPlayManager.Instance.SplitScreenEnabled)
			{
				Utils.ChangeLayerAllByName(_blockArrowObj, "UI2");
			}
			else
			{
				_blockArrowObj_ap.SetActive(false);
			}
		}
	}

	public void ShowArrowAP()
	{
		_arrowObj_ap = UnityEngine.Object.Instantiate(_blockArrow) as GameObject;
		_arrowObj_ap.transform.position = btns[0].transform.position + new Vector3(0f, 100f, -20f);
		Utils.ChangeLayerAllByName(_arrowObj_ap, "UI2");
		uiObj_ShowInDevice.Add(_arrowObj_ap);
	}

	public void SetBtnPosWhenGamepad()
	{
		if (AirPlayManager.Instance.SplitScreenEnabled)
		{
			SetBtnPosAP();
		}
		else
		{
			SetBtnPosDefault();
		}
	}

	public void PlayParticle(BUTTONID buttonId)
	{
		Vector3 pos = Vector3.zero;
		Vector3 pos2 = Vector3.zero;
		switch (buttonId)
		{
		case BUTTONID.SKILL1:
			pos = btns[1].transform.position;
			pos2 = tutorialHintAP_skill1.transform.position;
			tutorialHintAP_skill1.SetActive(true);
			tutorialHintAP_devicebg.SetActive(true);
			break;
		case BUTTONID.SKILL2:
			pos = btns[2].transform.position;
			pos2 = tutorialHintAP_skill2.transform.position;
			tutorialHintAP_skill2.SetActive(true);
			tutorialHintAP_devicebg.SetActive(true);
			break;
		case BUTTONID.SKILL3:
			pos = btns[3].transform.position;
			pos2 = tutorialHintAP_skill3.transform.position;
			tutorialHintAP_skill3.SetActive(true);
			tutorialHintAP_devicebg.SetActive(true);
			break;
		case BUTTONID.ATTACK:
			btns[0].gameObject.SetActive(true);
			pos = btns[0].transform.position;
			pos2 = tutorialHintAP_attack.transform.position;
			tutorialHintAP_attack.SetActive(true);
			tutorialHintAP_devicebg.SetActive(true);
			break;
		}
		pos += new Vector3(0f, 0f, -1f);
		ParticleManager.Instance.InitPlayer(_particle, -1f, ref pos, out _pid, ref pulsepartcleDefault);
		ParticleManager.Instance.PlayDirectly(_pid);
		if ((bool)pulsepartcleDefault)
		{
			if (AirPlayManager.Instance.SplitScreenEnabled)
			{
				pulsepartcleDefault.SetActive(false);
			}
			uiObj_HideInTV.Add(pulsepartcleDefault);
		}
		pos2 += new Vector3(0f, 0f, -1f);
		ParticleManager.Instance.InitPlayer(_particle, -1f, ref pos2, out _pid_ap1, ref pulsepartcleOnTVWhenAP);
		ParticleManager.Instance.PlayDirectly(_pid_ap1);
		if ((bool)pulsepartcleOnTVWhenAP)
		{
			if (!AirPlayManager.Instance.SplitScreenEnabled)
			{
				pulsepartcleOnTVWhenAP.SetActive(false);
			}
			uiObj_ShowInTV.Add(pulsepartcleOnTVWhenAP);
		}
		ParticleManager.Instance.InitPlayer(_particle, -1f, ref pos, out _pid_ap, ref pulsepartcleOnDeviceWhenAP);
		ParticleManager.Instance.PlayDirectly(_pid_ap);
		if ((bool)pulsepartcleOnDeviceWhenAP)
		{
			Utils.ChangeLayerAllByName(pulsepartcleOnDeviceWhenAP, "UI2");
		}
		curHintBtn = buttonId;
	}

	public void StopPartilce()
	{
		btns[0].gameObject.SetActive(!GamePadManager.Instance.GamePadEnabled);
		tutorialHintAP_skill1.SetActive(false);
		tutorialHintAP_skill2.SetActive(false);
		tutorialHintAP_skill3.SetActive(false);
		tutorialHintAP_attack.SetActive(false);
		tutorialHintAP_devicebg.SetActive(false);
		if ((bool)pulsepartcleDefault)
		{
			uiObj_HideInTV.Remove(pulsepartcleDefault);
		}
		if ((bool)pulsepartcleOnTVWhenAP)
		{
			uiObj_ShowInTV.Remove(pulsepartcleOnTVWhenAP);
		}
		ParticleManager.Instance.StopParticle(_pid, 0f);
		ParticleManager.Instance.StopParticle(_pid_ap, 0f);
		ParticleManager.Instance.StopParticle(_pid_ap1, 0f);
		pulsepartcleDefault = null;
		pulsepartcleOnTVWhenAP = null;
		pulsepartcleOnDeviceWhenAP = null;
		curHintBtn = BUTTONID.SPECIAL;
	}

	private IEnumerator LockButtonSecond(BUTTONID bid, float time)
	{
		if (bid == BUTTONID.SKILL2)
		{
			CombatController.Instance._buttonInput._defenseCDMask.GetComponent<Renderer>().enabled = true;
			SetButtonState(bid, false);
			_forceLock2 = true;
			while (time > Time.deltaTime)
			{
				time -= Time.deltaTime;
				CombatController.Instance._buttonInput._defenseCDTime.Text = ((int)time + 1).ToString();
				yield return null;
			}
			time = 0f;
			_forceLock2 = false;
			SetButtonState(bid, true);
			if (CombatController.Instance._buttonInput._defenseCDTime.Text.Length > 0)
			{
				CombatController.Instance._buttonInput._defenseCDTime.Text = string.Empty;
			}
			CombatController.Instance._buttonInput._defenseCDMask.GetComponent<Renderer>().enabled = false;
		}
	}

	public void ForceLockButton(BUTTONID bid, float time)
	{
		StartCoroutine(LockButtonSecond(bid, time));
	}

	public void SetButtonActive(BUTTONID id, bool active)
	{
		UIButton uIButton = null;
		switch (id)
		{
		case BUTTONID.SKILL1:
			uIButton = btns[1];
			break;
		case BUTTONID.SKILL2:
			uIButton = btns[2];
			break;
		case BUTTONID.SKILL3:
			uIButton = btns[3];
			break;
		case BUTTONID.SKILL4:
			uIButton = btns[4];
			break;
		case BUTTONID.ATTACK:
			uIButton = btns[0];
			break;
		case BUTTONID.POWER:
			uIButton = btns[5];
			break;
		case BUTTONID.POWER2:
			uIButton = btns[6];
			break;
		case BUTTONID.BAG:
			uIButton = btns[7];
			break;
		case BUTTONID.PAUSE:
			uIButton = btns[8];
			break;
		case BUTTONID.SPECIAL:
			uIButton = btns[9];
			break;
		}
		if (uIButton != null && uIButton.gameObject.activeInHierarchy != active)
		{
			uIButton.gameObject.SetActive(active);
		}
	}

	public void SetButtonState(BUTTONID id, bool active)
	{
		UIButton uIButton = null;
		if (id == BUTTONID.SKILL1)
		{
			uIButton = btns[1];
		}
		else if (id == BUTTONID.SKILL2 && !_forceLock2)
		{
			uIButton = btns[2];
		}
		else
		{
			switch (id)
			{
			case BUTTONID.SKILL3:
				uIButton = btns[3];
				break;
			case BUTTONID.SKILL4:
				uIButton = btns[4];
				break;
			case BUTTONID.ATTACK:
				uIButton = btns[0];
				break;
			case BUTTONID.POWER:
				uIButton = btns[5];
				break;
			case BUTTONID.POWER2:
				uIButton = btns[6];
				break;
			case BUTTONID.BAG:
				uIButton = btns[7];
				break;
			case BUTTONID.PAUSE:
				uIButton = btns[8];
				break;
			case BUTTONID.SPECIAL:
				uIButton = btns[9];
				break;
			}
		}
		if (uIButton != null)
		{
			uIButton.controlIsEnabled = active;
		}
	}

	public void ConnectionFunction(ButtonPress bp)
	{
		ButtonPressAction = (ButtonPress)Delegate.Combine(ButtonPressAction, bp);
	}

	public void ButtonAction(bool isPress, BUTTONID buttonId)
	{
		Logger.log(LOG_TYPE.AllInput, isPress + " " + buttonId);
		if ((bool)IGMPadCtrlManager.Instance.CurPadCtrl)
		{
			if (isPress && buttonId == BUTTONID.ATTACK)
			{
				joypadTutorial.SetActive(false);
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
			if (!CombatController.Instance.PlayerAcceptInput && isPress)
			{
				return;
			}
			if (!TutorialManager.Instance.IsTutorialBlockFinish && TutorialManager.Instance.IsTutorialBlock)
			{
				if (isPress)
				{
					return;
				}
				if (buttonId == BUTTONID.SKILL2 && GamePadManager.Instance.GamePadEnabled)
				{
					CombatController.Instance.PressBlockButton();
					return;
				}
			}
			if ((!GamePadManager.Instance.GamePadEnabled && buttonId == BUTTONID.ATTACK && (!btns[0].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.SKILL1 && (!btns[1].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.SKILL2 && (!btns[2].gameObject.activeSelf || btns[1].IsHidden() || _defenseCDMask.GetComponent<Renderer>().enabled)) || (buttonId == BUTTONID.SKILL3 && (!btns[3].gameObject.activeSelf || btns[1].IsHidden() || _chargeCDMask.GetComponent<Renderer>().enabled)) || (buttonId == BUTTONID.SKILL4 && (!btns[4].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.POWER && (!btns[5].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.POWER2 && (!btns[6].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.BAG && (!btns[7].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.SPECIAL && (!btns[9].gameObject.activeSelf || btns[1].IsHidden())) || (buttonId == BUTTONID.PAUSE && (!btns[8].gameObject.activeSelf || btns[1].IsHidden())))
			{
				return;
			}
			if (ButtonPressAction != null)
			{
				ButtonPressAction(isPress, buttonId);
			}
			if (isPress)
			{
				switch (buttonId)
				{
				case BUTTONID.ATTACK:
					TutorialManager.Instance.OnPressButton(1);
					break;
				case BUTTONID.SKILL1:
					TutorialManager.Instance.OnPressButton(2);
					break;
				}
			}
		}
	}

	public void MoveIn()
	{
		Vector3 position = base.transform.position;
		position.z = 200f;
		base.transform.position = position;
		_apbg.transform.localPosition = new Vector3(0f, 0f, 0f);
	}

	public void MoveOut()
	{
		Vector3 position = base.transform.position;
		position.z = -200f;
		base.transform.position = position;
	}

	public void Update()
	{
		if (TutorialManager.Instance.IsTutorialBlock && btns[2].controlState == UIButton.CONTROL_STATE.ACTIVE)
		{
			CombatController.Instance.PressBlockButton();
		}
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
		// P5 input (CD-013, PLATFORM_ADAPTER): Glu's HUD keys J/K/L/I/O/H, the shipped method below (no caller shipped)
		// v3.2 (milestone review 2026-12-02): the Android build compiles this block (p6 rewrite, EW2_DESKTOP_SDK); the shipped
		// Android game never called the key handler, so a phone or tablet with a keyboard does not get it (B95's class)
		if (!Application.isMobilePlatform) InputHandlerMouseKeyboard();
		// CD-013 v3 (the user's PC control schema, 2026-12-02): mouse attack / block, Space, Q, E, 1, 2, P
		EW2DesktopControls.Update(this);
#endif
	}

	private void InputHandlerMouseKeyboard()
	{
		if (!GamePadManager.Instance.GamePadEnabled)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyDown(KeyCode.J))
#else
			if (EW2Keys.GetKeyDown(KeyCode.J))
#endif
			{
				ButtonAction(true, BUTTONID.ATTACK);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			else if (Input.GetKeyDown(KeyCode.K))
#else
			else if (EW2Keys.GetKeyDown(KeyCode.K))
#endif
			{
				ButtonAction(true, BUTTONID.SKILL1);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			else if (Input.GetKeyDown(KeyCode.L))
#else
			else if (EW2Keys.GetKeyDown(KeyCode.L))
#endif
			{
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
				// CD-013 v2: the block tutorial (time scale 0) completes when the on-screen block button turns ACTIVE (Update above), which
				// a touch does; the key reaches only ButtonAction, which ignores presses during that tutorial and takes the release from a
				// gamepad only, so a keyboard player stayed frozen. The key now completes it as the touch does.
				if (TutorialManager.Instance.IsTutorialBlock && !TutorialManager.Instance.IsTutorialBlockFinish)
				{
					CombatController.Instance.PressBlockButton();
				}
				else
#endif
				ButtonAction(true, BUTTONID.SKILL2);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			else if (Input.GetKeyDown(KeyCode.I))
#else
			else if (EW2Keys.GetKeyDown(KeyCode.I))
#endif
			{
				ButtonAction(true, BUTTONID.SKILL3);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			else if (Input.GetKeyDown(KeyCode.O))
#else
			else if (EW2Keys.GetKeyDown(KeyCode.O))
#endif
			{
				ButtonAction(true, BUTTONID.POWER);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			else if (Input.GetKeyDown(KeyCode.H))
#else
			else if (EW2Keys.GetKeyDown(KeyCode.H))
#endif
			{
				ButtonAction(true, BUTTONID.SKILL4);
			}
			// PORT (CD-064, the user 2026-11-30: "Fix the mid-charge frozen stall too"): the shipped chain took ONE key release per
			// frame (`if / else if`); a second release in the same frame was lost and its button stayed pressed (charge key I:
			// the hero frozen in STATE_CHARGE; block L, attack J held). Every release is now delivered. Presses keep the shipped
			// chain (a lost press freezes nothing).
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.J))
#else
			if (EW2Keys.GetKeyUp(KeyCode.J))
#endif
			{
				ButtonAction(false, BUTTONID.ATTACK);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.K))
#else
			if (EW2Keys.GetKeyUp(KeyCode.K))
#endif
			{
				ButtonAction(false, BUTTONID.SKILL1);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.L))
#else
			if (EW2Keys.GetKeyUp(KeyCode.L))
#endif
			{
				ButtonAction(false, BUTTONID.SKILL2);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.I))
#else
			if (EW2Keys.GetKeyUp(KeyCode.I))
#endif
			{
				ButtonAction(false, BUTTONID.SKILL3);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.O))
#else
			if (EW2Keys.GetKeyUp(KeyCode.O))
#endif
			{
				ButtonAction(false, BUTTONID.POWER);
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.H))
#else
			if (EW2Keys.GetKeyUp(KeyCode.H))
#endif
			{
				ButtonAction(false, BUTTONID.SKILL4);
			}
		}
	}

	public void SetHCIconState(int id, bool hide)
	{
		if (id == 0 && !NetworkManager.Instance.IsPVPEnabled)
		{
			_hcIcon1.Hide(hide);
			_hcIcon1_ap.Hide(hide);
			_hpCount.Hide(!hide);
			_hpCount_ap.Hide(!hide);
			if (hide)
			{
				_hpCount.Text = CombatController.Instance._hpPotionAmount.ToString();
				_hpCount_ap.Text = CombatController.Instance._hpPotionAmount.ToString();
			}
		}
		else if (id == 1)
		{
			_hcIcon2.Hide(hide);
			_hcIcon2_ap.Hide(hide);
			_rageCount.Hide(!hide);
			_rageCount_ap.Hide(!hide);
			if (hide)
			{
				_rageCount.Text = CombatController.Instance._ragePotionAmount.ToString();
				_rageCount_ap.Text = CombatController.Instance._ragePotionAmount.ToString();
			}
			else if (NetworkManager.Instance.IsPVPEnabled)
			{
				btns[6].controlIsEnabled = false;
			}
		}
	}

	private IEnumerator WaitForHideObj()
	{
		yield return new EW2U4WaitForSeconds(0.001f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (AirPlayManager.Instance.SplitScreenEnabled)
		{
			yield break;
		}
		foreach (GameObject go in uiObj_ShowInTV)
		{
			go.SetActive(false);
		}
	}

	private void Awake()
	{
		hpGamepadIcon.SetActive(false);
		rageGamepadIcon.SetActive(false);
		_apbg.gameObject.SetActive(false);
		_hcIcon1.Hide(true);
		_hcIcon2.Hide(true);
		_hpCount.Hide(true);
		_rageCount.Hide(true);
		_hcIcon1_ap.Hide(true);
		_hcIcon2_ap.Hide(true);
		_hpCount_ap.Hide(true);
		_rageCount_ap.Hide(true);
		_specialCDTime.Text = string.Empty;
		btns[4].gameObject.SetActive(true);
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			_bufferFlash.Hide(true);
			_positonButton.Hide(true);
			_btn6_ap.Hide(true);
			_bufferButton.Hide(true);
			_hcIcon2.gameObject.SetActive(false);
			_hcIcon2_ap.gameObject.SetActive(false);
		}
		else
		{
			_promotion = new PromotionUI(0, 0f, false, null);
			_promotion.addFlag(_bufferFlash);
			btns[4].Hide(true);
		}
		if (AirPlayManager.Instance.SplitScreenEnabled)
		{
			SetBtnPosAP();
		}
		else
		{
			SetBtnPosDefault();
		}
	}

	private void AdjustButtonSizeAndPos()
	{
		if (Screen.width > 1000)
		{
			btns[0].SetSize(135f, 135f);
			Vector3 localPosition = btns[0].gameObject.transform.localPosition;
			localPosition.x = -95f;
			localPosition.y = 95f;
			btns[0].gameObject.transform.localPosition = localPosition;
			localPosition = btns[1].gameObject.transform.localPosition;
			localPosition.x = -151.6f;
			localPosition.y = 191.9f;
			btns[1].gameObject.transform.localPosition = localPosition;
			localPosition = btns[2].gameObject.transform.localPosition;
			localPosition.x = -60f;
			localPosition.y = 196.7f;
			btns[2].gameObject.transform.localPosition = localPosition;
			localPosition = btns[3].gameObject.transform.localPosition;
			localPosition.x = -210f;
			localPosition.y = 125.4f;
			btns[3].gameObject.transform.localPosition = localPosition;
			localPosition = btns[4].gameObject.transform.localPosition;
			localPosition.x = -196f;
			localPosition.y = 38f;
			btns[4].gameObject.transform.localPosition = localPosition;
		}
		else
		{
			Vector3 localPosition2 = btns[1].gameObject.transform.localPosition;
			localPosition2 = btns[1].gameObject.transform.localPosition;
			localPosition2.x = -155.6f;
			localPosition2.y = 220.9f;
			btns[1].gameObject.transform.localPosition = localPosition2;
			localPosition2 = btns[2].gameObject.transform.localPosition;
			localPosition2.x = -49.6f;
			localPosition2.y = 222.7f;
			btns[2].gameObject.transform.localPosition = localPosition2;
			localPosition2 = btns[3].gameObject.transform.localPosition;
			localPosition2.x = -234f;
			localPosition2.y = 131.4f;
			btns[3].gameObject.transform.localPosition = localPosition2;
			localPosition2 = btns[4].gameObject.transform.localPosition;
			localPosition2.x = -234f;
			localPosition2.y = 26f;
			btns[4].gameObject.transform.localPosition = localPosition2;
		}
	}

	private void Start()
	{
		_latsActive0 = false;
		_latsActive1 = false;
		_latsActive2 = false;
		_latsActive3 = false;
		_latsActive9 = false;
		_forceLock2 = false;
		StartCoroutine(CheckButtonState());
		StartCoroutine(WaitForHideObj());
		btns[0].scriptWithMethodToInvoke = this;
		btns[0].methodToInvoke = "OnReleaseDoNothing";
		btns[1].scriptWithMethodToInvoke = this;
		btns[1].methodToInvoke = "OnReleaseDoNothing";
		btns[2].scriptWithMethodToInvoke = this;
		btns[2].methodToInvoke = "OnReleaseDoNothing";
		btns[3].scriptWithMethodToInvoke = this;
		btns[3].methodToInvoke = "OnReleaseDoNothing";
		btns[4].scriptWithMethodToInvoke = this;
		btns[4].methodToInvoke = "OnReleaseDoNothing";
		btns[5].scriptWithMethodToInvoke = this;
		btns[5].methodToInvoke = "OnReleaseInPowerButton";
		btns[6].scriptWithMethodToInvoke = this;
		btns[6].methodToInvoke = "OnReleaseInPower2Button";
		btns[7].scriptWithMethodToInvoke = this;
		btns[7].methodToInvoke = "OnReleaseInBagButton";
		btns[8].scriptWithMethodToInvoke = this;
		btns[8].methodToInvoke = "OnReleaseInPauseButton";
		btns[9].scriptWithMethodToInvoke = this;
		btns[9].methodToInvoke = "OnReleaseDoNothing";
		_chargeCDMask.GetComponent<Renderer>().enabled = false;
		_chargeCDTime.Text = string.Empty;
		_defenseCDMask.GetComponent<Renderer>().enabled = false;
		_defenseCDTime.Text = string.Empty;
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			PromotionManager.Instance.getPromotionData("Buff_potions_discount").addUI(_promotion);
		}
		if (GamePadManager.Instance.GamePadEnabled)
		{
			if (!btns[5].IsHidden())
			{
				hpGamepadIcon.SetActive(true);
			}
			if (!btns[6].IsHidden())
			{
				rageGamepadIcon.SetActive(true);
			}
		}
		else
		{
			hpGamepadIcon.SetActive(false);
			rageGamepadIcon.SetActive(false);
		}
	}

	public void SetBtnInvokeToDefault()
	{
		btns[0].scriptWithMethodToInvoke = this;
		btns[0].methodToInvoke = "OnReleaseDoNothing";
		btns[1].scriptWithMethodToInvoke = this;
		btns[1].methodToInvoke = "OnReleaseDoNothing";
		btns[2].scriptWithMethodToInvoke = this;
		btns[2].methodToInvoke = "OnReleaseDoNothing";
		btns[3].scriptWithMethodToInvoke = this;
		btns[3].methodToInvoke = "OnReleaseDoNothing";
		btns[1].Hide(false);
		btns[2].Hide(false);
		btns[3].Hide(false);
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			btns[4].Hide(false);
		}
		btns[5].Hide(false);
		btns[6].Hide(false);
		btns[7].Hide(false);
		btns[8].Hide(false);
		_hcIcon1.gameObject.SetActive(true);
		_hcIcon2.gameObject.SetActive(true);
		_hpCount.gameObject.SetActive(true);
		_rageCount.gameObject.SetActive(true);
		Logger.log(LOG_TYPE.AirPlay, "set invoke default");
	}

	public void SetBtnInvokeToAP()
	{
		btns[0].scriptWithMethodToInvoke = this;
		btns[0].methodToInvoke = "OnReleaseAttackBtn";
		btns[1].scriptWithMethodToInvoke = this;
		btns[1].methodToInvoke = "OnReleaseSkill1Btn";
		btns[2].scriptWithMethodToInvoke = this;
		btns[2].methodToInvoke = "OnReleaseSkill2Btn";
		btns[3].scriptWithMethodToInvoke = this;
		btns[3].methodToInvoke = "OnReleaseSkill3Btn";
		btns[1].Hide(true);
		btns[2].Hide(true);
		btns[3].Hide(true);
		btns[4].Hide(true);
		btns[5].Hide(true);
		btns[6].Hide(true);
		btns[7].Hide(true);
		btns[8].Hide(true);
		_hcIcon1.gameObject.SetActive(false);
		_hcIcon2.gameObject.SetActive(false);
		_hpCount.gameObject.SetActive(false);
		_rageCount.gameObject.SetActive(false);
		Logger.log(LOG_TYPE.AirPlay, "set invoke ap");
	}

	private void OnReleaseAttackBtn()
	{
		ButtonAction(true, BUTTONID.ATTACK);
	}

	private void OnReleaseSkill1Btn()
	{
		ButtonAction(true, BUTTONID.SKILL1);
	}

	private void OnReleaseSkill2Btn()
	{
		ButtonAction(true, BUTTONID.SKILL2);
	}

	private void OnReleaseSkill3Btn()
	{
		ButtonAction(true, BUTTONID.SKILL3);
	}

	public void OnReleaseDoNothing()
	{
	}

	public void OnReleaseInPowerButton()
	{
		ButtonAction(true, BUTTONID.POWER);
	}

	public void OnReleaseInPower2Button()
	{
		ButtonAction(true, BUTTONID.POWER2);
	}

	public void OnReleaseInBagButton()
	{
		ButtonAction(true, BUTTONID.BAG);
	}

	public void OnReleaseInPauseButton()
	{
		ButtonAction(true, BUTTONID.PAUSE);
	}

	private IEnumerator CheckButtonState()
	{
		while (true)
		{
			bool isActive = false;
			isActive = btns[0].controlState == UIButton.CONTROL_STATE.ACTIVE;
			if (_latsActive0 != isActive)
			{
				_latsActive0 = isActive;
				if (IGMPadCtrlManager.Instance.CurPadCtrl == null)
				{
					ButtonAction(_latsActive0, BUTTONID.ATTACK);
				}
			}
			isActive = btns[1].controlState == UIButton.CONTROL_STATE.ACTIVE;
			if (_latsActive1 != isActive)
			{
				_latsActive1 = isActive;
				ButtonAction(_latsActive1, BUTTONID.SKILL1);
			}
			isActive = btns[2].controlState == UIButton.CONTROL_STATE.ACTIVE;
			if (_latsActive2 != isActive)
			{
				_latsActive2 = isActive;
				ButtonAction(_latsActive2, BUTTONID.SKILL2);
			}
			isActive = btns[3].controlState == UIButton.CONTROL_STATE.ACTIVE;
			if (_latsActive3 != isActive)
			{
				_latsActive3 = isActive;
				ButtonAction(_latsActive3, BUTTONID.SKILL3);
			}
			isActive = btns[4].controlState == UIButton.CONTROL_STATE.ACTIVE;
			if (_latsActive4 != isActive)
			{
				_latsActive4 = isActive;
				ButtonAction(_latsActive4, BUTTONID.SKILL4);
			}
			isActive = btns[9].controlState == UIButton.CONTROL_STATE.ACTIVE;
			if (_latsActive9 != isActive)
			{
				_latsActive9 = isActive;
				ButtonAction(_latsActive9, BUTTONID.SPECIAL);
			}
			yield return new EW2U4WaitForSeconds(0.02f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}
}
