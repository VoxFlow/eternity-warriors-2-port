using System;
using UnityEngine;

[Serializable]
public class BulletRangeAttack
{
	public float _fireRange;

	public EW_HIT_TYPE _rangeHitType;

	public float _rangeDamage;

	public EW_HIT_DAMAGE_TYPE_INDEX_TABLE _rangeDamageType;

	public Transform _transform;
}
