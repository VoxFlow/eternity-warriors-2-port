using System;
using UnityEngine;

public class HandControl : MonoBehaviour
{
	private enum DIR
	{
		UP = 0,
		DOWN = 1,
		LEFT = 2,
		RIGHT = 3
	}

	public ButtonLink _Gamepad_A;

	public ButtonLink _Gamepad_B;

	public ButtonLink _Gamepad_X;

	public ButtonLink _Gamepad_Y;

	public ButtonLink _Gamepad_LT;

	public ButtonLink _Gamepad_RT;

	public ButtonLink _Gamepad_PAUSE;

	public ButtonLink _defaultBtn;

	public ButtonLink _selectedBtn;

	public UIPanelTab _tab;

	public HandControl _prevHandCtrl;

	public HandControl _nextHandCtrl;

	public HandControl _parentHandCtrl;

	public ButtonLink _parentBtn;

	public ButtonLink[] _allBtns;

	public ButtonLink[] _listBtns;

	public GameObject _tabGamepadIconObj;

	public UIPageScrollList _list;

	public ButtonLink _listBtnLeft;

	public ButtonLink _listBtnRight;

	public ButtonLink _listBtnUp;

	public ButtonLink _listBtnDown;

	private bool _dontScroll;

	public ButtonLink DefaultBtn
	{
		get
		{
			return _defaultBtn;
		}
		set
		{
			if (_defaultBtn != null)
			{
				_defaultBtn.Selected = false;
			}
			_defaultBtn = value;
			SelectedBtn = _defaultBtn;
		}
	}

	public ButtonLink SelectedBtn
	{
		get
		{
			return _selectedBtn;
		}
		set
		{
			if (_selectedBtn != null)
			{
				_selectedBtn.Selected = false;
			}
			_selectedBtn = value;
			if (_selectedBtn != null)
			{
				_selectedBtn.Selected = true;
			}
		}
	}

	public bool DontScroll
	{
		get
		{
			return _dontScroll;
		}
		set
		{
			_dontScroll = value;
		}
	}

	public void Awake()
	{
		_selectedBtn = _defaultBtn;
		if (_allBtns == null || _allBtns.Length == 0)
		{
			_allBtns = this.GetComponentsInChildrenU4<ButtonLink>();
		}
		SetBtnLinksOwner();
		if (_tabGamepadIconObj != null)
		{
			_tabGamepadIconObj.SetActive(false);
		}
		if (_list == null)
		{
			UIPageScrollList componentInChildren = this.GetComponentInChildrenU4<UIPageScrollList>();
			if (componentInChildren != null)
			{
				_list = componentInChildren;
			}
		}
		if (_list != null)
		{
			_list._handCtrl = this;
		}
		if (_tab != null)
		{
			UIPanelTab tab = _tab;
			tab.OnClickedWhenGamepad = (AutoSpriteControlBase.DelegateGamepad)Delegate.Combine(tab.OnClickedWhenGamepad, new AutoSpriteControlBase.DelegateGamepad(OnSelectedTab));
		}
	}

	public void ButtonLinkAwake()
	{
		ButtonLink[] allBtns = _allBtns;
		foreach (ButtonLink buttonLink in allBtns)
		{
			buttonLink.Awake();
		}
	}

	private void Start()
	{
		SetBtnIcon();
	}

	public void SetBtnLinksOwner()
	{
		if (_allBtns != null)
		{
			ButtonLink[] allBtns = _allBtns;
			foreach (ButtonLink buttonLink in allBtns)
			{
				buttonLink._ownerHandCtrl = this;
			}
		}
		if (_listBtns != null)
		{
			ButtonLink[] listBtns = _listBtns;
			foreach (ButtonLink buttonLink2 in listBtns)
			{
				buttonLink2._ownerHandCtrl = this;
			}
		}
	}

	public void SetIcon(bool active)
	{
		ButtonLink[] allBtns = _allBtns;
		foreach (ButtonLink buttonLink in allBtns)
		{
			buttonLink.SetIcon(active);
		}
		ButtonLink[] listBtns = _listBtns;
		foreach (ButtonLink buttonLink2 in listBtns)
		{
			buttonLink2.SetIcon(active);
		}
		SetTabIcon(active);
	}

	public void SetTabIcon()
	{
		if (_tabGamepadIconObj != null)
		{
			if (GamePadManager.Instance.GamePadEnabled)
			{
				_tabGamepadIconObj.SetActive(true);
			}
			else
			{
				_tabGamepadIconObj.SetActive(false);
			}
		}
	}

	public void SetTabIcon(bool active)
	{
		if (_tabGamepadIconObj != null)
		{
			if (active && GamePadManager.Instance.GamePadEnabled)
			{
				_tabGamepadIconObj.SetActive(true);
			}
			else
			{
				_tabGamepadIconObj.SetActive(false);
			}
		}
	}

