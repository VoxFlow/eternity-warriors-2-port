using System.Collections.Generic;
using UnityEngine;

public class PotionManager : MonoBehaviour
{
	public PotionPriceDataBase _potionPriceDataBase;

	private Dictionary<int, int> _potionPriceDic;

	private static PotionManager _instance;

	public static PotionManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(PotionManager)) as PotionManager;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		LoadData();
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
	}

	private void LoadData()
	{
		_potionPriceDic = new Dictionary<int, int>();
		PotionPriceData[] dataTable = _potionPriceDataBase._dataTable;
		foreach (PotionPriceData potionPriceData in dataTable)
		{
			_potionPriceDic.Add(potionPriceData._level, potionPriceData._price);
		}
	}

	public int GetHpPotionPrice(int level)
	{
		int result = -1;
		if (_potionPriceDic.ContainsKey(level))
		{
			result = _potionPriceDic[level];
		}
		return result;
	}
}
