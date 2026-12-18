using System;
using UnityEngine;

[Serializable]
public class StoreData
{
	public string _id;

	public string _displayName;

	public int _order;

	public bool _visibleOnStore = true;

	public bool _visibleOnMiniStore = true;

	public string _visibleStartTime;

	public string _visibleEndTime;

	public bool _notHidenByItemPower;

	public int _visibleLevel;

	public bool _sugestedItem;

	public bool _isNew;

	public float _saleOff;

	public string _saleStartTime;

	public string _saleEndTime;

	public string _category;

	public Requirement _requirement;

	public GameObject _promoBadge0;

	public GameObject _promoBadge1;

	public Cost _buyCost;

	public Cost _saleOffBuyCost;

	public Cost _sellCost;

	public bool _isIap;

	public bool _isJustOneTimeRecommendIap;

	public string _justOneTimeRecommendIapDuration;

	public IAPCost _iapCost;

	public IAPCost _saleOffIapCost;

	public ItemPack[] _items;

	public GameObject _storeIcon;

	public string _iconGUID;

	public GameObject StoreIcon
	{
		get
		{
			if (_storeIcon != null)
			{
				return _storeIcon;
			}
			_storeIcon = AssetId.Resolve(_storeIcon, _iconGUID.Substring(0, 8));
			if (_storeIcon == null)
			{
				_visibleOnStore = false;
				Logger.log(LOG_TYPE.StoreData, "==== error: icon not found for Guid = " + _iconGUID + " Name = " + _displayName + ". Disabled in store.");
			}
			return _storeIcon;
		}
	}

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public ItemPack[] Items
	{
		get
		{
			return _items;
		}
	}

	public int Order
	{
		get
		{
			return _order;
		}
	}

	public bool VisibleOnStore
	{
		get
		{
			return _visibleOnStore;
		}
	}

	public bool VisibleOnMiniStore
	{
		get
		{
			return _visibleOnMiniStore;
		}
	}

	public bool SugestedItem
	{
		get
		{
			return _sugestedItem;
		}
	}

	public string Category
	{
		get
		{
			return _category;
		}
	}

	public GameObject PromoBadge0
	{
		get
		{
			return _promoBadge0;
		}
	}

	public GameObject PromoBadge1
	{
		get
		{
			return _promoBadge1;
		}
	}

	public Requirement Requirement
	{
		get
		{
			return _requirement;
		}
	}

	public Cost BuyCost
	{
		get
		{
			return _buyCost;
		}
	}

	public Cost SellCost
	{
		get
		{
			return _sellCost;
		}
	}

	public IAPCost IapCost
	{
		get
		{
			return _iapCost;
		}
		set
		{
			_iapCost = value;
		}
	}

	public IAPCost SaleOffIapCost
	{
		get
		{
			return _saleOffIapCost;
		}
	}

	public void copy(StoreData sd)
	{
		_id = sd._id;
		_displayName = sd._displayName;
		_order = sd._order;
		_visibleOnStore = sd._visibleOnStore;
		_visibleOnMiniStore = sd._visibleOnMiniStore;
		_visibleStartTime = sd._visibleStartTime;
		_visibleEndTime = sd._visibleEndTime;
		_notHidenByItemPower = sd._notHidenByItemPower;
		_visibleLevel = sd._visibleLevel;
		_sugestedItem = sd._sugestedItem;
		_isNew = sd._isNew;
		_saleOff = sd._saleOff;
		_saleStartTime = sd._saleStartTime;
		_saleEndTime = sd._saleEndTime;
		_category = sd._category;
		_requirement = sd._requirement;
		_promoBadge0 = sd._promoBadge0;
		_promoBadge1 = sd._promoBadge1;
		_buyCost = new Cost(sd._buyCost);
		_saleOffBuyCost = new Cost(sd._saleOffBuyCost);
		_sellCost = new Cost(sd._sellCost);
		_isIap = sd._isIap;
		_isJustOneTimeRecommendIap = sd._isJustOneTimeRecommendIap;
		_justOneTimeRecommendIapDuration = sd._justOneTimeRecommendIapDuration;
		_iapCost = sd._iapCost;
		_saleOffIapCost = sd._saleOffIapCost;
		_items = sd._items;
		_storeIcon = null;
		_iconGUID = sd._iconGUID;
	}

	public bool Validate()
	{
		if (string.IsNullOrEmpty(_id))
		{
			return false;
		}
		if (_id.Contains(" "))
		{
			return false;
		}
		return true;
	}
}
