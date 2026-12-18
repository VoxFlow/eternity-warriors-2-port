using System.Collections.Generic;
using UnityEngine;

public class CraftManager : MonoBehaviour
{
	public ForgeAttributeDataBase _weaponCraftDic;

	private static Dictionary<string, ForgeAttributeData> _weaponCraftData;

	public ForgeAttributeDataBase _armorCraftDic;

	private static Dictionary<string, ForgeAttributeData> _armorCraftData;

	public ForgeAttributeDataBase _armorUpgradeCraftDic;

	private static Dictionary<string, ForgeAttributeData> _armorUpgradeCraftData;

	public ForgeAttributeDataBase _dragonWeaponUpgradeCraftDic;

	private static Dictionary<string, ForgeAttributeData> _dragonWeaponUpgradeCraftData;

	public ForgeAttributeDataBase _dragonArmorUpgradeCraftDic;

	private static Dictionary<string, ForgeAttributeData> _dragonArmorUpgradeCraftData;

	private static Dictionary<string, EW_HIT_PARAMS> _attributeParseData;

	private static Dictionary<EW_HIT_PARAMS, string> _attReverseParseData;

	public static string _attStr = string.Empty;

	public ForgeCostDataBase _forgeCostDataBase;

	private static ForgeCostData[] _forgeCostDataList;

	public ForgeCostDataBase _armorForgeCostDataBase;

	private static ForgeCostData[] _armorForgeCostDataList;

	public ForgeEffectDataBase _forgeEffectDataBase;

	private static ForgeEffectData[] _forgeEffectDataList;

	public ForgeEffectDataBase _dragonForgeEffectDataBase;

	private static ForgeEffectData[] _dragonForgeEffectDataList;

	public ForgeEffectDataBase _armorForgeEffectDataBase;

	private static ForgeEffectData[] _armorForgeEffectDataList;

	public ForgeEffectDataBase _dragonArmorForgeEffectDataBase;

	private static ForgeEffectData[] _dragonArmorForgeEffectDataList;

	public ElementConstructionDataBase _elementConstructionDataBase;

	private static Dictionary<string, ElementConstructionData> _elementConstructionDataDictionary;

	private void GenerateForgeList()
	{
		_forgeCostDataList = _forgeCostDataBase._dataTable;
		_forgeEffectDataList = _forgeEffectDataBase._dataTable;
		_armorForgeCostDataList = _armorForgeCostDataBase._dataTable;
		_armorForgeEffectDataList = _armorForgeEffectDataBase._dataTable;
		_dragonForgeEffectDataList = _dragonForgeEffectDataBase._dataTable;
		_dragonArmorForgeEffectDataList = _dragonArmorForgeEffectDataBase._dataTable;
	}

	private void LoadCraftFile()
	{
		_weaponCraftData = new Dictionary<string, ForgeAttributeData>();
		ForgeAttributeData[] dataTable = _weaponCraftDic.dataTable;
		foreach (ForgeAttributeData forgeAttributeData in dataTable)
		{
			_weaponCraftData.Add(forgeAttributeData._attributeId, forgeAttributeData);
		}
		_armorCraftData = new Dictionary<string, ForgeAttributeData>();
		ForgeAttributeData[] dataTable2 = _armorCraftDic.dataTable;
		foreach (ForgeAttributeData forgeAttributeData2 in dataTable2)
		{
			_armorCraftData.Add(forgeAttributeData2._attributeId, forgeAttributeData2);
		}
		_armorUpgradeCraftData = new Dictionary<string, ForgeAttributeData>();
		ForgeAttributeData[] dataTable3 = _armorUpgradeCraftDic.dataTable;
		foreach (ForgeAttributeData forgeAttributeData3 in dataTable3)
		{
			_armorUpgradeCraftData.Add(forgeAttributeData3._attributeId, forgeAttributeData3);
		}
		_elementConstructionDataDictionary = new Dictionary<string, ElementConstructionData>();
		ElementConstructionData[] dataTable4 = _elementConstructionDataBase._dataTable;
		foreach (ElementConstructionData elementConstructionData in dataTable4)
		{
			_elementConstructionDataDictionary.Add(elementConstructionData._elementId, elementConstructionData);
		}
		_dragonWeaponUpgradeCraftData = new Dictionary<string, ForgeAttributeData>();
		ForgeAttributeData[] dataTable5 = _dragonWeaponUpgradeCraftDic.dataTable;
		foreach (ForgeAttributeData forgeAttributeData4 in dataTable5)
		{
			_dragonWeaponUpgradeCraftData.Add(forgeAttributeData4._attributeId, forgeAttributeData4);
		}
		_dragonArmorUpgradeCraftData = new Dictionary<string, ForgeAttributeData>();
		ForgeAttributeData[] dataTable6 = _dragonArmorUpgradeCraftDic.dataTable;
		foreach (ForgeAttributeData forgeAttributeData5 in dataTable6)
		{
			_dragonArmorUpgradeCraftData.Add(forgeAttributeData5._attributeId, forgeAttributeData5);
		}
	}

