using System.Collections.Generic;

namespace Glu.Plugins.AAds.Stats
{
	public class DelegatingStatLogger : IStatLogger
	{
		private IList<IStatLogger> loggers;

		public DelegatingStatLogger()
		{
			loggers = new List<IStatLogger>();
		}

		public void LogEvent(StatEvent e)
		{
			foreach (IStatLogger logger in loggers)
			{
				logger.LogEvent(e);
			}
		}

		public void AddLogger(IStatLogger logger)
		{
			loggers.Add(logger);
		}
	}
}
