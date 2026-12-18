using System;
using UnityEngine;

[Serializable]
public class DashBase : MonoBehaviour
{
	public DashDetailInfo[] _info = new DashDetailInfo[4];

	protected float _seekTime;

	protected float _seekAngleSpeed;

	protected float _stepLastTime;

	protected ActionController _seekTarget;

	private EW_DASH_ACTION _dashStep;

	public ActionController _owner;

	public int _attackWeight = 50;

	public float _attackDistanceMin;

	public float _attackDistanceMax;

	public float _aspDamagePercent = 0.5f;

	public Material _bladeSlide;

	public DamageSetEnabled _damageSetEnabled;

	public bool _isHitTarget;

	private Vector3 _moveDirection;

	private int[] _aniCode;

	public Transform _thisTransform;

	[HideInInspector]
	public float _damageScale;

	public int DamageSet
	{
		get
		{
			return _damageSetEnabled._damageSet;
		}
	}

	private void Start()
	{
		_damageSetEnabled.UpdateDamageSet();
	}

	public bool IsEnabled()
	{
		float pCost = 0f;
		return _owner.HasEnoughPower((EW_STATE_LIST)_owner.CurrentState, out pCost);
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 14;
		if (_aniCode != null)
		{
			stateCode[num].code = _aniCode;
			return;
		}
		_aniCode = new int[_info.Length];
		for (int i = 0; i < _info.Length; i++)
		{
			_aniCode[i] = aniViewer.GetAniCode(_info[i]._aniName);
			if (_info[i]._isLoop)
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

	public void ChangeStep(EW_DASH_ACTION eda)
	{
		_seekTime = _info[(int)eda]._seekTime;
		_stepLastTime = _info[(int)eda]._stepLastTime;
		_damageScale = _info[(int)eda]._damageScale;
		_dashStep = eda;
		if (_info[(int)eda]._seekTarget && _owner.AI_NPC != null)
		{
			_seekTarget = _owner.AI_NPC.TargetActor;
		}
		else
		{
			_seekTarget = null;
		}
		_moveDirection = EW2U4Xf.Forward(_thisTransform);
		switch (eda)
		{
		case EW_DASH_ACTION.OVER:
			if ((bool)_owner.AI_NPC)
			{
				_owner.SetNextState(_owner.AI_NPC.GetNextState(EW_STATE_LIST.STATE_DASH, false));
			}
			else
			{
				_owner.SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			return;
		case EW_DASH_ACTION.PREPARE:
			_isHitTarget = false;
			break;
		}
		_owner.SetAni(EW_STATE_LIST.STATE_DASH, GetCodeIdx(_dashStep));
	}

	public void GetAspDamage(Attacker weapon0, Attacker asp)
	{
		asp.BaseValue = weapon0.BaseValue * _aspDamagePercent;
	}

	public void UpdateSeekTarget(DashDetailInfo ddi)
	{
		if (!(_seekTarget != null) || !ddi._seekTarget)
		{
			return;
		}
		if (_seekTime > 0f)
		{
			_seekTime -= Time.deltaTime;
			if (!_seekAngleSpeed.Equals(0f) && _seekTarget.IsAlive)
			{
				EW2U4Xf.Rotate(_thisTransform, Vector3.up, _seekAngleSpeed * Time.deltaTime);
				_moveDirection = EW2U4Xf.Forward(_thisTransform);
				_moveDirection += _owner._gravity;
			}
			return;
		}
		_seekTime = ddi._seekTime;
		_seekAngleSpeed = 0f;
		if (!(_seekTarget != null) || !_seekTarget.IsAlive)
		{
			return;
		}
		Vector3 vector = _seekTarget.thisTransform.position - _thisTransform.position;
		vector.y = 0f;
		float num = EW2U4Xf.Angle(vector, _moveDirection);
		if (vector.sqrMagnitude <= 0f)
		{
			_moveDirection = EW2U4Xf.Forward(_thisTransform);
		}
		else if (num < 1f)
		{
			EW2U4Xf.SetForward(_thisTransform, vector);
			_moveDirection = EW2U4Xf.Forward(_thisTransform);
		}
		else if (num < ddi._seekAngle)
		{
			EW2U4Xf.Normalize(ref vector);
			float num2 = _moveDirection.z * vector.x - _moveDirection.x * vector.z;
			if (num2 > 0f)
			{
				EW2U4Xf.Rotate(_thisTransform, Vector3.up, num * Time.deltaTime);
				_seekAngleSpeed = num;
			}
			else if (num2 < 0f)
			{
				EW2U4Xf.Rotate(_thisTransform, Vector3.up, (-num) * Time.deltaTime);
				_seekAngleSpeed = -num;
			}
			_moveDirection = EW2U4Xf.Forward(_thisTransform);
		}
		else
		{
			EW2U4Xf.Normalize(ref vector);
			float num3 = _moveDirection.z * vector.x - _moveDirection.x * vector.z;
			if (num3 > 0f)
			{
				EW2U4Xf.Rotate(_thisTransform, Vector3.up, ddi._seekAngle * Time.deltaTime);
				_seekAngleSpeed = ddi._seekAngle;
			}
			else if (num3 < 0f)
			{
				EW2U4Xf.Rotate(_thisTransform, Vector3.up, (-ddi._seekAngle) * Time.deltaTime);
				_seekAngleSpeed = -ddi._seekAngle;
			}
			_moveDirection = EW2U4Xf.Forward(_thisTransform);
		}
		_moveDirection += _owner._gravity;
	}

	public void UpdateLogic(float len)
	{
		DashDetailInfo dashDetailInfo = _info[(int)_dashStep];
		if (dashDetailInfo._stepLastTime > 0f && _stepLastTime > 0f)
		{
			_stepLastTime -= Time.deltaTime;
			if (_stepLastTime <= 0f && _dashStep < EW_DASH_ACTION.MAX)
			{
				ChangeStep(_dashStep + 1);
			}
		}
		if (_owner.AniViewer.AllOver())
		{
			if (_dashStep == EW_DASH_ACTION.PREPARE)
			{
				ChangeStep(EW_DASH_ACTION.HOLD);
			}
			else if (_dashStep == EW_DASH_ACTION.FIRE)
			{
				ChangeStep(EW_DASH_ACTION.OVER);
			}
		}
		if (dashDetailInfo._isSpeedMove)
		{
			_owner._charController.Move(_moveDirection * dashDetailInfo._moveSpeed * Time.deltaTime);
		}
		UpdateSeekTarget(dashDetailInfo);
	}

	public void OnAniOver(int param)
	{
		if (_dashStep == EW_DASH_ACTION.HOLD && _isHitTarget)
		{
			ChangeStep(EW_DASH_ACTION.FIRE);
		}
	}

	public void OnHitTarget()
	{
		if (_dashStep == EW_DASH_ACTION.HOLD)
		{
			ChangeStep(EW_DASH_ACTION.FIRE);
		}
	}

	public int GetCodeIdx(EW_DASH_ACTION eda)
	{
		return (int)eda;
	}
}