	private void Start()
	{
		GenerateAttributeParseData();
		GenerateReverseAttributeParseData();
		LoadCraftFile();
		GenerateForgeList();
	}

	private void Update()
	{
	}

	private void GenerateAttributeParseData()
	{
		_attributeParseData = new Dictionary<string, EW_HIT_PARAMS>();
		_attributeParseData["attack"] = EW_HIT_PARAMS.PHYSICAL_DAMAGE;
		_attributeParseData["fire_att"] = EW_HIT_PARAMS.FIRE_DAMAGE;
		_attributeParseData["posion_att"] = EW_HIT_PARAMS.POISON_DAMAGE;
		_attributeParseData["thunder_att"] = EW_HIT_PARAMS.THUNDER_DAMAGE;
		_attributeParseData["ice_att"] = EW_HIT_PARAMS.ICE_DAMAGE;
		_attributeParseData["crit_rate"] = EW_HIT_PARAMS.CRITICAL_STRIKE_CHANCE;
		_attributeParseData["crit_damage"] = EW_HIT_PARAMS.CRITICAL_STRIKE_DAMAGE;
		_attributeParseData["exp_add"] = EW_HIT_PARAMS.EXP_ADD;
		_attributeParseData["rage_restore"] = EW_HIT_PARAMS.RAGE_RESTORE;
		_attributeParseData["mana_restore"] = EW_HIT_PARAMS.MANA_RESTORE;
		_attributeParseData["hp_restore"] = EW_HIT_PARAMS.HP_RESTORE;
		_attributeParseData["run_speed_p"] = EW_HIT_PARAMS.RUN_SPEED_PERCENT;
		_attributeParseData["hp"] = EW_HIT_PARAMS.HITPOINT;
		_attributeParseData["mana"] = EW_HIT_PARAMS.MANAPOINT;
		_attributeParseData["fire_resist"] = EW_HIT_PARAMS.FIRE_RESIST;
		_attributeParseData["posion_resist"] = EW_HIT_PARAMS.POISON_RESIST;
		_attributeParseData["thunder_resist"] = EW_HIT_PARAMS.THUNDER_RESIST;
		_attributeParseData["ice_resist"] = EW_HIT_PARAMS.ICE_RESIST;
		_attributeParseData["def"] = EW_HIT_PARAMS.PHYSICAL_RESIST;
	}

