using UnityEngine;

public class HIT_CoreBase : IObjectEW
{
	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_HIT_CORE;
	}

	public virtual bool BeBaseDamage()
	{
		return false;
	}

	public virtual void CountHit()
	{
	}

	public virtual void SetValue(float pValue)
	{
	}

	public virtual float GetDamage()
	{
		return 0f;
	}

	public virtual float GetDot(HIT_DotSys[] hds)
	{
		return 0f;
	}

	public virtual void GetDot(ref HIT_DotSys hds)
	{
	}

	public virtual void RefreshState(float[] hps, HIT_DotSys[] hdsToSelf, HIT_DotSys[] hdsToTarget, float baseDamage, EW_HIT_DAMAGE_TYPE edt, float baseDefnece, EW_HIT_DEFENCE_TYPE eddt)
	{
	}

	public virtual bool HasHitEffect()
	{
		return false;
	}

	public virtual void PlayHitEffect(int idx, ref Vector3 point)
	{
	}

	public virtual EW_HIT_DAMAGE_TYPE GetDamageType()
	{
		return EW_HIT_DAMAGE_TYPE.PHYSICAL;
	}
}
