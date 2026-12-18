using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class AnimationViewer : MonoBehaviour
{
	public delegate void EventHandle(int param);

	public delegate void EventHandle3(int param, EW_ANI_EVENT_TYPE eventType, int eventParam);

	public delegate Transform EventHandle2(EW_WEAPON_TYPE ewt, int nodeidx);

	private AniClip _aniClip;

	private Animation _animationSource;

	[HideInInspector]
	public string _currentAni;

	public AnimationState _currentAniState;

	[HideInInspector]
	public int _currentAniCode;

	public EventHandle AnimationOver;

	public EventHandle AttackIsOver;

	public EventHandle AttackIsStart;

	public EventHandle AttackIsEnd;

	public EventHandle CameraIsShake;

	public EventHandle FireRangeDamage;

	public EventHandle PlayParticleEffect;

	public EventHandle RotateToTarget;

	public EventHandle ChangeGameSpeed;

	public EventHandle2 SetWeaponNode;

	public EventHandle3 FireBullet;

	[HideInInspector]
	public ActionController _owner;

	private Transform thisTransform;

	private AnimationState _currentState;

	protected Hashtable _aniHashTable;

	private float _speedDown;

	private float _speedUp;

	private float _speedMin = 1f;

	private float _speedMinTime;

	private bool _changeSpeedFlag;

	private bool _speedDownFlag;

	private float _curSpeed = 1f;

	private float _curSpeedMax = -1f;

	private float[] _aniSpeed;

	private float _aniSpeedScale = 1f;

	[HideInInspector]
	public EW_ANI_EVENT_TYPE _currentEventType;

	[HideInInspector]
	public int _currentEventParam;

	public ParticleListArray _particleListArray;

	public AniClip ClipInfo
	{
		get
		{
			return _aniClip;
		}
	}

	public AnimationState CurrentAniState
	{
		get
		{
			if (_currentAniState != null)
			{
				return _currentAniState;
			}
			return _animationSource[_currentAni];
		}
		set
		{
			_currentAniState = value;
		}
	}

	public float AniSpeedScale
	{
		get
		{
			return _aniSpeedScale;
		}
	}

	public void ResetAllInterface()
	{
		AnimationOver = null;
		AttackIsOver = null;
		AttackIsStart = null;
		AttackIsEnd = null;
		CameraIsShake = null;
		FireRangeDamage = null;
		PlayParticleEffect = null;
		RotateToTarget = null;
		ChangeGameSpeed = null;
		FireBullet = null;
		_curSpeed = 1f;
		_aniSpeedScale = 1f;
		_currentEventType = EW_ANI_EVENT_TYPE.NORMAL;
		_currentEventParam = 0;
	}

	private void Awake()
	{
		thisTransform = base.transform;
		_animationSource = GetComponent<Animation>();
	}

	public int GetAniCode(string name)
	{
		int result = -1;
		for (int i = 0; i < _aniClip._aniInfo.Length; i++)
		{
			if (name == _aniClip._aniInfo[i].Name)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void RefreshAniInfo(AniClip ac)
	{
		if ((bool)ac)
		{
			_aniClip = ac;
		}
		else
		{
			_aniClip = GetComponent<AniClip>();
		}
		_aniClip.RefreshAniInfo(_animationSource);
		_aniSpeed = null;
		if (_animationSource != null && _aniClip != null)
		{
			_aniSpeed = new float[_aniClip._aniInfo.Length];
			for (int i = 0; i < _aniSpeed.Length; i++)
			{
				_aniSpeed[i] = _aniClip._aniInfo[i]._maxSpeed;
			}
		}
	}

	public void SetAniSpeed(float percent)
	{
		_aniSpeedScale = percent;
		if ((bool)CurrentAniState)
		{
			CurrentAniState.speed = _aniSpeed[_currentAniCode] * _aniSpeedScale;
		}
	}

	private void AttackStart(string name)
	{
		string s = name.Substring(0, 4);
		string text = name.Substring(4);
		if (_currentAni == text && AttackIsStart != null)
		{
			AttackIsStart(int.Parse(s));
		}
	}

	private void AttackEnd(string name)
	{
		string s = name.Substring(0, 4);
		string text = name.Substring(4);
		if (_currentAni == text && AttackIsEnd != null)
		{
			AttackIsEnd(int.Parse(s));
		}
	}

	public bool AniPastHalf()
	{
		return CurrentAniState.time > CurrentAniState.length / 2f;
	}

	private void AniOver(int param)
	{
		if (_owner.CurrentState == param && AnimationOver != null)
		{
			AnimationOver(param);
		}
	}

	private void AttackOver(int param)
	{
		if (_owner.CurrentState == param && AttackIsOver != null)
		{
			AttackIsOver(param);
		}
	}

	private void AttackTypeForSkill(int param)
	{
		_owner.SkillHitType = (EW_HIT_TYPE)param;
	}

	private void EventFireRange(int param)
	{
		if (_owner.CurrentState == param && FireRangeDamage != null)
		{
			FireRangeDamage(param);
		}
	}

	private void EventSetCameraAni(int param)
	{
		if (_owner.IsSetCameraAniEnabled(param))
		{
			CameraController.Inst().SetCameraAnimation(param);
		}
	}

	private void EventPlayParticle(int param)
	{
		if (_owner.CurrentState == param && PlayParticleEffect != null)
		{
			PlayParticleEffect(param);
		}
	}

	private void PlayParticleByName(string name)
	{
		if (_particleListArray == null)
		{
			Debug.LogError("PlayParticleByName is NULL, JITU please findout why this is happening and fix it!!!!");
			return;
		}
		char[] separator = new char[1] { '&' };
		string[] array = name.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (_currentAni == array[0])
		{
			_particleListArray.PlayParticle(array[1]);
		}
	}

	private void SetGameTime(int param)
	{
		if (ChangeGameSpeed != null)
		{
			ChangeGameSpeed(param);
		}
	}

	private void RecoverToNormalTime(int param)
	{
		Time.timeScale = 1f;
	}

	private void Update()
	{
		updateSpeed();
	}

	public void SetAniLoop(int stateCode, WrapMode wrapMode)
	{
		if (_animationSource != null)
		{
			string nameAni;
			GetAni(stateCode, out nameAni);
			_animationSource[nameAni].wrapMode = wrapMode;
		}
	}

	public void SetAniInitiative(int stateCode, bool initiative)
	{
		if (_animationSource != null && stateCode < _aniClip._aniInfo.Length && stateCode >= 0)
		{
			_aniClip._aniInfo[stateCode]._beInitiative = initiative;
		}
	}

	public void ConnectFuntion(ref EventHandle src, EventHandle targ)
	{
		src = (EventHandle)Delegate.Combine(src, targ);
	}

	public void ConnectFuntion(ref EventHandle3 src, EventHandle3 targ)
	{
		src = (EventHandle3)Delegate.Combine(src, targ);
	}

	public void ConnectFuntion(ref EventHandle2 src, EventHandle2 targ)
	{
		src = (EventHandle2)Delegate.Combine(src, targ);
	}

	public void DisconnectFuntion(ref EventHandle src, EventHandle targ)
	{
		src = (EventHandle)Delegate.Remove(src, targ);
	}

	public void DisconnectFuntion(ref EventHandle2 src, EventHandle2 targ)
	{
		src = (EventHandle2)Delegate.Remove(src, targ);
	}

	public void DisconnectFuntion(ref EventHandle3 src, EventHandle3 targ)
	{
		src = (EventHandle3)Delegate.Remove(src, targ);
	}

	private void GetAni(int stateCode, out string nameAni)
	{
		if (_animationSource != null)
		{
			if (stateCode < _aniClip._aniInfo.Length && stateCode >= 0)
			{
				nameAni = _aniClip._aniInfo[stateCode].Name;
			}
			else
			{
				nameAni = "idle";
			}
		}
		else
		{
			nameAni = "none";
		}
		_currentAniCode = stateCode;
	}

	private void SwitchWeapon(int param)
	{
		if (SetWeaponNode != null)
		{
			SetWeaponNode((EW_WEAPON_TYPE)param, 0);
		}
	}

	private void ResetWeapon(int param)
	{
		if (SetWeaponNode != null)
		{
			SetWeaponNode((EW_WEAPON_TYPE)param, 1);
		}
	}

	private void updateSpeed()
	{
		if (_aniSpeedScale.Equals(0f) || !_changeSpeedFlag)
		{
			return;
		}
		if (_speedDownFlag)
		{
			_curSpeed -= _speedDown * Time.deltaTime;
			if (_curSpeed < _speedMin)
			{
				_curSpeed = _speedMin;
				_speedMinTime -= Time.deltaTime;
				if (_speedMinTime < 0f)
				{
					_speedDownFlag = false;
				}
			}
		}
		else
		{
			_curSpeed += _speedUp * Time.deltaTime;
			if (_curSpeed > _curSpeedMax)
			{
				_curSpeed = _curSpeedMax;
				_changeSpeedFlag = false;
			}
		}
		CurrentAniState.speed = _curSpeed;
	}

	public void RecoverToNormalSpeed()
	{
		if (_changeSpeedFlag)
		{
			_curSpeed = _curSpeedMax * _aniSpeedScale;
			CurrentAniState.speed = _curSpeed;
			_changeSpeedFlag = false;
		}
	}

	public WrapMode GetAniWrapMode(int stateCode)
	{
		string empty = string.Empty;
		if (_animationSource != null)
		{
			if (stateCode >= 0 && stateCode < _aniClip._aniInfo.Length)
			{
				empty = _aniClip._aniInfo[stateCode].Name;
				return _animationSource[empty].wrapMode;
			}
			return WrapMode.Default;
		}
		return WrapMode.Default;
	}

	public void OnChangeState(int stateCode, bool isRandomTime)
	{
		OnChangeState(stateCode, false, 1f);
		if (isRandomTime)
		{
			float num = UnityEngine.Random.Range(0f, 1f);
			_animationSource[_currentAni].time = _animationSource[_currentAni].length * num;
		}
	}

	public void OnChangeState(int stateCode)
	{
		OnChangeState(stateCode, false, 1f);
	}

	public void OnChangeState(int stateCode, EW_ANI_EVENT_TYPE eventType, int eventParam)
	{
		OnChangeState(stateCode, false, 1f, eventType, eventParam);
	}

	public void OnChangeState(int stateCode, bool force, float percent)
	{
		EW_ANI_EVENT_TYPE eventType = EW_ANI_EVENT_TYPE.NORMAL;
		OnChangeState(stateCode, force, percent, eventType, 0);
	}

	private void OnChangeState(int stateCode, bool force, float percent, EW_ANI_EVENT_TYPE eventType, int eventParam)
	{
		_currentEventParam = eventParam;
		_currentEventType = eventType;
		if (_owner.HasActionSwitchFlag(20) && _owner.IsMine)
		{
			PlayerSimple component = _owner.GetComponent<PlayerSimple>();
			if (component == null)
			{
				if (PGSNetworkManager.UsingPGS)
				{
					_owner.SendRPC(_owner.name, _owner.GetComponent<ActionController>().GetType().FullName, "OnRPCChangeState", RPCMode.Others, stateCode, force, (int)_currentEventType, _currentEventParam, _owner.Networkcontroller.guid);
				}
				else
				{
					_owner.SendRPC("OnRPCChangeState", RPCMode.Others, stateCode, force, (int)_currentEventType, _currentEventParam);
				}
			}
		}
		OnChangeStateInteral(stateCode, force, percent);
	}

	public void OnChangeStateInteral(int stateCode, bool force, float percent)
	{
		if (_currentAni != null && _currentAni.Length > 0)
		{
			if (_curSpeedMax < 0f)
			{
				_curSpeedMax = _currentAniState.speed;
			}
			else
			{
				CurrentAniState.speed = _curSpeedMax * _aniSpeedScale;
			}
		}
		GetAni(stateCode, out _currentAni);
		PlayAni(force, percent);
	}


	public void SlowDownAnimation(float speed_down, float speed_up, float speed_Min, float speed_min_time)
	{
		_changeSpeedFlag = true;
		_speedDownFlag = true;
		_speedDown = speed_down;
		_speedUp = speed_up;
		_speedMin = speed_Min;
		_speedMinTime = speed_min_time;
	}

	public void PlayAni(bool force, float percent)
	{
		if (_animationSource != null && _aniSpeed != null)
		{
			if (_currentAniCode < 0 || _currentAniCode >= _aniSpeed.Length)
			{
				_currentAniCode = GetAniCode("idle");
				_currentAni = "idle";
			}
			if (_owner != null && _owner.HasActionSwitchFlag(3))
			{
				_curSpeed = (_curSpeedMax = _aniSpeed[_currentAniCode] * percent * _aniSpeedScale * 1.25f);
			}
			else
			{
				_curSpeed = (_curSpeedMax = _aniSpeed[_currentAniCode] * percent * _aniSpeedScale);
			}
			if (force)
			{
				_animationSource.Play(_currentAni);
				CurrentAniState = _animationSource[_currentAni];
			}
			else if (_animationSource.IsPlaying(_currentAni))
			{
				AnimationState animationState = _animationSource.CrossFadeQueued(_currentAni, 0.1f, QueueMode.PlayNow);
				animationState.speed = _curSpeed;
				CurrentAniState = animationState;
			}
			else
			{
				_animationSource.CrossFade(_currentAni, 0.1f);
				CurrentAniState = _animationSource[_currentAni];
			}
			CurrentAniState.speed = _curSpeed;
		}
	}

	public void EventPlaySFX(string name)
	{
		SoundManager.Instance.PlaySoundEffect(name, thisTransform.position);
	}

	public bool AllOver()
	{
		return !_animationSource.isPlaying;
	}

	public void EventRotateToTarget(int param)
	{
		if (RotateToTarget != null)
		{
			RotateToTarget(param);
		}
	}

	public void EventFireBullet(string param)
	{
		if (param == _currentAni && FireBullet != null)
		{
			FireBullet(0, _currentEventType, _currentEventParam);
		}
	}

	public void EnemyIsAttack()
	{
	}

	public float GetCurrentAniLength()
	{
		return CurrentAniState.length;
	}

	private void OnDestroy()
	{
		AnimationOver = null;
		AttackIsOver = null;
		AttackIsStart = null;
		AttackIsEnd = null;
		CameraIsShake = null;
		FireRangeDamage = null;
		PlayParticleEffect = null;
		RotateToTarget = null;
		ChangeGameSpeed = null;
		SetWeaponNode = null;
		FireBullet = null;
	}
}
