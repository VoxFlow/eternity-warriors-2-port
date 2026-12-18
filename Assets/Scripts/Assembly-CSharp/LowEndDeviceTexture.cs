using UnityEngine;

public class LowEndDeviceTexture : MonoBehaviour
{
	[Late]
	public Texture _lowEndTexture;

	[HideInInspector]
	public string _lowEndTextureId;

	[Late]
	public Texture _highEndTexture;

	[HideInInspector]
	public string _highEndTextureId;

	public Material _processMaterial;

	public Texture LowEndTexture
	{
		get
		{
			if (_lowEndTexture != null)
			{
				return _lowEndTexture;
			}
			_lowEndTexture = AssetId.Resolve(_lowEndTexture, _lowEndTextureId);
			return _lowEndTexture;
		}
	}

	public Texture HighEndTexture
	{
		get
		{
			if (_highEndTexture != null)
			{
				return _highEndTexture;
			}
			_highEndTexture = AssetId.Resolve(_highEndTexture, _highEndTextureId);
			return _highEndTexture;
		}
	}

	private void Start()
	{
		if (GameManager.Instance.GetDeviceLevel() < 2)
		{
			_processMaterial.mainTexture = LowEndTexture;
		}
		else
		{
			_processMaterial.mainTexture = HighEndTexture;
		}
		_lowEndTexture = null;
		_highEndTexture = null;
	}

	private void OnDestroy()
	{
		if (_processMaterial == null) return; // PORT (CD-084): a material destroyed by quit teardown: stop here, where Unity 6's NullReferenceException stopped it, without the log
		_processMaterial.mainTexture = null;
		Resources.UnloadUnusedAssets();
	}
}
