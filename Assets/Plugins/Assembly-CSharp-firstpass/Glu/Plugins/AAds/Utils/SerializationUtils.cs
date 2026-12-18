using System;
using System.Collections.Generic;
using System.Text;

namespace Glu.Plugins.AAds.Utils
{
	internal static class SerializationUtils
	{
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
