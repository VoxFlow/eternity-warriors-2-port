using UnityEngine;

public abstract class ParameterAnimation
{
	protected float _timer;

	public GameObject key;

	public float Timer
	{
		get
		{
			return _timer;
		}
	}

	public abstract bool Update();

	public void Reset()
	{
		_timer = 0f;
	}

	public bool UpdateInternal(float deltaTime)
	{
		_timer += deltaTime;
		return Update();
	}
}
