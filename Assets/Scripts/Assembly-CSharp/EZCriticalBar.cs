using UnityEngine;

public class EZCriticalBar : MonoBehaviour
{
	private float _ew2PopWindow = Glu.EngineCompat.EW2FrameRate.Start; // CD-033 v4: the pop steps once per shipped 30 fps frame, the first step at once

	public float _depth = 1000f;

	public PackedSprite _criticalPanel;

	private Transform _criticalPanelTransform;

	private Camera _mainCamera;

	private Camera _uiCamera;

	private Transform _transform;

	private Transform _anchor;

	public float _UIShowLife;

	private float _currUIShowLife;

	public float _startScale;

	public float _finaleScale;

	private bool _showUI;

	private static EZCriticalBar _instance;

	public Transform Anchor
	{
		get
		{
			return _anchor;
		}
		set
		{
			_anchor = value;
		}
	}

	public static EZCriticalBar Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(EZCriticalBar)) as EZCriticalBar;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_transform = base.transform;
		_criticalPanelTransform = _criticalPanel.transform;
		_mainCamera = Camera.main;
		_uiCamera = UIManager.mainCamera;
	}

	private void ShowUI(bool show)
	{
		if (show)
		{
			_criticalPanel.Hide(false);
			_criticalPanelTransform.localScale = new Vector3(_startScale, _startScale, 1f);
			_ew2PopWindow = Glu.EngineCompat.EW2FrameRate.Start; // CD-033 v4.1 (review n1): a pop restarted mid-window steps at once, as the original
			_criticalPanel.PlayAnim(ComboCounter.Instance.CurrentCriLevel);
		}
		else
		{
			_criticalPanel.Hide(true);
		}
	}

	public void Show(bool isShow)
	{
		if (isShow)
		{
			_currUIShowLife = _UIShowLife;
			_showUI = true;
		}
		else
		{
			_currUIShowLife = 0f;
			_showUI = false;
		}
	}

	private void LateUpdate()
	{
		if (_criticalPanelTransform == null)
		{
			return;
		}
		if (_currUIShowLife > 0f)
		{
			if (_showUI)
			{
				ShowUI(true);
			}
			_currUIShowLife -= Time.deltaTime;
			if (_currUIShowLife <= 0f)
			{
				ShowUI(false);
			}
		}
		if (_criticalPanelTransform.localScale.x >= _finaleScale) _ew2PopWindow = Glu.EngineCompat.EW2FrameRate.Start; // CD-033 v4: idle
		if (_criticalPanelTransform.localScale.x < _finaleScale && Glu.EngineCompat.EW2FrameRate.ShippedFrameDueFrom(ref _ew2PopWindow))
		{
			_criticalPanelTransform.localScale += new Vector3(0.1f, 0.1f, 0f);
			Vector3 zero = Vector3.zero;
			zero.x = (-_criticalPanel.width) / 2f * _criticalPanelTransform.localScale.x;
			zero.y = _criticalPanel.height * _criticalPanelTransform.localScale.y;
			_criticalPanelTransform.localPosition = zero;
		}
		_showUI = false;
		if (_mainCamera != null && _uiCamera != null && _anchor != null)
		{
			Vector3 position = _mainCamera.WorldToViewportPoint(_anchor.position);
			position.z = _depth;
			_transform.position = _uiCamera.ViewportToWorldPoint(position);
		}
	}
}
