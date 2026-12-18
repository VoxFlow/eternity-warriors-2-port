using System.Collections.Generic;
using UnityEngine;

public static class LanguageTextManager
{
	private static bool _loaded;

	private static Dictionary<string, string> _textTable;

	private static string _currentLang;

	public static bool Loaded
	{
		get
		{
			return _loaded;
		}
	}

	public static string CurrentLang
	{
		get
		{
			return _currentLang;
		}
	}

	public static string CurSystemLang
	{
		get
		{
			string language = LocalizationInfo.GetLanguage();
			if (language.ToUpper().Equals("zh-Hans".ToUpper()) || language.ToUpper().Equals("zhcn".ToUpper()))
			{
				return "zh-Hans";
			}
			if (language.ToUpper().Equals("zh-Hant".ToUpper()) || language.ToUpper().Equals("zhtw".ToUpper()))
			{
				return "zh-Hant";
			}
			if (language.ToUpper().Equals("ja".ToUpper()))
			{
				return "ja";
			}
			if (language.ToUpper().Equals("ko".ToUpper()))
			{
				return "ko";
			}
			if (language.ToUpper().StartsWith("pt".ToUpper()))
			{
				return "pt";
			}
			if (language.ToUpper().Equals("fr".ToUpper()))
			{
				return "fr";
			}
			if (language.ToUpper().Equals("de".ToUpper()))
			{
				return "de";
			}
			if (language.ToUpper().Equals("th".ToUpper()))
			{
				return "th";
			}
			return "en";
		}
	}

	public static bool IsMultiFont()
	{
		if (CurSystemLang.ToUpper().Equals("en".ToUpper()))
		{
			return true;
		}
		return false;
	}

	public static void LoadDataBase(string lang, LanguageDataBase dataBaseVal)
	{
		_loaded = false;
		LanguageDataBase languageDataBase = null;
		languageDataBase = dataBaseVal;
		if (languageDataBase != null)
		{
			_currentLang = lang;
			LoadDataBase(languageDataBase);
		}
		else
		{
			Debug.LogError("multilanguage error: can not find the database!!!!!");
		}
	}

	private static void LoadDataBase(LanguageDataBase database)
	{
		if (_textTable == null)
		{
			_textTable = new Dictionary<string, string>();
		}
		LanguageTextEntry[] stringTable = database.stringTable;
		foreach (LanguageTextEntry languageTextEntry in stringTable)
		{
			_textTable[languageTextEntry.key] = languageTextEntry.text;
		}
		_loaded = true;
	}

	public static string GetString(string key)
	{
		string result = "null string, id:" + key;
		if (!string.IsNullOrEmpty(key) && _loaded && _textTable.ContainsKey(key))
		{
			result = _textTable[key];
		}
		return result;
	}
}
