using UnityEngine;

internal class AttackEffectAnimation : ParameterAnimation
{
	public float _duration;

	public Material[] _mats;

	public Color _color;

	public override bool Update()
	{
		bool result = false;
		if (_timer >= _duration)
		{
			_color = Color.black;
			result = true;
		}
		Material[] mats = _mats;
		foreach (Material material in mats)
		{
			material.SetColor("_AttackColor", _color);
		}
		return result;
	}
}
