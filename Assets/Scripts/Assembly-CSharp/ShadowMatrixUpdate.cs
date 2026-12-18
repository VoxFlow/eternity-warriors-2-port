using UnityEngine;

public class ShadowMatrixUpdate : MonoBehaviour
{
	public Camera projCam;

	public Transform dlight;

	public Renderer targetRender;

	protected Matrix4x4 shadowMatrix = Matrix4x4.identity;

	protected Vector3 lightDir;

	protected float dot;

	protected static Vector3 planeNormal = Vector3.up;

	private void Awake()
	{
		lightDir = Vector3.forward;
		lightDir = dlight.localToWorldMatrix.MultiplyVector(lightDir);
		lightDir *= -1f;
		Transform transform = base.gameObject.transform;
		float y = transform.position.y;
		dot = lightDir.x * planeNormal.x + lightDir.y * planeNormal.y + lightDir.z * planeNormal.z;
		UpdateLightInMatrix(lightDir, y, dot);
		UpdateLightInMatrix(lightDir, y, dot);
	}

	private void UpdateLightInMatrix(Vector3 lightDir, float D, float dot)
	{
		shadowMatrix.m00 = dot - planeNormal.x * lightDir.x;
		shadowMatrix.m01 = (-planeNormal.y) * lightDir.x;
		shadowMatrix.m02 = (-planeNormal.z) * lightDir.x;
		shadowMatrix.m10 = (-planeNormal.x) * lightDir.y;
		shadowMatrix.m11 = dot - planeNormal.y * lightDir.y;
		shadowMatrix.m12 = (-planeNormal.z) * lightDir.y;
		shadowMatrix.m20 = (-planeNormal.x) * lightDir.z;
		shadowMatrix.m21 = (-planeNormal.y) * lightDir.z;
		shadowMatrix.m22 = dot - planeNormal.z * lightDir.z;
		shadowMatrix.m33 = dot;
	}

	private void UpdatePlaneInMatrix(Vector3 lightDir, float D, float dot)
	{
		shadowMatrix.m03 = D * lightDir.x;
		shadowMatrix.m13 = D * lightDir.y;
		shadowMatrix.m23 = D * lightDir.z;
	}

	private void Update()
	{
		Transform transform = base.gameObject.transform;
		float y = transform.position.y;
		UpdatePlaneInMatrix(lightDir, y, dot);
		Matrix4x4 matrix4x = projCam.projectionMatrix * projCam.worldToCameraMatrix * shadowMatrix;
		Material sharedMaterial = targetRender.sharedMaterial;
		sharedMaterial.SetVector("_ProjectMatrix_l0", matrix4x.GetRow(0));
		sharedMaterial.SetVector("_ProjectMatrix_l1", matrix4x.GetRow(1));
		sharedMaterial.SetVector("_ProjectMatrix_l2", matrix4x.GetRow(2));
		sharedMaterial.SetVector("_ProjectMatrix_l3", matrix4x.GetRow(3));
	}
}
