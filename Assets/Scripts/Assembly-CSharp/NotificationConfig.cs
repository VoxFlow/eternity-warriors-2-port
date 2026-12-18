using System.Collections.Generic;

public class NotificationConfig
{
	public float _time;

	public string _message;

	private static List<NotificationConfig> _list = new List<NotificationConfig>();

	public NotificationConfig(float time, string message)
	{
		_time = time;
		_message = message;
	}

	public static NotificationConfig next()
	{
		if (_list.Count > 0)
		{
			NotificationConfig result = _list[0];
			_list.RemoveAt(0);
			return result;
		}
		return null;
	}

	public static void createNotification(string message, float time)
	{
		_list.Add(new NotificationConfig(time, message));
	}
}
