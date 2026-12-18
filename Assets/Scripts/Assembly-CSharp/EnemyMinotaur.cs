using System.Collections;
using UnityEngine;

public class EnemyMinotaur : ActionController
{
	protected override void Awake()
	{
		base.Awake();
		if (PGSNetworkManager.UsingPGS && base.gameObject.tag == "Untagged")
		{
			base.gameObject.tag = "enemy";
		}
	}

	public override void ButtonAction(bool isPress, ButtonInput.BUTTONID buttonId)
	{
		switch (buttonId)
		{
		case ButtonInput.BUTTONID.ATTACK:
			_attackIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.SKILL1:
			_skillIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.SKILL2:
			_defenseIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.MAX:
			_attackIsPress = isPress;
			_skillIsPress = isPress;
			_defenseIsPress = isPress;
			break;
		}
		switch (_currentState)
		{
		case EW_STATE_LIST.STATE_IDLE:
		case EW_STATE_LIST.STATE_RUN:
			if (_defenseIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_DEFENCE);
			}
			else if (_skillIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_DASH);
			}
			else if (_attackIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_ATTACK);
			}
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			if (_defenseIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_DEFENCE))
				{
					base.AttackCanSwitch = false;
				}
			}
			else if (_skillIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_DASH))
				{
					base.AttackCanSwitch = false;
				}
			}
			else if (_attackIsPress && base.AttackCanSwitch)
			{
				base.AttackCanSwitch = false;
				base.CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
				base.AniViewer.OnChangeState(_stateCode[(int)_currentState].code[base.CurrentAniCodeIdx]);
				_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
			}
			break;
		}
		_actionKeyIsPress = _attackIsPress || _skillIsPress || _defenseIsPress;
	}

	public override void ConsiderNextState(EW_STATE_LIST defaultState, bool condition)
	{
		if (_skillIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DASH);
		}
		else if (_defenseIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DEFENCE);
		}
		else if (_chargeIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DEFENCE);
		}
		else if (_attackIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_ATTACK);
		}
		else if (_directionKeyIsPress)
		{
			if (SetNextState(EW_STATE_LIST.STATE_RUN))
			{
				_directionKeyIsPress = true;
			}
		}
		else if (condition)
		{
			SetNextState(defaultState);
		}
	}

	protected override void ChangeState(EW_STATE_LIST Function)
	{
		switch (Function)
		{
		case EW_STATE_LIST.STATE_IDLE:
			StartCoroutine(STATE_IDLE());
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			StartCoroutine(STATE_ATTACK());
			break;
		case EW_STATE_LIST.STATE_RUN:
			StartCoroutine(STATE_RUN());
			break;
		case EW_STATE_LIST.STATE_SKILL:
			StartCoroutine(STATE_SKILL());
			break;
		case EW_STATE_LIST.STATE_HURT:
			StartCoroutine(STATE_HURT());
			break;
		case EW_STATE_LIST.STATE_DIE:
			StartCoroutine(STATE_DIE());
			break;
		case EW_STATE_LIST.STATE_BORN:
			StartCoroutine(STATE_BORN());
			break;
		case EW_STATE_LIST.STATE_THREADHOLD:
			StartCoroutine(STATE_THREADHOLD());
			break;
		case EW_STATE_LIST.STATE_DESTORY:
			StartCoroutine(STATE_DESTORY());
			break;
		case EW_STATE_LIST.STATE_STAND:
			StartCoroutine(STATE_STAND());
			break;
		case EW_STATE_LIST.STATE_DEFENCE:
			StartCoroutine(STATE_DEFENCE());
			break;
		case EW_STATE_LIST.STATE_PROVOCATE:
			StartCoroutine(STATE_PROVOCATE());
			break;
		case EW_STATE_LIST.STATE_RUNRANDOM:
			StartCoroutine(STATE_RUNRANDOM());
			break;
		case EW_STATE_LIST.STATE_REVIVE:
			StartCoroutine(STATE_REVIVE());
			break;
		case EW_STATE_LIST.STATE_DASH:
			StartCoroutine(STATE_DASH());
			break;
		default:
			Debug.LogError("miss state function");
			StartCoroutine(STATE_IDLE());
			break;
		}
	}

	protected IEnumerator STATE_DASH()
	{
		_beHitType = EW_HIT_TYPE.NORMAL;
		ClearHitBackList();
		AttackEnd(6);
		base.SkillHitType = EW_HIT_TYPE.NORMAL;
		_attackIsPress = false;
		ResetAttackCombo();
		_currentState = EW_STATE_LIST.STATE_DASH;
		UpdateRotation();
		_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, global::Glu.EngineCompat.EW2U4Delegate.Of(_dashBase, __ew2t => new AnimationViewer.EventHandle(__ew2t.OnAniOver), "OnAniOver"));
		base.AniViewer.ConnectFuntion(ref base.AniViewer.ChangeGameSpeed, base.ChangeGameSpeed);
		SetActionSwitchFlag(5);
		SetActionSwitchFlag(7);
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		base.AttackCanSwitch = false;
		_dashBase.ChangeStep(EW_DASH_ACTION.PREPARE);
		while (_inState)
		{
			float len = Mathf.Abs(_attackNodeTransform.localPosition.z) - _attackOffset;
			if (len < 0f)
			{
				len = 0f;
			}
			_dashBase.UpdateLogic(len);
			_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
			yield return null;
		}
		ClearActionSwitchFlag(5);
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(7);
		ClearActionSwitchFlag(0);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, global::Glu.EngineCompat.EW2U4Delegate.Of(_dashBase, __ew2t => new AnimationViewer.EventHandle(__ew2t.OnAniOver), "OnAniOver"));
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.ChangeGameSpeed, base.ChangeGameSpeed);
		UpdateRotation();
		base.SkillHitType = EW_HIT_TYPE.NORMAL;
		ChangeState(_nextState);
		ChangeGameSpeed(100);
		AttackEnd(6);
	}

	protected override IEnumerator STATE_ATTACK()
	{
		_beHitType = EW_HIT_TYPE.NORMAL;
		if (_allAttack != null && _allAttack.Length != 0)
		{
			_orgTransform = null;
			_currentState = EW_STATE_LIST.STATE_ATTACK;
			AttackEnd(6);
			UpdateRotation();
			ResetSkillCombo();
			_skillIsPress = false;
			_isHitPlayer = false;
			_hit_params[17] = 1f;
			_attackCanSwitch = false;
			int rr = (int)_currentState;
			base.CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
			_allAttack[_currentAttackIdx].InitStateAni(ref _stateCode, ref _aniViewer);
			if (!_allAttack[_currentAttackIdx].CurrentAttackBeRange)
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
			}
			else
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], EW_ANI_EVENT_TYPE.FIRE_BULLET, _allAttack[_currentAttackIdx].CurrentBulletID);
			}
			_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, base.AttackAniOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsOver, base.AttackOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, base.FireRangeDamage);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.SetWeaponNode, base.ActiveWeapon);
			SetActionSwitchFlag(5);
			SetActionSwitchFlag(16);
			SetActionSwitchFlag(15);
			_moveSpeed = Vector3.zero;
			_nextState = EW_STATE_LIST.STATE_THREADHOLD;
			_inState = true;
			if ((bool)_AI)
			{
				_AI.OnEnterState(EW_STATE_LIST.STATE_ATTACK);
			}
			float timeCount = 0f;
			while (_inState)
			{
				if ((bool)_AI)
				{
					timeCount += Time.deltaTime;
					_AI.UpdateAttack(ref timeCount, Time.deltaTime);
				}
				Vector3 movement = EW2U4Xf.Forward(thisTransform);
				movement.y = 0f;
				EW2U4Xf.Normalize(ref movement);
				float len = Mathf.Abs(_attackNodeTransform.localPosition.z) - _attackOffset;
				if (len < 0f)
				{
					len = 0f;
				}
				movement *= len;
				_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
				movement.y = _gravity.y;
				_charController.Move(movement);
				if (_attackIsPress && base.AttackCanSwitch)
				{
					base.AttackCanSwitch = false;
					_attackIsPress = false;
					base.CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
					base.AniViewer.OnChangeState(_stateCode[(int)_currentState].code[base.CurrentAniCodeIdx]);
					_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
				}
				yield return null;
			}
			ClearActionSwitchFlag(5);
			ClearActionSwitchFlag(16);
			ClearActionSwitchFlag(15);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, base.AttackAniOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsOver, base.AttackOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, base.FireRangeDamage);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.SetWeaponNode, base.ActiveWeapon);
			if ((bool)_AI)
			{
				_AI.OnLeaveState(EW_STATE_LIST.STATE_ATTACK);
				ButtonAction(false, ButtonInput.BUTTONID.MAX);
			}
			ChangeGameSpeed(100);
			UpdateRotation();
			ChangeState(_nextState);
			AttackEnd(6);
			_isHitPlayer = false;
			if (_orgTransform != null)
			{
				SetWeaponNode(_changeWeaponType, _orgTransform);
			}
		}
		else
		{
			ChangeState(EW_STATE_LIST.STATE_IDLE);
		}
	}
}
