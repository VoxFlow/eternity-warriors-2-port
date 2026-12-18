using UnityEngine;

public class EZBloodBar : MonoBehaviour
{
	public float _depth = 1000f;

	public PackedSprite _down;

	public PackedSprite _center;

	public PackedSprite _up;

	public PackedSprite _dead;

	private Vector2 _centerSize;

	private Vector2 _upSize;

	private Camera _mainCamera;

	private Camera _uiCamera;

	private Transform _transform;

	private Transform _anchor;

	private float _target;

	private float _current;

	private Vector2 _tmpSize = Vector2.zero;

	public bool _dragonBloodBar;

	private bool _headFlashFlag;

	public PackedSprite _headRed;

	private float _headTimer = 0.2f;

	private float _headAlpha = 0.45f;

	private float _headSpeed;

	private bool _enable = true;

	private bool _isUp;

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

	public bool Enable
	{
		get
		{
			return _enable;
		}
		set
		{
			_enable = value;
			base.gameObject.SetActive(_enable);
		}
	}

	public void HeadFlash(bool active)
	{
		if (!_headFlashFlag)
		{
			_headFlashFlag = true;
			Color white = Color.white;
			white.a = 0f;
			_headRed.Color = white;
			_headSpeed = _headAlpha / _headTimer;
		}
	}

	public void SetHudParent(Transform parent)
	{
		_dead.Hide(true);
		Glu.EngineCompat.EW2U4Parent.Set(base.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	private void Awake()
	{
		_transform = base.transform;
		_mainCamera = Camera.main;
		_uiCamera = UIManager.mainCamera;
		_centerSize.x = _center.width;
		_centerSize.y = _center.height;
		_upSize.x = _up.width;
		_upSize.y = _up.height;
		_isUp = false;
		if (_headRed != null)
		{
			Color white = Color.white;
			white.a = 0f;
			_headRed.Color = white;
		}
	}

	public void SetFullHp()
	{
		SetValue(0.01f);
		_target = 1f;
		_isUp = true;
	}

	public void ChangeValue(float toTarget)
	{
		if (toTarget <= 0f)
		{
			toTarget = 0f;
		}
		if (toTarget > 1f)
		{
			toTarget = 1f;
		}
		if (_dragonBloodBar && toTarget < _current)
		{
			HeadFlash(true);
		}
		_target = toTarget;
		ReCalUp();
	}

	public void SetValue(float toTarget)
	{
		if (toTarget <= 0f)
		{
			toTarget = 0f;
		}
		if (toTarget > 1f)
		{
			toTarget = 1f;
		}
		_current = (_target = toTarget);
		ReCalUp();
	}

	public void ReCalUp()
	{
		_tmpSize = _upSize;
		_tmpSize.x *= _target;
		_up.SetSize(_tmpSize.x, _tmpSize.y);
	}

	public void OwnerDie()
	{
		if (_dragonBloodBar)
		{
			_dead.Hide(false);
		}
	}

	public void Dismiss()
	{
		if (_dragonBloodBar)
		{
			_dead.Hide(false);
		}
		else if (GameObjectPool.Instance != null)
		{
			GameObjectPool.Instance.Release(base.gameObject);
		}
	}

	private void LateUpdate()
	{
		if (_dragonBloodBar)
		{
			if (_headFlashFlag)
			{
				Color color = _headRed.Color;
				color.a += Time.deltaTime * _headSpeed;
				if (color.a > _headAlpha)
				{
					color.a = _headAlpha;
					_headSpeed *= -1f;
				}
				if (color.a < 0f)
				{
					color.a = 0f;
					_headFlashFlag = false;
				}
				_headRed.Color = color;
			}
			if (_isUp)
			{
				_current += Time.deltaTime * 0.5f;
				if (_current >= _target)
				{
					_current = _target;
					_isUp = false;
				}
				_tmpSize = _centerSize;
				_tmpSize.x *= _current;
				_center.SetSize(_tmpSize.x, _tmpSize.y);
				_tmpSize = _upSize;
				_tmpSize.x *= _current;
				_up.SetSize(_tmpSize.x, _tmpSize.y);
			}
			else if ((double)Mathf.Abs(_current - _target) > 0.005)
			{
				_current = Mathf.Lerp(_current, _target, Time.deltaTime * 2f);
				_tmpSize = _centerSize;
				_tmpSize.x *= _current;
				_center.SetSize(_tmpSize.x, _tmpSize.y);
			}
			else if (_target <= 0f)
			{
				_center.Hide(true);
			}
		}
		else if (_mainCamera != null && _uiCamera != null && _anchor != null)
		{
			if (_target <= 0f)
			{
				base.gameObject.SetActive(false);
			}
			if ((double)Mathf.Abs(_current - _target) > 0.005)
			{
				_current = Mathf.Lerp(_current, _target, Time.deltaTime * 2f);
				_tmpSize = _centerSize;
				_tmpSize.x *= _current;
				_center.SetSize(_tmpSize.x, _tmpSize.y);
			}
			Vector3 position = _mainCamera.WorldToViewportPoint(_anchor.position);
			if (position.z < 0f)
			{
				position.x = -2f;
				position.y = -2f;
			}
			position.z = _depth;
			_transform.position = _uiCamera.ViewportToWorldPoint(position);
		}
	}
}
