using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AttackBase : IObjectEW
{
	private EW_HIT_DAMAGE_TYPE _baseDamageType;

	private EW_HIT_DEFENCE_TYPE _baseDefenceType;

	public Material _bladeSlide;

	public Material _pawSlide;

	public int _currentLvl = 3;

	public int _maxLvl;

	public int _startPoint;

	public int _attackWeight = 50;

	public float _attackDistance;

	public float _attackDistanceMin;

	public float _attackDistanceMax;

	public string[] _aniClipName;

	public float[] _paramsScale;

	public int[] _attackSequence;

	public GameObject[] _particleEffect;

	public Transform[] _particleAnchor;

	public bool[] _particleIsFollowTransform;

	public EW_HIT_TYPE[] _attackType;

	public float _fireRange;

	public Transform _fireTransform;

	public EW_HIT_TYPE _fireRangeType;

	public float _SpecialEffectTime;

	public int[] _bulletInfo;

	public BulletArray _bulletArray;

	private int _currentPoint;

	public DamageSetEnabled[] _damageSetEnabled;

	[HideInInspector]
	public int[] _aniCode;

	[HideInInspector]
	public int DamageSet
	{
		get
		{
			if (_damageSetEnabled != null && CurrentPoint < _damageSetEnabled.Length && CurrentPoint >= 0)
			{
				return _damageSetEnabled[CurrentPoint]._damageSet;
			}
			return 2;
		}
	}

	public int CurrentPoint
	{
		get
		{
			if (_currentPoint >= _currentLvl)
			{
				_currentPoint = _startPoint;
			}
			return _currentPoint;
		}
	}

	public int StartPoint
	{
		get
		{
			return _startPoint;
		}
	}

	public bool CurrentAttackBeRange
	{
		get
		{
			return _bulletArray != null && _bulletInfo.Length != 0 && _currentPoint < _bulletInfo.Length && _currentPoint >= 0 && _bulletInfo[_currentPoint] >= 0;
		}
	}

	public int CurrentBulletID
	{
		get
		{
			if (CurrentAttackBeRange)
			{
				return _bulletInfo[_currentPoint];
			}
			return -1;
		}
	}

	public string AniName
	{
		get
		{
			return _aniClipName[_attackSequence[_currentPoint] - 1];
		}
	}

	public int AniCodeIdx
	{
		get
		{
			if (_currentPoint < 0)
			{
				return _attackSequence[0] - 1;
			}
			return _attackSequence[_currentPoint] - 1;
		}
	}

	public EW_HIT_TYPE CurrentAttackType
	{
		get
		{
			if (_attackType == null || _attackType.Length == 0)
			{
				return EW_HIT_TYPE.NORMAL;
			}
			return _attackType[AniCodeIdx];
		}
	}

	public GameObject CurrentParticleEffect
	{
		get
		{
			if (_particleEffect == null || _particleEffect.Length == 0)
			{
				return null;
			}
			return _particleEffect[AniCodeIdx];
		}
	}

	public Transform CurrentParticleAnchor
	{
		get
		{
			if (_particleAnchor == null || _particleAnchor.Length == 0)
			{
				return null;
			}
			return _particleAnchor[AniCodeIdx];
		}
	}

	public bool CurrentParticleIsFollowTransform
	{
		get
		{
			if (_particleIsFollowTransform == null || _particleIsFollowTransform.Length == 0)
			{
				return false;
			}
			return _particleIsFollowTransform[AniCodeIdx];
		}
	}

	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_ATTACK;
		if (_currentLvl > _maxLvl)
		{
			_currentLvl = _maxLvl;
		}
		if (_damageSetEnabled != null)
		{
			for (int i = 0; i < _damageSetEnabled.Length; i++)
			{
				_damageSetEnabled[i].UpdateDamageSet();
			}
		}
	}

	public int NextAni()
	{
		_currentPoint++;
		return CurrentPoint;
	}

	public void ResetAllAttack()
	{
		_currentPoint = 0;
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 4;
		if (_aniCode != null && _aniCode.Length != 0)
		{
			stateCode[num].code = _aniCode;
			return;
		}
		_aniCode = new int[_aniClipName.Length];
		for (int i = 0; i < _aniCode.Length; i++)
		{
			_aniCode[i] = aniViewer.GetAniCode(_aniClipName[i]);
			aniViewer.SetAniLoop(_aniCode[i], WrapMode.Once);
		}
		stateCode[num].code = _aniCode;
	}

	public void FireCapsuleDamage(Vector3 target, Attacker attacker, List<ActionController> targetPool, EW_OBJECT_TYPE obj)
	{
		attacker._hitEffectTime = _SpecialEffectTime;
		if (_fireTransform != null)
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, _fireTransform.position, attacker, targetPool, obj, 360f, _fireRangeType);
		}
		else if (attacker._skillFireTransform != null)
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, attacker._skillFireTransform.position, attacker, targetPool, obj, 360f, _fireRangeType);
		}
		else
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, attacker.transform.position, attacker, targetPool, obj, 360f, _fireRangeType);
		}
	}

	public void OnHit()
	{
	}
}
