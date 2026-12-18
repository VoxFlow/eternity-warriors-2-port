using UnityEngine;

internal class PointLightAnimation : ParameterAnimation
{
	public Transform _light;

	public Transform _self;

	public Material[] _mats;

	public Color _startCol;

	public Color _endCol;

	public float _range;

	public override bool Update()
	{
		float num = Vector3.Distance(_light.position, _self.position);
		float t = Mathf.Clamp(num / _range, 0f, 1f);
		Color color = Color.Lerp(_startCol, _endCol, t);
		Material[] mats = _mats;
		foreach (Material material in mats)
		{
			material.SetColor("_MainColor", color);
		}
		return false;
	}
}
