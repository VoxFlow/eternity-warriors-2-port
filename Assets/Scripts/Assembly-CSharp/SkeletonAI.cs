using UnityEngine;

public class SkeletonAI : AI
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
				if (attackID != -1)
				{
					_owner.CurrentAttackIdx = attackID;
				}
				Vector3 vector = base.TargetTransform.position - ThisTransform.position;
				vector.y = 0f;
				EW2U4Xf.Normalize(ref vector);
				CommandEvent(COMMAND_TYPE.STICK_RELEASE, vector);
				if (attackID != -1)
				{
					if (AiManager.Instance.ApplyAttackTicket(this))
					{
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
				if (timeCount > 2f)
				{
					timeCount -= 2f;
					Vector3 position = base.TargetTransform.position;
					position.y = 0f;
					int num = Random.Range(0, 2);
					if (num > 0)
					{
						position.x += Random.Range(_runInnerRaduis, _runOuterRaduis);
					}
					else
					{
						position.x -= Random.Range(_runInnerRaduis, _runOuterRaduis);
					}
					num = Random.Range(0, 2);
					if (num > 0)
					{
						position.z += Random.Range(_runInnerRaduis, _runOuterRaduis);
					}
					else
					{
						position.z -= Random.Range(_runInnerRaduis, _runOuterRaduis);
					}
					EW2U4NavAgent.SetDestination(_navAgent, position);
				}
				Vector3 speedDirection = vector;
				if (GetNavWay(ref speedDirection, _navAgent))
				{
					float num2 = EW2U4Xf.Angle(speedDirection, vector);
					result = ((num2 < 25f) ? EW_RUN_STATE.FORWARD : ((num2 > 100f) ? EW_RUN_STATE.BACK : ((num2 < 90f) ? EW_RUN_STATE.LEFT : EW_RUN_STATE.RIGHT)));
				}
				CommandEvent(COMMAND_TYPE.STICK_PRESS, speedDirection);
			}
			else
			{
				Vector3 vector2 = base.TargetTransform.position - ThisTransform.position;
				vector2.y = 0f;
				EW2U4Xf.Normalize(ref vector2);
				CommandEvent(COMMAND_TYPE.STICK_RELEASE, vector2);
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
