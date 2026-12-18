namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	public class DependencyManager
	{
		public IFlurry Flurry { get; set; }

		public IKontagent Kontagent { get; set; }

		public IMobileAppTracking MobileAppTracking { get; set; }

		public IPlayHaven PlayHaven { get; set; }

		public ITapjoy Tapjoy { get; set; }

		public IAJavaTools AJavaTools { get; set; }
	}
}
