using UnityEngine;

public class XRayTrigger : MonoBehaviour
{
	public Texture2D _gradientTex;

	public void Start()
	{
		if (_gradientTex != null)
		{
			Shader.SetGlobalTexture("_GradientTex", _gradientTex);
		}
	}

	public void OnTriggerEnter(Collider other)
	{
	}

	public void OnTriggerExit(Collider other)
	{
	}
}
