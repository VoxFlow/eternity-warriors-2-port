using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class IAPRecommendManager : MonoBehaviour
{
	public const string Key = "+/ACBEDGFIHKJMLONQPSRUTWVYXZacbedgfihkjmlonqpsrutwvyxz";

	public const string Value = "._LydeYoXAuspvwxkOhTZMHCDmfNPVJBtEGUaqIgQzlRFcbijnWSrK";

	private string _iapPurchasedDataURL;

	private Dictionary<char, char> mappingTable;

	private string _userID;

	private bool _isGetNewPurchaseDataSucceed;

	private IAPPurchasedData _iapPurchaseData;

	private static IAPRecommendManager _instance;

	private static string IAPPurchasedDataPath
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, "iapPurchasedData");
		}
	}

	public IAPPurchasedData IapPurchaseData
	{
		get
		{
			return _iapPurchaseData;
		}
	}
}
