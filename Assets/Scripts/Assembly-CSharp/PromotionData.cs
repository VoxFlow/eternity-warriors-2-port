using System;
using System.Collections.Generic;

[Serializable]
public class PromotionData
{
	public string _id;

	public string _start;

	public string _end;

	public float _duration;

	public float _ratio;

	public bool _isIAPPromotion;

	private DateTime _startTime;

	private DateTime _endTime;

	private int _timer;

	private List<PromotionUI> _ui;

	private bool _shouldAdd;

	public int RemainingSec
	{
		get
		{
			return _timer;
		}
	}

	public int Timer
	{
		get
		{
			return _timer;
		}
		set
		{
			_timer = value;
			_shouldAdd = false;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return _startTime;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return _endTime;
		}
	}

	public void init()
	{
		if (_start == "0")
		{
			_startTime = default(DateTime);
		}
		else
		{
			string[] array = _start.Split(',');
			_startTime = new DateTime(Convert.ToInt32(array[0]), Convert.ToInt32(array[1]), Convert.ToInt32(array[2]), Convert.ToInt32(array[3]), Convert.ToInt32(array[4]), Convert.ToInt32(array[5]));
			_startTime = _startTime.AddHours(8.0);
		}
		if (_end == "0")
		{
			_endTime = default(DateTime);
		}
		else
		{
			string[] array2 = _end.Split(',');
			_endTime = new DateTime(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]), Convert.ToInt32(array2[2]), Convert.ToInt32(array2[3]), Convert.ToInt32(array2[4]), Convert.ToInt32(array2[5]));
			_endTime = _endTime.AddHours(8.0);
		}
		if (_start == "0" && _end == "0" && _isIAPPromotion && _duration > 0f)
		{
			_startTime = DateTime.UtcNow;
			_endTime = _startTime.AddHours(_duration);
		}
	}

	public int scaleInt(int number)
	{
		number = (int)((float)number * _ratio);
		if (number == 0)
		{
			return 1;
		}
		return number;
	}

	public void addUI(PromotionUI ui)
	{
		if (_ui == null)
		{
			_ui = new List<PromotionUI>();
		}
		ui.onAttch(_timer, _ratio);
		foreach (PromotionUI item in _ui)
		{
			if (item == ui)
			{
				return;
			}
		}
		_ui.Add(ui);
	}

	public void removeUI(PromotionUI ui)
	{
		if (_ui != null)
		{
			_ui.Remove(ui);
		}
	}

	public void subTimer(int count)
	{
		if (_shouldAdd)
		{
			_timer += count;
			if (_timer >= 0)
			{
				_shouldAdd = false;
				_timer = (int)_endTime.Subtract(DateTime.UtcNow).TotalSeconds;
			}
		}
		else if (_timer >= 0)
		{
			_timer -= count;
		}
		if (_ui == null)
		{
			return;
		}
		foreach (PromotionUI item in _ui)
		{
			item.onChange(_timer);
		}
	}

	public bool shouldSub()
	{
		return _timer >= 0 || _shouldAdd;
	}

	public bool isInTime()
	{
		if (CheatManager._forcePromotionState == -1)
		{
			return false;
		}
		if (CheatManager._forcePromotionState == 1)
		{
			return true;
		}
		return _timer >= 0;
	}

	public int getCountDownSeconds()
	{
		_shouldAdd = false;
		if (DateTime.Compare(DateTime.UtcNow, _startTime) < 0)
		{
			_timer = -(int)_startTime.Subtract(DateTime.UtcNow).TotalSeconds;
			_shouldAdd = true;
		}
		else if (DateTime.Compare(DateTime.UtcNow, _endTime) > 0)
		{
			_timer = -1;
		}
		else
		{
			_timer = (int)_endTime.Subtract(DateTime.UtcNow).TotalSeconds;
		}
		return _timer;
	}

	public int getLeftTime()
	{
		int num = 0;
		if (DateTime.Compare(DateTime.UtcNow, _startTime) > 0)
		{
			num = ((DateTime.Compare(DateTime.UtcNow, _endTime) <= 0) ? ((int)_endTime.Subtract(DateTime.UtcNow).TotalSeconds) : 0);
		}
		else
		{
			num = (int)_startTime.Subtract(DateTime.UtcNow).TotalSeconds;
			if (num == 0)
			{
				num = -1;
			}
		}
		return num;
	}

	public int GetPromotionTotalTime()
	{
		return (int)EndTime.Subtract(StartTime).TotalSeconds;
	}
}
