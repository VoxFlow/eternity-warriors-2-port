using UnityEngine;

internal class DirectionalShadowProjectAnimation : ParameterAnimation
{
	public ShadowRenderer _shadowRenderer;

	public Vector3 _lightDir;

	public Camera _projectCamera;

	private Matrix4x4 _shadowMatrix;

	public static void GenerateShadowMatrix(DirectionalShadowProjectAnimation anim)
	{
		anim._shadowMatrix = Matrix4x4.identity;
		Vector3 up = Vector3.up;
		float num = Vector3.Dot(up, anim._lightDir);
		anim._shadowMatrix.m00 = num - up.x * anim._lightDir.x;
		anim._shadowMatrix.m01 = (-up.y) * anim._lightDir.x;
		anim._shadowMatrix.m02 = (-up.z) * anim._lightDir.x;
		anim._shadowMatrix.m10 = (-up.x) * anim._lightDir.y;
		anim._shadowMatrix.m11 = num - up.y * anim._lightDir.y;
		anim._shadowMatrix.m12 = (-up.z) * anim._lightDir.y;
		anim._shadowMatrix.m20 = (-up.x) * anim._lightDir.z;
		anim._shadowMatrix.m21 = (-up.y) * anim._lightDir.z;
		anim._shadowMatrix.m22 = num - up.z * anim._lightDir.z;
		anim._shadowMatrix.m33 = num;
	}

	public override bool Update()
	{
		float num = -_shadowRenderer.plane.position.y;
		_shadowMatrix.m03 = (-num) * _lightDir.x;
		_shadowMatrix.m13 = (-num) * _lightDir.y;
		_shadowMatrix.m23 = (-num) * _lightDir.z;
		Material[] mats = _shadowRenderer.mats;
		foreach (Material material in mats)
		{
			material.SetVector("_ProjectMatrix_l0", _shadowMatrix.GetRow(0));
			material.SetVector("_ProjectMatrix_l1", _shadowMatrix.GetRow(1));
			material.SetVector("_ProjectMatrix_l2", _shadowMatrix.GetRow(2));
			material.SetVector("_ProjectMatrix_l3", _shadowMatrix.GetRow(3));
		}
		return false;
	}
}
