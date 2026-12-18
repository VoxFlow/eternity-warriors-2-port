using System.Collections.Generic;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	public interface IFlurry
	{
		void LogEvent(string eventId, IList<string> args);
	}
}
