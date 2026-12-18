namespace Glu.MobileAppTracking
{
	public class MobileAppTracking
	{
		private static void MAT_initialize(string advertiserId, string key)
		{
		}

		private static void MAT_trackAction(string eventName, string itemName, float itemPrice, string currencyCode)
		{
		}

		private static void MAT_trackSuccessfulPurchase(string productId, string transactionId, string receipt, float itemPrice, string currencyCode)
		{
		}

		public static void Init(string advertiserId, string appKey)
		{
			MobileAppTrackingLogger.Debug("Initialized with advertiserId:{0}, appKey:{1}", advertiserId, appKey);
			MAT_initialize(advertiserId, appKey);
			TrackAction("open");
		}

		public static void TrackAction(string eventName)
		{
			TrackAction(eventName, null, 0f, null);
		}

		public static void TrackAction(string eventName, string itemName, float itemPrice, string currencyCode)
		{
			if (!Integrity.IsJailbroken() || currencyCode == null)
			{
				if (itemName != null)
				{
					MobileAppTrackingLogger.Debug("Track purchase event:{0}\nitem:{1}\nprice:{2}\ncurrency code:{3}", eventName, itemName, itemPrice, currencyCode);
				}
				else
				{
					MobileAppTrackingLogger.Debug("Track event:{0}", eventName);
				}
				MAT_trackAction(eventName, itemName, itemPrice, currencyCode);
			}
		}

		public static void TrackSuccessfulPurchase(string productId, string transactionId, string receipt, float itemPrice, string currencyCode)
		{
			MobileAppTrackingLogger.Debug("Track successful purchase, productId:{0}\ntransactionId:{1}\nreceipt:{2}\nprice{3}\ncurrencyCode{4}", productId, transactionId, receipt, itemPrice, currencyCode);
			MAT_trackSuccessfulPurchase(productId, transactionId, receipt, itemPrice, currencyCode);
		}
	}
}
