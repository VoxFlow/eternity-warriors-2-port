using UnityEngine;

public class PawSlide : MonoBehaviour
{
	public Transform PointA;

	public Transform Parent;

	public Material PawMaterial;

	public float _lifeTime;

	public static bool isEffectOn = true;

	private TrailRenderer _renderer;

	public void SetMaterial(Material newMat)
	{
		PawMaterial = newMat;
		if (_renderer != null)
		{
			_renderer.material = PawMaterial;
		}
	}

	private void Start()
	{
		if (PointA != null)
		{
			_renderer = PointA.gameObject.AddComponent<TrailRenderer>();
			// CD-017 (L-SYS-11): Unity 4's AddComponent defaults (tail key alpha 0) and the Unity 4 trail mesh (by point index)
			EW2U4Trail.ApplyUnity4Defaults(_renderer);
			_renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			_renderer.receiveShadows = false;
			PointA.gameObject.AddComponent<EW2U4Trail>();
			Disable();
		}
	}

	public void Disable()
	{
		if (_renderer != null)
		{
			_renderer.enabled = false;
		}
	}

	public void Enable()
	{
		if (_renderer != null)
		{
			_renderer.enabled = true;
			_renderer.time = _lifeTime;
		}
	}
}
