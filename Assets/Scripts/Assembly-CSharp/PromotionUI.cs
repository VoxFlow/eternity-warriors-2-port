using System.Collections.Generic;

public class PromotionUI
{
	public SpriteText _timer;

	public List<SpriteBase> _flags = new List<SpriteBase>();

	public List<SpriteText> _flagTexts = new List<SpriteText>();

	public SpriteText _offText;

	public SpriteText _number;

	public int _originalInt;

	public float _originalFloat;

	private float _value;

	public string _addtionStr;

	public bool _isFloat;

	public float _additonalOff = 1f;

	public bool _isSpaciel;

	private float _ratio = 1f;

	public string _additionalOffText;

	public PromotionUI(int oriInt, float oriFloat, bool isFloat, SpriteText number)
	{
		_originalInt = oriInt;
		_originalFloat = oriFloat;
		_isFloat = isFloat;
		_number = number;
		_additionalOffText = LanguageTextManager.GetString("IDS_SALE_OFF");
	}

	public void onAttch(int time, float ratio)
	{
		ratio *= _additonalOff;
		_ratio = ratio;
		if (_isFloat)
		{
			_value = _originalFloat * ratio;
		}
		else
		{
			_value = (float)_originalInt * ratio;
			if (_value < 1f)
			{
				_value += 1f;
			}
		}
		if (_offText != null)
		{
			if (ratio > 1f)
			{
				_offText.Text = (int)(ratio * 100f) + "% " + _additionalOffText;
			}
			else
			{
				_offText.Text = (int)((1f - ratio) * 100f) + "% " + _additionalOffText;
			}
		}
		onChange(time);
	}

	public void addFlag(SpriteBase sb)
	{
		_flags.Add(sb);
	}

	public void addText(SpriteText st)
	{
		_flagTexts.Add(st);
	}

	public void onChange(int time)
	{
		bool flag = time < 0;
		if (_timer != null)
		{
			_timer.Text = getCountDownStr(time);
			_timer.Hide(flag);
		}
		if (_flags != null)
		{
			foreach (SpriteBase flag2 in _flags)
			{
				flag2.Hide(flag);
			}
		}
		if (_flagTexts != null)
		{
			foreach (SpriteText flagText in _flagTexts)
			{
				flagText.Hide(flag);
			}
		}
		if (_offText != null)
		{
			if (!_isSpaciel)
			{
				_offText.Hide(flag);
			}
			else
			{
				_offText.Hide(false);
				_offText.Text = (int)((1f - ((!flag) ? _ratio : _additonalOff)) * 100f) + "%" + _additionalOffText;
			}
		}
		if (!(_number != null))
		{
			return;
		}
		if (flag)
		{
			if (_isFloat)
			{
				_number.Text = _addtionStr + _originalFloat;
			}
			else
			{
				_number.Text = _addtionStr + _originalInt;
			}
		}
		else if (_isFloat)
		{
			_number.Text = _addtionStr + _value;
		}
		else
		{
			_number.Text = _addtionStr + (int)_value;
		}
	}

	public void ondettch()
	{
	}

	private string getCountDownStr(int seconds)
	{
		int num = seconds / 3600;
		seconds %= 3600;
		int num2 = seconds / 60;
		return num + ":" + num2;
	}
}
