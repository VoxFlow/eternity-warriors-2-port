using System;

[Serializable]
public class Level
{
	public int _requiredXP;

	public int _additionalStatPoints;

	public int RequiredXP
	{
		get
		{
			return _requiredXP;
		}
	}

	public int AdditionalStatPoints
	{
		get
		{
			return _additionalStatPoints;
		}
	}
}
