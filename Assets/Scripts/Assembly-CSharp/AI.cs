using System;
using System.Collections.Generic;
using UnityEngine;

public class AI : MonoBehaviour
{
	public delegate void KeyHandle(bool isPress, ButtonInput.BUTTONID BUTTONID);

	public delegate void StickHandle(bool isPress, Vector3 dir);

	public float _holdTimeInIdleMax = 2f;

	public float _holdTimeInIdleMin = 3f;

	public float _holdTimeInRunMax = 2f;

	public float _holdTimeInRunMin = 3f;

	public float _holdTimeInIdle = 3f;

	public float _holdTimeInRun = 0.3f;

	public float _holdTimeInRunRandomMin = 4f;

	public float _holdTimeInRunRandomMax = 6f;

	protected float _holdTimeInRunRandom = 2f;

	public int _attackWeight = 1;

	public int _skillWeight;

	public ActionController _owner;

	public bool _hasSpecialAction;

	public int _chanceForIdle;

	public int _chanceForProvocate;

	public int _chanceForRunRandom;

	public int _chanceForDefense;

	public float _defenseDistanceMax;

	private bool _beActive;

	public Transform ThisTransform;

	protected float[] _attackDistanceSqrtMin;

	protected float[] _attackDistanceSqrtMax;

	protected float[] _skillDistanceSqrtMin;

	protected float[] _skillDistanceSqrtMax;

	public float _angleSpeed = 1800f;

	public float _rotateTime = 0.3f;

	public float _runOuterRaduis;

	public float _runInnerRaduis;

	protected float _runOuterRaduisSqrt;

	protected float _runInnerRaduisSqrt;

	protected bool _seekEveryFrame;

	protected bool _inRotate;

	protected bool _TraceDirectly;

	protected THREAT_ACTOR _threadManager;

	protected PathFind _pathFinder;

	protected bool _inAttackPre;

	protected int _actionSwitchFlag;

	protected bool _beInTargDistance;

	public KeyHandle KeyPress;

	public StickHandle StickPress;

	public bool _ignoreTicket;

	protected int[] _attackWeightArray;

	protected int[] _skillWeightArray;

	protected string[] _skillName;

	protected int[] _specialActionWeight;

	protected int _minAttackID = -1;

	protected int _minSkillID = -1;

	public float _attackSafeDistance;

	public float _attackSafeDistanceSqrt;

	public bool SeekEveryFrame
	{
		get
		{
			return _seekEveryFrame;
		}
		set
		{
			_seekEveryFrame = value;
		}
	}

	public Transform TargetTransform
	{
		get
		{
			if (_threadManager != null && _threadManager.CurrentTarget != null)
			{
				return _threadManager.CurrentTarget;
			}
			return null;
		}
	}

	public ActionController TargetActor
	{
		get
		{
			if (_threadManager != null && _threadManager.CurrentTarget != null)
			{
				return _threadManager.CurrentActor;
			}
			return null;
		}
	}

	protected bool BeActive
	{
		get
		{
			return _beActive;
		}
		set
		{
			_beActive = false;
		}
	}

	public bool HasActionSwitchFlag(int iValue)
	{
		return (_actionSwitchFlag & (1 << iValue)) != 0;
	}

	public void SetActionSwitchFlag(int iValue)
	{
		_actionSwitchFlag |= 1 << iValue;
	}

	public void ClearActionSwitchFlag(int iValue)
	{
		_actionSwitchFlag &= ~(1 << iValue);
	}

	public virtual void Awake()
	{
		ThisTransform = base.transform.parent.transform;
		_threadManager = new THREAT_ACTOR();
	}

	public void Reset()
	{
		_threadManager.Clear();
		KeyPress = null;
		StickPress = null;
	}

	public void ConnectFuntion(ref KeyHandle src, KeyHandle targ)
	{
		src = (KeyHandle)Delegate.Combine(src, targ);
	}

	public void DisconnectFuntion(ref KeyHandle src, KeyHandle targ)
	{
		src = (KeyHandle)Delegate.Remove(src, targ);
	}

	public void ConnectFuntion(ref StickHandle src, StickHandle targ)
	{
		src = (StickHandle)Delegate.Combine(src, targ);
	}

	public void DisconnectFuntion(ref StickHandle src, StickHandle targ)
	{
		src = (StickHandle)Delegate.Remove(src, targ);
	}

	public void SetThreat(float damage, ActionController targ)
	{
		_threadManager.SetThreat(damage, targ);
	}

	public virtual void RemoveThreatTarget(ActionController targ)
	{
		_threadManager.RemoveThreatTarget(targ);
		if (TargetTransform == null)
		{
			EndToRotateToTarget();
			CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
			CommandEvent(COMMAND_TYPE.KEY_RELEASE, ButtonInput.BUTTONID.ATTACK);
		}
	}

