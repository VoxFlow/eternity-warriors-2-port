using UnityEngine;

public class ParticleManager : MonoBehaviour
{
	private ParticlePlayer[] _playerArray;

	private static ParticleManager _instance;

	public bool _disableAll;

	private int _currentPoint;

	public bool DisableAll
	{
		get
		{
			return _disableAll;
		}
		set
		{
			_disableAll = value;
			if (_playerArray == null || _playerArray.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < 100; i++)
			{
				if (_playerArray[i] != null && !_playerArray[i].IsDone)
				{
					_playerArray[i].IsDone = true;
				}
			}
		}
	}

	public static ParticleManager Instance
	{
		get
		{
			return _instance;
		}
	}

	private void OnDestroy()
	{
		RemoveAllElem();
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
		_playerArray = new ParticlePlayer[100];
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out ParticlePlayer pp, ParticlePlayer.ParticleOnOver pov, out int pid, Transform anchor)
	{
		pid = -1;
		pp = null;
		if (_disableAll || _currentPoint < 0)
		{
			return;
		}
		GameObject gameObject = GameObjectPool.Instance.AcquireLocal(source, pos, Quaternion.identity);
		_playerArray[_currentPoint] = gameObject.GetComponent<ParticlePlayer>();
		_playerArray[_currentPoint].IsDone = false;
		_playerArray[_currentPoint].Init(lifeTime, this, _currentPoint, pov, anchor);
		pp = _playerArray[_currentPoint];
		pid = _currentPoint;
		_currentPoint = -1;
		for (int i = 0; i < 100; i++)
		{
			if (_playerArray[i] == null)
			{
				_currentPoint = i;
			}
		}
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out ParticlePlayer pp, ParticlePlayer.ParticleOnOver pov, out int pid, Transform anchor, int layer)
	{
		pid = -1;
		pp = null;
		if (_disableAll || _currentPoint < 0)
		{
			return;
		}
		GameObject gameObject = GameObjectPool.Instance.AcquireLocal(source, pos, Quaternion.identity);
		Utils.ChangeLayerAll(gameObject, layer);
		_playerArray[_currentPoint] = gameObject.GetComponent<ParticlePlayer>();
		_playerArray[_currentPoint].IsDone = false;
		_playerArray[_currentPoint].Init(lifeTime, this, _currentPoint, pov, anchor);
		pp = _playerArray[_currentPoint];
		pid = _currentPoint;
		_currentPoint = -1;
		for (int i = 0; i < 100; i++)
		{
			if (_playerArray[i] == null)
			{
				_currentPoint = i;
			}
		}
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out ParticlePlayer pp, ParticlePlayer.ParticleOnOver pov, out int pid, Transform anchor, ref GameObject go)
	{
		pid = -1;
		pp = null;
		if (_disableAll || _currentPoint < 0)
		{
			return;
		}
		GameObject gameObject = (go = GameObjectPool.Instance.AcquireLocal(source, pos, Quaternion.identity));
		_playerArray[_currentPoint] = gameObject.GetComponent<ParticlePlayer>();
		_playerArray[_currentPoint].IsDone = false;
		_playerArray[_currentPoint].Init(lifeTime, this, _currentPoint, pov, anchor);
		pp = _playerArray[_currentPoint];
		pid = _currentPoint;
		_currentPoint = -1;
		for (int i = 0; i < 100; i++)
		{
			if (_playerArray[i] == null)
			{
				_currentPoint = i;
			}
		}
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out int pid, int layer)
	{
		ParticlePlayer pp;
		InitPlayer(source, lifeTime, ref pos, out pp, null, out pid, null, layer);
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out int pid, ref GameObject go)
	{
		ParticlePlayer pp;
		InitPlayer(source, lifeTime, ref pos, out pp, null, out pid, null, ref go);
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out ParticlePlayer pp)
	{
		int pid = 0;
		InitPlayer(source, lifeTime, ref pos, out pp, null, out pid, null);
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out int pid)
	{
		ParticlePlayer pp;
		InitPlayer(source, lifeTime, ref pos, out pp, null, out pid, null);
	}

	public void InitPlayer(GameObject source, float lifeTime, ref Vector3 pos, out int pid, Transform anchor)
	{
		ParticlePlayer pp;
		InitPlayer(source, lifeTime, ref pos, out pp, null, out pid, anchor);
	}

	public void PlayDirectly(GameObject source, float lifeTime, ref Vector3 pos, ParticlePlayer.ParticleOnOver pov)
	{
		int pid = 0;
		ParticlePlayer pp;
		InitPlayer(source, lifeTime, ref pos, out pp, pov, out pid, null);
		PlayDirectly(pid);
	}

	public void PlayDirectly(GameObject source, float lifeTime, ref Vector3 pos)
	{
		int pid = 0;
		InitPlayer(source, lifeTime, ref pos, out pid);
		PlayDirectly(pid);
	}

	public void PlayDirectly(GameObject source, float lifeTime, ref Vector3 pos, Transform anchor)
	{
		int pid = 0;
		InitPlayer(source, lifeTime, ref pos, out pid, anchor);
		PlayDirectly(pid);
	}

	public void PlayDirectly(GameObject source, float lifeTime, ref Vector3 pos, out int pid, Transform anchor)
	{
		InitPlayer(source, lifeTime, ref pos, out pid, anchor);
		PlayDirectly(pid);
	}

	public void PlayDirectly(int pid)
	{
		if (!_disableAll && pid >= 0 && _playerArray[pid] != null)
		{
			_playerArray[pid].Play();
		}
	}

	public void RemoveAllElem()
	{
		if (_playerArray != null && _playerArray.Length > 0)
		{
			for (int i = 0; i < _playerArray.Length; i++)
			{
				if (_playerArray[i] != null)
				{
					_playerArray[i].ForceRemove();
				}
			}
		}
		_playerArray = null;
	}

	public void StopParticle(int idx, float timeDead)
	{
		if (idx >= 0 && idx < 100 && _playerArray[idx] != null && !_playerArray[idx].IsDone)
		{
			_playerArray[idx].DeadTime = timeDead;
			RemoveElem(idx);
		}
	}

	public void SetScale(int idx, Vector3 scaleV)
	{
		if (idx >= 0 && idx < 100 && _playerArray[idx] != null && !_playerArray[idx].IsDone)
		{
			_playerArray[idx].ThisTransform.localScale = scaleV;
		}
	}

	public void SetFollowTransform(int idx, bool ft)
	{
		if (idx >= 0 && idx < 100 && !_playerArray[idx].IsDone)
		{
			_playerArray[idx].FollowTransform = ft;
		}
	}

	public bool IsElemPlaying(int idx)
	{
		if (idx >= 0 && idx < 100 && (bool)_playerArray[idx])
		{
			return !_playerArray[idx].IsDone;
		}
		return false;
	}

	public void RemoveElem(int idx)
	{
		if (idx >= 0 && idx < 100 && !_playerArray[idx].IsDone)
		{
			_playerArray[idx].IsDone = true;
		}
	}

	public void RemoveAt(int idx)
	{
		if (idx >= 0 && idx < 100)
		{
			_playerArray[idx] = null;
			_currentPoint = idx;
		}
	}
}
