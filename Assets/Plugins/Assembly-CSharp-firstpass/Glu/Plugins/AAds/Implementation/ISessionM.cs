using System;
using Glu.Plugins.AAds.SessionM;

namespace Glu.Plugins.AAds.Implementation
{
	public interface ISessionM : IDisposable
	{
		bool Supported { get; }

		bool AutoPresentModeEnabled { get; set; }

		event EventHandler<SessionMSessionStatusChangedEventArgs> SessionStatusChanged;

		event EventHandler<PortalStatusEventArgs> PortalStatusChanged;

		event EventHandler<SessionMUnclaimedAchievementReceivedEventArgs> UnclaimedAchievementReceived;

		event EventHandler<SessionMUserInfoChangedEventArgs> UserInfoChanged;

		void Init();

		void LogAction(string action);

		void ShowAchievement();

		void LaunchPortal();

		AchievementInfo GetLastUnclaimedAchievement();

		SessionStatus GetSessionStatus();

		UserInfo GetUserInfo();
	}
}
