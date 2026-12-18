using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif

[RequireComponent(typeof(Camera))]
public class ZoomCamera : MonoBehaviour
{
	private const int maxPointers = 12;

	public float _zoomSpeed = 10f;

	public float _zoomRatio = 0.01f;

	public float _initialZoomLevel = 0.5f;

	public float _orthoMinZoomSize = 10f;

	public float _orthoMaxZoomSize = 70f;

	private int _numPressedPointers;

	private int[] _pressedPointersId;

	private Vector3[] _pointerPositions;

	private Vector3[] _lastPointerPositions;

	private float _zoomLevel;

	private float _targetZoomLevel;

	private bool _zoomEnabled = true;

	public bool ZoomEnabled
	{
		get
		{
			return _zoomEnabled;
		}
		set
		{
			_zoomEnabled = value;
		}
	}

	private void Awake()
	{
		_zoomLevel = Mathf.Clamp01(_initialZoomLevel);
		_targetZoomLevel = _zoomLevel;
		_numPressedPointers = 0;
		_pointerPositions = new Vector3[12];
		_lastPointerPositions = new Vector3[12];
		_pressedPointersId = new int[2];
	}

	private void Start()
	{
	}

	public void ZoomTo(float zoom)
	{
		_targetZoomLevel = zoom;
	}

	public void ReceiveInput()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		int touchCount = Input.touchCount;
#else
		int touchCount = EW2Touch.touchCount;
#endif
		for (int i = 0; i < touchCount; i++)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			Touch touch = Input.GetTouch(i);
#else
			Touch touch = EW2Touch.GetTouch(i);
#endif
			_pointerPositions[touch.fingerId] = touch.position;
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				_numPressedPointers--;
				if (_numPressedPointers < 0)
				{
					_numPressedPointers = 0;
				}
				continue;
			}
			if (_numPressedPointers < _pressedPointersId.Length)
			{
				_pressedPointersId[_numPressedPointers] = touch.fingerId;
			}
			_numPressedPointers++;
			for (int j = 0; j < 12; j++)
			{
				_lastPointerPositions[j] = _pointerPositions[j];
			}
		}
	}

	private void Update()
	{
		ControlUpdate();
		UpdateZoom();
	}

	private void ControlUpdate()
	{
		if (_numPressedPointers == 2)
		{
			Vector3 vector = _lastPointerPositions[_pressedPointersId[1]] - _lastPointerPositions[_pressedPointersId[0]];
			Vector3 vector2 = _pointerPositions[_pressedPointersId[1]] - _pointerPositions[_pressedPointersId[0]];
			float magnitude = vector.magnitude;
			float magnitude2 = vector2.magnitude;
			if (magnitude > 0.01f && _zoomEnabled)
			{
				float num = magnitude2 - magnitude;
				_targetZoomLevel = Mathf.Clamp01(_targetZoomLevel + num * _zoomRatio);
			}
			_lastPointerPositions[_pressedPointersId[0]] = _pointerPositions[_pressedPointersId[0]];
			_lastPointerPositions[_pressedPointersId[1]] = _pointerPositions[_pressedPointersId[1]];
		}
	}

	private void UpdateZoom()
	{
		_zoomLevel = Mathf.SmoothStep(_zoomLevel, _targetZoomLevel, _zoomSpeed * Time.deltaTime);
		base.GetComponent<Camera>().fieldOfView = Mathf.Lerp(_orthoMinZoomSize, _orthoMaxZoomSize, _zoomLevel);
	}
}
