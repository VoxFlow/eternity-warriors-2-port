namespace Glu
{
	public class ChartBoost
	{
		private static bool isInitialized;

		private static void ChartBoost_initialize(string appId, string appSignature)
		{
		}

		private static void ChartBoost_showInterstitial(string location)
		{
		}

		public static void Init(string appId, string appSignature)
		{
			if (!isInitialized)
			{
				ChartBoost_initialize(appId, appSignature);
				isInitialized = true;
			}
		}

		public static void ShowInterstitial()
		{
			ShowInterstitial(null);
		}

		public static void ShowInterstitial(string location)
		{
			ChartBoost_showInterstitial(location);
		}
	}
}
