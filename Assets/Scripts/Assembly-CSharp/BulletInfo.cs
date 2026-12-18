using System;
using UnityEngine;

[Serializable]
public class BulletInfo
{
	public GameObject _bullet;

	[Anchor]
	public Transform[] _firePort;

	public bool _useDefalutBulletInfo;

	public EW_HIT_TYPE _hitType;

	public float _hitEffectTime;

	public float _damage;

	public float _damagePercentFromOwner;

	public float _damageTotalScale;

	public EW_HIT_DAMAGE_TYPE_INDEX_TABLE _damageType;

	public BulletRangeAttack[] _bulletRangeAttack;

	public EW_HIT_DOT_TYPE_SET _dotType;

	public float _dotChance;

	public float _dotTime;

	public float _dotValueTotal;

	public bool _canPenetrate;

	public int _maxHitPerTime;

	public int _maxHitTotal;

	public float _finalSpeed;

	public float _currentSpeed;

	public float _accelPerSec;

	public float _lifTime;

	public float _gScale;

	public bool _boomAtDead;

	public bool _boomAtHit;

	public bool _useFirePortAngle;

	public bool _isEmitter;

	public int _emitterIndex;

	[HideInInspector]
	public int _fireIntervalMS;
}
