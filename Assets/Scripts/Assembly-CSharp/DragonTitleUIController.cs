using System.Collections.Generic;
using UnityEngine;

public class DragonTitleUIController : MonoBehaviour
{
	public SpriteText _titleText;

	public UIButton _backButton;

	public UIPageScrollList _scrollList;

	public GameObject _itemPrefab;

	private List<DragonTitleData> _dragonTitleItemList;

	public UIButton _leadboardButton;

	public SpriteText _dragonPointText;

	public HandControl handCtrl;

	public static DragonTitleUIController instance;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		int dragonPoint = GameManager.Instance.PlayerProfile.DragonPoint;
		_dragonPointText.Text = LanguageTextManager.GetString("IDS_RENOWN_CURRENT") + " " + dragonPoint;
		if (_leadboardButton != null)
		{
			if (GameCenterBinding.isGameCenterAvailable())
			{
				_leadboardButton.scriptWithMethodToInvoke = this;
				_leadboardButton.methodToInvoke = "OnLeadboardButtonTapped";
			}
			else
			{
				_leadboardButton.Hide(true);
			}
		}
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "OnBackButtonTapped";
		Init();
		CreateTitleList();
		if ((bool)handCtrl && (bool)handCtrl._allBtns[1])
		{
			ButtonLink[] allBtns = new ButtonLink[1] { handCtrl._allBtns[0] };
			handCtrl._allBtns = allBtns;
			handCtrl._Gamepad_Y = null;
			handCtrl._allBtns[0]._right = null;
		}
	}

	private void Init()
	{
		_titleText.Text = LanguageTextManager.GetString("IDS_DRAGON_POINT_TITLE");
		_dragonTitleItemList = new List<DragonTitleData>();
		_dragonTitleItemList.Clear();
		DragonTitleData[] dataTable = GameManager.Instance._dragonTitleDataBase._dataTable;
		foreach (DragonTitleData item in dataTable)
		{
			_dragonTitleItemList.Add(item);
		}
	}

	private void Update()
	{
	}

	private void CreateTitleList()
	{
		_scrollList.Init(_dragonTitleItemList.Count, _itemPrefab);
		_scrollList.EventFillData = FillCardData;
		_scrollList.EventFreeData = FreeCardData;
		if (_scrollList.slider != null)
		{
			_scrollList.slider.knobColliderSizeFactor = Vector2.zero;
		}
	}

	private void FillCardData(IUIListObject itemObject, int itemIndex)
	{
		DragonTitleItemController component = itemObject.gameObject.GetComponent<DragonTitleItemController>();
		if (component != null)
		{
			component.FillData(_dragonTitleItemList[itemIndex]);
		}
	}

	private void FreeCardData(IUIListObject itemObject, int itemIndex)
	{
		DragonTitleItemController component = itemObject.gameObject.GetComponent<DragonTitleItemController>();
		if (component != null)
		{
			component.FreeData();
		}
	}

	public void OnBackButtonTapped()
	{
		HomeUIController.Instance.isRenownPointsShown = false;
		HomeUIController.Instance.GoToHome();
		MainMenuController.Instance.CheckDragonTitleTip();
	}

	public void OnLeadboardButtonTapped()
	{
		GameManager.Instance.ShowGCLeaderboard();
	}
}