	public void SetIcon()
	{
		ButtonLink[] allBtns = _allBtns;
		foreach (ButtonLink buttonLink in allBtns)
		{
			buttonLink.SetIcon();
		}
		ButtonLink[] listBtns = _listBtns;
		foreach (ButtonLink buttonLink2 in listBtns)
		{
			buttonLink2.SetIcon();
		}
		SetTabIcon();
	}

	public void SetBtnIcon()
	{
		if (_Gamepad_A != null)
		{
			_Gamepad_A.gamepadBtn = GCBTNINPUT.A;
			_Gamepad_A.SetBtnIcon();
		}
		if (_Gamepad_B != null)
		{
			_Gamepad_B.gamepadBtn = GCBTNINPUT.B;
			_Gamepad_B.SetBtnIcon();
		}
		if (_Gamepad_X != null)
		{
			_Gamepad_X.gamepadBtn = GCBTNINPUT.X;
			_Gamepad_X.SetBtnIcon();
		}
		if (_Gamepad_Y != null)
		{
			_Gamepad_Y.gamepadBtn = GCBTNINPUT.Y;
			_Gamepad_Y.SetBtnIcon();
		}
		if (_Gamepad_LT != null)
		{
			_Gamepad_LT.gamepadBtn = GCBTNINPUT.LT;
			_Gamepad_LT.SetBtnIcon();
		}
		if (_Gamepad_RT != null)
		{
			_Gamepad_RT.gamepadBtn = GCBTNINPUT.RT;
			_Gamepad_RT.SetBtnIcon();
		}
		if (_Gamepad_PAUSE != null)
		{
			_Gamepad_PAUSE.gamepadBtn = GCBTNINPUT.PAUSE;
			_Gamepad_PAUSE.SetBtnIcon();
		}
	}

	public void ChangeBtnH(bool leftward)
	{
		if (_selectedBtn == null || (TutorialManager.Instance.IsTutorialUI && TutorialManager.Instance.IsTutorialSkill))
		{
			return;
		}
		if (_list != null && _selectedBtn.IsItem && _list.orientation == UIScrollList.ORIENTATION.VERTICAL)
		{
			if (_list.AutoScrolling)
			{
				return;
			}
			if (leftward)
			{
				if (_listBtnLeft != null)
				{
					if (_listBtnLeft.CanBeSelected)
					{
						SelectedBtn = _listBtnLeft;
					}
					else if (_listBtnLeft._left.CanBeSelected)
					{
						SelectedBtn = _listBtnLeft._left;
					}
				}
			}
			else if (_listBtnRight != null)
			{
				if (_listBtnRight.CanBeSelected)
				{
					SelectedBtn = _listBtnRight;
				}
				else if (_listBtnRight._right.CanBeSelected)
				{
					SelectedBtn = _listBtnRight._right;
				}
			}
			return;
		}
		if (_list != null && _list._curLink != null && ((leftward && _selectedBtn._leftToItem) || (!leftward && _selectedBtn._rightToItem)))
		{
			if (!_list.AutoScrolling)
			{
				_dontScroll = true;
				SelectedBtn = _list._curLink;
			}
			return;
		}
		ButtonLink buttonLink = null;
		if (leftward)
		{
			if (_selectedBtn._left != null)
			{
				if (_selectedBtn._left.CanBeSelected)
				{
					buttonLink = _selectedBtn._left;
				}
				else if (_selectedBtn._left._left != null)
				{
					if (_selectedBtn._left._left.CanBeSelected)
					{
						buttonLink = _selectedBtn._left._left;
					}
					else if (_selectedBtn._left._left._left != null && _selectedBtn._left._left._left.CanBeSelected)
					{
						buttonLink = _selectedBtn._left._left._left;
					}
				}
			}
		}
		else if (_selectedBtn._right != null)
		{
			if (_selectedBtn._right.CanBeSelected)
			{
				buttonLink = _selectedBtn._right;
			}
			else if (_selectedBtn._right._right != null)
			{
				if (_selectedBtn._right._right.CanBeSelected)
				{
					buttonLink = _selectedBtn._right._right;
				}
				else if (_selectedBtn._right._right._right != null && _selectedBtn._right._right._right.CanBeSelected)
				{
					buttonLink = _selectedBtn._right._right._right;
				}
			}
		}
		if (buttonLink == null && _list != null && _list._curLink != null && ((leftward && _selectedBtn._left != null && _selectedBtn._left._leftToItem) || (!leftward && _selectedBtn._right != null && _selectedBtn._right._rightToItem)) && !_list.AutoScrolling)
		{
			_dontScroll = true;
			buttonLink = _list._curLink;
		}
		if (buttonLink != null)
		{
			SelectedBtn = buttonLink;
			if (SelectedBtn.gameObject.name.Contains("SkillUpgradeItem"))
			{
				SelectedBtn.OnClicked();
			}
		}
	}

