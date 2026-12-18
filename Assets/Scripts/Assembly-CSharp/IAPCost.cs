using System;

[Serializable]
public class IAPCost
{
	public string _iapId;

	public string _iapIdAndroid;

	private string _symbol = "$";

	private float _cost;

	public string _name;

	public string _description;

	public int _bonusAdd;

	public int _hcCount;

	public int _scCount;

	public string IapId
	{
		get
		{
			return _iapId;
		}
	}

	public string IapIdAndroid
	{
		get
		{
			return _iapIdAndroid;
		}
	}

	public float Cost
	{
		get
		{
			return _cost;
		}
		set
		{
			_cost = value;
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string Symbol
	{
		get
		{
			return _symbol;
		}
		set
		{
			_symbol = value;
		}
	}

	public bool IsValid()
	{
		return !string.IsNullOrEmpty(_iapId) || !string.IsNullOrEmpty(_iapIdAndroid);
	}
}
