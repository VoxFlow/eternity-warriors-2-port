using UnityEngine;

public class ArcherAI : AI
{
	private UnityEngine.AI.NavMeshAgent _navAgent;

	public override void Awake()
	{
		ThisTransform = base.transform.parent.transform;
		_threadManager = new THREAT_ACTOR();
		_navAgent = ThisTransform.GetComponent<UnityEngine.AI.NavMeshAgent>();
		EW2U4NavAgent.Stop(_navAgent, true);
		EW2U4NavAgent.SetUpdatePosition(_navAgent, false); // CD-006 v6: through the shim (the 4.2.1 port when switched on)
		EW2U4NavAgent.SetUpdateRotation(_navAgent, false);
		_attackSafeDistanceSqrt = _attackSafeDistance * _attackSafeDistance;
	}

	public override void EnterRun(ref float timeCount)
	{
		timeCount = _holdTimeInRun;
		_inAttackPre = false;
		Vector3 vector = ((!(base.TargetTransform != null)) ? EW2U4Xf.Forward(ThisTransform) : (base.TargetTransform.position - ThisTransform.position));
		vector.y = 0f;
		EW2U4Xf.Normalize(ref vector);
		CommandEvent(COMMAND_TYPE.STICK_PRESS, vector);
		if (base.TargetTransform != null)
		{
			EW2U4NavAgent.SetDestination(_navAgent, base.TargetTransform.position);
		}
	}

	public override void EnterRunRandom(ref float timeCount)
	{
		_holdTimeInRunRandom = Random.Range(_holdTimeInRunRandomMin, _holdTimeInRunRandomMax);
		timeCount = _holdTimeInRunRandom;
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
				EW2U4NavAgent.SetDestination(_navAgent, base.TargetTransform.position);
				CommandEvent(COMMAND_TYPE.STICK_PRESS, EW2U4Xf.Forward(ThisTransform));
			}
		}
	}

	public override EW_RUN_STATE UpdateRun(ref float timeCount)
	{
		EW_RUN_STATE result = EW_RUN_STATE.NORMAL;
		if ((bool)base.TargetTransform)
		{
			float sqrMagnitude = (base.TargetTransform.position - ThisTransform.position).sqrMagnitude;
			int attackID = 0;
			int skillID = 0;
			if (!GetRightDistance(sqrMagnitude, out attackID, out skillID))
			{
				if (timeCount > 0.2f)
				{
					timeCount -= 0.2f;
				}
				Vector3 speedDirection = base.TargetTransform.position - ThisTransform.position;
				speedDirection.y = 0f;
				EW2U4Xf.Normalize(ref speedDirection);
				EW2U4NavAgent.SetDestination(_navAgent, base.TargetTransform.position + EW2U4Xf.Forward(base.TargetTransform));
				GetNavWay(ref speedDirection, _navAgent);
				CommandEvent(COMMAND_TYPE.STICK_PRESS, speedDirection);
			}
			else
			{
				_owner.CurrentAttackIdx = attackID;
				Vector3 vector = base.TargetTransform.position - ThisTransform.position;
				vector.y = 0f;
				EW2U4Xf.Normalize(ref vector);
				CommandEvent(COMMAND_TYPE.STICK_RELEASE, vector);
				if (AiManager.Instance.ApplyAttackTicket(this))
				{
					CommandEvent(COMMAND_TYPE.KEY_PRESS, ButtonInput.BUTTONID.ATTACK);
				}
			}
		}
		else
		{
			CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
		}
		return result;
	}

	public override EW_RUN_STATE UpdateRandomRun(ref float timeCount)
	{
		EW_RUN_STATE result = EW_RUN_STATE.FORWARD;
		if ((bool)base.TargetTransform)
		{
			_holdTimeInRunRandom -= Time.deltaTime;
			if (_holdTimeInRunRandom > 0f)
			{
				Vector3 vector = base.TargetTransform.position - ThisTransform.position;
				vector.y = 0f;
				EW2U4Xf.SetForward(ThisTransform, vector);
				EW2U4Xf.Normalize(ref vector);
				if (timeCount > 1f)
				{
					timeCount -= 1f;
					float num = EW2U4Xf.Angle(-EW2U4Xf.Forward(base.TargetTransform), vector);
					Vector3 speedDirection = Vector3.zero;
					if ((base.TargetTransform.position - ThisTransform.position).sqrMagnitude > _attackSafeDistanceSqrt || !GetNavWay(ref speedDirection, _navAgent))
					{
						Vector3 vector2 = base.TargetTransform.position - ThisTransform.position;
						vector2.y = 0f;
						EW2U4Xf.Normalize(ref vector2);
						CommandEvent(COMMAND_TYPE.STICK_RELEASE, vector2);
					}
					else
					{
						Vector3 position = base.TargetTransform.position;
						position.y = 0f;
						int num2 = Random.Range((int)num + 45, (int)num + 360 - 45);
						if (num2 >= 360)
						{
							num2 -= 360;
						}
						float num3 = Random.Range(_runInnerRaduis, _runOuterRaduis);
						position.x += num3 * Mathf.Sin(num2);
						position.z += num3 * Mathf.Cos(num2);
						EW2U4NavAgent.SetDestination(_navAgent, position);
						num = EW2U4Xf.Angle(speedDirection, vector);
						result = ((num < 25f) ? EW_RUN_STATE.FORWARD : ((num > 100f) ? EW_RUN_STATE.BACK : ((num < 90f) ? EW_RUN_STATE.LEFT : EW_RUN_STATE.RIGHT)));
						CommandEvent(COMMAND_TYPE.STICK_PRESS, speedDirection);
					}
				}
			}
			else
			{
				Vector3 vector3 = base.TargetTransform.position - ThisTransform.position;
				vector3.y = 0f;
				EW2U4Xf.Normalize(ref vector3);
				CommandEvent(COMMAND_TYPE.STICK_RELEASE, vector3);
			}
		}
		else
		{
			CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
		}
		return result;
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
		}
	}

	public override void OnEnterState(EW_STATE_LIST esl)
	{
		switch (esl)
		{
		case EW_STATE_LIST.STATE_IDLE:
			_holdTimeInIdle = Random.Range(_holdTimeInIdleMin, _holdTimeInIdleMax);
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			AiManager.Instance.AddAttackTicket(this);
			break;
		case EW_STATE_LIST.STATE_RUN:
			break;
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
					float num = (float)((base.TargetTransform.position - ThisTransform.position).sqrMagnitude - _attackSafeDistanceSqrt); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
					result = ((!(num > 0f)) ? EW_STATE_LIST.STATE_RUNRANDOM : EW_STATE_LIST.STATE_IDLE);
				}
				else
				{
					float num2 = (float)((base.TargetTransform.position - ThisTransform.position).sqrMagnitude - _attackSafeDistanceSqrt); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
					result = ((!(num2 > 0f)) ? EW_STATE_LIST.STATE_RUNRANDOM : EW_STATE_LIST.STATE_IDLE);
				}
			}
			if (currentState == EW_STATE_LIST.STATE_HURT)
			{
				result = EW_STATE_LIST.STATE_RUN;
			}
		}
		return result;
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
			break;
		}
		case EW_STATE_LIST.STATE_RUN:
			break;
		}
	}
}
