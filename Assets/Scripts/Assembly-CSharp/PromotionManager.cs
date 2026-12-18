using System;
using System.Collections.Generic;
using UnityEngine;

public class PromotionManager : MonoBehaviour
{
	public const string RECOMMOND_WEAPON = "Recommended_weapon_discount";

	public const string BUFF_POITION = "Buff_potions_discount";

	public const string UPGRADE_SKILL_HC = "Upgrade_skill_discount_hc";

	public const string UPGRADE_SKILL_SC = "Upgrade_skill_discount_sc";

	public const string XP = "Multiple_exp";

	public const string BOSS_RUSH = "Multiple_boss_rush_reward";

	public const string UPGRADE_HC = "Upgrade_equipment_discount_hc";

	public const string UPGRADE_SC = "Upgrade_equipment_discount_sc";

	public const string COIN = "Multiple_coins";

	public const string MBOX = "Mbox_dicount_hc";

	public const string IAP_PROMOTION = "IAP_Promotion";

	public const string IAP_PROMOTION_UNLOCK = "unlock_";

	private PromotionData _xpPromotionData;

	private PromotionData _coinPromotionData;

	private PromotionData _iapPromotionData;

	private static PromotionManager _instance;

	private float _lastTime;

	private float _timeCounter = 1f;

	public PromotionDataList _dataList;

	private DateTime _promotionIAP_EndTime;

	private Dictionary<string, PromotionData> _map = new Dictionary<string, PromotionData>();

	private Dictionary<string, int> _iapFreeSpinsMap = new Dictionary<string, int>();

	private Dictionary<string, PromotionData> _iapPromotionMap = new Dictionary<string, PromotionData>();

	public PromotionData XPPromotion
	{
		get
		{
			return _xpPromotionData;
		}
	}

	public PromotionData CoinPromotion
	{
		get
		{
			return _coinPromotionData;
		}
	}

	public PromotionData IAPPromotion
	{
		get
		{
			return _iapPromotionData;
		}
	}

	public static PromotionManager Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_lastTime = Time.realtimeSinceStartup;
		foreach (PromotionData item in _dataList._list)
		{
			if (!item._isIAPPromotion)
			{
				item.init();
				item.getCountDownSeconds();
				_map.Add(item._id, item);
			}
			else
			{
				_iapPromotionMap.Add(item._id, item);
				if (item._id == "IAP_Promotion")
				{
					item.init();
					item.getCountDownSeconds();
					_iapPromotionData = item;
				}
			}
			if (item._id == "Multiple_exp")
			{
				_xpPromotionData = item;
			}
			else if (item._id == "Multiple_coins")
			{
				_coinPromotionData = item;
			}
		}
		foreach (IAPFreeSpinsData iapFreeSpins in _dataList._iapFreeSpinsList)
		{
			_iapFreeSpinsMap.Add(iapFreeSpins._id, iapFreeSpins._freeSpins);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		float num = Time.realtimeSinceStartup - _lastTime;
		_lastTime = Time.realtimeSinceStartup;
		_timeCounter -= num;
		if (!(_timeCounter <= 0f))
		{
			return;
		}
		int num2 = 0;
		while (_timeCounter <= 0f)
		{
			_timeCounter += 1f;
			num2++;
		}
		foreach (PromotionData item in _dataList._list)
		{
			if (item._isIAPPromotion && item._id != "IAP_Promotion")
			{
				continue;
			}
			if (CheatManager._forcePromotionState == -1)
			{
				item.Timer = -1;
				item.subTimer(1);
				continue;
			}
			if (CheatManager._forcePromotionState == 1)
			{
				item.Timer = 10;
				item.subTimer(1);
				continue;
			}
			if (item.shouldSub())
			{
				item.subTimer(num2);
			}
			if (item._id == "IAP_Promotion" && MainMenuController.Instance != null && item.isInTime() && !MainMenuController.Instance.IsPromotionIAPAcitve)
			{
				TryOpenIAPPromotion();
			}
		}
	}

