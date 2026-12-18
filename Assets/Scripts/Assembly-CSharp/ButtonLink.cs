using System;
using UnityEngine;

public class ButtonLink : MonoBehaviour
{
	public ButtonLink _left;

	public ButtonLink _right;

	public ButtonLink _up;

	public ButtonLink _down;

	public bool _leftToItem;

	public bool _rightToItem;

	public bool _upToItem;

	public bool _downToItem;

	public HandControl _childHandCtrl;

	public HandControl _ownerHandCtrl;

	public GCBTNINPUT gamepadBtn;

	public GameObject gamepadIconObj;

	private GameObject selectedEffectObj;

	private GameObject gamepadIconA;

	private GameObject gamepadIconB;

	private GameObject gamepadIconX;

	private GameObject gamepadIconY;

	private GameObject gamepadIconLT;

	private GameObject gamepadIconRT;

	private GameObject gamepadIconPAUSE;

	public float _scale = 1.2f;

	public AutoSpriteControlBase _button;

	public UIButton _detailBtn;

	public bool autoSelect = true;

	private bool _isItem;

	public int itemIndex = -1;

	private bool _selected;

	public bool IsItem
	{
		get
		{
			return _isItem;
		}
	}

	public bool Selected
	{
		set
		{
			_selected = value;
			OnItemSelectedChange();
			RefreshUI();
		}
	}

	public bool CanBeSelected
	{
		get
		{
			return (_button != null && !_button.IsHidden() && _button.controlIsEnabled && _button.gameObject.activeSelf) || _isItem;
		}
	}

	public bool CanBeClicked
	{
		get
		{
			return _button != null && !_button.IsHidden() && _button.controlIsEnabled;
		}
	}

	public void Awake()
	{
		if (_button == null)
		{
			_button = base.gameObject.GetComponentInChildrenU4<UIButton>();
			if (_button == null)
			{
				_button = base.gameObject.GetComponentInChildrenU4<UIStateToggleBtn>();
			}
		}
		if (_button != null)
		{
			AutoSpriteControlBase button = _button;
			button.OnClickedWhenGamepad = (AutoSpriteControlBase.DelegateGamepad)Delegate.Combine(button.OnClickedWhenGamepad, new AutoSpriteControlBase.DelegateGamepad(OnClicked));
		}
		if (GetComponent<UIListItemContainer>() != null)
		{
			_isItem = true;
		}
		if (!(base.transform.Find("gamepadIconObj") == null))
		{
			gamepadIconObj = base.transform.Find("gamepadIconObj").gameObject;
			selectedEffectObj = gamepadIconObj.transform.Find("selectedEffectObj").gameObject;
			gamepadIconA = gamepadIconObj.transform.Find("gamepadIconA").gameObject;
			gamepadIconB = gamepadIconObj.transform.Find("gamepadIconB").gameObject;
			gamepadIconX = gamepadIconObj.transform.Find("gamepadIconX").gameObject;
			gamepadIconY = gamepadIconObj.transform.Find("gamepadIconY").gameObject;
			gamepadIconLT = gamepadIconObj.transform.Find("gamepadIconLT").gameObject;
			gamepadIconRT = gamepadIconObj.transform.Find("gamepadIconRT").gameObject;
			gamepadIconPAUSE = gamepadIconObj.transform.Find("gamepadIconPAUSE").gameObject;
			selectedEffectObj.SetActive(false);
			gamepadIconObj.SetActive(false);
			gamepadIconA.SetActive(false);
			gamepadIconB.SetActive(false);
			gamepadIconX.SetActive(false);
			gamepadIconY.SetActive(false);
			gamepadIconLT.SetActive(false);
			gamepadIconRT.SetActive(false);
			gamepadIconPAUSE.SetActive(false);
		}
	}

	private void Start()
	{
		if (!(gamepadIconObj == null))
		{
		}
	}

	private void Update()
	{
	}

	public void SetGamepadIcon()
	{
		if (GamePadManager.Instance.GamePadEnabled)
		{
			SetBtnIcon();
			return;
		}
		gamepadIconA.SetActive(false);
		gamepadIconB.SetActive(false);
		gamepadIconX.SetActive(false);
		gamepadIconY.SetActive(false);
		gamepadIconLT.SetActive(false);
		gamepadIconRT.SetActive(false);
		gamepadIconPAUSE.SetActive(false);
	}

