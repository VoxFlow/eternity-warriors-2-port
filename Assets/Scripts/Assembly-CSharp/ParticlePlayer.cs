using System.Collections;
using UnityEngine;

public class ParticlePlayer : MonoBehaviour
{
	public delegate void ParticleOnOver();

	public ParticleSystem[] _systemParticles;

	public Animation[] _customParticles;

	public bool _dontDestroyWhenDone;

	[HideInInspector]
	public EWParticle[] _internalParticles;

	protected bool _isDone;

	protected float _lifeTime = -1f;

	protected float _deadTime = -1f;

	protected int _id;

	protected Transform _anchor;

	protected bool _followTransform;

	protected Transform _thisTransform;

	protected ParticleManager _pManager;

	public ParticleOnOver OnOver;

	public bool FollowTransform
	{
		set
		{
			_followTransform = value;
		}
	}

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

	public Transform ThisTransform
	{
		get
		{
			return _thisTransform;
		}
		set
		{
			_thisTransform = value;
		}
	}

	public bool IsDone
	{
		get
		{
			return _isDone;
		}
		set
		{
			_isDone = value;
			if (_isDone && !_dontDestroyWhenDone)
			{
				if (_pManager != null)
				{
					_pManager.RemoveAt(_id);
				}
				base.enabled = false;
				_anchor = null;
				if (OnOver != null)
				{
					OnOver();
					OnOver = null;
				}
				DestoryPlayer();
			}
		}
	}

	public float LifeTime
	{
		get
		{
			return _lifeTime;
		}
		set
		{
			_lifeTime = value;
		}
	}

	public float DeadTime
	{
		get
		{
			return _deadTime;
		}
		set
		{
			_deadTime = value;
		}
	}

	public virtual void Init(float lifeTime, ParticleManager pm, int id, ParticleOnOver pov, Transform anchor)
	{
		Init(lifeTime, pm, id, pov, anchor, false);
	}

	public virtual void Init(float lifeTime, ParticleManager pm, int id, ParticleOnOver pov, Transform anchor, bool isFollowOwner)
	{
		_pManager = pm;
		bool flag = false;
		if (_internalParticles == null || _internalParticles.Length == 0)
		{
			_internalParticles = new EWParticle[_systemParticles.Length + _customParticles.Length];
			for (int i = 0; i < _systemParticles.Length; i++)
			{
				_internalParticles[i] = EWSystemParticle.GenerateEWSystemParticle(_systemParticles[i]);
			}
		}
		else
		{
			for (int j = 0; j < _internalParticles.Length; j++)
			{
				_internalParticles[j].Reset();
			}
		}
		if (lifeTime < 0f)
		{
			_lifeTime = -1f;
			EWParticle[] internalParticles = _internalParticles;
			foreach (EWParticle eWParticle in internalParticles)
			{
				flag = flag || eWParticle.IsLoop();
			}
			if (flag)
			{
				LifeTime = -1f;
			}
		}
		else
		{
			_lifeTime = lifeTime;
		}
		OnOver = pov;
		_id = id;
		if (anchor != null)
		{
			_anchor = anchor;
		}
		ThisTransform = base.gameObject.transform;
		if (isFollowOwner)
		{
			FollowTransform = anchor.transform;
		}
	}

	public virtual void Play()
	{
		base.enabled = true;
		EWParticle[] internalParticles = _internalParticles;
		foreach (EWParticle eWParticle in internalParticles)
		{
			eWParticle.Play();
		}
	}

	public virtual void Resume()
	{
		base.enabled = true;
		EWParticle[] internalParticles = _internalParticles;
		foreach (EWParticle eWParticle in internalParticles)
		{
			eWParticle.Resume();
		}
	}

	public virtual void Stop()
	{
		for (int i = 0; i < _internalParticles.Length; i++)
		{
			_internalParticles[i].Stop();
		}
		IsDone = true;
	}

	public virtual void Pause()
	{
		base.enabled = false;
		EWParticle[] internalParticles = _internalParticles;
		foreach (EWParticle eWParticle in internalParticles)
		{
			eWParticle.Pause();
		}
	}

	public virtual void DeActive()
	{
		EWParticle[] internalParticles = _internalParticles;
		foreach (EWParticle eWParticle in internalParticles)
		{
			eWParticle.Deactive();
		}
	}

	public virtual void RePlay()
	{
		EWParticle[] internalParticles = _internalParticles;
		foreach (EWParticle eWParticle in internalParticles)
		{
			eWParticle.RePlay();
		}
	}

	public virtual void DestoryPlayer()
	{
		if (DeadTime > 0f)
		{
			StartCoroutine(DestroyParticleObject(DeadTime));
			return;
		}
		if (!base.gameObject.activeSelf)
		{
			Glu.EngineCompat.EW2U4Shuriken.SetActive(base.gameObject, true); // PORT (CD-063, second review S7): a pooled player switched on here goes on with its kept particles, and its park record is used up
		}
		StartCoroutine(DestroyParticleObject(0f));
	}

	private IEnumerator DestroyParticleObject(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (GameObjectPool.Instance != null)
		{
			if (base.gameObject.layer == EW2Layers.NameToLayer("UI2"))   // CD-023: LayerMask.NameToLayer via EW2Layers (the shipped layer names and numbers)
			{
				Utils.ChangeLayerAll(base.gameObject, EW2Layers.NameToLayer("UI"));   // CD-023: LayerMask.NameToLayer via EW2Layers (the shipped layer names and numbers)
			}
			GameObjectPool.Instance.Release(base.gameObject);
		}
	}

	protected virtual bool IsOver()
	{
		bool flag = true;
		EWParticle[] internalParticles = _internalParticles;
		foreach (EWParticle eWParticle in internalParticles)
		{
			if (eWParticle.IsLoop())
			{
				flag = false;
				break;
			}
			flag = flag && !eWParticle.IsAlive();
		}
		return flag;
	}

	private void LateUpdate()
	{
		if (LifeTime > 0f)
		{
			LifeTime -= Time.deltaTime;
			if (LifeTime <= 0f)
			{
				Stop();
			}
		}
		else if (!IsDone && IsOver())
		{
			IsDone = true;
		}
		if (_anchor != null)
		{
			ThisTransform.position = _anchor.position;
		}
		if (_followTransform && _anchor != null)
		{
			EW2U4Xf.SetForward(ThisTransform, EW2U4Xf.Forward(_anchor));
		}
	}

	public void ForceRemove()
	{
		base.enabled = false;
		_anchor = null;
		OnOver = null;
		Object.Destroy(base.gameObject, 0f);
	}

	private void OnDestroy()
	{
		OnOver = null;
	}
}
