using System;
using System.Collections;
using System.Collections.Generic;
using Glu.Plugins.AAds;
using Glu.Plugins.AInAppPurchase;
using UnityEngine;

public class StoreUIController : MonoBehaviour
{
	public GameObject _storeItemPrefab;

	private StoreDataList _storeData;

	public UIButton _buttonBack;

	private List<StoreData> _storeDataList;

	public UIPageScrollList _scrollList;

	public StoreCategoryDataList _storeCategoryDataList;

	public UIButton _buttonMoreGame;

	public PackedSprite _moreGameBadgeBg;

	public SpriteText _moreGameBadgeText;

	private Dictionary<string, int> _storeCategoryIdOrder;

	private Dictionary<string, int> _storeCategoryIndex;

	private int _storeIAPHcIndex = -1;

	private int _storeIAPScIndex = -1;

	private int _gangnamItemIndex = -1;

	public UIButton _btnFreeGems;

	public bool isShowingCurreny;


	public bool maskNetworkReachable;

	private static StoreUIController _instance;

	private bool _needRest;

	public StoreCategoryController _storeCategoryController;

	public int iapStartposition = 75;

	public UIButton _mboxButton;

	public SpriteText _mboxButtonText;

	public ParticleSystem _mboxEffect;

	public HandControl handCtrl;

	public List<StoreData> StoreDataList
	{
		get
		{
			return _storeDataList;
		}
	}

