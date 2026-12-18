using UnityEngine;

public class PromotionIAPController : MonoBehaviour
{
	public UIPanelTab[] _packTabs;

	public string[] _tabPackIds;

	public SpriteText _message;

	public SpriteText _title;

	public SpriteText _freeSpinText;

	public UIButton _buyButton;

	public UIButton _backButton;

	public StoreCardBoxController _storeCardController;

	private string[] _tabPackProductIDs;

	private bool _isPurchasing;

	private bool _purchasedSuccess;

	public HandControl handCtrl;

	private static PromotionIAPController _instance;

	public bool IsPurchasing
	{
		get
		{
			return _isPurchasing;
		}
	}

	public static PromotionIAPController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(PromotionIAPController)) as PromotionIAPController;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_title.Text = LanguageTextManager.GetString("IDS_SERVER_SELECT");
		_message.Text = LanguageTextManager.GetString("IDS_SERVER_SELECT_TIPS");
		_backButton.scriptWithMethodToInvoke = this;
		_backButton.methodToInvoke = "OnBackToHome";
		_buyButton.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
		_buyButton.scriptWithMethodToInvoke = this;
		_buyButton.methodToInvoke = "OnBuy";
		_tabPackProductIDs = new string[_tabPackIds.Length];
	}

	private void Start()
	{
		for (int i = 0; i < PromotionManager.Instance._dataList._iapFreeSpinsList.Count; i++)
		{
			_tabPackProductIDs[i] = PromotionManager.Instance._dataList._iapFreeSpinsList[i]._id;
		}
		InitTabs();
	}

	private void OnDestroy()
	{
	}

	private void InitTabs()
	{
		for (int i = 0; i < _packTabs.Length; i++)
		{
			_packTabs[i].Text = LanguageTextManager.GetString(_tabPackIds[i]);
			_packTabs[i].Data = _tabPackProductIDs[i];
			_packTabs[i].AddInputDelegate(OnTabPackTapped);
		}
		ResetFillData();
	}

	public void RefreshIAPPrice()
	{
		_storeCardController.RefreshIAPPrice();
	}

	public void Show()
	{
		EnableTab(true);
		ResetFillData();
		_isPurchasing = true;
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		HomeUIController.Instance.IAPPromotionIsShown = true;
	}

	public void Hide()
	{
		EnableTab(false);
		_isPurchasing = false;
		HomeUIController.Instance.IAPPromotionIsShown = false;
	}

	private void OnBuy()
	{
	}

	public void OnBackToHome()
	{
		Hide();
		HomeUIController.Instance.GoToHome();
		if (_purchasedSuccess && !PromotionManager.Instance.IAPPromotion.isInTime())
		{
			PromotionManager.Instance.CloseIAPPromotion();
		}
	}

	public void EnableTab(bool enable)
	{
		if (enable)
		{
			for (int i = 0; i < _packTabs.Length; i++)
			{
				_packTabs[i].Hide(false);
				_packTabs[i].Value = false;
			}
			_packTabs[0].Hide(false);
			_packTabs[0].Value = true;
		}
		else
		{
			for (int j = 0; j < _packTabs.Length; j++)
			{
				_packTabs[j].Hide(true);
				_packTabs[j].Value = false;
			}
		}
	}

	public void OnTabPackTapped(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP)
		{
			string productID = (string)ptr.targetObj.Data;
			FillDataByProductID(productID);
			ButtonLink component = _storeCardController._buyButton.GetComponent<ButtonLink>();
			if (ptr.targetObj.gameObject.name == "TabPack5")
			{
				component._detailBtn = _storeCardController._iapGiftButton;
			}
			else
			{
				component._detailBtn = null;
			}
		}
	}

	public void OnPurchaseSucceed(string id)
	{
		int promotionIAPFreeSpins = PromotionManager.Instance.GetPromotionIAPFreeSpins(id);
		GameManager.Instance.PlayerProfile.AddFreeSpins(promotionIAPFreeSpins);
		string format = LanguageTextManager.GetString("IDS_PROMOTION_IAP_FREE_SPIN_RECEIVE");
		format = string.Format(format, promotionIAPFreeSpins);
		NotificationConfig.createNotification(format, 3f);
		_purchasedSuccess = true;
	}

	private void ResetFillData()
	{
		string productID = _tabPackProductIDs[0];
		FillDataByProductID(productID);
	}

	private void FillDataByProductID(string productID)
	{
		StoreData storeData = StoreDataManager.Instance.GetStoreData(productID);
		_storeCardController.FillData(storeData);
		int promotionIAPFreeSpins = PromotionManager.Instance.GetPromotionIAPFreeSpins(productID);
		_freeSpinText.Text = string.Format(LanguageTextManager.GetString("IDS_PVP_RANK_MBOX_FREE"), promotionIAPFreeSpins);
	}
}
