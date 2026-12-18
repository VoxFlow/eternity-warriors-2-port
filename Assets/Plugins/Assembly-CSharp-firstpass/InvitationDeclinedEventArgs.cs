using System;
using UnityEngine;

public class InvitationDeclinedEventArgs : EventArgs
{
	private string[] participantIDs;

	public InvitationDeclinedEventArgs(string _participantIDs)
	{
		if (!string.IsNullOrEmpty(_participantIDs))
		{
			participantIDs = _participantIDs.Split('|');
		}
	}

	public int GetLength()
	{
		if (participantIDs != null)
		{
			Debug.LogError("participantIDs is null!!!");
			return participantIDs.Length;
		}
		return 0;
	}

	public string GetParticipantIDAtIndex(int idx)
	{
		if (participantIDs == null || idx > participantIDs.Length - 1)
		{
			Debug.LogError("participantIDs is null or index out of bounds!");
			return string.Empty;
		}
		return participantIDs[idx];
	}
}
