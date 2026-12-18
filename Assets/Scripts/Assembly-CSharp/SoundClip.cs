using System;
using UnityEngine;

[Serializable]
public class SoundClip
{
	public string _name;

	[Late]
	public AudioClip _clip;

	[HideInInspector]
	public string _clipId;

	public int _rate = 100;

	public int _priority = 128;

	public int _repeate;

	public AudioClip Clip
	{
		get
		{
			if (_clip != null)
			{
				return _clip;
			}
			_clip = AssetId.Resolve(_clip, _clipId);
			return _clip;
		}
	}
}
