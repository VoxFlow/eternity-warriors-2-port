using System;
using UnityEngine;

[Serializable]
public class BulletParticleEffect
{
	public Transform _transform;

	public GameObject _particleToPlay;

	public EW_BULLET_PARTICLE_TYPE _particleType;

	public int _particleID;
}
