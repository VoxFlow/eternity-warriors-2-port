using System;
using UnityEngine;

namespace Glu.Plugins.AAds.Implementation
{
	public class KInviteComponent : MonoBehaviour
	{
		public event Action Resumed;

		public event Action Paused;

		public event Action<string> RewardsReceived;

		private void OnApplicationPause(bool paused)
		{
			Action action = ((!paused) ? this.Resumed : this.Paused);
			if (action != null)
			{
				action();
			}
		}

		private void OnKInviteRewardsReceived(string message)
		{
			Action<string> rewardsReceived = this.RewardsReceived;
			if (rewardsReceived != null)
			{
				rewardsReceived(message);
			}
		}
	}
}