	public void BeginToRotateToTarget()
	{
		_inRotate = true;
	}

	public void EndToRotateToTarget()
	{
		_inRotate = false;
	}

	public void OnDestroy()
	{
		KeyPress = null;
		StickPress = null;
	}

	public void RotateToTarget(float deltaTime)
	{
		if (!(TargetTransform != null))
		{
			return;
		}
		// CD-033 v4.1 (review m2): the first frame of a turn (RotateToTarget not called the frame before) turns the full _angleSpeed,
		// as the original did on its first frame; then _angleSpeed per shipped 30 fps frame
		bool first = Glu.EngineCompat.EW2FrameRate.FirstPass(ref _ew2TurnFrame, Time.frameCount);   // v4.2: a second call in the same frame continues the turn
		Vector3 forward = TargetTransform.position - ThisTransform.position;
		forward.y = 0f;
		EW2U4Xf.Normalize(ref forward);
		if (EW2U4Xf.Angle(EW2U4Xf.Forward(TargetTransform), EW2U4Xf.Forward(ThisTransform)) > 5f)
		{
			if (!forward.Equals(Vector3.zero))
			{
				Quaternion to = EW2U4Xf.LookRotation(forward, Vector3.up);
				EW2U4Xf.SetRot(ThisTransform, EW2U4Xf.RotateTowards(EW2U4Xf.Rot(ThisTransform), to, Glu.EngineCompat.EW2FrameRate.StepFrom(_angleSpeed, ref first))); // CD-033 v4: _angleSpeed degrees per shipped 30 fps frame
			}
		}
		else if (!forward.Equals(Vector3.zero))
		{
			EW2U4Xf.SetForward(ThisTransform, forward);
		}
	}

	public void InitSkillModule(SkillBase[] sb, DashBase db)
	{
		int num = 0;
		if (sb != null)
		{
			num = sb.Length;
		}
		if (db != null)
		{
			num++;
		}
		if (num <= 0)
		{
			return;
		}
		_skillWeightArray = new int[num];
		_skillName = new string[num];
		_skillDistanceSqrtMin = new float[num];
		_skillDistanceSqrtMax = new float[num];
		int i = 0;
		if (sb != null)
		{
			for (i = 0; i < sb.Length; i++)
			{
				_skillWeightArray[i] = sb[i]._attackWeight;
				_skillDistanceSqrtMin[i] = sb[i]._attackDistanceMin * sb[i]._attackDistanceMin;
				_skillDistanceSqrtMax[i] = sb[i]._attackDistanceMax * sb[i]._attackDistanceMax;
				_skillName[i] = "SkillBase";
			}
		}
		if (db != null)
		{
			_skillWeightArray[i] = db._attackWeight;
			_skillName[i] = "DashBase";
			_skillDistanceSqrtMin[i] = db._attackDistanceMin * db._attackDistanceMin;
			_skillDistanceSqrtMax[i] = db._attackDistanceMax * db._attackDistanceMax;
			i++;
		}
	}

	public bool GetNavWay(ref Vector3 speedDirection, UnityEngine.AI.NavMeshAgent navAgent)
	{
		if (EW2U4NavAgent.HasPath(navAgent) && !float.IsNaN(EW2U4NavAgent.DesiredVelocity(navAgent).x) && !float.IsNaN(EW2U4NavAgent.DesiredVelocity(navAgent).y) && !float.IsNaN(EW2U4NavAgent.DesiredVelocity(navAgent).z))
		{
			speedDirection = EW2U4NavAgent.DesiredVelocity(navAgent);
			speedDirection.y = 0f;
			return true;
		}
		return false;
	}

	public void InitAttackModule(ref AttackBase[] ab)
	{
		if (ab != null && ab.Length != 0)
		{
			_attackWeightArray = new int[ab.Length];
			_attackWeightArray[0] = ab[0]._attackWeight;
			for (int i = 1; i < _attackWeightArray.Length; i++)
			{
				_attackWeightArray[i] = ab[i]._attackWeight;
			}
			_attackDistanceSqrtMin = new float[ab.Length];
			_attackDistanceSqrtMax = new float[ab.Length];
			for (int j = 0; j < _attackDistanceSqrtMin.Length; j++)
			{
				_attackDistanceSqrtMin[j] = ab[j]._attackDistanceMin * ab[j]._attackDistanceMin;
				_attackDistanceSqrtMax[j] = ab[j]._attackDistanceMax * ab[j]._attackDistanceMax;
			}
		}
		if (_hasSpecialAction)
		{
			_specialActionWeight = new int[3];
			_specialActionWeight[0] = _chanceForIdle;
			_specialActionWeight[1] = _specialActionWeight[0] + _chanceForRunRandom;
			_specialActionWeight[2] = _specialActionWeight[1] + _chanceForProvocate;
		}
	}

