using System;
using UnityEngine;

[Serializable]
public class StoreCategoryData
{
	public string _categoryId;

	public string _categoryName;

	public GameObject _iconPrefab;

	public GameObject _tagPrefab;

	public string CategoryId
	{
		get
		{
			return _categoryId;
		}
		set
		{
			_categoryId = value;
		}
	}

	public string CategoryName
	{
		get
		{
			return _categoryName;
		}
		set
		{
			_categoryName = value;
		}
	}

	public GameObject IconPrefab
	{
		get
		{
			return _iconPrefab;
		}
		set
		{
			_iconPrefab = value;
		}
	}

	public GameObject TagPrefab
	{
		get
		{
			return _tagPrefab;
		}
		set
		{
			_tagPrefab = value;
		}
	}
}
