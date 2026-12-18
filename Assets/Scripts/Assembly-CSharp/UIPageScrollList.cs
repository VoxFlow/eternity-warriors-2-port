using System;
using UnityEngine;

public class UIPageScrollList : UIScrollList
{
	private const int ITEMS_CACHE_COUNT = 5;

	public Action<IUIListObject, int> EventFillData;

	public Action<IUIListObject, int> EventFreeData;

	public Action<IUIListObject, int> EventItemEnterVisibleArea;

	public Action EventPlaySound;

	public float _outAreaFactor = 1.4f;

	private GameObject _itemPrefab;

	private int _totalItems = 10;

	private int _currentIndex;

	private float _itemSize;

	private int _itemsAmountToFillList = 5;

	private Vector2 _outArea;

	private bool _notifyOnEnable;

	private IUIListObject _lastItemVisibleAreaEvent;

	private Vector2 _offsetVisibleAreaEvent;

	private int _indexToScroll;

	private float _scrollTime;

	private bool _scrollToItem;

	private bool _canScroll = true;

	private IUIListObject _lastItem;

	private bool _initialized;

	private bool _isReachHead;

	public float _autoScrollOffset;

	public bool _isAutoScrollOffset;

	private bool _isUseSound;

	public ButtonLink _curLink;

	public ButtonLink[] _allLinks;

	public HandControl _handCtrl;

	private int indexOffset;

	private int _indexToSelect;

	public int CurIndex
	{
		get
		{
			return _currentIndex;
		}
	}

	public bool CanScroll
	{
		get
		{
			return _canScroll;
		}
		set
		{
			_canScroll = value;
		}
	}

	public bool AutoScrolling
	{
		get
		{
			return autoScrolling;
		}
	}

	public bool IsUseSound
	{
		set
		{
			_isUseSound = value;
		}
	}

	public int IndexOffset
	{
		get
		{
			return indexOffset;
		}
	}

	public bool IsReachHead
	{
		get
		{
			return _isReachHead;
		}
		set
		{
			_isReachHead = value;
		}
	}

	public float expOut(float time, float start, float delta, float duration)
	{
		return delta * (-Mathf.Pow(1.005f, -1300f * time / duration) + 1f) + start;
	}

	private void OnDestroy()
	{
		EventFillData = null;
		EventFreeData = null;
		EventItemEnterVisibleArea = null;
	}

	public void SetBtnLinks()
	{
		if (items == null || items.Count == 0)
		{
			return;
		}
		ButtonLink buttonLink = null;
		ButtonLink buttonLink2 = null;
		ButtonLink buttonLink3 = null;
		buttonLink = items[0].gameObject.GetComponent<ButtonLink>();
		buttonLink.itemIndex = 0;
		buttonLink3 = items[items.Count - 1].gameObject.GetComponent<ButtonLink>();
		if (orientation == ORIENTATION.HORIZONTAL)
		{
			buttonLink._left = null;
			buttonLink3._right = null;
		}
		else
		{
			buttonLink._up = null;
			buttonLink3._down = null;
		}
		for (int i = 1; i < items.Count; i++)
		{
			buttonLink2 = items[i].gameObject.GetComponent<ButtonLink>();
			buttonLink2.itemIndex = i;
			if (orientation == ORIENTATION.HORIZONTAL)
			{
				buttonLink._right = buttonLink2;
				buttonLink2._left = buttonLink;
			}
			else
			{
				buttonLink._down = buttonLink2;
				buttonLink2._up = buttonLink;
			}
			buttonLink = buttonLink2;
		}
	}

