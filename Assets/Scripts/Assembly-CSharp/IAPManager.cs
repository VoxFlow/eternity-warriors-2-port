using System;
using System.Collections;
using System.Collections.Generic;
using Glu.Kontagent;
using Glu.Plugins.AAds;
using Glu.Plugins.AInAppPurchase;
using PlayHaven;
using UnityEngine;

public class IAPManager : MonoBehaviour
{
	private const float UPDATE_TIME = 3f;

	private const int TIMEOUT_TIME = 10;

	private StoreDataList _storeDataList;

	private Dictionary<string, StoreData> _iapStoreData;

	private Dictionary<string, string> _iapStorePriceData;

	private CInAppPurchaseProduct[] _validProductList;

	private int _timeOut;

	private float _ew2TimeOutWindow;   // CD-033: _timeOut counts shipped frames (1800 = 60 s at 30 fps)

	private float _time;

	private float _iapTime;

	private string[] IAP_PRODUCT_LIST = new string[20]
	{
		"com.glu.ewarriors2.HC_10", "com.glu.ewarriors2.HC_20", "com.glu.ewarriors2.HC_30", "com.glu.ewarriors2.HC_40", "com.glu.ewarriors2.HC_50", "com.glu.ewarriors2.HC_60", "com.glu.ewarriors2.SC_10", "com.glu.ewarriors2.SC_20", "com.glu.ewarriors2.SC_30", "com.glu.ewarriors2.SC_40",
		"com.glu.ewarriors2.SC_50", "com.glu.ewarriors2.SC_60", "com.glu.ewarriors2.HC_70", "com.glu.ewarriors2.HC_80", "com.glu.ewarriors2.HC_90", "com.glu.ewarriors2.HC_100", "com.glu.ewarriors2.HC_110", "com.glu.ewarriors2.HC_120", "com.glu.ewarriors2.HC_130", "com.glu.ewarriors2.HC_140"
	};

	private int[] IAP_USD_LIST = new int[20]
	{
		199, 499, 999, 1999, 4999, 9999, 199, 499, 999, 1999,
		4999, 9999, 99, 199, 1999, 4999, 9999, 1999, 4999, 9999
	};

	private static IAPManager _instance;

	public static bool _isIapOn;

	private bool _isSymbolSent;

	public bool _isPurchaseTransactionning;

	private string _preferedIapProductId;

	private string _preferedIapProductId2;

	private bool MATReporting;

	private string androidTStoreProductID = string.Empty;

	private bool androidTStoreSubscription;

	private string _oneTimeRecommendIapId;

	public IapPopupDataBase _iapPopupDataBase;

	public IapOneTimeRecommendDataBase _iapOneTimeRecommendDataBase;

