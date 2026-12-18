using UnityEngine;

public class BreathEffect : MonoBehaviour
{
	private PackedSprite _sprite;

	private float r;

	private float g;

	private float b;

	public bool _isStart = true;

	private void Awake()
	{
		_sprite = base.gameObject.GetComponent<PackedSprite>();
		r = _sprite.Color.r;
		g = _sprite.Color.g;
		b = _sprite.Color.b;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (_isStart)
		{
			_sprite.Color = new Color(r, g, b, _sprite.Color.a);
		}
	}
}
