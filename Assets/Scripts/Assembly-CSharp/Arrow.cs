using UnityEngine;

public class Arrow : MonoBehaviour
{
	public float _depth = 500f;

	public ARROW_TYPE _type;

	private Camera _uiCamera;

	private Transform _self;

	private Transform _playerTransorm;

	private Vector3 _zero = Vector3.zero;

	private Vector3 _centerOffset = new Vector3(0f, 1f, 0f);

	private Vector3 _playerAnchorOffset = new Vector3(0f, 110f, 500f);

	private float _screenOffset = 30f;

	private float _offset = 15f;

	private bool _isDoor;

	private Transform _fontTransform;

	private ActionController _ac;

	private Transform _transform;

	private Transform _anchor;

	private PackedSprite _arrowSprite;

	public bool IsDoor
	{
		set
		{
			_isDoor = value;
			_centerOffset = Vector3.zero;
			_offset = 40f;
			_screenOffset = 0f;
		}
	}

	public Transform Self
	{
		set
		{
			_self = value;
			_ac = _self.gameObject.GetComponent<ActionController>();
		}
	}

	public Transform PlayerTransform
	{
		set
		{
			_playerTransorm = value;
		}
	}

	public Transform Anchor
	{
		set
		{
			_anchor = value;
		}
	}

	private void Awake()
	{
		_transform = base.transform;
		_uiCamera = CameraController.Inst().uiCam;
		_arrowSprite = GetComponent<PackedSprite>();
		if (_type == ARROW_TYPE.AVATAR_INDICATOR || _type == ARROW_TYPE.PLAYER_INDICATOR)
		{
			_offset = _arrowSprite.width;
		}
		SpriteText componentInChildren = this.GetComponentInChildrenU4<SpriteText>();
		if ((bool)componentInChildren)
		{
			_fontTransform = componentInChildren.transform;
		}
	}

