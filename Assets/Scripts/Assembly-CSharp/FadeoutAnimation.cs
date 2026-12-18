using UnityEngine;

internal class FadeoutAnimation : ParameterAnimation
{
	public float _duration;

	public float _startWeight;

	public Material[] _mats;

	public override bool Update()
	{
		Material[] mats = _mats;
		foreach (Material material in mats)
		{
			material.SetFloat("_Timeline", Mathf.Lerp(_startWeight, -1f, _timer / _duration));
		}
		return _timer >= _duration;
	}
}
