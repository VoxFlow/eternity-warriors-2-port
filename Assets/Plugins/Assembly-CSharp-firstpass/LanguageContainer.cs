using UnityEngine;

public class LanguageContainer : MonoBehaviour
{
	private static LanguageContainer _instance;

	public LanguageDataSet _localCommon;

	public LanguageDataSet[] _localeList;

	private LanguageDataSet _locale;

	public static LanguageContainer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(LanguageContainer)) as LanguageContainer;
				if (_instance != null)
				{
					_instance.Load();
				}
			}
			return _instance;
		}
	}

	public LanguageDataSet LocaleCommon
	{
		get
		{
			return _localCommon;
		}
	}

	public LanguageDataSet Locale
	{
		get
		{
			return _locale;
		}
	}

	public void Awake()
	{
		Load();
	}

	public void Load()
	{
		string curSystemLang = LanguageTextManager.CurSystemLang;
		if (_localeList != null)
		{
			LanguageDataSet[] localeList = _localeList;
			foreach (LanguageDataSet languageDataSet in localeList)
			{
				if (languageDataSet.LangId.ToLower() == curSystemLang.ToLower())
				{
					_locale = languageDataSet;
					break;
				}
			}
		}
		if ((bool)_locale)
		{
			LanguageTextManager.LoadDataBase(curSystemLang, _locale._langDatabase);
		}
		if (_localeList != null && AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			_localeList = null;
			Resources.UnloadUnusedAssets();
		}
	}
}
