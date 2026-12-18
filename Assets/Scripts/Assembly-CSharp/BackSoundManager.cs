using UnityEngine;

public class BackSoundManager : MonoBehaviour
{
	public int channels = 20;

	protected SfxPlayer[] playingArray;

	protected int _activeCount;

	protected bool _isUpdated;

	protected bool _isPauced;

	private static BackSoundManager _instant;

	public SoundIDMap SoundMap;

	protected SfxPlayer _bgPlayer;

	public bool _enable = true;

	public static BackSoundManager Instant
	{
		get
		{
			return _instant;
		}
	}

	public bool SoundEnable
	{
		get
		{
			return _enable;
		}
		set
		{
			if (_enable != value && _enable)
			{
				StopAll();
				StopBGMusic();
			}
			_enable = value;
		}
	}

	private void Awake()
	{
		if (_instant == null || !_instant)
		{
			_instant = this;
			playingArray = new SfxPlayer[channels];
			for (int i = 0; i < channels; i++)
			{
				playingArray[i] = null;
			}
			_activeCount = 0;
			_isPauced = false;
			_bgPlayer = GetComponent<SfxPlayer>();
		}
		EW2U4DontDestroy.Apply(_instant);
	}

	private void OnDestroy()
	{
		_instant = null;
	}

	public void Play(SfxPlayer player)
	{
		if (SoundEnable)
		{
			if (_isPauced)
			{
				player.Audio.Play();
			}
			int num = FindPlayerInList(ref player);
			if (num >= 0 && num < _activeCount)
			{
				player.Stop();
				player.Audio.Play();
			}
			else if (_activeCount < channels)
			{
				playingArray[_activeCount] = player;
				_activeCount++;
				player.Audio.Play();
			}
		}
	}

	protected int FindPlayerInList(ref SfxPlayer player)
	{
		UpdateList();
		for (int i = 0; i < _activeCount; i++)
		{
			if (player == playingArray[i])
			{
				return i;
			}
		}
		return -1;
	}

	protected void UpdateList()
	{
		if (!_isUpdated)
		{
			for (int num = _activeCount - 1; num >= 0; num--)
			{
				if (!playingArray[num].Audio.isPlaying)
				{
					playingArray[num] = playingArray[_activeCount - 1];
					_activeCount--;
				}
			}
		}
		_isUpdated = true;
	}

	public void StopAll()
	{
		UpdateList();
		for (int i = 0; i < _activeCount; i++)
		{
			playingArray[i].Audio.Stop();
		}
		_activeCount = 0;
	}

	public void PauseAll()
	{
		UpdateList();
		_isPauced = true;
	}

	public void ResumeAll()
	{
		for (int i = 0; i < _activeCount; i++)
		{
			playingArray[i].Audio.Play();
		}
		_isPauced = false;
	}

	public void Stop(SfxPlayer player)
	{
		UpdateList();
		for (int i = 0; i < _activeCount; i++)
		{
			if (playingArray[i] == player)
			{
				playingArray[i] = playingArray[_activeCount - 1];
				_activeCount--;
				break;
			}
		}
		player.Audio.Stop();
	}

	private void LateUpdate()
	{
		_isUpdated = false;
	}

	public void PlayBGMusic(BackgroundNameID id)
	{
		if (SoundEnable && SoundMap != null && SoundMap.BackgroundList != null)
		{
			_bgPlayer.Audio.clip = SoundMap.BackgroundList[(int)id];
			_bgPlayer.Play();
		}
	}

	public void StopBGMusic()
	{
		if (SoundMap != null && SoundMap.BackgroundList != null)
		{
			for (int i = 0; i < SoundMap.BackgroundList.Length; i++)
			{
				_bgPlayer.Audio.clip = SoundMap.BackgroundList[i];
				_bgPlayer.Stop();
			}
		}
	}
}
