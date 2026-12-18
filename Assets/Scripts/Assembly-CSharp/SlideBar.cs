using UnityEngine;

public class SlideBar : MonoBehaviour
{
	public PackedSprite _bg;

	public PackedSprite _block;

	public bool _isVertical = true;

	private float _value;

	private float _size;

	public float Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			setValue();
		}
	}

	private void Awake()
	{
		if (_isVertical)
		{
			_size = _bg.height - _block.height;
		}
		else
		{
			_size = _bg.width - _block.width;
		}
	}

	public void show(bool isShow)
	{
		base.gameObject.SetActive(isShow);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void setValue()
	{
		float num = _size * _value;
		num = _size / 2f - num;
		Vector3 localPosition = _block.transform.localPosition;
		if (_isVertical)
		{
			_block.transform.localPosition = new Vector3(localPosition.x, num, localPosition.z);
		}
		else
		{
			_block.transform.localPosition = new Vector3(num, localPosition.y, localPosition.z);
		}
	}
}
