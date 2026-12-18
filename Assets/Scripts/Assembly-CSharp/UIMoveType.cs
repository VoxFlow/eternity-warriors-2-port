using System;
using UnityEngine;

[Serializable]
public class UIMoveType
{
	public enum MoveType
	{
		animation = 0,
		exp = 1,
		elasticOut = 2,
		elasticIn = 3,
		linear = 4
	}

	public delegate float Interpolator(float time);

	public Vector3 _deltaVector;

	public Vector3 _deltaScale;

	public bool _isChangePos = true;

	public bool _isChangeScale;

	public Transform _targetTransform;

	public MoveType _type;

	public string _animationName;

	public bool _isToggle = true;

	public float _duration;

	public float _exp1 = 2f;

	public float _exp2 = 10f;

	public float _elasticAmp;

	public float _elasticPer = 0.3f;

	[HideInInspector]
	public Interpolator _inter;

	[HideInInspector]
	public bool _isReverse;

	public void setDeltaVector(Transform trans)
	{
		if (_targetTransform != null)
		{
			_deltaVector = _targetTransform.localPosition - trans.localPosition;
			_deltaScale = _targetTransform.localScale - trans.localScale;
		}
	}

	public void setInter()
	{
		switch (_type)
		{
		case MoveType.exp:
			_inter = exp;
			break;
		case MoveType.elasticOut:
			_inter = elasticOut;
			break;
		case MoveType.elasticIn:
			_inter = elasticIn;
			break;
		case MoveType.linear:
			_inter = linear;
			break;
		}
	}

	public float linear(float time)
	{
		return time / _duration;
	}

	public float exp(float time)
	{
		if (time >= _duration)
		{
			return 1f;
		}
		if (time <= 0f)
		{
			return 0f;
		}
		return 1f - Mathf.Pow(_exp1, (-_exp2) * time / _duration);
	}

	public float elasticOut(float time)
	{
		if (time >= _duration)
		{
			return 1f;
		}
		if (time <= 0f)
		{
			return 0f;
		}
		time /= _duration;
		float num = _duration * _elasticPer;
		float num2;
		if (_elasticAmp < 1f)
		{
			_elasticAmp = 1f;
			num2 = num / 4f;
		}
		else
		{
			num2 = num / ((float)Math.PI * 2f) * Mathf.Asin(1f / _elasticAmp);
		}
		return _elasticAmp * Mathf.Pow(2f, -10f * time) * Mathf.Sin((time * _duration - num2) * ((float)Math.PI * 2f) / num) + 1f;
	}

	public float elasticIn(float time)
	{
		if (time >= _duration)
		{
			return 1f;
		}
		if (time <= 0f)
		{
			return 0f;
		}
		time /= _duration;
		float num = _duration * _elasticPer;
		float num2;
		if (_elasticAmp < 1f)
		{
			_elasticAmp = 1f;
			num2 = num / 4f;
		}
		else
		{
			num2 = num / ((float)Math.PI * 2f) * Mathf.Asin(1f / _elasticAmp);
		}
		return -(_elasticAmp * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * _duration - num2) * ((float)Math.PI * 2f) / num));
	}

	public void play(bool isReverse, Animation anim)
	{
		_isReverse = isReverse;
		if (_type == MoveType.animation)
		{
			anim[_animationName].speed = ((!isReverse) ? 1 : (-1));
			anim.Play(_animationName);
		}
	}
}