	public void ChangeBtnV(bool upward)
	{
		if (_selectedBtn == null || (TutorialManager.Instance.IsTutorialUI && TutorialManager.Instance.IsTutorialSkill))
		{
			return;
		}
		if (GameManager.Instance.CurrentState == GameManager.State.HOME)
		{
			MBoxUIController component = GetComponent<MBoxUIController>();
			if (component != null && (!component._freeBtn.gameObject.activeSelf || component._openBtn.IsHidden() || component._openAllBtn.IsHidden()))
			{
				return;
			}
		}
		if (_list != null && _selectedBtn.IsItem && _list.orientation == UIScrollList.ORIENTATION.HORIZONTAL)
		{
			if (_list.AutoScrolling)
			{
				return;
			}
			if (upward)
			{
				if (_listBtnUp != null)
				{
					if (_listBtnUp.CanBeSelected)
					{
						SelectedBtn = _listBtnUp;
					}
					else if (_listBtnUp._up.CanBeSelected)
					{
						SelectedBtn = _listBtnUp._up;
					}
				}
			}
			else if (_listBtnDown != null)
			{
				if ((bool)_selectedBtn._down && _selectedBtn._down.CanBeSelected)
				{
					SelectedBtn = _selectedBtn._down;
				}
				else if ((bool)_selectedBtn._down && (bool)_selectedBtn._down._right && _selectedBtn._down._right.CanBeSelected)
				{
					SelectedBtn = _selectedBtn._down._right;
				}
				else if (_listBtnDown.CanBeSelected)
				{
					SelectedBtn = _listBtnDown;
				}
				else if (_listBtnDown._down.CanBeSelected)
				{
					SelectedBtn = _listBtnDown._down;
				}
			}
			return;
		}
		if (_list != null && _list._curLink != null && ((upward && _selectedBtn._upToItem) || (!upward && _selectedBtn._downToItem) || (upward && _selectedBtn.gameObject.name == "mboxButton" && !_selectedBtn._up.CanBeSelected && !_selectedBtn._up._right.CanBeSelected && !_selectedBtn._up._left.CanBeSelected)))
		{
			if (!_list.AutoScrolling)
			{
				_dontScroll = true;
				SelectedBtn = _list._curLink;
			}
			return;
		}
		ButtonLink buttonLink = null;
		if (upward)
		{
			if (_selectedBtn._up != null)
			{
				if (!_selectedBtn._up.CanBeSelected && _selectedBtn.gameObject.name == "mboxButton")
				{
					if ((bool)_selectedBtn._up._left && _selectedBtn._up._left.CanBeSelected)
					{
						buttonLink = _selectedBtn._up._left;
					}
					else if ((bool)_selectedBtn._up._right && _selectedBtn._up._right.CanBeSelected)
					{
						buttonLink = _selectedBtn._up._right;
					}
				}
				if (buttonLink == null)
				{
					if (_selectedBtn._up.CanBeSelected)
					{
						buttonLink = _selectedBtn._up;
					}
					else if (_selectedBtn._up._up != null)
					{
						if (_selectedBtn._up._up.CanBeSelected)
						{
							buttonLink = _selectedBtn._up._up;
						}
						else if (_selectedBtn._up._up._up != null && _selectedBtn._up._up._up.CanBeSelected)
						{
							buttonLink = _selectedBtn._up._up._up;
						}
					}
				}
			}
		}
		else if (_selectedBtn._down != null)
		{
			if (_selectedBtn._down.CanBeSelected)
			{
				buttonLink = _selectedBtn._down;
			}
			else if (_selectedBtn._down._down != null)
			{
				if (_selectedBtn._down._down.CanBeSelected)
				{
					buttonLink = _selectedBtn._down._down;
				}
				else if (_selectedBtn._down._down._down != null && _selectedBtn._down._down._down.CanBeSelected)
				{
					buttonLink = _selectedBtn._down._down._down;
				}
			}
		}
		if (buttonLink == null && _list != null && _list._curLink != null && ((upward && _selectedBtn._up != null && _selectedBtn._up._upToItem) || (!upward && _selectedBtn._down != null && _selectedBtn._down._downToItem)) && !_list.AutoScrolling)
		{
			_dontScroll = true;
			buttonLink = _list._curLink;
		}
		if (buttonLink != null)
		{
			SelectedBtn = buttonLink;
			if (SelectedBtn.gameObject.name.Contains("SkillUpgradeItem"))
			{
				SelectedBtn.OnClicked();
			}
		}
	}

	public void ClickBtn()
	{
		if (_selectedBtn != null && _selectedBtn.CanBeClicked)
		{
			_selectedBtn.OnClicked();
		}
	}

