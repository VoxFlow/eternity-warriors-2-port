using UnityEngine;

public class ItemInventory
{
	private ItemData _itemData;

	private EquipAttList _equipAttList;

	private int _amount;

	private bool _isNew;

	private ItemInfo _itemInfo;

	private int _maxValueValidation;

	public int MaxValueValidation
	{
		get
		{
			return _maxValueValidation;
		}
	}

	public bool IsNew
	{
		get
		{
			return _isNew;
		}
		set
		{
			_isNew = value;
		}
	}

	public ItemInfo ItemInfo
	{
		get
		{
			return _itemInfo;
		}
		set
		{
			_itemInfo = value;
		}
	}

	public EquipAttList EquipAttList
	{
		get
		{
			return _equipAttList;
		}
		set
		{
			_equipAttList = value;
		}
	}

	public ItemData ItemData
	{
		get
		{
			return _itemData;
		}
		set
		{
			_itemData = value;
		}
	}

	public int Amount
	{
		get
		{
			return _amount;
		}
		set
		{
			_amount = value;
		}
	}

	public void InitMaxValueValidation(int iValue)
	{
		_maxValueValidation = iValue;
	}

	public int GetScore()
	{
		float num = 0f;
		if (ItemData.GetItemType(_itemData) == ItemData.ItemType.Weapon || ItemData.GetItemType(_itemData) == ItemData.ItemType.Armor)
		{
			EquipAttributes[] equipAttributes = _equipAttList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				num = ((ItemData.GetItemType(_itemData) != ItemData.ItemType.Weapon) ? (num + equipAttributes2.HitValues * CraftManager.GetArmorAttValue(equipAttributes2.HitParames, _itemData._level)) : (num + equipAttributes2.HitValues * CraftManager.GetWeaponAttValue(equipAttributes2.HitParames, _itemData._level)));
			}
		}
		return (int)num;
	}

	public int GetEffectHitMaxLevel()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		EquipAttributes[] equipAttributes = _equipAttList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (num3 == 0)
			{
				num3++;
				continue;
			}
			if (!equipAttributes2.IsNature)
			{
				num2++;
			}
			else
			{
				num++;
			}
			num3++;
		}
		int num4 = num + _itemData._level + 2;
		if (num4 >= 8)
		{
			return 3;
		}
		if (num4 >= 5)
		{
			return 2;
		}
		if (num4 >= 3)
		{
			return 1;
		}
		return 0;
	}

	public bool IsEffectShouldShine(int pos)
	{
		int num = 0;
		switch (pos)
		{
		case 0:
			num = 3;
			break;
		case 1:
			num = 5;
			break;
		case 2:
			num = 8;
			break;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		EquipAttributes[] equipAttributes = _equipAttList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (num4 == 0)
			{
				num4++;
				continue;
			}
			if (!equipAttributes2.IsNature)
			{
				num3++;
			}
			else
			{
				num2++;
			}
			num4++;
		}
		int num5 = num2 + _itemData._level + 2;
		if (num2 + num3 < num && num <= num5)
		{
			return true;
		}
		return false;
	}

	public int GetEffectHitLevel()
	{
		int num = 0;
		int num2 = 0;
		EquipAttributes[] equipAttributes = _equipAttList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (num2 == 0)
			{
				num2++;
				continue;
			}
			if (!equipAttributes2.IsNature)
			{
				num++;
			}
			num2++;
		}
		int num3 = _itemData._level + 2 - num;
		int num4 = _equipAttList._equipAttributes.Length - 1;
		if (num4 <= 2 && num3 > 0)
		{
			return 3;
		}
		if (num4 <= 4 && num3 > 0)
		{
			return 2;
		}
		if (num4 <= 7 && num3 > 0)
		{
			return 1;
		}
		return 0;
	}

	public int GetEffectLevel()
	{
		int num = _equipAttList._equipAttributes.Length - 1;
		if (num >= 8)
		{
			return 3;
		}
		if (num >= 5)
		{
			return 2;
		}
		if (num >= 3)
		{
			return 1;
		}
		return 0;
	}

	public int GetForgedTime()
	{
		int num = 0;
		EquipAttributes[] equipAttributes = _equipAttList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (!equipAttributes2.IsNature)
			{
				num++;
			}
		}
		return num;
	}

	public void Save(SaveObject saveObject, SaveDocument document)
	{
		saveObject["ItemDataId"] = _itemData._nameId;
		saveObject["Amount"] = _amount;
		saveObject["IsNew"] = _isNew;
		SaveObject saveObject2 = new SaveObject();
		_itemInfo.Save(saveObject2, document);
		saveObject["Info"] = saveObject2;
		ItemData.ItemType itemType = ItemData.GetItemType(_itemData);
		if ((itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon) && _equipAttList != null)
		{
			SaveObject saveObject3 = new SaveObject();
			_equipAttList.Save(saveObject3, document);
			saveObject["AttList"] = saveObject3;
		}
	}

	public void Load(SaveObject saveObject, SaveDocument document)
	{
		string name = (string)saveObject["ItemDataId"];
		_itemData = GameManager.Instance.ItemDatabase[name];
		_amount = (int)saveObject["Amount"];
		if (saveObject["IsNew"] != null)
		{
			_isNew = (bool)saveObject["IsNew"];
		}
		_itemInfo = new ItemInfo();
		_itemInfo.Load((SaveObject)saveObject["Info"], document);
		ItemData.ItemType itemType = ItemData.GetItemType(_itemData);
		if (itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon)
		{
			if (saveObject["AttList"] != null)
			{
				_equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
				_equipAttList.name = _itemData._nameId + "_EquipAttList";
				_equipAttList.Load((SaveObject)saveObject["AttList"], document);
			}
			InitMaxValueValidation(_itemData.GetMaxValueValidation());
		}
	}
}
