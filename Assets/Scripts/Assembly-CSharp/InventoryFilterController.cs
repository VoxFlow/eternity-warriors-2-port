using UnityEngine;

public class InventoryFilterController : MonoBehaviour
{
	public UIPanelBase _filterPanel;

	public UIButton[] _filterButtons;

	public HandControl handCtrl;

	public UIButton _filterButton;

	public Transform _originPos;

	public GameObject _filterButtonPrefab;

	private bool _isFilterShowing;

	private static InventoryFilterController _instance;

	public bool IsFilterShowing
	{
		get
		{
			return _isFilterShowing;
		}
	}

	public static InventoryFilterController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(InventoryFilterController)) as InventoryFilterController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		_filterButton.scriptWithMethodToInvoke = this;
		_filterButton.methodToInvoke = "FilterButtonTaped";
		int num = 9;
		_filterButtons = new UIButton[num];
		handCtrl._allBtns = new ButtonLink[num];
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = Object.Instantiate(_filterButtonPrefab) as GameObject;
			UIButton component = gameObject.GetComponent<UIButton>();
			ButtonLink component2 = gameObject.GetComponent<ButtonLink>();
			handCtrl._allBtns[i] = component2;
			if ((bool)component)
			{
				float width = component.width;
				float height = component.height;
				Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _filterPanel.transform); // PORT (CD-039): Unity 4.2.1 sibling order
				int num2 = i / 6;
				int num3 = i % 6;
				gameObject.transform.localPosition = new Vector3(0f + (float)num2 * width, (-height) * (float)num3, -1f);
				SetupButton(i, component);
				_filterButtons[i] = component;
			}
		}
		handCtrl.DefaultBtn = handCtrl._allBtns[0];
		handCtrl.SetBtnLinksOwner();
		handCtrl._allBtns[0]._down = handCtrl._allBtns[1];
		handCtrl._allBtns[handCtrl._allBtns.Length - 1]._up = handCtrl._allBtns[handCtrl._allBtns.Length - 2];
		for (int j = 1; j < handCtrl._allBtns.Length - 1; j++)
		{
			handCtrl._allBtns[j]._up = handCtrl._allBtns[j - 1];
			handCtrl._allBtns[j]._down = handCtrl._allBtns[j + 1];
		}
		HideFilter();
	}

	private void Update()
	{
	}

	public void RefreshButtons()
	{
		int[] inventoryFilter = InventoryController.Instance.InventoryFilter;
		int num = inventoryFilter.Length;
		for (int i = 0; i < num; i++)
		{
			if (inventoryFilter[i] == -1)
			{
				_filterButtons[i].controlIsEnabled = false;
			}
			else
			{
				_filterButtons[i].controlIsEnabled = true;
			}
		}
	}

	private void SetupButton(int index, UIButton button)
	{
		button.scriptWithMethodToInvoke = InventoryController.Instance;
		FilterItemController component = button.gameObject.GetComponent<FilterItemController>();
		string methodToInvoke = string.Empty;
		switch (index)
		{
		case 0:
			component.SetText("IDS_FILTER_SINGLE");
			methodToInvoke = "JumpToSingleWeapon";
			break;
		case 1:
			component.SetText("IDS_FILTER_HEAVY");
			methodToInvoke = "JumpToDoubleWeapon";
			break;
		case 2:
			component.SetText("IDS_FILTER_HELM");
			methodToInvoke = "JumpToHead";
			break;
		case 3:
			component.SetText("IDS_FILTER_SHOULDER");
			methodToInvoke = "JumpToShoulder";
			break;
		case 4:
			component.SetText("IDS_FILTER_CHEST");
			methodToInvoke = "JumpToBreast";
			break;
		case 5:
			component.SetText("IDS_FILTER_ARMS");
			methodToInvoke = "JumpToArm";
			break;
		case 6:
			component.SetText("IDS_FILTER_LEGS");
			methodToInvoke = "JumpToLeg";
			break;
		case 7:
			component.SetText("IDS_FILTER_ELEMENT");
			methodToInvoke = "JumpToElement";
			break;
		case 8:
			component.SetText("IDS_FILTER_POTIONS");
			methodToInvoke = "JumpToDrug";
			break;
		}
		button.methodToInvoke = methodToInvoke;
	}

	public void FilterButtonTaped()
	{
		if (!PluginManager.Instance.IsTapJoyOpen() && !TutorialManager.Instance.IsTutorialUI)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal03");
			if (_isFilterShowing)
			{
				HideFilter();
			}
			else
			{
				ShowFilter();
			}
		}
	}

	public void ShowFilter()
	{
		RefreshButtons();
		_isFilterShowing = true;
		_filterPanel.BringIn();
	}

	public void HideFilter()
	{
		_isFilterShowing = false;
		if (IGMPadCtrlManager.Instance.CurPadCtrl == handCtrl)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = InventoryController.Instance.handCtrl;
		}
		_filterPanel.Dismiss();
	}
}
