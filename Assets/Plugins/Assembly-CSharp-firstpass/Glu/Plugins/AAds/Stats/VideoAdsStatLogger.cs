using System.Collections.Generic;
using System.Linq;

namespace Glu.Plugins.AAds.Stats
{
	public class VideoAdsStatLogger : IStatLogger
	{
		public const string ContextKey = "videoad";

		public const string ValueKey = "value";

		public const string NetworkKey = "network";

		private IStatLogger impl;

		public VideoAdsStatLogger()
		{
			impl = InitStatLogger();
		}

		public void LogEvent(StatEvent e)
		{
			impl.LogEvent(e);
		}

		private static IStatLogger InitStatLogger()
		{
			DelegatingStatLogger delegatingStatLogger = new DelegatingStatLogger();
			delegatingStatLogger.AddLogger(new FlurryStatLogger(FlurryStatConverter));
			delegatingStatLogger.AddLogger(new KontagentStatLogger(KontagentStatConverter));
			return delegatingStatLogger;
		}

		private static FlurryStatEvent FlurryStatConverter(StatEvent e)
		{
			IDictionary<string, string> dictionary = e.Data;
			if (e.Value.HasValue)
			{
				dictionary = new Dictionary<string, string>(e.Data);
				dictionary[e.ValueKey] = e.Value.ToString();
			}
			FlurryStatEvent flurryStatEvent = new FlurryStatEvent();
			flurryStatEvent.Event = "A_VIDEO_ADS_" + e.Event.ToUpperInvariant();
			flurryStatEvent.Data = dictionary;
			return flurryStatEvent;
		}

		private static KontagentStatEvent KontagentStatConverter(StatEvent e)
		{
			KontagentStatEvent kontagentStatEvent = new KontagentStatEvent();
			kontagentStatEvent.Event = e.Event;
			kontagentStatEvent.St1 = "AAds";
			kontagentStatEvent.St2 = "VideoAds";
			KontagentStatEvent kontagentStatEvent2 = kontagentStatEvent;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(e.Data);
			if (e.Context.Contains("videoad"))
			{
				kontagentStatEvent2.St3 = e.Event;
				kontagentStatEvent2.Event = dictionary["network"];
				dictionary.Remove("network");
			}
			if (dictionary.Any())
			{
				kontagentStatEvent2.Data = dictionary;
			}
			return kontagentStatEvent2;
		}
	}
}
