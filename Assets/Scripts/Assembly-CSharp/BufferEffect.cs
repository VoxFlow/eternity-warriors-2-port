using UnityEngine;

public class BufferEffect
{
	private GameObject _bufferEffectPP;

	private Transform _bufferEffectPos;

	private bool _isFollowOwner;

	public ActionController _owner;

	private ParticlePlayer _bufferEffectPlayer;

	private float _bufferEffectValue;

	private EW_BUFFER_TYPE _bufferType;

	private float[] _targetValueSet;

	private float _timeRemaining;

	public float TimeRemaining
	{
		get
		{
			return _timeRemaining;
		}
	}

	public bool IsInEffect
	{
		get
		{
			return _bufferEffectValue > 0.01f;
		}
	}

	public EW_BUFFER_TYPE BufferType
	{
		get
		{
			return _bufferType;
		}
	}

	public BufferEffect(float[] targetValueSet, float effectValue, float duration, EW_BUFFER_TYPE bufferType)
	{
		_targetValueSet = targetValueSet;
		_bufferEffectValue = effectValue;
		_bufferType = bufferType;
		_timeRemaining = duration;
	}

	public void ShowBufferEffect()
	{
		if (_bufferEffectPlayer == null)
		{
			GameObject gameObject = Object.Instantiate(_bufferEffectPP, _bufferEffectPos.position, Quaternion.identity) as GameObject;
			_bufferEffectPlayer = gameObject.GetComponent<ParticlePlayer>();
			_bufferEffectPlayer.Init(-1f, null, -1, null, _bufferEffectPos, _isFollowOwner);
			_bufferEffectPlayer._dontDestroyWhenDone = true;
			_bufferEffectPlayer.Play();
		}
		else
		{
			_bufferEffectPlayer.RePlay();
		}
	}

	public static void StopBuffer(ActionController ac, EW_BUFFER_TYPE bufferType)
	{
		BufferEffect bufferEffect = null;
		foreach (BufferEffect item in ac._selfBufferEffect)
		{
			if (item.BufferType == bufferType)
			{
				bufferEffect = item;
				bufferEffect.StopBuffer();
			}
		}
		if (bufferEffect != null)
		{
			ac.OnRemoveBuffEffect(bufferType);
			ac._selfBufferEffect.Remove(bufferEffect);
		}
	}

	public static void StopAllBuffer(ActionController ac)
	{
		foreach (BufferEffect item in ac._selfBufferEffect)
		{
			item.StopBuffer();
		}
		ac._selfBufferEffect.Clear();
	}

	public void StopBuffer()
	{
		if (IsInEffect && _bufferEffectPlayer != null)
		{
			if ((bool)_owner)
			{
				_owner.OnRemoveBuffEffect(_bufferType);
			}
			Object.Destroy(_bufferEffectPlayer.gameObject);
			_bufferEffectPlayer = null;
		}
		_bufferEffectValue = 0f;
	}

	public float GetNewValue(float sourceValue)
	{
		float result = 0f;
		switch (_bufferType)
		{
		case EW_BUFFER_TYPE.ATTACK:
		case EW_BUFFER_TYPE.CURE:
		case EW_BUFFER_TYPE.RAGE:
		case EW_BUFFER_TYPE.SPEED:
		case EW_BUFFER_TYPE.CURE_IMMEDINTLY:
		case EW_BUFFER_TYPE.RAGE_IMMEDINTLY:
		case EW_BUFFER_TYPE.SUB_DEFENSE:
		case EW_BUFFER_TYPE.POTION_ADD_ATTACK:
			result = sourceValue * (1f + _bufferEffectValue);
			break;
		case EW_BUFFER_TYPE.DEFENSE:
		case EW_BUFFER_TYPE.SUB_ATTACK:
		case EW_BUFFER_TYPE.SUB_SPEED:
		case EW_BUFFER_TYPE.POTION_ADD_DEFENSE:
			result = sourceValue * (1f - _bufferEffectValue);
			break;
		}
		return result;
	}

	public float GetEffectPercentValue()
	{
		return _bufferEffectValue;
	}

	public static void AddBufferTo(ActionController ac, float effectValue, EW_BUFFER_TYPE bufferType)
	{
		AddBufferTo(ac, effectValue, -1f, bufferType);
	}

	public static void AddBufferTo(ActionController ac, float effectValue, float duration, EW_BUFFER_TYPE bufferType)
	{
		foreach (BufferEffect item in ac._selfBufferEffect)
		{
			if (item.BufferType == bufferType)
			{
				return;
			}
		}
		BufferEffect bufferEffect = new BufferEffect(ac.Hit_Params, effectValue, duration, bufferType);
		ac.BufferEffectSource(ref bufferEffect._bufferEffectPP, ref bufferEffect._bufferEffectPos, ref bufferEffect._isFollowOwner, bufferType);
		bufferEffect._owner = ac;
		int index = 0;
		if (!ac.IsBuffEffecting(bufferType, ref index))
		{
			if (bufferEffect._bufferEffectPP != null)
			{
				bufferEffect.ShowBufferEffect();
			}
			ac.OnAddBuffEffect(bufferEffect);
		}
		else
		{
			ac._selfBufferEffect[index].ResetEffectDuration(duration);
		}
		bufferEffect = null;
	}

	public static void GetBufferNewValue(ActionController ac, float sourceValue, EW_BUFFER_TYPE bufferType, ref float finalValue)
	{
		if (!(ac != null) || ac._selfBufferEffect == null || ac._selfBufferEffect.Count <= 0)
		{
			return;
		}
		foreach (BufferEffect item in ac._selfBufferEffect)
		{
			if (item.BufferType == bufferType)
			{
				finalValue = item.GetNewValue(sourceValue);
			}
		}
	}

	public static float GetBufferEffectPercentValue(ActionController ac, EW_BUFFER_TYPE bufferType)
	{
		if (ac != null && ac._selfBufferEffect != null && ac._selfBufferEffect.Count > 0)
		{
			foreach (BufferEffect item in ac._selfBufferEffect)
			{
				if (item.BufferType == bufferType)
				{
					return item.GetEffectPercentValue();
				}
			}
		}
		return 0f;
	}

	public void ResetEffectDuration(float duration)
	{
		_timeRemaining = duration;
	}

	public void Update(float deltaTime)
	{
		if (!(_timeRemaining < 0f))
		{
			if (_timeRemaining < deltaTime)
			{
				StopBuffer(_owner, _bufferType);
				_owner.OnRemoveBuffEffect(_bufferType);
				_timeRemaining = 0f;
			}
			else
			{
				_timeRemaining -= deltaTime;
				_owner.OnUpdateBuffEffect(_bufferType, deltaTime);
			}
		}
	}
}
