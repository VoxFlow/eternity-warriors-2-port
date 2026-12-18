using UnityEngine;

public class MenuCameraLayer : MonoBehaviour
{
	private void Awake()
	{
		Camera component = GetComponent<Camera>();
		if (component != null)
		{
			if (GameManager.Instance.GetDeviceLevel() > 2)
			{
				component.cullingMask &= ~(1 << LayerMask.NameToLayer("LOD_low"));
				component.cullingMask |= 1 << LayerMask.NameToLayer("LOD_high");
			}
			else
			{
				component.cullingMask &= ~(1 << LayerMask.NameToLayer("LOD_high"));
				component.cullingMask |= 1 << LayerMask.NameToLayer("LOD_low");
			}
		}
	}

	private void Update()
	{
	}
}
