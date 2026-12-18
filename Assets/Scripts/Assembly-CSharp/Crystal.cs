using System.Collections;
using UnityEngine;

public class Crystal : ActionController
{
	private LineRenderer _lineEffect;

	private Transform _centerNode;

	private Transform _lineToTargetTransfrom;

	private EnemyBossDragon bossDragon;

	private AudioSource audioSource;

	protected override void Start()
	{
		base.Start();
		_lineEffect = GetComponent<LineRenderer>();
	}

	public override void Spawn(AttributeList abl, string id)
	{
		base.Spawn(abl, id);
		SetActionSwitchFlag(8);
		_dotTransform = thisTransform;
		GameObject gameObject = GameObject.FindGameObjectWithTag("dragon");
		bossDragon = gameObject.GetComponentInChildrenU4<EnemyBossDragon>();
		_lineToTargetTransfrom = Utils.GetNode("node_breast", gameObject).transform;
		_centerNode = Utils.GetNode("Dragon_crystal_center", thisObject).transform;
		_lineEffect.enabled = false;
	}

	public override void BornAniOver(int param)
	{
		SetNextState(EW_STATE_LIST.STATE_IDLE);
		_isBornOver = true;
		_lineEffect.enabled = true;
		audioSource = SoundManager.Instance.PlaySoundEffect("crystal_idle", true);
	}

	private void LateUpdate()
	{
		if ((bool)_lineEffect && (bool)_lineToTargetTransfrom)
		{
			_lineEffect.SetPosition(0, _lineToTargetTransfrom.position);
			_lineEffect.SetPosition(1, _centerNode.position);
		}
	}

	protected override void HandleDie()
	{
		base.HandleDie();
		if ((bool)audioSource)
		{
			audioSource.Stop();
			audioSource.clip = null;
			audioSource = null;
		}
	}

	protected override IEnumerator STATE_IDLE()
	{
		ClearActionSwitchFlag(0);
		_currentState = EW_STATE_LIST.STATE_IDLE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			if (PGSNetworkManager.UsingPGS)
			{
				if (base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !HasActionSwitchFlag(19) || PGSNetworkManager.Instance.IsServer)
				{
					base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true);
				}
			}
			else if (base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !HasActionSwitchFlag(19) || NetworkManager.Instance._isServer)
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true);
			}
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		_runSpeedScale = 0f;
		float timeCount = 0f;
		if ((bool)_AI)
		{
			_AI.EnterIdle(ref timeCount);
			ButtonAction(false, ButtonInput.BUTTONID.MAX);
		}
		while (_inState)
		{
			if ((bool)_AI)
			{
				_AI.UpdateIdle(ref timeCount);
				timeCount += Time.deltaTime;
			}
			yield return null;
		}
		_runSpeedScale = 1f;
		ChangeState(_nextState);
	}

	protected override IEnumerator STATE_HURT()
	{
		_currentState = EW_STATE_LIST.STATE_HURT;
		int rr = (int)_currentState;
		ResetAttackCombo();
		float speedUp = 0f;
		float speedBack = 0f;
		_hurtAniOver = false;
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, base.HurtAniOver);
		Vector3 speedDirection = Vector3.zero;
		if (_hurtBase != null)
		{
			if (_hurtBase.AttackHitInfo.BeHitType != EW_HIT_TYPE.NORMAL && _hurtBase.AttackHitInfo.BeHitType != EW_HIT_TYPE.FORCE_HURT)
			{
				_hurtBase.AttackHitInfo.BeHitType = EW_HIT_TYPE.FORCE_HURT;
			}
			_hurtBase.CountHit(Mass, ref speedDirection, ref speedUp, ref speedBack, ref _currentAniCodeIdx, ref _threshold);
			base.AniViewer.OnChangeState(_stateCode[rr].code[_currentAniCodeIdx]);
			_nextState = EW_STATE_LIST.STATE_THREADHOLD;
			_inState = true;
		}
		else
		{
			_nextState = EW_STATE_LIST.STATE_IDLE;
		}
		float orgY = thisTransform.position.y;
		if (_beHitType == EW_HIT_TYPE.FORCE_HURT || _beHitType == EW_HIT_TYPE.FORCE_KNOCK)
		{
			_beHitType = EW_HIT_TYPE.NORMAL;
		}
		while (_inState)
		{
			if (base.AniViewer.AllOver())
			{
				_hurtAniOver = true;
			}
			if (_hurtAniOver && speedBack <= 0f && _charController.isGrounded())
			{
				if (!base.IsAlive)
				{
					SetNextState(EW_STATE_LIST.STATE_DIE);
				}
				else if ((bool)_AI)
				{
					if (!SetNextState(_AI.GetNextState(EW_STATE_LIST.STATE_HURT, _isHitPlayer)))
					{
					}
				}
				else
				{
					ConsiderNextState(EW_STATE_LIST.STATE_IDLE, true);
				}
			}
			if (orgY - thisTransform.position.y > 50f)
			{
				SetNextState(EW_STATE_LIST.STATE_DESTORY);
			}
			yield return null;
		}
		ClearActionSwitchFlag(0);
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(7);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, base.HurtAniOver);
		if (_nextState != EW_STATE_LIST.STATE_RUN && _nextState != EW_STATE_LIST.STATE_STAND)
		{
			_moveSpeed = Vector3.zero;
		}
		ChangeState(_nextState);
	}

	public override void ReduceHp(float changeValue, string killer, bool isCriticalHit, EW_HIT_DOT_TYPE_SET ehdt)
	{
		if ((bool)_AI && (bool)bossDragon.AI_NPC && (bool)_AI.TargetActor)
		{
			bossDragon.AI_NPC.SetThreat(changeValue, _AI.TargetActor);
		}
		base.ReduceHp(changeValue, killer, isCriticalHit, ehdt);
	}
}
