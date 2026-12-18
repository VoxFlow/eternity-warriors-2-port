public class Defender : EquipBase
{
	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_ARMOR;
	}

	public override void Init()
	{
		_hit_Params = new float[39];
		_baseValue = _attributeList._equipAttributes[0].HitValues;
		CountEquipParams();
	}

	public override void AddToTarget(ref float[] target, ref float baseDefence)
	{
		Init();
		for (int i = 0; i < 39; i++)
		{
			target[i] += _hit_Params[i];
		}
		baseDefence += base.BaseValue;
	}
}
