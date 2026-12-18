using System;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AAds.SessionM
{
	public class AchievementInfo
	{
		public string Action { get; private set; }

		public string Message { get; private set; }

		public string Name { get; private set; }

		public bool Custom { get; private set; }

		[Obsolete("Use Custom")]
		public bool IsCustom
		{
			get
			{
				return Custom;
			}
		}

		public int PointValue { get; private set; }

		public AchievementInfo(string action, string message, string name, bool custom, int pointValue)
		{
			Action = action;
			Message = message;
			Name = name;
			Custom = custom;
			PointValue = pointValue;
		}

		public override string ToString()
		{
			return "AchievementInfo{{Action={0}, Message={1}, Name={2}, Custom={3}, PointValue={4}}}".Fmt(Action, Message, Name, Custom, PointValue);
		}
	}
}
