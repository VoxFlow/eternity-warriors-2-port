using System;

namespace Glu.Plugins.AAds.Implementation
{
	public interface ISponsorPay : IDisposable
	{
		bool Supported { get; }

		event EventHandler<RewardsReceivedEventArgs> RewardsReceived;

		void Init();

		void LaunchOfferWall();

		void QueryRewards();

		void ActionComplete(string actionId);
	}
}
