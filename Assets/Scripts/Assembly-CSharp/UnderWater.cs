using UnityEngine;

[RequireComponent(typeof(Camera))]
public class UnderWater : MonoBehaviour
{
	public Material _postMaterial;

	public LayerMask _postLayer;

	public int _scale = 2;

	public Vector4 _waterColor = new Vector4(0f, 0.2f, 0.2f, 1f);

	private RenderTexture _captureTexture;

	private int _captureWidth;

	private int _captureHeight;

	private int _captureScale;

	private static readonly string TEXTURE_NAME = "_CaptureTex";

	private GameObject _postCamera;

	private Camera _currCamera;

	private MeshFilter _screenAlign_Quad_MeshFilter;

	private MeshRenderer _screenAlign_Quad_MeshRender;

	private bool _isEnabled = true;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
			if (_isEnabled)
			{
				OnEnabled();
			}
			else
			{
				OnDisabled();
			}
		}
	}

	protected void Start()
	{
		_captureTexture = null;
		if (!EW2U4Api.SupportsRenderTextures)
		{
			base.enabled = false;
			return;
		}
		_currCamera = GetComponent<Camera>();
		if ((bool)_postMaterial)
		{
			_postCamera = new GameObject(base.name + " __PostCaptureBg__", typeof(Camera));
			_postCamera.GetComponent<Camera>().CopyFrom((Camera)GetComponent(typeof(Camera)));
			Glu.EngineCompat.EW2U4Parent.Set(_postCamera.transform, base.transform); // PORT (CD-039): Unity 4.2.1 sibling order
			_postCamera.GetComponent<Camera>().clearFlags = CameraClearFlags.Color;
			_postCamera.GetComponent<Camera>().cullingMask = _postLayer.value;
			_postCamera.GetComponent<Camera>().depth += 1f;
			_screenAlign_Quad_MeshRender = this.GetComponentInChildrenU4<MeshRenderer>();
		}
		_scale = 1;
		IsEnabled = SceneSettings.g_lightInfo._isfullScreenEffectEnabled;
	}

	private RenderTexture MakeTargetTexture()
	{
		RenderTexture renderTexture = new RenderTexture(_captureWidth / _captureScale, _captureHeight / _captureScale, 16, RenderTextureFormat.RGB565);
		renderTexture.name = TEXTURE_NAME;
		renderTexture.filterMode = FilterMode.Bilinear;
		renderTexture.hideFlags = HideFlags.HideAndDontSave;
		return renderTexture;
	}

	private void ClearTargetTexture(RenderTexture texture)
	{
		RenderTexture.active = texture;
		GL.Viewport(new Rect(0f, 0f, _captureWidth / _captureScale, _captureHeight / _captureScale));
		GL.Clear(true, true, new Color(1f, 1f, 1f, 0f));
		RenderTexture.active = null;
	}

	private void Update()
	{
		if (IsEnabled && (bool)_postMaterial)
		{
			_postMaterial.SetTexture("_MainTex", _captureTexture);
			if ((bool)SceneSettings.g_lightInfo)
			{
				_postMaterial.SetColor("_Color", SceneSettings.g_lightInfo._fullScreenEffectColor);
			}
		}
	}

	private void OnEnabled()
	{
		_currCamera.targetTexture = _captureTexture;
		_screenAlign_Quad_MeshRender.gameObject.SetActive(true);
		_screenAlign_Quad_MeshRender.enabled = true;
		_postCamera.SetActive(true);
		if ((bool)_captureTexture)
		{
			Object.Destroy(_captureTexture);
		}
		_captureWidth = Screen.width;
		_captureHeight = Screen.height;
		_captureScale = _scale;
		_captureTexture = MakeTargetTexture();
		ClearTargetTexture(_captureTexture);
		_currCamera.targetTexture = _captureTexture;
	}

	private void OnDestroy()
	{
		if (_captureTexture != null)
		{
			Object.Destroy(_captureTexture);
			_captureTexture = null;
		}
	}

	private void OnDisabled()
	{
		if ((bool)_screenAlign_Quad_MeshRender)
		{
			_screenAlign_Quad_MeshRender.enabled = false;
			_screenAlign_Quad_MeshRender.gameObject.SetActive(false);
		}
		if ((bool)_postCamera)
		{
			_postCamera.SetActive(false);
		}
		if ((bool)_currCamera)
		{
			_currCamera.targetTexture = null;
		}
		if (_captureTexture != null)
		{
			Object.Destroy(_captureTexture);
			_captureTexture = null;
		}
	}
}
