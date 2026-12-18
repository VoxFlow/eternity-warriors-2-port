using UnityEngine;

public class HIT_DamageDirectly : HIT_CoreBase
{
	public string ID;

	public int _IDCode;

	public EW_HIT_DAMAGE_TYPE _damageType = EW_HIT_DAMAGE_TYPE.PHYSICAL;

	public float _damage;

	public float _defence;

	public GameObject[] _hitEffect;

	protected override void Awake()
	{
		base.Awake();
		_IDCode = ID.GetHashCode();
	}

	public override void CountHit()
	{
	}

	public override void SetValue(float pValue)
	{
		_damage = pValue;
	}

	public override float GetDamage()
	{
		return _damage;
	}

	public override EW_HIT_DAMAGE_TYPE GetDamageType()
	{
		return _damageType;
	}

	public override void RefreshState(float[] hps, HIT_DotSys[] hdsToSelf, HIT_DotSys[] hdsToTarget, float baseDamage, EW_HIT_DAMAGE_TYPE edt, float baseDefnece, EW_HIT_DEFENCE_TYPE eddt)
	{
		hps[(int)_damageType] += _damage;
	}

	public override bool HasHitEffect()
	{
		return true;
	}

	public override bool BeBaseDamage()
	{
		if (_IDCode == EW_CONST.BASE_DAMAGE_CODE)
		{
			return true;
		}
		return false;
	}

	public override void PlayHitEffect(int idx, ref Vector3 point)
	{
		ParticlePlayer pp = null;
		ParticleManager.Instance.InitPlayer(_hitEffect[idx], -1f, ref point, out pp);
		if (pp != null)
		{
			pp.Play();
		}
	}
}
