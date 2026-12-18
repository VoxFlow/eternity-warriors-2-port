using System;
using Glu.Plugins.AAds.SessionM;

namespace Glu.Plugins.AAds
{
	public sealed class SessionMUnclaimedAchievementReceivedEventArgs : EventArgs
	{
		public AchievementInfo AchievementInfo { get; private set; }

		public SessionMUnclaimedAchievementReceivedEventArgs(AchievementInfo achievement)
		{
			AchievementInfo = achievement;
		}
	}
}
