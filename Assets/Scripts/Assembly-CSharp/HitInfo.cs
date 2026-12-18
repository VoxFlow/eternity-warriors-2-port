using System;
using UnityEngine;

[Serializable]
public class HitInfo
{
	public float SpeedMax;

	public float FlySpeedUp;

	public float FlySpeedBack;

	public float UpSpeedScale = 3f;

	public float RecoilSpeedBack;

	[HideInInspector]
	public float Damage;

	[HideInInspector]
	public float ThresHold;

	[HideInInspector]
	public float ThresHoldMax;

	[HideInInspector]
	public float SelfHitpoint;

	[HideInInspector]
	public Transform AttackTransform;

	[HideInInspector]
	public EW_HIT_TYPE BeHitType;
}
