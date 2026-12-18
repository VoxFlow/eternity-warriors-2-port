using System;
using System.Collections;
using UnityEngine;

public class Mechanism : ActionController
{
	public enum MechanismType
	{
		TRAP = 0,
		CURE = 1,
		DESTORYABLE_DISAPPEARED = 2,
		DESTORYABLE_STAY = 3,
		RANDOM_BUFF = 4
	}

	private Trigger _trigger;

	public MechanismType MType;

	public string _hitSound;

	public string _destoryedSound;

	public GameObject _consistentEffect;

	private bool _consistentEffectIsPlay;

	private int _ppConsistentPid = -1;

	public GameObject _lightingEnabledModel;

	public FrameAnimation _frameAnimation;

	public Mechanism referenceMechanism;

	public Action ActiveRefMechanism;

	public GameObject[] MightUnseenObjects;

	public bool _isAttackEnabled;

	public Trigger M_Trigger
	{
		get
		{
			return _trigger;
		}
	}

	protected override void Awake()
	{
		thisTransform = base.transform;
		thisObject = base.gameObject;
		_isAttackEnabled = true;
		if (_bodyRender != null && _bodyMaterial != null)
		{
			_bodyRender.material = _bodyMaterial;
		}
		base.AniViewer = this.GetComponentInChildrenU4<AnimationViewer>();
		if (base.AniViewer != null)
		{
			base.AniViewer._owner = this;
		}
		base.ObjectType = EW_OBJECT_TYPE.OBJ_MECHANISM;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_attackNodeTransform = Utils.GetNode("attack_offset", thisObject).transform;
		_attackColliLayer = EW_CONST.LAYER_ENEMY_WEAPON;
		_attackNoneLayer = EW_CONST.LAYER_NONE;
		_currentWeapon = new ArrayList();
		_lootTrigger = thisObject.GetComponent<LootTrigger>();
		_trigger = base.transform.parent.GetComponent<Trigger>();
		if ((bool)_trigger)
		{
			if (_trigger.Type != Trigger.TYPE.MECHANISM_DESTROYABLE)
			{
				SetActionSwitchFlag(0);
			}
			else
			{
				SetActionSwitchFlag(8);
			}
		}
		SetActionSwitchFlag(15);
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(22);
		_AI = (MechanismAI)_AI;
		for (int i = 0; i < _dotID.Length; i++)
		{
			_dotID[i] = -1;
		}
		_charInfo = new CharInfo();
	}

