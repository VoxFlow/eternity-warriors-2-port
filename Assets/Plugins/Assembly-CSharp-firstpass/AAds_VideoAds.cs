using System;
using UnityEngine;

internal class AAds_VideoAds : MonoBehaviour
{
	private bool destroyed;

	public event Action Destroyed;

	public event Action<string> AwardReceived;

	public event Action<string> Closed;

	public event Action<string> WatchingVideoStarted;

	public event Action<string> VideoAdFailed;

	public event Action<string> NoMoreVideoAds;

	public event Action<string> OfferWallLaunching;

	public event Action<string> InviteLaunching;

	public void Dispose()
	{
		if (!destroyed)
		{
			destroyed = true;
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnDestroy()
	{
		if (!destroyed)
		{
			destroyed = true;
			Action action = this.Destroyed;
			if (action != null)
			{
				action();
			}
		}
	}

	private void OnVideoAdsReward(string message)
	{
		RaiseEvent(this.AwardReceived, message);
	}

	private void OnVideoAdsClosed(string message)
	{
		RaiseEvent(this.Closed, message);
	}

	private void OnVideoAdsStartedWatching(string message)
	{
		RaiseEvent(this.WatchingVideoStarted, message);
	}

	private void OnVideoAdsFailed(string message)
	{
		RaiseEvent(this.VideoAdFailed, message);
	}

	private void OnVideoAdsNoMore(string message)
	{
		RaiseEvent(this.NoMoreVideoAds, message);
	}

	private void OnVideoAdsLaunchingOfferWall(string message)
	{
		RaiseEvent(this.OfferWallLaunching, message);
	}

	private void OnVideoAdsLaunchingInvite(string message)
	{
		RaiseEvent(this.InviteLaunching, message);
	}

	private void RaiseEvent(Action<string> action, string message)
	{
		if (action != null)
		{
			action(message);
		}
	}
}
