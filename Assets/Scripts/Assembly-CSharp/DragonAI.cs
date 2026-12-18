using UnityEngine;

public class DragonAI : AI
{
	private EW_FLY_STATE _flyState;

	public float _viewRangleAngle;

	protected Shield _shield;

	private bool _isGodAttacking;

	public int[] _godAttackIDS;

	public int _continuousHurtThreshold;

	public EnemyAIStageOverrideData _enemyAIStageOverrideData;

	public int ContinuousHurtCount { get; set; }

	public override void Awake()
	{
		ThisTransform = base.transform.parent.transform;
		_threadManager = new THREAT_ACTOR();
		ContinuousHurtCount = 0;
	}

	public override void EnterRun(ref float timeCount)
	{
		timeCount = _holdTimeInRun;
		_inAttackPre = false;
	}

	public override void EnterIdle(ref float timeCount)
	{
		base.EnterIdle(ref timeCount);
		_holdTimeInIdle = Random.Range(_holdTimeInIdleMin, _holdTimeInIdleMax);
	}

	public override void UpdateIdle(ref float timeCount)
	{
		if (timeCount >= _holdTimeInIdle)
		{
			timeCount -= _holdTimeInIdle;
			if ((bool)base.TargetTransform)
			{
				CommandEvent(COMMAND_TYPE.STICK_PRESS, EW2U4Xf.Forward(ThisTransform));
			}
		}
	}

	private bool ConsiderUpdateRotation(ref EW_RUN_STATE run_state)
	{
		bool result = false;
		if (base.TargetTransform == null)
		{
			return result;
		}
		Vector3 to = base.TargetTransform.position - ThisTransform.position;
		Vector3 forward = EW2U4Xf.Forward(ThisTransform);
		EW2U4Xf.Normalize(ref to);
		float num = EW2U4Xf.Angle(forward, to);
		float num2 = forward.z * to.x - forward.x * to.z;
		if (num > _viewRangleAngle)
		{
			if (num2 > 0f)
			{
				run_state = EW_RUN_STATE.RIGHT;
			}
			else
			{
				run_state = EW_RUN_STATE.LEFT;
			}
			result = true;
		}
		return result;
	}

	public override EW_RUN_STATE UpdateRun(ref float timeCount)
	{
		EW_RUN_STATE result = EW_RUN_STATE.NORMAL;
		if ((bool)base.TargetTransform)
		{
			Vector3 vector = base.TargetTransform.position - ThisTransform.position;
			Vector3 forward = EW2U4Xf.Forward(ThisTransform);
			EW2U4Xf.Normalize(ref vector);
			float num = EW2U4Xf.Angle(vector, forward);
			float num2 = forward.z * vector.x - forward.x * vector.z;
			if (num > _viewRangleAngle)
			{
				if (num2 > 0f)
				{
					EW2U4Xf.Rotate(ThisTransform, Vector3.up, _angleSpeed * _owner.RunSpeedScale * Time.deltaTime);
					result = EW_RUN_STATE.RIGHT;
				}
				else if (num2 < 0f)
				{
					EW2U4Xf.Rotate(ThisTransform, Vector3.up, (-_angleSpeed) * _owner.RunSpeedScale * Time.deltaTime);
					result = EW_RUN_STATE.LEFT;
				}
				CommandEvent(COMMAND_TYPE.STICK_PRESS, EW2U4Xf.Forward(ThisTransform));
				return result;
			}
			float sqrMagnitude = (base.TargetTransform.position - ThisTransform.position).sqrMagnitude;
			int attackID = 0;
			int skillID = 0;
			if (GetRightDistance(sqrMagnitude, out attackID, out skillID))
			{
				if (attackID != -1)
				{
					_owner.CurrentAttackIdx = attackID;
				}
				CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
				if (attackID != -1)
				{
					if (AiManager.Instance.ApplyAttackTicket(this))
					{
						ContinuousHurtCount = 0;
						CommandEvent(COMMAND_TYPE.KEY_PRESS, ButtonInput.BUTTONID.ATTACK);
					}
				}
				else
				{
					CommandEvent(COMMAND_TYPE.KEY_PRESS, ButtonInput.BUTTONID.SKILL1);
				}
			}
		}
		else
		{
			CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
		}
		return result;
	}