	private void GenerateReverseAttributeParseData()
	{
		_attReverseParseData = new Dictionary<EW_HIT_PARAMS, string>();
		_attReverseParseData[EW_HIT_PARAMS.PHYSICAL_DAMAGE] = "attack";
		_attReverseParseData[EW_HIT_PARAMS.FIRE_DAMAGE] = "fire_att";
		_attReverseParseData[EW_HIT_PARAMS.POISON_DAMAGE] = "posion_att";
		_attReverseParseData[EW_HIT_PARAMS.THUNDER_DAMAGE] = "thunder_att";
		_attReverseParseData[EW_HIT_PARAMS.ICE_DAMAGE] = "ice_att";
		_attReverseParseData[EW_HIT_PARAMS.CRITICAL_STRIKE_CHANCE] = "crit_rate";
		_attReverseParseData[EW_HIT_PARAMS.CRITICAL_STRIKE_DAMAGE] = "crit_damage";
		_attReverseParseData[EW_HIT_PARAMS.EXP_ADD] = "exp_add";
		_attReverseParseData[EW_HIT_PARAMS.RAGE_RESTORE] = "rage_restore";
		_attReverseParseData[EW_HIT_PARAMS.MANA_RESTORE] = "mana_restore";
		_attReverseParseData[EW_HIT_PARAMS.HP_RESTORE] = "hp_restore";
		_attReverseParseData[EW_HIT_PARAMS.RUN_SPEED_PERCENT] = "run_speed_p";
		_attReverseParseData[EW_HIT_PARAMS.HITPOINT] = "hp";
		_attReverseParseData[EW_HIT_PARAMS.MANAPOINT] = "mana";
		_attReverseParseData[EW_HIT_PARAMS.FIRE_RESIST] = "fire_resist";
		_attReverseParseData[EW_HIT_PARAMS.POISON_RESIST] = "posion_resist";
		_attReverseParseData[EW_HIT_PARAMS.THUNDER_RESIST] = "thunder_resist";
		_attReverseParseData[EW_HIT_PARAMS.ICE_RESIST] = "ice_resist";
		_attReverseParseData[EW_HIT_PARAMS.PHYSICAL_RESIST] = "def";
	}

	public static void GetWeaponUpgradeAttRange(int weaponLevel, bool isDragon, out int min, out int max)
	{
		if (!isDragon)
		{
			GetEquipmentUpgradeAttRange(weaponLevel, _weaponCraftData, out min, out max);
		}
		else
		{
			GetEquipmentUpgradeAttRange(weaponLevel, _dragonWeaponUpgradeCraftData, out min, out max);
		}
	}

	public static void GetArmorUpgradeAttRange(int armorLevel, bool isDragon, out int min, out int max)
	{
		if (!isDragon)
		{
			GetEquipmentUpgradeAttRange(armorLevel, _armorUpgradeCraftData, out min, out max);
		}
		else
		{
			GetEquipmentUpgradeAttRange(armorLevel, _dragonArmorUpgradeCraftData, out min, out max);
		}
	}

	private static void GetEquipmentUpgradeAttRange(int level, Dictionary<string, ForgeAttributeData> dataBase, out int min, out int max)
	{
		int num = 999999;
		int num2 = 0;
		foreach (ForgeAttributeData value in dataBase.Values)
		{
			ForgeAttributeContent forgeAttributeContent = value._contentList[level - 1];
			int num3 = (int)((float)forgeAttributeContent._min * forgeAttributeContent._worth);
			int num4 = (int)((float)forgeAttributeContent._max * forgeAttributeContent._worth);
			if (num3 < num)
			{
				num = num3;
			}
			if (num4 > num2)
			{
				num2 = num4;
			}
		}
		min = num;
		max = num2;
	}

	public static EquipAttributes GenerateWeaponCraft(int itemStar, List<string> obviateList, bool isDragon)
	{
		Dictionary<string, ForgeAttributeData> dictionary = null;
		dictionary = ((!isDragon) ? _weaponCraftData : _dragonWeaponUpgradeCraftData);
		EquipAttributes equipAttributes = new EquipAttributes();
		int count = dictionary.Count;
		RollData[] array = new RollData[count];
		Dictionary<string, ForgeAttributeData>.KeyCollection keys = dictionary.Keys;
		int num = 0;
		foreach (string item in keys)
		{
			if (obviateList == null || !obviateList.Contains(item))
			{
				array[num] = new RollData();
				array[num]._value = dictionary[item]._attributeId;
				array[num]._weight = dictionary[item]._weight;
				num++;
			}
		}
		RollData rollResult = RollUtility.GetRollResult(array);
		_attStr = dictionary[rollResult._value]._displayNameId;
		equipAttributes.HitParames = ParseAttribute(rollResult._value);
		ForgeAttributeData forgeAttributeData = dictionary[rollResult._value];
		equipAttributes.HitValues = Random.Range(forgeAttributeData._contentList[itemStar - 1]._min, forgeAttributeData._contentList[itemStar - 1]._max);
		if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
		{
			equipAttributes.HitValues = forgeAttributeData._contentList[itemStar - 1]._max;
		}
		return equipAttributes;
	}

