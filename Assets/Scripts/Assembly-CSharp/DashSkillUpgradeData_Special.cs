using System;

[Serializable]
public class DashSkillUpgradeData_Special
{
	public int _skill_attr_lv;

	public int[] _clipSeq;

	public EW_HIT_DOT_TYPE_SET _dotType = EW_HIT_DOT_TYPE_SET.UNVALID;

	public float _dot_value;

	public float _dot_percent;

	public float _dot_time;
}
