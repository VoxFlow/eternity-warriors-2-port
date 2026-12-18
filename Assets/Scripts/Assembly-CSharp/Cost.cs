using System;

[Serializable]
public class Cost
{
	public enum CheckResult
	{
		Success = 0,
		FailedSoftCurrency = 1,
		FailedHardCurrency = 2
	}

	public int _softCurrency;

	public int _hardCurrency;

	public int HardCurrency
	{
		get
		{
			return _hardCurrency;
		}
		set
		{
			_hardCurrency = value;
		}
	}

	public int SoftCurrency
	{
		get
		{
			return _softCurrency;
		}
		set
		{
			_softCurrency = value;
		}
	}

	public Cost()
	{
	}

	public Cost(Cost c)
	{
		_softCurrency = c._softCurrency;
		_hardCurrency = c._hardCurrency;
	}

	public void Add(Cost cost)
	{
		_softCurrency += cost.SoftCurrency;
		_hardCurrency += cost.HardCurrency;
	}

	public static Cost operator +(Cost c1, Cost c2)
	{
		c1.Add(c2);
		return c1;
	}
}
