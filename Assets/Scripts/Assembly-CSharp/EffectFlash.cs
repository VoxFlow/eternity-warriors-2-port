using UnityEngine;

public class EffectFlash : MonoBehaviour
{
	public float _begin;

	public float _end;

	public float _time;

	private PackedSprite _sprite;

	private float _speed;

	private float _value;

	private Color _color;

	private void Start()
	{
		if (_begin > _end)
		{
			float begin = _begin;
			_begin = _end;
			_end = begin;
		}
		_speed = (_end - _begin) / _time;
		_sprite = GetComponent<PackedSprite>();
		if (_sprite == null)
		{
			Debug.Log("EffectFlash need PackedSprite");
		}
		else
		{
			_color = _sprite.Color;
		}
	}

	private void Update()
	{
		if (!(_sprite == null))
		{
			_value += _speed * Time.deltaTime;
			if (_value > _end)
			{
				_value = _end;
				_speed *= -1f;
			}
			if (_value < _begin)
			{
				_value = _begin;
				_speed *= -1f;
			}
			_color.a = _value;
			_sprite.Color = _color;
		}
	}
}
