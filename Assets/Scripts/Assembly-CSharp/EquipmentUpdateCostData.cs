using System;

[Serializable]
public class EquipmentUpdateCostData
{
	public int _level;

	public int _colorIndex;

	public Cost[] _price;

	public int ColorIndex
	{
		get
		{
			return _colorIndex;
		}
	}

	public int Level
	{
		get
		{
			return _level;
		}
	}

	public Cost[] Price
	{
		get
		{
			return _price;
		}
	}
}