	protected override void Start()
	{
		base.Start();
		AttributeList attributeList = ScriptableObject.CreateInstance<AttributeList>();
		attributeList.name = "AttributeList_Mechanism";
		if (_id.Length == 0)
		{
			_id = base.gameObject.name;
		}
		else if (_trigger.Type == Trigger.TYPE.MECHANISM_DESTROYABLE && GameManager.Instance != null)
		{
			EnemyData data = GameManager.Instance.EnemyDataManager[_id];
			attributeList.setData(data);
		}
		if (_trigger.AttributeListOverride != null)
		{
			for (int i = 0; i < _trigger.AttributeListOverride._equipAttributes.Length; i++)
			{
				EW_HIT_PARAMS hitParames = _trigger.AttributeListOverride._equipAttributes[i].HitParames;
				if (hitParames == EW_HIT_PARAMS.CURE_POINT)
				{
					attributeList._attribute[(int)hitParames] = _trigger.AttributeListOverride._equipAttributes[i].HitValues;
					break;
				}
			}
		}
		attributeList._attribute[0] = 1f;
		if (attributeList._attribute[0] < 0.01f)
		{
			attributeList._attribute[0] = 1f;
		}
		Spawn(attributeList, _id);
		if (_trigger.Type == Trigger.TYPE.MECHANISM_AUTO_ACTIVE)
		{
			((MechanismAI)_AI)._isAttackAutoLoop = true;
		}
		DeactiveNoLightingModel();
		if ((bool)referenceMechanism)
		{
			ActiveRefMechanism = (Action)Delegate.Combine(ActiveRefMechanism, new Action(referenceMechanism.OnActiveRefMechanism));
			referenceMechanism.OnSleepRefMechanism();
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if ((bool)referenceMechanism)
		{
			ActiveRefMechanism = null;
		}
		ActiveRefMechanism = null;
	}

	public void DeactiveNoLightingModel()
	{
		if ((bool)_lightingEnabledModel)
		{
			if ((bool)base.AniViewer)
			{
				base.AniViewer.gameObject.SetActive(false);
			}
			if ((bool)_frameAnimation)
			{
				_frameAnimation.gameObject.SetActive(true);
			}
		}
		StopAllCoroutines();
		ChangeState(EW_STATE_LIST.STATE_IDLE);
	}

	public void EnabledLightingMeshRenderObjs()
	{
		if ((bool)_lightingEnabledModel)
		{
			_lightingEnabledModel.SetActive(true);
		}
	}

	public override void EquitWeaponAndArmorData()
	{
		int num = 0;
		for (num = 0; num < 10; num++)
		{
			if (!(_equip[num] != null) || !(_equiptInstance[num] != null) || !_equiptInstance[num].activeInHierarchy)
			{
				continue;
			}
			if (_equip[num].ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK)
			{
				float baseValue = 0f;
				Attacker attacker = _equip[num] as Attacker;
				attacker._attributeList = _trigger.AttributeListOverride;
				attacker._hitObject.layer = _attackNoneLayer;
				attacker.AddToTarget(ref _hit_params, ref baseValue);
				if (attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_MAIN && attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_SECONDARY)
				{
					attacker.BaseValue = (_currentWeapon[0] as Attacker).BaseValue / 4f;
					_charInfo._damagePerHit = attacker.BaseValue;
				}
			}
			else if (_equip[num].ObjectType == EW_OBJECT_TYPE.OBJ_ARMOR)
			{
				Defender defender = _equip[num] as Defender;
				defender.AddToTarget(ref _hit_params, ref _baseDefence);
			}
		}
	}

	public override void Spawn(AttributeList abl, string id)
	{
		_attributeList = abl;
		Array.Copy(_attributeList._attribute, _hit_params, _hit_params.Length);
		EquitWeaponAndArmorData();
		ResetData();
		_id = id;
		if (_needBorn)
		{
			ChangeState(EW_STATE_LIST.STATE_BORN);
		}
		else
		{
			ChangeState(EW_STATE_LIST.STATE_IDLE);
		}
		if ((bool)_AI)
		{
			_targetTransform = _AI.TargetTransform;
			_currentAttackIdx = 0;
			_AI.ConnectFuntion(ref _AI.KeyPress, ButtonAction);
			_AI._owner = this;
			_AI.InitAttackModule(ref _allAttack);
		}
		GameObject[] mightUnseenObjects = MightUnseenObjects;
		foreach (GameObject gameObject in mightUnseenObjects)
		{
			gameObject.GetComponent<Renderer>().enabled = false;
		}
		_isSpawned = true;
	}

	public void OnActive()
	{
		if (_currentState == EW_STATE_LIST.STATE_IDLE)
		{
			SetNextState(EW_STATE_LIST.STATE_ATTACK);
		}
		if (_trigger.Type == Trigger.TYPE.MECHANISM_ONCE_AUTOLOOP || _trigger.Type == Trigger.TYPE.MECHANISM_LOOP)
		{
			((MechanismAI)_AI)._isAttackAutoLoop = true;
		}
	}

	public void OnDeactive()
	{
		if (_trigger.Type == Trigger.TYPE.MECHANISM_LOOP)
		{
			((MechanismAI)_AI)._isAttackAutoLoop = false;
		}
	}

	protected void AttackButtonAction(bool isPress, ButtonInput.BUTTONID buttonId)
	{
		if (!isPress)
		{
			SetNextState(EW_STATE_LIST.STATE_IDLE);
		}
	}

	public override void ButtonAction(bool isPress, ButtonInput.BUTTONID buttonId)
	{
		switch (buttonId)
		{
		case ButtonInput.BUTTONID.ATTACK:
			_attackIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.MAX:
			_attackIsPress = isPress;
			break;
		}
		switch (_currentState)
		{
		case EW_STATE_LIST.STATE_IDLE:
			if (_attackIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_ATTACK);
			}
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			if (!_attackIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			break;
		}
		_actionKeyIsPress = _attackIsPress;
	}

	protected override IEnumerator STATE_ATTACK()
	{
		if (CombatController.Instance != null && CombatController.Instance.IsArenaLevel())
		{
			_isAttackEnabled = CombatController.Instance.IsArenaBattleStart;
		}
		if (!_isAttackEnabled)
		{
			_nextState = EW_STATE_LIST.STATE_IDLE;
			ChangeState(_nextState);
			yield break;
		}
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
		float timeCount = 0f;
		while (_inState)
		{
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

	public override void DestoryObject()
	{
		_inState = false;
		if (MType == MechanismType.DESTORYABLE_DISAPPEARED && base.AniViewer != null)
		{
			base.AniViewer.gameObject.SetActive(false);
		}
		if ((bool)ParticleManager.Instance && (bool)_consistentEffect)
		{
			ParticleManager.Instance.StopParticle(_ppConsistentPid, 0.01f);
		}
		base.DestoryObject();
		_consistentEffect = null;
	}

	protected override void AttackStart(int param)
	{
		base.AttackStart(param);
		if (_hitSound.Length > 0 && (bool)SoundManager.Instance)
		{
			SoundManager.Instance.PlaySoundEffect(_hitSound, thisTransform.position);
		}
		if (_allAttack[0] != null && _allAttack[0]._bulletInfo.Length > 0)
		{
			FireBullet(0, EW_ANI_EVENT_TYPE.FIRE_BULLET, _allAttack[0]._bulletInfo[0]);
		}
	}

	protected override void AttackEnd(int param)
	{
		base.AttackEnd(param);
		if (_trigger.Type == Trigger.TYPE.MECHANISM_LOOP)
		{
			_trigger.IsTriggerEnabled = true;
		}
	}

	public void OnSleep()
	{
		ParticleManager.Instance.StopParticle(_ppConsistentPid, 1f);
	}

	protected override void HandleDie()
	{
		if (_destoryedSound.Length > 0)
		{
			SoundManager.Instance.PlaySoundEffect(_destoryedSound, thisTransform.position);
		}
		base.HandleDie();
		if ((bool)_lightingEnabledModel)
		{
			_lightingEnabledModel.SetActive(false);
			base.AniViewer.gameObject.SetActive(true);
			_lightingEnabledModel = null;
		}
		if (_type.Equals("chest"))
		{
			TutorialManager.Instance.OnDestroyChest();
			CombatController.Instance.BoxIsOpen = true;
		}
		if ((bool)referenceMechanism)
		{
			ActiveRefMechanism();
		}
	}

	public void OnActiveRefMechanism()
	{
		StartCoroutine(DoActiveRefMechanism());
	}

	public IEnumerator DoActiveRefMechanism()
	{
		yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		ClearActionSwitchFlag(0);
	}

	public void OnSleepRefMechanism()
	{
		SetActionSwitchFlag(0);
	}

	protected override IEnumerator STATE_IDLE()
	{
		_currentState = EW_STATE_LIST.STATE_IDLE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		GameObject[] mightUnseenObjects = MightUnseenObjects;
		foreach (GameObject obj in mightUnseenObjects)
		{
			obj.GetComponent<Renderer>().enabled = false;
		}
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			if (PGSNetworkManager.UsingPGS)
			{
				if (base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !HasActionSwitchFlag(19) || PGSNetworkManager.Instance.IsServer)
				{
					base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
				}
			}
			else if (base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !HasActionSwitchFlag(19) || NetworkManager.Instance._isServer)
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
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
			if ((bool)_consistentEffect && !_consistentEffectIsPlay && ParticleManager.Instance != null)
			{
				Vector3 pos = thisTransform.position;
				ParticleManager.Instance.InitPlayer(_consistentEffect, -1f, ref pos, out _ppConsistentPid);
				ParticleManager.Instance.PlayDirectly(_ppConsistentPid);
				_consistentEffectIsPlay = true;
			}
			yield return null;
		}
		_runSpeedScale = 1f;
		ChangeState(_nextState);
	}
}
