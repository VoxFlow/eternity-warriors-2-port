using UnityEngine;

public class ShakeCamera
{
	protected Animation _anim;

	protected float _duration;

	protected float _tick;

	protected string _idle;

	public void SetAnim(Animation anim, string defaultAnim)
	{
		_anim = anim;
		_idle = defaultAnim;
	}

	public void Shake(string anim, float duration, float scale)
	{
		_anim.gameObject.transform.localScale = Vector3.one * scale;
		_anim.Play(anim);
		_duration = duration;
		_tick = 0f;
	}

	public void Update(float deltaTime)
	{
		if (_duration > 0f)
		{
			_tick += deltaTime;
			if (_duration <= _tick)
			{
				StopShake();
			}
		}
	}

	public void StopShake()
	{
		_duration = -1f;
		_anim.gameObject.transform.localScale = Vector3.one;
		_anim.Play(_idle);
	}
}
