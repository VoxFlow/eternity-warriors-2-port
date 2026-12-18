using System;
using UnityEngine;

[Serializable]
public class EWSystemParticle : EWParticle
{
	private ParticleSystem particle;

	public override void Play()
	{
		Glu.EngineCompat.EW2U4Shuriken.Play(particle); // PORT (CD-063): Unity 4.2.1 Shuriken rules
	}

	public override void Pause()
	{
		particle.Pause();
	}

	public override void Deactive()
	{
		{ ParticleSystem.EmissionModule emission = particle.emission; emission.enabled = false; }
	}

	public override void Reactive()
	{
		{ ParticleSystem.EmissionModule emission = particle.emission; emission.enabled = true; }
		Glu.EngineCompat.EW2U4Shuriken.Play(particle); // PORT (CD-063): Unity 4.2.1 Shuriken rules
	}

	public override void RePlay()
	{
		particle.time = 0f;
		Glu.EngineCompat.EW2U4Shuriken.Play(particle); // PORT (CD-063): Unity 4.2.1 Shuriken rules
	}

	public override void Resume()
	{
		Glu.EngineCompat.EW2U4Shuriken.Play(particle); // PORT (CD-063): Unity 4.2.1 Shuriken rules
	}

	public override void Stop()
	{
		particle.Stop();
	}

	public override void Reset()
	{
		particle.Clear();
	}

	public override bool IsAlive()
	{
		return particle.IsAlive();
	}

	public override float Duration()
	{
		return particle.main.duration;
	}

	public override bool IsLoop()
	{
		return particle.main.loop;
	}

	public static EWSystemParticle GenerateEWSystemParticle(ParticleSystem ps)
	{
		EWSystemParticle eWSystemParticle = new EWSystemParticle();
		eWSystemParticle.particle = ps;
		return eWSystemParticle;
	}
}
