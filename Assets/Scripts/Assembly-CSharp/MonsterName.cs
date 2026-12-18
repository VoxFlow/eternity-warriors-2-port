using UnityEngine;

public class MonsterName : MonoBehaviour
{
	public float _depth = 180f;

	public SpriteText _name;

	private Camera _mainCamera;

	private Camera _uiCamera;

	private Transform _transform;

	private ActionController _enemy;

	private Transform _anchor;

	public Transform Anchor
	{
		get
		{
			return _anchor;
		}
		set
		{
			_anchor = value;
			_enemy = _anchor.parent.gameObject.GetComponent<ActionController>();
		}
	}

	private void Awake()
	{
		_transform = base.transform;
		_mainCamera = Camera.main;
		_uiCamera = UIManager.mainCamera;
	}

	public void SetName(string name)
	{
		_name.Text = name;
		_name.Hide(false);
	}

	public void Dismiss()
	{
		_enemy = null;
		_anchor = null;
		if (GameObjectPool.Instance != null)
		{
			GameObjectPool.Instance.Release(base.gameObject);
		}
	}

	private void LateUpdate()
	{
		if (_mainCamera != null && _uiCamera != null && _anchor != null)
		{
			if (_enemy != null && !_enemy.IsAlive)
			{
				_name.Hide(true);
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
