using UnityEngine;

public class DotManager : MonoBehaviour
{
	private DOT_STRUCT[] _dotArray;

	private float _timeCounter;

	private float _dotRefreshTime = 1f;

	public GameObject _freezeEffect;

	public GameObject _burningEffect;

	public GameObject _bloodEffect;

	public GameObject _poisonEffect;

	private GameObject[] _particleEffect = new GameObject[39];

	private static DotManager _instance;

	public float DotRefreshTime
	{
		get
		{
			return _dotRefreshTime;
		}
	}

	public DOT_STRUCT[] DotArray
	{
		get
		{
			return _dotArray;
		}
	}

	public static DotManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(DotManager)) as DotManager;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_particleEffect[20] = _freezeEffect;
		_particleEffect[28] = _burningEffect;
		_particleEffect[30] = _bloodEffect;
		_particleEffect[26] = _poisonEffect;
		_dotArray = new DOT_STRUCT[200];
		ResetDotArray();
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		for (int i = 0; i < _dotArray.Length; i++)
		{
			if (_dotArray[i] != null)
			{
				_dotArray[i]._dotFunction = null;
				_dotArray[i]._endFunction = null;
				_dotArray[i] = null;
			}
		}
		_instance = null;
	}

	public void ResetDotArray()
	{
		_dotArray = new DOT_STRUCT[200];
		for (int i = 0; i < _dotArray.Length; i++)
		{
			_dotArray[i] = new DOT_STRUCT();
			_dotArray[i].IsDone = true;
			_dotArray[i].IsAssigned = false;
		}
	}

	private void Update()
	{
		if (_timeCounter < _dotRefreshTime)
		{
			_timeCounter += Time.deltaTime;
			return;
		}
		_timeCounter -= _dotRefreshTime;
		for (int i = 0; i < _dotArray.Length; i++)
		{
			if (!_dotArray[i].IsDone)
			{
				_dotArray[i].LifeTime -= _dotRefreshTime;
				_dotArray[i]._dotFunction(_dotArray[i].DotType, _dotArray[i].ValuePerTimes);
				if (_dotArray[i].LifeTime <= 0f)
				{
					_dotArray[i]._endFunction(_dotArray[i].DotType, i);
				}
			}
		}
	}

	public void AddDot(EW_HIT_DOT_TYPE_SET dotType, float valueTotal, int timeLast, ActionController ac, DOT_STRUCT.DotStartFunction doStart, DOT_STRUCT.DotFunction dotUpdate, DOT_STRUCT.DotEndFunction dotEnd, int curIdx, out int idx)
	{
		bool flag = true;
		if (curIdx >= 0)
		{
			idx = curIdx;
			if (!_dotArray[idx].IsDone && dotType == _dotArray[idx].DotType)
			{
				flag = false;
			}
			else
			{
				ForceRemove(idx);
			}
		}
		else
		{
			idx = -1;
			for (int i = 0; i < _dotArray.Length; i++)
			{
				if (_dotArray[i].IsDone && !_dotArray[i].IsAssigned)
				{
					idx = i;
					break;
				}
			}
		}
		if (idx < 0)
		{
			return;
		}
		_dotArray[idx].IsAssigned = true;
		_dotArray[idx].LifeTime = timeLast;
		_dotArray[idx].DotType = dotType;
		int pid = -1;
		Vector3 pos = ac.thisTransform.position;
		switch (dotType)
		{
		case EW_HIT_DOT_TYPE_SET.FREEZE:
		case EW_HIT_DOT_TYPE_SET.POISON:
		case EW_HIT_DOT_TYPE_SET.FIRE:
		case EW_HIT_DOT_TYPE_SET.BLOOD:
			if (flag)
			{
				ParticleManager.Instance.InitPlayer(_particleEffect[(int)dotType], -1f, ref pos, out pid, ac._dotTransform);
			}
			break;
		}
		_dotArray[idx].ValuePerTimes = valueTotal / (float)timeLast;
		_dotArray[idx].ValueTotal = valueTotal;
		if (flag)
		{
			_dotArray[idx]._dotFunction = dotUpdate;
			_dotArray[idx]._endFunction = dotEnd;
			_dotArray[idx]._particleID = pid;
		}
		if (doStart != null)
		{
			doStart(dotType, idx, flag);
		}
		_dotArray[idx].IsDone = false;
	}

	public void ForceRemove(int idx)
	{
		if (idx >= 0 && !_dotArray[idx].IsDone)
		{
			_dotArray[idx]._endFunction(_dotArray[idx].DotType, idx);
		}
	}

	public void RemoveAt(int idx)
	{
		if (idx >= 0 && idx < 100)
		{
			_dotArray[idx].IsDone = true;
			_dotArray[idx]._dotFunction = null;
			_dotArray[idx]._endFunction = null;
			_dotArray[idx].LifeTime = 0f;
		}
	}

	public void RemoveAllDot()
	{
		for (int i = 0; i < _dotArray.Length; i++)
		{
			ForceRemove(i);
		}
	}
}
