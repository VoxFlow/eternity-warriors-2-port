using System;
using UnityEngine;

[Serializable]
public class ParticleList
{
	public string _name;

	public GameObject _particle;

	[Anchor]
	public Transform _pos;

	public bool _followPlayer;

	public bool _followPlayerAll;

	private int _pid = -1;

	public int Pid
	{
		get
		{
			return _pid;
		}
		set
		{
			_pid = value;
		}
	}
}
