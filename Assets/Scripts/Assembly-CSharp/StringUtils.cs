using System.Collections.Generic;

public static class StringUtils
{
	public static string GetEquipmentForgeStr(ItemData data, EquipAttList attList)
	{
		return GetEquipmentForgeStr(data._level, attList);
	}

	public static string GetEquipmentForgeStr(int level, EquipAttList attList)
	{
		string text = string.Empty;
		int num = 0;
		int num2 = 0;
		EquipAttributes[] equipAttributes = attList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (num2 == 0)
			{
				num2++;
				continue;
			}
			if (!equipAttributes2.IsNature)
			{
				text = ((!(equipAttributes2.HitValues > 0.001f)) ? (text + ParseHitParamToIconStr(EW_HIT_PARAMS.PHYSICAL_DAMAGE)) : (text + ParseHitParamToIconStr(equipAttributes2.HitParames)));
				num++;
			}
			else
			{
				text += ParseHitParamToIconStr(equipAttributes2.HitParames);
			}
			num2++;
		}
		int num3 = level + 2 - num;
		for (int j = 0; j < num3; j++)
		{
			text += "0";
		}
		return text;
	}

	public static string GetArmorAttributeStr(int level, EquipAttList attList)
	{
		string text = string.Empty;
		int num = 0;
		int num2 = 0;
		EquipAttributes[] equipAttributes = attList._equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if (num2 == 0)
			{
				num2++;
				continue;
			}
			if (!equipAttributes2.IsNature)
			{
				text = ((!(equipAttributes2.HitValues > 0.001f)) ? (text + ParseHitParamToIconStr(EW_HIT_PARAMS.PHYSICAL_RESIST)) : (text + ParseHitParamToIconStr(equipAttributes2.HitParames)));
				num++;
			}
			else
			{
				text += ParseHitParamToIconStr(equipAttributes2.HitParames);
			}
			num2++;
		}
		int num3 = level + 2 - num;
		for (int j = 0; j < num3; j++)
		{
			text += "0";
		}
		return text;
	}

	public static string ParseHitParamToIconStr(EW_HIT_PARAMS param)
	{
		string result = string.Empty;
		switch (param)
		{
		case EW_HIT_PARAMS.ICE_RESIST:
		case EW_HIT_PARAMS.ICE_DAMAGE:
			result = "1";
			break;
		case EW_HIT_PARAMS.FIRE_RESIST:
		case EW_HIT_PARAMS.FIRE_DAMAGE:
			result = "2";
			break;
		case EW_HIT_PARAMS.THUNDER_RESIST:
		case EW_HIT_PARAMS.THUNDER_DAMAGE:
			result = "3";
			break;
		case EW_HIT_PARAMS.POISON_RESIST:
		case EW_HIT_PARAMS.POISON_DAMAGE:
			result = "4";
			break;
		case EW_HIT_PARAMS.PHYSICAL_DAMAGE:
			result = "5";
			break;
		case EW_HIT_PARAMS.CRITICAL_STRIKE_CHANCE:
			result = "6";
			break;
		case EW_HIT_PARAMS.CRITICAL_STRIKE_DAMAGE:
			result = "7";
			break;
		case EW_HIT_PARAMS.PHYSICAL_RESIST:
			result = "8";
			break;
		case EW_HIT_PARAMS.HITPOINT:
			result = "9";
			break;
		}
		return result;
	}

	public static string GetSplitNumberString(int number)
	{
		if (number < 1000)
		{
			return number.ToString();
		}
		string text = string.Empty;
		while (number / 1000 > 0)
		{
			int num = number % 1000;
			string text2 = string.Empty;
			if (num < 10)
			{
				text2 += "00";
			}
			else if (num < 100)
			{
				text2 += "0";
			}
			text2 += num;
			text = "," + text2 + text;
			number /= 1000;
		}
		if (number > 0)
		{
			text = number + text;
		}
		return text;
	}

	public static string ToJsonStrFromDictionary(Dictionary<string, string> dic)
	{
		string text = "{";
		int num = 0;
		int count = dic.Keys.Count;
		foreach (string key in dic.Keys)
		{
			num++;
			string text2 = text;
			text = text2 + '"' + key + '"' + ":";
			text2 = text;
			text = text2 + '"' + dic[key] + '"';
			if (num <= count)
			{
				text += ",";
			}
		}
		return text + "}";
	}
}
