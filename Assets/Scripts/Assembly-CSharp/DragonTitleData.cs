using System;
using UnityEngine;

[Serializable]
public class DragonTitleData
{
	public string _id;

	public string _name;

	public string _desc;

	public int _pointsNeed;

	public int _scAwardCount;

	public int ElementAwardLevel;

	public int _elementAwardCount;

	[Late]
	public GameObject _picPrefab;

	[HideInInspector]
	public string _picPrefabId;

	public GameObject PicPrefab
	{
		get
		{
			if (_picPrefab != null)
			{
				return _picPrefab;
			}
			_picPrefab = AssetId.Resolve(_picPrefab, _picPrefabId);
			return _picPrefab;
		}
	}
}