	public void SetGamepadIcon(bool active)
	{
		if (active && GamePadManager.Instance.GamePadEnabled)
		{
			SetBtnIcon();
			return;
		}
		gamepadIconA.SetActive(false);
		gamepadIconB.SetActive(false);
		gamepadIconX.SetActive(false);
		gamepadIconY.SetActive(false);
		gamepadIconLT.SetActive(false);
		gamepadIconRT.SetActive(false);
		gamepadIconPAUSE.SetActive(false);
	}

	public void SetIcon(bool active)
	{
		if (gamepadIconObj != null)
		{
			if (active && ((AirPlayManager.Instance.SplitScreenEnabled && GameManager.Instance.CurrentState == GameManager.State.COMBAT) || GamePadManager.Instance.GamePadEnabled))
			{
				gamepadIconObj.SetActive(true);
			}
			else if (!AirPlayManager.Instance.SplitScreenEnabled || GameManager.Instance.CurrentState != GameManager.State.COMBAT)
			{
				gamepadIconObj.SetActive(false);
			}
			SetGamepadIcon(active);
		}
		else
		{
			Logger.log(LOG_TYPE.HandCtrl, "gamepadIconObj nullllllll " + base.gameObject.name);
		}
	}

	public void SetIcon()
	{
		if (!(gamepadIconObj != null))
		{
			return;
		}
		if (_button.IsHidden() || !_button.gameObject.activeSelf)
		{
			if (!_isItem)
			{
				gamepadIconObj.SetActive(false);
			}
		}
		else if ((AirPlayManager.Instance.SplitScreenEnabled && GameManager.Instance.CurrentState == GameManager.State.COMBAT) || GamePadManager.Instance.GamePadEnabled)
		{
			gamepadIconObj.SetActive(true);
		}
		else if (!AirPlayManager.Instance.SplitScreenEnabled || GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			gamepadIconObj.SetActive(false);
		}
		SetGamepadIcon();
	}

	public void SetBtnIcon()
	{
		if (!(gamepadIconObj == null))
		{
			if (gamepadBtn == GCBTNINPUT.A)
			{
				gamepadIconA.SetActive(true);
			}
			else if (gamepadBtn == GCBTNINPUT.B)
			{
				gamepadIconB.SetActive(true);
			}
			else if (gamepadBtn == GCBTNINPUT.X)
			{
				gamepadIconX.SetActive(true);
			}
			else if (gamepadBtn == GCBTNINPUT.Y)
			{
				gamepadIconY.SetActive(true);
			}
			else if (gamepadBtn == GCBTNINPUT.LT)
			{
				gamepadIconLT.SetActive(true);
			}
			else if (gamepadBtn == GCBTNINPUT.RT)
			{
				gamepadIconRT.SetActive(true);
			}
			else if (gamepadBtn == GCBTNINPUT.PAUSE)
			{
				gamepadIconPAUSE.SetActive(true);
			}
		}
	}

	private void OnItemSelectedChange()
	{
		if (!_isItem)
		{
			return;
		}
		UIPageScrollList list = _ownerHandCtrl._list;
		if (list == null)
		{
			Logger.log(LOG_TYPE.HandCtrl, "list nullllllllllllll " + _ownerHandCtrl.gameObject.name);
		}
		else if (_selected)
		{
			list._curLink = this;
			if (!_ownerHandCtrl.DontScroll)
			{
				list.ScrollToItemIndex(list.CurIndex + itemIndex, 1f);
			}
			else
			{
				_ownerHandCtrl.DontScroll = false;
			}
			ItemCardBoxController component = GetComponent<ItemCardBoxController>();
			StoreCardBoxController component2 = GetComponent<StoreCardBoxController>();
			if (component != null)
			{
				component.Invoke("OnTap", 0f);
			}
			else if (!(component2 != null))
			{
			}
		}
	}

	private void RefreshUI()
	{
		if (_button == null || !_button.gameObject.activeSelf || (_button.gameObject.name == "ButtonBuyAndEquip" && _button.IsHidden()))
		{
			return;
		}
		if (_selected && IGMPadCtrlManager.Instance.PadCtrlEnabled)
		{
			if (_button.gameObject.name == "TouchButton")
			{
				if ((bool)selectedEffectObj)
				{
					selectedEffectObj.SetActive(true);
				}
			}
			else if ((bool)selectedEffectObj)
			{
				selectedEffectObj.SetActive(true);
			}
		}
		else if (_button.gameObject.name == "TouchButton")
		{
			if ((bool)selectedEffectObj)
			{
				selectedEffectObj.SetActive(false);
			}
		}
		else if ((bool)selectedEffectObj)
		{
			selectedEffectObj.SetActive(false);
		}
	}

