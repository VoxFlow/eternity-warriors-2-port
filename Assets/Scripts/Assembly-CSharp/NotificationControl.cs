using UnityEngine;

public class NotificationControl : MonoBehaviour
{
	private const float WAIT_TIME = 0.5f;

	public SpriteText _messageText;

	public UIPanel _panel;

	private float _time;

	private float _showTime;

	private NotificationStep _step;

	private static NotificationControl _instance;

	public static NotificationControl Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_step = NotificationStep.E_IDLE_NS;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Update()
	{
		if (_step == NotificationStep.E_SHOW_NS)
		{
			_time += Time.deltaTime;
			if (_time > _showTime)
			{
				hide();
			}
		}
		else if (_step == NotificationStep.E_IDLE_NS)
		{
			NotificationConfig notificationConfig = NotificationConfig.next();
			if (notificationConfig != null)
			{
				_showTime = notificationConfig._time;
				_messageText.Text = notificationConfig._message;
				show();
			}
		}
		else if (_step == NotificationStep.E_WAIT_NS)
		{
			_time += Time.deltaTime;
			if (_time > 0.5f)
			{
				_step = NotificationStep.E_IDLE_NS;
			}
		}
	}

	public void show()
	{
		_panel.BringIn();
		_step = NotificationStep.E_SHOW_NS;
		_time = 0f;
	}

	public void hide()
	{
		_panel.Dismiss();
		_step = NotificationStep.E_WAIT_NS;
		_time = 0f;
	}
}
