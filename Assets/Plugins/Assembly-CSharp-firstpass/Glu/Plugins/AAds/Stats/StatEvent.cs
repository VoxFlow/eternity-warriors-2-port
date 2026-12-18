using System.Collections.Generic;

namespace Glu.Plugins.AAds.Stats
{
	public class StatEvent
	{
		private static IList<string> noContext = new List<string>();

		private static IDictionary<string, string> noData = new Dictionary<string, string>();

		private IList<string> context;

		private IDictionary<string, string> data;

		public string Event { get; private set; }

		public string ValueKey { get; private set; }

		public int? Value { get; private set; }

		public IList<string> Context
		{
			get
			{
				return context ?? noContext;
			}
		}

		public IDictionary<string, string> Data
		{
			get
			{
				return data ?? noData;
			}
		}

		public StatEvent(string eventName)
		{
			Event = eventName;
		}

		public StatEvent AddContext(string context)
		{
			if (this.context == null)
			{
				this.context = new List<string>();
			}
			this.context.Add(context);
			return this;
		}

		public StatEvent AddData<T>(string key, T value)
		{
			if (data == null)
			{
				data = new Dictionary<string, string>();
			}
			data[key] = ((value == null) ? null : value.ToString());
			return this;
		}

		public StatEvent SetValue(string key, int value)
		{
			Value = value;
			ValueKey = key;
			return this;
		}
	}
}
