using System;
using UnityEngine;

public static class UiUtils
{
	public static Cost GetStoreItemBuyCost(StoreData storeData)
	{
		if (IsStoreItemOnSale(storeData))
		{
			return storeData._saleOffBuyCost;
		}
		return storeData.BuyCost;
	}

	public static bool IsStoreItemOnSale(StoreData storeData)
	{
		if (storeData._saleOff >= 1E-05f)
		{
			if (storeData._saleStartTime == "0" && storeData._saleEndTime == "0")
			{
				return true;
			}
			DateTime pSTDateTime = TimeUtils.GetPSTDateTime();
			DateTime value = TimeUtils.ConvertFromStringWithSplit(storeData._saleStartTime, ",");
			DateTime value2 = TimeUtils.ConvertFromStringWithSplit(storeData._saleEndTime, ",");
			if (pSTDateTime.CompareTo(value) >= 0 && pSTDateTime.CompareTo(value2) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static EquipAttList GetStoreEquipmentAttList(StoreData storeData)
	{
		string itemID = storeData.Items[0].ItemID;
		ItemData data = GameManager.Instance.ItemDatabase[itemID];
		return GetAttList(data);
	}

	public static EquipAttList GetAttList(ItemData data)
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

	public static int GetStoreItemScore(StoreData storeData)
	{
		EquipAttList storeEquipmentAttList = GetStoreEquipmentAttList(storeData);
		string itemID = storeData.Items[0].ItemID;
		ItemData data = GameManager.Instance.ItemDatabase[itemID];
		return GetStoreItemScore(storeEquipmentAttList, data);
	}

	public static int GetStoreItemScore(ItemData data)
	{
		EquipAttList attList = GetAttList(data);
		return GetStoreItemScore(attList, data);
	}

	public static int GetStoreItemScore(EquipAttList attList, ItemData data)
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

	public static GameObject CreateItemIconObjectWithName(ItemData data, string objName)
	{
		if (null != data.PicPrefab)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(data.PicPrefab) as GameObject;
			gameObject.name = objName;
			if (null != data.MaskPrefab)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(data.MaskPrefab) as GameObject;
				gameObject2.GetComponent<PackedSprite>().Color = data._maskColor;
				Transform transform = gameObject2.transform;
				Glu.EngineCompat.EW2U4Parent.Set(transform, gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
				transform.localPosition = new Vector3(0f, 0f, -1f);
			}
			return gameObject;
		}
		return null;
	}
}
