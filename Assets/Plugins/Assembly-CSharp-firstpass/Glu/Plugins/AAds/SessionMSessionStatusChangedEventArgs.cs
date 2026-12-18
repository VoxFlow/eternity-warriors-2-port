using System;
using Glu.Plugins.AAds.SessionM;

namespace Glu.Plugins.AAds
{
	public class SessionMSessionStatusChangedEventArgs : EventArgs
	{
		public SessionStatus Status { get; private set; }

		public SessionError Error { get; private set; }

		public SessionMSessionStatusChangedEventArgs(SessionStatus status, SessionError error)
		{
			Status = status;
			Error = error;
		}
	}
}
