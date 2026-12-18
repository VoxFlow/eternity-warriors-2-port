using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory
{
	private int incrementId = 100;

	private List<ItemInventory> _inventory = new List<ItemInventory>();

	public List<ItemInventory> Inventory
	{
		get
		{
			return _inventory;
		}
	}

	public ItemInfo CreateItemInfo()
	{
		ItemInfo itemInfo = new ItemInfo();
		itemInfo.Id = incrementId++;
		return itemInfo;
	}

	public ItemInfo AddItem(ItemData itemData, ItemInfo info, int amount)
	{
		return AddItem(itemData, info, null, amount);
	}

	public ItemInfo AddItem(ItemData itemData, int amount)
	{
		ItemInfo info = CreateItemInfo();
		return AddItem(itemData, info, null, amount);
	}

	public ItemInfo AddItem(ItemData itemData, ItemInfo info, EquipAttList equipAttList)
	{
		return AddItem(itemData, info, equipAttList, 1);
	}

	public ItemInfo AddItem(ItemData itemData, ItemInfo info, EquipAttList equipAttList, int amount)
	{
		if (equipAttList == null)
		{
			equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
			equipAttList.name = itemData._nameId + "_EquipAttList";
		}
		ItemData.ItemType itemType = ItemData.GetItemType(itemData);
		if (itemType == ItemData.ItemType.Element || itemType == ItemData.ItemType.Drug)
		{
			ItemInventory itemInventory = GetItemInventory(itemData);
			if (itemInventory != null)
			{
				itemInventory.Amount += amount;
			}
			else
			{
				itemInventory = new ItemInventory();
				itemInventory.ItemData = itemData;
				itemInventory.Amount = amount;
				itemInventory.EquipAttList = equipAttList;
				if (info == null)
				{
					info = CreateItemInfo();
				}
				itemInventory.ItemInfo = info;
				itemInventory.IsNew = true;
				_inventory.Add(itemInventory);
			}
		}
		else
		{
			ItemInventory itemInventory2 = new ItemInventory();
			itemInventory2.ItemData = itemData;
			itemInventory2.InitMaxValueValidation(itemData.GetMaxValueValidation());
			itemInventory2.Amount = amount;
			itemInventory2.EquipAttList = equipAttList;
			if (info == null)
			{
				info = CreateItemInfo();
			}
			itemInventory2.ItemInfo = info;
			itemInventory2.IsNew = true;
			_inventory.Add(itemInventory2);
			if (GameManager.Instance.CurrentState == GameManager.State.HOME && null != HomeUIController.Instance)
			{
				HomeUIController.Instance.IsThereNewInInventory = true;
			}
		}
		return info;
	}

	public void AddPlayerInventory(PlayerInventory playerInventory)
	{
		foreach (ItemInventory item in playerInventory.Inventory)
		{
			ItemInfo info = CreateItemInfo();
			AddItem(item.ItemData, info, item.EquipAttList, item.Amount);
		}
	}

	public void RemoveItemInventory(ItemInfo itemInfo)
	{
		foreach (ItemInventory item in _inventory)
		{
			if (item.ItemInfo.Id == itemInfo.Id)
			{
				_inventory.Remove(item);
				break;
			}
		}
	}

	public ItemInventory GetItemInventory(ItemInfo itemInfo)
	{
		foreach (ItemInventory item in _inventory)
		{
			if (item.ItemInfo.Id == itemInfo.Id)
			{
				return item;
			}
		}
		Logger.logError(LOG_TYPE.Normal, "GetItemInventory:" + itemInfo);
		return null;
	}

	public ItemInventory GetItemInventory(ItemData itemData)
	{
		foreach (ItemInventory item in _inventory)
		{
			if (item.ItemData._nameId == itemData._nameId)
			{
				return item;
			}
		}
		return null;
	}

	public int GetDrugCount(int drugId)
	{
		foreach (ItemData item in GameManager.Instance.ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType == ItemData.ItemType.Drug && item._class == drugId)
			{
				ItemInventory itemInventory = GetItemInventory(item);
				if (itemInventory != null)
				{
					return itemInventory.Amount;
				}
				return 0;
			}
		}
		return 0;
	}

	public bool ChangeDrugCount(int drugId, int count)
	{
		foreach (ItemData item in GameManager.Instance.ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType != ItemData.ItemType.Drug || item._class != drugId)
			{
				continue;
			}
			ItemInventory itemInventory = GetItemInventory(item);
			if (itemInventory != null)
			{
				itemInventory.Amount += count;
				if (itemInventory.Amount < 0)
				{
					itemInventory.Amount = 0;
					return false;
				}
			}
			else if (count > 0)
			{
				AddItem(item, null, count);
				return true;
			}
		}
		return true;
	}

	public int GetElementCount(int elementLevel)
	{
		foreach (ItemData item in GameManager.Instance.ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType == ItemData.ItemType.Element && item._level == elementLevel)
			{
				ItemInventory itemInventory = GetItemInventory(item);
				if (itemInventory != null)
				{
					return itemInventory.Amount;
				}
				return 0;
			}
		}
		return 0;
	}

	public int GetDragonElementCount()
	{
		foreach (ItemData item in GameManager.Instance.ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType == ItemData.ItemType.Element && item._nameId == "element_dragon")
			{
				ItemInventory itemInventory = GetItemInventory(item);
				if (itemInventory != null)
				{
					return itemInventory.Amount;
				}
				return 0;
			}
		}
		return 0;
	}

	public bool ChangeElementCount(int elementLevel, int count)
	{
		foreach (ItemData item in GameManager.Instance.ItemDatabase)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item);
			if (itemType != ItemData.ItemType.Element || item._level != elementLevel)
			{
				continue;
			}
			ItemInventory itemInventory = GetItemInventory(item);
			if (itemInventory != null)
			{
				itemInventory.Amount += count;
				if (itemInventory.Amount < 0)
				{
					itemInventory.Amount = 0;
					return false;
				}
			}
			else if (count > 0)
			{
				AddItem(item, null, count);
				return true;
			}
		}
		return true;
	}

	public void AddDragonElement(int count)
	{
		foreach (ItemData item in GameManager.Instance.ItemDatabase)
		{
			if (!(item._nameId == "element_dragon"))
			{
				continue;
			}
			ItemInventory itemInventory = GetItemInventory(item);
			if (itemInventory != null)
			{
				itemInventory.Amount += count;
				if (itemInventory.Amount < 0)
				{
					itemInventory.Amount = 0;
					break;
				}
			}
			else if (count > 0)
			{
				AddItem(item, null, count);
				break;
			}
		}
	}

	public void RemoveEquipmentsByLevel(int level)
	{
		for (int i = 0; i < _inventory.Count; i++)
		{
			ItemInventory itemInventory = _inventory[i];
			ItemData.ItemType itemType = ItemData.GetItemType(itemInventory.ItemData);
			if ((itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon) && itemInventory.ItemData._level == level && !itemInventory.ItemInfo.IsEquiped)
			{
				GameManager.Instance.PlayerProfile.PlayerInventory.RemoveItemInventory(itemInventory.ItemInfo);
				InventoryController.Instance.RefreshInventoryList();
				i--;
			}
		}
	}

	public void UpgradeEquipmentsByLevel(int level)
	{
		foreach (ItemInventory item in _inventory)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
			if ((itemType != ItemData.ItemType.Armor && itemType != ItemData.ItemType.Weapon) || item.ItemData._level != level)
			{
				continue;
			}
			int num = 0;
			EquipAttributes[] equipAttributes = item.EquipAttList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				if (!equipAttributes2.IsNature)
				{
					num++;
				}
			}
			if (num < item.ItemData._level + 2)
			{
				InventoryController.Instance.SendMessage("SetSelectItemInventory", item);
				EquipmentUpgradeController.Instance.SendMessage("SetupItemCard");
				EquipmentUpgradeController.Instance.SendMessage("UpgradeWeaponOrArmor");
			}
		}
	}

	public void CheckAllEquipmentDataValid()
	{
		foreach (ItemInventory item in _inventory)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
			if (itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon)
			{
				GameManager.Instance.PlayerProfile.CheckEquipmentDataValid(item);
			}
		}
	}

	public void Reset()
	{
		_inventory.Clear();
	}

	public void Save(SaveObject saveObject, SaveDocument document)
	{
		SaveArray saveArray = new SaveArray();
		foreach (ItemInventory item in _inventory)
		{
			SaveObject saveObject2 = new SaveObject();
			item.Save(saveObject2, document);
			saveArray.Add(saveObject2);
		}
		saveObject["IncrementId"] = incrementId;
		saveObject["Items"] = saveArray;
	}

	public void Load(SaveObject saveObject, SaveDocument document)
	{
		if (GameManager.Instance == null)
		{
			return;
		}
		incrementId = (int)saveObject["IncrementId"];
		SaveArray saveArray = (SaveArray)saveObject["Items"];
		foreach (SaveObject item in saveArray)
		{
			ItemInventory itemInventory = new ItemInventory();
			itemInventory.Load(item, document);
			_inventory.Add(itemInventory);
		}
	}

	public void Sort()
	{
		Glu.EngineCompat.EW2U4Sort.Sort(_inventory, SortInventoryCompare); // PORT (CD-038): the shipped corlib's List.Sort order for equal elements
	}

	public void SortByScore()
	{
		Glu.EngineCompat.EW2U4Sort.Sort(_inventory, ScoreCompare); // PORT (CD-038): the shipped corlib's List.Sort order for equal elements
	}

	private int ScoreCompare(ItemInventory item1, ItemInventory item2)
	{
		int score = item1.GetScore();
		int score2 = item2.GetScore();
		if (score > score2)
		{
			return 1;
		}
		if (score < score2)
		{
			return -1;
		}
		return 0;
	}

	private int SortInventoryCompare(ItemInventory item1, ItemInventory item2)
	{
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		if (item1.ItemData._type != item2.ItemData._type)
		{
			return (item1.ItemData._type > item2.ItemData._type) ? 1 : (-1);
		}
		if (item1.ItemData._class != item2.ItemData._class)
		{
			return (item1.ItemData._class > item2.ItemData._class) ? 1 : (-1);
		}
		int num = 0;
		int num2 = 0;
		if (item1.ItemInfo.IsEquiped)
		{
			num = 1;
		}
		if (item2.ItemInfo.IsEquiped)
		{
			num2 = 1;
		}
		if (num != num2)
		{
			return (num <= num2) ? 1 : (-1);
		}
		int num3 = 0;
		int num4 = 0;
		if (ItemData.GetItemType(item1.ItemData) == ItemData.ItemType.Weapon)
		{
			WeaponData weaponData = (WeaponData)item1.ItemData;
			if (weaponData._enableLevel <= currentLevel)
			{
				num3 = 1;
			}
		}
		else if (ItemData.GetItemType(item1.ItemData) == ItemData.ItemType.Armor)
		{
			ArmorData armorData = (ArmorData)item1.ItemData;
			if (armorData._enableLevel <= currentLevel)
			{
				num3 = 1;
			}
		}
		if (ItemData.GetItemType(item2.ItemData) == ItemData.ItemType.Weapon)
		{
			WeaponData weaponData2 = (WeaponData)item2.ItemData;
			if (weaponData2._enableLevel <= currentLevel)
			{
				num4 = 1;
			}
		}
		else if (ItemData.GetItemType(item2.ItemData) == ItemData.ItemType.Armor)
		{
			ArmorData armorData2 = (ArmorData)item2.ItemData;
			if (armorData2._enableLevel <= currentLevel)
			{
				num4 = 1;
			}
		}
		if (num3 != num4)
		{
			return (num3 <= num4) ? 1 : (-1);
		}
		int score = item1.GetScore();
		int score2 = item2.GetScore();
		if (score > score2)
		{
			return -1;
		}
		if (score == score2)
		{
			return 0;
		}
		return 1;
	}

	private int GetItemInventoryWeight(ItemInventory item)
	{
		return 0;
	}

	public int GetWeaponAndArmorCount()
	{
		int num = 0;
		foreach (ItemInventory item in _inventory)
		{
			ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
			if (item.ItemData._class != 9 && (itemType == ItemData.ItemType.Armor || itemType == ItemData.ItemType.Weapon))
			{
				num++;
			}
		}
		return num;
	}

	public bool hasNewItemInInventory()
	{
		foreach (ItemInventory item in _inventory)
		{
			if (item.IsNew)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasItemWithId(string itemId)
	{
		foreach (ItemInventory item in _inventory)
		{
			if (item.ItemData._nameId.Equals(itemId))
			{
				return true;
			}
		}
		return false;
	}
}
