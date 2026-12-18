namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	public interface IPlayHaven
	{
		string ResolutionSuccess { get; }

		string ResolutionCancel { get; }

		string ResolutionError { get; }

		void ReportResolution(string sku, int count, string code);
	}
}