	private void LateUpdate()
	{
		if (_self == null || _playerTransorm == null)
		{
			return;
		}
		Vector3 vector = CameraController.Inst().MainCamera.WorldToScreenPoint(_self.position + _centerOffset);
		if (_type == ARROW_TYPE.PLAYER_INDICATOR)
		{
			if (_ac != null && _ac.CurrentState != 7)
			{
				if (CombatController.Instance.IsDragonLevel() || CombatController.Instance.IsArenaLevel() || NetworkManager.Instance.IsPVPEnabled)
				{
					Vector3 position = _anchor.position;
					if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
					{
						position += new Vector3(0f, 1f, 0f);
					}
					Vector3 position2 = CameraController.Inst().MainCamera.WorldToViewportPoint(position);
					if (position2.z < 0f)
					{
						position2.x = -position2.x;
						position2.y = -position2.y;
					}
					position2.z = _depth;
					_transform.position = _uiCamera.ViewportToWorldPoint(position2);
					if (GameManager.Instance.SelectedGameMode != GameManager.GameMode.SinglePlay)
					{
						return;
					}
					if (CombatController.Instance.ShowPlayerIndicator)
					{
						_arrowSprite.Hide(false);
						if (!_fontTransform.gameObject.activeInHierarchy)
						{
							_fontTransform.gameObject.SetActive(true);
						}
					}
					else
					{
						_arrowSprite.Hide(true);
						if (_fontTransform.gameObject.activeInHierarchy)
						{
							_fontTransform.gameObject.SetActive(false);
						}
					}
				}
				else
				{
					Vector3 playerAnchorOffset = _playerAnchorOffset;
					playerAnchorOffset.z = _depth;
					_transform.position = playerAnchorOffset;
				}
			}
			else
			{
				Vector3 position3 = CameraController.Inst().MainCamera.WorldToViewportPoint(_anchor.position);
				position3.z = _depth;
				_transform.position = _uiCamera.ViewportToWorldPoint(position3);
			}
			return;
		}
		if (vector.z < 0f)
		{
			vector.x = -vector.x;
			vector.y = -vector.y;
		}
		if (vector.x < _uiCamera.pixelRect.x - _screenOffset || vector.x > _uiCamera.pixelRect.x + _uiCamera.pixelWidth + _screenOffset || vector.y < _uiCamera.pixelRect.y - _screenOffset || vector.y > _uiCamera.pixelRect.y + _uiCamera.pixelHeight + _screenOffset)
		{
			_arrowSprite.Hide(false);
			Vector3 vector2 = CameraController.Inst().MainCamera.WorldToScreenPoint(_playerTransorm.position);
			float num = (vector2.y - vector.y) / (vector2.x - vector.x);
			float num2 = vector2.y - num * vector2.x;
			float num3 = (_uiCamera.pixelRect.y - num2) / num;
			float num4 = num * _uiCamera.pixelRect.x + num2;
			float num5 = (_uiCamera.pixelRect.y + _uiCamera.pixelHeight - num2) / num;
			float num6 = num * (_uiCamera.pixelRect.x + _uiCamera.pixelWidth) + num2;
			float num7 = 0f;
			float num8 = 0f;
			float num9 = 0f;
			if (vector.x < vector2.x && vector.y < vector2.y)
			{
				if (InScreenWidth(num3))
				{
					num7 = num3;
					num8 = _offset + _uiCamera.pixelRect.y;
					num9 = 180f;
				}
				else
				{
					num7 = _uiCamera.pixelRect.x + _offset;
					num8 = num4;
					num9 = 90f;
				}
			}
			else if (vector.x < vector2.x && vector.y > vector2.y)
			{
				if (InScreenWidth(num5))
				{
					num7 = num5;
					num8 = _uiCamera.pixelRect.y + _uiCamera.pixelHeight - _offset;
					num9 = 0f;
				}
				else
				{
					num7 = _uiCamera.pixelRect.x + _offset;
					num8 = num4;
					num9 = 90f;
				}
			}
			else if (vector.x > vector2.x && vector.y > vector2.y)
			{
				if (InScreenWidth(num5))
				{
					num7 = num5;
					num8 = _uiCamera.pixelRect.y + _uiCamera.pixelHeight - _offset;
					num9 = 0f;
				}
				else
				{
					num7 = _uiCamera.pixelWidth - _offset;
					num8 = num6;
					num9 = 270f;
				}
			}
			else if (InScreenWidth(num3))
			{
				num7 = num3;
				num8 = _uiCamera.pixelRect.y + _offset;
				num9 = 180f;
			}
			else
			{
				num7 = _uiCamera.pixelRect.x + _uiCamera.pixelWidth - _offset;
				num8 = num6;
				num9 = 270f;
			}
			Vector3 zero = Vector3.zero;
			zero.x = num7;
			zero.y = num8;
			zero.z = _depth;
			_transform.position = _uiCamera.ScreenToWorldPoint(zero);
			if (!_isDoor)
			{
				if (_type != ARROW_TYPE.NORMAL)
				{
					num9 += 180f;
				}
				_zero.z = num9;
				EW2U4Xf.SetRot(_transform, EW2U4Xf.Euler(_zero));
				if ((bool)_fontTransform)
				{
					EW2U4Xf.SetRot(_fontTransform, Quaternion.identity);
				}
				ActionController actionController = null;
				if (_ac.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
				{
					actionController = _ac;
				}
				if (actionController != null && !actionController.IsAlive)
				{
					_arrowSprite.Hide(true);
				}
			}
		}
		else if (_type == ARROW_TYPE.AVATAR_INDICATOR)
		{
			EW2U4Xf.SetRot(_transform, Quaternion.identity);
			if ((bool)_fontTransform)
			{
				EW2U4Xf.SetRot(_fontTransform, Quaternion.identity);
			}
			Vector3 position4 = CameraController.Inst().MainCamera.WorldToViewportPoint(_anchor.position);
			position4.z = _depth;
			_transform.position = _uiCamera.ViewportToWorldPoint(position4);
			Vector3 vector3 = _uiCamera.WorldToViewportPoint(_transform.position);
		}
		else
		{
			_arrowSprite.Hide(true);
		}
	}

	private bool InScreenWidth(float x)
	{
		if (x >= 0f && x < _uiCamera.pixelRect.x + _uiCamera.pixelWidth)
		{
			return true;
		}
		return false;
	}

	public void Dismiss()
	{
		_self = null;
		_ac = null;
		_playerTransorm = null;
		if (GameObjectPool.Instance != null)
		{
			GameObjectPool.Instance.Release(base.gameObject);
		}
	}
}
