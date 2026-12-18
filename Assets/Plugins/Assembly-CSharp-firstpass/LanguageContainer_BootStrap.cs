using UnityEngine;

public class LanguageContainer_BootStrap : MonoBehaviour
{
	private static LanguageContainer_BootStrap _instance;

	private static bool _isInBootStrap = true;

	public LanguageDataSet_BootStrap[] _localeList;

	private LanguageDataSet_BootStrap _locale;

	public static LanguageContainer_BootStrap Instance
	{
		get
		{
			if (!_isInBootStrap)
			{
				return null;
			}
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(LanguageContainer_BootStrap)) as LanguageContainer_BootStrap;
				if (_instance != null)
				{
					_instance.Load();
				}
			}
			return _instance;
		}
	}

	public LanguageDataSet_BootStrap Locale
	{
		get
		{
			return _locale;
		}
	}

	public void OnDestroy()
	{
		_isInBootStrap = false;
	}

	public void Awake()
	{
		Load();
	}

	public void Load()
	{
		string curSystemLang = LanguageTextManager.CurSystemLang;
		LanguageDataSet_BootStrap[] localeList = _localeList;
		foreach (LanguageDataSet_BootStrap languageDataSet_BootStrap in localeList)
		{
			if (languageDataSet_BootStrap.LangId.ToLower() == curSystemLang.ToLower())
			{
				_locale = languageDataSet_BootStrap;
				break;
			}
		}
		if ((bool)_locale)
		{
			LanguageTextManager.LoadDataBase(curSystemLang, _locale._langDatabase);
		}
	}
}