	public static EquipAttributes GenerateArmorCraft(int itemStar, List<string> obviateList)
	{
		EquipAttributes equipAttributes = new EquipAttributes();
		int count = _armorCraftData.Count;
		RollData[] array = new RollData[count];
		Dictionary<string, ForgeAttributeData>.KeyCollection keys = _armorCraftData.Keys;
		int num = 0;
		foreach (string item in keys)
		{
			if (obviateList == null || !obviateList.Contains(item))
			{
				array[num] = new RollData();
				array[num]._value = _armorCraftData[item]._attributeId;
				array[num]._weight = _armorCraftData[item]._weight;
				num++;
			}
		}
		RollData rollResult = RollUtility.GetRollResult(array);
		_attStr = _armorCraftData[rollResult._value]._displayNameId;
		equipAttributes.HitParames = ParseAttribute(rollResult._value);
		ForgeAttributeData forgeAttributeData = _armorCraftData[rollResult._value];
		equipAttributes.HitValues = Random.Range(forgeAttributeData._contentList[itemStar - 1]._min, forgeAttributeData._contentList[itemStar - 1]._max);
		if (AppManager._isStageBuild && CheatManager._EquipMaxValueEnabled)
		{
			equipAttributes.HitValues = forgeAttributeData._contentList[itemStar - 1]._max;
		}
		return equipAttributes;
	}

