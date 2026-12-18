namespace Glu.Plugins.AAds
{
	public class VideoAdsReward
	{
		public string Network { get; private set; }

		public string Currency { get; private set; }

		public int Amount { get; private set; }

		public VideoAdsReward(string network, string currency, int amount)
		{
			Network = network;
			Currency = currency;
			Amount = amount;
		}
	}
}
