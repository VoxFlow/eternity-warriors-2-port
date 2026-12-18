using System;

public class P2PConnectionEventArgs : EventArgs
{
	public enum ConnectionStatus
	{
		P2PConnected = 0,
		P2PDisconnected = 1
	}

	private string participantID;

	private ConnectionStatus status { get; set; }

	public P2PConnectionEventArgs(ConnectionStatus _status, string _participantID)
	{
		status = _status;
		participantID = _participantID;
	}

	public ConnectionStatus GetStatus()
	{
		return status;
	}

	public string ParticipantID()
	{
		return participantID;
	}
}
