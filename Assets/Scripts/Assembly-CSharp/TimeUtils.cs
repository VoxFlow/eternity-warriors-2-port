using System;
using UnityEngine;

public static class TimeUtils
{
	public static DateTime ConvertFromStringWithSplit(string timeStr, string split)
	{
		string[] array = timeStr.Split(split.ToCharArray());
		if (array.Length != 6)
		{
			Debug.LogError("wrong time string format or split");
		}
		int year = Convert.ToInt32(array[0]);
		int month = Convert.ToInt32(array[1]);
		int day = Convert.ToInt32(array[2]);
		int hour = Convert.ToInt32(array[3]);
		int minute = Convert.ToInt32(array[4]);
		int second = Convert.ToInt32(array[5]);
		return new DateTime(year, month, day, hour, minute, second);
	}

	public static string ConvertTimeDataToSplitString(DateTime dt)
	{
		string empty = string.Empty;
		string text = dt.Year.ToString();
		string text2 = dt.Month.ToString();
		string text3 = dt.Day.ToString();
		string text4 = dt.Hour.ToString();
		string text5 = dt.Minute.ToString();
		string text6 = dt.Second.ToString();
		return text + "," + text2 + "," + text3 + "," + text4 + "," + text5 + "," + text6;
	}

	public static TimeSpan GetTimeSpanFromString(string timeSpanStr)
	{
		string[] array = timeSpanStr.Split(",".ToCharArray());
		if (array.Length != 4)
		{
			Debug.LogError("wrong time span str format");
		}
		int days = Convert.ToInt32(array[0]);
		int hours = Convert.ToInt32(array[1]);
		int minutes = Convert.ToInt32(array[2]);
		int seconds = Convert.ToInt32(array[3]);
		return new TimeSpan(days, hours, minutes, seconds);
	}

	public static DateTime GetPSTDateTime()
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan value = new TimeSpan(-8, 0, 0);
		return utcNow.Add(value);
	}

	public static string GetTimeString(TimeSpan span)
	{
		string result = string.Empty;
		string text = LanguageTextManager.GetString("IDS_DAY");
		string text2 = LanguageTextManager.GetString("IDS_DAYS");
		string text3 = LanguageTextManager.GetString("IDS_HOUR");
		string text4 = LanguageTextManager.GetString("IDS_MINUTE");
		if (span.Days > 0)
		{
			result = ((span.Days <= 1) ? (span.Days + text) : (span.Days + text2));
		}
		else if (span.Hours > 0)
		{
			result = span.Hours + text3 + " " + span.Minutes + text4;
		}
		else if (span.Minutes > 0)
		{
			result = span.Minutes + text4;
		}
		return result;
	}

	public static string GetTimeStringForIapCountDown(string timeStrFromData)
	{
		TimeSpan timeSpanFromString = GetTimeSpanFromString(timeStrFromData);
		return GetTimeStringForIapCountDown(timeSpanFromString);
	}

	public static string GetTimeStringForIapCountDown(TimeSpan span)
	{
		int num = span.Days * 24 + span.Hours;
		int minutes = span.Minutes;
		int seconds = span.Seconds;
		string empty = string.Empty;
		if (num > 0)
		{
			empty = empty + num + ":";
			if (minutes < 10)
			{
				empty += "0";
			}
			return empty + minutes;
		}
		if (minutes > 0)
		{
			empty = empty + minutes + ":";
			if (seconds < 10)
			{
				empty += "0";
			}
			return empty + seconds;
		}
		empty += "00:";
		if (seconds < 10)
		{
			empty += "0";
		}
		return empty + seconds;
	}

	public static string GetTimeStringForDoubleCoinBuff(TimeSpan span)
	{
		int num = span.Days * 24 + span.Hours;
		int minutes = span.Minutes;
		int seconds = span.Seconds;
		string empty = string.Empty;
		if (num > 0)
		{
			empty = empty + num + ":";
			if (minutes < 10)
			{
				empty += "0";
			}
			return empty + minutes;
		}
		if (minutes > 0)
		{
			empty = empty + minutes + ":";
			if (seconds < 10)
			{
				empty += "0";
			}
			return empty + seconds;
		}
		empty += "00:";
		if (seconds < 10)
		{
			empty += "0";
		}
		return empty + seconds;
	}
}
