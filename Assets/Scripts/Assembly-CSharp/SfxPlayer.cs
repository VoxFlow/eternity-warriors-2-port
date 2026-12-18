using UnityEngine;

public class SfxPlayer : MonoBehaviour
{
	protected AudioSource _audio;

	public AudioSource Audio
	{
		get
		{
			return _audio;
		}
	}

	private void Awake()
	{
		AudioSource component = GetComponent<AudioSource>();
		_audio = component;
	}

	public void Play()
	{
		BackSoundManager.Instant.Play(this);
	}

	public void PlayWithID(SoundNameID id)
	{
		SoundIDMap soundMap = BackSoundManager.Instant.SoundMap;
		_audio.clip = soundMap.SfxList[(int)id];
		BackSoundManager.Instant.Play(this);
	}

	public void Stop()
	{
		BackSoundManager.Instant.Stop(this);
	}

	private void OnDestroy()
	{
		if (BackSoundManager.Instant != null)
		{
			BackSoundManager.Instant.Stop(this);
		}
	}
}
