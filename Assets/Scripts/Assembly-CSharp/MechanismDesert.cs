using System.Collections;
using UnityEngine;

public class MechanismDesert : Mechanism
{
	public GameObject _idleParticle;

	public GameObject _attackParticle;

	public Transform _idleParticleAnchor;

	public Transform _attackParticleAnchor;

	public float _timeToShowAttackPP = 1.5f;

	private ParticlePlayer _idleParticlePP;

	private ParticlePlayer _attackParticlePP;

	protected override void Awake()
	{
		base.Awake();
		GameObject gameObject = Object.Instantiate(_idleParticle, _idleParticleAnchor.position, Quaternion.identity) as GameObject;
		_idleParticlePP = gameObject.GetComponent<ParticlePlayer>();
		_idleParticlePP.Init(-1f, null, -1, null, _idleParticleAnchor);
		_idleParticlePP._dontDestroyWhenDone = true;
		gameObject = Object.Instantiate(_attackParticle, _attackParticleAnchor.position, Quaternion.identity) as GameObject;
		_attackParticlePP = gameObject.GetComponent<ParticlePlayer>();
		_attackParticlePP.Init(-1f, null, -1, null, _attackParticleAnchor);
		_idleParticlePP._dontDestroyWhenDone = true;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (_attackParticlePP != null)
		{
			Object.Destroy(_attackParticlePP.gameObject, 0f);
			_attackParticlePP = null;
		}
		if (_idleParticlePP != null)
		{
			Object.Destroy(_idleParticlePP.gameObject, 0f);
			_idleParticlePP = null;
		}
	}

	protected override IEnumerator STATE_ATTACK()
	{
		_hit_params[17] = 1f;
		GameObject[] mightUnseenObjects = MightUnseenObjects;
		foreach (GameObject obj in mightUnseenObjects)
		{
			obj.GetComponent<Renderer>().enabled = true;
		}
		_currentState = EW_STATE_LIST.STATE_ATTACK;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
		_allAttack[_currentAttackIdx].InitStateAni(ref _stateCode, ref _aniViewer);
		_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, base.AttackAniOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsStart, AttackStart);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsEnd, AttackEnd);
		}
		SetActionSwitchFlag(5);
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		AttackStart(0);
		_idleParticlePP.RePlay();
		float timeCount = 0f;
		float timeToPlayAttack = _timeToShowAttackPP;
		while (_inState)
		{
			if (timeToPlayAttack > 0f)
			{
				timeToPlayAttack -= Time.deltaTime;
				if (timeToPlayAttack <= 0f)
				{
					_attackParticlePP.RePlay();
				}
			}
			if ((bool)_AI)
			{
				if (!base.InAttack)
				{
					AttackStart(0);
				}
				timeCount += Time.deltaTime;
				_AI.UpdateAttack(ref timeCount, Time.deltaTime);
			}
			yield return null;
		}
		_attackIsPress = false;
		ClearActionSwitchFlag(5);
		ClearActionSwitchFlag(16);
		if ((bool)base.AniViewer)
		{
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, base.AttackAniOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsEnd, AttackEnd);
		}
		AttackEnd(0);
		ChangeState(_nextState);
	}
}
