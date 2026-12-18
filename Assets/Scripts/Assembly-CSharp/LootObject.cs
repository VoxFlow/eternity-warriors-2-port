using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootObject : MonoBehaviour
{
	private string _lootObjId;

	private int _lootObjCount;

	private EW_LOOT_OBJ_TYPE _lootType;

	public int _lifeTime = 30;

	private BoxCollider _collider;

	private float _enableTriggerTime = 1f;

	private Rigidbody _body;

	public string LootObjId
	{
		get
		{
			return _lootObjId;
		}
		set
		{
			_lootObjId = value;
		}
	}

	public int LootObjCount
	{
		get
		{
			return _lootObjCount;
		}
		set
		{
			_lootObjCount = value;
		}
	}

	public EW_LOOT_OBJ_TYPE LootType
	{
		get
		{
			return _lootType;
		}
		set
		{
			_lootType = value;
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
		if (_lootType != EW_LOOT_OBJ_TYPE.LOOT_MONEY)
		{
			_collider = GetComponent<BoxCollider>();
			_collider.enabled = false;
			StartCoroutine(EnableTrigger());
		}
		StartCoroutine(DestroySelf());
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		IObjectEW component = other.gameObject.GetComponent<IObjectEW>();
		if (null != component && component.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			OnCollect();
		}
	}

	private void OnCollect()
	{
		if (_lootType == EW_LOOT_OBJ_TYPE.LOOT_MONEY)
		{
			int num = _lootObjCount;
			if (PromotionManager.Instance.CoinPromotion.isInTime())
			{
				num = PromotionManager.Instance.CoinPromotion.scaleInt(num);
			}
			if (GameManager.Instance.IsHardMode)
			{
				num = (int)((float)num * GameManager.Instance._gameConst.HARD_MODE_REWARD_TIMES);
			}
			GameManager.Instance.PlayerProfile.AddSoftCurrency(num, false);
			SoundManager.Instance.PlaySoundEffect("money_loot");
			TutorialManager.Instance.OnPickupMoeny();
			CombatController.Instance.PopupPickupSc(num);
		}
		else if (_lootType == EW_LOOT_OBJ_TYPE.LOOT_EQUIPMENT)
		{
			SoundManager.Instance.PlaySoundEffect("item_loot");
			TutorialManager.Instance.OnPickupWeapon();
			GameManager instance = GameManager.Instance;
			ItemData itemData = instance.ItemDatabase[_lootObjId];
			ItemInfo info = instance.PlayerProfile.TempInventory.CreateItemInfo();
			switch (ItemData.GetItemType(itemData))
			{
			case ItemData.ItemType.Weapon:
				OnCollectWeapon(itemData, info);
				break;
			case ItemData.ItemType.Armor:
				OnCollectArmor(itemData, info);
				break;
			}
			ItemData.ItemType itemType = ItemData.GetItemType(itemData);
			int num2 = 0;
			switch (itemType)
			{
			case ItemData.ItemType.Weapon:
				num2 = ((WeaponData)itemData)._rareColor - 1;
				break;
			case ItemData.ItemType.Armor:
				num2 = ((ArmorData)itemData)._rareColor - 1;
				break;
			}
			string text = MessageController.Instance._equipmentRareColorTags[num2];
			MessageController.Instance.ShowMessage("IDS_LOOT", text, itemData._displayName, "[#FFFFFF]");
		}
		else if (_lootType == EW_LOOT_OBJ_TYPE.LOOT_ELEMENT)
		{
			GameManager instance2 = GameManager.Instance;
			ItemData itemData2 = instance2.ItemDatabase[_lootObjId];
			ElementData elementData = (ElementData)itemData2;
			instance2.PlayerProfile.TempInventory.ChangeElementCount(elementData._level, 1);
			MessageController.Instance.ShowMessage("IDS_LOOT", string.Empty, itemData2._displayName, string.Empty);
		}
		StopAllCoroutines();
		if (base.transform.parent != null)
		{
			Object.Destroy(base.transform.parent.gameObject);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public static void OnCollectWeapon(ItemData data, ItemInfo info)
	{
		GameManager instance = GameManager.Instance;
		EquipAttList equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
		equipAttList.name = "LootWeaponAttList";
		List<EquipAttributes> list = new List<EquipAttributes>();
		List<string> list2 = new List<string>();
		WeaponData weaponData = (WeaponData)data;
		int num = Random.Range(weaponData._basicAttMin, weaponData._basicAttMax);
		if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
		{
			num = weaponData._basicAttMax;
		}
		EquipAttributes equipAttributes = new EquipAttributes();
		equipAttributes.HitParames = EW_HIT_PARAMS.PHYSICAL_DAMAGE;
		equipAttributes.HitValues = num;
		list.Add(equipAttributes);
		if (weaponData._attrId1 != "0")
		{
			EW_HIT_PARAMS hitParames = CraftManager.ParseAttribute(weaponData._attrId1);
			int num2 = Random.Range(weaponData._attrMin1, weaponData._attrMax1);
			if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
			{
				num2 = weaponData._attrMax1;
			}
			EquipAttributes equipAttributes2 = new EquipAttributes();
			equipAttributes2.HitParames = hitParames;
			equipAttributes2.HitValues = num2;
			list.Add(equipAttributes2);
			list2.Add(weaponData._attrId1);
		}
		if (weaponData._attrId2 != "0")
		{
			EW_HIT_PARAMS hitParames2 = CraftManager.ParseAttribute(weaponData._attrId2);
			int num3 = Random.Range(weaponData._attrMin2, weaponData._attrMax2);
			if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
			{
				num3 = weaponData._attrMax2;
			}
			EquipAttributes equipAttributes3 = new EquipAttributes();
			equipAttributes3.HitParames = hitParames2;
			equipAttributes3.HitValues = num3;
			list.Add(equipAttributes3);
			list2.Add(weaponData._attrId2);
		}
		if (weaponData._attrId3 != "0")
		{
			EW_HIT_PARAMS hitParames3 = CraftManager.ParseAttribute(weaponData._attrId3);
			int num4 = Random.Range(weaponData._attrMin3, weaponData._attrMax3);
			if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
			{
				num4 = weaponData._attrMax3;
			}
			EquipAttributes equipAttributes4 = new EquipAttributes();
			equipAttributes4.HitParames = hitParames3;
			equipAttributes4.HitValues = num4;
			list.Add(equipAttributes4);
			list2.Add(weaponData._attrId3);
		}
		if (weaponData._randomRate1 > 0f && list2.Count < 3)
		{
			EquipAttributes equipAttributes5 = CraftManager.GenerateWeaponCraft(data._level, list2, weaponData._isDragon);
			if (equipAttributes5 != null)
			{
				list.Add(equipAttributes5);
				list2.Add(weaponData._attrId3);
			}
		}
		if (weaponData._randomRate2 > 0f && list2.Count < 2)
		{
			EquipAttributes equipAttributes6 = CraftManager.GenerateWeaponCraft(data._level, list2, weaponData._isDragon);
			if (equipAttributes6 != null)
			{
				list.Add(equipAttributes6);
				list2.Add(weaponData._attrId3);
			}
		}
		if (weaponData._randomRate3 > 0f && list2.Count < 1)
		{
			EquipAttributes equipAttributes7 = CraftManager.GenerateWeaponCraft(data._level, list2, weaponData._isDragon);
			if (equipAttributes7 != null)
			{
				list.Add(equipAttributes7);
				list2.Add(weaponData._attrId3);
			}
		}
		equipAttList._equipAttributes = new EquipAttributes[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			equipAttList._equipAttributes[i] = list[i];
		}
		instance.PlayerProfile.TempInventory.AddItem(data, info, equipAttList);
	}

	public static void OnCollectArmor(ItemData data, ItemInfo info)
	{
		GameManager instance = GameManager.Instance;
		EquipAttList equipAttList = ScriptableObject.CreateInstance<EquipAttList>();
		equipAttList.name = "LootArmorAttList";
		List<EquipAttributes> list = new List<EquipAttributes>();
		List<string> list2 = new List<string>();
		ArmorData armorData = (ArmorData)data;
		int num = Random.Range(armorData._basicDefMin, armorData._basicDefMax);
		if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
		{
			num = armorData._basicDefMax;
		}
		EquipAttributes equipAttributes = new EquipAttributes();
		equipAttributes.HitParames = EW_HIT_PARAMS.PHYSICAL_RESIST;
		equipAttributes.HitValues = num;
		list.Add(equipAttributes);
		if (armorData._attrId1 != "0")
		{
			EW_HIT_PARAMS hitParames = CraftManager.ParseAttribute(armorData._attrId1);
			int num2 = Random.Range(armorData._attrMin1, armorData._attrMax1);
			if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
			{
				num2 = armorData._attrMax1;
			}
			EquipAttributes equipAttributes2 = new EquipAttributes();
			equipAttributes2.HitParames = hitParames;
			equipAttributes2.HitValues = num2;
			list.Add(equipAttributes2);
			list2.Add(armorData._attrId1);
		}
		if (armorData._attrId2 != "0")
		{
			EW_HIT_PARAMS hitParames2 = CraftManager.ParseAttribute(armorData._attrId2);
			int num3 = Random.Range(armorData._attrMin2, armorData._attrMax2);
			if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
			{
				num3 = armorData._attrMax2;
			}
			EquipAttributes equipAttributes3 = new EquipAttributes();
			equipAttributes3.HitParames = hitParames2;
			equipAttributes3.HitValues = num3;
			list.Add(equipAttributes3);
			list2.Add(armorData._attrId2);
		}
		if (armorData._attrId3 != "0")
		{
			EW_HIT_PARAMS hitParames3 = CraftManager.ParseAttribute(armorData._attrId3);
			int num4 = Random.Range(armorData._attrMin3, armorData._attrMax3);
			if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
			{
				num4 = armorData._attrMax3;
			}
			EquipAttributes equipAttributes4 = new EquipAttributes();
			equipAttributes4.HitParames = hitParames3;
			equipAttributes4.HitValues = num4;
			list.Add(equipAttributes4);
			list2.Add(armorData._attrId3);
		}
		if (armorData._randomRate1 > 0f && list2.Count < 3)
		{
			EquipAttributes equipAttributes5 = CraftManager.GenerateArmorCraft(data._level, list2);
			if (equipAttributes5 != null)
			{
				list.Add(equipAttributes5);
				list2.Add(armorData._attrId3);
			}
		}
		if (armorData._randomRate2 > 0f && list2.Count < 2)
		{
			EquipAttributes equipAttributes6 = CraftManager.GenerateArmorCraft(data._level, list2);
			if (equipAttributes6 != null)
			{
				list.Add(equipAttributes6);
				list2.Add(armorData._attrId3);
			}
		}
		if (armorData._randomRate3 > 0f && list2.Count < 1)
		{
			EquipAttributes equipAttributes7 = CraftManager.GenerateArmorCraft(data._level, list2);
			if (equipAttributes7 != null)
			{
				list.Add(equipAttributes7);
				list2.Add(armorData._attrId3);
			}
		}
		equipAttList._equipAttributes = new EquipAttributes[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			equipAttList._equipAttributes[i] = list[i];
		}
		instance.PlayerProfile.TempInventory.AddItem(data, info, equipAttList);
	}

	private IEnumerator DestroySelf()
	{
		yield return new EW2U4WaitForSeconds(_lifeTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		Object.Destroy(base.gameObject);
	}

	private IEnumerator EnableTrigger()
	{
		yield return new EW2U4WaitForSeconds(_enableTriggerTime); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_collider.enabled = true;
	}
}
