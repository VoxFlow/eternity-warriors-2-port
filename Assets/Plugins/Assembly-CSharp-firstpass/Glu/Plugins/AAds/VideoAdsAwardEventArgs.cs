using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Glu.Plugins.AAds
{
	public class VideoAdsAwardEventArgs : EventArgs
	{
		public int Sum { get; private set; }

		public IList<VideoAdsReward> Rewards { get; private set; }

		public VideoAdsAwardEventArgs(IList<VideoAdsReward> rewards)
		{
			Sum = rewards.Sum((VideoAdsReward r) => r.Amount);
			Rewards = new ReadOnlyCollection<VideoAdsReward>(rewards);
		}
	}
}
