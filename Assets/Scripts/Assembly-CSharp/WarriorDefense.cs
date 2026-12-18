using UnityEngine;

public class WarriorDefense : DefenseBase
{
	public string[] _aniClipName = new string[9];

	public GameObject _recoilEffect;

	public GameObject _parryAttEffect;

	public GameObject _parryFail;

	public float[] _recoilCost;

	private float _parryAttDamageScale;

	public float _parryAttRange;

	public float _parryAttTime = 1f;

	public float _parryCurrTime;

	public EW_HIT_TYPE _hitType;

	public int _attackWeight = 50;

	public float _attackDistanceMin;

	public float _attackDistanceMax;

	public ActionController _owner;

	public BulletArray _bulletArray;

	protected AnimationViewer _aniViewer;

	private int _bullet_index_close;

	private int _bullet_index_far;

	private float _bulletDamageScale;

	private bool _isBlockAttack;

	private float _rageCost;

	private float _ragePrepareCostPvP;

	private float _rageRecover;

	private int[] _aniCode;

	private int _parryCloseClipCodeIdx;

	private int _parryProjectileClipCodeIdx;

	public DefenseSkillUpgradeDataList _upgradeDataList;

	public float ParryAttDamageScale
	{
		get
		{
			return _parryAttDamageScale;
		}
	}

	public float CurrentRageCost
	{
		get
		{
			return _rageCost;
		}
	}

	public float CurrentRagePrepareCostPvP
	{
		get
		{
			return _ragePrepareCostPvP;
		}
	}

	public float CurrentRageRecover
	{
		get
		{
			return _rageRecover;
		}
	}

	private void Awake()
	{
		SetSkillData();
	}

	private void Start()
	{
		_defenseStep = EW_DEFENCE_ACTION.DISABLE;
	}

	private void Update()
	{
	}

