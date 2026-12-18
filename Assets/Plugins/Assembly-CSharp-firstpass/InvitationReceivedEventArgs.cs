using System;
using UnityEngine;

public class InvitationReceivedEventArgs : EventArgs
{
	private string[] invitation_data;

	public InvitationReceivedEventArgs(string invData)
	{
		if (!string.IsNullOrEmpty(invData))
		{
			invitation_data = invData.Split('|');
		}
	}

	public string GetRoomVariant()
	{
		if (invitation_data == null || invitation_data.Length == 0)
		{
			Debug.LogError("No data!!!");
			return string.Empty;
		}
		return invitation_data[0];
	}

	public string GetInvitationId()
	{
		if (invitation_data == null || invitation_data.Length == 0)
		{
			Debug.LogError("No data!!!");
			return string.Empty;
		}
		return invitation_data[1];
	}

	public string GetApplicationId()
	{
		if (invitation_data == null || invitation_data.Length == 0)
		{
			Debug.LogError("No data!!!");
			return string.Empty;
		}
		return invitation_data[2];
	}

	public string GetInvitorsParticipantId()
	{
		if (invitation_data == null || invitation_data.Length == 0)
		{
			Debug.LogError("No data!!!");
			return string.Empty;
		}
		return invitation_data[3];
	}
}
