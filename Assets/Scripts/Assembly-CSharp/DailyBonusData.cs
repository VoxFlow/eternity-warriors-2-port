using System;
using UnityEngine;

[Serializable]
public class DailyBonusData
{
	public DailyBonusRewardType _type;

	public string _itemId;

	public int _amount;

	public GameObject _thumPrefab;
}
