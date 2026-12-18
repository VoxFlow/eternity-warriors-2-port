using System;
using UnityEngine;

internal sealed class AAds_SessionMAndroidImpl : MonoBehaviour
{
	public event Action<string> SessionStatusChanged;

	public event Action<string> ActivityStatusChanged;

	public event Action<string> UnclaimedAchievementReceived;

	public event Action<string> UserInfoChanged;

	public event Action<string> SessionFailed;

	private void OnSessionStatusChanged(string message)
	{
		RaiseEvent(this.SessionStatusChanged, message);
	}

	private void OnActivityStatusChanged(string message)
	{
		RaiseEvent(this.ActivityStatusChanged, message);
	}

	private void OnUnclaimedAchievementReceived(string message)
	{
		RaiseEvent(this.UnclaimedAchievementReceived, message);
	}

	private void OnSessionFailed(string message)
	{
		RaiseEvent(this.SessionFailed, message);
	}

	private void OnUserInfoChanged(string message)
	{
		RaiseEvent(this.UserInfoChanged, message);
	}

	private void RaiseEvent(Action<string> action, string message)
	{
		if (action != null)
		{
			action(message);
		}
	}
}
