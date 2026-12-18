using UnityEngine;

public class FPSMemChecker : MonoBehaviour
{
	public enum AlignHorz
	{
		LEFT = 0,
		CENTER = 1,
		RIGHT = 2
	}

	public enum AlignVert
	{
		UP = 0,
		CENTER = 1,
		DOWN = 2
	}

	private const float TEXT_SCALE_COEFF = 2f;

	private const float RECT_WIDTH = 64f;

	private const float RECT_HEIGHT = 72f;

	public float UpdateInterval = 0.5f;

	private float _lastFPSTime;

	private int _frameCount;

	private int _fps;

	private int _curMemory;

	private Vector3 _scaleVector;

	private Texture2D _texture;

	private Rect _rect;

	public AlignHorz _alighHorz;

	public AlignVert _alignVert = AlignVert.DOWN;

	private float _xPos;

	private float _yPos;

	private void Awake()
	{
		_xPos = 0f;
		switch (_alighHorz)
		{
		case AlignHorz.CENTER:
			_xPos = 0.5f * ((float)Screen.width - 64f);
			break;
		case AlignHorz.RIGHT:
			_xPos = (float)Screen.width - 64f;
			break;
		}
		_yPos = 0f;
		switch (_alignVert)
		{
		case AlignVert.CENTER:
			_yPos = 0.5f * ((float)Screen.height - 72f);
			break;
		case AlignVert.DOWN:
			_yPos = (float)Screen.height - 72f - 72f;
			break;
		}
		_scaleVector = new Vector3(2f, 2f, 1f);
		_rect = new Rect(_xPos, _yPos, 64f, 72f);
		_texture = new Texture2D(1, 1);
		_texture.SetPixel(0, 0, Color.black);
		_texture.Apply();
	}

	private void Start()
	{
		_lastFPSTime = Time.realtimeSinceStartup;
		_frameCount = 0;
		_fps = 0;
		_curMemory = 0;
	}

	private void Update()
	{
		_frameCount++;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup > _lastFPSTime + UpdateInterval)
		{
			_fps = (int)((float)_frameCount / (realtimeSinceStartup - _lastFPSTime));
			_lastFPSTime = realtimeSinceStartup;
			_frameCount = 0;
			_curMemory = NativeUtils.GetCurrentMemoryBytes() >> 20;
		}
	}

	private void OnGUI()
	{
		GUI.DrawTexture(_rect, _texture);
		Color contentColor = GUI.contentColor;
		GUI.contentColor = Color.magenta;
		Matrix4x4 matrix = GUI.matrix;
		GUI.matrix = Matrix4x4.TRS(new Vector3(_xPos, _yPos, 0f), Quaternion.identity, _scaleVector);
		string text = _fps.ToString("00") + "\n" + _curMemory.ToString("000");
		GUILayout.Label(text);
		GUI.matrix = matrix;
		GUI.contentColor = contentColor;
	}

	public void LogoutMem(string message)
	{
		Debug.Log("MEM: " + message + " " + NativeUtils.GetCurrentMemoryBytes() / 1024);
	}
}