	public static IAPManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(IAPManager)) as IAPManager;
			}
			return _instance;
		}
	}

	public int getIapDollar(string iapId)
	{
		for (int i = 0; i < IAP_PRODUCT_LIST.Length; i++)
		{
			if (iapId.ToLower().StartsWith(IAP_PRODUCT_LIST[i].ToLower()))
			{
				return IAP_USD_LIST[i];
			}
		}
		return 0;
	}

	private void OnDestroy()
	{
		AInAppPurchase.ReceiptReceived -= HandleReceiptReceived;
		AInAppPurchase.PurchaseFailed -= HandlePurchaseFailed;
		AInAppPurchase.PurchaseCancelled -= HandlePurchaseCancelled;
		AInAppPurchase.StoreItemsReceived -= HandleStoreItemsReceived;
		AInAppPurchase.Destroy();
		_instance = null;
	}

	private void Start()
	{
		Logger.log(LOG_TYPE.StoreData, "============ IAP ============= init");
		StartCoroutine(InitIapStoreData());
		ICInAppPurchase.GetInstance().Init(IAP_PRODUCT_LIST);
		InAppPurchaseProperties inAppPurchaseProperties = new InAppPurchaseProperties();
		inAppPurchaseProperties.MobileAppTrackingRevenueTracking = false;
		InAppPurchaseProperties properties = inAppPurchaseProperties;
		AInAppPurchase.Init(properties);
		AInAppPurchase.ReceiptReceived += HandleReceiptReceived;
		AInAppPurchase.PurchaseFailed += HandlePurchaseFailed;
		AInAppPurchase.PurchaseCancelled += HandlePurchaseCancelled;
		AInAppPurchase.StoreItemsReceived += HandleStoreItemsReceived;
		if (AJavaTools.Util.IsFirstLaunch())
		{
			PlayerPrefs.SetString("AndroidLastRestoreTransactionRequestTime", DateTime.Now.ToString());
			PlayerPrefs.SetString("AndroidLastRecordedDoubleCoinFlag", "false");
		}
		else
		{
			string value = PlayerPrefs.GetString("AndroidLastRestoreTransactionRequestTime", DateTime.Now.ToString());
			PlayerPrefs.SetString("AndroidLastRestoreTransactionRequestTime", value);
			DateTime dateTime = Convert.ToDateTime(value);
			double totalDays = (DateTime.Now - dateTime).TotalDays;
			if (totalDays > 7.0 || PlayerPrefs.GetString("AndroidLastRecordedDoubleCoinFlag", "false") == "false")
			{
				GameManager.Instance.forceDoubleCoin = false;
				PlayerPrefs.SetString("AndroidLastRecordedDoubleCoinFlag", "false");
			}
			else if (PlayerPrefs.GetString("AndroidLastRecordedDoubleCoinFlag") == "true")
			{
				GameManager.Instance.forceDoubleCoin = true;
			}
		}
		QueryInitialStoreItems();
	}

	private IEnumerator InitIapStoreData()
	{
		while (!StoreDataManager.Instance.IsReady)
		{
			yield return null;
		}
		_storeDataList = StoreDataManager.Instance.GetStoreDataListByLang();
		_iapStoreData = new Dictionary<string, StoreData>();
		StoreData[] dataTable = _storeDataList._dataTable;
		foreach (StoreData data in dataTable)
		{
			if (data._isIap)
			{
				_iapStoreData.Add(data.IapCost.IapId.ToLower(), data);
			}
		}
	}

	public void ClearStoreDataList()
	{
		if (!(_storeDataList == null))
		{
			StoreData[] dataTable = _storeDataList._dataTable;
			foreach (StoreData storeData in dataTable)
			{
				storeData._storeIcon = null;
			}
		}
	}

	private void Update()
	{
		if (!_isIapOn)
		{
			return;
		}
		if (CombatController._inPause)
		{
			if (!IsAvailable() || !IsTurnedOn())
			{
				return;
			}
			if (_isPurchaseTransactionning)
			{
				CheckTransactionnStatus();
			}
			CheckIAPSuccessList();
			if (_isPurchaseTransactionning)
			{
				if (_timeOut > 1800)
				{
					_timeOut = 0;
					HideTransactionnMessage();
					_isPurchaseTransactionning = false;
					ShowTimeOutMessage();
				}
				if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDue(ref _ew2TimeOutWindow)) _timeOut++;   // CD-033
			}
			else
			{
				_timeOut = 0;
			}
			return;
		}
		_time += Time.deltaTime;
		if (!(_time > 3f))
		{
			return;
		}
		_time = 0f;
		if (!IsAvailable() || !IsTurnedOn())
		{
			return;
		}
		if (Application.internetReachability != NetworkReachability.NotReachable)
		{
			UpdateProductList();
		}
		if (_isPurchaseTransactionning)
		{
			CheckTransactionnStatus();
		}
		CheckIAPSuccessList();
		if (_isPurchaseTransactionning)
		{
			if (_timeOut > 10)
			{
				_timeOut = 0;
				HideTransactionnMessage();
				_isPurchaseTransactionning = false;
				ShowTimeOutMessage();
			}
			_timeOut++;
		}
		else
		{
			_timeOut = 0;
		}
	}

	public void UpdateProductList()
	{
	}

	private void CheckTransactionnStatus()
	{
	}

	public PurchaseResolution ConvertToPHPurchaseResolutionType(ICInAppPurchase.TRANSACTION_STATE nVal)
	{
		switch (nVal)
		{
		case ICInAppPurchase.TRANSACTION_STATE.SUCCESS:
			return PurchaseResolution.Buy;
		case ICInAppPurchase.TRANSACTION_STATE.CANCELLED:
			return PurchaseResolution.Cancel;
		case ICInAppPurchase.TRANSACTION_STATE.FAILED:
			return PurchaseResolution.Error;
		default:
			return PurchaseResolution.Error;
		}
	}

	public void CheckIAPSuccessList()
	{
	}

	public void BuyProduct(string pruductId, bool subscription = false)
	{
		MATReporting = true;
		if (IsAvailable() && IsTurnedOn())
		{
			if (AJavaTools.Properties.IsBuildTStore())
			{
				string empty = string.Empty;
				androidTStoreProductID = pruductId.ToLower();
				androidTStoreSubscription = subscription;
				bool flag = _iapStoreData[androidTStoreProductID].IapCost._hcCount > 0;
				int num = ((!flag) ? _iapStoreData[androidTStoreProductID].IapCost._scCount : _iapStoreData[androidTStoreProductID].IapCost._hcCount);
				AJavaTools.UI.ShowAlert(message: (!flag) ? (empty + string.Format(LanguageTextManager.GetString("IDS_TSTORE_PURCHASE_SC"), num.ToString(), GetProductPriceStr(androidTStoreProductID))) : (empty + string.Format(LanguageTextManager.GetString("IDS_TSTORE_PURCHASE_HC"), num.ToString(), GetProductPriceStr(androidTStoreProductID))), gameObjectName: base.gameObject.name, callbackName: "AndroidTStorePurchase", title: string.Empty, buttonPositive: LanguageTextManager.GetString("IDS_BUTTON_OK"), buttonNegative: LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE"), buttonNeutral: string.Empty);
			}
			else if (subscription)
			{
				AInAppPurchase.RequestPurchase(pruductId.ToLower(), ItemType.Subscription, "subscription");
			}
			else
			{
				AInAppPurchase.RequestPurchase(pruductId.ToLower());
			}
			_isPurchaseTransactionning = true;
			ShowTransactionnMessage();
			_iapTime = Time.realtimeSinceStartup;
		}
	}

	public void AndroidTStorePurchase(string info)
	{
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			if (androidTStoreSubscription)
			{
				AInAppPurchase.RequestPurchase(androidTStoreProductID.ToLower(), ItemType.Subscription, "subscription");
			}
			else
			{
				AInAppPurchase.RequestPurchase(androidTStoreProductID.ToLower());
			}
		}
	}

	private void ShowTransactionnMessage()
	{
		if (!(AJavaTools.Properties.GetBuildType() == "amazon") && !AJavaTools.Properties.IsBuildTStore() && !(null == PopupManager.Instance))
		{
			string message = LanguageTextManager.GetString("IDS_BUTTON_LOADING");
			PopupManager.Instance.ShowTextPopup(message);
		}
	}

	private void HideTransactionnMessage()
	{
		if (!(null == PopupManager.Instance))
		{
			PopupManager.Instance.Close();
		}
	}

	private void ShowTimeOutMessage()
	{
		if (!AJavaTools.Properties.IsBuildTStore() && !(null == PopupManager.Instance))
		{
			string message = LanguageTextManager.GetString("IDS_CONNECTING_TIME_OUT");
			PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePop");
		}
	}

	private void ShowSusscessWithExtraItem(ItemData iData)
	{
		string upperMessage = LanguageTextManager.GetString("IDS_GIFT_POPUP_TEXT");
		GameObject gameObject = UnityEngine.Object.Instantiate(iData.PicPrefab) as GameObject;
		if (null != iData.MaskPrefab)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(iData.MaskPrefab) as GameObject;
			Transform transform = gameObject2.transform;
			Glu.EngineCompat.EW2U4Parent.Set(transform, gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject2.GetComponent<PackedSprite>().Color = iData._maskColor;
			transform.localPosition = new Vector3(0f, -1f);
		}
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		buttonConfig.script = this;
		buttonConfig._method = "ClosePop";
		PopupManager.Instance.ShowPopup(upperMessage, string.Empty, string.Empty, string.Empty, gameObject, null, buttonConfig, null, null);
	}

	private void ShowSuccessMessage(int hcCount, int scCount)
	{
		if (!(AJavaTools.Properties.GetBuildType() == "amazon") && !AJavaTools.Properties.IsBuildTStore())
		{
			string message = string.Empty;
			if (hcCount > 0)
			{
				message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_SUCCESSFUL");
			}
			else if (scCount > 0)
			{
				message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_SUCCESSFUL");
			}
			if (!(null == PopupManager.Instance))
			{
				PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePop");
			}
		}
	}

	private void ClosePop()
	{
		if (!(null == PopupManager.Instance))
		{
			PopupManager.Instance.Close();
		}
	}

	private void ShowFailedMessage()
	{
		if (!(AJavaTools.Properties.GetBuildType() == "amazon") && !AJavaTools.Properties.IsBuildTStore() && !(null == PopupManager.Instance))
		{
			PopupManager.Instance.Close();
			string message = LanguageTextManager.GetString("IDS_IAP_PURCHASE_FAILED");
			PopupManager.Instance.ShowGeneralPopup(message, LanguageTextManager.GetString("IDS_BUTTON_OK"), this, "ClosePop");
		}
	}

	private void HandlePurchaseSuccess(string successProductID)
	{
		if (successProductID == null)
		{
			return;
		}
		Debug.Log("NKM--_iapStoreData[successProductID]" + _iapStoreData[successProductID]);
		Debug.Log("NKM--__iapStoreData[successProductID].IapCost" + _iapStoreData[successProductID].IapCost);
		int hcCount = _iapStoreData[successProductID].IapCost._hcCount;
		int scCount = _iapStoreData[successProductID].IapCost._scCount;
		if (IsIapProductOnSale(successProductID))
		{
			hcCount = _iapStoreData[successProductID].SaleOffIapCost._hcCount;
			scCount = _iapStoreData[successProductID].SaleOffIapCost._scCount;
		}
		GWalletHelper.AddSoftCurrency(scCount, "CREDIT_SC", successProductID);
		GWalletHelper.AddCurrency(hcCount, "CREDIT_GC_PURCHASE", successProductID);
		GameManager.Instance.PlayerProfile.AddSoftCurrency(scCount);
		bool flag = false;
		ItemData itemData = null;
		StoreData storeData = _iapStoreData[successProductID];
		ItemPack[] items = storeData.Items;
		foreach (ItemPack itemPack in items)
		{
			string itemID = itemPack.ItemID;
			if ("0" != itemID)
			{
				itemData = GameManager.Instance.ItemDatabase[itemID];
			}
			if (null != itemData)
			{
				flag = true;
				switch (ItemData.GetItemType(itemData))
				{
				case ItemData.ItemType.Weapon:
				case ItemData.ItemType.Armor:
				{
					EquipAttList attList = UiUtils.GetAttList(itemData);
					ItemInfo info2 = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
					GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info2, attList);
					PluginManager.Instance.trackGift(successProductID);
					break;
				}
				case ItemData.ItemType.Drug:
				case ItemData.ItemType.Element:
				{
					ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
					GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, itemPack.Count);
					StoreUIController.Instance.RefreshOwnCount();
					break;
				}
				}
			}
		}
		if (storeData._isJustOneTimeRecommendIap)
		{
			GameManager.Instance.PlayerProfile.IsIapRecommendBought = true;
			if (null != StoreUIController.Instance)
			{
				StoreUIController.Instance.ReSetupStore();
			}
		}
		GameManager.Instance.PlayerProfile.BuyIAP(successProductID, GetProductPriceStr(successProductID), 0f, hcCount, scCount);
		if ((bool)PromotionIAPController.Instance && PromotionIAPController.Instance.IsPurchasing)
		{
			PromotionIAPController.Instance.OnPurchaseSucceed(_iapStoreData[successProductID]._id);
		}
		GameManager.Instance.Save();
		if (hcCount > 0)
		{
			PluginManager.Instance.trackGainHc("HC_IAP", hcCount);
		}
		bool flag2 = hcCount > 0;
		int num = ((!flag2) ? scCount : hcCount);
		PluginManager.HcSource source = ((GameManager.Instance.CurrentState != GameManager.State.COMBAT) ? PluginManager.HcSource.E_HCS_STORE : PluginManager.HcSource.E_HCS_IN_GAME);
		PluginManager.Instance.trackIAPPurchase(source, flag2, successProductID, num, GetProductPriceStr(successProductID));
		if (!flag2)
		{
			PluginManager.Instance.trackGainSc("Iap", num);
		}
		if (_iapStoreData[successProductID]._isJustOneTimeRecommendIap)
		{
			int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
			FlurryManager.Instance.SendEvent_RecommendedIapPopupBuySucceed(successProductID, currentLevel);
		}
		if (!flag)
		{
			ShowSuccessMessage(hcCount, scCount);
		}
		else if (storeData.Items.Length == 1)
		{
			ShowSusscessWithExtraItem(itemData);
		}
		else if (storeData.Items.Length == 3)
		{
			ShowSuccessMessage(hcCount, scCount);
		}
	}

	private void AwardExtraItem(string successProductID)
	{
		if (_iapStoreData == null || !_iapStoreData.ContainsKey(successProductID))
		{
			return;
		}
		bool flag = false;
		ItemData itemData = null;
		StoreData storeData = _iapStoreData[successProductID];
		string itemID = storeData.Items[0].ItemID;
		if ("0" != itemID)
		{
			itemData = GameManager.Instance.ItemDatabase[itemID];
		}
		if (null != itemData)
		{
			flag = true;
			ItemData.ItemType itemType = ItemData.GetItemType(itemData);
			if (itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon)
			{
				EquipAttList attList = UiUtils.GetAttList(itemData);
				ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
				GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, attList);
			}
		}
		if (flag)
		{
			ShowSusscessWithExtraItem(itemData);
		}
	}

	private void FindFitHcProduct(int hcNeedCount, int scNeedCount)
	{
		if (hcNeedCount <= 0)
		{
		}
	}

	private string FindMinHcProduct()
	{
		string result = null;
		int num = 0;
		foreach (StoreData value in _iapStoreData.Values)
		{
			if (value.IapCost._hcCount > 0)
			{
				if (num == 0)
				{
					num = value.IapCost._hcCount;
					result = value.IapCost.IapId.ToLower();
				}
				else if (value.IapCost._hcCount < num)
				{
					num = value.IapCost._hcCount;
					result = value.IapCost.IapId.ToLower();
				}
			}
		}
		return result;
	}

	private string FindRecommendHcProduct()
	{
		return GameManager.Instance.LateGameConst.RecommendIAPHcId;
	}

	private string FindRecommendHcProduct2()
	{
		string empty = string.Empty;
		return GameManager.Instance.LateGameConst.RecommendIAPHcId_2;
	}

	private string FindRecommendScProduct()
	{
		return GameManager.Instance.LateGameConst.RecommnedIAPScId;
	}

	private string FindRecommendScProduct2()
	{
		return GameManager.Instance.LateGameConst.RecommnedIAPScId_2;
	}

	private string FindMinScProduct()
	{
		string result = null;
		int num = 0;
		foreach (StoreData value in _iapStoreData.Values)
		{
			if (value.IapCost._scCount > 0)
			{
				if (num == 0)
				{
					num = value.IapCost._scCount;
					result = value.IapCost.IapId.ToLower();
				}
				else if (value.IapCost._scCount < num)
				{
					num = value.IapCost._scCount;
					result = value.IapCost.IapId.ToLower();
				}
			}
		}
		return result;
	}

	public void ShowIapPurchaseConfirmHc()
	{
		if (null == RecommendIAPPopupController.Instance)
		{
			return;
		}
		string text = FindRecommendHcProduct().ToLower();
		string text2 = FindRecommendHcProduct2().ToLower();
		if (text != null && text2 != null)
		{
			CombatController.Instance.isShowingRecommendedIAPPopUp = true;
			_preferedIapProductId = text;
			_preferedIapProductId2 = text2;
			StoreData storeData = _iapStoreData[_preferedIapProductId];
			string format = string.Empty;
			if (storeData.IapCost._hcCount > 0)
			{
				format = LanguageTextManager.GetString("IDS_NAME_CREDITS");
			}
			else if (storeData.IapCost._scCount > 0)
			{
				format = LanguageTextManager.GetString("IDS_NAME_COINS");
			}
			int number = storeData.IapCost._hcCount + storeData.IapCost._scCount;
			string splitNumberString = StringUtils.GetSplitNumberString(number);
			splitNumberString = string.Format(format, splitNumberString);
			string freeItemCount = string.Empty;
			if (storeData.IapCost._bonusAdd > 0)
			{
				string splitNumberString2 = StringUtils.GetSplitNumberString(storeData.IapCost._bonusAdd);
				string format2 = LanguageTextManager.GetString("IDS_FREE_IAP");
				freeItemCount = string.Format(format2, splitNumberString2);
			}
			string productPriceStr = Instance.GetProductPriceStr(_preferedIapProductId);
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = productPriceStr;
			buttonConfig.script = this;
			buttonConfig._method = "BuyPreferedProduct";
			GameObject itemIcon = UnityEngine.Object.Instantiate(storeData.StoreIcon) as GameObject;
			RecommendIAPItem recommendIAPItem = new RecommendIAPItem();
			recommendIAPItem._buttonConfig = buttonConfig;
			recommendIAPItem._displayName = LanguageTextManager.GetString(storeData._displayName);
			recommendIAPItem._itemCount = splitNumberString;
			recommendIAPItem._freeItemCount = freeItemCount;
			recommendIAPItem._itemIcon = itemIcon;
			StoreData storeData2 = _iapStoreData[_preferedIapProductId2];
			string format3 = string.Empty;
			if (storeData.IapCost._hcCount > 0)
			{
				format3 = LanguageTextManager.GetString("IDS_NAME_CREDITS");
			}
			else if (storeData.IapCost._scCount > 0)
			{
				format3 = LanguageTextManager.GetString("IDS_NAME_COINS");
			}
			int number2 = storeData2.IapCost._hcCount + storeData2.IapCost._scCount;
			string splitNumberString3 = StringUtils.GetSplitNumberString(number2);
			splitNumberString3 = string.Format(format3, splitNumberString3);
			string productPriceStr2 = Instance.GetProductPriceStr(_preferedIapProductId2);
			ButtonConfig buttonConfig2 = new ButtonConfig();
			buttonConfig2._text = productPriceStr2;
			buttonConfig2.script = this;
			buttonConfig2._method = "BuyPreferedProduct2";
			GameObject itemIcon2 = UnityEngine.Object.Instantiate(storeData2.StoreIcon) as GameObject;
			string freeItemCount2 = string.Empty;
			if (storeData2.IapCost._bonusAdd > 0)
			{
				string splitNumberString4 = StringUtils.GetSplitNumberString(storeData2.IapCost._bonusAdd);
				string format4 = LanguageTextManager.GetString("IDS_FREE_IAP");
				freeItemCount2 = string.Format(format4, splitNumberString4);
			}
			RecommendIAPItem recommendIAPItem2 = new RecommendIAPItem();
			recommendIAPItem2._buttonConfig = buttonConfig2;
			recommendIAPItem2._displayName = LanguageTextManager.GetString(storeData2._displayName);
			recommendIAPItem2._itemCount = splitNumberString3;
			recommendIAPItem2._freeItemCount = freeItemCount2;
			recommendIAPItem2._itemIcon = itemIcon2;
			string tipMessage = string.Empty;
			if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				string text3 = LanguageTextManager.GetString("IDS_WARNING_LOSE_CONNECTION");
				tipMessage = text3;
			}
			if (NetworkManager.Instance.IsMultiplayerEnabled)
			{
				string text4 = LanguageTextManager.GetString("IDS_WARNING_LOSE_CONNECTION");
				tipMessage = text4;
			}
			RecommendIAPPopupController.Instance.Setup(recommendIAPItem, recommendIAPItem2, tipMessage);
			RecommendIAPPopupController.Instance.Show();
		}
	}

	public void ShowIapPurchaseConfirmSc()
	{
		if (null == RecommendIAPPopupController.Instance)
		{
			return;
		}
		string text = FindRecommendScProduct().ToLower();
		string text2 = FindRecommendScProduct2().ToLower();
		if (text != null && text2 != null)
		{
			CombatController.Instance.isShowingRecommendedIAPPopUp = true;
			_preferedIapProductId = text;
			_preferedIapProductId2 = text2;
			StoreData storeData = _iapStoreData[_preferedIapProductId];
			string format = string.Empty;
			if (storeData.IapCost._hcCount > 0)
			{
				format = LanguageTextManager.GetString("IDS_NAME_CREDITS");
			}
			else if (storeData.IapCost._scCount > 0)
			{
				format = LanguageTextManager.GetString("IDS_NAME_COINS");
			}
			int number = storeData.IapCost._hcCount + storeData.IapCost._scCount;
			string splitNumberString = StringUtils.GetSplitNumberString(number);
			splitNumberString = string.Format(format, splitNumberString);
			string productPriceStr = Instance.GetProductPriceStr(_preferedIapProductId);
			ButtonConfig buttonConfig = new ButtonConfig();
			buttonConfig._text = productPriceStr;
			buttonConfig.script = this;
			buttonConfig._method = "BuyPreferedProduct";
			GameObject itemIcon = UnityEngine.Object.Instantiate(storeData.StoreIcon) as GameObject;
			string freeItemCount = string.Empty;
			if (storeData.IapCost._bonusAdd > 0)
			{
				string splitNumberString2 = StringUtils.GetSplitNumberString(storeData.IapCost._bonusAdd);
				string format2 = LanguageTextManager.GetString("IDS_FREE_IAP");
				freeItemCount = string.Format(format2, splitNumberString2);
			}
			RecommendIAPItem recommendIAPItem = new RecommendIAPItem();
			recommendIAPItem._buttonConfig = buttonConfig;
			recommendIAPItem._displayName = LanguageTextManager.GetString(storeData._displayName);
			recommendIAPItem._itemCount = splitNumberString;
			recommendIAPItem._freeItemCount = freeItemCount;
			recommendIAPItem._itemIcon = itemIcon;
			StoreData storeData2 = _iapStoreData[_preferedIapProductId2];
			string format3 = string.Empty;
			if (storeData.IapCost._hcCount > 0)
			{
				format3 = LanguageTextManager.GetString("IDS_NAME_CREDITS");
			}
			else if (storeData.IapCost._scCount > 0)
			{
				format3 = LanguageTextManager.GetString("IDS_NAME_COINS");
			}
			int number2 = storeData2.IapCost._hcCount + storeData2.IapCost._scCount;
			string splitNumberString3 = StringUtils.GetSplitNumberString(number2);
			splitNumberString3 = string.Format(format3, splitNumberString3);
			string productPriceStr2 = Instance.GetProductPriceStr(_preferedIapProductId2);
			ButtonConfig buttonConfig2 = new ButtonConfig();
			buttonConfig2._text = productPriceStr2;
			buttonConfig2.script = this;
			buttonConfig2._method = "BuyPreferedProduct2";
			GameObject itemIcon2 = UnityEngine.Object.Instantiate(storeData2.StoreIcon) as GameObject;
			string freeItemCount2 = string.Empty;
			if (storeData2.IapCost._bonusAdd > 0)
			{
				string splitNumberString4 = StringUtils.GetSplitNumberString(storeData2.IapCost._bonusAdd);
				string format4 = LanguageTextManager.GetString("IDS_FREE_IAP");
				freeItemCount2 = string.Format(format4, splitNumberString4);
			}
			RecommendIAPItem recommendIAPItem2 = new RecommendIAPItem();
			recommendIAPItem2._buttonConfig = buttonConfig2;
			recommendIAPItem2._displayName = LanguageTextManager.GetString(storeData2._displayName);
			recommendIAPItem2._itemCount = splitNumberString3;
			recommendIAPItem2._freeItemCount = freeItemCount2;
			recommendIAPItem2._itemIcon = itemIcon2;
			string tipMessage = string.Empty;
			if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsServer)
			{
				string text3 = LanguageTextManager.GetString("IDS_WARNING_LOSE_CONNECTION");
				tipMessage = text3;
			}
			if (NetworkManager.Instance.IsMultiplayerEnabled)
			{
				string text4 = LanguageTextManager.GetString("IDS_WARNING_LOSE_CONNECTION");
				tipMessage = text4;
			}
			RecommendIAPPopupController.Instance.Setup(recommendIAPItem, recommendIAPItem2, tipMessage);
			RecommendIAPPopupController.Instance.Show();
		}
	}

	public void BuyPreferedProduct()
	{
		if (null != RecommendIAPPopupController.Instance)
		{
			RecommendIAPPopupController.Instance.Hide();
		}
		if (ICInAppPurchase.GetInstance().IsTurnedOn())
		{
			if (_preferedIapProductId != null)
			{
				BuyProduct(_preferedIapProductId);
				int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
				int playerCount = GameManager.Instance.GetPlayerCount();
				bool flag = _iapStoreData[_preferedIapProductId].IapCost._hcCount > 0;
				int amount = ((!flag) ? _iapStoreData[_preferedIapProductId].IapCost._scCount : _iapStoreData[_preferedIapProductId].IapCost._hcCount);
				PluginManager.Instance.trackIAPPurchaseAttempt(PluginManager.HcSource.E_HCS_IN_GAME, flag, _preferedIapProductId, amount, playerCount);
				FlurryManager.Instance.SendEvent_IngameIAPPopupChoice(_preferedIapProductId, "small", currentLevel);
			}
		}
		else
		{
			string message = LanguageTextManager.GetString("IDS_APP_TEXT1");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			if (null != PopupManager.Instance)
			{
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePop");
			}
		}
	}

	public void BuyPreferedProduct2()
	{
		if (null != RecommendIAPPopupController.Instance)
		{
			RecommendIAPPopupController.Instance.Hide();
		}
		if (ICInAppPurchase.GetInstance().IsTurnedOn())
		{
			if (_preferedIapProductId2 != null)
			{
				BuyProduct(_preferedIapProductId2);
				int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
				int playerCount = GameManager.Instance.GetPlayerCount();
				bool flag = _iapStoreData[_preferedIapProductId].IapCost._hcCount > 0;
				int amount = ((!flag) ? _iapStoreData[_preferedIapProductId].IapCost._scCount : _iapStoreData[_preferedIapProductId].IapCost._hcCount);
				PluginManager.Instance.trackIAPPurchaseAttempt(PluginManager.HcSource.E_HCS_IN_GAME, flag, _preferedIapProductId, amount, playerCount);
				FlurryManager.Instance.SendEvent_IngameIAPPopupChoice(_preferedIapProductId2, "usual", currentLevel);
			}
		}
		else
		{
			string message = LanguageTextManager.GetString("IDS_APP_TEXT1");
			string buttonText = LanguageTextManager.GetString("IDS_BUTTON_OK");
			if (null != PopupManager.Instance)
			{
				PopupManager.Instance.ShowGeneralPopup(message, buttonText, this, "ClosePop");
			}
		}
	}

	public bool IsProductValid(string productID)
	{
		bool result = false;
		if (_validProductList != null)
		{
			CInAppPurchaseProduct[] validProductList = _validProductList;
			foreach (CInAppPurchaseProduct cInAppPurchaseProduct in validProductList)
			{
				if (cInAppPurchaseProduct.GetProductIdentifier() == productID)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool IsTurnedOn()
	{
		return true;
	}

	public bool IsAvailable()
	{
		return AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Billing);
	}

	public string GetProductPriceStr(string productID)
	{
		if (_iapStorePriceData != null && _iapStorePriceData.ContainsKey(productID.ToLower()))
		{
			Debug.Log("**SUBSCRIPTION DEBUG** productID: " + productID.ToLower() + " " + _iapStorePriceData[productID.ToLower()]);
			return _iapStorePriceData[productID.ToLower()];
		}
		Debug.Log("**SUBSCRIPTION DEBUG** productID: " + productID + " does not exist");
		return null;
	}

	public bool IsIapProductOnSale(string productId)
	{
		bool result = false;
		StoreData storeData = _iapStoreData[productId];
		DateTime pSTDateTime = TimeUtils.GetPSTDateTime();
		if (storeData._saleStartTime != "0" && storeData._saleEndTime != "0")
		{
			DateTime value = TimeUtils.ConvertFromStringWithSplit(storeData._saleStartTime, ",");
			DateTime value2 = TimeUtils.ConvertFromStringWithSplit(storeData._saleEndTime, ",");
			if (pSTDateTime.CompareTo(value2) <= 0 && pSTDateTime.CompareTo(value) >= 0 && storeData._saleOff > 1E-05f)
			{
				result = true;
			}
		}
		return result;
	}

	public StoreData GetIapProductStoreData(string productId)
	{
		return _iapStoreData[productId];
	}

	public string GetIapPopupIapId(string mostExpensiveIapId)
	{
		string result = _iapPopupDataBase._defaultRecommendIapId;
		IapPopupData[] dataTable = _iapPopupDataBase._dataTable;
		foreach (IapPopupData iapPopupData in dataTable)
		{
			if (iapPopupData._mostConsumeIapId.Equals(mostExpensiveIapId))
			{
				result = iapPopupData._recommendIapId;
			}
		}
		return result;
	}

	public string GetOneTimeRecommendIapId(string lastIapId)
	{
		string result = string.Empty;
		IapOneTimeRecommendData[] dataTable = _iapOneTimeRecommendDataBase._dataTable;
		foreach (IapOneTimeRecommendData iapOneTimeRecommendData in dataTable)
		{
			if (iapOneTimeRecommendData._lastIapId.Equals(lastIapId))
			{
				result = iapOneTimeRecommendData._recommendIapId;
				break;
			}
		}
		return result;
	}

	public bool ShouldShowIapOneTimeRecommend()
	{
		return false;
	}

	public bool TryShowIapOneTimeRecommend()
	{
		return false;
	}

	public void OnRecommendIapPopBuyButtonTapped()
	{
		IapOneTimeRecommendPopupController.Instance.Close();
		BuyOneTimeRecommendIap();
	}

	public void BuyOneTimeRecommendIap()
	{
		BuyProduct(_oneTimeRecommendIapId);
	}

	public void OnRecommendIapPopLaterButtonTapped()
	{
		IapOneTimeRecommendPopupController.Instance.Close();
	}

	private void HandleReceiptReceived(object sender, ReceiptReceivedEventArgs e)
	{
		Receipt receipt = e.Receipt;
		string sKU = receipt.Sku;
		ItemType type = receipt.Type;
		if ((type & ItemType.InAppPurchase) != ItemType.Unknown)
		{
			string text = null;
			string[] iAP_PRODUCT_LIST = IAP_PRODUCT_LIST;
			foreach (string text2 in iAP_PRODUCT_LIST)
			{
				if (string.Equals(sKU, text2, StringComparison.CurrentCultureIgnoreCase))
				{
					text = text2;
					break;
				}
			}
			Debug.Log("NKM--HandleReceiptRecieved");
			if (text != null)
			{
				HandlePurchaseSuccess(text.ToLower());
				AStats.MobileAppTracking.RevenueTracking("iap_purchased", Convert.ToDouble(((float)getIapDollar(text.ToLower()) / 100f).ToString()), "USD");
				if (SessionMFacade.Initialized && SessionMFacade.Supported)
				{
					SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_IAP");
				}
			}
			receipt.Confirm();
		}
		else if (type == ItemType.Subscription)
		{
			string storeReceipt = string.Format("{{\"nonce\":-100, \"orders\":[{0}]}}", receipt.Data);
			GWallet.Subscribe(storeReceipt, AInAppPurchase.UserId);
			if (sKU.Contains("com.glu.ewarriors2.hc_60.sub"))
			{
				PlayerPrefs.SetString("AndroidLastRecordedDoubleCoinFlag", "true");
				GameManager.Instance.forceDoubleCoin = true;
				PlayerPrefs.SetString("AndroidLastRestoreTransactionRequestTime", DateTime.Now.ToString());
			}
			AwardExtraItem(sKU.ToLower());
			if (MATReporting)
			{
				if (SessionMFacade.Initialized && SessionMFacade.Supported)
				{
					SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_IAP");
				}
				AStats.MobileAppTracking.RevenueTracking("iap_purchased", Convert.ToDouble(((float)getIapDollar(sKU.ToLower()) / 100f).ToString()), "USD");
				Kontagent.RevenueTracking(getIapDollar(sKU.ToLower()));
			}
			receipt.Confirm();
		}
		else
		{
			string message = string.Format("Unexpected item type (sku={0}, type={1})", sKU, receipt.Type);
			Debug.LogError(message);
		}
		HideTransactionnMessage();
		_isPurchaseTransactionning = false;
	}

	private void HandlePurchaseFailed(object sender, ReceiptReceivedEventArgs e)
	{
		if (!(e.ResponseOrigin == Glu.Plugins.AInAppPurchase.ResponseOrigin.OwnedItemsQuery))
		{
			if (AJavaTools.Properties.GetBuildType() != "amazon" && !AJavaTools.Properties.IsBuildTStore())
			{
				HideTransactionnMessage();
				ShowFailedMessage();
			}
			_isPurchaseTransactionning = false;
		}
	}

	private void HandlePurchaseCancelled(object sender, ReceiptReceivedEventArgs e)
	{
		if (!(e.ResponseOrigin == Glu.Plugins.AInAppPurchase.ResponseOrigin.OwnedItemsQuery))
		{
			if (AJavaTools.Properties.GetBuildType() != "amazon" && !AJavaTools.Properties.IsBuildTStore())
			{
				HideTransactionnMessage();
				ShowFailedMessage();
			}
			_isPurchaseTransactionning = false;
		}
	}

	private void QueryInitialStoreItems()
	{
		IList<string> list = new List<string>();
		Debug.Log("**SUBSCRIPTION DEBUG** QueryInitialStoreItems");
		if (!AJavaTools.Properties.IsBuildTStore())
		{
			for (int i = 0; i < GWalletHelper.combined_recommendations.Length; i++)
			{
				if (GWalletHelper.combined_recommendations[i].isSubscription)
				{
					if (AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) || AJavaTools.Properties.GetBuildType() == "google")
					{
						list.Add(GWalletHelper.combined_recommendations[i].sub.m_storeSkuCode);
					}
				}
				else
				{
					list.Add(GWalletHelper.combined_recommendations[i].iap.m_storeSkuCode);
				}
			}
		}
		Debug.Log("**SUBSCRIPTION DEBUG** GWalletHelper.IsIAPRecommendationAvailable() = " + GWalletHelper.IsIAPRecommendationAvailable());
		if (!GWalletHelper.IsIAPRecommendationAvailable() || AJavaTools.Properties.IsBuildTStore())
		{
			list.Add("com.glu.ewarriors2.hc_10");
			list.Add("com.glu.ewarriors2.hc_20");
			list.Add("com.glu.ewarriors2.hc_30");
			list.Add("com.glu.ewarriors2.hc_40");
			list.Add("com.glu.ewarriors2.hc_50");
			list.Add("com.glu.ewarriors2.hc_60");
			list.Add("com.glu.ewarriors2.sc_10");
			list.Add("com.glu.ewarriors2.sc_20");
			list.Add("com.glu.ewarriors2.sc_30");
			list.Add("com.glu.ewarriors2.sc_40");
			list.Add("com.glu.ewarriors2.sc_50");
			list.Add("com.glu.ewarriors2.sc_60");
		}
		if (!AJavaTools.Properties.IsBuildTStore())
		{
			list.Add("com.glu.ewarriors2.hc_70");
			list.Add("com.glu.ewarriors2.hc_80");
			list.Add("com.glu.ewarriors2.hc_90");
			list.Add("com.glu.ewarriors2.hc_100");
			list.Add("com.glu.ewarriors2.hc_110");
			list.Add("com.glu.ewarriors2.hc_120");
			list.Add("com.glu.ewarriors2.hc_130");
			list.Add("com.glu.ewarriors2.hc_140");
		}
		Debug.Log("**SUBSCRIPTION DEBUG** AInAppPurchase.QueryStoreItems(requested_skus);");
		AInAppPurchase.QueryStoreItems(list);
	}

	private void HandleStoreItemsReceived(object sender, StoreItemsReceivedEventArgs e)
	{
		if (e.Status != ResponseStatus.Successful)
		{
			return;
		}
		if (_iapStorePriceData == null)
		{
			_iapStorePriceData = new Dictionary<string, string>();
		}
		IList<ItemDescription> items = e.Items;
		foreach (ItemDescription item in items)
		{
			string sKU = item.Sku;
			string title = item.Title;
			string description = item.Description;
			string price = item.Price;
			ItemType type = item.Type;
			Debug.Log("**SUBSCRIPTION DEBUG** Adding " + sKU + " price " + price);
			_iapStorePriceData.Add(sKU, price);
		}
	}

	public bool CheckPriceExist(string productID)
	{
		if (_iapStorePriceData != null && _iapStorePriceData.ContainsKey(productID))
		{
			return true;
		}
		return false;
	}
}
