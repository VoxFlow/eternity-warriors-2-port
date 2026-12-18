using UnityEngine;

public class BGMusic : MonoBehaviour
{
	private static BGMusic _instance;

	private SfxPlayer _sfxPlayer;

	public AudioClip[] GameBgMusic;

	public static BGMusic Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(BGMusic)) as BGMusic;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_sfxPlayer = this.GetComponentInChildrenU4<SfxPlayer>();
		_instance = this;
	}

	private void Start()
	{
		PlayBGMusic();
	}

	private void PlayRandom(ref AudioClip[] clips)
	{
		_sfxPlayer.Stop();
		_sfxPlayer.Audio.clip = clips[Random.Range(0, clips.Length)];
		_sfxPlayer.Play();
	}

	public void PlayBGMusic()
	{
		PlayRandom(ref GameBgMusic);
	}

	public void StopBGMusic()
	{
		_sfxPlayer.Stop();
	}
}
