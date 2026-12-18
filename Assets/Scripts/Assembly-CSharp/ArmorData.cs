using System;

[Serializable]
public class ArmorData : ItemData
{
	public int _enableLevel;

	public int _rareColor;

	public int _basicDefMin;

	public int _basicDefMax;

	public string _attrId1;

	public int _attrMin1;

	public int _attrMax1;

	public string _attrId2;

	public int _attrMin2;

	public int _attrMax2;

	public string _attrId3;

	public int _attrMin3;

	public int _attrMax3;

	public float _randomRate1;

	public float _randomRate2;

	public float _randomRate3;

	public bool _isDragon;

	public int _maxValueValidation;

	public override int GetMaxValueValidation()
	{
		return _maxValueValidation;
	}
}
