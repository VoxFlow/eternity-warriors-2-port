using System;

[Serializable]
public class EWParticle
{
	public virtual void Play()
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	public virtual void Stop()
	{
	}

	public virtual void Reset()
	{
	}

	public virtual void Deactive()
	{
	}

	public virtual void Reactive()
	{
	}

	public virtual void RePlay()
	{
	}

	public virtual bool IsAlive()
	{
		return false;
	}

	public virtual float Duration()
	{
		return 0f;
	}

	public virtual bool IsLoop()
	{
		return false;
	}
}
