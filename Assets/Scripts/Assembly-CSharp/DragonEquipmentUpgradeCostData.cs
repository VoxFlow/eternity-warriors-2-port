using System;

[Serializable]
public class DragonEquipmentUpgradeCostData
{
	public int _elementLevel;

	public int _elementCost;

	public float _successRate;

	public Cost _price;

	public int ElementCost
	{
		get
		{
			return _elementCost;
		}
	}

	public float SuccessRate
	{
		get
		{
			return _successRate;
		}
	}

	public Cost Price
	{
		get
		{
			return _price;
		}
	}
}
