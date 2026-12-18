using System;
using System.Collections.Generic;
using UnityEngine;

public class MissionUIController : MonoBehaviour
{
	private static MissionUIController _instance;

	public GameObject _itemPrefab;

	public UIButton _btnBack;

	public SpriteText _countText;

	public SpriteText _titleText;

	public UIPageScrollList _list;

	public UIPanel _panel;

	public HandControl handCtrl;

	private bool _showing;

	private List<MissionData> _missionItemList;

	private bool _isRepaint;

	private bool _isUpdateTimer = true;

	public static MissionUIController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(MissionUIController)) as MissionUIController;
			}
			return _instance;
		}
	}

	public bool Showing
	{
		get
		{
			return _showing;
		}
	}

	public bool IsUpdateTimer
	{
		get
		{
			return _isUpdateTimer;
		}
		set
		{
			_isUpdateTimer = value;
		}
	}

	private void Awake()
	{
		_instance = this;
		if (_btnBack != null)
		{
			_btnBack.scriptWithMethodToInvoke = this;
			_btnBack.methodToInvoke = "CloseMissionPanel";
		}
	}

	private void OnDestroy()
	{
		_instance = null;
		UIPageScrollList list = _list;
		list.EventFillData = (Action<IUIListObject, int>)Delegate.Remove(list.EventFillData, new Action<IUIListObject, int>(FillCardData));
		UIPageScrollList list2 = _list;
		list2.EventFreeData = (Action<IUIListObject, int>)Delegate.Remove(list2.EventFreeData, new Action<IUIListObject, int>(FreeCardData));
		_list.EventFillData = null;
		_list.EventFreeData = null;
	}

	private void Start()
	{
		_titleText.Text = LanguageTextManager.GetString("IDS_QUEST");
		_missionItemList = new List<MissionData>();
		sortMission();
		CreateMissionList();
	}

	private void Init()
	{
	}

	private void sortMission()
	{
		_missionItemList.Clear();
		List<MissionData> list = new List<MissionData>();
		List<MissionData> list2 = new List<MissionData>();
		List<MissionData> dailyMissionList = MissionManager.Instance.getDailyMissionList();
		foreach (MissionData item in dailyMissionList)
		{
			_missionItemList.Add(item);
		}
		foreach (MissionDataBase database in MissionManager.Instance.Databases)
		{
			database.setCurrentMission();
			MissionData currentMission = database.getCurrentMission();
			if (GameManager.Instance.PlayerProfile.MissionIsFinished(currentMission.Id))
			{
				if (GameManager.Instance.PlayerProfile.MissionHasGetReward(currentMission.Id))
				{
					list2.Add(currentMission);
				}
				else
				{
					_missionItemList.Add(currentMission);
				}
			}
			else
			{
				list.Add(currentMission);
			}
		}
		foreach (MissionData item2 in list)
		{
			_missionItemList.Add(item2);
		}
		foreach (MissionData item3 in list2)
		{
			_missionItemList.Add(item3);
		}
	}

	private void CreateMissionList()
	{
		_list.Init(_missionItemList.Count, _itemPrefab);
		_list.EventFillData = FillCardData;
		_list.EventFreeData = FreeCardData;
		if (_list.slider != null)
		{
			_list.slider.knobColliderSizeFactor = Vector2.zero;
		}
	}

	private void FillCardData(IUIListObject itemObject, int itemIndex)
	{
		ItemMissionCardController component = itemObject.gameObject.GetComponent<ItemMissionCardController>();
		if (component != null)
		{
			component.FillData(_missionItemList[itemIndex]);
		}
	}

	private void FreeCardData(IUIListObject itemObject, int itemIndex)
	{
		ItemMissionCardController component = itemObject.gameObject.GetComponent<ItemMissionCardController>();
		if (component != null)
		{
			component.FreeData();
		}
	}

	public void OpenMissionPanel()
	{
		_showing = true;
		sortMission();
		_list.ScrollToItemIndex(0, 0f);
		_list.IsReachHead = true;
		_isRepaint = true;
		_isUpdateTimer = true;
		HomeStatesBarController.Instance.Show(true);
		SetBtnLinks();
	}

	private void Update()
	{
		if (_showing && !_list.IsReachHead && _isRepaint)
		{
			_isRepaint = false;
			UpdateMissionCard(true);
		}
	}

	public MissionData updateCardAfterGetReward(MissionData data)
	{
		int i = 0;
		for (int count = _missionItemList.Count; i < count; i++)
		{
			if (data == _missionItemList[i])
			{
				_missionItemList[i] = MissionManager.Instance.changeCurrentMissiont(data);
				return _missionItemList[i];
			}
		}
		return null;
	}

	public void CloseMissionPanel()
	{
		HomeUIController.Instance.isShowingQuest = false;
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		_showing = false;
		HomeUIController.Instance.GoToHome();
		MissionManager.Instance.SetAllMissionIsNotNew();
		MainMenuController.Instance.CheckQuestTipState();
		HomeStatesBarController.Instance.Show(false);
	}

	public void UpdateMissionCard()
	{
		UpdateMissionCard(false);
	}

	public void UpdateMissionCard(bool isFillData)
	{
		for (int i = 0; i < _list.Count; i++)
		{
			GameObject gameObject = _list.GetItem(i).gameObject;
			ItemMissionCardController component = gameObject.GetComponent<ItemMissionCardController>();
			if (isFillData)
			{
				component.FillData(_missionItemList[i]);
			}
		}
		int finishedMissionCount = MissionManager.Instance.GetFinishedMissionCount();
		int missionCount = MissionManager.Instance.getMissionCount();
		_countText.Text = "(" + finishedMissionCount + "/" + missionCount + ")";
	}

	public void SetBtnLinks()
	{
		ButtonLink component = _btnBack.GetComponent<ButtonLink>();
		component._rightToItem = true;
	}
}
