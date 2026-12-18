using Glu.Plugins.AInAppPurchase.Utils;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	internal class PlayHavenVirtualGoodPromotionHandler
	{
		private readonly IPlayHaven _playHaven;

		public PlayHavenVirtualGoodPromotionHandler(IPlayHaven playHaven)
		{
			Contract.RequiresNotNull(playHaven, "playHaven");
			_playHaven = playHaven;
		}

		public void OnPurchaseConfirmed(object sender, ReceiptReceivedEventArgs e)
		{
			if (e.ResponseOrigin == ResponseOrigin.PurchaseRequest)
			{
				_playHaven.ReportResolution(e.Sku, 1, _playHaven.ResolutionSuccess);
			}
		}

		public void OnPurchaseCancelled(object sender, ReceiptReceivedEventArgs e)
		{
			_playHaven.ReportResolution(e.Sku, 1, _playHaven.ResolutionCancel);
		}

		public void OnPurchaseFailed(object sender, ReceiptReceivedEventArgs e)
		{
			_playHaven.ReportResolution(e.Sku, 1, _playHaven.ResolutionError);
		}
	}
}