	public void OnClicked()
	{
		InvokeMethod();
	}

	public void InvokeMethod()
	{
		ButtonLink[] allBtns = IGMPadCtrlManager.Instance.CurPadCtrl._allBtns;
		foreach (ButtonLink buttonLink in allBtns)
		{
			if (buttonLink == this && IGMPadCtrlManager.Instance.CurPadCtrl.SelectedBtn != this && autoSelect && IGMPadCtrlManager.Instance.CurPadCtrl._Gamepad_B != this && IGMPadCtrlManager.Instance.CurPadCtrl._Gamepad_Y == this && IGMPadCtrlManager.Instance.CurPadCtrl.GetComponent<LevelSelectController>() == null)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl.SelectedBtn = this;
			}
		}
		ButtonLink[] listBtns = IGMPadCtrlManager.Instance.CurPadCtrl._listBtns;
		foreach (ButtonLink buttonLink2 in listBtns)
		{
			if (buttonLink2 == this && IGMPadCtrlManager.Instance.CurPadCtrl.SelectedBtn != this && autoSelect)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl.SelectedBtn = this;
			}
		}
		if (_button is UIButton)
		{
			UIButton uIButton = _button as UIButton;
			if (uIButton.scriptWithMethodToInvoke != null)
			{
				uIButton.scriptWithMethodToInvoke.Invoke(uIButton.methodToInvoke, 0f);
			}
			else if (uIButton.InputDelegate != null)
			{
				POINTER_INFO ptr = new POINTER_INFO
				{
					evt = POINTER_INFO.INPUT_EVENT.TAP,
					targetObj = uIButton
				};
				uIButton.InputDelegate(ref ptr);
			}
			if (base.gameObject.name != "FilterButton")
			{
				return;
			}
			bool flag = false;
			if (_childHandCtrl != null)
			{
				InventoryFilterController component = _childHandCtrl.transform.parent.GetComponent<InventoryFilterController>();
				StoreCategoryController component2 = _childHandCtrl.transform.parent.GetComponent<StoreCategoryController>();
				if (component != null)
				{
					flag = !component.IsFilterShowing;
				}
				else if (component2 != null)
				{
					flag = !component2.IsFilterShowing;
				}
			}
			if (_childHandCtrl != null && flag)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = _childHandCtrl;
			}
			else if (IGMPadCtrlManager.Instance.CurPadCtrl._parentHandCtrl != null && !flag)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = IGMPadCtrlManager.Instance.CurPadCtrl._parentHandCtrl;
				if (IGMPadCtrlManager.Instance.CurPadCtrl._parentBtn != null)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl._parentBtn.InvokeMethod();
				}
			}
		}
		else
		{
			if (!(_button is UIStateToggleBtn))
			{
				return;
			}
			UIStateToggleBtn uIStateToggleBtn = _button as UIStateToggleBtn;
			if (uIStateToggleBtn.scriptWithMethodToInvoke != null)
			{
				uIStateToggleBtn.ToggleState();
				uIStateToggleBtn.scriptWithMethodToInvoke.Invoke(uIStateToggleBtn.methodToInvoke, 0f);
			}
			else if (uIStateToggleBtn.InputDelegate != null)
			{
				POINTER_INFO ptr2 = new POINTER_INFO
				{
					evt = POINTER_INFO.INPUT_EVENT.TAP,
					targetObj = uIStateToggleBtn
				};
				uIStateToggleBtn.InputDelegate(ref ptr2);
			}
			if (_childHandCtrl != null && uIStateToggleBtn.StateNum == 0)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = _childHandCtrl;
			}
			else if (IGMPadCtrlManager.Instance.CurPadCtrl._parentHandCtrl != null && uIStateToggleBtn.StateNum == 1)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = IGMPadCtrlManager.Instance.CurPadCtrl._parentHandCtrl;
				if (IGMPadCtrlManager.Instance.CurPadCtrl._parentBtn != null)
				{
					IGMPadCtrlManager.Instance.CurPadCtrl._parentBtn.InvokeMethod();
				}
			}
		}
	}
}
