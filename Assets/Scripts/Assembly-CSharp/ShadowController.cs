using UnityEngine;

[AddComponentMenu("Shadows/Shadow Controller")]
public class ShadowController : MonoBehaviour
{
	public Vector2 shadowMapSize = new Vector2(512f, 512f);

	public float aspectCorrection = 0.75f;

	public Shader shader;

	public string shaderTag = "ShadowCaster";

	public Vector4 shadowColor = new Vector4(0f, 0f, 0f, 0.5f);

	private Camera _viewCamera;

	private Transform _shadowCameraTransform;

	private Camera _shadowCamera;

	private Matrix4x4 _shadowMapScaledProjectionMatrix;

	private RenderTexture _targetTexture;

	private void Start()
	{
		if (GameManager.Instance.LodLevel > GameManager.Instance.LateGameConst.LowerDeviceLodLevel)
		{
			shadowMapSize *= 2f;
		}
		_shadowCameraTransform = base.transform;
		_shadowCamera = base.GetComponent<Camera>();
		_shadowCamera.enabled = true;
		_targetTexture = MakeTargetTexture();
		ClearShadowMap(_targetTexture);
		_shadowCamera.targetTexture = _targetTexture;
		_shadowCamera.SetReplacementShader(shader, shaderTag);
		_shadowCamera.depth = -1f;
		Shader.SetGlobalTexture("_ShadowMap", _targetTexture);
		Shader.SetGlobalColor("_ShadowMapColor", shadowColor);
		Vector2 normalizedTexelSize = new Vector2(1f / shadowMapSize.x, 1f / shadowMapSize.y);
		Vector2 normalizedShadowMapSize = new Vector2(1f - 2f * normalizedTexelSize.x, 1f - 2f * normalizedTexelSize.y);
		_shadowCamera.rect = new Rect(normalizedTexelSize.x, normalizedTexelSize.y, normalizedShadowMapSize.x, normalizedShadowMapSize.y);
		_shadowCamera.aspect = aspectCorrection * shadowMapSize.x / shadowMapSize.y;
		CalculateScaleMatrix(normalizedShadowMapSize, normalizedTexelSize);
		Shader.SetGlobalMatrix("_ShadowMapMatrix", _shadowMapScaledProjectionMatrix * _shadowCamera.worldToCameraMatrix);
		if ((bool)SceneSettings.g_lightInfo && (bool)SceneSettings.g_lightInfo._lightSource)
		{
			float x = EW2U4Xf.EulerAngles(EW2U4Xf.LocalRot(SceneSettings.g_lightInfo._lightSource)).x;
			float y = EW2U4Xf.EulerAngles(EW2U4Xf.LocalRot(SceneSettings.g_lightInfo._lightSource)).y;
			EW2U4Xf.SetLocalRot(_shadowCameraTransform, EW2U4Xf.Euler(new Vector3(x, y, 0f)));
			Shader.SetGlobalVector("_DirectlightPos", SceneSettings.g_lightInfo._lightSource.position);
		}
		else
		{
			Shader.SetGlobalVector("_DirectlightPos", _shadowCameraTransform.position);
		}
	}

	private void Update()
	{
		Vector2 normalizedTexelSize = new Vector2(1f / shadowMapSize.x, 1f / shadowMapSize.y);
		Vector2 normalizedShadowMapSize = new Vector2(1f - 1f * normalizedTexelSize.x, 1f - 1f * normalizedTexelSize.y);
		_shadowCamera.rect = new Rect(normalizedTexelSize.x, normalizedTexelSize.y, normalizedShadowMapSize.x, normalizedShadowMapSize.y);
		_shadowCamera.aspect = aspectCorrection * shadowMapSize.x / shadowMapSize.y;
		CalculateScaleMatrix(normalizedShadowMapSize, normalizedTexelSize);
		if (_viewCamera == null)
		{
			GameObject gameObject = GameObject.Find("GameCamera");
			if (gameObject == null)
			{
				return;
			}
			_viewCamera = GameObject.Find("GameCamera").GetComponentInChildrenU4<Camera>();
		}
		if ((bool)SceneSettings.g_lightInfo)
		{
			if ((bool)SceneSettings.g_lightInfo._lightSource)
			{
				float x = EW2U4Xf.EulerAngles(EW2U4Xf.LocalRot(SceneSettings.g_lightInfo._lightSource)).x;
				float y = EW2U4Xf.EulerAngles(EW2U4Xf.LocalRot(SceneSettings.g_lightInfo._lightSource)).y;
				EW2U4Xf.SetLocalRot(_shadowCameraTransform, EW2U4Xf.Euler(new Vector3(x, y, 0f)));
				Shader.SetGlobalVector("_DirectlightPos", SceneSettings.g_lightInfo._lightSource.position);
			}
			else
			{
				Shader.SetGlobalVector("_DirectlightPos", _shadowCameraTransform.position);
			}
		}
		Shader.SetGlobalMatrix("_ShadowMapMatrix", _shadowMapScaledProjectionMatrix * _shadowCamera.worldToCameraMatrix);
	}

	private RenderTexture MakeTargetTexture()
	{
		RenderTexture renderTexture = new RenderTexture((int)shadowMapSize.x, (int)shadowMapSize.y, 16, RenderTextureFormat.ARGB32);
		renderTexture.filterMode = FilterMode.Bilinear;
		renderTexture.hideFlags = HideFlags.HideAndDontSave;
		return renderTexture;
	}

	private void CalculateScaleMatrix(Vector2 normalizedShadowMapSize, Vector2 normalizedTexelSize)
	{
		Vector2 vector = normalizedShadowMapSize * 0.5f;
		Matrix4x4 matrix4x = default(Matrix4x4);
		matrix4x[0, 0] = vector.x;
		matrix4x[1, 1] = vector.y;
		matrix4x[2, 2] = 0.5f;
		matrix4x[3, 3] = 0.5f;
		matrix4x.SetColumn(3, new Vector4(vector.x + normalizedTexelSize.x, vector.y + normalizedTexelSize.y, 0.5f, 1f));
		_shadowMapScaledProjectionMatrix = matrix4x * _shadowCamera.projectionMatrix;
	}

	private void ClearShadowMap(RenderTexture texture)
	{
		RenderTexture.active = texture;
		GL.Viewport(new Rect(0f, 0f, shadowMapSize.x, shadowMapSize.y));
		GL.Clear(true, true, new Color(1f, 1f, 1f, 0f));
		RenderTexture.active = null;
	}

	private void OnDestroy()
	{
		if ((bool)_targetTexture)
		{
			ClearShadowMap(_targetTexture);
			Object.Destroy(_targetTexture, 0f);
			_targetTexture = null;
		}
	}

	private void OnDrawGizmos()
	{
		if (_targetTexture == null)
		{
			_targetTexture = MakeTargetTexture();
			ClearShadowMap(_targetTexture);
			Shader.SetGlobalTexture("_ShadowMap", _targetTexture);
		}
		if (_viewCamera != null)
		{
			Gizmos.color = Color.red;
			Ray ray = GameObject.Find("GameCamera").GetComponentInChildrenU4<Camera>().ViewportPointToRay(new Vector3(0.5f, 0f));
			Gizmos.DrawRay(ray.origin, ray.direction * 100f);
			Gizmos.color = Color.green;
			Ray ray2 = GameObject.Find("projectCamera").GetComponentInChildrenU4<Camera>().ViewportPointToRay(new Vector3(0.5f, 0f));
			Gizmos.DrawRay(ray2.origin, ray2.direction * 100f);
		}
	}
}
