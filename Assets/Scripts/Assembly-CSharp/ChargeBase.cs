using System;
using UnityEngine;

[Serializable]
public class ChargeBase : IObjectEW
{
	public ActionController _owner;

	private float[] _hit_Params;

	public string[] _aniClipName;

	protected float _paramsScale;

	public int[] _aniCode;

	public float _fireRange;

	public Material _bladeSlide;

	public float[] _godTime;

	private float _currentGodTimer;

	public GameObject[] _hitEffect;

	public float _chargeCoolDownTime;

	private float _chargeCDTimeRemaining;

	public string[] _chargingEffectNames;

	public string[] _chargeHitSoundNames;

	public string[] _chargeHitCameras;

	private int _currentDamageLvl;

	private int _currentRageLvl;

	private int _currentSpecialLvl;

	private EW_CHARGE_ACTION _chargeStep;

	public int[] _holdTimeThresholdMS;

	private int _changingTimeMS;

	private short _chargingLv;

	private short _lastChargingLv;

	private bool[] _shakeCameraEnabled;

	public DamageSetEnabled[] _damageSetEnabled;

	private float _rageCost;

	private int _releaseAnimID;

	public BulletArray _bulletArray;

	private int[] _bulletIdxLvArr;

	private float _bulletDamageScale;

	public ChargeSkillUpgradeDataList _upgradeDataList;

	public float ChargeCDTimeRemaining
	{
		get
		{
			return _chargeCDTimeRemaining;
		}
	}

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

	public EW_CHARGE_ACTION CurrentChargeStep
	{
		get
		{
			return _chargeStep;
		}
	}

	public short CurrentChargingLv
	{
		get
		{
			return _chargingLv;
		}
		set
		{
			_chargingLv = value;
		}
	}

	public bool[] ShakeCameraEnabled
	{
		get
		{
			return _shakeCameraEnabled;
		}
		set
		{
			_shakeCameraEnabled = value;
		}
	}

	public int DamageSet
	{
		get
		{
			if (CurrentChargingLv < _damageSetEnabled.Length && CurrentChargingLv >= 1)
			{
				return _damageSetEnabled[CurrentChargingLv]._damageSet;
			}
			return 2;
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
			if (_chargeStep == EW_CHARGE_ACTION.RELEASE && _chargingLv > 1)
			{
				return _releaseAnimID;
			}
			return (int)_chargeStep;
		}
	}

	public float CurrentDamageScale
	{
		get
		{
			return _paramsScale;
		}
	}

