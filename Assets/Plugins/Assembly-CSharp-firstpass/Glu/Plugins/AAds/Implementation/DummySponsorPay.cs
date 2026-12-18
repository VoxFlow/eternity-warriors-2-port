using System;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AAds.Implementation
{
	public sealed class DummySponsorPay : IDisposable, ISponsorPay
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

		public void LaunchOfferWall()
		{
		}

		public void QueryRewards()
		{
			this.RewardsReceived.Raise(this, RewardsReceivedEventArgs.CreateFailed(new NotSupportedException()));
		}

		public void ActionComplete(string actionId)
		{
		}
	}
}