	public override void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 10;
		if (_aniCode != null)
		{
			stateCode[num].code = _aniCode;
		}
		else
		{
			_aniCode = new int[_aniClipName.Length];
			for (int i = 0; i < _aniClipName.Length; i++)
			{
				_aniCode[i] = aniViewer.GetAniCode(_aniClipName[i]);
				if (i == 1)
				{
					aniViewer.SetAniLoop(_aniCode[i], WrapMode.Loop);
				}
				else
				{
					aniViewer.SetAniLoop(_aniCode[i], WrapMode.Once);
				}
			}
			stateCode[num].code = _aniCode;
		}
		_aniViewer = aniViewer;
	}

	public override void FireBullet()
	{
		int num = 0;
		num = ((_defenseStep != EW_DEFENCE_ACTION.PARRYATT) ? _bullet_index_far : _bullet_index_close);
		float damageTotalScale = _bulletArray._bulletInfo[num]._damageTotalScale;
		_bulletArray._bulletInfo[num]._damageTotalScale = _bulletDamageScale;
		BulletBase.FireBullet(_owner, _bulletArray._bulletInfo[num], null);
		_bulletArray._bulletInfo[num]._damageTotalScale = damageTotalScale;
	}

	private int GetCodeIdx(EW_DEFENCE_ACTION eda)
	{
		switch (eda)
		{
		case EW_DEFENCE_ACTION.PARRYATT:
			return _parryCloseClipCodeIdx;
		case EW_DEFENCE_ACTION.PARRYATT1:
			return _parryProjectileClipCodeIdx;
		default:
			return (int)eda;
		}
	}

	private bool HasEnoughPower(EW_DEFENCE_ACTION eda, out float pCost)
	{
		if (eda == EW_DEFENCE_ACTION.PARRYATT || eda == EW_DEFENCE_ACTION.PARRYATT1)
		{
			pCost = CurrentRageRecover;
			if ((_owner.HasActionSwitchFlag(13) || _owner.HasActionSwitchFlag(3) || !_owner.IsPlayerSelf) && pCost > 0f)
			{
				pCost = 0f;
			}
			if (pCost >= 0f || _owner.PowerPoint >= -pCost)
			{
				return true;
			}
		}
		else
		{
			pCost = CurrentRageCost;
			if (_owner.HasActionSwitchFlag(13) || _owner.HasActionSwitchFlag(3))
			{
				pCost = 0f;
			}
			if (_owner.PowerPoint >= pCost)
			{
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					pCost = -(pCost - CurrentRagePrepareCostPvP);
				}
				else
				{
					pCost = -pCost;
				}
				return true;
			}
		}
		pCost = 0f;
		return false;
	}

	public override bool Onblock(ref Vector3 direction, bool isBullet)
	{
		_inBlock = true;
		_inBlockBullet = isBullet;
		_inBlockDirection = direction;
		_inBlockDirection.y = 0f;
		EW2U4Xf.Normalize(ref _inBlockDirection);
		_inBlockSpeed = -_inBlockDirection;
		EW_DEFENCE_ACTION eda = EW_DEFENCE_ACTION.PARRYATT;
		if (isBullet)
		{
			eda = EW_DEFENCE_ACTION.PARRYATT1;
		}
		float pCost;
		if (HasEnoughPower(eda, out pCost))
		{
			return true;
		}
		return false;
	}

	public override bool OnEnableDefense(bool df)
	{
		if (_defenseStep == EW_DEFENCE_ACTION.RELEASE && df)
		{
			ChangeStep(EW_DEFENCE_ACTION.PREPARE);
			return true;
		}
		return false;
	}

	public override void ForceFireParry(Vector3 pos)
	{
		_owner.SetNextState(EW_STATE_LIST.STATE_DEFENCE, true);
		Vector3 forward = pos - _owner.thisTransform.position;
		forward.y = 0f;
		EW2U4Xf.Normalize(ref forward);
		EW2U4Xf.SetForward(_owner.thisTransform, forward);
		ChangeStep(EW_DEFENCE_ACTION.PREPARE);
		ChangeStep(EW_DEFENCE_ACTION.PARRYATT);
	}

	public override void ChangeStep(EW_DEFENCE_ACTION eda)
	{
		if (_defenseStep == eda || (_defenseStep == EW_DEFENCE_ACTION.PARRYATT && eda == EW_DEFENCE_ACTION.PREPARE))
		{
			return;
		}
		_defenseStep = eda;
		if (!_owner.IsMine)
		{
			return;
		}
		if (_defenseStep == EW_DEFENCE_ACTION.PREPARE)
		{
			_inBlock = false;
			_parryAttIsOver = false;
			_parryCurrTime = _parryAttTime;
			_owner.SetActionSwitchFlag(10);
			_owner.SetActionSwitchFlag(15);
			_owner.SetActionSwitchFlag(16);
			_owner.SetActionSwitchFlag(5);
			_owner.Hit_Params[17] = ParryAttDamageScale;
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
			_isBlockAttack = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.PARRYATT || _defenseStep == EW_DEFENCE_ACTION.PARRYATT1)
		{
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_owner.SetActionSwitchFlag(0);
			}
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(eda)], true, 1f);
			_parryCurrTime = -1f;
			_inBlock = false;
			_inBlockBullet = false;
			if (_inBlockDirection.sqrMagnitude > 0.8f)
			{
				EW2U4Xf.SetForward(_owner.thisTransform, _inBlockDirection);
			}
			float num = _owner.Hit_Params[17];
			_owner.Hit_Params[17] = 0f;
			_owner.FireRangeDamage(360f, EW_HIT_TYPE.PARRYATT, _parryAttRange);
			_owner.Hit_Params[17] = num;
			_parryAttIsOver = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.DISABLE)
		{
			_owner.ClearActionSwitchFlag(15);
			_owner.ClearActionSwitchFlag(10);
			_owner.ClearActionSwitchFlag(16);
			_owner.ClearActionSwitchFlag(5);
			_owner.ClearActionSwitchFlag(0);
			_owner.Hit_Params[17] = 1f;
			_isBlockAttack = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.FAIL)
		{
			_parryCurrTime = -1f;
			_inBlock = false;
			_owner.SetActionSwitchFlag(7);
			_owner.ClearActionSwitchFlag(10);
			Attacker attacker = _owner._currentWeapon[0] as Attacker;
			EW2U4Xf.SetForward(_owner.thisTransform, _inBlockDirection);
			Vector3 pos = attacker._defenceRecoilTransform.position;
			ParticleManager.Instance.PlayDirectly(_parryFail, -1f, ref pos);
			_owner.PowerPoint = 0f;
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
			_owner.ButtonAction(false, ButtonInput.BUTTONID.SKILL2);
			CombatController.Instance.ForceLockButton(ButtonInput.BUTTONID.SKILL2, 5f);
			_isBlockAttack = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RELEASE)
		{
			_owner.ClearActionSwitchFlag(10);
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
			if (!_isBlockAttack)
			{
				_owner.PowerPoint -= GameManager.Instance.LateGameConst.DefenseCost;
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RECOIL)
		{
			EW2U4Xf.SetForward(_owner.thisTransform, _inBlockDirection);
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
			_isBlockAttack = true;
		}
		else
		{
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
		}
	}

	private void FireParryAttack(ref float parryTime)
	{
		EW_DEFENCE_ACTION eda = ((!_inBlockBullet) ? EW_DEFENCE_ACTION.PARRYATT : EW_DEFENCE_ACTION.PARRYATT1);
		float pCost;
		if (HasEnoughPower(eda, out pCost))
		{
			_owner.PowerPoint += pCost;
			CombatController.Instance.ShowFloatUpRageRecover(pCost);
			ChangeStep(eda);
		}
		else
		{
			ChangeStep(EW_DEFENCE_ACTION.FAIL);
		}
	}

	public override void UpdateLogic()
	{
		if (_parryCurrTime > 0f)
		{
			_parryCurrTime -= Time.deltaTime;
			if (_inBlock)
			{
				FireParryAttack(ref _parryCurrTime);
			}
		}
		if (_defenseStep == EW_DEFENCE_ACTION.PREPARE)
		{
			if (_aniViewer.AllOver())
			{
				if (!_owner.DefenseIsPress)
				{
					ChangeStep(EW_DEFENCE_ACTION.RELEASE);
				}
				else
				{
					ChangeStep(EW_DEFENCE_ACTION.HOLD);
				}
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.HOLD)
		{
			if ((bool)_owner.AI_NPC)
			{
				_owner.FaceToTarget();
			}
			if (!_owner.DefenseIsPress)
			{
				ChangeStep(EW_DEFENCE_ACTION.RELEASE);
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RELEASE)
		{
			if (GameManager.Instance.LateGameConst.StartDefenseFromRelease)
			{
				if (_aniViewer.AllOver())
				{
					_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, _aniViewer.AllOver());
				}
			}
			else
			{
				_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, _aniViewer.AllOver());
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RECOIL)
		{
			if (_aniViewer.AllOver())
			{
				ChangeStep(EW_DEFENCE_ACTION.HOLD);
				_inBlock = false;
			}
			else
			{
				_owner.CharMoveByAni(false);
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.PARRYATT || _defenseStep == EW_DEFENCE_ACTION.PARRYATT1)
		{
			if (_aniViewer.AllOver() || _parryAttIsOver)
			{
				_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, _aniViewer.AllOver());
			}
			else
			{
				_owner.CharMoveByAni(true);
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.FAIL)
		{
			if (_aniViewer.AllOver())
			{
				_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, true);
			}
			else
			{
				_owner.CharMoveByAni(false);
			}
		}
		if (_inBlock)
		{
			FireParryDefence();
		}
	}

	protected void SetSkillData()
	{
		int damageLevel = 0;
		int rageLevel = 0;
		int specialLevel = 0;
		GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(EW_CONST.SKILL_UPGRADE_TYPE_DEFENSE, out damageLevel, out rageLevel, out specialLevel);
		SetSkillData(damageLevel, rageLevel, specialLevel);
	}

	public void SetSkillData(int attr_damage_lv, int attr_rage_lv, int attr_special_lv)
	{
		if (!(_upgradeDataList == null))
		{
			_currentDamageLvl = attr_damage_lv;
			_currentRageLvl = attr_rage_lv;
			_currentSpecialLvl = attr_special_lv;
			DefenseSkillUpgradeData_Damage[] defenseDamage = _upgradeDataList._defenseDamage;
			DefenseSkillUpgradeData_RageCost[] defenseRage = _upgradeDataList._defenseRage;
			DefenseSkillUpgradeData_Special[] defenseSpecial = _upgradeDataList._defenseSpecial;
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_parryAttDamageScale = defenseDamage[attr_damage_lv]._damageScale;
			}
			else
			{
				_parryAttDamageScale = defenseDamage[attr_damage_lv]._damageScalePVP;
			}
			_rageCost = defenseRage[attr_rage_lv]._rage;
			_rageRecover = defenseRage[attr_rage_lv]._rage_recover;
			_ragePrepareCostPvP = defenseRage[attr_rage_lv]._rage_prepare_cost_pvp;
			_parryCloseClipCodeIdx = defenseSpecial[attr_special_lv]._clipParryClose;
			_parryProjectileClipCodeIdx = defenseSpecial[attr_special_lv]._clipParryProjectile;
			_bullet_index_close = defenseSpecial[attr_special_lv]._bt_idx_close;
			_bullet_index_far = defenseSpecial[attr_special_lv]._bt_idx_far;
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_bulletDamageScale = defenseSpecial[attr_special_lv]._bullet_damage;
			}
			else
			{
				_bulletDamageScale = defenseSpecial[attr_special_lv]._bullet_damage_pvp;
			}
		}
	}

	public override void PlayEffect(Attacker weapon)
	{
		Vector3 pos = weapon._defenceRecoilTransform.position;
		if (_defenseStep == EW_DEFENCE_ACTION.PARRYATT || _defenseStep == EW_DEFENCE_ACTION.PARRYATT1)
		{
			ParticleManager.Instance.PlayDirectly(_parryAttEffect, -1f, ref pos);
		}
		else
		{
			ParticleManager.Instance.PlayDirectly(_recoilEffect, -1f, ref pos);
		}
	}

	private void FireParryDefence()
	{
		if ((_defenseStep == EW_DEFENCE_ACTION.PREPARE || _defenseStep == EW_DEFENCE_ACTION.HOLD || _defenseStep == EW_DEFENCE_ACTION.RECOIL) && _owner.DefenseIsPress)
		{
			float pCost;
			if (HasEnoughPower(_defenseStep, out pCost))
			{
				ChangeStep(EW_DEFENCE_ACTION.RECOIL);
				_owner.PowerPoint += pCost;
			}
			else
			{
				ChangeStep(EW_DEFENCE_ACTION.FAIL);
			}
		}
		_inBlock = false;
	}

	public override void BlockTarget(Attacker weapon, EW_HIT_TYPE eht)
	{
		weapon.Owner.ClearHitBackList();
		weapon.Owner.ClearActionSwitchFlag(0);
	}

	public override void AttackEnd()
	{
	}

	public override bool CanBlock()
	{
		return _owner.HasActionSwitchFlag(10);
	}
}
