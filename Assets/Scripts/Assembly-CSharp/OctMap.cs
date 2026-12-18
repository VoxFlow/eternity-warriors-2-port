using UnityEngine;

public class OctMap : MonoBehaviour
{
	public TileMesh[] _tiles;

	public float TileSize;

	public Bounds AABB;

	protected Transform _target;

	[Late]
	public Material _lowMaterial;

	[HideInInspector]
	public string _lowMaterialId;

	[Late]
	public Material _highMaterial;

	[HideInInspector]
	public string _highMaterialId;

	public Vector2 Offset;

	public float _lightBrightness;

	public Color _lightColor;

	public Camera _projectCamera;

	protected int _width;

	protected int _height;

	protected int _lastx;

	protected int _lastz;

	protected Vector4 _projectOffset;

	public Material LowMaterial
	{
		get
		{
			if (_lowMaterial != null)
			{
				return _lowMaterial;
			}
			_lowMaterial = AssetId.Resolve(_lowMaterial, _lowMaterialId);
			return _lowMaterial;
		}
	}

	public Material HighMaterial
	{
		get
		{
			if (_highMaterial != null)
			{
				return _highMaterial;
			}
			_highMaterial = AssetId.Resolve(_highMaterial, _highMaterialId);
			return _highMaterial;
		}
	}

	public Transform Target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
			if (_target != null)
			{
				float y = _target.localPosition.y;
				float num = Mathf.Sqrt(TileSize * TileSize + y * y);
				HighMaterial.SetFloat("_InvLightRange", 1f / num);
				Vector4 vector = Vector4.one * _lightBrightness;
				vector.x *= _lightColor.r;
				vector.y *= _lightColor.g;
				vector.z *= _lightColor.b;
				HighMaterial.SetVector("_LightColor", vector);
			}
		}
	}

	private void Start()
	{
		_width = (int)(AABB.size.x / TileSize) + 1;
		_height = (int)(AABB.size.z / TileSize) + 1;
		for (int i = 0; i < _tiles.Length; i++)
		{
			for (int j = 0; j < _tiles[i].meshes.Length; j++)
			{
				_tiles[i].meshes[j].material = LowMaterial;
			}
		}
		_lastx = 1;
		_lastz = 1;
	}

	private void OnDestroy()
	{
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			if (_lowMaterial == null) return; // PORT (CD-084): a material destroyed by quit teardown: stop here, where Unity 6's NullReferenceException stopped it, without the log
			_lowMaterial.mainTexture = null;
			if (_highMaterial == null) return; // PORT (CD-084): a material destroyed by quit teardown: stop here, where Unity 6's NullReferenceException stopped it, without the log
			_highMaterial.mainTexture = null;
			_lowMaterial = null;
			_highMaterial = null;
		}
		Resources.UnloadUnusedAssets();
	}

	private void LateUpdate()
	{
		if (!(Target == null))
		{
			Vector3 position = Target.position;
			int num = Mathf.Min(_width - 1, Mathf.Max(0, (int)((position.x - AABB.min.x) / TileSize + Offset.x)));
			int num2 = Mathf.Min(_height - 1, Mathf.Max(0, (int)((position.z - AABB.min.z) / TileSize + Offset.y)));
			if (num != _lastx || num2 != _lastz)
			{
				int num3 = _lastz * _width + _lastx;
				UpdateTile(_tiles[num3], LowMaterial);
				num3 = num2 * _width + num;
				UpdateTile(_tiles[num3], HighMaterial);
				_lastx = num;
				_lastz = num2;
			}
			HighMaterial.SetVector("_LightPos", Target.position);
		}
	}

	private void UpdateTile(TileMesh tile, Material mat)
	{
		if (tile.meshes != null)
		{
			for (int i = 0; i < tile.meshes.Length; i++)
			{
				tile.meshes[i].material = mat;
			}
		}
	}
}
