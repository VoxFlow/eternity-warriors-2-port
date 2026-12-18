using System;
using Glu.Plugins.AAds;
using UnityEngine;

internal class AAds_Gifting : MonoBehaviour
{
	private bool destroyed;

	public event Action Destroyed;

	public event Action<string> GiftingSuccess;

	public event Action<string> GiftingFailure;

	public event Action<string> GiftingClosed;

	public event Action<string> CampaignClicked;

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

	private void HandleGiftingSuccess(string message)
	{
		Action<string> giftingSuccess = this.GiftingSuccess;
		if (giftingSuccess != null)
		{
			giftingSuccess(message);
		}
	}

	private void HandleGiftingFailure(string message)
	{
		Action<string> giftingFailure = this.GiftingFailure;
		if (giftingFailure != null)
		{
			giftingFailure(message);
		}
	}

	private void HandleGiftingClosed(string message)
	{
		Action<string> giftingClosed = this.GiftingClosed;
		if (giftingClosed != null)
		{
			giftingClosed(message);
		}
	}

	private void HandleCampaignClicked(string campaignName)
	{
		Action<string> campaignClicked = this.CampaignClicked;
		if (campaignClicked != null)
		{
			campaignClicked(campaignName);
		}
	}

	private void onCustomTap(string info)
	{
		string[] array = info.Split('|');
		string text = array[0];
		string text2 = array[1];
		float num = float.Parse(array[2]);
		float num2 = float.Parse(array[3]);
		Debug.Log("Unity: onCustomTap [" + text + "] " + text2 + " at (" + num + "," + num2 + ")");
		if (text.Equals(text))
		{
			Gifting.Launch();
		}
	}
}
