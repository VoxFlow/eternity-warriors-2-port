using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MBoxUIController : MonoBehaviour
{
	private const int MAX_REWARD = 3;

	public const int FROM_MAIN_MENU = 0;

	public const int FROM_STORE = 1;

	public const int FROM_INVEN = 2;

	private static MBoxUIController _instance;

	public UIPageScrollList _rewardList;

	public UIPanel _panel;

	public SpriteText _title;

	public SpriteText _des;

	public SpriteText _lowerDes;

	public Transform[] _rewardSlot;

	public SpriteBase _closeBox;

	public SpriteBase _openBox;

	public UIButton _openBtn;

	public UIButton _openAllBtn;

	public SpriteText _openText;

	public SpriteText _openAllText;

	public SpriteText _costText;

	public SpriteText _costAllText;

	public Transform _shine;

	public ParticleSystem _flash;

	public Transform _shineStop;

	public SpriteText _waitingText;

	public Transform _rewardAnchor;

	public UIButton _back;

	public UIButton _againBtn;

	public UIButton _freeBtn;

	public SpriteText _againText;

	public GameObject _flyItemCardPrefab;

	public GameObject _listItemPrefab;

	public UIButton _giveupBtn;

	public UIButton _getRewardBtn;

	public SpriteText _giveupText;

	public SpriteText _getRewardText;

	public SpriteText _openOffText;

	public SpriteText _open5OffText;

	public SpriteBase _openOffBg;

	public SpriteBase _open5OffBg;

	public Promotion _mboxPromotion;

	public HandControl handCtrl;

	private bool _isShow;

	private List<StoreData> _dataList;

	private List<StoreData> _randomList;

	public float _openScrollTime = 5f;

	public float _openAllScrollTime = 3f;

	public float _shineTime = 1f;

	public float _flyTime = 2f;

	public float _flashTime = 0.5f;

	public float _finishTime = 2f;

	private float _shineSpeed;

	private bool _isShining;

	private float _oldShineX;

	private int[] _rewardIndexs = new int[3];

	private int _rewardCount;

	private List<MBoxFlyCardController> _flyCardList;

	private int _scrollPointer;

	public SpriteBase[] _yellowLines;

	public SpriteBase[] _shines;

	public SpriteBase _arrowYellow;

	public SpriteBase _arrowBlue;

	public SpriteText _freeBtnText;

	public UIMove _itemsUI;

	private bool _isBlock;

	private float _lastPlayTime;

	public float _minPlayStep = 0.2f;

	private int _from;

	public MBoxFlyCardController[] _tipItems;

	private int _cost;

	private bool _isFree;

	public static MBoxUIController Instance
	{
		get
		{
			return _instance;
		}
	}

	private int _mboxOpenCost
	{
		get
		{
			int mBoxOpenCost = GameManager.Instance.LateGameConst.MBoxOpenCost;
			if (_mboxPromotion.Data.isInTime())
			{
				return (int)((float)mBoxOpenCost * _mboxPromotion.Data._ratio);
			}
			return mBoxOpenCost;
		}
	}

	private int _mboxOpenAllCost
	{
		get
		{
			int mBoxOpenAllCost = GameManager.Instance.LateGameConst.MBoxOpenAllCost;
			if (_mboxPromotion.Data.isInTime())
			{
				return (int)((float)mBoxOpenAllCost * _mboxPromotion.Data._ratio);
			}
			return mBoxOpenAllCost;
		}
	}

	public int From
	{
		get
		{
			return _from;
		}
		set
		{
			_from = value;
		}
	}

	private void Awake()
	{
		_instance = this;
		_oldShineX = _shine.localPosition.x;
		_shineSpeed = (_shineStop.localPosition.x - _shine.localPosition.x - 0.1f) / _shineTime;
		for (int i = 0; i < _tipItems.Length; i++)
		{
			StoreData storeData = MBoxManager.Instance.getTipItems()[i];
			GameObject mask = null;
			GameObject icon = UnityEngine.Object.Instantiate(storeData.StoreIcon) as GameObject;
			Color maskColor = Color.white;
			_tipItems[i].setAmount(storeData.Items[0].Count, false);
			ItemData itemData = GameManager.Instance.ItemDatabase[storeData.Items[0].ItemID];
			if (itemData.MaskPrefab != null)
			{
				mask = UnityEngine.Object.Instantiate(itemData.MaskPrefab) as GameObject;
				maskColor = itemData._maskColor;
			}
			_tipItems[i].setIcon(icon, mask, maskColor);
			_tipItems[i].Data = storeData;
		}
	}

	private void Start()
	{
		_dataList = MBoxManager.Instance.StoreList;
		_randomList = MBoxManager.Instance.RandomList;
		_back.scriptWithMethodToInvoke = this;
		_back.methodToInvoke = "back";
		createList();
		_title.Text = LanguageTextManager.GetString("IDS_MBOX_NAME");
		_openText.Text = LanguageTextManager.GetString("IDS_MBOX_OPEN1");
		_openAllText.Text = LanguageTextManager.GetString("IDS_MBOX_OPEN5");
		_des.Text = LanguageTextManager.GetString("IDS_MBOX_DESCRIPTION");
		_openAllBtn.scriptWithMethodToInvoke = this;
		_openBtn.scriptWithMethodToInvoke = this;
		_openAllBtn.methodToInvoke = "onOpenAll";
		_openBtn.methodToInvoke = "onOpen";
		_againBtn.methodToInvoke = "onAgain";
		_againBtn.scriptWithMethodToInvoke = this;
		_againBtn.Hide(true);
		_againText.Hide(true);
		_againText.Text = LanguageTextManager.GetString("IDS_BUTTON_CONTINUE");
		_waitingText.Text = LanguageTextManager.GetString("IDS_MBOX_WAITING");
		_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenCost, 0);
		_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenAllCost, 1);
		_getRewardBtn.scriptWithMethodToInvoke = this;
		_getRewardBtn.methodToInvoke = "onGetReward";
		_giveupBtn.scriptWithMethodToInvoke = this;
		_giveupBtn.methodToInvoke = "onGiveUp";
		_getRewardText.Text = LanguageTextManager.GetString("IDS_MBOX_GET_REWARD");
		_openOffText.Text = LanguageTextManager.GetString("IDS_MBOX_OFF");
		_open5OffText.Text = LanguageTextManager.GetString("IDS_MBOX_OFF");
		_freeBtn.methodToInvoke = "onFree";
		_freeBtn.scriptWithMethodToInvoke = this;
	}

	private void OnDestroy()
	{
		_dataList.Clear();
		_dataList = null;
		_randomList.Clear();
		_randomList = null;
		_instance = null;
		UIPageScrollList rewardList = _rewardList;
		rewardList.EventFillData = (Action<IUIListObject, int>)Delegate.Remove(rewardList.EventFillData, new Action<IUIListObject, int>(fillData));
		UIPageScrollList rewardList2 = _rewardList;
		rewardList2.EventFreeData = (Action<IUIListObject, int>)Delegate.Remove(rewardList2.EventFreeData, new Action<IUIListObject, int>(freeData));
		UIPageScrollList rewardList3 = _rewardList;
		rewardList3.EventPlaySound = (Action)Delegate.Remove(rewardList3.EventPlaySound, new Action(playListSound));
		_rewardList.EventFillData = null;
		_rewardList.EventFreeData = null;
		_rewardList.EventPlaySound = null;
		_rewardList.ClearList(true);
		_rewardList = null;
		_back.scriptWithMethodToInvoke = null;
		_openBtn.scriptWithMethodToInvoke = null;
		_openAllBtn.scriptWithMethodToInvoke = null;
		_againBtn.scriptWithMethodToInvoke = null;
	}

	public void onClickTipItem(StoreData data)
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[data.Items[0].ItemID];
		EW_STORE_ITEM_TYPE storeItemType = MBoxManager.Instance.GetStoreItemType(data, itemData);
		EquipAttList attList = MBoxManager.Instance.GetAttList(itemData, storeItemType);
		ItemDetailController.Instance.ShowDetail(data, itemData, attList, MBoxManager.Instance.GetStoreItemScore(attList, itemData), ItemDetailController.ItemDetailMode.MODE_MBOX, false);
	}

	private void Update()
	{
		if (_isShining)
		{
			float num = _shineSpeed * Time.deltaTime;
			_shine.localPosition = new Vector3(_shine.localPosition.x + num, _shine.localPosition.y, _shine.localPosition.z);
		}
	}

	private void playListSound()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - _lastPlayTime >= _minPlayStep)
		{
			_lastPlayTime = realtimeSinceStartup;
			SoundManager.Instance.PlaySoundEffect("ui_inventory_click");
		}
	}

	private void onGiveUp()
	{
		string empty = string.Empty;
		if (_rewardCount == 1)
		{
			GameManager.Instance.PlayerProfile.IsMBoxHalf = true;
			GameManager.Instance.PlayerProfile.MBoxHalfTime++;
			empty = "Mbox_Give_Up_1";
		}
		else
		{
			GameManager.Instance.PlayerProfile.IsMBox5Half = true;
			GameManager.Instance.PlayerProfile.MBox5HalfTime++;
			empty = "Mbox_Give_Up_3";
		}
		_getRewardBtn.Hide(true);
		_getRewardText.Hide(true);
		_giveupBtn.Hide(true);
		_giveupText.Hide(true);
		onAgain();
		GameManager.Instance.Save();
		string[] array = new string[_rewardCount];
		for (int i = 0; i < _rewardCount; i++)
		{
			array[i] = MBoxManager.Instance.RandomList[_rewardIndexs[i]].Id;
		}
		PluginManager.Instance.trackMBox(empty, _cost, array);
	}

	private void onGetReward()
	{
		getReward();
		_getRewardBtn.Hide(true);
		_getRewardText.Hide(true);
		_giveupBtn.Hide(true);
		_giveupText.Hide(true);
		onAgain();
		string[] array = new string[_rewardCount];
		for (int i = 0; i < _rewardCount; i++)
		{
			array[i] = MBoxManager.Instance.RandomList[_rewardIndexs[i]].Id;
		}
		PluginManager.Instance.trackMBox("Mbox_Claim", _cost, array);
	}

	private void getReward()
	{
		if (_rewardCount == 1)
		{
			MBoxManager.Instance.receiveReward(_rewardIndexs[0]);
			if (_isFree)
			{
				GameManager.Instance.PlayerProfile.FreeMboxTime--;
			}
			else
			{
				GameManager.Instance.PlayerProfile.MBoxHalfTime = 0;
				GameManager.Instance.PlayerProfile.IsMBoxHalf = false;
			}
		}
		else
		{
			MBoxManager.Instance.receiveReward(_rewardIndexs);
			GameManager.Instance.PlayerProfile.MBox5HalfTime = 0;
			GameManager.Instance.PlayerProfile.IsMBox5Half = false;
		}
		GameManager.Instance.Save();
		_isFree = false;
	}

	private void createList()
	{
		_rewardList.Init(_dataList.Count, _listItemPrefab);
		UIPageScrollList rewardList = _rewardList;
		rewardList.EventFillData = (Action<IUIListObject, int>)Delegate.Combine(rewardList.EventFillData, new Action<IUIListObject, int>(fillData));
		UIPageScrollList rewardList2 = _rewardList;
		rewardList2.EventFreeData = (Action<IUIListObject, int>)Delegate.Combine(rewardList2.EventFreeData, new Action<IUIListObject, int>(freeData));
		UIPageScrollList rewardList3 = _rewardList;
		rewardList3.EventPlaySound = (Action)Delegate.Combine(rewardList3.EventPlaySound, new Action(playListSound));
		if (_rewardList.slider != null)
		{
			_rewardList.slider.knobColliderSizeFactor = Vector2.zero;
		}
	}

	public bool isShow()
	{
		return _isShow;
	}

	public void show()
	{
		_isShow = true;
		HomeStatesBarController.Instance.IsLockRefresh = false;
		_panel.BringIn();
		_rewardList.ResetListCount(_dataList.Count);
		_rewardList._isAutoScrollOffset = false;
		_rewardList.ScrollToItemIndex(0, 0f);
		_rewardList.IsReachHead = true;
		_rewardList.IsUseSound = false;
		_openBox.Hide(true);
		_closeBox.Hide(false);
		_freeBtn.controlIsEnabled = GameManager.Instance.PlayerProfile.FreeMboxTime > 0;
		_freeBtnText.Text = string.Format(LanguageTextManager.GetString("IDS_MBOX_FREE_BUTTON_LEFT"), GameManager.Instance.PlayerProfile.FreeMboxTime);
		_againBtn.Hide(true);
		_againText.Hide(true);
		_isBlock = false;
		_arrowBlue.Hide(false);
		_arrowYellow.Hide(true);
		_rewardList.GetComponent<Collider>().enabled = true;
		_waitingText.Hide(true);
		_getRewardBtn.Hide(true);
		_getRewardText.Hide(true);
		_giveupBtn.Hide(true);
		_giveupText.Hide(true);
		_itemsUI.play(0, false, true);
		_des.Hide(false);
		_lowerDes.Hide(true);
		if (GameManager.Instance.PlayerProfile.IsMBoxHalf)
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenCost / 2, 0);
			_openOffBg.Hide(false);
			_openOffText.Hide(false);
		}
		else
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenCost, 0);
			_openOffBg.Hide(true);
			_openOffText.Hide(true);
		}
		if (GameManager.Instance.PlayerProfile.IsMBox5Half)
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenAllCost / 2, 1);
			_open5OffText.Hide(false);
			_open5OffBg.Hide(false);
		}
		else
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenAllCost, 1);
			_open5OffText.Hide(true);
			_open5OffBg.Hide(true);
		}
		SpriteBase[] yellowLines = _yellowLines;
		foreach (SpriteBase spriteBase in yellowLines)
		{
			spriteBase.Hide(true);
		}
		SpriteBase[] shines = _shines;
		foreach (SpriteBase spriteBase2 in shines)
		{
			spriteBase2.Hide(true);
		}
		SetBtnLinks();
	}

	public void back()
	{
		HomeUIController.Instance.isShowingMysteryBox = false;
		SoundManager.Instance.PlaySoundEffect("ui_button_back");
		HomeStatesBarController.Instance.Show(false);
		hide();
		if (_from == 2)
		{
			HomeUIController.Instance.GoToInventory();
		}
		else if (_from == 1)
		{
			HomeUIController.Instance.GoToStore();
		}
		else
		{
			HomeUIController.Instance.GoToHome();
		}
		_from = 0;
	}

	public void hide()
	{
		SoundManager.Instance.PlaySoundEffect("ui_button_back");
		startRoll(false);
		_isShow = false;
		_panel.Dismiss();
		HomeStatesBarController.Instance.IsLockRefresh = false;
	}

	private void fillData(IUIListObject itemObject, int itemIndex)
	{
		MBoxItemController component = itemObject.gameObject.GetComponent<MBoxItemController>();
		if (!(component != null))
		{
			return;
		}
		int num = itemIndex;
		if (num >= _dataList.Count)
		{
			for (num -= _dataList.Count; num >= _randomList.Count; num -= _randomList.Count)
			{
			}
			component.fillData(_randomList[num]);
		}
		else
		{
			component.fillData(_dataList[num]);
		}
	}

	private void freeData(IUIListObject itemObject, int itemIndex)
	{
		MBoxItemController component = itemObject.gameObject.GetComponent<MBoxItemController>();
		if (component != null)
		{
			component.freeData();
		}
	}

	private void startRoll(bool isStart)
	{
		HomeUIController.Instance.ignoreBackKey = isStart;
		_back.Hide(isStart);
		_openBtn.Hide(isStart);
		_openAllBtn.Hide(isStart);
		_openAllText.Hide(isStart);
		_openText.Hide(isStart);
		_costText.Hide(isStart);
		_costAllText.Hide(isStart);
		_openBox.Hide(true);
		_closeBox.Hide(false);
		_rewardList.GetComponent<Collider>().enabled = false;
		_isBlock = true;
		_rewardList._isAutoScrollOffset = isStart;
		_arrowBlue.Hide(isStart);
		_arrowYellow.Hide(!isStart);
		_waitingText.Hide(!isStart);
		_rewardList.IsUseSound = isStart;
		_openOffBg.Hide(true);
		_openOffText.Hide(true);
		_itemsUI.play(isStart ? 1 : 0, false);
		_des.Hide(isStart);
		_lowerDes.Hide(true);
		if (GameManager.Instance.PlayerProfile.IsMBoxHalf)
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenCost / 2, 0);
			if (!isStart)
			{
				_openOffBg.Hide(false);
				_openOffText.Hide(false);
			}
		}
		else
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenCost, 0);
		}
		_open5OffText.Hide(true);
		_open5OffBg.Hide(true);
		if (GameManager.Instance.PlayerProfile.IsMBox5Half)
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenAllCost / 2, 1);
			if (!isStart)
			{
				_open5OffText.Hide(false);
				_open5OffBg.Hide(false);
			}
		}
		else
		{
			_mboxPromotion.setOriginalInt(GameManager.Instance.LateGameConst.MBoxOpenAllCost, 1);
		}
		if (isStart)
		{
			HomeStatesBarController.Instance.DisableBuyButton();
			HomeStatesBarController.Instance.IsLockRefresh = true;
			_freeBtn.gameObject.SetActive(false);
		}
		else
		{
			HomeStatesBarController.Instance.EnableBuyButton();
			_freeBtn.gameObject.SetActive(true);
			_freeBtn.controlIsEnabled = GameManager.Instance.PlayerProfile.FreeMboxTime > 0;
			_freeBtnText.Text = string.Format(LanguageTextManager.GetString("IDS_MBOX_FREE_BUTTON_LEFT"), GameManager.Instance.PlayerProfile.FreeMboxTime);
		}
		SpriteBase[] yellowLines = _yellowLines;
		foreach (SpriteBase spriteBase in yellowLines)
		{
			spriteBase.Hide(!isStart);
		}
		SpriteBase[] shines = _shines;
		foreach (SpriteBase spriteBase2 in shines)
		{
			spriteBase2.Hide(true);
		}
		if (!isStart)
		{
			if (_flyCardList != null)
			{
				foreach (MBoxFlyCardController flyCard in _flyCardList)
				{
					Glu.EngineCompat.EW2U4Parent.Set(flyCard.transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
					UnityEngine.Object.Destroy(flyCard.gameObject);
				}
				_flyCardList = null;
			}
			_rewardList.ResetListCount(_dataList.Count);
			_rewardList.ScrollToItemIndex(0, 0f);
		}
		for (int k = 0; k < _rewardList.Count; k++)
		{
			_rewardList.GetItem(k).gameObject.GetComponent<MBoxItemController>().setNotSelect();
			_rewardList.GetItem(k).gameObject.GetComponent<MBoxItemController>().disableButton(isStart);
		}
		SetBtnLinks();
	}

	private void onFree()
	{
		_isFree = true;
		onOpen();
	}

	private void onOpen()
	{
		if (!_isBlock && !_itemsUI.IsPlaying)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (_isFree)
			{
				_cost = 0;
			}
			else
			{
				_cost = _mboxPromotion.getCurrentInt(0);
			}
			if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= _cost)
			{
				GWalletHelper.SubtractCurrency(_cost, "DEBIT_IN_APP_PURCHASE", "MBox Open Cost");
				startRoll(true);
				_mboxPromotion.IsHide = true;
				int num = (int)((double)_randomList.Count * 1.5);
				_rewardList.ResetListCount(_dataList.Count + num);
				_rewardIndexs[0] = MBoxManager.Instance.getOpenReward();
				_scrollPointer = 1;
				_rewardList.ScrollToItemIndex(_dataList.Count * 1 + _rewardIndexs[0] - 2, _openScrollTime - 1f);
				_rewardCount = 1;
				StartCoroutine(startOpenAnim());
				PluginManager.Instance.trackMBox("Mbox_Open_1", _cost, null);
			}
			else
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
		}
	}

	private void onAgain()
	{
		SoundManager.Instance.PlaySoundEffect("ui_inventory_open");
		_againBtn.Hide(true);
		_againText.Hide(true);
		startRoll(false);
		if (_mboxPromotion.IsInTime)
		{
			_mboxPromotion.IsHide = false;
		}
		StartCoroutine(startReset());
	}

	private void onOpenAll()
	{
		if (!_isBlock && !_itemsUI.IsPlaying)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			_cost = _mboxPromotion.getCurrentInt(1);
			if (GameManager.Instance.PlayerProfile.CurrentHardCurrency >= _cost)
			{
				GWalletHelper.SubtractCurrency(_cost, "DEBIT_IN_APP_PURCHASE", "MBox Open Cost");
				startRoll(true);
				_mboxPromotion.IsHide = true;
				int num = (int)((double)(_randomList.Count * 1 * 3) + (double)_randomList.Count * 0.5);
				_rewardList.ResetListCount(_dataList.Count + num);
				_rewardIndexs = MBoxManager.Instance.getOpenAllRewards(3);
				_rewardCount = 3;
				_scrollPointer = 0;
				StartCoroutine(startOpenAllAnim());
				PluginManager.Instance.trackMBox("Mbox_Open_3", _cost, null);
			}
			else
			{
				PopupManager.Instance.ShowHcNotEnough();
			}
		}
	}

	private IEnumerator startReset()
	{
		_rewardList.ScrollToItemIndex(0, 0.5f);
		yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_rewardList.GetComponent<Collider>().enabled = true;
		_isBlock = false;
	}

	private IEnumerator startOpenAnim()
	{
		yield return new EW2U4WaitForSeconds(_openScrollTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		yield return StartCoroutine(startShine());
		yield return StartCoroutine(startFlash());
		yield return StartCoroutine(startFly());
		HomeStatesBarController.Instance.IsLockRefresh = false;
		yield return new EW2U4WaitForSeconds(_finishTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (GameManager.Instance.PlayerProfile.MBoxHalfTime >= GameManager.Instance.LateGameConst.MBoxHalfMaxTime || _isFree)
		{
			_againBtn.Hide(false);
			if (!_isFree)
			{
				GameManager.Instance.PlayerProfile.IsMBoxHalf = false;
			}
			getReward();
			_lowerDes.Text = LanguageTextManager.GetString("IDS_MBOX_GET_REWARD_INFO");
			_lowerDes.Hide(false);
			_againText.Hide(false);
			string[] items = new string[_rewardCount];
			for (int i = 0; i < _rewardCount; i++)
			{
				items[i] = MBoxManager.Instance.RandomList[_rewardIndexs[i]].Id;
			}
			if (!_isFree)
			{
				PluginManager.Instance.trackMBox("Mbox_Continue", _cost, items);
			}
		}
		else
		{
			_giveupBtn.Hide(false);
			_getRewardBtn.Hide(false);
			_giveupText.Hide(false);
			_getRewardText.Hide(false);
			_lowerDes.Text = string.Format(LanguageTextManager.GetString("IDS_MBOX_GIVE_UP_INFO_ANDROID"), Mathf.RoundToInt((float)_mboxOpenCost * 0.5f));
			_lowerDes.Hide(false);
			_giveupText.Text = string.Format(LanguageTextManager.GetString("IDS_MBOX_GIVE_UP_ANDROID"), Mathf.RoundToInt((float)_mboxOpenCost * 0.5f));
		}
		_waitingText.Hide(true);
		SetBtnLinks();
	}

	private IEnumerator startOpenAllAnim()
	{
		while (_scrollPointer < 3)
		{
			SpriteBase[] shines = _shines;
			foreach (SpriteBase sb in shines)
			{
				sb.Hide(true);
			}
			for (int j = 0; j < _rewardList.Count; j++)
			{
				_rewardList.GetItem(j).gameObject.GetComponent<MBoxItemController>().setNotSelect();
			}
			_rewardList.ScrollToItemIndex(_dataList.Count * 1 * (_scrollPointer + 1) + _rewardIndexs[_scrollPointer] - 2, _openAllScrollTime - 1f);
			_scrollPointer++;
			yield return new EW2U4WaitForSeconds(_openAllScrollTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
			yield return StartCoroutine(startShine());
			stopShine();
			yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		yield return StartCoroutine(startFlash());
		yield return StartCoroutine(startFly());
		HomeStatesBarController.Instance.IsLockRefresh = false;
		yield return new EW2U4WaitForSeconds(_finishTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (GameManager.Instance.PlayerProfile.MBox5HalfTime >= GameManager.Instance.LateGameConst.MBoxHalfMaxTime)
		{
			_againBtn.Hide(false);
			_againText.Hide(false);
			GameManager.Instance.PlayerProfile.IsMBox5Half = false;
			getReward();
			_lowerDes.Text = LanguageTextManager.GetString("IDS_MBOX_GET_REWARD_INFO");
			_lowerDes.Hide(false);
			string[] items = new string[_rewardCount];
			for (int k = 0; k < _rewardCount; k++)
			{
				items[k] = MBoxManager.Instance.RandomList[_rewardIndexs[k]].Id;
			}
			PluginManager.Instance.trackMBox("Mbox_Continue", _cost, items);
		}
		else
		{
			_giveupBtn.Hide(false);
			_getRewardBtn.Hide(false);
			_giveupText.Hide(false);
			_getRewardText.Hide(false);
			_lowerDes.Text = string.Format(LanguageTextManager.GetString("IDS_MBOX_GIVE_UP_INFO_ANDROID"), Mathf.RoundToInt((float)_mboxOpenAllCost * 0.5f));
			_lowerDes.Hide(false);
			_giveupText.Text = string.Format(LanguageTextManager.GetString("IDS_MBOX_GIVE_UP_ANDROID"), Mathf.RoundToInt((float)_mboxOpenAllCost * 0.5f));
		}
		_waitingText.Hide(true);
		SetBtnLinks();
	}

	private void stopShine()
	{
		_isShining = false;
		_shine.localPosition = new Vector3(_shineStop.localPosition.x, _shine.localPosition.y, _shine.localPosition.z);
	}

	private IEnumerator startShine()
	{
		SoundManager.Instance.PlaySoundEffect("ui_upgrade_s");
		SpriteBase[] shines = _shines;
		foreach (SpriteBase sb in shines)
		{
			sb.Hide(false);
		}
		_shine.localPosition = new Vector3(_oldShineX, _shine.localPosition.y, _shine.localPosition.z);
		_isShining = true;
		for (int j = 0; j < _rewardList.Count; j++)
		{
			_rewardList.GetItem(j).gameObject.GetComponent<MBoxItemController>().setSelect(_randomList[_rewardIndexs[_scrollPointer - 1] + handCtrl._list.IndexOffset]);
		}
		yield return new EW2U4WaitForSeconds(_shineTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator startFlash()
	{
		SoundManager.Instance.PlaySoundEffect("ui_summary_bonus");
		stopShine();
		Glu.EngineCompat.EW2U4Shuriken.Play(_flash); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		yield return new EW2U4WaitForSeconds(_flashTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private IEnumerator startFly()
	{
		SoundManager.Instance.PlaySoundEffect("item_loot");
		_openBox.Hide(false);
		_closeBox.Hide(true);
		_flash.Stop();
		_flyCardList = new List<MBoxFlyCardController>();
		for (int i = 0; i < _rewardCount; i++)
		{
			setCard(_randomList[_rewardIndexs[i]], _rewardSlot[i]);
		}
		yield return new EW2U4WaitForSeconds(_flyTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private void setCard(StoreData data, Transform target)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_flyItemCardPrefab) as GameObject;
		MBoxFlyCardController component = gameObject.GetComponent<MBoxFlyCardController>();
		if (!(component != null))
		{
			return;
		}
		GameObject mask = null;
		GameObject icon = UnityEngine.Object.Instantiate(data.StoreIcon) as GameObject;
		Color maskColor = Color.white;
		component.setAmount(data.Items[0].Count, false);
		component.setDetialShow(false);
		if (!data._isIap)
		{
			ItemData itemData = GameManager.Instance.ItemDatabase[data.Items[0].ItemID];
			EW_STORE_ITEM_TYPE storeItemType = MBoxManager.Instance.GetStoreItemType(data, itemData);
			if (storeItemType == EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR || storeItemType == EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
			{
				component.setDetialShow(true);
				component.Data = data;
			}
			if (itemData.MaskPrefab != null)
			{
				mask = UnityEngine.Object.Instantiate(itemData.MaskPrefab) as GameObject;
				maskColor = itemData._maskColor;
			}
		}
		else
		{
			component.setAmount((data.IapCost._hcCount <= 0) ? data.IapCost._scCount : data.IapCost._hcCount, true);
		}
		component.setIcon(icon, mask, maskColor);
		component.Target = target;
		component.fly(_flyTime);
		Glu.EngineCompat.EW2U4Parent.Set(component.transform, _openBox.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		component.transform.localPosition = new Vector3(0f, 0f, -1f);
		_flyCardList.Add(component);
	}

	private void SetBtnLinks()
	{
		handCtrl._Gamepad_A = null;
		handCtrl._Gamepad_X = null;
		handCtrl._Gamepad_Y = null;
		handCtrl._Gamepad_LT = null;
		handCtrl._Gamepad_RT = null;
		handCtrl._Gamepad_PAUSE = null;
		if (_freeBtn.gameObject.activeSelf && !_openBtn.IsHidden() && !_openAllBtn.IsHidden())
		{
			handCtrl._Gamepad_X = _freeBtn.GetComponent<ButtonLink>();
			handCtrl._Gamepad_LT = _openBtn.GetComponent<ButtonLink>();
			handCtrl._Gamepad_RT = _openAllBtn.GetComponent<ButtonLink>();
			handCtrl._selectedBtn.Selected = true;
		}
		else if (!_againBtn.IsHidden())
		{
			handCtrl._Gamepad_A = _againBtn.GetComponent<ButtonLink>();
			handCtrl._selectedBtn.Selected = false;
		}
		else if (!_getRewardBtn.IsHidden() && !_giveupBtn.IsHidden())
		{
			handCtrl._Gamepad_LT = _getRewardBtn.GetComponent<ButtonLink>();
			handCtrl._Gamepad_RT = _giveupBtn.GetComponent<ButtonLink>();
			handCtrl._selectedBtn.Selected = false;
		}
		else
		{
			handCtrl._selectedBtn.Selected = false;
		}
		handCtrl.SetBtnIcon();
		handCtrl.SetIcon();
	}
}
