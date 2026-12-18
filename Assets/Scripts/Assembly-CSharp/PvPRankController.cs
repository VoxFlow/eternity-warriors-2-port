using System;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PvPRankController : MonoBehaviour, CountDownCallBack
{
	private const int MAX_NUMBER = 10;

	public HandControl handCtrl;

	private static PvPRankController _instance;

	public UIPanel _panel;

	public UIPageScrollList _rewardList;

	public GameObject _listItemPrefab;

	public UIButton _back;

	public SpriteText _title;

	public Transform _rankAnchor;

	public SpriteText _rankText;

	public SpriteText _nameText;

	public SpriteText _scoreText;

	public GameObject _itemPrefab;

	public float _padding = 1f;

	public Material[] _nameMats;

	public PvPRankItemController _selfController;

	public UIPanelTab _thisWeekTab;

	public UIPanelTab _lastWeekTab;

	public UIPanelTab _allTab;

	public SpriteText _thisWeekText;

	public SpriteText _lastWeekText;

	public SpriteText _rewardText;

	public Transform _iconAnchor;

	public TimerController _timer;

	public SpriteText _timerTitle;

	public SpriteText _endText;

	public SlideBar _slideBar;

	public UIButton _listBtn;

	public UIButton _detailBtn;

	public SpriteText _top1Hc;

	public SpriteText _top1Sc;

	public SpriteText _top1FreeMbox;

	public SpriteBase _top1ScIcon;

	public SpriteBase _top1FreeMboxIcon;

	public GameObject _rewardWeek;

	public GameObject _rewardAllTime;

	public GameObject _rewardCongrats;

	public UIButton _btnGetRewardAllTime;

	public SpriteText _txtAllTimeRewardCurScore;

	public SpriteText _txtAllTimeRewardCurRank;

	public SpriteText _txtAllTimeRewardCurBonus;

	public SpriteText _txtCongrats;

	public GCUI _gcUI;

	private bool _isShow;

	private int _tabIndex;

	private int _page;

	private PvPRankItemController[] _itemControllers;

	private Vector2 _startPos;

	private bool _isPressed;

	private bool _isLoading;

	public static PvPRankController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_back.scriptWithMethodToInvoke = this;
		_back.methodToInvoke = "hide";
		_title.Text = LanguageTextManager.GetString("IDS_PVP_PERSONAL_RANK");
		_btnGetRewardAllTime.scriptWithMethodToInvoke = this;
		_btnGetRewardAllTime.methodToInvoke = "OnBtnGetRewardAllTimeClicked";
		_rankText.Text = LanguageTextManager.GetString("IDS_PVP_RANKING");
		_nameText.Text = LanguageTextManager.GetString("IDS_PVP_NAME");
		_scoreText.Text = LanguageTextManager.GetString("IDS_PVP_PERSONAL_RANK_POINTS");
		_thisWeekText.Text = LanguageTextManager.GetString("IDS_PVP_THIS_WEEK");
		_lastWeekText.Text = LanguageTextManager.GetString("IDS_PVP_LAST_WEEK");
		_rewardText.Text = LanguageTextManager.GetString("IDS_PVP_TOP_REWARD");
		_timerTitle.Text = LanguageTextManager.GetString("IDS_PVP_RESET_TIME");
		_endText.Text = LanguageTextManager.GetString("IDS_PVP_TOURNAMENT_END");
		_txtCongrats.Text = LanguageTextManager.GetString("IDS_PVP_PRACTICE_HINT_GC");
		_thisWeekTab.scriptWithMethodToInvoke = this;
		_lastWeekTab.scriptWithMethodToInvoke = this;
		_allTab.scriptWithMethodToInvoke = this;
		_thisWeekTab.methodToInvoke = "clickThisWeek";
		_lastWeekTab.methodToInvoke = "clickLastWeek";
		_allTab.methodToInvoke = "clickAll";
		_listBtn.scriptWithMethodToInvoke = this;
		_listBtn.methodToInvoke = "onMoveOnRank";
		_detailBtn.scriptWithMethodToInvoke = this;
		_detailBtn.methodToInvoke = "onDetail";
		_itemControllers = new PvPRankItemController[10];
		Vector3 position = new Vector3(0f, 0f, 0f);
		position.y = _selfController.transform.localPosition.y - _selfController.getHeight() - _padding;
		position.x = _selfController.transform.localPosition.x;
		for (int i = 0; i < 10; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(_itemPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _rankAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			PvPRankItemController component = gameObject.GetComponent<PvPRankItemController>();
			_itemControllers[i] = component;
			component.setPosition(position);
			component.setMaterial(_nameMats[i]);
			position.y -= component.getHeight() + _padding;
		}
		_slideBar.Value = 0f;
		StoreData storeData = StoreDataManager.Instance.GetStoreData("rank_pack_hc_sc_1");
		PvPRewardData pvPRewardData = PvPManager.Instance.getPvPRewardData(0);
		_top1Hc.Text = string.Empty + storeData.IapCost._hcCount;
		if (storeData.IapCost._scCount == 0 && pvPRewardData._freeMboxTime > 0)
		{
			_top1Sc.Text = string.Empty;
			_top1ScIcon.Hide(true);
			_top1FreeMbox.Text = string.Format(LanguageTextManager.GetString("IDS_PVP_RANK_MBOX_FREE"), pvPRewardData._freeMboxTime);
		}
		else if (storeData.IapCost._scCount > 0 && pvPRewardData._freeMboxTime == 0)
		{
			_top1Sc.Text = string.Empty + storeData.IapCost._scCount;
			_top1FreeMbox.Text = string.Empty;
			_top1FreeMboxIcon.Hide(true);
		}
	}

	private void Start()
	{
		_rewardList.Init(PvPManager.Instance._dataList._rewardData.Length - 1, _listItemPrefab);
		UIPageScrollList rewardList = _rewardList;
		rewardList.EventFillData = (Action<IUIListObject, int>)Delegate.Combine(rewardList.EventFillData, new Action<IUIListObject, int>(fillData));
		UIPageScrollList rewardList2 = _rewardList;
		rewardList2.EventFreeData = (Action<IUIListObject, int>)Delegate.Combine(rewardList2.EventFreeData, new Action<IUIListObject, int>(freeData));
	}

	private void onDetail()
	{
		StoreData storeData = StoreDataManager.Instance.GetStoreData(PvPManager.Instance.TopRewardItem);
		ItemData itemData = GameManager.Instance.ItemDatabase[storeData._id];
		EW_STORE_ITEM_TYPE storeItemType = MBoxManager.Instance.GetStoreItemType(storeData, itemData);
		EquipAttList attList = MBoxManager.Instance.GetAttList(itemData, storeItemType);
		ItemDetailController.Instance.ShowDetail(storeData, itemData, attList, MBoxManager.Instance.GetStoreItemScore(attList, itemData), ItemDetailController.ItemDetailMode.MODE_PVP_RANK, false);
	}

	private void OnBtnGetRewardAllTimeClicked()
	{
		if (PvPManager.Instance.AllTimeRewardRcvIndexes != null && PvPManager.Instance.AllTimeRewardRcvIndexes.Length > 0)
		{
			PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_ALLTIMEREWARD"));
			PvPManager.Instance.RequestAllTimeReward(PvPManager.Instance.AllTimeRewardRcvIndexes[0]);
		}
	}

	private void ClosePopup()
	{
		_thisWeekTab.Value = false;
		_lastWeekTab.Value = false;
		_allTab.Value = true;
		PopupManager.Instance.Close();
	}

	private void fillData(IUIListObject itemObject, int itemIndex)
	{
		PvPRankRewardItem component = itemObject.gameObject.GetComponent<PvPRankRewardItem>();
		component.setRewardData(itemIndex + 1);
	}

	private void freeData(IUIListObject itemObject, int itemIndex)
	{
	}

	private void clickThisWeek()
	{
		if (PvPManager.Instance.IsWeekEnded)
		{
			PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_TOURNAMENT_END"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePopup");
		}
		else if (_tabIndex != 1)
		{
			_slideBar.show(true);
			_tabIndex = 1;
			SetRewardPanel();
			fillSelfData();
			_endText.Hide(true);
			_timer.hide(false);
			_selfController.gameObject.SetActive(true);
			requestGCName();
			SetupBtnLink();
		}
	}

	private void clickAll()
	{
		if (_tabIndex != 2)
		{
			_slideBar.show(false);
			_tabIndex = 2;
			SetRewardPanel();
			fillSelfData();
			_selfController.gameObject.SetActive(true);
			requestAllGCName();
			SetupBtnLink();
		}
	}

	private void clickLastWeek()
	{
		if (PvPManager.Instance.IsWeekEnded)
		{
			PopupManager.Instance.ShowGeneralPopup(LanguageTextManager.GetString("IDS_PVP_TOURNAMENT_END"), LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePopup");
		}
		else if (_tabIndex != 0)
		{
			_slideBar.show(false);
			_tabIndex = 0;
			SetRewardPanel();
			_endText.Hide(false);
			_timer.hide(true);
			_selfController.gameObject.SetActive(false);
			requestLastGCName();
			SetupBtnLink();
		}
	}

	public void SetRewardPanel()
	{
		if (_tabIndex == 2)
		{
			int num = -1;
			if (PvPManager.Instance.AllTimeRewardRcvIndexes != null && PvPManager.Instance.AllTimeRewardRcvIndexes.Length > 0)
			{
				Logger.log(LOG_TYPE.PvPLobby, "SetRewardPanel " + PvPManager.Instance.AllTimeRewardRcvIndexes[0]);
				num = PvPManager.Instance.AllTimeRewardRcvIndexes[0];
			}
			else
			{
				Logger.log(LOG_TYPE.PvPLobby, "SetRewardPanel " + PvPManager.Instance.AllTimeRewardCurIndex);
				num = PvPManager.Instance.AllTimeRewardCurIndex;
			}
			switch (num)
			{
			case -2:
				Logger.log(LOG_TYPE.PvPLobby, "all received");
				_rewardAllTime.SetActive(false);
				_rewardWeek.SetActive(false);
				_rewardCongrats.SetActive(true);
				return;
			case -1:
				return;
			}
			_txtAllTimeRewardCurScore.Text = PvPManager.Instance.AllTimeRewardDemandScore[num].ToString();
			_txtAllTimeRewardCurRank.Text = PvPManager.Instance.AllTimeRewardDemandRank[num].ToString();
			_txtAllTimeRewardCurBonus.Text = string.Format(LanguageTextManager.GetString("IDS_PVP_RANK_MBOX_FREE"), PvPManager.Instance.AllTimeRewardCount[num].ToString());
			if (PvPManager.Instance.AllTimeRewardRcvIndexes != null && PvPManager.Instance.AllTimeRewardRcvIndexes.Length > 0)
			{
				_btnGetRewardAllTime.controlIsEnabled = true;
			}
			else
			{
				_btnGetRewardAllTime.controlIsEnabled = false;
			}
			_rewardAllTime.SetActive(true);
			_rewardWeek.SetActive(false);
			_rewardCongrats.SetActive(false);
		}
		else
		{
			_rewardAllTime.SetActive(false);
			_rewardWeek.SetActive(true);
			_rewardCongrats.SetActive(false);
		}
	}

	private void setIcon()
	{
		Transform transform = _iconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		Transform transform2 = _iconAnchor.Find("mask");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
		StoreData storeData = StoreDataManager.Instance.GetStoreData(PvPManager.Instance.TopRewardItem);
		GameObject gameObject = UnityEngine.Object.Instantiate(storeData.StoreIcon) as GameObject;
		gameObject.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		ItemData itemData = GameManager.Instance.ItemDatabase[PvPManager.Instance.TopRewardItem];
		GameObject gameObject2 = UnityEngine.Object.Instantiate(itemData.MaskPrefab) as GameObject;
		gameObject2.name = "mask";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject2.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject2.transform.localPosition = new Vector3(0f, 0f, -1.1f);
		gameObject2.GetComponent<PackedSprite>().Color = itemData._maskColor;
		gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	private void Update()
	{
		if (!_isLoading && _isPressed && Input.GetMouseButtonUp(0))
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.touchCount == 1)
#else
			if (EW2Touch.touchCount == 1)
#endif
			{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				_startPos.x = Input.touches[0].position.x - _startPos.x;
#else
				_startPos.x = EW2Touch.touches[0].position.x - _startPos.x;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				_startPos.y = Input.touches[0].position.y - _startPos.y;
#else
				_startPos.y = EW2Touch.touches[0].position.y - _startPos.y;
#endif
			}
			if (_startPos.x == 0f)
			{
				_startPos.x = 0.1f;
			}
			_startPos.x = Mathf.Abs(_startPos.x);
			if ((double)(_startPos.y / _startPos.x) > 1.7)
			{
				changePage(true);
			}
			else if ((double)(_startPos.y / _startPos.x) < -1.7)
			{
				changePage(false);
			}
			_isPressed = false;
		}
		if (_isLoading && _gcUI.IsFinishLoading)
		{
			_isLoading = false;
			PopupManager.Instance.Close();
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && (bool)HomeUIController.Instance && HomeUIController.Instance.isShowingLeaderBoards && !HomeUIController.Instance.isShowingCompare)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && (bool)HomeUIController.Instance && HomeUIController.Instance.isShowingLeaderBoards && !HomeUIController.Instance.isShowingCompare)
#endif
		{
			hide();
		}
	}

	private void onMoveOnRank()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.touchCount == 1)