	public float CurrentRageCost
	{
		get
		{
			return _rageCost;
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
		_bulletIdxLvArr = new int[_holdTimeThresholdMS.Length];
		_shakeCameraEnabled = new bool[_holdTimeThresholdMS.Length];
		SetSkillData();
	}

	private void OnDestory()
	{
		_bulletIdxLvArr = null;
		_shakeCameraEnabled = null;
	}

	private void Update()
	{
		if (!_owner.IsMine)
		{
			return;
		}
		if (_chargeCDTimeRemaining > Time.deltaTime)
		{
			_chargeCDTimeRemaining -= Time.deltaTime;
			CombatController.Instance._buttonInput._chargeCDTime.Text = ((int)_chargeCDTimeRemaining + 1).ToString();
			CombatController.Instance._buttonInput._chargeCDMask.GetComponent<Renderer>().enabled = true;
			return;
		}
		_chargeCDTimeRemaining = 0f;
		if (CombatController.Instance._buttonInput._chargeCDTime.Text.Length > 0)
		{
			CombatController.Instance._buttonInput._chargeCDTime.Text = string.Empty;
		}
		CombatController.Instance._buttonInput._chargeCDMask.GetComponent<Renderer>().enabled = false;
	}

	public void ResetAllAttack()
	{
		_changingTimeMS = 0;
		_chargingLv = 0;
		_lastChargingLv = 0;
		for (int i = 0; i < _shakeCameraEnabled.Length; i++)
		{
			_shakeCameraEnabled[i] = true;
		}
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 15;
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
		_aniViewer = aniViewer;
	}

	public bool IsEnabled()
	{
		float pCost = 0f;
		if (!HasEnoughPower(_chargeStep, out pCost) || ChargeCDTimeRemaining > 0f)
		{
			return false;
		}
		return true;
	}

	public bool OnChargeLvUp()
	{
		if (_lastChargingLv == _chargingLv)
		{
			return false;
		}
		if (_chargeHitSoundNames.Length > 0)
		{
			SoundManager.Instance.PlaySoundEffect(_chargeHitSoundNames[_chargingLv - 1]);
		}
		if (_chargeHitCameras.Length > 0)
		{
			CameraController.Inst().SetCameraAnimationByName(_chargeHitCameras[_chargingLv - 1]);
		}
		_lastChargingLv = _chargingLv;
		return true;
	}

	public virtual void ChangeStep(EW_CHARGE_ACTION eca)
	{
		_chargeStep = eca;
		if (_chargeStep == EW_CHARGE_ACTION.PREPARE)
		{
			_owner.SetActionSwitchFlag(12);
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_owner.SetActionSwitchFlag(0);
			}
			_owner.SetActionSwitchFlag(15);
			_owner.SetActionSwitchFlag(16);
			_owner.SetActionSwitchFlag(5);
			_aniViewer.OnChangeState(_aniCode[AniCodeIdx]);
		}
		else if (_chargeStep == EW_CHARGE_ACTION.CHARGING)
		{
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_owner.SetActionSwitchFlag(0);
			}
			_owner.ClearActionSwitchFlag(16);
			SoundManager.Instance.PlaySoundEffect("charging_loop", true);
			CameraController.Inst().StopPreserveEffect();
			CameraController.Inst().StartPreserveEffect();
			int num = _holdTimeThresholdMS.Length;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (_changingTimeMS >= _holdTimeThresholdMS[num2] && _chargingLv < _holdTimeThresholdMS.Length)
				{
					_chargingLv = (short)(num2 + 1);
					OnChargeLvUp();
					break;
				}
			}
			for (int i = 0; i <= CurrentChargingLv; i++)
			{
				if (!_owner.AniViewer._particleListArray.IsParticlePlaying(_chargingEffectNames[i]))
				{
					if (_owner.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
					{
						((PlayerWarrior)_owner).PlayEffect(_chargingEffectNames[i]);
					}
					else
					{
						_owner.AniViewer._particleListArray.PlayParticle(_chargingEffectNames[i]);
					}
				}
			}
			_aniViewer.OnChangeState(_aniCode[AniCodeIdx]);
		}
		else if (_chargeStep == EW_CHARGE_ACTION.RELEASE)
		{
			if (!_owner.HasActionSwitchFlag(13) && !_owner.HasActionSwitchFlag(2) && !_owner.HasActionSwitchFlag(3))
			{
				_owner.PowerPoint -= CurrentRageCost;
			}
			_chargeCDTimeRemaining = _chargeCoolDownTime;
			CameraController.Inst().StopPreserveEffect();
			SoundManager.Instance.StopSoundEffect("charging_loop");
			StopAllChargingParticleEffect();
			_owner.SetActionSwitchFlag(0);
			_owner.SetActionSwitchFlag(16);
			_aniViewer.OnChangeState(_aniCode[AniCodeIdx]);
		}
		_currentGodTimer = _godTime[(int)_chargeStep];
	}

	public void StopAllChargingParticleEffect()
	{
		for (int i = 0; i <= CurrentChargingLv; i++)
		{
			_owner.AniViewer._particleListArray.StopParticle(_chargingEffectNames[i]);
		}
	}

	public virtual void UpdateLogic()
	{
		if (_currentGodTimer > Time.deltaTime)
		{
			_currentGodTimer -= Time.deltaTime;
		}
		else
		{
			_currentGodTimer = 0f;
			_owner.ClearActionSwitchFlag(0);
		}
		switch (_chargeStep)
		{
		case EW_CHARGE_ACTION.PREPARE:
		case EW_CHARGE_ACTION.CHARGING:
			if (_owner.ChargeIsPress)
			{
				_changingTimeMS += (int)(Time.deltaTime * 1000f);
				if (_aniViewer.AllOver())
				{
					_chargeStep = EW_CHARGE_ACTION.CHARGING;
					ChangeStep(_chargeStep);
				}
			}
			else
			{
				_chargeStep = EW_CHARGE_ACTION.RELEASE;
				ChangeStep(_chargeStep);
			}
			break;
		case EW_CHARGE_ACTION.RELEASE:
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_owner.ClearActionSwitchFlag(9);
			}
			if (_aniViewer.AllOver())
			{
				_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, _aniViewer.AllOver());
			}
			break;
		}
	}

	public void FireCapsuleDamage(Vector3 target, Attacker attacker)
	{
		AttackRegionSys.FireCapsuleDamage(_fireRange, attacker._skillFireTransform.position, attacker, CombatController.Instance.Enemys, EW_OBJECT_TYPE.OBJ_ENEMY, 360f);
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, attacker._skillFireTransform.position, attacker, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER, 360f);
		}
	}

	public virtual void FireBullet()
	{
		if (CurrentChargingLv >= 1)
		{
			int num = _bulletIdxLvArr[CurrentChargingLv - 1];
			int num2 = num;
			if (_bulletArray._bulletInfo[num]._isEmitter)
			{
				BulletInfo bulletInfo = _bulletArray._bulletInfo[num2];
				num = _bulletArray._emitterInfo[bulletInfo._emitterIndex]._bulletIdx;
				bulletInfo._fireIntervalMS = _bulletArray._emitterInfo[bulletInfo._emitterIndex]._fireIntervalMS;
				_bulletArray._bulletInfo[num]._damageTotalScale = _bulletDamageScale;
				BulletBase.FireBullet(_owner, _bulletArray._bulletInfo[num], bulletInfo);
			}
			else
			{
				_bulletArray._bulletInfo[num]._damageTotalScale = _bulletDamageScale;
				BulletBase.FireBullet(_owner, _bulletArray._bulletInfo[num], null);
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

	public bool IsSetCameraAniEnabled(int param)
	{
		if (CurrentChargingLv == 0)
		{
			return false;
		}
		return true;
	}

	private bool HasEnoughPower(EW_CHARGE_ACTION eca, out float pCost)
	{
		pCost = CurrentRageCost;
		if (_owner.HasActionSwitchFlag(13) || _owner.HasActionSwitchFlag(3))
		{
			pCost = 0f;
		}
		if (pCost > _owner.PowerPoint)
		{
			return false;
		}
		return true;
	}

	protected void SetSkillData()
	{
		int damageLevel = 0;
		int rageLevel = 0;
		int specialLevel = 0;
		GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(EW_CONST.SKILL_UPGRADE_TYPE_CHARGE, out damageLevel, out rageLevel, out specialLevel);
		SetSkillData(damageLevel, rageLevel, specialLevel);
	}

	public void SetSkillData(int attr_damage_lv, int attr_rage_lv, int attr_special_lv)
	{
		if (!(_upgradeDataList == null))
		{
			_currentDamageLvl = attr_damage_lv;
			_currentRageLvl = attr_rage_lv;
			_currentSpecialLvl = attr_special_lv;
			ChargeSkillUpgradeData_Damage[] chargeDamage = _upgradeDataList._chargeDamage;
			ChargeSkillUpgradeData_RageCost[] chargeRage = _upgradeDataList._chargeRage;
			ChargeSkillUpgradeData_Special[] chargeSpecial = _upgradeDataList._chargeSpecial;
			_paramsScale = chargeDamage[attr_damage_lv]._bulletDamageScale;
			_rageCost = chargeRage[attr_rage_lv]._rage;
			int[] btIdxChargingLv = chargeSpecial[_currentSpecialLvl]._btIdxChargingLv;
			if (btIdxChargingLv.Length < _holdTimeThresholdMS.Length)
			{
				Debug.LogError("Charge skill upgrade data is invalid, ChargeSkillUpgradeDataList -- Bt Idx Charing Lv count is less than charging level count !");
			}
			for (int i = 0; i < _holdTimeThresholdMS.Length; i++)
			{
				_bulletIdxLvArr[i] = btIdxChargingLv[i];
				_holdTimeThresholdMS[i] = chargeSpecial[_currentSpecialLvl]._holdTimeMS[i];
			}
			_chargeCoolDownTime = chargeSpecial[_currentSpecialLvl]._cdTime;
			_bulletDamageScale = chargeSpecial[_currentSpecialLvl]._bulletDamageTune * _paramsScale;
			_releaseAnimID = chargeSpecial[_currentSpecialLvl]._releaseAnimID;
		}
	}
}
