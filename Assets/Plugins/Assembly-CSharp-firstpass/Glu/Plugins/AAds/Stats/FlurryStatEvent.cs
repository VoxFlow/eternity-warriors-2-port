using System.Collections.Generic;

namespace Glu.Plugins.AAds.Stats
{
	public class FlurryStatEvent
	{
		public string Event { get; set; }

		public IDictionary<string, string> Data { get; set; }
	}
}
