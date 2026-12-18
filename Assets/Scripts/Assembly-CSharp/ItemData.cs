using System;
using UnityEngine;

[Serializable]
public class ItemData : ScriptableObject
{
	public enum ItemType
	{
		Weapon = 0,
		Armor = 1,
		Drug = 2,
		Element = 3,
		NONE = 4
	}

	public string _nameId;

	public int _type;

	public int _class;

	public int _id;

	public int _level;

	public string _displayName;

	[Late]
	public GameObject _picPrefab;

	[HideInInspector]
	public string _picPrefabId;

	[Late]
	public GameObject _maskPrefab;

	[HideInInspector]
	public string _maskPrefabId;

	public Color _maskColor;

	[Late]
	public GameObject _instancePrefab;

	[HideInInspector]
	public string _instancePrefabId;

	[Late]
	public GameObject _dropPrefab;

	[HideInInspector]
	public string _dropPrefabId;

	public string _description;

	public int _buyPrice;

	public float _sellPrice;

	public int _buyPriceHc;

	public GameObject PicPrefab
	{
		get
		{
			if (_picPrefab != null)
			{
				return _picPrefab;
			}
			_picPrefab = AssetId.Resolve(_picPrefab, _picPrefabId);
			return _picPrefab;
		}
	}

	public GameObject MaskPrefab
	{
		get
		{
			if (_maskPrefab != null)
			{
				return _maskPrefab;
			}
			_maskPrefab = AssetId.Resolve(_maskPrefab, _maskPrefabId);
			return _maskPrefab;
		}
	}

	public GameObject InstancePrefab
	{
		get
		{
			if (_instancePrefab != null)
			{
				return _instancePrefab;
			}
			_instancePrefab = AssetId.Resolve(_instancePrefab, _instancePrefabId);
			return _instancePrefab;
		}
	}

	public GameObject DropPrefab
	{
		get
		{
			if (_dropPrefab != null)
			{
				return _dropPrefab;
			}
			_dropPrefab = AssetId.Resolve(_dropPrefab, _dropPrefabId);
			return _dropPrefab;
		}
	}

	public virtual bool Validate()
	{
		if (string.IsNullOrEmpty(_nameId))
		{
			return false;
		}
		if (_nameId.Contains(" "))
		{
			return false;
		}
		return true;
	}

	public static ItemType GetItemType(ItemData item)
	{
		if (item is ArmorData)
		{
			return ItemType.Armor;
		}
		if (item is WeaponData)
		{
			return ItemType.Weapon;
		}
		if (item is DrugData)
		{
			return ItemType.Drug;
		}
		if (item is ElementData)
		{
			return ItemType.Element;
		}
		return ItemType.NONE;
	}

	public virtual int GetMaxValueValidation()
	{
		ItemType itemType = GetItemType(this);
		if (itemType != ItemType.Armor || itemType != ItemType.Weapon)
		{
			Debug.LogError("Error Call this function! This function only use for weapon and armor validation !!!");
		}
		return 0;
	}
}
