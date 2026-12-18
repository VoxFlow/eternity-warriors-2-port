using System;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AAds.Implementation
{
	public sealed class DummyKInvite : IDisposable, IKInvite
	{
		public bool Supported
		{
			get
			{
				return false;
			}
		}

		public event EventHandler<RewardsReceivedEventArgs> RewardsReceived;

		public void Init()
		{
		}

		public void Dispose()
		{
			this.RewardsReceived = null;
		}

		public void Launch()
		{
		}

		public void QueryRewards()
		{
			this.RewardsReceived.Raise(this, RewardsReceivedEventArgs.CreateFailed(new NotSupportedException()));
		}

		public void Confirm(IReward reward)
		{
		}
	}
}
