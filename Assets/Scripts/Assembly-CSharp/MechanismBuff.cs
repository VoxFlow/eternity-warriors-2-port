using System.Collections;
using UnityEngine;

public class MechanismBuff : MonoBehaviour
{
	public float _reactiveInterval;

	public GameObject _effect;

	public BuffData[] _buffData;

	private int _ppEffectPid = -1;

	private Transform thisTransform;

	private bool _isActive;

	private float _timeInterval;

	private Trigger _trigger;

	private RndPool<float> _buffRndPool;

	private EW_BUFFER_TYPE[] _buffTypeArr;

	private float[] _buffWeightRangeArr;

	private BuffData _currBuffData;

	private int _id;

	private RndBuffMgr _mgr;

	private int buff_seed;

	public bool IsAutoReactiveEnabled { get; set; }

	public int ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public RndBuffMgr Mgr
	{
		set
		{
			_mgr = value;
		}
	}

	private void Start()
	{
		thisTransform = base.transform;
		_trigger = thisTransform.parent.GetComponent<Trigger>();
		_trigger.IsTriggerEnabled = false;
		_buffWeightRangeArr = new float[_buffData.Length];
		_buffTypeArr = new EW_BUFFER_TYPE[_buffData.Length];
		for (int i = 0; i < _buffWeightRangeArr.Length; i++)
		{
			if (i == 0)
			{
				_buffWeightRangeArr[i] = _buffData[i].weight;
			}
			else
			{
				_buffWeightRangeArr[i] = _buffWeightRangeArr[i - 1] + (float)_buffData[i].weight;
			}
			_buffTypeArr[i] = _buffData[i].type;
		}
		_buffRndPool = new RndPool<float>((long)Time.realtimeSinceStartup, 100, 0f, _buffWeightRangeArr[_buffWeightRangeArr.Length - 1]);
		_buffRndPool.shuffle();
		buff_seed = _buffRndPool.GetRndPoint();
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			IsAutoReactiveEnabled = false;
		}
		else
		{
			IsAutoReactiveEnabled = false;
		}
	}

	private void OnDestory()
	{
		_buffWeightRangeArr = null;
		OnDeactive(false);
	}

	private void Update()
	{
		if ((bool)CombatController.Instance && CombatController.Instance.IsLevelStart && IsAutoReactiveEnabled && !_isActive)
		{
			if (_timeInterval < Time.deltaTime)
			{
				_timeInterval = 0f;
				OnActive();
			}
			else
			{
				_timeInterval -= Time.deltaTime;
			}
		}
	}

	private void OnActive()
	{
		int randomBuffIdx = GetRandomBuffIdx();
		OnActiveByIdx(randomBuffIdx);
	}

	private void OnActiveByIdx(int idx)
	{
		SoundManager.Instance.PlaySoundEffect("pvp_buff_point");
		StartCoroutine(LaterReActiveTrigger());
		_isActive = true;
		Vector3 pos = thisTransform.position;
		if ((bool)ParticleManager.Instance && _ppEffectPid == -1)
		{
			ParticleManager.Instance.InitPlayer(_effect, -1f, ref pos, out _ppEffectPid);
			ParticleManager.Instance.PlayDirectly(_ppEffectPid);
		}
		_currBuffData = _buffData[idx];
		ConsoleManager.Instance.OutputToConsole(string.Concat("Generate BuffType = ", _currBuffData.type, " , in pos = ", thisTransform.position), EW_OUTPUT_TYPE.AI);
	}

	private IEnumerator LaterReActiveTrigger()
	{
		yield return new EW2U4WaitForSeconds(1.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		_trigger.IsTriggerEnabled = true;
	}

	private void OnHandleTrigger(Collider other)
	{
		if (!NetworkManager.Instance.IsPVPEnabled || CombatController.Instance.IsLevelStart)
		{
			ActionController component = other.gameObject.GetComponent<ActionController>();
			BufferEffect.AddBufferTo(component, _currBuffData.data, _currBuffData.duration, _currBuffData.type);
			ConsoleManager.Instance.OutputToConsole("Player NID = " + ((PlayerWarrior)component)._NID + " get buff = " + _currBuffData.type, EW_OUTPUT_TYPE.AI);
			if (component.IsMine)
			{
				MessageController.Instance.ShowMessage(GameManager.Instance._buffDataBase._buffList[(int)_currBuffData.type]._gainTextIds);
			}
			OnDeactive(IsAutoReactiveEnabled);
		}
	}

	public int GetRandomBuffIdx()
	{
		return GetRandomBuffIdxBySeed(ref buff_seed);
	}

	private int GetRandomBuffIdxBySeed(ref int seed)
	{
		int num = (int)_buffRndPool.Next(ref seed);
		for (int i = 0; i < _buffTypeArr.Length; i++)
		{
			if ((float)num < _buffWeightRangeArr[i])
			{
				return i;
			}
		}
		return 0;
	}

	private void OnDeactive(bool isAutoReactiveEnabled)
	{
		_trigger.IsTriggerEnabled = false;
		if (PGSNetworkManager.Instance.IsMultiplayerMode && NetworkManager.IsMasterClient)
		{
			_mgr.Reset();
		}
		else if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			_mgr.Reset();
		}
		if (isAutoReactiveEnabled)
		{
			_isActive = false;
			_timeInterval = _reactiveInterval;
		}
		if ((bool)ParticleManager.Instance)
		{
			ParticleManager.Instance.StopParticle(_ppEffectPid, 0.01f);
			_ppEffectPid = -1;
		}
	}
}
