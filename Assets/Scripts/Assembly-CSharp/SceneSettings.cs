using UnityEngine;

[AddComponentMenu("Scene/SceneSettings")]
public class SceneSettings : MonoBehaviour
{
	public Material _skyBox;

	public bool _lightEnable;

	public Color _startColor;

	public Color _endColor;

	public float radius;

	public bool _isPointLightSource;

	public Transform _lightSource;

	public Transform _projectCamNode;

	public Camera _projectCamera;

	public bool _isfullScreenEffectEnabled;

	public Color _fullScreenEffectColor;

	public bool _isXRayEnabled = true;

	public string _bgMusicName;

	public static SceneSettings g_lightInfo;

	private void Awake()
	{
		RenderSettings.skybox = _skyBox;
		if (GameManager.Instance != null && GameManager.Instance.GetDeviceLevel() <= 2)
		{
			RenderSettings.fog = false;
		}
		g_lightInfo = this;
		if (SoundManager.Instance != null && _bgMusicName != null && _bgMusicName != string.Empty)
		{
			SoundManager.Instance.PlayBGM(_bgMusicName, 0.7f);
		}
	}

	private void OnDestroy()
	{
		if (this == g_lightInfo)
		{
			g_lightInfo = null;
		}
	}

	public void BindLightingData()
	{
		BindPrerenderCamera();
		BindSpotLightPosition();
		BindCameraTarget();
	}

	private void BindSpotLightPosition()
	{
		CombatController instance = CombatController.Instance;
		if (!(instance != null))
		{
			return;
		}
		GameObject player = instance.Player;
		if (!(player != null))
		{
			return;
		}
		Transform transform = player.transform.Find("Terrain Light");
		if (transform != null)
		{
			int deviceLevel = GameManager.Instance.GetDeviceLevel();
			string text = ((deviceLevel > 1) ? "sytlebox" : "alignedquad");
			OctMap[] array = Object.FindObjectsByType(typeof(OctMap), UnityEngine.FindObjectsInactive.Exclude, UnityEngine.FindObjectsSortMode.InstanceID) as OctMap[];
			OctMap[] array2 = array;
			foreach (OctMap octMap in array2)
			{
				octMap.enabled = text == octMap.name;
				octMap.Target = transform;
			}
		}
	}

	private void BindCameraTarget()
	{
		CombatController instance = CombatController.Instance;
		if (!(instance != null))
		{
			return;
		}
		GameObject player = instance.Player;
		if (player != null)
		{
			Transform transform = Utils.GetNode("CameraTarget", player).transform;
			CameraController cameraController = CameraController.Inst();
			if (transform != null && cameraController != null && transform != player)
			{
				cameraController.SetTarget(transform);
			}
		}
	}

	private void BindPrerenderCamera()
	{
		int shadowLevel = GameManager.Instance.GetShadowLevel();
		_projectCamera.enabled = shadowLevel > 0;
		if (shadowLevel > 1 && !GameManager.Instance.IsDragonLevel())
		{
			float orthographicSize = _projectCamera.orthographicSize;
			_projectCamera.orthographicSize = orthographicSize * 1.2f;
		}
		if (shadowLevel <= 0)
		{
		}
	}
}
