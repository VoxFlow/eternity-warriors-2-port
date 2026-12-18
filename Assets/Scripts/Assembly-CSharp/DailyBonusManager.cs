using System;
using UnityEngine;

public class DailyBonusManager : MonoBehaviour
{
	private static DailyBonusManager _instance;

	public DailyBonusDataList _dataBase;

	private DateTime _lastDailyBonusTime;

	private int _dailyBonusCombo = -1;

	public static DailyBonusManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(DailyBonusManager)) as DailyBonusManager;
			}
			return _instance;
		}
	}

	public DailyBonusDataList DataList
	{
		get
		{
			return _dataBase;
		}
	}

	public int DailyBonusCombo
	{
		get
		{
			return _dailyBonusCombo;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	public void CheckDailyBonus()
	{
		DateTime now = DateTime.Now;
		CheckDailyBonus(now);
	}

	private bool CheckDailyBonus(DateTime now)
	{
		if (GameManager.Instance == null)
		{
			return false;
		}
		_lastDailyBonusTime = GameManager.Instance.PlayerProfile.LastDailyBonusTime;
		_dailyBonusCombo = GameManager.Instance.PlayerProfile.DailyBonusCombo;
		DateTime refreashTime = BossRushManager.Instance.getRefreashTime();
		if (_dailyBonusCombo == -1)
		{
			_lastDailyBonusTime = refreashTime;
			GameManager.Instance.PlayerProfile.LastDailyBonusTime = refreashTime;
			GameManager.Instance.PlayerProfile.DailyBonusCombo = 1;
			_dailyBonusCombo = 1;
			if (DailyBonusUIControler.Instance != null)
			{
				DailyBonusData data = Instance._dataBase.Items[_dailyBonusCombo - 1];
				ApplyReward(data);
				GameManager.Instance.Save();
				DailyBonusUIControler.Instance.ShowDailyBonus(_dailyBonusCombo);
			}
			return true;
		}
		TimeSpan timeSpan = now - _lastDailyBonusTime;
		if (timeSpan >= TimeSpan.FromDays(2.0))
		{
			GameManager.Instance.PlayerProfile.DailyBonusCombo = 0;
			_dailyBonusCombo = 0;
		}
		if (timeSpan >= TimeSpan.FromDays(1.0))
		{
			_dailyBonusCombo++;
			GameManager.Instance.PlayerProfile.DailyBonusCombo = _dailyBonusCombo;
			_lastDailyBonusTime = refreashTime;
			GameManager.Instance.PlayerProfile.LastDailyBonusTime = refreashTime;
			if (DailyBonusUIControler.Instance != null && Instance._dataBase.Items.Length > 0)
			{
				DailyBonusData dailyBonusData = null;
				dailyBonusData = ((_dailyBonusCombo >= Instance._dataBase.Items.Length) ? Instance._dataBase.Items[Instance._dataBase.Items.Length - 1] : ((_dailyBonusCombo <= 0) ? Instance._dataBase.Items[0] : Instance._dataBase.Items[_dailyBonusCombo - 1]));
				ApplyReward(dailyBonusData);
				GameManager.Instance.Save();
				DailyBonusUIControler.Instance.ShowDailyBonus(_dailyBonusCombo);
			}
			return true;
		}
		return false;
	}

	private void ApplyReward(DailyBonusData data)
	{
		if (data == null)
		{
			return;
		}
		if (data._type == DailyBonusRewardType.SC)
		{
			GameManager.Instance.PlayerProfile.AddSoftCurrency(data._amount);
			PluginManager.Instance.trackGainSc("Daily_Bonus", data._amount);
		}
		else if (data._type == DailyBonusRewardType.HC)
		{
			if (!GameManager.Instance.checkIsHCWillFull(data._amount))
			{
				GWalletHelper.AddCurrency(data._amount, "CREDIT_IN_GAME_AWARD", "Daily Bonus");
				PluginManager.Instance.trackGainHc("HC_GAME", data._amount);
			}
		}
		else if (data._type == DailyBonusRewardType.Item)
		{
			ItemData itemData = GameManager.Instance.ItemDatabase[data._itemId];
			if (itemData != null)
			{
				GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, data._amount);
			}
		}
	}
}
