using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Glu.Plugins.AAds
{
	public sealed class RewardsReceivedEventArgs : AsyncCompletedEventArgs
	{
		public IList<IReward> Rewards { get; private set; }

		public bool Successful
		{
			get
			{
				return !base.Cancelled && base.Error == null;
			}
		}

		private RewardsReceivedEventArgs(Exception exception, bool cancelled)
			: base(exception, cancelled, null)
		{
		}

		private RewardsReceivedEventArgs(IReward reward)
			: base(null, false, null)
		{
			Rewards = new ReadOnlyCollection<IReward>(new IReward[1] { reward });
		}

		private RewardsReceivedEventArgs(IList<IReward> rewards)
			: base(null, false, null)
		{
			Rewards = new ReadOnlyCollection<IReward>(rewards);
		}

		public static RewardsReceivedEventArgs CreateFailed(Exception exception)
		{
			return new RewardsReceivedEventArgs(exception, false);
		}

		public static RewardsReceivedEventArgs CreateCancelled()
		{
			return new RewardsReceivedEventArgs(null, true);
		}

		public static RewardsReceivedEventArgs CreateSuccessful(IList<IReward> rewards)
		{
			return new RewardsReceivedEventArgs(rewards);
		}

		public static RewardsReceivedEventArgs CreateSuccessful(IReward reward)
		{
			return new RewardsReceivedEventArgs(reward);
		}
	}
}