	public void UpdateRotation(float deltaTime)
	{
		CommandEvent(COMMAND_TYPE.STICK_PRESS, Vector3.zero);
		RotateToTarget(deltaTime);
	}

	public override void UpdateAttack(ref float timeCount, float deltaTime)
	{
		if (_inRotate)
		{
			RotateToTarget(deltaTime);
			if (timeCount > _rotateTime && !base.SeekEveryFrame)
			{
				timeCount = 0f;
				EndToRotateToTarget();
			}
			CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
		}
		_owner.UpdateRunSpeed();
	}

	public EW_FLY_STATE UpdateFly(ref float deltaTime)
	{
		return EW_FLY_STATE.FLY_IDLE;
	}

	public void OverrideData(EW_ENEMY_STATE_STAGE bossState)
	{
		AIStageOverrideData[] enemyAIStageOverrideDataArr = _enemyAIStageOverrideData._enemyAIStageOverrideDataArr;
		EnemyBossDragon enemyBossDragon = (EnemyBossDragon)_owner;
		if (enemyAIStageOverrideDataArr.Length - 1 >= (int)enemyBossDragon.BossState)
		{
			AIStageOverrideData aIStageOverrideData = enemyAIStageOverrideDataArr[(int)bossState];
			_holdTimeInIdleMax = aIStageOverrideData.IdleMax;
			_holdTimeInIdleMin = aIStageOverrideData.IdleMin;
			for (int i = 0; i < aIStageOverrideData.AttackWeightArr.Length; i++)
			{
				_attackWeightArray[i] = aIStageOverrideData.AttackWeightArr[i];
			}
			RestMinAttackAndSkillID();
		}
	}

	public void UpdateBossStageState()
	{
		AIStageOverrideData[] enemyAIStageOverrideDataArr = _enemyAIStageOverrideData._enemyAIStageOverrideDataArr;
		EnemyBossDragon enemyBossDragon = (EnemyBossDragon)_owner;
		int bossState = (int)enemyBossDragon.BossState;
		if (enemyAIStageOverrideDataArr.Length - 1 >= bossState && _owner.GetHpPercent() < enemyAIStageOverrideDataArr[bossState].HpPercent)
		{
			_owner.HitPoint = _owner.FullHpValue * enemyAIStageOverrideDataArr[bossState].HpPercent;
			enemyBossDragon.UpdateBossStage();
		}
	}

	public override void RemoveThreatTarget(ActionController targ)
	{
		_threadManager.RemoveThreatTarget(targ);
		if (base.TargetTransform == null)
		{
			EndToRotateToTarget();
			CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
		}
	}

	public override EW_STATE_LIST GetNextState(EW_STATE_LIST currentState, bool hitPlayer)
	{
		EW_STATE_LIST result = EW_STATE_LIST.STATE_IDLE;
		if (_hasSpecialAction && base.TargetActor != null)
		{
			if (currentState == EW_STATE_LIST.STATE_ATTACK)
			{
				if (hitPlayer)
				{
					int num = Random.Range(0, _specialActionWeight[_specialActionWeight.Length - 1]);
					int num2 = 1;
					for (int i = 1; i < _specialActionWeight.Length; i++)
					{
						if (num < _specialActionWeight[i])
						{
							num2 = i;
							break;
						}
					}
					switch (num2)
					{
					case 2:
						result = EW_STATE_LIST.STATE_PROVOCATE;
						break;
					case 1:
						result = EW_STATE_LIST.STATE_RUN;
						break;
					}
				}
				else
				{
					int num3 = Random.Range(0, _specialActionWeight[_specialActionWeight.Length - 2]);
					int num4 = 0;
					for (int j = 0; j < _specialActionWeight.Length - 1; j++)
					{
						if (num3 < _specialActionWeight[j])
						{
							num4 = j;
							break;
						}
					}
					switch (num4)
					{
					case 0:
						result = EW_STATE_LIST.STATE_IDLE;
						break;
					case 1:
						result = EW_STATE_LIST.STATE_RUN;
						break;
					}
				}
			}
			if (currentState == EW_STATE_LIST.STATE_HURT)
			{
				EnemyBossDragon enemyBossDragon = (EnemyBossDragon)_owner;
				result = ((enemyBossDragon.BossState != EW_ENEMY_STATE_STAGE.STAGE_3 && enemyBossDragon.BossState != EW_ENEMY_STATE_STAGE.STAGE_6) ? EW_STATE_LIST.STATE_RUN : EW_STATE_LIST.STATE_TIRED);
				if (ContinuousHurtCount >= _continuousHurtThreshold && (enemyBossDragon.BossState == EW_ENEMY_STATE_STAGE.STAGE_1 || enemyBossDragon.BossState == EW_ENEMY_STATE_STAGE.STAGE_4))
				{
					ContinuousHurtCount = 0;
					if (_godAttackIDS.Length > 0)
					{
						_owner.CurrentAttackIdx = _godAttackIDS[0];
					}
					result = EW_STATE_LIST.STATE_ATTACK;
					CommandEvent(COMMAND_TYPE.KEY_PRESS, ButtonInput.BUTTONID.ATTACK);
				}
			}
		}
		return result;
	}

