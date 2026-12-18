using Glu.Plugins.AInAppPurchase.Utils;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	internal class TapjoySubscriptionPayPerActionHandler
	{
		private readonly ITapjoy _tapjoy;

		private readonly string _tapjoyPpaSubscription;

		public TapjoySubscriptionPayPerActionHandler(ITapjoy tapjoy, string tapjoyPpaSubscription)
		{
			Contract.RequiresNotNull(tapjoy, "tapjoy");
			Contract.RequiresNotNull(tapjoyPpaSubscription, "tapjoyPpaSubscription");
			_tapjoy = tapjoy;
			_tapjoyPpaSubscription = tapjoyPpaSubscription;
		}

		public void OnPurchaseConfirmed(object sender, ReceiptReceivedEventArgs e)
		{
			if (e.ResponseOrigin == ResponseOrigin.PurchaseRequest)
			{
				Receipt receipt = e.Receipt;
				bool flag = receipt.Type == ItemType.Subscription;
				if (_tapjoy != null && flag && receipt.Sku.ToLower().Contains("gold"))
				{
					_tapjoy.ActionComplete(_tapjoyPpaSubscription);
				}
			}
		}
	}
}
