using UnityEngine;

public class BladeSlide : MonoBehaviour
{
	public int Fragments = 30;

	public float Duration = 0.15f;

	public Transform PointA;

	public Transform PointB;

	public float subdivision = 0.5f;

	public float EndWidth = 1f;

	public bool ForceDisappear;

	protected Vector3[] _position;

	protected Vector2[] _texcoord;

	protected int[] _indices;

	protected float[] _vertAnim;

	protected CycleList _vertlist;

	protected Vector3[] _refPoints;

	protected int _nextResampling;

	protected Mesh _mesh;

	public Transform Parent;

	public Material BladeMaterial;

	protected bool _effectOn;

	public static bool isEffectOn = true;

	private MeshRenderer _renderer;

	public bool SetEffectEnable
	{
		get
		{
			return _effectOn;
		}
		set
		{
			_effectOn = isEffectOn && value;
		}
	}

	public bool Emit
	{
		set
		{
			SetEffectEnable = value;
		}
	}

	public void SetMaterial(Material newMat)
	{
		BladeMaterial = newMat;
		if (_renderer != null)
		{
			_renderer.material = BladeMaterial;
		}
	}

	private void Start()
	{
		GameObject gameObject = new GameObject(base.gameObject.name + "_trail");
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, Parent); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.position = Vector3.zero;
		EW2U4Xf.SetRot(gameObject.transform, Quaternion.identity);
		gameObject.transform.localScale = Vector3.one;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		_renderer = gameObject.AddComponent<MeshRenderer>();
		SetMaterial(BladeMaterial);
		_mesh = new Mesh();
		_mesh.name = base.gameObject.name + "_TrailMesh";
		meshFilter.mesh = _mesh;
		if (Fragments <= 0)
		{
			Debug.Log("Error blade effect parameter:" + base.gameObject.transform.parent.parent.gameObject.name);
			Fragments = 20;
		}
		_position = new Vector3[Fragments * 2];
		_texcoord = new Vector2[Fragments * 2];
		_vertAnim = new float[Fragments];
		_indices = new int[Fragments * 6];
		for (int i = 0; i < Fragments; i++)
		{
			_indices[i * 6] = i * 2;
			_indices[i * 6 + 1] = i * 2 + 1;
			_indices[i * 6 + 2] = i * 2 + 2;
			_indices[i * 6 + 3] = i * 2 + 2;
			_indices[i * 6 + 4] = i * 2 + 1;
			_indices[i * 6 + 5] = i * 2 + 3;
		}
		_indices[(Fragments - 1) * 6 + 2] = 0;
		_indices[(Fragments - 1) * 6 + 3] = 0;
		_indices[(Fragments - 1) * 6 + 5] = 1;
		_vertlist = new CycleList(0, Fragments);
		_refPoints = new Vector3[4];
		_nextResampling = 0;
	}

	private void LateUpdate()
	{
		int count = _vertlist.Count;
		float num = 1f - EndWidth;
		for (int i = 0; i < count; i++)
		{
			int index = _vertlist.GetIndex(i);
			float num2 = _vertAnim[index];
			num2 -= Time.deltaTime;
			float num3 = num2 / Duration;
			float num4 = num3 * num + EndWidth;
			// CD-033: the outer edge contracts toward the blade by num4 once per frame (a per-frame factor): per 1/30 s off the shipped pacing
			if (!Glu.EngineCompat.EW2FrameRate.Shipped) num4 = Mathf.Pow(Mathf.Max(num4, 0f), Glu.EngineCompat.EW2FrameRate.Frames);
			_position[index * 2 + 1] = _position[index * 2 + 1] * num4 + _position[index * 2] * (1f - num4);
			_texcoord[index * 2].x = num3;
			_texcoord[index * 2 + 1].x = num3;
			_vertAnim[index] = num2;
		}
		while (_vertlist.Count > 0 && _vertAnim[_vertlist.GetIndex(0)] <= 0f)
		{
			_vertlist.RemoveHead(1);
			_nextResampling--;
		}
		if (_effectOn)
		{
			AddNewFragment();
		}
		else if (ForceDisappear)
		{
			_vertlist.Count = 0;
		}
		if (_vertlist.Count > 1)
		{
			int[] array = new int[(_vertlist.Count - 1) * 6];
			int j = 0;
			int num5 = _vertlist.GetIndex(0);
			for (; j < _vertlist.Count - 1; j++)
			{
				int num6 = j * 6;
				int num7 = num5 * 6;
				array[num6] = _indices[num7];
				array[num6 + 1] = _indices[num7 + 1];
				array[num6 + 2] = _indices[num7 + 2];
				array[num6 + 3] = _indices[num7 + 3];
				array[num6 + 4] = _indices[num7 + 4];
				array[num6 + 5] = _indices[num7 + 5];
				num5 = (num5 + 1) % Fragments;
			}
			_mesh.Clear();
			_mesh.vertices = _position;
			_mesh.uv = _texcoord;
			_mesh.triangles = array;
			_renderer.enabled = true;
		}
		else
		{
			_renderer.enabled = false;
		}
	}

	private void AddNewFragment()
	{
		Vector3 position = PointA.transform.position;
		Vector3 position2 = PointB.transform.position;
		if (_vertlist.Count >= 2)
		{
			int num = _vertlist.GetIndex(_nextResampling);
			int num2 = _vertlist.GetIndex(_vertlist.Count - 1);
			if (num < 0 || num >= _position.Length)
			{
				Debug.Log("BladeSlide:array length is " + _position.Length + ",index1 is " + num + ",_nextResampling is " + _nextResampling + "Count is " + _vertlist.Count + "remaining is " + _vertlist.Remaining);
				num = 0;
			}
			if (num2 < 0 || num2 >= _position.Length)
			{
				Debug.Log("BladeSlide:array length is " + _position.Length + ",index2 is " + num2 + ",_nextResampling is " + _nextResampling + "Count is " + _vertlist.Count + "remaining is " + _vertlist.Remaining);
				num2 = 0;
			}
			Vector3 vector = _position[num * 2];
			Vector3 vector2 = _position[num * 2 + 1];
			Vector3 vector3 = _position[num2 * 2];
			Vector3 vector4 = _position[num2 * 2 + 1];
			float x = _texcoord[num * 2].x;
			float num3 = _vertAnim[num];
			_vertlist.RemoveTail(_vertlist.Count - _nextResampling);
			float num4 = Vector3.Distance(vector, vector3) + Vector3.Distance(vector3, position);
			int num5 = Mathf.Max(3, (int)(num4 / subdivision));
			if (num5 > Fragments - 1)
			{
				num5 = Fragments - 1;
			}
			int num6 = _vertlist.Count + num5 - Fragments + 1;
			if (num6 > 0)
			{
				_vertlist.RemoveHead(num6);
			}
			for (int i = 0; i <= num5; i++)
			{
				float num7 = (float)i / (float)num5;
				_vertlist.AddPoints(1);
				int index = _vertlist.GetIndex(_vertlist.Count - 1);
				_position[index * 2] = vector * ((1f - num7) * (1f - num7)) + vector3 * (2f * num7 * (1f - num7)) + position * (num7 * num7);
				_position[index * 2 + 1] = vector2 * ((1f - num7) * (1f - num7)) + vector4 * (2f * num7 * (1f - num7)) + position2 * (num7 * num7);
				_texcoord[index * 2].x = x + (1f - x) * num7;
				_texcoord[index * 2].y = 0f;
				_texcoord[index * 2 + 1].x = _texcoord[index * 2].x;
				_texcoord[index * 2 + 1].y = 1f;
				_vertAnim[index] = Duration * num7 + num3 * (1f - num7);
			}
			_nextResampling = _vertlist.Count - 1 - num5 / 2;
			_refPoints[0] = _refPoints[2];
			_refPoints[2] = position;
			_refPoints[1] = _refPoints[3];
			_refPoints[3] = position2;
		}
		else
		{
			_vertlist.AddPoints(1);
			int index2 = _vertlist.GetIndex(_vertlist.Count - 1);
			_position[index2 * 2] = position;
			_position[index2 * 2 + 1] = position2;
			_texcoord[index2 * 2].x = 1f;
			_texcoord[index2 * 2].y = 0f;
			_texcoord[index2 * 2 + 1].x = 1f;
			_texcoord[index2 * 2 + 1].y = 1f;
			_vertAnim[index2] = Duration;
			_refPoints[0] = _refPoints[2];
			_refPoints[2] = position;
			_refPoints[1] = _refPoints[3];
			_refPoints[3] = position2;
			_nextResampling = 0;
		}
	}

	private void OnDisable()
	{
		if (_renderer != null)
		{
			_renderer.enabled = false;
		}
	}

	private void OnEnable()
	{
		if (_renderer != null)
		{
			_renderer.enabled = true;
		}
	}

	private void OnDestroy()
	{
		if (_renderer != null)
		{
			Object.Destroy(_renderer.gameObject);
		}
		if (_mesh != null)
		{
			Object.Destroy(_mesh);
		}
	}
}
