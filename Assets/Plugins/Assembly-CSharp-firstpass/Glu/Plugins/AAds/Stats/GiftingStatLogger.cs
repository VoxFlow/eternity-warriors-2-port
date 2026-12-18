using System.Collections.Generic;
using System.Linq;

namespace Glu.Plugins.AAds.Stats
{
	public class GiftingStatLogger : IStatLogger
	{
		public const string ContextKey = "gifting";

		public const string CodeKey = "code";

		public const string TypeKey = "type";

		public const string AmountKey = "amount";

		public const string CountryKey = "country";

		public const string CampaignKey = "campaign";

		public const string FailureMessageKey = "failureMessage";

		public const string SuccessEventName = "succeeded";

		public const string FailureEventName = "failure";

		public const string CampaignClickedEventName = "campaignClicked";

		public const string RedeemClickedEventName = "redeemClicked";

		public const string ClosedEventName = "closed";

		public const string OpenedEventName = "opened";

		private IStatLogger impl;

		public GiftingStatLogger()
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
			Dictionary<string, string> dictionary = new Dictionary<string, string>(e.Data);
			if (e.Value.HasValue)
			{
				dictionary[e.ValueKey] = e.Value.ToString();
			}
			FlurryStatEvent flurryStatEvent = new FlurryStatEvent();
			flurryStatEvent.Event = "A_GIFTING_" + e.Event.ToUpperInvariant();
			flurryStatEvent.Data = dictionary;
			return flurryStatEvent;
		}

		private static KontagentStatEvent KontagentStatConverter(StatEvent e)
		{
			KontagentStatEvent kontagentStatEvent = new KontagentStatEvent();
			kontagentStatEvent.Event = e.Event;
			kontagentStatEvent.St1 = "AAds";
			kontagentStatEvent.St2 = "Gifting";
			KontagentStatEvent kontagentStatEvent2 = kontagentStatEvent;
			if (e.Value.HasValue)
			{
				kontagentStatEvent2.Value = e.Value;
			}
			if (e.Data.Any())
			{
				kontagentStatEvent2.Data = e.Data;
			}
			return kontagentStatEvent2;
		}
	}
}
