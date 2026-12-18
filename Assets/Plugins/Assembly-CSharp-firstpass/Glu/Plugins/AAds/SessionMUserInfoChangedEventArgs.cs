using System;
using Glu.Plugins.AAds.SessionM;

namespace Glu.Plugins.AAds
{
	public class SessionMUserInfoChangedEventArgs : EventArgs
	{
		public UserInfo UserInfo { get; private set; }

		public SessionMUserInfoChangedEventArgs(UserInfo userInfo)
		{
			UserInfo = userInfo;
		}
	}
}
