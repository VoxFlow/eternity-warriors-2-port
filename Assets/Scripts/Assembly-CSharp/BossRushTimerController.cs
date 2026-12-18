using UnityEngine;

public class BossRushTimerController : MonoBehaviour
{
	private const float UPDATE_TIME = 1f;

	public SpriteText _timeText;

	public SpriteBase _bg;

	public SpriteText _text;

	public SpriteBase _flash;

	public Animation _anim;

	public float _hideZ;

	public float _showZ;

	private static BossRushTimerController _instance;

	private float _timeCount;

	private int _maxTime = 60;

	private bool _isShow;

	private bool _isStart;

	private Transform _tran;

	private bool _isHeight;

	private bool _isLockTimerForAddTime;

	private bool _shouldRun;

	public static BossRushTimerController Instance
	{
		get
		{
			return _instance;
		}
	}

	public bool ShouldRun
	{
		set
		{
			_shouldRun = value;
		}
	}

	private void Awake()
	{
		_instance = this;
		_timeCount = 0f;
		_tran = base.transform;
		hide();
		_anim.Stop();
	}

	private void Start()
	{
		_text.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_TIMER");
	}

	public int getCurrentTime()
	{
		return _maxTime;
	}

	public bool isShow()
	{
		return _isShow;
	}

	public bool isStart()
	{
		return _isStart;
	}

	public void sync(int time, bool isShow, bool isStart)
	{
		if (_isLockTimerForAddTime && !isStart)
		{
			return;
		}
		_isLockTimerForAddTime = false;
		_maxTime = time;
		_isStart = isStart;
		if (_isShow != isShow)
		{
			_isShow = isShow;
			if (_isShow)
			{
				_tran.position = new Vector3(0f, 0f, _showZ);
			}
			else
			{
				_tran.position = new Vector3(0f, 0f, _hideZ);
			}
		}
		refreshTime();
	}

	private void Update()
	{
		if (_shouldRun && _isShow && _isStart)
		{
			_timeCount += Time.deltaTime;
			if (_timeCount >= 1f)
			{
				_maxTime--;
				if (_maxTime <= 0)
				{
					_isStart = false;
				}
				refreshTime();
				_timeCount = 0f;
			}
		}
		if (_maxTime < GameManager.Instance.LateGameConst.BossRushTimerHeightLimit)
		{
			startHeightLight(true);
			_flash.Color = _flash.color;
		}
		else
		{
			startHeightLight(false);
		}
	}

	private void startHeightLight(bool isStart)
	{
		if (isStart != _isHeight)
		{
			_isHeight = isStart;
			if (_isHeight)
			{
				_anim.Play("itemHighlight");
				return;
			}
			_anim.Stop();
			_flash.Color = new Color(_flash.Color.r, _flash.Color.g, _flash.Color.b, 0f);
		}
	}

	public bool isFinish()
	{
		return !_isStart && _maxTime <= 0;
	}

	public void refreshTime()
	{
		int maxTime = _maxTime;
		int num = 0;
		if (maxTime < 0)
		{
			maxTime = 0;
		}
		else
		{
			num = maxTime / 60;
			maxTime -= num * 60;
		}
		setLeftTime(num, maxTime);
		if (_shouldRun)
		{
			CombatController.Instance.SyncBossRushTime();
		}
	}

	private void setLeftTime(int min, int second)
	{
		string text = string.Format("{0:D2}:{1:D2}", min, second);
		_timeText.Text = text;
	}

	public void show()
	{
		if (_shouldRun)
		{
			_isShow = true;
			_tran.position = new Vector3(0f, 0f, _showZ);
			CombatController.Instance.SyncBossRushTime();
		}
	}

	public void hide()
	{
		if (_shouldRun)
		{
			_isShow = false;
			_tran.position = new Vector3(0f, 0f, _hideZ);
			CombatController.Instance.SyncBossRushTime();
		}
	}

	public void startTimer(int maxTime)
	{
		if (_shouldRun)
		{
			_isStart = true;
			_maxTime = maxTime;
			_timeCount = 0f;
			refreshTime();
		}
	}

	public void lockTimerForAddTime()
	{
		_isStart = true;
		_isLockTimerForAddTime = true;
	}

	public void pause()
	{
		if (_shouldRun)
		{
			_isStart = false;
		}
	}

	public void resume()
	{
		if (_shouldRun)
		{
			_isStart = true;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}
}