	public void Init(int totalItems, GameObject itemPrefab)
	{
		if (_initialized)
		{
			ResetListCount(totalItems);
		}
		else
		{
			_totalItems = totalItems;
			_itemPrefab = itemPrefab;
			if (!m_started)
			{
				Start();
			}
			if (_totalItems > 0)
			{
				GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_itemPrefab);
				IUIListObject iUIListObject = (IUIListObject)gameObject.GetComponent(typeof(IUIListObject));
				ButtonLink component = gameObject.GetComponent<ButtonLink>();
				ButtonLink defaultBtn = component;
				_curLink = component;
				iUIListObject.FindOuterEdges();
				_outArea.x = viewableAreaActual.x * _outAreaFactor;
				_outArea.y = viewableAreaActual.y * _outAreaFactor;
				if (orientation == ORIENTATION.HORIZONTAL)
				{
					_itemSize = iUIListObject.BottomRightEdge.x - iUIListObject.TopLeftEdge.x + itemSpacingActual;
					_itemsAmountToFillList = (int)(_outArea.x / _itemSize + 1f);
				}
				else
				{
					_itemSize = iUIListObject.TopLeftEdge.y - iUIListObject.BottomRightEdge.y + itemSpacingActual;
					_itemsAmountToFillList = (int)(_outArea.y / _itemSize + 1f);
				}
				if (_totalItems < _itemsAmountToFillList)
				{
					_itemsAmountToFillList = _totalItems;
				}
				_allLinks = new ButtonLink[_itemsAmountToFillList];
				_allLinks[0] = component;
				AddItem(gameObject);
				for (int i = 0; i < _itemsAmountToFillList - 1; i++)
				{
					GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(_itemPrefab);
					_allLinks[i + 1] = gameObject2.GetComponent<ButtonLink>();
					AddItem(gameObject2);
				}
				_handCtrl._listBtns = _allLinks;
				_handCtrl.SetBtnLinksOwner();
				_handCtrl.DefaultBtn = defaultBtn;
				_initialized = true;
			}
		}
		autoScrollInterpolator = expOut;
	}

	public override void ClearList(bool destroy)
	{
		_initialized = false;
		RemoveItemsFromContainer();
		selectedItem = null;
		lastClickedControl = null;
		for (int i = 0; i < items.Count; i++)
		{
			Glu.EngineCompat.EW2U4Parent.Set(items[i].transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			if (destroy)
			{
				UnityEngine.Object.Destroy(items[i].gameObject);
				items[i] = null;
			}
			else
			{
				items[i].gameObject.SetActive(false);
			}
		}
		visibleItems.Clear();
		items.Clear();
		PositionItems();
		_indexToScroll = 0;
		_scrollTime = 0f;
		_scrollToItem = false;
		_canScroll = true;
		_currentIndex = 0;
		_totalItems = 10;
		_itemsAmountToFillList = 5;
	}

	public void ResetListCount(int totalItems)
	{
		if (_initialized && totalItems >= _itemsAmountToFillList)
		{
			_totalItems = totalItems;
			contentExtents = (float)_totalItems * _itemSize;
			if (_itemsAmountToFillList < 5)
			{
				contentExtents = 0f;
				for (int i = _itemsAmountToFillList; i < totalItems; i++)
				{
					GameObject itemGO = (GameObject)UnityEngine.Object.Instantiate(_itemPrefab);
					AddItem(itemGO);
					_itemsAmountToFillList++;
				}
				if (_itemsAmountToFillList > 5)
				{
					_itemsAmountToFillList = 5;
				}
			}
			if (!spacingAtEnds)
			{
				contentExtents -= itemSpacingActual;
			}
			int num = _currentIndex + _itemsAmountToFillList - _totalItems;
			if (num > 0)
			{
				_currentIndex -= num;
				if (_totalItems - _itemsAmountToFillList >= 0)
				{
					_currentIndex = Mathf.Clamp(_currentIndex, 0, _totalItems - _itemsAmountToFillList);
				}
				else
				{
					_currentIndex = 0;
				}
				if (orientation == ORIENTATION.HORIZONTAL)
				{
					for (int j = 0; j < items.Count; j++)
					{
						items[j].transform.localPosition = new Vector3(items[j].transform.localPosition.x - (float)num * _itemSize, items[j].transform.localPosition.y, items[j].transform.localPosition.z);
					}
				}
				else
				{
					for (int k = 0; k < items.Count; k++)
					{
						items[k].transform.localPosition = new Vector3(items[k].transform.localPosition.x, items[k].transform.localPosition.y + (float)num * _itemSize, items[k].transform.localPosition.z);
					}
				}
			}
			UpdateContentExtents(0f);
			RefreshListItems();
		}
		else if (totalItems > 0)
		{
			ClearList(true);
			_totalItems = totalItems;
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_itemPrefab);
			IUIListObject iUIListObject = (IUIListObject)gameObject.GetComponent(typeof(IUIListObject));
			ButtonLink component = gameObject.GetComponent<ButtonLink>();
			ButtonLink defaultBtn = component;
			_curLink = component;
			iUIListObject.FindOuterEdges();
			_outArea.x = viewableAreaActual.x * _outAreaFactor;
			_outArea.y = viewableAreaActual.y * _outAreaFactor;
			if (orientation == ORIENTATION.HORIZONTAL)
			{
				_itemSize = iUIListObject.BottomRightEdge.x - iUIListObject.TopLeftEdge.x + itemSpacingActual;
				_itemsAmountToFillList = (int)(_outArea.x / _itemSize + 1f);
			}
			else
			{
				_itemSize = iUIListObject.TopLeftEdge.y - iUIListObject.BottomRightEdge.y + itemSpacingActual;
				_itemsAmountToFillList = (int)(_outArea.y / _itemSize + 1f);
			}
			if (_totalItems < _itemsAmountToFillList)
			{
				_itemsAmountToFillList = _totalItems;
			}
			_allLinks = new ButtonLink[_itemsAmountToFillList];
			_allLinks[0] = component;
			AddItem(gameObject);
			for (int l = 0; l < _itemsAmountToFillList - 1; l++)
			{
				GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(_itemPrefab);
				_allLinks[l + 1] = gameObject2.GetComponent<ButtonLink>();
				AddItem(gameObject2);
			}
			_handCtrl._listBtns = _allLinks;
			_handCtrl.SetBtnLinksOwner();
			_handCtrl.DefaultBtn = defaultBtn;
			_initialized = true;
		}
	}

	public override void InsertItem(IUIListObject item, int position, string text, bool doEasing)
	{
		if (position >= items.Count)
		{
			doItemEasing = false;
		}
		else
		{
			doItemEasing = doEasing;
		}
		doPosEasing = doEasing;
		item.gameObject.layer = base.gameObject.layer;
		if (container != null)
		{
			container.AddChild(item.gameObject);
		}
		Glu.EngineCompat.EW2U4Parent.Set(item.transform, mover.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		item.transform.localPosition = Vector3.zero;
		item.SetList(this);
		newItems.Add(item);
	}

	protected override void ScrollListTo_Internal(float pos)
	{
		if (_canScroll && !float.IsNaN(pos) && !(mover == null))
		{
			if (orientation == ORIENTATION.VERTICAL)
			{
				float num = ((direction != DIRECTION.TtoB_LtoR) ? (-1f) : 1f);
				mover.transform.localPosition = Vector3.up * num * Mathf.Clamp(amtOfPlay, 0f, amtOfPlay) * pos;
			}
			else
			{
				float num2 = ((direction != DIRECTION.TtoB_LtoR) ? 1f : (-1f));
				mover.transform.localPosition = Vector3.right * num2 * Mathf.Clamp(amtOfPlay, 0f, amtOfPlay) * pos;
			}
			scrollPos = pos;
			if (slider != null)
			{
				slider.Value = scrollPos;
			}
		}
	}

	public void RefreshListItems()
	{
		if (items.Count <= 0)
		{
			return;
		}
		int num = _currentIndex;
		int num2 = 0;
		while (num < _currentIndex + _itemsAmountToFillList)
		{
			if (num2 < items.Count)
			{
				NotifyItem(true, num, items[num2]);
			}
			num++;
			num2++;
		}
	}

	public override void OnEnable()
	{
		if (_notifyOnEnable)
		{
			RefreshListItems();
		}
	}

	protected override void OnDisable()
	{
		_notifyOnEnable = true;
	}

	private void PositionPageNewItems()
	{
		IUIListObject iUIListObject = null;
		float num = 0f;
		int count = items.Count;
		for (int i = 0; i < newItems.Count; i++)
		{
			if (newItems[i] == null)
			{
				continue;
			}
			int itemIndex = i + count;
			IUIListObject iUIListObject2 = newItems[i];
			items.Add(iUIListObject2);
			iUIListObject2.FindOuterEdges();
			iUIListObject2.UpdateCollider();
			float x = 0f;
			float y = 0f;
			bool flag = false;
			if (orientation == ORIENTATION.HORIZONTAL)
			{
				if (i > 0)
				{
					flag = true;
					iUIListObject = newItems[i - 1];
					x = ((direction != DIRECTION.TtoB_LtoR) ? (iUIListObject.transform.localPosition.x - iUIListObject.BottomRightEdge.x - itemSpacingActual + iUIListObject2.TopLeftEdge.x) : (iUIListObject.transform.localPosition.x + iUIListObject.BottomRightEdge.x + itemSpacingActual - iUIListObject2.TopLeftEdge.x));
				}
				else
				{
					if (spacingAtEnds)
					{
						flag = true;
					}
					x = ((count > 0) ? ((direction != DIRECTION.TtoB_LtoR) ? (_lastItem.transform.localPosition.x - _lastItem.BottomRightEdge.x - itemSpacingActual + iUIListObject2.TopLeftEdge.x) : (_lastItem.transform.localPosition.x + _lastItem.BottomRightEdge.x + itemSpacingActual - iUIListObject2.TopLeftEdge.x)) : ((direction != DIRECTION.TtoB_LtoR) ? (viewableAreaActual.x * 0.5f - iUIListObject2.BottomRightEdge.x - ((!spacingAtEnds) ? 0f : itemSpacingActual) - extraEndSpacingActual) : (viewableAreaActual.x * -0.5f - iUIListObject2.TopLeftEdge.x + ((!spacingAtEnds) ? 0f : itemSpacingActual) + extraEndSpacingActual)));
				}
				switch (alignment)
				{
				case ALIGNMENT.CENTER:
					y = 0f;
					break;
				case ALIGNMENT.LEFT_TOP:
					y = viewableAreaActual.y * 0.5f - iUIListObject2.TopLeftEdge.y;
					break;
				case ALIGNMENT.RIGHT_BOTTOM:
					y = viewableAreaActual.y * -0.5f - iUIListObject2.BottomRightEdge.y;
					break;
				}
				_itemSize = iUIListObject2.BottomRightEdge.x - iUIListObject2.TopLeftEdge.x + ((!flag || iUIListObject == null) ? 0f : itemSpacingActual);
			}
			else
			{
				if (i > 0)
				{
					flag = true;
					iUIListObject = newItems[i - 1];
					y = ((direction != DIRECTION.TtoB_LtoR) ? (iUIListObject.transform.localPosition.y - iUIListObject.BottomRightEdge.y - itemSpacingActual + iUIListObject2.TopLeftEdge.y) : (iUIListObject.transform.localPosition.y + iUIListObject.BottomRightEdge.y - itemSpacingActual - iUIListObject2.TopLeftEdge.y));
				}
				else
				{
					if (spacingAtEnds)
					{
						flag = true;
					}
					y = ((count > 0) ? ((direction != DIRECTION.TtoB_LtoR) ? (_lastItem.transform.localPosition.y - _lastItem.BottomRightEdge.y - itemSpacingActual + iUIListObject2.TopLeftEdge.y) : (_lastItem.transform.localPosition.y + _lastItem.BottomRightEdge.y + itemSpacingActual - iUIListObject2.TopLeftEdge.y)) : ((direction != DIRECTION.TtoB_LtoR) ? (viewableAreaActual.y * -0.5f - iUIListObject2.BottomRightEdge.y - ((!spacingAtEnds) ? 0f : itemSpacingActual) - extraEndSpacingActual) : (viewableAreaActual.y * 0.5f - iUIListObject2.TopLeftEdge.y + ((!spacingAtEnds) ? 0f : itemSpacingActual) + extraEndSpacingActual)));
				}
				switch (alignment)
				{
				case ALIGNMENT.CENTER:
					x = 0f;
					break;
				case ALIGNMENT.LEFT_TOP:
					x = viewableAreaActual.x * 0.5f - iUIListObject2.TopLeftEdge.x;
					break;
				case ALIGNMENT.RIGHT_BOTTOM:
					x = viewableAreaActual.x * -0.5f - iUIListObject2.BottomRightEdge.x;
					break;
				}
				_itemSize = iUIListObject2.TopLeftEdge.y - iUIListObject2.BottomRightEdge.y + ((!flag || iUIListObject == null) ? 0f : itemSpacingActual);
			}
			iUIListObject2.transform.localPosition = new Vector3(x, y);
			_lastItem = iUIListObject2;
			NotifyItem(true, itemIndex, iUIListObject2);
		}
		SetBtnLinks();
		num = _itemSize * (float)_totalItems;
		contentExtents = num;
		UpdateContentExtents(0f);
	}

	public void ScrollToItemIndex(int index, float scrollTime)
	{
		if (GamePadManager.Instance.GamePadEnabled)
		{
			ScrollToItemIndex(index, scrollTime, indexOffset);
		}
		else
		{
			ScrollToItemIndex(index, scrollTime, 0);
		}
	}

	public void ScrollToItemIndex(int index, float scrollTime, int offset)
	{
		_indexToScroll = Mathf.Clamp(index + offset, 0, _totalItems);
		_indexToSelect = index;
		_scrollTime = scrollTime;
		_scrollToItem = true;
	}

	private void Scroll()
	{
		if (!_canScroll)
		{
			return;
		}
		float num = ((!_isAutoScrollOffset) ? 0f : _autoScrollOffset);
		if (!_scrollToItem)
		{
			return;
		}
		if (orientation == ORIENTATION.HORIZONTAL)
		{
			if (direction == DIRECTION.TtoB_LtoR)
			{
				autoScrollPos = Mathf.Clamp01((float)_indexToScroll * _itemSize / amtOfPlay);
			}
			else
			{
				autoScrollPos = Mathf.Clamp01((-((float)_indexToScroll * _itemSize)) / amtOfPlay);
			}
		}
		else if (direction == DIRECTION.TtoB_LtoR)
		{
			autoScrollPos = Mathf.Clamp01(((float)_indexToScroll + num) * _itemSize / amtOfPlay);
		}
		else
		{
			autoScrollPos = Mathf.Clamp01((-((float)_indexToScroll * _itemSize)) / amtOfPlay);
		}
		autoScrollStart = scrollPos;
		autoScrollDelta = autoScrollPos - scrollPos;
		autoScrollDuration = _scrollTime;
		autoScrollTime = 0f;
		autoScrolling = true;
		scrollDelta = 0f;
		isScrolling = false;
		_scrollToItem = false;
	}

	private void NotifyItem(bool activate, int itemIndex, IUIListObject item)
	{
		if (activate)
		{
			if (EventFillData != null)
			{
				EventFillData(item, itemIndex);
			}
		}
		else if (EventFreeData != null)
		{
			EventFreeData(item, itemIndex);
		}
	}

	private void NotifyVisibleItem()
	{
		if (items.Count <= 0)
		{
			return;
		}
		if (orientation == ORIENTATION.HORIZONTAL)
		{
			float num = _outArea.x;
			IUIListObject iUIListObject = null;
			int arg = 0;
			int num2 = _currentIndex;
			int num3 = 0;
			while (num2 < _currentIndex + _itemsAmountToFillList)
			{
				float num4 = Vector2.Distance(items[num3].transform.position, _offsetVisibleAreaEvent);
				if (num4 < num)
				{
					iUIListObject = items[num3];
					num = num4;
					arg = num2;
				}
				num2++;
				num3++;
			}
			if (_lastItemVisibleAreaEvent != iUIListObject)
			{
				_lastItemVisibleAreaEvent = iUIListObject;
				if (EventItemEnterVisibleArea != null)
				{
					EventItemEnterVisibleArea(iUIListObject, arg);
				}
			}
			return;
		}
		float num5 = _outArea.y;
		IUIListObject iUIListObject2 = null;
		int arg2 = 0;
		int num6 = _currentIndex;
		int num7 = 0;
		while (num6 < _currentIndex + _itemsAmountToFillList)
		{
			float num8 = Vector2.Distance(items[num7].transform.position, _offsetVisibleAreaEvent);
			if (num8 < num5)
			{
				iUIListObject2 = items[num7];
				num5 = num8;
				arg2 = num6;
			}
			num6++;
			num7++;
		}
		if (_lastItemVisibleAreaEvent != iUIListObject2)
		{
			_lastItemVisibleAreaEvent = iUIListObject2;
			if (EventItemEnterVisibleArea != null)
			{
				EventItemEnterVisibleArea(iUIListObject2, arg2);
			}
		}
	}

	private IUIListObject TeleportItemToRight()
	{
		IUIListObject iUIListObject = items[0];
		int num = items.Count - 1;
		for (int i = 0; i < num; i++)
		{
			items[i] = items[i + 1];
		}
		items[num] = iUIListObject;
		IUIListObject iUIListObject2 = items[num - 1];
		float x = iUIListObject2.transform.localPosition.x + iUIListObject2.BottomRightEdge.x + itemSpacingActual - iUIListObject.TopLeftEdge.x;
		iUIListObject.transform.localPosition = new Vector3(x, iUIListObject.transform.localPosition.y);
		_currentIndex = Mathf.Clamp(++_currentIndex, 0, _totalItems - 1);
		SetBtnLinks();
		return iUIListObject;
	}

	private IUIListObject TeleportItemToLeft()
	{
		IUIListObject iUIListObject = items[items.Count - 1];
		int num = 0;
		for (int num2 = items.Count - 1; num2 > num; num2--)
		{
			items[num2] = items[num2 - 1];
		}
		items[num] = iUIListObject;
		IUIListObject iUIListObject2 = items[num + 1];
		float x = iUIListObject2.transform.localPosition.x + iUIListObject2.TopLeftEdge.x - itemSpacingActual - iUIListObject.BottomRightEdge.x;
		iUIListObject.transform.localPosition = new Vector3(x, iUIListObject.transform.localPosition.y);
		_currentIndex = Mathf.Clamp(--_currentIndex, 0, _totalItems - 1);
		SetBtnLinks();
		return iUIListObject;
	}

	private IUIListObject TeleportItemToDown()
	{
		IUIListObject iUIListObject = items[0];
		int num = items.Count - 1;
		for (int i = 0; i < num; i++)
		{
			items[i] = items[i + 1];
		}
		items[num] = iUIListObject;
		IUIListObject iUIListObject2 = items[num - 1];
		float y = iUIListObject2.transform.localPosition.y + iUIListObject2.BottomRightEdge.y - itemSpacingActual - iUIListObject.TopLeftEdge.y;
		iUIListObject.transform.localPosition = new Vector3(iUIListObject.transform.localPosition.x, y);
		_currentIndex = Mathf.Clamp(++_currentIndex, 0, _totalItems - 1);
		if (_isUseSound && EventPlaySound != null)
		{
			EventPlaySound();
		}
		SetBtnLinks();
		return iUIListObject;
	}

	private IUIListObject TeleportItemToUp()
	{
		IUIListObject iUIListObject = items[items.Count - 1];
		int num = 0;
		for (int num2 = items.Count - 1; num2 > num; num2--)
		{
			items[num2] = items[num2 - 1];
		}
		items[num] = iUIListObject;
		IUIListObject iUIListObject2 = items[num + 1];
		float y = iUIListObject2.transform.localPosition.y + iUIListObject2.TopLeftEdge.y + itemSpacingActual - iUIListObject.BottomRightEdge.y;
		iUIListObject.transform.localPosition = new Vector3(iUIListObject.transform.localPosition.x, y);
		_currentIndex = Mathf.Clamp(--_currentIndex, 0, _totalItems - 1);
		SetBtnLinks();
		return iUIListObject;
	}

	private void TeleportItem()
	{
		if (items.Count <= 0)
		{
			return;
		}
		if (orientation == ORIENTATION.HORIZONTAL)
		{
			float num = _outArea.x * -0.5f + base.transform.localPosition.x;
			float num2 = _outArea.x * 0.5f + base.transform.localPosition.x;
			IUIListObject iUIListObject = items[0];
			IUIListObject iUIListObject2 = items[items.Count - 1];
			float num3 = (float)(iUIListObject.BottomRightEdge.x + iUIListObject.transform.position.x); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
			float num4 = iUIListObject2.TopLeftEdge.x + iUIListObject2.transform.position.x;
			if (num3 <= num)
			{
				if (_currentIndex < _totalItems - _itemsAmountToFillList)
				{
					IUIListObject item = TeleportItemToRight();
					NotifyItem(false, _currentIndex - 1, item);
					NotifyItem(true, _currentIndex + _itemsAmountToFillList - 1, item);
				}
			}
			else if (num4 >= num2)
			{
				if (_currentIndex > 0)
				{
					IUIListObject item2 = TeleportItemToLeft();
					NotifyItem(false, _currentIndex + _itemsAmountToFillList, item2);
					NotifyItem(true, _currentIndex, item2);
					_isReachHead = true;
				}
				else
				{
					_isReachHead = false;
				}
			}
			return;
		}
		float num5 = _outArea.y * 0.5f + base.transform.localPosition.y;
		float num6 = _outArea.y * -0.5f + base.transform.localPosition.y;
		IUIListObject iUIListObject3 = items[0];
		IUIListObject iUIListObject4 = items[items.Count - 1];
		float num7 = (float)(iUIListObject3.BottomRightEdge.y + iUIListObject3.transform.position.y); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
		float num8 = iUIListObject4.TopLeftEdge.y + iUIListObject4.transform.position.y;
		if (num7 >= num5)
		{
			if (_currentIndex < _totalItems - _itemsAmountToFillList)
			{
				IUIListObject item3 = TeleportItemToDown();
				NotifyItem(false, _currentIndex - 1, item3);
				NotifyItem(true, _currentIndex + _itemsAmountToFillList - 1, item3);
			}
		}
		else if (num8 <= num6)
		{
			if (_currentIndex > 0)
			{
				IUIListObject item4 = TeleportItemToUp();
				NotifyItem(false, _currentIndex + _itemsAmountToFillList, item4);
				NotifyItem(true, _currentIndex, item4);
				_isReachHead = true;
			}
			else
			{
				_isReachHead = false;
			}
		}
	}

	public override void LateUpdate()
	{
		if (!_initialized)
		{
			return;
		}
		if (newItems.Count > 0)
		{
			PositionPageNewItems();
			newItems.Clear();
			_offsetVisibleAreaEvent = new Vector2(base.transform.position.x, base.transform.position.y);
		}
		timeDelta = Time.realtimeSinceStartup - lastTime;
		lastTime = Time.realtimeSinceStartup;
		inertiaLerpTime += timeDelta;
		if (!noTouch && inertiaLerpTime >= inertiaLerpInterval)
		{
			scrollInertia = Mathf.Lerp(scrollInertia, scrollDelta, lowPassFilterFactor);
			scrollDelta = 0f;
			inertiaLerpTime %= inertiaLerpInterval;
		}
		if (isScrolling && noTouch && !autoScrolling)
		{
			scrollDelta -= scrollDelta * Glu.EngineCompat.EW2FrameRate.Factor(scrollDecelCoef); // CD-033: deceleration per shipped frame
			if (scrollPos < 0f)
			{
				scrollPos -= scrollPos * 1f * (timeDelta / 0.166f);
				scrollDelta *= Glu.EngineCompat.EW2FrameRate.Power(Mathf.Clamp01(1f + scrollPos / scrollMax)); // CD-033 v3: overscroll damping per shipped frame
			}
			else if (scrollPos > 1f)
			{
				scrollPos -= (scrollPos - 1f) * 1f * (timeDelta / 0.166f);
				scrollDelta *= Glu.EngineCompat.EW2FrameRate.Power(Mathf.Clamp01(1f - (scrollPos - 1f) / scrollMax)); // CD-033 v3: overscroll damping per shipped frame
			}
			if (Mathf.Abs(scrollDelta) < Glu.EngineCompat.EW2FrameRate.Step(0.0001f)) // CD-033 v3: the stop threshold on a per-shipped-frame step
			{
				scrollDelta = 0f;
				if (scrollPos > -0.0001f && scrollPos < 0.0001f)
				{
					scrollPos = Mathf.Clamp01(scrollPos);
				}
			}
			ScrollListTo_Internal(scrollPos + scrollDelta);
			if (scrollPos >= 0f && scrollPos <= 1.001f && scrollDelta == 0f)
			{
				isScrolling = false;
			}
		}
		else if (autoScrolling)
		{
			autoScrollTime += timeDelta;
			if (autoScrollTime >= autoScrollDuration)
			{
				if (_handCtrl != PvPRankController.Instance.handCtrl && _handCtrl != PvPRankController.Instance.handCtrl._prevHandCtrl && _initialized && items != null && items.Count > 0)
				{
					foreach (IUIListObject item in items)
					{
						ButtonLink component = item.gameObject.GetComponent<ButtonLink>();
						if (component != null && component.itemIndex + _currentIndex == _indexToSelect && _handCtrl.SelectedBtn != component)
						{
							_handCtrl.SelectedBtn = component;
							break;
						}
					}
				}
				autoScrolling = false;
				scrollPos = autoScrollPos;
			}
			else
			{
				scrollPos = autoScrollInterpolator(autoScrollTime, autoScrollStart, autoScrollDelta, autoScrollDuration);
			}
			ScrollListTo_Internal(scrollPos);
		}
		if (autoScrolling)
		{
			if (items.Count > 0)
			{
				for (int i = 0; i < items.Count; i++)
				{
					TeleportItem();
				}
			}
		}
		else
		{
			TeleportItem();
		}
		Scroll();
	}
}
