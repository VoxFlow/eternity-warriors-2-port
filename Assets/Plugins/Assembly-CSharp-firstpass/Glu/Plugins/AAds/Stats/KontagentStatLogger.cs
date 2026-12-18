using System;
using System.Collections.Generic;

namespace Glu.Plugins.AAds.Stats
{
	public class KontagentStatLogger : IStatLogger
	{
		public delegate KontagentStatEvent Converter(StatEvent e);

		private Converter converter;

		public KontagentStatLogger()
		{
			converter = DefaultConverter;
		}

		public KontagentStatLogger(Converter converter)
		{
			this.converter = converter;
		}

		public void LogEvent(StatEvent e)
		{
			LogEventImpl(converter(e));
		}

		private static KontagentStatEvent DefaultConverter(StatEvent e)
		{
			KontagentStatEvent kontagentStatEvent = new KontagentStatEvent();
			kontagentStatEvent.Event = e.Event;
			kontagentStatEvent.Data = e.Data;
			return kontagentStatEvent;
		}

		private static void LogEventImpl(KontagentStatEvent e)
		{
			List<string> list = new List<string>();
			AddIf(list, "st1", e.St1, () => e.St1 != null);
			AddIf(list, "st2", e.St2, () => e.St2 != null);
			AddIf(list, "st3", e.St3, () => e.St3 != null);
			if (e.Value.HasValue)
			{
				Add(list, "v", e.Value.Value);
			}
			if (e.Level.HasValue)
			{
				Add(list, "l", e.Level.Value);
			}
			if (e.Data != null)
			{
				foreach (KeyValuePair<string, string> datum in e.Data)
				{
					Add(list, datum.Key, datum.Value);
				}
			}
			AStats.Kontagent.LogEvent(e.Event, list.ToArray());
		}

		private static void AddIf<T>(IList<string> dst, string key, T val, Func<bool> predicate)
		{
			if (predicate())
			{
				Add(dst, key, val);
			}
		}

		private static void Add<T>(IList<string> dst, string key, T val)
		{
			dst.Add(key);
			dst.Add((val == null) ? null : val.ToString());
		}
	}
}
