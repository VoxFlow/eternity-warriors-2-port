using System;
using UnityEngine;

[Serializable]
public class Enemy
{
	public string _id;

	public string _prefabName;

	[Late]
	public GameObject _prefab;

	public bool _isNeedCache;

	[HideInInspector]
	public string _prefabId;

	public string Id
	{
		get
		{
			return _id;
		}
	}

	public string PrefabName
	{
		get
		{
			return _prefabName;
		}
	}

	public GameObject Prefab
	{
		get
		{
			if (_prefab != null)
			{
				return _prefab;
			}
			_prefab = AssetId.Resolve(_prefab, _prefabId);
			return _prefab;
		}
	}

	public bool IsNeedCache
	{
		get
		{
			return _isNeedCache;
		}
		set
		{
			_isNeedCache = value;
		}
	}
}
