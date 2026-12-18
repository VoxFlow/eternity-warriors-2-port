using System;

namespace Glu.Plugins.AAds.Implementation
{
	public interface IKInvite : IDisposable
	{
		bool Supported { get; }

		event EventHandler<RewardsReceivedEventArgs> RewardsReceived;

		void Init();

		void Launch();

		void QueryRewards();

		void Confirm(IReward reward);
	}
}
