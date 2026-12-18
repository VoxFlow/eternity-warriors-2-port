using System;
using UnityEngine;

[Serializable]
public class AniInfo
{
	public string Name;

	public float _maxSpeed = 1f;

	private float _currentSpeed;

	[HideInInspector]
	public bool _beInitiative;

	public float CurrentSpeed
	{
		get
		{
			return _currentSpeed;
		}
		set
		{
			_currentSpeed = Mathf.Clamp(value, 0f, _maxSpeed);
		}
	}

	public AniInfo(string name, float speed)
	{
		Name = name;
		_maxSpeed = speed;
	}
}
