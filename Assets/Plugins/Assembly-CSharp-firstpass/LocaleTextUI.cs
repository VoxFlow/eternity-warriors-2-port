using System;
using UnityEngine;

public class LocaleTextUI : MonoBehaviour
{
	[Serializable]
	public class LocaleSet
	{
		public string _id;

		public bool _fixScale;

		public float _scale = 1f;

		public bool _fixPos;

		public Vector3 _locPos;

		public bool _fixColor;

		public Color _color = Color.white;

		public bool _fixlineSpacing;

		public float _lineSpacing = 1f;
	}

	public LocaleSet[] _locs;

	public SpriteText _st;

	private void Start()
	{
		LocaleSet curLangSet = GetCurLangSet();
		if (curLangSet != null && null != _st)
		{
			if (curLangSet._fixScale)
			{
				_st.gameObject.transform.localScale = new Vector3(curLangSet._scale, curLangSet._scale, 1f);
			}
			if (curLangSet._fixPos)
			{
				_st.gameObject.transform.position = _st.gameObject.transform.position + curLangSet._locPos;
			}
			if (curLangSet._fixColor)
			{
				_st.SetColor(curLangSet._color);
			}
			if (curLangSet._fixlineSpacing)
			{
				_st.SetLineSpacing(curLangSet._lineSpacing);
			}
		}
	}

	private void Update()
	{
	}

	public LocaleSet GetCurLangSet()
	{
		string curSystemLang = LanguageTextManager.CurSystemLang;
		LocaleSet[] locs = _locs;
		foreach (LocaleSet localeSet in locs)
		{
			if (curSystemLang.ToUpper().Equals(localeSet._id.ToUpper()))
			{
				return localeSet;
			}
		}
		return null;
	}
}
