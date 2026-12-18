using UnityEngine;

public class DailyBonusUIControler : MonoBehaviour
{
	private static DailyBonusUIControler _instance;

	public HandControl handCtrl;

	private HandControl _storeControl;

	public GameObject _itemPrefab;

	public UIButton _btnOK;

	public UIPanel _panel;

	public UIPageScrollList _list;

	public SpriteText _titleText;

	public SpriteText _buttonText;

	private int _dailyBonusCombo;

	private bool _showing;

	public static DailyBonusUIControler Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(DailyBonusUIControler)) as DailyBonusUIControler;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_btnOK.scriptWithMethodToInvoke = this;
		_btnOK.methodToInvoke = "CloseDailyBonus";
		_list.viewableArea.x = (float)Screen.width * 640f / (float)Screen.height;
		_list.SetupCameraAndSizes();
		handCtrl = GetComponent<HandControl>();
	}

	private void Start()
	{
		_titleText.Text = LanguageTextManager.GetString("IDS_DAILY_BONUS");
		_buttonText.Text = LanguageTextManager.GetString("IDS_BUTTON_OK");
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void FillCardData(IUIListObject itemObject, int itemIndex)
	{
		if (!_showing)
		{
			return;
		}
		ItemDailyBonusCard component = itemObject.gameObject.GetComponent<ItemDailyBonusCard>();
		if (!(component != null))
		{
			return;
		}
		DailyBonusData dailyBonusData = null;
		if (_dailyBonusCombo < DailyBonusManager.Instance._dataBase.Items.Length)
		{
			dailyBonusData = ((itemIndex < DailyBonusManager.Instance._dataBase.Items.Length) ? DailyBonusManager.Instance._dataBase.Items[itemIndex] : DailyBonusManager.Instance._dataBase.Items[DailyBonusManager.Instance._dataBase.Items.Length - 1]);
			if (itemIndex == _dailyBonusCombo - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, true, false, false);
			}
			else if (itemIndex == DailyBonusManager.Instance._dataBase.Items.Length - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, false, false, true);
			}
			else if (itemIndex < _dailyBonusCombo - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, false, true, false);
			}
			else if (itemIndex > _dailyBonusCombo - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, false, false, false);
			}
		}
		else
		{
			dailyBonusData = ((itemIndex < DailyBonusManager.Instance._dataBase.Items.Length) ? DailyBonusManager.Instance._dataBase.Items[itemIndex] : DailyBonusManager.Instance._dataBase.Items[DailyBonusManager.Instance._dataBase.Items.Length - 1]);
			if (itemIndex == _dailyBonusCombo - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, true, false, false);
			}
			else if (itemIndex == _dailyBonusCombo)
			{
				component.FillData(dailyBonusData, itemIndex + 1, false, false, true);
			}
			else if (itemIndex < _dailyBonusCombo - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, false, true, false);
			}
			else if (itemIndex > _dailyBonusCombo - 1)
			{
				component.FillData(dailyBonusData, itemIndex + 1, false, false, false);
			}
		}
	}

	private void FreeCardData(IUIListObject itemObject, int itemIndex)
	{
		ItemDailyBonusCard component = itemObject.gameObject.GetComponent<ItemDailyBonusCard>();
		if (component != null)
		{
			component.FreeData();
		}
	}

	public void ShowDailyBonus(int dailyBonusCombo)
	{
		HomeUIController.Instance.isShowingDailyBonus = true;
		_dailyBonusCombo = dailyBonusCombo;
		if (_dailyBonusCombo < DailyBonusManager.Instance._dataBase.Items.Length)
		{
			_list.Init(DailyBonusManager.Instance._dataBase.Items.Length, _itemPrefab);
		}
		else
		{
			_list.Init(_dailyBonusCombo + 1, _itemPrefab);
		}
		_list.EventFillData = FillCardData;
		_list.EventFreeData = FreeCardData;
		_list.ScrollToItemIndex(dailyBonusCombo - 1, 0f);
		_showing = true;
		_list.RefreshListItems();
		_storeControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		_panel.BringIn();
	}

	public void CloseDailyBonus()
	{
		HomeUIController.Instance.isShowingDailyBonus = false;
		_panel.Dismiss();
		_showing = false;
		if (_storeControl != null)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = _storeControl;
			_storeControl = null;
		}
		if (StoreUIController.Instance != null)
		{
			StoreUIController.Instance.RefreshOwnCount();
		}
	}

	[ContextMenu("ShowDebugDailyBonusPanel")]
	public void ShowDebugDailyBonusPanel()
	{
		int dailyBonusCombo = Random.Range(1, 15);
		ShowDailyBonus(dailyBonusCombo);
	}
}
