using System;

namespace Glu.Plugins.AAds.SessionM
{
	public class UserInfo
	{
		public int PointBalance { get; internal set; }

		public int UnclaimedAchievementCount { get; internal set; }

		public int UnclaimedAchievementValue { get; internal set; }

		public bool OptedOut { get; internal set; }

		[Obsolete("Use OptedOut")]
		public bool IsOptedOut
		{
			get
			{
				return OptedOut;
			}
		}

		public override string ToString()
		{
			return string.Format("UserInfo{{PointBalance={0}, UnclaimedAchievementCount={1}, UnclaimedAchievementValue={2}, OptedOut={3}}}", PointBalance, UnclaimedAchievementCount, UnclaimedAchievementValue, OptedOut);
		}
	}
}
