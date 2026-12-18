using System;
using UnityEngine;

[Serializable]
public class SkillBase : IObjectEW
{
	private float[] _hit_Params;

	public ActionController _owner;

	public string[] _aniClipName;

	protected float[] _paramsScale;

	public int[] _aniCode;

	public float _fireRange;

	public Material _bladeSlide;

	public float[] _godTime;

	public GameObject[] _hitEffect;

	private int _currentDamageLvl;

	private int _currentRageLvl;

	private int _currentSpecialLvl;

	public int _attackWeight = 50;

	public float _attackDistanceMin;

	public float _attackDistanceMax;

	public DamageSetEnabled[] _damageSetEnabled;

	public EW_HIT_DOT_TYPE_SET _dotType;

	public float _dotTime;

	public float _dotPercent;

	public float _dotValue;

	private float _dotTotalValue;

	private float[] _aspDamage;

	private float[] _rageCost;

	private int _currentPoint;

	protected int[] _animSeq;

	public DashSkillUpgradeDataList _upgradeDataList;

	public int CurrentDamageLvl
	{
		get
		{
			return _currentDamageLvl;
		}
	}

	public int CurrentRageLvl
	{
		get
		{
			return _currentRageLvl;
		}
	}

	public int CurrentSpecialLvl
	{
		get
		{
			return _currentSpecialLvl;
		}
	}

	public int DamageSet
	{
		get
		{
			if (CurrentPoint < _damageSetEnabled.Length && CurrentPoint >= 0)
			{
				return _damageSetEnabled[CurrentPoint]._damageSet;
			}
			return 2;
		}
	}

	public float CurrentGodTime
	{
		get
		{
			return _godTime[_currentPoint];
		}
	}

	public int CurrentPoint
	{
		get
		{
			if (_currentPoint >= _animSeq.Length)
			{
				_currentPoint = -1;
			}
			return _currentPoint;
		}
	}

	public string AniName
	{
		get
		{
			return _aniClipName[AniCodeIdx];
		}
	}

	public int AniCodeIdx
	{
		get
		{
			return _animSeq[_currentPoint] - 1;
		}
	}

	public float CurrentDamageScale
	{
		get
		{
			return _paramsScale[_currentPoint];
		}
	}

	public float CurrentRageCost
	{
		get
		{
			return _rageCost[_currentPoint];
		}
	}

	public int AnimSeqCount
	{
		get
		{
			return _animSeq.Length;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (_damageSetEnabled != null)
		{
			for (int i = 0; i < _damageSetEnabled.Length; i++)
			{
				_damageSetEnabled[i].UpdateDamageSet();
			}
		}
		base.ObjectType = EW_OBJECT_TYPE.OBJ_SKILL;
		SetSkillData();
	}

	public int NextAni()
	{
		_currentPoint++;
		if (_currentPoint >= _animSeq.Length)
		{
			_currentPoint = 0;
			return -1;
		}
		return CurrentPoint;
	}

	public void GetAspDamage(Attacker weapon0, Attacker asp)
	{
		asp.BaseValue = weapon0.BaseValue * _aspDamage[CurrentPoint];
		asp._baseDamageScale = _aspDamage[CurrentPoint];
	}

	public bool IsEnabled()
	{
		float num = CurrentRageCost;
		if (_owner.HasActionSwitchFlag(13) || _owner.HasActionSwitchFlag(3))
		{
			num = 0f;
		}
		if (_owner.PowerPoint < num)
		{
			return false;
		}
		return true;
	}

	public void ResetAllAttack()
	{
		_currentPoint = 0;
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 5;
		if (_aniCode != null && _aniCode.Length != 0)
		{
			stateCode[num].code = _aniCode;
		}
		else if (aniViewer != null)
		{
			_aniCode = new int[_aniClipName.Length];
			for (int i = 0; i < _aniCode.Length; i++)
			{
				_aniCode[i] = aniViewer.GetAniCode(_aniClipName[i]);
				aniViewer.SetAniLoop(_aniCode[i], WrapMode.Once);
			}
			stateCode[num].code = _aniCode;
		}
	}

	public void FireCapsuleDamage(Vector3 target, Attacker attacker)
	{
		AttackRegionSys.FireCapsuleDamage(_fireRange, attacker._skillFireTransform.position, attacker, CombatController.Instance.Enemys, EW_OBJECT_TYPE.OBJ_ENEMY, 360f, EW_HIT_TYPE.FORCE_UP);
		if (_dotType != EW_HIT_DOT_TYPE_SET.UNVALID)
		{
			AttackRegionSys.FireCapsuleDot(_fireRange, attacker._skillFireTransform.position, CombatController.Instance.Enemys, EW_OBJECT_TYPE.OBJ_ENEMY, 360f, _dotType, _dotTime, _dotValue + attacker.BaseValue * _dotPercent, attacker.Owner);
		}
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, attacker._skillFireTransform.position, attacker, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER, 360f, EW_HIT_TYPE.FORCE_UP);
			if (_dotType != EW_HIT_DOT_TYPE_SET.UNVALID)
			{
				AttackRegionSys.FireCapsuleDot(_fireRange, attacker._skillFireTransform.position, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER, 360f, _dotType, _dotTime, _dotValue + attacker.BaseValue * _dotPercent, attacker.Owner);
			}
		}
	}

	public void PlayHitEffect(int idx, Vector3 point)
	{
		ParticlePlayer pp = null;
		ParticleManager.Instance.InitPlayer(_hitEffect[idx], -1f, ref point, out pp);
		if (pp != null)
		{
			pp.Play();
		}
	}

	protected void SetSkillData()
	{
		int damageLevel = 0;
		int rageLevel = 0;
		int specialLevel = 0;
		GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(EW_CONST.SKILL_UPGRADE_TYPE_DASH, out damageLevel, out rageLevel, out specialLevel);
		SetSkillData(damageLevel, rageLevel, specialLevel);
	}

	public void SetSkillData(int attr_damage_lv, int attr_rage_lv, int attr_special_lv)
	{
		if (_upgradeDataList == null)
		{
			return;
		}
		_currentDamageLvl = attr_damage_lv;
		_currentRageLvl = attr_rage_lv;
		_currentSpecialLvl = attr_special_lv;
		int num = _aniClipName.Length;
		_paramsScale = new float[num];
		_aspDamage = new float[num];
		_rageCost = new float[num];
		DashSkillUpgradeData_Damage[] dashDamage = _upgradeDataList._dashDamage;
		DashSkillUpgradeData_RageCost[] dashRage = _upgradeDataList._dashRage;
		DashSkillUpgradeData_Special[] dashSpecial = _upgradeDataList._dashSpecial;
		for (int i = 0; i < num; i++)
		{
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_paramsScale[i] = dashDamage[attr_damage_lv]._clipDamage[i] / 2f;
			}
			else
			{
				_paramsScale[i] = dashDamage[attr_damage_lv]._clipDamage[i];
			}
			_aspDamage[i] = dashDamage[attr_damage_lv]._aspDamage[i];
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_rageCost[i] = dashRage[attr_rage_lv]._clipRage[i];
			}
			else
			{
				_rageCost[i] = dashRage[attr_rage_lv]._clipRagePVP[i];
			}
		}
		_animSeq = dashSpecial[attr_special_lv]._clipSeq;
		_dotType = dashSpecial[attr_special_lv]._dotType;
		_dotTime = dashSpecial[attr_special_lv]._dot_time;
		_dotPercent = dashSpecial[attr_special_lv]._dot_percent;
		_dotValue = dashSpecial[attr_special_lv]._dot_value;
	}
}
