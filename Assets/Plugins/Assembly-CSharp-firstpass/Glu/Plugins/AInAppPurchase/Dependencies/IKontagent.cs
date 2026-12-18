using System.Collections.Generic;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	public interface IKontagent
	{
		void LogEvent(string eventId, IList<string> args);
	}
}
