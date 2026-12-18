using System.Collections.Generic;

namespace Glu.Plugins.AAds.Stats
{
	public class KontagentStatEvent
	{
		public string Event { get; set; }

		public int? Value { get; set; }

		public int? Level { get; set; }

		public string St1 { get; set; }

		public string St2 { get; set; }

		public string St3 { get; set; }

		public IDictionary<string, string> Data { get; set; }
	}
}
