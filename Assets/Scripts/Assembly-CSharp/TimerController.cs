using UnityEngine;

public class TimerController : MonoBehaviour, TimerCallBack
{
	public enum TimeFormat
	{
		hour_min = 0,
		min_second = 1,
		second = 2,
		hour_min_second = 3
	}

	public enum NetworkFlag
	{
		recevier = 0,
		sender = 1,
		none = 2
	}

	public SpriteText _text;

	public TimeFormat _format = TimeFormat.min_second;

	public bool _isShow = true;

	public MonoBehaviour _callBackScript;

	public GameObject[] _hideItems;

	public string _customFormat = "{0}";

	public bool _useRealTime;

	public MonoBehaviour _delegateScript;

	public int _id;

	public NetworkFlag _networkFlag = NetworkFlag.none;

	private int _currentTime;

	private bool _isPause;

	private CountDownCallBack _callBack;

	private TimerDelegate _delegate;

	private float _pauseTime;

	private string _formatText;

	public int curTime
	{
		get
		{
			return _currentTime;
		}
		set
		{
			_currentTime = value;
			onTimeUp(0, 0f);
		}
	}

	public TimeFormat Format
	{
		get
		{
			return _format;
		}
		set
		{
			_format = value;
			setFormatText();
		}
	}

	public CountDownCallBack CallBack
	{
		get
		{
			return _callBack;
		}
	}

	public void ConnectCallbackScript(MonoBehaviour script)
	{
		_callBack = script as CountDownCallBack;
	}

	private void Awake()
	{
		_callBack = _callBackScript as CountDownCallBack;
		if (_delegateScript != null)
		{
			_delegate = _delegateScript as TimerDelegate;
		}
		setFormatText();
		if (string.IsNullOrEmpty(_customFormat))
		{
			_customFormat = "{0}";
		}
	}

	private void setFormatText()
	{
		switch (_format)
		{
		case TimeFormat.hour_min:
			_formatText = LanguageTextManager.GetString("IDS_PVP_COUNT_DOWN_H_M");
			break;
		case TimeFormat.min_second:
			_formatText = "{0:D2}:{1:D2}";
			break;
		case TimeFormat.second:
			_formatText = "{0:D2}";
			break;
		case TimeFormat.hour_min_second:
			_formatText = "{0:D2}:{1:D2}:{2:D2}";
			break;
		}
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		_callBack = null;
		stop();
	}

	public void hide(bool hide)
	{
		if (_hideItems != null)
		{
			GameObject[] hideItems = _hideItems;
			foreach (GameObject gameObject in hideItems)
			{
				gameObject.SetActive(!hide);
			}
		}
	}

	private void Update()
	{
	}

	public void startTimer(int second)
	{
		Logger.log(LOG_TYPE.Normal, "startTimer(" + second + ")");
		if (_networkFlag != NetworkFlag.recevier)
		{
			stop();
			if (_delegate != null)
			{
				_delegate.onStartTimer(second, _id, _useRealTime);
			}
			else
			{
				TimerManager.Instance.register(1f, this, true, _useRealTime);
			}
			_currentTime = second;
			if (_networkFlag == NetworkFlag.sender)
			{
				sysnTimer();
			}
			setTimeText();
		}
	}

	public void stop()
	{
		if (_networkFlag == NetworkFlag.recevier)
		{
			return;
		}
		_isPause = false;
		if (TimerManager.Instance != null)
		{
			if (_delegate != null)
			{
				_delegate.onRemoveTimer(_id, _useRealTime);
			}
			else
			{
				TimerManager.Instance.removeAllOfOne(this, _useRealTime);
			}
		}
	}

	public void pause(bool isPause)
	{
		if (_networkFlag == NetworkFlag.recevier || _isPause == isPause)
		{
			return;
		}
		if (isPause)
		{
			if (_delegate != null)
			{
				_pauseTime = _delegate.onRemoveTimer(_id, _useRealTime);
			}
			else
			{
				_pauseTime = TimerManager.Instance.removeEvent(this, _useRealTime);
			}
			_isPause = true;
		}
		else
		{
			TimerManager.Instance.register(1f - _pauseTime, this, false, _useRealTime);
		}
	}

	public void onTimeUp(int id, float passTime)
	{
		if (_networkFlag == NetworkFlag.recevier)
		{
			return;
		}
		if (_isPause)
		{
			if (_delegate != null)
			{
				_delegate.onStartTimer(_currentTime, _id, _useRealTime);
			}
			else
			{
				TimerManager.Instance.register(1f, this, true, _useRealTime);
			}
			_isPause = false;
		}
		int num = (int)passTime + 1;
		_currentTime -= num;
		setTimeText();
		if (_currentTime <= 0)
		{
			stop();
			if (_currentTime == 0 && _networkFlag == NetworkFlag.sender)
			{
				sysnTimer();
			}
			if (_callBack != null)
			{
				_callBack.onCountDownTimeUp(this, -_currentTime);
			}
		}
		else if (_networkFlag == NetworkFlag.sender)
		{
			sysnTimer();
		}
	}

	private void setTimeText()
	{
		if (!(_text == null))
		{
			int currentTime = _currentTime;
			string arg = string.Empty;
			switch (_format)
			{
			case TimeFormat.hour_min:
			{
				int num = currentTime / 3600;
				currentTime %= 3600;
				int num2 = currentTime / 60;
				arg = string.Format(_formatText, num, num2);
				break;
			}
			case TimeFormat.min_second:
			{
				int num2 = currentTime / 60;
				currentTime %= 60;
				arg = string.Format(_formatText, num2, currentTime);
				break;
			}
			case TimeFormat.second:
				arg = string.Format(_formatText, currentTime);
				break;
			case TimeFormat.hour_min_second:
			{
				int num = currentTime / 3600;
				currentTime %= 3600;
				int num2 = currentTime / 60;
				currentTime %= 60;
				arg = string.Format(_formatText, num, num2, currentTime);
				break;
			}
			}
			_text.Text = string.Format(_customFormat, arg);
		}
	}

	private void sysnTimer()
	{
		CombatController.Instance.SendRPC("OnRPCReceiveSubTime", RPCMode.Others, _currentTime);
	}

	public void onReceiveSubTime(int time)
	{
		if (_networkFlag == NetworkFlag.recevier)
		{
			_currentTime = time;
			setTimeText();
			if (_currentTime <= 0 && _callBack != null)
			{
				_callBack.onCountDownTimeUp(this, 0);
			}
		}
	}

	public void HideText(bool isHide)
	{
		if (_text != null)
		{
			_text.Hide(isHide);
		}
	}
}
