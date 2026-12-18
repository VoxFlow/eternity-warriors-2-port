using System.Collections;
using UnityEngine;

public class EnemyBossDragon : ActionController
{
	protected EW_FLY_STATE _currentFlyState;

	protected EW_ENEMY_STATE_STAGE _bossState;

	private bool _isCanSpawnCrystal = true;

	private bool _isBossStageChanging;

	protected Shield _shield;

	private Collider _collider;

	public EW_ENEMY_STATE_STAGE BossState
	{
		get
		{
			return _bossState;
		}
		set
		{
			_bossState = value;
		}
	}

	public Shield MagicShield
	{
		get
		{
			return _shield;
		}
	}

	protected override void Start()
	{
		_charController.enabled = false;
		base.Start();
		_collider = GetComponent<BoxCollider>();
		_shield = this.GetComponentInChildrenU4<Shield>();
		GameObject[] array = GameObject.FindGameObjectsWithTag("LootPorts");
		if (array.Length > 0)
		{
			for (int i = 0; i < _lootTrigger._lootFireAnchors.Length; i++)
			{
				_lootTrigger._lootFireAnchors[i]._anchorPos = array[i].transform;
			}
		}
	}

	protected override void ChangeState(EW_STATE_LIST Function)
	{
		switch (Function)
		{
		case EW_STATE_LIST.STATE_IDLE:
			StartCoroutine(STATE_IDLE());
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			StartCoroutine(STATE_ATTACK());
			break;
		case EW_STATE_LIST.STATE_RUN:
			StartCoroutine(STATE_RUN());
			break;
		case EW_STATE_LIST.STATE_SKILL:
			StartCoroutine(STATE_SKILL());
			break;
		case EW_STATE_LIST.STATE_HURT:
			StartCoroutine(STATE_HURT());
			break;
		case EW_STATE_LIST.STATE_DIE:
			StartCoroutine(STATE_DIE());
			break;
		case EW_STATE_LIST.STATE_BORN:
			StartCoroutine(STATE_BORN());
			break;
		case EW_STATE_LIST.STATE_THREADHOLD:
			StartCoroutine(STATE_THREADHOLD());
			break;
		case EW_STATE_LIST.STATE_DESTORY:
			StartCoroutine(STATE_DESTORY());
			break;
		case EW_STATE_LIST.STATE_STAND:
			StartCoroutine(STATE_STAND());
			break;
		case EW_STATE_LIST.STATE_DEFENCE:
			StartCoroutine(STATE_DEFENCE());
			break;
		case EW_STATE_LIST.STATE_PROVOCATE:
			StartCoroutine(STATE_PROVOCATE());
			break;
		case EW_STATE_LIST.STATE_FLY:
			StartCoroutine(STATE_FLY());
			break;
		case EW_STATE_LIST.STATE_TIRED:
			StartCoroutine(STATE_TIRED());
			break;
		case EW_STATE_LIST.STATE_CUTSCENE:
			StartCoroutine(STATE_CUTSCENE());
			break;
		default:
			Debug.LogError("miss state function");
			StartCoroutine(STATE_IDLE());
			break;
		}
	}

	public override void HandleBorn()
	{
		base.HandleBorn();
		CombatController.Instance.OnRPCChangeCameraState(4, 2, "cameraFocus");
		BossState = EW_ENEMY_STATE_STAGE.STAGE_1;
		UpdateData();
	}

	public override void BornAniOver(int param)
	{
		_isBornOver = true;
		SetNextState(EW_STATE_LIST.STATE_PROVOCATE);
		Logger.logError(LOG_TYPE.Normal, "BornAniOver()");
		CombatController.Instance.OnRPCChangeCameraState(1, 2, null);
	}

