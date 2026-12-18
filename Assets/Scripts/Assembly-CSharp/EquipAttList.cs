using System;
using UnityEngine;

[Serializable]
public class EquipAttList : ScriptableObject
{
	public EquipAttributes[] _equipAttributes = new EquipAttributes[0];

	public int GetAttCount()
	{
		int num = 0;
		EquipAttributes[] equipAttributes = _equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			if ((int)equipAttributes2.HitValues > 0)
			{
				num++;
			}
		}
		if (num > 1)
		{
			return num - 1;
		}
		return 0;
	}

	public void AddParam(string type, float paramValue, bool isNature)
	{
		if (type == null || type.Equals(string.Empty))
		{
			return;
		}
		object obj = null;
		try
		{
			obj = Enum.Parse(typeof(EW_HIT_PARAMS), type);
		}
		catch
		{
			Debug.LogError("EquipAttList->AddParam: " + type + " " + paramValue);
			return;
		}
		if (obj != null)
		{
			EW_HIT_PARAMS hitParames = (EW_HIT_PARAMS)(int)obj;
			EquipAttributes equipAttributes = new EquipAttributes();
			equipAttributes.HitParames = hitParames;
			equipAttributes.HitValues = paramValue;
			equipAttributes.IsNature = isNature;
			int num = _equipAttributes.Length;
			EquipAttributes[] array = new EquipAttributes[num + 1];
			for (int i = 0; i < num; i++)
			{
				array[i] = new EquipAttributes();
				array[i].HitParames = _equipAttributes[i].HitParames;
				array[i].HitValues = _equipAttributes[i].HitValues;
				array[i].IsNature = _equipAttributes[i].IsNature;
			}
			array[num] = equipAttributes;
			_equipAttributes = array;
		}
	}

	public void AddParam(EW_HIT_PARAMS type, float paramValue, bool isNature)
	{
		EquipAttributes equipAttributes = new EquipAttributes();
		equipAttributes.HitParames = type;
		equipAttributes.HitValues = paramValue;
		equipAttributes.IsNature = isNature;
		int num = _equipAttributes.Length;
		EquipAttributes[] array = new EquipAttributes[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = new EquipAttributes();
			array[i].HitParames = _equipAttributes[i].HitParames;
			array[i].HitValues = _equipAttributes[i].HitValues;
			array[i].IsNature = _equipAttributes[i].IsNature;
		}
		array[num] = equipAttributes;
		_equipAttributes = array;
	}

	public void Save(SaveObject saveObject, SaveDocument document)
	{
		SaveArray saveArray = new SaveArray();
		EquipAttributes[] equipAttributes = _equipAttributes;
		foreach (EquipAttributes equipAttributes2 in equipAttributes)
		{
			SaveObject saveObject2 = new SaveObject();
			saveObject2["HitParam"] = equipAttributes2.HitParames.ToString();
			saveObject2["HitValue"] = equipAttributes2.HitValues;
			saveObject2["IsNature"] = equipAttributes2.IsNature;
			saveArray.Add(saveObject2);
		}
		saveObject["AttList_length"] = _equipAttributes.Length;
		saveObject["AttList"] = saveArray;
	}

	public void Load(SaveObject saveObject, SaveDocument document)
	{
		int num = (int)saveObject["AttList_length"];
		SaveArray saveArray = (SaveArray)saveObject["AttList"];
		_equipAttributes = new EquipAttributes[num];
		int num2 = 0;
		foreach (SaveObject item in saveArray)
		{
			_equipAttributes[num2] = new EquipAttributes();
			string text = (string)item["HitParam"];
			if (text.Contains("POSION"))
			{
				text = text.Replace("POSION", "POISON");
			}
			_equipAttributes[num2].HitParames = (EW_HIT_PARAMS)(int)Enum.Parse(typeof(EW_HIT_PARAMS), text);
			_equipAttributes[num2].HitValues = (float)item["HitValue"];
			_equipAttributes[num2].IsNature = (bool)item["IsNature"];
			num2++;
		}
	}
}