	public static EquipAttributes GenerateArmorUpgradeCraft(int itemStar, bool isDragon)
	{
		Dictionary<string, ForgeAttributeData> dictionary = null;
		dictionary = ((!isDragon) ? _armorUpgradeCraftData : _dragonArmorUpgradeCraftData);
		EquipAttributes equipAttributes = new EquipAttributes();
		int count = dictionary.Count;
		RollData[] array = new RollData[count];
		Dictionary<string, ForgeAttributeData>.KeyCollection keys = dictionary.Keys;
		int num = 0;
		foreach (string item in keys)
		{
			array[num] = new RollData();
			array[num]._value = dictionary[item]._attributeId;
			array[num]._weight = dictionary[item]._weight;
			num++;
		}
		RollData rollResult = RollUtility.GetRollResult(array);
		_attStr = dictionary[rollResult._value]._displayNameId;
		equipAttributes.HitParames = ParseAttribute(rollResult._value);
		ForgeAttributeData forgeAttributeData = dictionary[rollResult._value];
		equipAttributes.HitValues = Random.Range(forgeAttributeData._contentList[itemStar - 1]._min, forgeAttributeData._contentList[itemStar - 1]._max);
		return equipAttributes;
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
				EW_HIT_PARAMS type4 = ParseAttribute(weaponData._attrId1);
				equipAttList.AddParam(type4, weaponData._attrMin1, true);
			}
			if (weaponData._attrId2 != null && weaponData._attrId2 != "0")
			{
				EW_HIT_PARAMS type5 = ParseAttribute(weaponData._attrId2);
				equipAttList.AddParam(type5, weaponData._attrMin2, true);
			}
			if (weaponData._attrId3 != null && weaponData._attrId3 != "0")
			{
				EW_HIT_PARAMS type6 = ParseAttribute(weaponData._attrId3);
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
				EW_HIT_PARAMS type = ParseAttribute(armorData._attrId1);
				equipAttList.AddParam(type, armorData._attrMin1, true);
			}
			if (armorData._attrId2 != null && armorData._attrId2 != "0")
			{
				EW_HIT_PARAMS type2 = ParseAttribute(armorData._attrId2);
				equipAttList.AddParam(type2, armorData._attrMin2, true);
			}
			if (armorData._attrId3 != null && armorData._attrId3 != "0")
			{
				EW_HIT_PARAMS type3 = ParseAttribute(armorData._attrId3);
				equipAttList.AddParam(type3, armorData._attrMin3, true);
			}
			break;
		}
		}
		return equipAttList;
	}

	public static int GetStoreItemMaxValue(ItemData data)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		ItemData.ItemType itemType = ItemData.GetItemType(data);
		EquipAttList attList = GetAttList(data);
		switch (itemType)
		{
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)data;
			float hitValues2 = attList._equipAttributes[0].HitValues;
			num2 = GetWeaponBasicMax(weaponData._level, hitValues2, 0, weaponData._isDragon);
			int num6 = 0;
			EquipAttributes[] equipAttributes3 = attList._equipAttributes;
			foreach (EquipAttributes equipAttributes4 in equipAttributes3)
			{
				if (num6 == 0)
				{
					num6++;
					continue;
				}
				if (equipAttributes4.IsNature)
				{
					num3 += GetWeaponAttValue(equipAttributes4.HitParames, weaponData._level) * equipAttributes4.HitValues;
				}
				num6++;
			}
			num4 = ((!weaponData._isDragon) ? ((float)(GameManager.Instance.LateGameConst.weaponUpgradeAttValues[weaponData._level - 1] * weaponData._level)) : ((float)(GameManager.Instance.LateGameConst.dragonWeaponUpgradeAttValues[weaponData._level - 1] * weaponData._level)));
			break;
		}
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)data;
			float hitValues = attList._equipAttributes[0].HitValues;
			num2 = GetArmorBasicMax(armorData._level, hitValues, 0, armorData._isDragon);
			int num5 = 0;
			EquipAttributes[] equipAttributes = attList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				if (num5 == 0)
				{
					num5++;
					continue;
				}
				if (equipAttributes2.IsNature)
				{
					num3 += GetArmorAttValue(equipAttributes2.HitParames, armorData._level) * equipAttributes2.HitValues;
				}
				num5++;
			}
			num4 = ((!armorData._isDragon) ? ((float)(GameManager.Instance.LateGameConst.armorUpgradeAttValues[armorData._level - 1] * armorData._level)) : ((float)(GameManager.Instance.LateGameConst.dragonArmorUpgradeAttValues[armorData._level - 1] * armorData._level)));
			break;
		}
		}
		num = (float)(num2 + num3 + num4); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
		return (int)num;
	}

	public static int GetInventoryItemMaxValue(ItemInventory itemInventory)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		ItemData itemData = itemInventory.ItemData;
		EquipAttList equipAttList = itemInventory.EquipAttList;
		switch (ItemData.GetItemType(itemData))
		{
		case ItemData.ItemType.Weapon:
		{
			WeaponData weaponData = (WeaponData)itemData;
			float hitValues2 = equipAttList._equipAttributes[0].HitValues;
			num2 = GetWeaponBasicMax(weaponData._level, hitValues2, itemInventory.GetForgedTime(), weaponData._isDragon);
			int num6 = 0;
			EquipAttributes[] equipAttributes3 = equipAttList._equipAttributes;
			foreach (EquipAttributes equipAttributes4 in equipAttributes3)
			{
				if (num6 == 0)
				{
					num6++;
					continue;
				}
				if (equipAttributes4.IsNature)
				{
					num3 += GetWeaponAttValue(equipAttributes4.HitParames, weaponData._level) * equipAttributes4.HitValues;
				}
				num6++;
			}
			num4 = ((!weaponData._isDragon) ? ((float)(GameManager.Instance.LateGameConst.weaponUpgradeAttValues[weaponData._level - 1] * weaponData._level)) : ((float)(GameManager.Instance.LateGameConst.dragonWeaponUpgradeAttValues[weaponData._level - 1] * weaponData._level)));
			break;
		}
		case ItemData.ItemType.Armor:
		{
			ArmorData armorData = (ArmorData)itemData;
			float hitValues = equipAttList._equipAttributes[0].HitValues;
			num2 = GetArmorBasicMax(armorData._level, hitValues, itemInventory.GetForgedTime(), armorData._isDragon);
			int num5 = 0;
			EquipAttributes[] equipAttributes = equipAttList._equipAttributes;
			foreach (EquipAttributes equipAttributes2 in equipAttributes)
			{
				if (num5 == 0)
				{
					num5++;
					continue;
				}
				if (equipAttributes2.IsNature)
				{
					num3 += GetArmorAttValue(equipAttributes2.HitParames, armorData._level) * equipAttributes2.HitValues;
				}
				num5++;
			}
			num4 = ((!armorData._isDragon) ? ((float)(GameManager.Instance.LateGameConst.armorUpgradeAttValues[armorData._level - 1] * armorData._level)) : ((float)(GameManager.Instance.LateGameConst.dragonArmorUpgradeAttValues[armorData._level - 1] * armorData._level)));
			break;
		}
		}
		num = (float)(num2 + num3 + num4); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
		return (int)num;
	}

	public static float GetWeaponBasicMax(int weaponLevel, float attNow, int forgedTime, bool isDragon)
	{
		float num = 0f;
		num = attNow;
		for (int i = forgedTime; i < weaponLevel + 2; i++)
		{
			num = num * (1f + GetForgeEffect(i + 1, true, isDragon)) + GetForgeExtraAttack(i + 1, true, isDragon);
		}
		return num;
	}

	public static float GetArmorBasicMax(int armorLevel, float defNow, int forgedTime, bool isDragon)
	{
		float num = 0f;
		num = defNow;
		for (int i = forgedTime; i < armorLevel + 2; i++)
		{
			num = num * (1f + GetForgeEffect(i + 1, false, isDragon)) + GetForgeExtraAttack(i + 1, false, isDragon);
		}
		return num;
	}

	public static EW_HIT_PARAMS ParseAttribute(string attribute)
	{
		if (attribute == null)
		{
			Logger.logError(LOG_TYPE.AttributeForge, "null name attribute");
		}
		return _attributeParseData[attribute];
	}

	public static string ReverseParseAttribute(EW_HIT_PARAMS param)
	{
		return _attReverseParseData[param];
	}

	public static float GetWeaponAttValue(EW_HIT_PARAMS param, int level)
	{
		string key = ReverseParseAttribute(param);
		return _weaponCraftData[key]._contentList[level - 1]._worth;
	}

	public static bool IsWeaponAttrDataValid(EquipAttributes attr, int level, bool isDragon)
	{
		int num = (int)attr.HitValues;
		string text = ReverseParseAttribute(attr.HitParames);
		int max = _weaponCraftData[text]._contentList[level - 1]._max;
		if (isDragon)
		{
			max = _dragonWeaponUpgradeCraftData[text]._contentList[level - 1]._max;
		}
		if ((num < 0 || num > max || 1 == 0) && ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole(string.Format("==> weapon attr data[{0}] level[{1}] is invalid ! Curr Value[{2}] , Max Value[{3}]", text, level, num, max), EW_OUTPUT_TYPE.DATA_VALIDATION);
		}
		return num >= 0 && num <= max;
	}

	public static float GetArmorAttValue(EW_HIT_PARAMS param, int level)
	{
		string key = ReverseParseAttribute(param);
		return _armorCraftData[key]._contentList[level - 1]._worth;
	}

	public static bool IsArmorAttrDataValid(EquipAttributes attr, int level, bool isDragon)
	{
		int num = (int)attr.HitValues;
		string text = ReverseParseAttribute(attr.HitParames);
		int max = _armorUpgradeCraftData[text]._contentList[level - 1]._max;
		if (isDragon)
		{
			max = _dragonArmorUpgradeCraftData[text]._contentList[level - 1]._max;
		}
		bool flag = ((num >= 0 && num <= max) ? true : false);
		if (!flag && ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole(string.Format("==> armor attr data[{0}] level[{1}]  is invalid ! Curr Value[{2}] , Max Value[{3}]", text, level, num, max), EW_OUTPUT_TYPE.DATA_VALIDATION);
		}
		return flag;
	}

	public static ForgeCostData GetForgeCost(int forgeTime, bool isWeapon)
	{
		if (isWeapon)
		{
			if (forgeTime - 1 < _forgeCostDataList.Length && forgeTime > 0)
			{
				return _forgeCostDataList[forgeTime - 1];
			}
			return null;
		}
		if (forgeTime - 1 < _armorForgeCostDataList.Length && forgeTime > 0)
		{
			return _armorForgeCostDataList[forgeTime - 1];
		}
		return null;
	}

	public static float GetForgeEffect(int level, bool isWeapon, bool isDragon)
	{
		if (isWeapon)
		{
			if (!isDragon)
			{
				if (level - 1 < _forgeEffectDataList.Length && level > 0)
				{
					return _forgeEffectDataList[level - 1]._basicEffect;
				}
				return 0f;
			}
			if (level - 1 < _dragonForgeEffectDataList.Length && level > 0)
			{
				return _dragonForgeEffectDataList[level - 1]._basicEffect;
			}
			return 0f;
		}
		if (!isDragon)
		{
			if (level - 1 < _armorForgeEffectDataList.Length && level > 0)
			{
				return _armorForgeEffectDataList[level - 1]._basicEffect;
			}
			return 0f;
		}
		if (level - 1 < _dragonArmorForgeEffectDataList.Length && level > 0)
		{
			return _dragonArmorForgeEffectDataList[level - 1]._basicEffect;
		}
		return 0f;
	}

	public static float GetForgeExtraAttack(int level, bool isWeapon, bool isDragon)
	{
		if (isWeapon)
		{
			if (!isDragon)
			{
				if (level - 1 < _forgeEffectDataList.Length && level > 0)
				{
					return _forgeEffectDataList[level - 1]._extraAttack;
				}
				return 0f;
			}
			if (level - 1 < _dragonForgeEffectDataList.Length && level > 0)
			{
				return _dragonForgeEffectDataList[level - 1]._extraAttack;
			}
			return 0f;
		}
		if (!isDragon)
		{
			if (level - 1 < _armorForgeEffectDataList.Length && level > 0)
			{
				return _armorForgeEffectDataList[level - 1]._extraAttack;
			}
			return 0f;
		}
		if (level - 1 < _dragonArmorForgeEffectDataList.Length && level > 0)
		{
			return _dragonArmorForgeEffectDataList[level - 1]._extraAttack;
		}
		return 0f;
	}

	public static bool GetForgeHasNewAttribute(int level, bool isWeapon, bool isDragon)
	{
		if (isWeapon)
		{
			if (!isDragon)
			{
				if (level - 1 < _forgeEffectDataList.Length && level > 0)
				{
					return _forgeEffectDataList[level - 1]._hasNewAttribute;
				}
				return false;
			}
			if (level - 1 < _dragonForgeEffectDataList.Length && level > 0)
			{
				return _dragonForgeEffectDataList[level - 1]._hasNewAttribute;
			}
			return false;
		}
		if (!isDragon)
		{
			if (level - 1 < _armorForgeEffectDataList.Length && level > 0)
			{
				return _armorForgeEffectDataList[level - 1]._hasNewAttribute;
			}
			return false;
		}
		if (level - 1 < _dragonArmorForgeEffectDataList.Length && level > 0)
		{
			return _dragonArmorForgeEffectDataList[level - 1]._hasNewAttribute;
		}
		return false;
	}

	public static string GetWeaponAttName(string id)
	{
		return _weaponCraftData[id]._displayNameId;
	}

	public static string GetArmorAttName(string id)
	{
		return _armorCraftData[id]._displayNameId;
	}

	public static ElementConstructionData GetElementConstructionData(string elementId)
	{
		ElementConstructionData result = null;
		if (_elementConstructionDataDictionary.ContainsKey(elementId))
		{
			result = _elementConstructionDataDictionary[elementId];
		}
		return result;
	}
}