	protected override IEnumerator STATE_RUN()
	{
		ClearActionSwitchFlag(0);
		SetActionSwitchFlag(16);
		_beHitType = EW_HIT_TYPE.NORMAL;
		_currentState = EW_STATE_LIST.STATE_RUN;
		_runSpeedScale = 1f;
		base.AniViewer.SetAniSpeed(_runSpeedScale);
		_currentRunState = EW_RUN_STATE.NORMAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		}
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		float eventTimeCounter = _buttonInterval;
		if (eventTimeCounter < 0f)
		{
			eventTimeCounter = 0f;
		}
		float timeCount = 0f;
		if ((bool)_AI)
		{
			_AI.EnterRun(ref timeCount);
		}
		while (_inState)
		{
			if (eventTimeCounter >= 0f)
			{
				eventTimeCounter -= Time.deltaTime;
				if (eventTimeCounter < 0f)
				{
					ResetAttackAndSkillCombo();
				}
			}
			if ((bool)_AI)
			{
				timeCount += Time.deltaTime;
				EW_RUN_STATE code = _AI.UpdateRun(ref timeCount);
				if (code != EW_RUN_STATE.NORMAL && code != _currentRunState && (int)code < _stateCode[rr].code.Length)
				{
					base.CurrentAniCodeIdx = (int)code;
					_currentRunState = code;
					base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
				}
			}
			UpdateRunSpeed();
			yield return null;
		}
		_runSpeedScale = 1f;
		ClearActionSwitchFlag(16);
		base.AniViewer.SetAniSpeed(_runSpeedScale);
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_FLY()
	{
		SetActionSwitchFlag(1);
		ClearActionSwitchFlag(29);
		_runSpeedScale = 1f;
		UpdateRunSpeed();
		_collider.enabled = true;
		_charController.enabled = true;
		_beHitType = EW_HIT_TYPE.NORMAL;
		_currentState = EW_STATE_LIST.STATE_FLY;
		_currentFlyState = EW_FLY_STATE.TAKE_OFF;
		bool isCanSpawnEnemies = true;
		int rr = (int)_currentState;
		ResetAttackAndSkillCombo();
		_moveSpeed = Vector3.zero;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		_isBossStageChanging = false;
		base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, base.FireRangeDamage);
		float deltaTime = 0f;
		while (_inState)
		{
			if ((bool)_AI)
			{
				deltaTime += Time.deltaTime;
				_AI.RotateToTarget(deltaTime);
				if (base.AniViewer.AllOver())
				{
					if (_currentFlyState == EW_FLY_STATE.TAKE_OFF)
					{
						_currentFlyState = EW_FLY_STATE.FLY_IDLE;
						base.CurrentAniCodeIdx = (int)_currentFlyState;
					}
					else if (_currentFlyState == EW_FLY_STATE.FLY_IDLE)
					{
						if (isCanSpawnEnemies)
						{
							CombatController.Instance.ChangeCameraState(EW_CAMERA_TYPE.NORMAL, 2, null);
							CombatController.Instance.ShowDragonMessage((int)BossState);
							CombatController.Instance.SpawnDragonWaveEnemys();
							isCanSpawnEnemies = false;
						}
						_currentFlyState = EW_FLY_STATE.FLY_IDLE;
						base.CurrentAniCodeIdx = (int)_currentFlyState;
					}
					else if (_currentFlyState == EW_FLY_STATE.LANDING)
					{
						base.CurrentAniCodeIdx = 2;
						_currentFlyState = EW_FLY_STATE.LANDED;
					}
					else if (_currentFlyState == EW_FLY_STATE.LANDED)
					{
						UpdateBossStage();
						CombatController.Instance.ShowDragonMessage((int)BossState);
						SetNextState(EW_STATE_LIST.STATE_PROVOCATE);
						_collider.enabled = true;
						_charController.enabled = true;
						break;
					}
					if (base.CurrentAniCodeIdx < _stateCode[rr].code.Length)
					{
						base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
					}
				}
			}
			yield return null;
		}
		ClearActionSwitchFlag(1);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, base.FireRangeDamage);
		ChangeState(_nextState);
	}

	protected void Land()
	{
		_currentFlyState = EW_FLY_STATE.LANDING;
	}

	protected IEnumerator STATE_TIRED()
	{
		ClearActionSwitchFlag(0);
		ClearActionSwitchFlag(1);
		_isBossStageChanging = false;
		_currentState = EW_STATE_LIST.STATE_TIRED;
		_beHitType = EW_HIT_TYPE.NORMAL;
		float oldThreshold = _threshold;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		_runSpeedScale = 0f;
		float timeCount = 0f;
		float ew2Window = Glu.EngineCompat.EW2FrameRate.Start;
		while (_inState)
		{
			// CD-033 v4.1 (review 2026-12-11 m2): halved once per shipped 30 fps frame, the first time on the entry frame as the original
			// (v4's Power(0.5) took the entry frame's dt and left the threshold sqrt(2) too high for the whole state)
			if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDueFrom(ref ew2Window)) _threshold *= 0.5f;
			if ((bool)_AI)
			{
				timeCount += Time.deltaTime;
			}
			yield return null;
		}
		_runSpeedScale = 1f;
		_threshold = oldThreshold;
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_CUTSCENE()
	{
		Debug.Log("run in STATE_CUTSCENE , current state = " + _currentState);
		SetActionSwitchFlag(1);
		_currentState = EW_STATE_LIST.STATE_CUTSCENE;
		_isBossStageChanging = false;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
		}
		base.CurrentAniCodeIdx++;
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		bool isSummonCrystaled = false;
		float time = 0f;
		while (_inState)
		{
			if (base.CurrentAniCodeIdx > 0)
			{
				time += Time.deltaTime;
			}
			if (time > 5f)
			{
				SetNextState(EW_STATE_LIST.STATE_PROVOCATE);
			}
			Debug.Log("run in STATE_CUTSCENE , running animation = " + base.AniViewer._currentAni);
			if (base.AniViewer.AllOver())
			{
				Debug.Log("run in STATE_CUTSCENE , ani over , running animation = " + base.AniViewer.ClipInfo.name);
				if (!isSummonCrystaled)
				{
					CombatController.Instance.ShowDragonMessage((int)BossState);
					CombatController.Instance.SpawnDragonCrystal();
					ShowShield(true);
					isSummonCrystaled = true;
				}
				base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
			}
			yield return null;
		}
		Debug.Log("end in STATE_CUTSCENE , current state = " + _currentState);
		ChangeState(_nextState);
	}

	public void ShowShield(bool isShow)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if (PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				SendRPC("OnRPCShowShield", RPCMode.All, isShow);
			}
			else
			{
				OnShowShield(isShow);
			}
		}
		else if (NetworkManager.Instance.IsMultiplayerEnabled)
		{
			SendRPC("OnRPCShowShield", RPCMode.All, isShow);
		}
		else
		{
			OnShowShield(isShow);
		}
	}

	public void OnShowShield(bool isShow)
	{
		if (isShow)
		{
			MagicShield.Show();
		}
		else
		{
			MagicShield.Hide();
		}
	}

	private void SetNextBossStage()
	{
		_bossState++;
		Debug.Log(string.Concat("_bossState = ", _bossState, ", current state = ", base.CurrentState));
		_isBossStageChanging = true;
		if (HasActionSwitchFlag(20) && base.IsMine)
		{
			SendRPC("OnRPCSetNextBossState", RPCMode.Others, _bossState);
		}
	}

	public void UpdateData()
	{
		if ((bool)_AI)
		{
			DragonAI dragonAI = (DragonAI)_AI;
			dragonAI.OverrideData(BossState);
		}
	}

	private void GoToNextBossStage()
	{
		UpdateBossStage();
	}

	public void UpdateBossStage()
	{
		if (_isBossStageChanging)
		{
			return;
		}
		SetNextBossStage();
		if (_bossState == EW_ENEMY_STATE_STAGE.FLY_1 || _bossState == EW_ENEMY_STATE_STAGE.FLY_2)
		{
			_isCanSpawnCrystal = true;
			SetNextState(EW_STATE_LIST.STATE_FLY);
			if (CombatController.Instance._crystalWallGroupCollide != null)
			{
				CombatController.Instance._crystalWallGroupCollide.SetActive(false);
			}
		}
		else if (BossState == EW_ENEMY_STATE_STAGE.STAGE_2 || BossState == EW_ENEMY_STATE_STAGE.STAGE_5)
		{
			if (_isCanSpawnCrystal)
			{
				StartDragonCrystalState();
				_isCanSpawnCrystal = false;
			}
			if (CombatController.Instance._crystalWallGroupCollide != null)
			{
				CombatController.Instance._crystalWallGroupCollide.SetActive(true);
			}
		}
		else if (_bossState == EW_ENEMY_STATE_STAGE.STAGE_4)
		{
			SetActionSwitchFlag(29);
		}
		else if (BossState == EW_ENEMY_STATE_STAGE.STAGE_3 || BossState == EW_ENEMY_STATE_STAGE.STAGE_6)
		{
			ClearActionSwitchFlag(1);
			CombatController.Instance.ShowDragonMessage((int)BossState);
			SetNextState(EW_STATE_LIST.STATE_TIRED);
			if (MagicShield != null)
			{
				ShowShield(false);
			}
		}
		else if (_bossState == EW_ENEMY_STATE_STAGE.STAGE_7)
		{
			SetActionSwitchFlag(30);
		}
		UpdateData();
	}

	public override void DamageFromWho(float damage, ActionController ac)
	{
		if (base.IsMine && ac.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			PlayerWarrior playerWarrior = ac as PlayerWarrior;
			_damageFromPlayer[playerWarrior._NID] += GetFinalDamage(damage);
		}
	}

	protected override void HandleDie()
	{
		base.HandleDie();
		if (base.IsMine && CombatController.Instance != null)
		{
			float damagePercentFromPlayer = GetDamagePercentFromPlayer(0);
			CombatController.Instance.DamagePercentFromPlayer[0] = damagePercentFromPlayer;
			CombatController.Instance.DamagePercentFromPlayer[1] = 1f - damagePercentFromPlayer;
			CombatController.Instance.SendDragonDamagePercentToClient();
			CombatController.Instance.ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus_crystal");
		}
	}

	private float GetFinalDamage(float changeValue)
	{
		if ((bool)_AI)
		{
			float num = changeValue;
			int num2 = (int)BossState;
			int num3 = CombatController.Instance.GetDragonData().DragonDamagePercent.Length;
			if (num2 >= num3)
			{
				num2 = num3 - 1;
			}
			float num4 = CombatController.Instance.GetDragonData().DragonDamagePercent[num2];
			changeValue *= num4;
			if (!CheatManager._disableHitInfo)
			{
				Debug.Log("dragon damege:" + num + " stageIndex:" + num2 + " percent:" + num4 + " finalDamage:" + changeValue);
			}
		}
		return changeValue;
	}

	public void StartDragonCrystalState()
	{
		SetActionSwitchFlag(1);
		CombatController.Instance.ChangeCameraState(EW_CAMERA_TYPE.FOCUS_OBJ, 2, "cameraFocus_crystal");
		CameraController.Inst().Is3rdRoleCameraEnabled = false;
		if ((bool)CombatController.Instance._crystalWallGroupCollide)
		{
			CombatController.Instance._crystalWallGroupCollide.SetActive(true);
		}
		SetNextState(EW_STATE_LIST.STATE_CUTSCENE);
	}

	public override void ReduceHp(float changeValue, string killer, bool isCriticalHit, EW_HIT_DOT_TYPE_SET ehdt)
	{
		if (!HasActionSwitchFlag(1) && !HasActionSwitchFlag(0))
		{
			changeValue = GetFinalDamage(changeValue);
			base.ReduceHp(changeValue, killer, isCriticalHit, ehdt);
			if ((bool)_AI)
			{
				DragonAI dragonAI = (DragonAI)_AI;
				dragonAI.ContinuousHurtCount++;
				dragonAI.UpdateBossStageState();
			}
		}
	}

	protected override IEnumerator STATE_PROVOCATE()
	{
		_currentState = EW_STATE_LIST.STATE_PROVOCATE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_isBossStageChanging = false;
		_inState = true;
		while (_inState)
		{
			if (base.AniViewer.AllOver())
			{
				SetNextState(EW_STATE_LIST.STATE_RUN);
			}
			yield return null;
		}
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
		if ((bool)_AI)
		{
			_AI.OnEnterState(EW_STATE_LIST.STATE_HURT);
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
					EW_STATE_LIST nextState = _AI.GetNextState(EW_STATE_LIST.STATE_HURT, _isHitPlayer);
					SetNextState(nextState);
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
		if ((bool)_AI)
		{
			_AI.OnLeaveState(EW_STATE_LIST.STATE_HURT);
		}
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, base.HurtAniOver);
		if (_nextState != EW_STATE_LIST.STATE_RUN && _nextState != EW_STATE_LIST.STATE_STAND)
		{
			_moveSpeed = Vector3.zero;
		}
		ChangeState(_nextState);
	}

	public new void SendRPC(string methodName, RPCMode mode, params object[] args)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			SendRPC(base.name, GetComponent<ActionController>().GetType().FullName, methodName, mode, args);
		}
		else
		{
			base.SendRPC(methodName, mode, args);
		}
	}
}