	public override void OnEnterState(EW_STATE_LIST esl)
	{
		switch (esl)
		{
		case EW_STATE_LIST.STATE_IDLE:
			_holdTimeInIdle = Random.Range(_holdTimeInIdleMin, _holdTimeInIdleMax);
			break;
		case EW_STATE_LIST.STATE_ATTACK:
		{
			for (int i = 0; i < _godAttackIDS.Length; i++)
			{
				if (_owner.CurrentAttackIdx != _godAttackIDS[i])
				{
					continue;
				}
				_isGodAttacking = true;
				_owner.SetActionSwitchFlag(1);
				if (_owner.HasActionSwitchFlag(20) && _owner.IsMine)
				{
					if (PGSNetworkManager.UsingPGS)
					{
						_owner.SendRPC(_owner.name, _owner.GetComponent<ActionController>().GetType().FullName, "OnRPCSetBossIsGod", RPCMode.Others, true);
					}
					else
					{
						_owner.SendRPC("OnRPCSetBossIsGod", RPCMode.Others, true);
					}
				}
				break;
			}
			AiManager.Instance.AddAttackTicket(this);
			break;
		}
		case EW_STATE_LIST.STATE_RUN:
			break;
		}
	}

	public override void OnLeaveState(EW_STATE_LIST esl)
	{
		switch (esl)
		{
		case EW_STATE_LIST.STATE_IDLE:
			break;
		case EW_STATE_LIST.STATE_ATTACK:
		{
			base.SeekEveryFrame = false;
			EndToRotateToTarget();
			AiManager.Instance.RemoveAttackTicket(this);
			int attackID = 0;
			int skillID = 0;
			if (base.TargetTransform != null)
			{
				float sqrMagnitude = (base.TargetTransform.position - ThisTransform.position).sqrMagnitude;
				GetRightDistance(sqrMagnitude, out attackID, out skillID);
				if (attackID != -1)
				{
					_owner.CurrentAttackIdx = attackID;
				}
			}
			if (_godAttackIDS.Length <= 0 || !_isGodAttacking)
			{
				break;
			}
			_isGodAttacking = false;
			_owner.ClearActionSwitchFlag(1);
			if (_owner.HasActionSwitchFlag(20) && _owner.IsMine)
			{
				if (PGSNetworkManager.UsingPGS)
				{
					_owner.SendRPC(_owner.name, _owner.GetComponent<ActionController>().GetType().FullName, "OnRPCSetBossIsGod", RPCMode.Others, false);
					ContinuousHurtCount = 0;
					break;
				}
				_owner.SendRPC("OnRPCSetBossIsGod", RPCMode.Others, false);
			}
			ContinuousHurtCount = 0;
			break;
		}
		case EW_STATE_LIST.STATE_RUN:
			break;
		}
	}
}
