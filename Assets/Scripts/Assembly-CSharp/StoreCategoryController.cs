using System;
using UnityEngine;

public class StoreCategoryController : MonoBehaviour
{
	public UIPanelBase _filterPanel;

	public UIButton _filterButton;

	public HandControl handCtrl;

	public Action<string> _eventFilterSelected;

	private bool _isFilterShowing;

	public Transform _filterBaseAnchor;

	public GameObject _filterPrefab;

	public bool IsFilterShowing
	{
		get
		{
			return _isFilterShowing;
		}
	}

	private void Start()
	{
		_filterButton.scriptWithMethodToInvoke = this;
		_filterButton.methodToInvoke = "OnFilterButtonTapped";
	}

	public void CreateFilters(StoreCategoryData[] categoryDateList)
	{
		int num = categoryDateList.Length;
		handCtrl._allBtns = new ButtonLink[num];
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(_filterPrefab) as GameObject;
			StoreFilterHandler component = gameObject.GetComponent<StoreFilterHandler>();
			component.SetInfo(categoryDateList[i]);
			ButtonLink component2 = gameObject.GetComponent<ButtonLink>();
			handCtrl._allBtns[i] = component2;
			float height = component._filterButton.height;
			float width = component._filterButton.width;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _filterBaseAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			int num2 = i / 6;
			int num3 = i % 6;
			gameObject.transform.localPosition = new Vector3(0f + (float)num2 * width, (-height) * (float)num3, -1f);
			component._filterButton.AddInputDelegate(OnFilterButtonInput);
			component._filterButton.Data = categoryDateList[i];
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

	public void OnFilterButtonInput(ref POINTER_INFO ptr)
	{
		if (!PluginManager.Instance.IsTapJoyOpen() && ptr.evt == POINTER_INFO.INPUT_EVENT.TAP)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal03");
			HideFilter();
			string categoryId = ((StoreCategoryData)ptr.targetObj.Data).CategoryId;
			_eventFilterSelected(categoryId);
			PluginManager.Instance.trackStoreFilter(categoryId);
		}
	}

	public void OnFilterButtonTapped()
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

	public void HideFilter()
	{
		_isFilterShowing = false;
		if (IGMPadCtrlManager.Instance.CurPadCtrl == handCtrl)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = StoreUIController.Instance.handCtrl;
		}
		_filterPanel.Dismiss();
	}

	public void ShowFilter()
	{
		_isFilterShowing = true;
		_filterPanel.BringIn();
	}

	private void OnDestroy()
	{
		_eventFilterSelected = null;
	}
}
