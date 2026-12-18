using System;
using UnityEngine;

[Serializable]
public class DamageSetEnabled
{
	public bool _enablePhysical = true;

	public bool _enableIce;

	public bool _enableThunder;

	public bool _enableFire;

	public bool _enablePoison;

	[HideInInspector]
	public int _damageSet;

	public void UpdateDamageSet()
	{
		_damageSet = 0;
		if (_enablePhysical)
		{
			Utils.SetFlag(1, ref _damageSet);
		}
		if (_enableIce)
		{
			Utils.SetFlag(2, ref _damageSet);
		}
		if (_enableFire)
		{
			Utils.SetFlag(3, ref _damageSet);
		}
		if (_enablePoison)
		{
			Utils.SetFlag(5, ref _damageSet);
		}
		if (_enableThunder)
		{
			Utils.SetFlag(4, ref _damageSet);
		}
	}
}