	public static StoreUIController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(StoreUIController)) as StoreUIController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private IEnumerator Start()
	{
		float listHeight = _scrollList.viewableArea.y;
		_scrollList.viewableArea.y = (float)Screen.height * listHeight / 640f;
		_scrollList.viewableArea.x = Screen.width;
		_scrollList.SetupCameraAndSizes();
		yield return StartCoroutine(InitStoreDataList());
		InitCategoryOrder();
		SortStoreDataList();
		SetupFilter();
		SetupList();
		SetupMoreGamesButton();
		_buttonBack.scriptWithMethodToInvoke = this;
		_buttonBack.methodToInvoke = "BackButtonTapped";
		_mboxButton.scriptWithMethodToInvoke = this;
		_mboxButton.methodToInvoke = "showMBox";
		_mboxButtonText.Text = LanguageTextManager.GetString("IDS_MBOX_NAME");
		if (null != _btnFreeGems)
		{
			_btnFreeGems.scriptWithMethodToInvoke = this;
			_btnFreeGems.methodToInvoke = "FreeGemsTapped";
			_btnFreeGems.Text = LanguageTextManager.GetString("IDS_FREE_GEMS_ANDROID");
		}
		if (!TutorialManager.Instance.IsTutorialUIFInish)
		{
			hideMboxButton(true);
		}
	}

	public void hideMboxButton(bool isHide)
	{
		_mboxButton.Hide(isHide);
		if (isHide)
		{
			_mboxEffect.Stop();
		}
		else
		{
			Glu.EngineCompat.EW2U4Shuriken.Play(_mboxEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		}
		_mboxButtonText.Hide(isHide);
	}

	public void SetupMoreGamesButton()
	{
		_buttonMoreGame.scriptWithMethodToInvoke = this;
		_buttonMoreGame.methodToInvoke = "OnMoreGamesButtonTapped";
		_buttonMoreGame.Text = LanguageTextManager.GetString("IDS_MORE_GAME");
		int badgeNumber = PluginManager.Instance.GetBadgeNumber();
		if (badgeNumber > 0)
		{
			_moreGameBadgeBg.Hide(false);
			_moreGameBadgeText.Hide(false);
			_moreGameBadgeText.Text = badgeNumber.ToString();
		}
		else
		{
			_moreGameBadgeBg.Hide(true);
			_moreGameBadgeText.Hide(true);
		}
	}

	public void OnMoreGamesButtonTapped()
	{
		GameManager.Instance.AttemptNetworkAction(global::Glu.EngineCompat.EW2U4Delegate.Of(PluginManager.Instance, __ew2t => new Action(__ew2t.ShowPlayHaven_MoreGame), "ShowPlayHaven_MoreGame"));
	}

	public void ReSetupStore()
	{
		StartCoroutine(ResetStore());
	}

	private IEnumerator ResetStore()
	{
		yield return StartCoroutine(InitStoreDataList());
		SortStoreDataList();
		SetupList();
	}

	private void OnApplicationPause(bool pause)
	{
	}

	public void ClosePopup()
	{
		PopupManager.Instance.Close();
	}

	private void SetupFilter()
	{
		_storeCategoryController.CreateFilters(_storeCategoryDataList._categories);
		_storeCategoryController._eventFilterSelected = CategorySelected;
	}

	private string GetCategoryName(string id)
	{
		return _storeCategoryDataList.GetCategoryName(id);
	}

	public void BeginTutorial()
	{
		_btnFreeGems.controlIsEnabled = false;
		_scrollList.touchScroll = false;
	}

	public void FinishTutorial()
	{
		_btnFreeGems.controlIsEnabled = true;
		_scrollList.touchScroll = true;
	}

	public void FillData(IUIListObject listObj, int index)
	{
		listObj.gameObject.GetComponent<StoreCardBoxController>().FillData(_storeDataList[index]);
	}

	public void FreeData(IUIListObject listObj, int index)
	{
	}

	public void SetupList()
	{
		_scrollList.ClearList(true);
		if (TutorialManager.Instance.IsTutorialUI)
		{
			_scrollList.touchScroll = false;
		}
		else
		{
			_scrollList.touchScroll = true;
		}
		if (!(null != GameManager.Instance))
		{
			return;
		}
		_scrollList.Init(_storeDataList.Count, _storeItemPrefab);
		_scrollList.EventFillData = FillData;
		_scrollList.EventFreeData = FreeData;
		_storeCategoryIndex = new Dictionary<string, int>();
		int num = 0;
		string text = string.Empty;
		foreach (StoreData storeData in _storeDataList)
		{
			EQUIPMENT_SKILL_TYPE eST = EQUIPMENT_SKILL_TYPE.NORMAL;
			if (GameManager.Instance.IsSpecialEquipment(storeData.Items[0].ItemID, ref eST) && eST == EQUIPMENT_SKILL_TYPE.GANGNUM_STYLE_DANCE && _gangnamItemIndex == -1)
			{
				_gangnamItemIndex = num;
			}
			if (storeData._isIap)
			{
				if (!IAPManager.Instance.IsProductValid(storeData.IapCost.IapId))
				{
				}
				if (storeData.IapCost._hcCount > 0)
				{
					if (_storeIAPHcIndex == -1)
					{
						_storeIAPHcIndex = num;
					}
				}
				else if (storeData.IapCost._scCount > 0 && _storeIAPScIndex == -1)
				{
					_storeIAPScIndex = num;
				}
			}
			if (text != storeData.Category)
			{
				text = storeData.Category;
				_storeCategoryIndex[text] = num;
			}
			num++;
		}
	}

	private IEnumerator InitStoreDataList()
	{
		int playerLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		DateTime dtNow = TimeUtils.GetPSTDateTime();
		while (!StoreDataManager.Instance.IsReady)
		{
			yield return null;
		}
		_storeData = StoreDataManager.Instance.GetStoreDataListByLang();
		_storeDataList = new List<StoreData>();
		StoreData[] dataTable = _storeData._dataTable;
		foreach (StoreData data in dataTable)
		{
			bool visibleTimeLimit = false;
			bool inTimeLimit = false;
			if (data._visibleStartTime != "0")
			{
				visibleTimeLimit = true;
				DateTime visibleStartTime = TimeUtils.ConvertFromStringWithSplit(data._visibleStartTime, ",");
				DateTime visibleEndTime = TimeUtils.ConvertFromStringWithSplit(data._visibleEndTime, ",");
				if (dtNow.CompareTo(visibleStartTime) >= 0 && dtNow.CompareTo(visibleEndTime) <= 0)
				{
					inTimeLimit = true;
				}
			}
			bool hideByPower = IsStoreItemShouldHidenByPower(data);
			bool isRecommendIapAndVisible = false;
			if (!GameManager.Instance.PlayerProfile.IsIapRecommendBought && data._isIap && data._isJustOneTimeRecommendIap && data.IapCost.IapId.Equals(GameManager.Instance.PlayerProfile.IapRecommendId))
			{
				DateTime localNow = DateTime.Now;
				string recommendStartTimeStr = GameManager.Instance.PlayerProfile.IapRecommendStartTime;
				DateTime recommendStartTime = TimeUtils.ConvertFromStringWithSplit(recommendStartTimeStr, ",");
				TimeSpan durationSpan = TimeUtils.GetTimeSpanFromString(data._justOneTimeRecommendIapDuration);
				DateTime endTime = TimeUtils.ConvertFromStringWithSplit(recommendStartTimeStr, ",").Add(durationSpan);
				if (localNow.CompareTo(recommendStartTime) >= 0 && localNow.CompareTo(endTime) <= 0)
				{
					isRecommendIapAndVisible = true;
				}
			}
			if ((!data.VisibleOnStore && !isRecommendIapAndVisible) || data._visibleLevel > playerLevel || (!inTimeLimit && visibleTimeLimit) || hideByPower)
			{
				continue;
			}
			Debug.Log("Setting Cards");
			if (data._id.Contains("iap_hc_1_sub"))
			{
				for (int j = 0; j < GWalletHelper.combined_recommendations.Length; j++)
				{
					if (GWalletHelper.combined_recommendations[j].isSubscription && AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) && GWalletHelper.combined_recommendations[j].sub.m_planName.Contains("1.99"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (j + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[j].sub.m_storeSkuCode;
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_1_sub");
						break;
					}
				}
			}
			else if (data._id.Contains("iap_hc_2_sub"))
			{
				for (int k = 0; k < GWalletHelper.combined_recommendations.Length; k++)
				{
					if (GWalletHelper.combined_recommendations[k].isSubscription && AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) && GWalletHelper.combined_recommendations[k].sub.m_planName.Contains("4.99"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (k + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[k].sub.m_storeSkuCode;
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_2_sub");
						break;
					}
				}
			}
			else if (data._id.Contains("iap_hc_3_sub"))
			{
				for (int l = 0; l < GWalletHelper.combined_recommendations.Length; l++)
				{
					if (GWalletHelper.combined_recommendations[l].isSubscription && AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) && GWalletHelper.combined_recommendations[l].sub.m_planName.Contains("9.99"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (l + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[l].sub.m_storeSkuCode;
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_3_sub");
						break;
					}
				}
			}
			else if (data._id.Contains("iap_hc_4_sub"))
			{
				for (int m = 0; m < GWalletHelper.combined_recommendations.Length; m++)
				{
					if (GWalletHelper.combined_recommendations[m].isSubscription && AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) && GWalletHelper.combined_recommendations[m].sub.m_planName.Contains("19.99"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (m + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[m].sub.m_storeSkuCode;
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_4_sub");
						break;
					}
				}
			}
			else if (data._id.Contains("iap_hc_5_sub"))
			{
				for (int n = 0; n < GWalletHelper.combined_recommendations.Length; n++)
				{
					if (GWalletHelper.combined_recommendations[n].isSubscription && AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) && GWalletHelper.combined_recommendations[n].sub.m_planName.Contains("49.99"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (n + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[n].sub.m_storeSkuCode;
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_5_sub");
						break;
					}
				}
			}
			else if (data._id.Contains("iap_hc_6_sub"))
			{
				for (int num = 0; num < GWalletHelper.combined_recommendations.Length; num++)
				{
					if (GWalletHelper.combined_recommendations[num].isSubscription && AInAppPurchase.IsSupported(Glu.Plugins.AInAppPurchase.StoreCapability.Subscriptions) && GWalletHelper.combined_recommendations[num].sub.m_planName.Contains("99.99"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num].sub.m_storeSkuCode;
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_6_sub");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_hc_1"))
			{
				for (int num2 = 0; num2 < GWalletHelper.combined_recommendations.Length; num2++)
				{
					if (!GWalletHelper.combined_recommendations[num2].isSubscription && GWalletHelper.combined_recommendations[num2].iap.m_itemName.Contains("iap_hc_1"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num2 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num2].iap.m_storeSkuCode;
						data.IapCost._hcCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num2].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num2].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num2].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_1");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_hc_2"))
			{
				for (int num3 = 0; num3 < GWalletHelper.combined_recommendations.Length; num3++)
				{
					if (!GWalletHelper.combined_recommendations[num3].isSubscription && GWalletHelper.combined_recommendations[num3].iap.m_itemName.Contains("iap_hc_2"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num3 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num3].iap.m_storeSkuCode;
						data.IapCost._hcCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num3].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num3].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num3].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_2");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_hc_3"))
			{
				for (int num4 = 0; num4 < GWalletHelper.combined_recommendations.Length; num4++)
				{
					if (!GWalletHelper.combined_recommendations[num4].isSubscription && GWalletHelper.combined_recommendations[num4].iap.m_itemName.Contains("iap_hc_3"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num4 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num4].iap.m_storeSkuCode;
						data.IapCost._hcCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num4].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num4].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num4].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_3");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_hc_4"))
			{
				for (int num5 = 0; num5 < GWalletHelper.combined_recommendations.Length; num5++)
				{
					if (!GWalletHelper.combined_recommendations[num5].isSubscription && GWalletHelper.combined_recommendations[num5].iap.m_itemName.Contains("iap_hc_4"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num5 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num5].iap.m_storeSkuCode;
						data.IapCost._hcCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num5].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num5].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num5].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_4");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_hc_5"))
			{
				for (int num6 = 0; num6 < GWalletHelper.combined_recommendations.Length; num6++)
				{
					if (!GWalletHelper.combined_recommendations[num6].isSubscription && GWalletHelper.combined_recommendations[num6].iap.m_itemName.Contains("iap_hc_5"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num6 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num6].iap.m_storeSkuCode;
						data.IapCost._hcCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num6].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num6].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num6].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_5");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_hc_6"))
			{
				for (int num7 = 0; num7 < GWalletHelper.combined_recommendations.Length; num7++)
				{
					if (!GWalletHelper.combined_recommendations[num7].isSubscription && GWalletHelper.combined_recommendations[num7].iap.m_itemName.Contains("iap_hc_6"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num7 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num7].iap.m_storeSkuCode;
						data.IapCost._hcCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num7].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num7].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num7].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_hc_6");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_sc_1"))
			{
				for (int num8 = 0; num8 < GWalletHelper.combined_recommendations.Length; num8++)
				{
					if (!GWalletHelper.combined_recommendations[num8].isSubscription && GWalletHelper.combined_recommendations[num8].iap.m_itemName.Contains("iap_sc_1"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num8 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num8].iap.m_storeSkuCode;
						data.IapCost._scCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num8].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num8].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num8].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_sc_2");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_sc_2"))
			{
				for (int num9 = 0; num9 < GWalletHelper.combined_recommendations.Length; num9++)
				{
					if (!GWalletHelper.combined_recommendations[num9].isSubscription && GWalletHelper.combined_recommendations[num9].iap.m_itemName.Contains("iap_sc_2"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num9 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num9].iap.m_storeSkuCode;
						data.IapCost._scCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num9].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num9].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num9].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_sc_1");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_sc_3"))
			{
				for (int num10 = 0; num10 < GWalletHelper.combined_recommendations.Length; num10++)
				{
					if (!GWalletHelper.combined_recommendations[num10].isSubscription && GWalletHelper.combined_recommendations[num10].iap.m_itemName.Contains("iap_sc_3"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num10 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num10].iap.m_storeSkuCode;
						data.IapCost._scCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num10].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num10].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num10].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_sc_3");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_sc_4"))
			{
				for (int num11 = 0; num11 < GWalletHelper.combined_recommendations.Length; num11++)
				{
					if (!GWalletHelper.combined_recommendations[num11].isSubscription && GWalletHelper.combined_recommendations[num11].iap.m_itemName.Contains("iap_sc_4"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num11 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num11].iap.m_storeSkuCode;
						data.IapCost._scCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num11].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num11].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num11].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_sc_4");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_sc_5"))
			{
				for (int num12 = 0; num12 < GWalletHelper.combined_recommendations.Length; num12++)
				{
					if (!GWalletHelper.combined_recommendations[num12].isSubscription && GWalletHelper.combined_recommendations[num12].iap.m_itemName.Contains("iap_sc_5"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num12 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num12].iap.m_storeSkuCode;
						data.IapCost._scCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num12].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num12].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num12].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_sc_5");
						break;
					}
				}
			}
			else if (GWalletHelper.IsIAPRecommendationAvailable() && data._id.Contains("iap_sc_6"))
			{
				for (int num13 = 0; num13 < GWalletHelper.combined_recommendations.Length; num13++)
				{
					if (!GWalletHelper.combined_recommendations[num13].isSubscription && GWalletHelper.combined_recommendations[num13].iap.m_itemName.Contains("iap_sc_6"))
					{
						if (GWalletHelper.IsIAPRecommendationAvailable())
						{
							data._order = iapStartposition + (num13 + 1);
						}
						data.IapCost._iapId = GWalletHelper.combined_recommendations[num13].iap.m_storeSkuCode;
						data.IapCost._scCount = Convert.ToInt32(GWalletHelper.combined_recommendations[num13].iap.m_displayUrl);
						data.IapCost.Symbol = GWalletHelper.combined_recommendations[num13].iap.m_currencyType;
						data.IapCost._iapIdAndroid = GetCurrencyType() + Convert.ToString(Convert.ToDouble(GWalletHelper.combined_recommendations[num13].iap.m_currencyValue) / 100.0);
						_storeDataList.Add(data);
						Debug.Log("Adding iap_sc_6");
						break;
					}
				}
			}
			else
			{
				_storeDataList.Add(data);
			}
		}
	}

	private bool IsStoreItemShouldHidenByPower(StoreData data)
	{
		if (!GameManager.Instance.PlayerProfile.IsHideStoreItemByPower || data._notHidenByItemPower)
		{
			return false;
		}
		EW_STORE_ITEM_TYPE storeItemType = GetStoreItemType(data);
		if (storeItemType != EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR && storeItemType != EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON)
		{
			return false;
		}
		ItemData itemData = GameManager.Instance.ItemDatabase[data.Items[0].ItemID];
		ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(itemData._class);
		ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
		int score = itemInventory.GetScore();
		int inventoryItemMaxValue = CraftManager.GetInventoryItemMaxValue(itemInventory);
		int storeItemScore = GetStoreItemScore(GetAttList(itemData), itemData);
		int storeItemMaxValue = CraftManager.GetStoreItemMaxValue(itemData);
		if (storeItemScore < score && storeItemMaxValue < inventoryItemMaxValue)
		{
			return true;
		}
		return false;
	}

	private int GetStoreItemScore(EquipAttList attList, ItemData data)
	{
		float num = 0f;
		if (ItemData.GetItemType(data) == ItemData.ItemType.Armor)
		{
			EquipAttributes[] equipAttributes = attList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				num += equipAttributes2.HitValues * CraftManager.GetArmorAttValue(equipAttributes2.HitParames, data._level);
			}
		}
		else if (ItemData.GetItemType(data) == ItemData.ItemType.Weapon)
		{
			EquipAttributes[] equipAttributes3 = attList._equipAttributes;
			foreach (EquipAttributes equipAttributes4 in equipAttributes3)
			{
				num += equipAttributes4.HitValues * CraftManager.GetWeaponAttValue(equipAttributes4.HitParames, data._level);
			}
		}
		return (int)num;
	}

	private EquipAttList GetAttList(ItemData data)
	{
		EquipAttList equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
		equipAttList.name = "CreateAttForPurchaseStoreItem";
		switch (ItemData.GetItemType(data))
		{
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)data;
			int basicAttMin = weaponData._basicAttMin;
			equipAttList.AddParam(EW_HIT_PARAMS.PHYSICAL_DAMAGE, basicAttMin, true);
			if (weaponData._attrId1 != null && weaponData._attrId1 != "0")
			{
				EW_HIT_PARAMS type4 = CraftManager.ParseAttribute(weaponData._attrId1);
				equipAttList.AddParam(type4, weaponData._attrMin1, true);
			}
			if (weaponData._attrId2 != null && weaponData._attrId2 != "0")
			{
				EW_HIT_PARAMS type5 = CraftManager.ParseAttribute(weaponData._attrId2);
				equipAttList.AddParam(type5, weaponData._attrMin2, true);
			}
			if (weaponData._attrId3 != null && weaponData._attrId3 != "0")
			{
				EW_HIT_PARAMS type6 = CraftManager.ParseAttribute(weaponData._attrId3);
				equipAttList.AddParam(type6, weaponData._attrMin3, true);
			}
			break;
		}
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)data;
			int basicDefMin = armorData._basicDefMin;
			equipAttList.AddParam(EW_HIT_PARAMS.PHYSICAL_RESIST, basicDefMin, true);
			if (armorData._attrId1 != null && armorData._attrId1 != "0")
			{
				EW_HIT_PARAMS type = CraftManager.ParseAttribute(armorData._attrId1);
				equipAttList.AddParam(type, armorData._attrMin1, true);
			}
			if (armorData._attrId2 != null && armorData._attrId2 != "0")
			{
				EW_HIT_PARAMS type2 = CraftManager.ParseAttribute(armorData._attrId2);
				equipAttList.AddParam(type2, armorData._attrMin2, true);
			}
			if (armorData._attrId3 != null && armorData._attrId3 != "0")
			{
				EW_HIT_PARAMS type3 = CraftManager.ParseAttribute(armorData._attrId3);
				equipAttList.AddParam(type3, armorData._attrMin3, true);
			}
			break;
		}
		}
		return equipAttList;
	}

	private EW_STORE_ITEM_TYPE GetStoreItemType(StoreData data)
	{
		EW_STORE_ITEM_TYPE result = EW_STORE_ITEM_TYPE.STORE_ITEM_NONE;
		if (data._isIap)
		{
			result = EW_STORE_ITEM_TYPE.STORE_ITEM_BANK;
		}
		else if (data.Items.Length > 1)
		{
			result = EW_STORE_ITEM_TYPE.STORE_ITEM_PACK;
		}
		else
		{
			ItemData item = GameManager.Instance.ItemDatabase[data.Items[0].ItemID];
			switch (ItemData.GetItemType(item))
			{
			case ItemData.ItemType.Weapon:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON;
				break;
			case ItemData.ItemType.Armor:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR;
				break;
			case ItemData.ItemType.Element:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT;
				break;
			case ItemData.ItemType.Drug:
				result = EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG;
				break;
			}
		}
		return result;
	}

	private void InitCategoryOrder()
	{
		_storeCategoryIdOrder = new Dictionary<string, int>();
		int num = 0;
		StoreCategoryData[] categories = _storeCategoryDataList._categories;
		foreach (StoreCategoryData storeCategoryData in categories)
		{
			_storeCategoryIdOrder[storeCategoryData._categoryId] = num;
			num++;
		}
	}

	private void SortStoreDataList()
	{
		Glu.EngineCompat.EW2U4Sort.Sort(_storeDataList, StoreDataCompare); // PORT (CD-038): the shipped corlib's List.Sort order for equal elements
	}

	private int StoreDataCompare(StoreData item1, StoreData item2)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 10000;
		num = (100 - _storeCategoryIdOrder[item1.Category]) * num3 + (100 - item1.Order);
		num2 = (100 - _storeCategoryIdOrder[item2.Category]) * num3 + (100 - item2.Order);
		if (num > num2)
		{
			return -1;
		}
		if (num == num2)
		{
			return 0;
		}
		return 1;
	}

	private void Update()
	{
	}

	public void CategorySelected(string category)
	{
		if (_storeCategoryIndex.ContainsKey(category))
		{
			_scrollList.ScrollToItemIndex(_storeCategoryIndex[category], 1f);
		}
	}

	public void GoToHc()
	{
		isShowingCurreny = true;
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		AAds.Custom.Hide("goVip");
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
		}
		if (_storeIAPHcIndex != -1)
		{
			_scrollList.ScrollToItemIndex(_storeIAPHcIndex, 1f);
		}
	}

	public void GoToSc()
	{
		isShowingCurreny = true;
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		AAds.Custom.Hide("goVip");
		GWalletHelper.ShowNotification("BANK");
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
		}
		if (_storeIAPScIndex != -1)
		{
			_scrollList.ScrollToItemIndex(_storeIAPScIndex, 1f);
		}
	}

	public void RefreshIAPPrice()
	{
		for (int i = 0; i < _scrollList.Count; i++)
		{
			_scrollList.GetItem(i).gameObject.GetComponent<StoreCardBoxController>().RefreshIAPPrice();
		}
	}

	private void showMBox()
	{
		if (!PluginManager.Instance.IsTapJoyOpen())
		{
			PluginManager.Instance.ShowAd(false);
			if (TutorialManager.Instance.IsTutorialUI)
			{
				HomeUIController.Instance.FinishTutorial();
			}
			HomeUIController.Instance.GoToMBox();
			MBoxUIController.Instance.From = 1;
			SoundManager.Instance.PlaySoundEffect("ui_inventory_open");
			HomeStatesBarController.Instance.Show(true);
			GameManager.Instance.Save();
		}
	}

	public void BackButtonTapped()
	{
		if (PluginManager.Instance.IsTapJoyOpen())
		{
			return;
		}
		HomeUIController.Instance.isShowingStore = false;
		AAds.Custom.HideAll();
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		PluginManager.Instance.ShowAd(false);
		if (TutorialManager.Instance.IsTutorialUI)
		{
			HomeUIController.Instance.FinishTutorial();
		}
		GameManager.Instance.Save();
		if (InventoryController.Instance.DirectBackToLevelSelect)
		{
			InventoryController.Instance.DirectBackToLevelSelect = false;
			if (GameManager.Instance.FromMultiPlayer)
			{
				GameManager.Instance.FromMultiPlayer = false;
				HomeUIController.Instance.GoToHome();
			}
			else
			{
				HomeUIController.Instance.GoToLevelSelect();
			}
		}
		else if (GameManager.Instance.BackToLevelSelect)
		{
			GameManager.Instance.BackToLevelSelect = false;
			if (GameManager.Instance.FromMultiPlayer)
			{
				GameManager.Instance.FromMultiPlayer = false;
				HomeUIController.Instance.GoToHome();
			}
			else
			{
				HomeUIController.Instance.GoToLevelSelect();
			}
		}
		else
		{
			HomeUIController.Instance.GoToHome();
		}
	}

	public void GoToNextFloor()
	{
		string selectedStageId = GameManager.Instance.SelectedStageId;
		string nextLevel = GameManager.Instance.LevelManager.GetNextLevel(selectedStageId);
		GameManager.Instance.SelectedStageId = nextLevel;
		GameManager.Instance.GotoState(GameManager.State.COMBAT);
		GameManager.Instance.Save();
	}

	public void RefreshOwnCount()
	{
		for (int i = 0; i < _scrollList.Count; i++)
		{
			_scrollList.GetItem(i).gameObject.GetComponent<StoreCardBoxController>().RefreshOwnCount();
		}
	}

	public IEnumerator UpdateList()
	{
		Debug.Log("In UpdateList");
		float listHeight = _scrollList.viewableArea.y;
		_scrollList.viewableArea.y = (float)Screen.height * listHeight / 640f;
		_scrollList.viewableArea.x = Screen.width;
		_scrollList.SetupCameraAndSizes();
		yield return StartCoroutine(InitStoreDataList());
		InitCategoryOrder();
		SortStoreDataList();
		SetupFilter();
		SetupList();
	}

	public void RefreshBasicValue()
	{
		for (int i = 0; i < _scrollList.Count; i++)
		{
			_scrollList.GetItem(i).gameObject.GetComponent<StoreCardBoxController>().RefreshBasicValue();
		}
	}

	public void GoToInventory()
	{
		HomeUIController.Instance.GoToInventory();
	}

	public void RemoveItem(StoreCardBoxController controller)
	{
		UIListItemContainer component = controller.gameObject.GetComponent<UIListItemContainer>();
		_scrollList.RemoveItem(component, true, true);
	}

	public StoreData GetStoreData(string id)
	{
		StoreData[] dataTable = _storeData._dataTable;
		foreach (StoreData storeData in dataTable)
		{
			if (storeData.Id == id)
			{
				return storeData;
			}
		}
		return null;
	}

	public void FreeGemsTapped()
	{
		PopupManager.Instance.Close();
		if (!GameManager.Instance.checkIsHCWillFull(1000))
		{
			TapJoyTapped();
		}
	}

	public void TapJoyTapped()
	{
		PopupManager.Instance.Close();
		GameManager.Instance.AttemptNetworkAction(Advertising.LaunchGetFreeCredits);
	}

	public void AdColonyTapped()
	{
		PopupManager.Instance.Close();
		PluginManager.Instance.ShowAdColony();
	}

	public void HideFilter()
	{
		_storeCategoryController.HideFilter();
	}

	public void GoToGangnamItem()
	{
		if (_gangnamItemIndex != -1)
		{
			_scrollList.ScrollToItemIndex(_gangnamItemIndex, 1f);
		}
	}

	private string GetCurrencyType()
	{
		if ("default" == AJavaTools.Properties.GetBuildLocale() || AJavaTools.Properties.GetBuildLocale() == null)
		{
			return "$ ";
		}
		if ("ko" == AJavaTools.Properties.GetBuildLocale())
		{
			return "W ";
		}
		if ("ja" == AJavaTools.Properties.GetBuildLocale())
		{
			string text = LanguageTextManager.GetString("IDS_ANDROID_23");
			return text.Substring(3, 1);
		}
		return string.Empty;
	}

	public void SetBtnLinks()
	{
		ButtonLink component = _buttonBack.GetComponent<ButtonLink>();
		component._upToItem = true;
	}
}
