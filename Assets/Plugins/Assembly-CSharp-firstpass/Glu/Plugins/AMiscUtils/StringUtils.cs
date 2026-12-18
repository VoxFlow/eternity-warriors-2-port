using System;
using System.Collections.Generic;
using System.Text;

namespace Glu.Plugins.AMiscUtils
{
	public static class StringUtils
	{
		public static string Fmt(this string format, params object[] args)
		{
			return string.Format(format, args);
		}

		public static bool IsEmpty(this string s)
		{
			return string.IsNullOrEmpty(s);
		}

		public static bool EqualsIgnoreCase(this string thisString, string otherString)
		{
			if (thisString == otherString)
			{
				return true;
			}
			if (thisString != null && otherString != null)
			{
				return thisString.ToLowerInvariant() == otherString.ToLowerInvariant();
			}
			return false;
		}

		public static IList<string> SplitPipeSeparatedString(string s)
		{
			int length = s.Length;
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < length; i++)
			{
				char c = s[i];
				switch (c)
				{
				case '|':
					list.Add(stringBuilder.ToString());
					stringBuilder.Remove(0, stringBuilder.Length);
					break;
				case '\\':
					i++;
					if (i == length)
					{
						throw new ArgumentException("String ends with '\\'");
					}
					stringBuilder.Append(s[i]);
					break;
				default:
					stringBuilder.Append(c);
					break;
				}
			}
			list.Add(stringBuilder.ToString());
			return list;
		}
	}
}
