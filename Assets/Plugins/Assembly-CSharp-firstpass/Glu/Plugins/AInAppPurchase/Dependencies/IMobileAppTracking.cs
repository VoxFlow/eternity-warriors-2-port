namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	public interface IMobileAppTracking
	{
		void TrackRevenue(string eventId, double price, string currency);

		void TrackPurchase(string eventId, double price, string currency, string data, string signature);
	}
}
