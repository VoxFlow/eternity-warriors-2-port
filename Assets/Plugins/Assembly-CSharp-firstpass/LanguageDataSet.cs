using System;
using UnityEngine;

public class LanguageDataSet : ScriptableObject
{
	[Serializable]
	public class TextureSet
	{
		public string _id;

		[Late]
		public Texture2D _tex;

		[HideInInspector]
		public string _texId;

		public Texture2D Tex
		{
			get
			{
				return AssetId.Resolve(_tex, _texId);
			}
		}
	}

	[Serializable]
	public class TextureSetList
	{
		public TextureSet[] _texs;

		public TextureSet GetTextureSetById(string strVal)
		{
			TextureSet[] texs = _texs;
			foreach (TextureSet textureSet in texs)
			{
				if (textureSet._id.ToLower() == strVal.ToLower())
				{
					return textureSet;
				}
			}
			return null;
		}
	}

	[Serializable]
	public class FontSet
	{
		public string _id;

		[Late]
		public TextAsset _fnt;

		[HideInInspector]
		public string _fntId;

		[Late]
		public Material _mt;

		[HideInInspector]
		public string _mtId;

		[Late]
		public Texture2D _tex;

		[HideInInspector]
		public string _texId;

		public TextAsset Fnt
		{
			get
			{
				return AssetId.Resolve(_fnt, _fntId);
			}
		}

		public Material Mat
		{
			get
			{
				return AssetId.Resolve(_mt, _mtId);
			}
		}

		public Texture2D Tex
		{
			get
			{
				return AssetId.Resolve(_tex, _texId);
			}
		}
	}

	[Serializable]
	public class FontSetList
	{
		public FontSet[] _fonts;

		public FontSet GetFontSetById(string strVal)
		{
			FontSet[] fonts = _fonts;
			foreach (FontSet fontSet in fonts)
			{
				if (strVal.ToLower() == fontSet._id.ToLower())
				{
					return fontSet;
				}
			}
			return null;
		}
	}

	public string _langId;

	public TextureSetList _texList;

	public FontSetList _fontList;

	public LanguageDataBase _langDatabase;

	public string LangId
	{
		get
		{
			return _langId;
		}
	}

	public TextureSetList TexList
	{
		get
		{
			return _texList;
		}
	}

	public FontSetList FontList
	{
		get
		{
			return _fontList;
		}
	}
}
