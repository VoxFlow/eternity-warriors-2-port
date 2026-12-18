using System.Collections.Generic;
using UnityEngine;

public class MBoxManager : MonoBehaviour
{
	public MBoxDataList _list;

	private static MBoxManager _instance;

	private List<StoreData> _randomList;

	private List<StoreData> _storeList;

	private float _totalWeight;

	private StoreData[] _storeDatas;

	public static MBoxManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public List<StoreData> StoreList
	{
		get
		{
			return _storeList;
		}
	}

	public List<StoreData> RandomList
	{
		get
		{
			return _randomList;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_storeList = new List<StoreData>();
		_randomList = new List<StoreData>();
		Dictionary<string, int> mBoxCountSave = GameManager.Instance.PlayerProfile.MBoxCountSave;
		_totalWeight = 0.1f;
		foreach (MBoxData item in _list._list)
		{
			StoreData storeData = StoreDataManager.Instance.GetStoreData(item._id);
			_storeList.Add(storeData);
			_randomList.Add(storeData);
			_totalWeight += item._weight;
			if (mBoxCountSave.ContainsKey(item._id))
			{
				item.CurrentCount = mBoxCountSave[item._id];
			}
			else
			{
				item.CurrentCount = item._count;
			}
		}
		int count = _randomList.Count;
		for (int i = 0; i < count; i++)
		{
			int index = Random.Range(0, count);
			StoreData value = _randomList[i];
			_randomList[i] = _randomList[index];
			_randomList[index] = value;
		}
		while (_randomList[0] == _storeList[count - 1])
		{
			int index2 = Random.Range(0, count);
			StoreData value2 = _randomList[0];
			_randomList[0] = _randomList[index2];
			_randomList[index2] = value2;
		}
	}

	private void clearByLevel(int level)
	{
		Dictionary<string, int> mBoxCountSave = GameManager.Instance.PlayerProfile.MBoxCountSave;
		foreach (MBoxData item in _list._list)
		{
			if (item._level >= level)
			{
				if (item._count >= 0)
				{
					mBoxCountSave.Remove(item._id);
					item.CurrentCount = item._count;
				}
			}
			else if (item._count >= 0 && item.CurrentCount > 0)
			{
				item.CurrentCount--;
				mBoxCountSave[item._id] = item.CurrentCount;
			}
		}
	}

	public StoreData[] getTipItems()
	{
		if (_storeDatas == null)
		{
			_storeDatas = new StoreData[_list._tipItems.Length];
			for (int i = 0; i < _list._tipItems.Length; i++)
			{
				_storeDatas[i] = StoreDataManager.Instance.GetStoreData(_list._tipItems[i]);
			}
		}
		return _storeDatas;
	}

	public int GetStoreItemScore(EquipAttList attList, ItemData data)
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

	private void Update()
	{
	}

	private int randomReward()
	{
		if (!CheatManager._isRandomMBox)
		{
			int result = CheatManager._mBoxPointer++;
			if (CheatManager._mBoxPointer >= _list._list.Count)
			{
				CheatManager._mBoxPointer = 0;
			}
			return result;
		}
		List<int> list = new List<int>();
		int num = 1000000;
		MBoxData mBoxData = null;
		for (int i = 0; i < _list._list.Count; i++)
		{
			mBoxData = _list._list[i];
			if (mBoxData.CurrentCount == 0)
			{
				if (mBoxData._level < num)
				{
					list = new List<int>();
					num = mBoxData._level;
				}
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			clearByLevel(num);
			int num2 = 0;
			foreach (int item in list)
			{
				num2 += _list._list[item]._weight;
			}
			int num3 = Random.Range(0, num2);
			int num4 = 0;
			foreach (int item2 in list)
			{
				if (num3 >= num4 && num3 < num4 + _list._list[item2]._weight)
				{
					mBoxData = _list._list[item2];
					break;
				}
				num4 += _list._list[item2]._weight;
			}
		}
		else
		{
			mBoxData = _list._list[randomByWeight()];
			subAllCount();
		}
		for (int j = 0; j < _randomList.Count; j++)
		{
			if (_randomList[j]._id == mBoxData._id)
			{
				return j;
			}
		}
		return -1;
	}

	private void subAllCount()
	{
		foreach (MBoxData item in _list._list)
		{
			if (item._count >= 0)
			{
				item.CurrentCount--;
				GameManager.Instance.PlayerProfile.MBoxCountSave[item._id] = item.CurrentCount;
			}
		}
	}

	private int randomByWeight()
	{
		int num = Random.Range(0, (int)_totalWeight);
		int num2 = 0;
		int num3 = 0;
		foreach (MBoxData item in _list._list)
		{
			if (num >= num2 && num < num2 + item._weight)
			{
				return num3;
			}
			num2 += item._weight;
			num3++;
		}
		return _list._list.Count - 1;
	}

	public int getOpenReward()
	{
		return randomReward();
	}

	public int[] getOpenAllRewards(int number)
	{
		int[] array = new int[number];
		for (int i = 0; i < number; i++)
		{
			array[i] = randomReward();
		}
		return array;
	}

	public EW_STORE_ITEM_TYPE GetStoreItemType(StoreData data, ItemData itemData)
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
			switch (ItemData.GetItemType(itemData))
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

	public EquipAttList GetAttList(ItemData data, EW_STORE_ITEM_TYPE type)
	{
		EquipAttList equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
		equipAttList.name = "CreateAttForPurchaseStoreItem";
		switch (type)
		{
		case EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON:
		{
			WeaponData weaponData = (WeaponData)data;
			int basicAttMin = weaponData._basicAttMin;
			equipAttList.AddParam(EW_HIT_PARAMS.PHYSICAL_DAMAGE, basicAttMin, true);
			if (weaponData._attrId1 != null && weaponData._attrId1 != "0")
			{
				EW_HIT_PARAMS type5 = CraftManager.ParseAttribute(weaponData._attrId1);
				equipAttList.AddParam(type5, weaponData._attrMin1, true);
			}
			if (weaponData._attrId2 != null && weaponData._attrId2 != "0")
			{
				EW_HIT_PARAMS type6 = CraftManager.ParseAttribute(weaponData._attrId2);
				equipAttList.AddParam(type6, weaponData._attrMin2, true);
			}
			if (weaponData._attrId3 != null && weaponData._attrId3 != "0")
			{
				EW_HIT_PARAMS type7 = CraftManager.ParseAttribute(weaponData._attrId3);
				equipAttList.AddParam(type7, weaponData._attrMin3, true);
			}
			break;
		}
		case EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR:
		{
			ArmorData armorData = (ArmorData)data;
			int basicDefMin = armorData._basicDefMin;
			equipAttList.AddParam(EW_HIT_PARAMS.PHYSICAL_RESIST, basicDefMin, true);
			if (armorData._attrId1 != null && armorData._attrId1 != "0")
			{
				EW_HIT_PARAMS type2 = CraftManager.ParseAttribute(armorData._attrId1);
				equipAttList.AddParam(type2, armorData._attrMin1, true);
			}
			if (armorData._attrId2 != null && armorData._attrId2 != "0")
			{
				EW_HIT_PARAMS type3 = CraftManager.ParseAttribute(armorData._attrId2);
				equipAttList.AddParam(type3, armorData._attrMin2, true);
			}
			if (armorData._attrId3 != null && armorData._attrId3 != "0")
			{
				EW_HIT_PARAMS type4 = CraftManager.ParseAttribute(armorData._attrId3);
				equipAttList.AddParam(type4, armorData._attrMin3, true);
			}
			break;
		}
		}
		return equipAttList;
	}

	public void receiveReward(int[] indexs)
	{
		foreach (int index in indexs)
		{
			receiveReward(index);
		}
	}

	public void receiveReward(int index)
	{
		StoreData storeData = _randomList[index];
		ItemData itemData = GameManager.Instance.ItemDatabase[storeData.Items[0].ItemID];
		EW_STORE_ITEM_TYPE storeItemType = GetStoreItemType(storeData, itemData);
		switch (storeItemType)
		{
		case EW_STORE_ITEM_TYPE.STORE_ITEM_BANK:
			if (storeData.IapCost._hcCount > 0)
			{
				GWalletHelper.AddCurrency(storeData.IapCost._hcCount, "CREDIT_IN_GAME_AWARD", "Quest Reward");
			}
			else
			{
				GameManager.Instance.PlayerProfile.AddSoftCurrency(storeData.IapCost._scCount);
			}
			break;
		case EW_STORE_ITEM_TYPE.STORE_ITEM_ELEMENT:
		case EW_STORE_ITEM_TYPE.STORE_ITEM_DRUG:
		{
			ItemInfo info2 = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info2, storeData.Items[0].Count);
			break;
		}
		case EW_STORE_ITEM_TYPE.STORE_ITEM_WEAPON:
		case EW_STORE_ITEM_TYPE.STORE_ITEM_ARMOR:
		{
			ItemInfo info = GameManager.Instance.PlayerProfile.PlayerInventory.CreateItemInfo();
			EquipAttList attList = GetAttList(itemData, storeItemType);
			GameManager.Instance.PlayerProfile.PlayerInventory.AddItem(itemData, info, attList, storeData.Items[0].Count);
			break;
		}
		}
	}
}
