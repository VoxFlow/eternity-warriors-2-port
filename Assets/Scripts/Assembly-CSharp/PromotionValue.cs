using System;
using UnityEngine;

[Serializable]
public class PromotionValue
{
	public SpriteText _numberText;

	public SpriteText _offText;

	public bool _isInt = true;

	public string _format = "{0}";

	public string _offFormat = "{0}";

	private float _originalFloat;

	private int _originalInt;

	public void init()
	{
		if (string.IsNullOrEmpty(_format))
		{
			_format = "{0}";
		}
		if (string.IsNullOrEmpty(_offFormat))
		{
			_offFormat = "{0}";
		}
	}

	public void setOriginalInt(int number, bool isInTime, float ratio)
	{
		_originalInt = number;
		if (_isInt)
		{
			setNumber(isInTime, ratio);
		}
	}

	public void setOriginalFloat(float number, bool isInTime, float ratio)
	{
		_originalFloat = number;
		if (!_isInt)
		{
			setNumber(isInTime, ratio);
		}
	}

	public void setNumber(bool isInTime, float ratio)
	{
		if (_numberText == null)
		{
			return;
		}
		if (_isInt)
		{
			if (!isInTime)
			{
				_numberText.Text = string.Format(_format, _originalInt);
			}
			else
			{
				_numberText.Text = string.Format(_format, Mathf.RoundToInt((float)_originalInt * ratio));
			}
		}
		else if (!isInTime)
		{
			_numberText.Text = string.Format(_format, _originalFloat);
		}
		else
		{
			_numberText.Text = string.Format(_format, _originalFloat * ratio);
		}
	}

	public int getCurrentInt(float ratio, bool isInTime)
	{
		if (isInTime)
		{
			return Mathf.RoundToInt((float)_originalInt * ratio);
		}
		return _originalInt;
	}

	public float getCurrentFloat(float ratio, bool isInTime)
	{
		if (isInTime)
		{
			return _originalFloat * ratio;
		}
		return _originalFloat;
	}

	public void setOff(bool isInTime, float ratio)
	{
		if (!(_offText == null))
		{
			if (isInTime)
			{
				_offText.Text = string.Format(_offFormat, Mathf.RoundToInt(ratio * 100f) + "%");
			}
			else
			{
				_offText.Text = string.Empty;
			}
		}
	}
}
