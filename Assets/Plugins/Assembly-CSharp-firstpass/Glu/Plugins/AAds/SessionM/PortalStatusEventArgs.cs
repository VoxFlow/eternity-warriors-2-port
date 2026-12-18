using System;

namespace Glu.Plugins.AAds.SessionM
{
	public sealed class PortalStatusEventArgs : EventArgs
	{
		public ActivityStatus Status { get; private set; }

		public SessionError Error { get; private set; }

		public PortalStatusEventArgs(ActivityStatus status, SessionError error)
		{
			Status = status;
			Error = error;
		}
	}
}
