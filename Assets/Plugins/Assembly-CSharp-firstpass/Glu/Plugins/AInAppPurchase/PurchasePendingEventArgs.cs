using System;

namespace Glu.Plugins.AInAppPurchase
{
	public class PurchasePendingEventArgs : EventArgs
	{
		public string Sku { get; private set; }

		public string Token { get; private set; }

		public ResponseOrigin ResponseOrigin { get; private set; }

		public PurchasePendingEventArgs(string token, string sku, ResponseOrigin origin)
		{
			Sku = sku;
			Token = token;
			ResponseOrigin = origin;
		}

		public override string ToString()
		{
			return string.Format("PurchasePendingEventArgs{{Sku='{0}', Token='{1}', ResponseOrigin={2}}}", Sku, Token, ResponseOrigin);
		}
	}
}
