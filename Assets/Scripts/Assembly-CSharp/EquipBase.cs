public class EquipBase : IObjectEW
{
	protected float[] _hit_Params;

	protected ActionController _owner;

	public EW_HIT_DAMAGE_TYPE _baseDamageType;

	public EW_HIT_DEFENCE_TYPE _baseDefenceType;

	public float _baseValue;

	public EquipAttList _attributeList;

	public ActionController Owner
	{
		get
		{
			return _owner;
		}
		set
		{
			_owner = value;
		}
	}

	public float BaseValue
	{
		get
		{
			return _baseValue;
		}
		set
		{
			_baseValue = value;
		}
	}

	public float[] Hit_Params_equip
	{
		get
		{
			return _hit_Params;
		}
	}

	public virtual void Init()
	{
	}

	protected void CountEquipParams()
	{
		for (int i = 0; i < _attributeList._equipAttributes.Length; i++)
		{
			Hit_Params_equip[(int)_attributeList._equipAttributes[i].HitParames] += _attributeList._equipAttributes[i].HitValues;
		}
	}

	public virtual void AddToTarget(ref float[] target, ref float baseValue)
	{
	}
}