#else
		if (EW2Touch.touchCount == 1)
#endif
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_startPos.x = Input.touches[0].position.x;
#else
			_startPos.x = EW2Touch.touches[0].position.x;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_startPos.y = Input.touches[0].position.y;
#else
			_startPos.y = EW2Touch.touches[0].position.y;
#endif
		}
		_isPressed = true;
	}

	private void OnDestroy()
	{
		_instance = null;
		UIPageScrollList rewardList = _rewardList;
		rewardList.EventFillData = (Action<IUIListObject, int>)Delegate.Remove(rewardList.EventFillData, new Action<IUIListObject, int>(fillData));
		UIPageScrollList rewardList2 = _rewardList;
		rewardList2.EventFreeData = (Action<IUIListObject, int>)Delegate.Remove(rewardList2.EventFreeData, new Action<IUIListObject, int>(freeData));
	}

	public bool isShow()
	{
		return _isShow;
	}

	public void onCountDownTimeUp(TimerController sender, int passTime)
	{
		_timer.hide(true);
		_endText.Hide(false);
	}

	public void show(int rewardNumber)
	{
		_isShow = true;
		_rewardList.ClearList(true);
		_rewardList.Init(Mathf.Min(PvPManager.Instance.RankRewardNumber - 1, PvPManager.Instance._dataList._rewardData.Length - 1), _listItemPrefab);
		_panel.BringIn();
		if (!PvPManager.Instance.IsWeekEnded)
		{
			requestGCName();
			_lastWeekTab.gameObject.SetActive(PvPManager.Instance.LastWeekScores != null);
			if (PvPManager.Instance.LastWeekScores == null)
			{
				HandControl prevHandCtrl = handCtrl._prevHandCtrl._prevHandCtrl;
				HandControl prevHandCtrl2 = handCtrl._prevHandCtrl;
				handCtrl._prevHandCtrl = prevHandCtrl;
				prevHandCtrl._nextHandCtrl = handCtrl;
			}
			_thisWeekTab.Value = true;
			_lastWeekTab.Value = false;
			_allTab.Value = false;
			_tabIndex = 1;
			SetRewardPanel();
			_endText.Hide(true);
			_selfController.gameObject.SetActive(true);
			fillSelfData();
			setIcon();
		}
		else
		{
			requestAllGCName();
			_thisWeekTab.Value = false;
			_lastWeekTab.Value = false;
			_lastWeekTab.gameObject.SetActive(false);
			_thisWeekTab.gameObject.SetActive(false);
			_allTab.Value = true;
			_tabIndex = 2;
			SetRewardPanel();
			_slideBar.show(false);
			_endText.Hide(false);
			_timer.hide(true);
			_selfController.gameObject.SetActive(true);
			fillSelfData();
		}
		SetupBtnLink();
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingLeaderBoards = true;
		}
	}

	private void SetupBtnLink()
	{
		HandControl handControl = null;
		if (_thisWeekTab.Value)
		{
			handControl = _thisWeekTab.GetComponent<HandControl>();
			_back.GetComponent<ButtonLink>()._up = null;
			_back.GetComponent<ButtonLink>()._detailBtn = _detailBtn;
			handCtrl.DefaultBtn = _back.GetComponent<ButtonLink>();
		}
		else if (_lastWeekTab.Value)
		{
			handControl = _lastWeekTab.GetComponent<HandControl>();
			_back.GetComponent<ButtonLink>()._up = null;
			_back.GetComponent<ButtonLink>()._detailBtn = _detailBtn;
		}
		else if (_allTab.Value)
		{
			handControl = _allTab.GetComponent<HandControl>();
			_back.GetComponent<ButtonLink>()._detailBtn = null;
			_back.GetComponent<ButtonLink>()._up = _btnGetRewardAllTime.GetComponent<ButtonLink>();
		}
		if (PopupManager.Instance.IsSaveControl)
		{
			PopupManager.Instance.SaveControl = handControl;
		}
		else
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = handControl;
		}
	}

	private void fillSelfData()
	{
		if (_tabIndex == 1)
		{
			_selfController.gameObject.SetActive(true);
			_selfController.setRank(PvPManager.Instance.Rank + 1);
			_selfController.setScore(PvPManager.Instance.Score);
		}
		else if (_tabIndex == 2)
		{
			if (PvPManager.Instance.AllTimeRank <= 0 || PvPManager.Instance.AllTimeScore < 0)
			{
				_selfController.gameObject.SetActive(false);
				return;
			}
			_selfController.gameObject.SetActive(true);
			_selfController.setRank(PvPManager.Instance.AllTimeRank + 1);
			_selfController.setScore(PvPManager.Instance.AllTimeScore);
		}
	}

	public void changePage(bool isAdd)
	{
		if (_tabIndex == 0 || _tabIndex == 2)
		{
			return;
		}
		if (isAdd)
		{
			if (_page == Mathf.CeilToInt((float)PvPManager.Instance.Scores.Length / 10f) - 1)
			{
				return;
			}
			_page++;
		}
		else
		{
			if (_page == 0)
			{
				return;
			}
			_page--;
		}
		_slideBar.Value = (float)_page / (Mathf.Ceil((float)PvPManager.Instance.Scores.Length / 10f) - 1f);
		PvPManager.Instance.requestGCName(_page, 10);
		fillData();
	}

	public void fillData()
	{
		if (PvPManager.Instance.Scores != null)
		{
			int num = _page * 10;
			int num2 = num + 10;
			if (num2 > PvPManager.Instance.Scores.Length)
			{
				num2 = PvPManager.Instance.Scores.Length;
			}
			int i = 0;
			while (num < num2)
			{
				_itemControllers[i].gameObject.SetActive(true);
				_itemControllers[i].setScore(PvPManager.Instance.Scores[num]);
				_itemControllers[i].setRank(num + 1, true);
				num++;
				i++;
			}
			for (; i < 10; i++)
			{
				_itemControllers[i].gameObject.SetActive(false);
			}
		}
	}

	public void fillLastWeekData()
	{
		if (PvPManager.Instance.LastWeekScores != null)
		{
			int num = 10;
			if (num > PvPManager.Instance.LastWeekScores.Length)
			{
				num = PvPManager.Instance.LastWeekScores.Length;
			}
			int i;
			for (i = 0; i < num; i++)
			{
				_itemControllers[i].gameObject.SetActive(true);
				_itemControllers[i].setScore(PvPManager.Instance.LastWeekScores[i]);
				_itemControllers[i].setRank(i + 1, true);
			}
			for (; i < 10; i++)
			{
				_itemControllers[i].gameObject.SetActive(false);
			}
		}
	}

	public void fillAllTimeData()
	{
		if (PvPManager.Instance.AllTimeScores != null)
		{
			int num = 10;
			if (num > PvPManager.Instance.AllTimeScores.Length)
			{
				num = PvPManager.Instance.AllTimeScores.Length;
			}
			int i;
			for (i = 0; i < num; i++)
			{
				_itemControllers[i].gameObject.SetActive(true);
				_itemControllers[i].setScore(PvPManager.Instance.AllTimeScores[i]);
				_itemControllers[i].setRank(i + 1, true, true);
			}
			for (; i < 10; i++)
			{
				_itemControllers[i].gameObject.SetActive(false);
			}
		}
	}

	private void requestGCName()
	{
		PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_RANK"));
		PvPManager.Instance.requestGCName(_page, 10);
		_isLoading = true;
		fillData();
	}

	private void requestAllGCName()
	{
		PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_RANK"));
		PvPManager.Instance.requestAllTimeGCName();
		_isLoading = true;
		fillAllTimeData();
	}

	private void requestLastGCName()
	{
		PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_GET_RANK"));
		PvPManager.Instance.requestLastGCName();
		_isLoading = true;
		fillLastWeekData();
	}

	public void hide()
	{
		HomeUIController.Instance.isShowingLeaderBoards = false;
		_isShow = false;
		_panel.Dismiss();
		PvPUIController.Instance.show();
		HomeStatesBarController.Instance.Show(true);
	}
}
