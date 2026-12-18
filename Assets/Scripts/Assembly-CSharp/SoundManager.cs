using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
	private enum FadeMode
	{
		None = 0,
		FadeIn = 1,
		FadeOut = 2
	}

	public SoundClipList _backgroundMusicList;

	public SoundClipList _battleMusicList;

	public SoundClipList _peaceMusicList;

	public SoundClipList _soundClipList;

	private Dictionary<string, SoundClip> _dictionarySoundClip;

	public static bool _enableBGM = true;

	public static bool _enableSFX = true;

	public float _sfxVolume = 1f;

	public float _bgmVolume = 1f;

	private AudioSource _bgmSource;

	private AudioSource[] _sfxChannel;

	private int _sfxChannelsNumber = 20;

	private static SoundManager _instance;

	private string _lastMusicName;

	private string _loadingMusicName;

	private string _currentMusicName;

	private bool _isLoadingBGMusic;

	private FadeMode _fadeMode;

	private float _fadeTime;

	private float _fadeTimer;

	private float _bgMusicFadeTime;

	private bool _closeMusicForTapjoy;

	public static SoundManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public bool EnableSFX
	{
		get
		{
			return _enableSFX;
		}
		set
		{
			_enableSFX = value;
		}
	}

	public bool EnableBGM
	{
		get
		{
			return _enableBGM;
		}
		set
		{
			if (_enableBGM && !value)
			{
				if (_bgmSource != null && _bgmSource.isPlaying)
				{
					_bgmSource.Stop();
				}
			}
			else if (!_enableBGM && value && _bgmSource != null)
			{
				PlayBGMWithFade(_lastMusicName, 0.1f);
			}
			_enableBGM = value;
		}
	}

	public void ClearSoundClipResource()
	{
		foreach (string key in _dictionarySoundClip.Keys)
		{
			SoundClip soundClip = _dictionarySoundClip[key];
			soundClip._clip = null;
		}
		for (int i = 0; i < _sfxChannelsNumber; i++)
		{
			_sfxChannel[i].clip = null;
		}
	}

	private void Awake()
	{
		if (_instance == null || !_instance)
		{
			_instance = this;
		}
		EW2U4DontDestroy.Apply(base.transform.gameObject);
	}

	private void Start()
	{
		if (GameManager.Instance.LodLevel <= GameManager.Instance.LateGameConst.LowerDeviceLodLevel)
		{
			_sfxChannelsNumber = GameManager.Instance.LateGameConst.LowerDeviceMaxSoundClip;
		}
		_sfxChannel = new AudioSource[_sfxChannelsNumber];
		for (int i = 0; i < _sfxChannelsNumber; i++)
		{
			_sfxChannel[i] = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
			_sfxChannel[i].volume = _sfxVolume;
			_sfxChannel[i].priority = 128;
		}
		_bgmSource = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
		_bgmSource.loop = false;
		_bgmSource.volume = _bgmVolume;
		_bgmSource.playOnAwake = false;
		_bgmSource.priority = 100;
		BuildDictionary();
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void BuildDictionary()
	{
		_dictionarySoundClip = new Dictionary<string, SoundClip>();
		SoundClip[] soundList = _soundClipList._soundList;
		foreach (SoundClip soundClip in soundList)
		{
			if (soundClip._name == null)
			{
				Debug.LogError("sound clip list");
				continue;
			}
			try
			{
				_dictionarySoundClip.Add(soundClip._name.Trim(), soundClip);
			}
			catch
			{
				Debug.LogError("Duplicated sound name: " + soundClip._name);
			}
		}
	}

	public void PlayBGM(string clipName, float fadeTime)
	{
		if (AppManager._isStageBuild)
		{
			Debug.Log("PlayBGM: [" + clipName + "]");
		}
		_lastMusicName = clipName;
		if (clipName == null)
		{
			Debug.LogError("PlayBGM name is null");
			return;
		}
		if (_enableBGM)
		{
			PlayBGMWithFade(clipName, fadeTime);
			return;
		}
		_bgmSource.clip = null;
		_loadingMusicName = null;
		_isLoadingBGMusic = false;
	}

	public void StopBGM(float fadeTime)
	{
		if (_enableBGM)
		{
			StartCoroutine(StopBGMWithFade(fadeTime));
		}
	}

	private IEnumerator StopBGMWithFade(float fadeTime)
	{
		if (_bgmSource.isPlaying)
		{
			float time = fadeTime;
			while (time > 0f)
			{
				_bgmSource.volume = time / fadeTime * _bgmVolume;
				time -= Time.deltaTime;
				yield return null;
			}
			_bgmSource.Stop();
		}
		_loadingMusicName = null;
		_currentMusicName = null;
	}

	private void PlayBGMWithFade(string clipName, float fadeTime)
	{
		string text = null;
		SoundClipList soundClipList = null;
		if (clipName.Equals("battle"))
		{
			soundClipList = _battleMusicList;
		}
		else if (clipName.Equals("peace"))
		{
			soundClipList = _peaceMusicList;
		}
		else
		{
			text = clipName;
		}
		if (soundClipList != null)
		{
			int num = soundClipList._soundList.Length;
			if (num > 0)
			{
				int num2 = Random.Range(0, num);
				text = soundClipList._soundList[num2]._name;
			}
		}
		if (text == null || text == _currentMusicName)
		{
			return;
		}
		_loadingMusicName = text;
		if (!_isLoadingBGMusic)
		{
			if (_bgmSource.isPlaying)
			{
				_fadeMode = FadeMode.FadeOut;
				_fadeTime = fadeTime;
				_fadeTimer = 0f;
			}
			else
			{
				StartCoroutine(StreamPlay(_loadingMusicName));
			}
		}
	}

	private IEnumerator StreamPlay(string musicName)
	{
		string filePath = Path.Combine(Application.streamingAssetsPath, musicName);
		Debug.Log("[BG Music] " + Application.streamingAssetsPath + musicName);
		_currentMusicName = null;
		_isLoadingBGMusic = true;
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www = new WWW(filePath))
#pragma warning restore 0618
		{
			_bgmSource.clip = www.GetAudioClip(false, true, AudioType.MPEG);
#pragma warning disable 0618   // CD-052 AudioClip.isReadyToPlay: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			while (!_bgmSource.clip.isReadyToPlay)
#pragma warning restore 0618
			{
				if (!string.IsNullOrEmpty(www.error))
				{
					_isLoadingBGMusic = false;
					yield break;
				}
				yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			}
			_isLoadingBGMusic = false;
			if (_loadingMusicName == musicName)
			{
				Glu.Plugins.EngineCompat.EW2Audio.Apply(_bgmSource, false); // CD-015: GetAudioClip(threeD: false) -> 2D, no group
				_bgmSource.Play();
				Glu.EngineCompat.EW2Mp3End.Watch(_bgmSource, _bgmSource.clip, Glu.EngineCompat.EW2Mp3End.StreamEnd(www.bytes), Glu.EngineCompat.EW2Mp3End.DataSamples(www.bytes)); // CD-047 (F7): end where 4.2.1's FMOD stream finished
				_currentMusicName = musicName;
				_fadeMode = FadeMode.FadeIn;
				_fadeTimer = 0f;
			}
		}
	}

	public void StopSoundEffect(string name)
	{
		SoundClip soundClip = _dictionarySoundClip[name];
		if (soundClip == null)
		{
			Debug.LogError("StopSoundEffect clip is null");
		}
		else
		{
			StopSoundEffect(soundClip);
		}
	}

	private void StopSoundEffect(SoundClip audioToStop)
	{
		for (int i = 0; i < _sfxChannelsNumber; i++)
		{
			if (_sfxChannel[i].clip == audioToStop.Clip)
			{
				_sfxChannel[i].Stop();
			}
		}
	}

	public AudioSource PlaySoundEffect(string name, Vector3 pos)
	{
		float num = 1f;
		if (CombatController.Instance != null)
		{
			Vector3 position = Camera.main.gameObject.transform.position;
			position.y = 0f;
			pos.y = 0f;
			float num2 = Vector3.Distance(position, pos);
			num = 1f - (num2 - 15f) * 0.1f;
			if (num < 0.3f)
			{
				num = 0.3f;
			}
			else if (num > 1f)
			{
				num = 1f;
			}
			if (CombatController.Instance.IsDragonLevel())
			{
				num = 1f;
			}
		}
		return PlaySoundEffect(name, false, num, false);
	}

	public AudioSource PlaySoundEffect(string name)
	{
		return PlaySoundEffect(name, false, 1f, false);
	}

	public AudioSource PlaySoundEffect(string name, bool loop)
	{
		return PlaySoundEffect(name, loop, 1f, false);
	}

	public AudioSource PlaySoundEffectForceReplay(string name)
	{
		return PlaySoundEffect(name, false, 1f, true);
	}

	public AudioSource PlaySoundEffect(string name, bool loop, float volume, bool isForceReplay)
	{
		if (!_enableSFX)
		{
			return null;
		}
		if (name == null)
		{
			Debug.LogError("PlaySoundEffect name is null");
			return null;
		}
		name = name.Trim();
		if (!_dictionarySoundClip.ContainsKey(name))
		{
			Debug.LogError("PlaySoundEffect can not found name: " + name);
			return null;
		}
		SoundClip soundClip = _dictionarySoundClip[name];
		if (soundClip._rate != 100)
		{
			int num = Random.Range(0, 100);
			if (num > soundClip._rate)
			{
				return null;
			}
		}
		return PlaySoundEffect(soundClip, loop, volume, isForceReplay);
	}

	private AudioSource PlaySoundEffect(SoundClip soundClip, bool loop, float volume, bool isForceReplay)
	{
		if (_enableSFX && (bool)soundClip.Clip)
		{
			int i = 0;
			int num = 0;
			for (; i < _sfxChannelsNumber; i++)
			{
				if (_sfxChannel[i].clip == null || !(_sfxChannel[i].clip.name == soundClip.Clip.name))
				{
					continue;
				}
				if (soundClip._repeate == 0)
				{
					if (!_sfxChannel[i].isPlaying || isForceReplay)
					{
						_sfxChannel[i].volume = volume;
						Glu.Plugins.EngineCompat.EW2Audio.Apply(_sfxChannel[i]); // CD-015: Unity 4 3D-clip semantics
						_sfxChannel[i].Play();
					}
					return _sfxChannel[i];
				}
				if (!_sfxChannel[i].isPlaying)
				{
					_sfxChannel[i].volume = volume;
					Glu.Plugins.EngineCompat.EW2Audio.Apply(_sfxChannel[i]); // CD-015
					_sfxChannel[i].Play();
					return _sfxChannel[i];
				}
			}
			for (i = 0; i < _sfxChannelsNumber; i++)
			{
				if (!_sfxChannel[i].isPlaying || isForceReplay)
				{
					_sfxChannel[i].clip = soundClip.Clip;
					_sfxChannel[i].loop = loop;
					_sfxChannel[i].priority = soundClip._priority;
					_sfxChannel[i].volume = volume;
					Glu.Plugins.EngineCompat.EW2Audio.Apply(_sfxChannel[i]); // CD-015
					_sfxChannel[i].Play();
					return _sfxChannel[i];
				}
				if (_sfxChannel[num].priority < _sfxChannel[i].priority)
				{
					num = i;
				}
			}
			if (i == _sfxChannelsNumber)
			{
				_sfxChannel[num].Stop();
				_sfxChannel[num].clip = soundClip.Clip;
				_sfxChannel[num].loop = loop;
				_sfxChannel[num].priority = soundClip._priority;
				_sfxChannel[num].volume = volume;
				Glu.Plugins.EngineCompat.EW2Audio.Apply(_sfxChannel[num]); // CD-015
				_sfxChannel[num].Play();
				return _sfxChannel[num];
			}
		}
		return null;
	}

	private void Update()
	{
		if (PluginManager.Instance != null)
		{
			if (PluginManager.Instance.IsTapJoyOpen() && EnableBGM)
			{
				EnableBGM = false;
				_closeMusicForTapjoy = true;
			}
			if (_closeMusicForTapjoy && !PluginManager.Instance.IsTapJoyOpen() && !EnableBGM)
			{
				EnableBGM = true;
				_closeMusicForTapjoy = false;
			}
		}
		Glu.EngineCompat.EW2Mp3End.Tick(); // CD-047 (F7)
		UpdateBGMusic();
	}

	private void UpdateBGMusic()
	{
		if (_fadeMode == FadeMode.FadeOut)
		{
			_fadeTimer += Time.deltaTime;
			_bgmSource.volume = (1f - _fadeTimer / _fadeTime) * _bgmVolume;
			if (_fadeTimer >= _fadeTime)
			{
				_fadeMode = FadeMode.None;
				_fadeTimer = 0f;
				_bgmSource.Stop();
				_bgmSource.clip = null;
				Object.Destroy(_bgmSource.clip);
				if (_loadingMusicName != null)
				{
					StartCoroutine(StreamPlay(_loadingMusicName));
				}
			}
		}
		else if (_fadeMode == FadeMode.FadeIn)
		{
			_fadeTimer += Time.deltaTime;
			_bgmSource.volume = _fadeTimer / _fadeTime * _bgmVolume;
			if (_fadeTimer >= _fadeTime)
			{
				_fadeMode = FadeMode.None;
				_fadeTimer = 0f;
			}
		}
		else if (Mathf.FloorToInt(Time.realtimeSinceStartup) % 5 == 0 && _enableBGM && _loadingMusicName != null && !_isLoadingBGMusic && !_bgmSource.isPlaying)
		{
			_bgmSource.Stop();
			_bgmSource.volume = 0f;
			Object.Destroy(_bgmSource.clip);
			_bgmSource.clip = null;
			StartCoroutine(StreamPlay(_loadingMusicName));
		}
	}
}
