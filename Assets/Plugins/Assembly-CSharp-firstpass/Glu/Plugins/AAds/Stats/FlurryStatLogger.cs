namespace Glu.Plugins.AAds.Stats
{
	public class FlurryStatLogger : IStatLogger
	{
		public delegate FlurryStatEvent Converter(StatEvent e);

		private Converter converter;

		public FlurryStatLogger()
		{
			converter = DefaultConverter;
		}

		public FlurryStatLogger(Converter converter)
		{
			this.converter = converter;
		}

		public void LogEvent(StatEvent e)
		{
			LogEventImpl(converter(e));
		}

		private static FlurryStatEvent DefaultConverter(StatEvent e)
		{
			FlurryStatEvent flurryStatEvent = new FlurryStatEvent();
			flurryStatEvent.Event = e.Event;
			flurryStatEvent.Data = e.Data;
			return flurryStatEvent;
		}

		private void LogEventImpl(FlurryStatEvent e)
		{
			AStats.Flurry.LogEvent(e.Event, e.Data);
		}
	}
}