	public void Update()
	{
		if (!CombatController._inPause && (bool)TargetTransform && (!TargetActor.IsAlive || TargetActor.CurrentState == 19))
		{
			RemoveThreatTarget(TargetActor);
		}
	}

	protected int GetActionID(float[] amin, float[] amax, int[] weight, float disSqrt, int minid)
	{
		int result = -1;
		if (amin == null || amin.Length <= 0)
		{
			return result;
		}
		if (minid > -1 && disSqrt < amin[minid])
		{
			result = minid;
		}
		else
		{
			int num = 0;
			for (int i = 0; i < amin.Length; i++)
			{
				if (!(disSqrt >= amin[i]) || !(disSqrt <= amax[i]) || _attackWeightArray[i] < 0)
				{
					continue;
				}
				if (num == 0 && weight[i] >= 0)
				{
					result = i;
					num = UnityEngine.Random.Range(0, weight[i] + 1);
					continue;
				}
				int num2 = UnityEngine.Random.Range(0, weight[i] + 1);
				if (num2 > num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	public void RestMinAttackAndSkillID()
	{
		float num = 65535f;
		_minAttackID = -1;
		int num2 = 0;
		if (_attackDistanceSqrtMin != null)
		{
			for (num2 = 0; num2 < _attackDistanceSqrtMin.Length; num2++)
			{
				if (num > _attackDistanceSqrtMin[num2] && _attackWeightArray[num2] >= 0)
				{
					num = _attackDistanceSqrtMin[num2];
					_minAttackID = num2;
				}
			}
		}
		num = 65535f;
		_minSkillID = -1;
		if (_skillDistanceSqrtMin == null)
		{
			return;
		}
		for (num2 = 0; num2 < _skillDistanceSqrtMin.Length; num2++)
		{
			if (num > _skillDistanceSqrtMin[num2] && _skillWeightArray[num2] >= 0)
			{
				num = _skillDistanceSqrtMin[num2];
				_minSkillID = num2;
			}
		}
	}

	// CD-033 v4: the shipped game made this decision (and drew its two Random rolls) once per rendered 30 fps frame. Off the shipped
	// pacing it is made once per 1/30 s window, and the window's decision is returned for the other frames in it (no extra rolls).
	// Calls in a frame that does not follow the previous call's frame start a new window (no stale decision after a pause).
	private float _ew2RangeWindow;
	private int _ew2RangeFrame = -10;
	private int _ew2TurnFrame = -10;   // CD-033 v4.1: the last frame RotateToTarget turned
	private bool _ew2RangeDue;
	private bool _ew2RangeOk;
	private int _ew2RangeAttack;
	private int _ew2RangeSkill;

	public bool GetRightDistance(float disSqrt, out int attackID, out int skillID)
	{
		if (!Glu.EngineCompat.EW2FrameRate.Shipped)
		{
			int f = Time.frameCount;
			if (f != _ew2RangeFrame)
			{
				if (f != _ew2RangeFrame + 1) _ew2RangeWindow = Glu.EngineCompat.EW2FrameRate.Start;
				_ew2RangeDue = Glu.EngineCompat.EW2FrameRate.ShippedFrameDueFrom(ref _ew2RangeWindow);
				_ew2RangeFrame = f;
			}
			if (!_ew2RangeDue)
			{
				attackID = _ew2RangeAttack;
				skillID = _ew2RangeSkill;
				return _ew2RangeOk;
			}
			_ew2RangeOk = GetRightDistanceShipped(disSqrt, out attackID, out skillID);
			_ew2RangeAttack = attackID;
			_ew2RangeSkill = skillID;
			return _ew2RangeOk;
		}
		return GetRightDistanceShipped(disSqrt, out attackID, out skillID);
	}

	private bool GetRightDistanceShipped(float disSqrt, out int attackID, out int skillID)
	{
		attackID = GetActionID(_attackDistanceSqrtMin, _attackDistanceSqrtMax, _attackWeightArray, disSqrt, _minAttackID);
		skillID = GetActionID(_skillDistanceSqrtMin, _skillDistanceSqrtMax, _skillWeightArray, disSqrt, _minSkillID);
		int num = UnityEngine.Random.Range(0, _attackWeight);
		int num2 = UnityEngine.Random.Range(0, _skillWeight);
		if (attackID == -1 && skillID == -1)
		{
			return false;
		}
		if (attackID == -1 || skillID == -1)
		{
			return true;
		}
		if (_attackWeight <= 0)
		{
			attackID = -1;
			return true;
		}
		if (_skillWeight <= 0)
		{
			skillID = -1;
			return true;
		}
		if (num <= num2)
		{
			attackID = -1;
			return true;
		}
		skillID = -1;
		return true;
	}

	public virtual void EnterRun(ref float timeCount)
	{
	}

	public virtual void EnterRunRandom(ref float timeCount)
	{
	}

	public virtual void EnterIdle(ref float timeCount)
	{
		CommandEvent(COMMAND_TYPE.STICK_RELEASE, Vector3.zero);
	}

	public virtual void UpdateIdle(ref float timeCount)
	{
	}

	public virtual EW_STATE_LIST GetNextState(EW_STATE_LIST currentState, bool hitPlayer)
	{
		EW_STATE_LIST result = EW_STATE_LIST.STATE_IDLE;
		if (_hasSpecialAction && TargetActor != null)
		{
			if (currentState == EW_STATE_LIST.STATE_ATTACK)
			{
				if (hitPlayer)
				{
					int num = UnityEngine.Random.Range(_specialActionWeight[1], _specialActionWeight[_specialActionWeight.Length - 1]);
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
						result = EW_STATE_LIST.STATE_RUNRANDOM;
						break;
					}
				}
				else
				{
					int num3 = UnityEngine.Random.Range(0, _specialActionWeight[_specialActionWeight.Length - 2]);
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
						CommandEvent(COMMAND_TYPE.STICK_RELEASE, EW2U4Xf.Forward(ThisTransform));
						break;
					case 1:
						result = EW_STATE_LIST.STATE_RUNRANDOM;
						break;
					}
				}
			}
			if (currentState == EW_STATE_LIST.STATE_HURT)
			{
				result = EW_STATE_LIST.STATE_RUN;
			}
		}
		return result;
	}

	public void InitThreadManager()
	{
		_threadManager.Clear();
		List<ActionController> list = new List<ActionController>();
		foreach (GameObject player in CombatController.Instance.Players)
		{
			ActionController component = player.GetComponent<ActionController>();
			if (component.IsAlive)
			{
				list.Add(component);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = 0;
		ActionController actionController = list[0];
		_threadManager.SetThreat(1f, actionController);
		float num2 = (actionController.thisTransform.position - ThisTransform.position).sqrMagnitude;
		for (int i = 1; i < list.Count; i++)
		{
			actionController = list[i];
			_threadManager.SetThreat(1f, actionController);
			float sqrMagnitude = (actionController.thisTransform.position - ThisTransform.position).sqrMagnitude;
			if (sqrMagnitude < num2)
			{
				num = i;
				num2 = sqrMagnitude;
			}
		}
		if (num > 0 && list.Count > 1)
		{
			actionController = list[num];
			_threadManager.SetThreat(2f, actionController);
		}
	}

	public virtual EW_RUN_STATE UpdateRun(ref float timeCount)
	{
		return EW_RUN_STATE.NORMAL;
	}

	public virtual EW_RUN_STATE UpdateRandomRun(ref float timeCount)
	{
		return EW_RUN_STATE.NORMAL;
	}

	public virtual void UpdateAttack(ref float timeCount, float deltaTime)
	{
	}

	public virtual void OnEnterState(EW_STATE_LIST esl)
	{
	}

	public virtual void OnLeaveState(EW_STATE_LIST esl)
	{
	}

	protected void Init()
	{
	}

	public void CommandEvent(COMMAND_TYPE cmt, object param1)
	{
		if (_owner == null || _owner.HasActionSwitchFlag(14))
		{
			return;
		}
		switch (cmt)
		{
		case COMMAND_TYPE.STICK_PRESS:
		{
			Vector3 dir2 = (Vector3)param1;
			if (StickPress != null)
			{
				StickPress(true, dir2);
			}
			break;
		}
		case COMMAND_TYPE.STICK_RELEASE:
		{
			Vector3 dir = (Vector3)param1;
			if (StickPress != null)
			{
				StickPress(false, dir);
			}
			break;
		}
		case COMMAND_TYPE.KEY_PRESS:
		{
			ButtonInput.BUTTONID bUTTONID2 = (ButtonInput.BUTTONID)(int)param1;
			if (KeyPress != null)
			{
				KeyPress(true, bUTTONID2);
			}
			break;
		}
		case COMMAND_TYPE.KEY_RELEASE:
		{
			ButtonInput.BUTTONID bUTTONID = (ButtonInput.BUTTONID)(int)param1;
			if (KeyPress != null)
			{
				KeyPress(false, bUTTONID);
			}
			break;
		}
		}
	}
}
