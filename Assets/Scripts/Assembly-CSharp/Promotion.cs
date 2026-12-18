using UnityEngine;

public class Promotion : MonoBehaviour, CountDownCallBack
{
	public GameObject[] _hideAnchors;

	public TimerController _timer;

	public PromotionValue[] _values;

	public string _promotionID;

	private PromotionData _data;

	private bool _isHide;

	private bool _isInTime;

	public bool IsInTime
	{
		get
		{
			return _isInTime;
		}
	}

	public PromotionData Data
	{
		get
		{
			if (_data == null)
			{
				_data = PromotionManager.Instance.getPromotionData(_promotionID);
			}
			return _data;
		}
	}

	public bool IsHide
	{
		get
		{
			return _isHide;
		}
		set
		{
			if (_isHide != value)
			{
				_isHide = value;
				GameObject[] hideAnchors = _hideAnchors;
				foreach (GameObject gameObject in hideAnchors)
				{
					gameObject.SetActive(!_isHide);
				}
			}
		}
	}

	private void Awake()
	{
		PromotionValue[] values = _values;
		foreach (PromotionValue promotionValue in values)
		{
			promotionValue.init();
		}
	}

	private void Start()
	{
		_data = Data;
		_isInTime = Data.isInTime();
		MainMenuController.Instance.CheckMBoxHintState();
		IsHide = !_isInTime;
		_timer.HideText(IsHide);
		int leftTime = Data.getLeftTime();
		if (leftTime != 0)
		{
			_timer.Format = TimerController.TimeFormat.hour_min_second;
			_timer.startTimer(Mathf.Abs(leftTime));
		}
		PromotionValue[] values = _values;
		foreach (PromotionValue promotionValue in values)
		{
			promotionValue.setOff(_isInTime, Data._ratio);
			promotionValue.setNumber(_isInTime, Data._ratio);
		}
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		_timer.stop();
	}

	public void setOriginalInt(int number, int index)
	{
		PromotionValue promotionValue = _values[index];
		promotionValue.setOriginalInt(number, _isInTime, Data._ratio);
	}

	public int getCurrentInt(int index)
	{
		return _values[index].getCurrentInt(Data._ratio, _isInTime);
	}

	public float getCurrentFloat(int index)
	{
		return _values[index].getCurrentFloat(Data._ratio, _isInTime);
	}

	public void setOriginalFloat(float number, int index)
	{
		PromotionValue promotionValue = _values[index];
		promotionValue.setOriginalFloat(number, _isInTime, Data._ratio);
	}

	public void onCountDownTimeUp(TimerController sender, int passTime)
	{
		_isInTime = !_isInTime;
		MainMenuController.Instance.CheckMBoxHintState();
		PromotionValue[] values = _values;
		foreach (PromotionValue promotionValue in values)
		{
			promotionValue.setNumber(_isInTime, Data._ratio);
			promotionValue.setOff(_isInTime, Data._ratio);
		}
		IsHide = !_isInTime;
		_timer.HideText(IsHide);
		if (_isInTime)
		{
			int second = (int)Data.EndTime.Subtract(Data.StartTime).TotalSeconds;
			_timer.startTimer(second);
		}
	}

	public PromotionValue getPromotionValue(int index)
	{
		return _values[index];
	}
}
