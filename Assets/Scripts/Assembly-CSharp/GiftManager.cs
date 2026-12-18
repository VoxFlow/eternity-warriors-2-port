using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GiftManager : MonoBehaviour
{
	public const string Key = "+/ACBEDGFIHKJMLONQPSRUTWVYXZacbedgfihkjmlonqpsrutwvyxz";

	public const string Value = "._LydeYoXAuspvwxkOhTZMHCDmfNPVJBtEGUaqIgQzlRFcbijnWSrK";

	private string _giftDataURL;

	private Dictionary<char, char> mappingTable;

	private string _userID;

	private bool _isGetNewGiftDataSucceed;

	public ArrayList GiftDataList;

	private static GiftManager _instance;

	private static string GiftDataFilePath
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, "giftData");
		}
	}

	public static GiftManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(GiftManager)) as GiftManager;
			}
			return _instance;
		}
	}
}
