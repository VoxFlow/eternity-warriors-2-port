using System;
using Glu.Plugins.AAds.SessionM;

namespace Glu.Plugins.AAds.Implementation
{
	public sealed class DummySessionM : IDisposable, ISessionM
	{
		private UserInfo _userInfo;

		public bool AutoPresentModeEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Supported
		{
			get
			{
				return false;
			}
		}

		public event EventHandler<SessionMSessionStatusChangedEventArgs> SessionStatusChanged { add { } remove { } }   // CS0067: never raised (2026-11-18, p6_warning_fixes.py)

		public event EventHandler<PortalStatusEventArgs> PortalStatusChanged { add { } remove { } }   // CS0067: never raised (2026-11-18, p6_warning_fixes.py)

		public event EventHandler<SessionMUnclaimedAchievementReceivedEventArgs> UnclaimedAchievementReceived { add { } remove { } }   // CS0067: never raised (2026-11-18, p6_warning_fixes.py)

		public event EventHandler<SessionMUserInfoChangedEventArgs> UserInfoChanged { add { } remove { } }   // CS0067: never raised (2026-11-18, p6_warning_fixes.py)

		public DummySessionM()
		{
			_userInfo = new UserInfo();
		}

		public void Init()
		{
		}

		public void Dispose()
		{
		}

		public void LaunchPortal()
		{
		}

		public void LogAction(string action)
		{
		}

		public void ShowAchievement()
		{
		}

		public AchievementInfo GetLastUnclaimedAchievement()
		{
			return null;
		}

		public SessionStatus GetSessionStatus()
		{
			return SessionStatus.Stopped;
		}

		public UserInfo GetUserInfo()
		{
			return _userInfo;
		}
	}
}
