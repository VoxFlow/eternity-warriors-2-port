using UnityEngine;

public class PvPMessageController : MonoBehaviour, CountDownCallBack
{
	public SpriteText _roundText;

	public SpriteText _nextText;

	public SpriteText _resultText;

	public UIPanel _panel;

	private static PvPMessageController _instance;

	private bool _isShow;

	private int _nextTime;

	public static PvPMessageController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public bool isShow()
	{
		return _isShow;
	}

	private void setNextText()
	{
		string format = LanguageTextManager.GetString("next round: {0:D}");
		_nextText.Text = string.Format(format, _nextTime);
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void show(int round, int result)
	{
		_isShow = true;
	}

	public void onCountDownTimeUp(TimerController sender, int passTime)
	{
		if (sender == PvPManager.Instance.timerPVP)
		{
			hide();
			nextRound();
		}
	}

	public void onSubTime()
	{
		_nextTime--;
		setNextText();
		if (_nextTime <= 0)
		{
			hide();
			nextRound();
		}
	}

	public void hide()
	{
		_isShow = false;
		_panel.Dismiss();
	}

	public void nextRound()
	{
		CombatController.Instance.onNextRound();
	}
}
