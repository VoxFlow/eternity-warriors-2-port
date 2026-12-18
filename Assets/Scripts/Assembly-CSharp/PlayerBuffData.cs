using System;
using UnityEngine;

[Serializable]
public class PlayerBuffData
{
	public EW_BUFFER_TYPE _type;

	public float _duration;

	public string _des;

	public string _gainTextIds;

	public int _weight = 1;

	public string _sound;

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