	public void ClickBtn(GCBTNINPUT btn)
	{
		switch (btn)
		{
		case GCBTNINPUT.A:
			if (this == MBoxUIController.Instance.handCtrl || this == SkillUpgradeController.Instance.handCtrl || this == SkillUpgradeController.Instance.handCtrl._nextHandCtrl || (this == SkillUpgradeController.Instance.handCtrl._nextHandCtrl._nextHandCtrl && _Gamepad_A != null && _Gamepad_A.CanBeClicked))
			{
				if (!TutorialManager.Instance.IsTutorialSkill)
				{
					_Gamepad_A.InvokeMethod();
				}
				else
				{
					ClickBtn();
				}
			}
			else
			{
				ClickBtn();
			}
			break;
		case GCBTNINPUT.B:
			if (_parentHandCtrl != null)
			{
				IGMPadCtrlManager.Instance.CurPadCtrl = _parentHandCtrl;
				InventoryFilterController component = base.transform.parent.GetComponent<InventoryFilterController>();
				StoreCategoryController component2 = base.transform.parent.GetComponent<StoreCategoryController>();
				if (component == null && component2 == null)
				{
					_parentBtn.InvokeMethod();
				}
			}
			else if (_Gamepad_B != null && _Gamepad_B.CanBeClicked)
			{
				_Gamepad_B.InvokeMethod();
			}
			break;
		case GCBTNINPUT.X:
			if (_Gamepad_X != null && _Gamepad_X.CanBeClicked)
			{
				_Gamepad_X.InvokeMethod();
			}
			break;
		case GCBTNINPUT.Y:
		{
			bool flag = IGMPadCtrlManager.Instance.CurPadCtrl == PromotionIAPController.Instance.handCtrl._prevHandCtrl || IGMPadCtrlManager.Instance.CurPadCtrl == PvPRankController.Instance.handCtrl || IGMPadCtrlManager.Instance.CurPadCtrl == PvPRankController.Instance.handCtrl._prevHandCtrl;
			if ((flag || (!flag && _selectedBtn.IsItem)) && _selectedBtn._detailBtn != null && !_selectedBtn._detailBtn.IsHidden() && _selectedBtn._detailBtn.controlIsEnabled)
			{
				_selectedBtn._detailBtn.scriptWithMethodToInvoke.Invoke(_selectedBtn._detailBtn.methodToInvoke, 0f);
			}
			else if (_Gamepad_Y != null && _Gamepad_Y.CanBeClicked)
			{
				_Gamepad_Y.InvokeMethod();
			}
			break;
		}
		case GCBTNINPUT.LT:
			if (_Gamepad_LT != null && _Gamepad_LT.CanBeClicked)
			{
				_Gamepad_LT.InvokeMethod();
			}
			else
			{
				IGMPadCtrlManager.Instance.ChangeTab(false);
			}
			break;
		case GCBTNINPUT.RT:
			if (_Gamepad_RT != null && _Gamepad_RT.CanBeClicked)
			{
				_Gamepad_RT.InvokeMethod();
			}
			else
			{
				IGMPadCtrlManager.Instance.ChangeTab(true);
			}
			break;
		case GCBTNINPUT.PAUSE:
			if (_Gamepad_PAUSE != null && _Gamepad_PAUSE.CanBeClicked)
			{
				_Gamepad_PAUSE.InvokeMethod();
			}
			break;
		}
	}

	public void OnSelected()
	{
		OnSelectedTab();
		SetIcon(IGMPadCtrlManager.Instance.PadCtrlEnabled);
		if (_selectedBtn != null)
		{
			_selectedBtn.Selected = IGMPadCtrlManager.Instance.PadCtrlEnabled;
		}
		else if (_defaultBtn != null)
		{
			SelectedBtn = _defaultBtn;
		}
	}

	public void OnSelectedTab()
	{
		if (_tab != null && !_tab.IsHidden() && _tab.controlIsEnabled)
		{
			_tab.Value = true;
			if (_tab.methodToInvoke != string.Empty)
			{
				_tab.scriptWithMethodToInvoke.Invoke(_tab.methodToInvoke, 0f);
			}
			else if (_tab.InputDelegate != null)
			{
				POINTER_INFO ptr = new POINTER_INFO
				{
					evt = POINTER_INFO.INPUT_EVENT.TAP,
					targetObj = _tab
				};
				_tab.InputDelegate(ref ptr);
			}
		}
		if (IGMPadCtrlManager.Instance.CurPadCtrl != this)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = this;
		}
	}

	public void OnUnselected()
	{
		SetIcon(false);
		if (_selectedBtn != null)
		{
			_selectedBtn.Selected = false;
		}
	}

	private void Update()
	{
	}
}
