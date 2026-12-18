using UnityEngine;

public class terrainLighting : MonoBehaviour
{
	public static terrainLighting currentTerrainConfig;

	public void BindLightingData()
	{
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
			Transform transform = player.transform.Find("Player_warrior/CameraTarget");
			CameraController cameraController = CameraController.Inst();
			if (transform != null && cameraController != null)
			{
				cameraController.SetTarget(transform);
			}
		}
	}

	private void Awake()
	{
		currentTerrainConfig = this;
	}

	private void OnDestroy()
	{
		if (currentTerrainConfig == this)
		{
			currentTerrainConfig = null;
		}
	}
}