	public PromotionData getPromotionData(string id)
	{
		return _map[id];
	}

	public PromotionData GetPromotionIAPData(string id)
	{
		if (_iapPromotionMap.ContainsKey(id))
		{
			return _iapPromotionMap[id];
		}
		return null;
	}

	public int GetPromotionIAPFreeSpins(string product_id)
	{
		return _iapFreeSpinsMap[product_id];
	}

	public bool ActivePromotionIAPData(string id)
	{
		if (GameManager.Instance.PlayerProfile.IapPromotionEndTime.Length > 0)
		{
			PluginManager.Instance.trackPromotionIAPConflicted(id, GetPromtionIAPRemainingTime());
			return false;
		}
		if (Instance.IAPPromotion.isInTime())
		{
			PluginManager.Instance.trackPromotionIAPConflicted(id, Instance.IAPPromotion.RemainingSec);
			return false;
		}
		PromotionData promotionIAPData = GetPromotionIAPData(id);
		promotionIAPData.init();
		promotionIAPData.getCountDownSeconds();
		GameManager.Instance.PlayerProfile.IapPromotionEndTime = TimeUtils.ConvertTimeDataToSplitString(promotionIAPData.EndTime);
		GameManager.Instance.Save();
		PluginManager.Instance.trackPromotionIAPTrigger(id);
		return TryOpenIAPPromotion();
	}

	public int GetPromtionIAPRemainingTime()
	{
		if (GameManager.Instance.PlayerProfile.IapPromotionEndTime.Length > 0)
		{
			_promotionIAP_EndTime = TimeUtils.ConvertFromStringWithSplit(GameManager.Instance.PlayerProfile.IapPromotionEndTime, ",");
			return (int)_promotionIAP_EndTime.Subtract(DateTime.UtcNow).TotalSeconds;
		}
		return 0;
	}

	public void CloseIAPPromotion()
	{
		MainMenuController.Instance.PromotionIAPTimer.stop();
		MainMenuController.Instance.PromotionIAPTimer.curTime = 0;
	}

	public bool TryOpenIAPPromotion()
	{
		int promtionIAPRemainingTime = Instance.GetPromtionIAPRemainingTime();
		if (promtionIAPRemainingTime > 0)
		{
			if (GameManager.Instance.CurrentState == GameManager.State.HOME)
			{
				MainMenuController.Instance.PromotionIAPTimer.startTimer(Mathf.Abs(promtionIAPRemainingTime));
				PromotionIAPController.Instance._message.Text = LanguageTextManager.GetString("IDS_PROMOTION_IAP_SPECIAL_EVENT_ANDROID");
			}
		}
		else
		{
			PromotionData iAPPromotion = Instance.IAPPromotion;
			if (!iAPPromotion.isInTime())
			{
				OnCloseIAPPromotion();
				return false;
			}
			promtionIAPRemainingTime = iAPPromotion.getLeftTime();
			if (GameManager.Instance.CurrentState == GameManager.State.HOME)
			{
				MainMenuController.Instance.PromotionIAPTimer.startTimer(promtionIAPRemainingTime);
				PromotionIAPController.Instance._message.Text = LanguageTextManager.GetString("IDS_PROMOTION_IAP_ANDROID");
			}
		}
		return true;
	}

	public void OnCloseIAPPromotion()
	{
		GameManager.Instance.PlayerProfile.IapPromotionEndTime = string.Empty;
		GameManager.Instance.Save();
	}

	[ContextMenu("TestActiveIAPPromotion")]
	public void TestActiveIAPPromotion()
	{
		ActivePromotionIAPData("unlock_tower_02_level_04_normal");
	}

	[ContextMenu("TestClearIAPPromotion")]
	public void TestClearIAPPromotion()
	{
		CloseIAPPromotion();
	}
}
