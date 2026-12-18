using System.Collections.Generic;
using UnityEngine;

public class AutoDefense : DefenseBase
{
	public int _attackReceivedMax;

	public float _damageScale;

	public float _parryTimeMax;

	public int _parryChance;

	protected float _parryTime;

	public float _recoilSpeed;

	public float _parryAdditionalTime;

	public string[] _aniClipName = new string[9];

	public float _parryAttRange;

	public ActionController _owner;

	private int[] _aniCode;

	public GameObject _recoilEffect;

	public GameObject _parryAttEffect;

	protected bool _parryDirectly;

	protected int _attackReceived;

	protected AnimationViewer _aniViewer;

	public float _fireRange = 10f;

	public EW_HIT_TYPE _fireRangeType;

	public float _SpecialEffectTime = 3f;

	public Transform _fireTransform;

	public int AttackReceived
	{
		get
		{
			return _attackReceived;
		}
		set
		{
			_attackReceived = value;
		}
	}

	private void Start()
	{
		_defenseStep = EW_DEFENCE_ACTION.DISABLE;
	}

	public override void AttackEnd()
	{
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

	public override bool OnEnableDefense(bool df)
	{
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
		return true;
	}

	public override void FireBullet()
	{
	}

	private int GetCodeIdx(EW_DEFENCE_ACTION eda)
	{
		return (int)eda;
	}

	public override void ChangeStep(EW_DEFENCE_ACTION eda)
	{
		if (_defenseStep == eda)
		{
			return;
		}
		_owner.AttackOffset = 0f;
		_defenseStep = eda;
		if (_defenseStep == EW_DEFENCE_ACTION.PREPARE)
		{
			_inBlock = false;
			_attackReceived = 0;
			_parryTime = _parryTimeMax;
			_owner.SetActionSwitchFlag(10);
			_owner.SetActionSwitchFlag(15);
			_owner.SetActionSwitchFlag(16);
			_owner.SetActionSwitchFlag(5);
			_owner.Hit_Params[17] = _damageScale;
			if (_parryDirectly)
			{
				_parryDirectly = false;
				ChangeStep(EW_DEFENCE_ACTION.PARRYATT);
			}
			else
			{
				_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.PARRYATT || _defenseStep == EW_DEFENCE_ACTION.PARRYATT1)
		{
			_owner.SetActionSwitchFlag(0);
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(eda)], true, 1f);
			_inBlock = false;
			_inBlockBullet = false;
			EW2U4Xf.SetForward(_owner.thisTransform, _inBlockDirection);
			float num = _owner.Hit_Params[17];
			_owner.Hit_Params[17] = 0f;
			_owner.FireRangeDamage(360f, EW_HIT_TYPE.PARRYATT, _parryAttRange);
			_owner.Hit_Params[17] = num;
			_parryAttIsOver = false;
			_owner.DefenseIsPress = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.DISABLE)
		{
			_owner.ClearActionSwitchFlag(15);
			_owner.ClearActionSwitchFlag(10);
			_owner.ClearActionSwitchFlag(16);
			_owner.ClearActionSwitchFlag(5);
			_owner.ClearActionSwitchFlag(0);
			_owner.Hit_Params[17] = 1f;
			_owner.DefenseIsPress = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RELEASE)
		{
			_owner.ClearActionSwitchFlag(10);
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
			_owner.DefenseIsPress = false;
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RECOIL)
		{
			EW2U4Xf.SetForward(_owner.thisTransform, _inBlockDirection);
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
		}
		else
		{
			_aniViewer.OnChangeState(_aniCode[GetCodeIdx(_defenseStep)]);
		}
	}

	public override void UpdateLogic()
	{
		if (_defenseStep == EW_DEFENCE_ACTION.PREPARE)
		{
			if (_parryTime > 0f)
			{
				_parryTime -= Time.deltaTime;
				if (_parryTime <= 0f)
				{
					ChangeStep(EW_DEFENCE_ACTION.RELEASE);
				}
				else if (_aniViewer.AllOver())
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
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.HOLD)
		{
			_owner.FaceToTargetSmooth();
			if (_parryTime > 0f)
			{
				_parryTime -= Time.deltaTime;
				if (_parryTime <= 0f)
				{
					ChangeStep(EW_DEFENCE_ACTION.RELEASE);
				}
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.RELEASE)
		{
			_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, _aniViewer.AllOver());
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
				_owner.CharMoveDirectly(false, -EW2U4Xf.Forward(_owner.thisTransform) * _recoilSpeed);
			}
		}
		else if (_defenseStep == EW_DEFENCE_ACTION.PARRYATT || _defenseStep == EW_DEFENCE_ACTION.PARRYATT1)
		{
			if (_aniViewer.AllOver())
			{
				_owner.ConsiderNextState(EW_STATE_LIST.STATE_IDLE, _aniViewer.AllOver());
			}
			else
			{
				_owner.CharMoveByAni(true);
			}
		}
		if (_inBlock)
		{
			FireParryDefence();
		}
	}

	private void FireParryDefence()
	{
		if (_defenseStep == EW_DEFENCE_ACTION.PREPARE || _defenseStep == EW_DEFENCE_ACTION.HOLD || _defenseStep == EW_DEFENCE_ACTION.RECOIL)
		{
			_attackReceived++;
			if (_attackReceived > _attackReceivedMax)
			{
				ChangeStep(EW_DEFENCE_ACTION.PARRYATT);
			}
			else
			{
				if (_parryTime < 1f)
				{
					_parryTime += _parryAdditionalTime;
				}
				ChangeStep(EW_DEFENCE_ACTION.RECOIL);
			}
		}
		_inBlock = false;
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

	public override bool CanBlock()
	{
		if (_defenseStep == EW_DEFENCE_ACTION.HOLD || _defenseStep == EW_DEFENCE_ACTION.PREPARE || _defenseStep == EW_DEFENCE_ACTION.RECOIL)
		{
			return true;
		}
		if (Random.Range(0, 100) < _parryChance && _owner != null)
		{
			_owner.ButtonAction(true, ButtonInput.BUTTONID.SKILL2);
			return true;
		}
		return false;
	}

	public override void BlockTarget(Attacker weapon, EW_HIT_TYPE eht)
	{
		if (eht == EW_HIT_TYPE.FORCE_BACK)
		{
			_parryDirectly = true;
			weapon.Owner.ClearHitBackList();
		}
	}

	public override void FireCapsuleDamage(Attacker attacker)
	{
		EW_OBJECT_TYPE eW_OBJECT_TYPE = EW_OBJECT_TYPE.OBJ_PLAYER;
		attacker._hitEffectTime = _SpecialEffectTime;
		List<ActionController> targetPool;
		if ((bool)_owner.AI_NPC)
		{
			targetPool = CombatController.Instance.PlayerControllers;
			eW_OBJECT_TYPE = EW_OBJECT_TYPE.OBJ_PLAYER;
		}
		else
		{
			targetPool = CombatController.Instance.Enemys;
			eW_OBJECT_TYPE = EW_OBJECT_TYPE.OBJ_ENEMY;
		}
		if (_fireTransform != null)
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, _fireTransform.position, attacker, targetPool, eW_OBJECT_TYPE, 360f, _fireRangeType);
		}
		else if (attacker._skillFireTransform != null)
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, attacker._skillFireTransform.position, attacker, targetPool, eW_OBJECT_TYPE, 360f, _fireRangeType);
		}
		else
		{
			AttackRegionSys.FireCapsuleDamage(_fireRange, attacker.transform.position, attacker, targetPool, eW_OBJECT_TYPE, 360f, _fireRangeType);
		}
	}
}
