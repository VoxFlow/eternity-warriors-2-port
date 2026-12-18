using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionController : IObjectEW
{
	protected float[] _damageFromPlayer = new float[4];

	protected bool _isSupportXRay;

	protected bool _isPlayerSelf;

	private Vector3 _stickDirection;

	protected string _killer;

	public Color _rimColor;

	public Color _customColor;

	public int _damageSet;

	public CharInfo _charInfo;

	protected Vector3 _orginalScale;

	public string[] _nodeArrayName;

	[HideInInspector]
	protected Transform[] _nodeArray;

	protected Transform _orgTransform;

	protected EW_WEAPON_TYPE _changeWeaponType;

	public bool _isInSuperNamekianMode;

	public bool _useDual;

	[HideInInspector]
	public GameObject _model;

	[HideInInspector]
	protected Transform _modelInstance;

	[HideInInspector]
	public Transform _modelNode;

	protected int _bulletRandSeed;

	public float _buttonInterval = 0.2f;

	protected float _buttonIntervalMax = 0.2f;

	protected bool _inGameTimeScale;

	protected BladeSlide[] _weaponTrail;

	protected PawSlide[] _pawTrail;

	protected bool _drop;

	protected bool _expIsAdd;

	public string _id;

	public string _type;

	private MonsterName _monsterName;

	private EZBloodBar _bloodBar;

	protected Arrow _arrow;

	protected float[] _hit_params;

	protected float[] _hit_params_add;

	protected float _baseDefence;

	public bool _canBlockHitBack;

	protected int[] _dotID = new int[EW_CONST.EW_HIT_DOT_SET.Length];

	protected Vector3 _moveSpeed;

	protected float _hitPoint = 100f;

	protected float _dangerousHP;

	protected float _powerPoint = 100f;

	protected float _staminaPoint = 100f;

	private float _staminaRecoverTimeInterval;

	public bool _canAccetInput;

	private Transform lightPos;

	public AttributeList _attributeList;

	public GameObject _helm;

	public GameObject _shoulder;

	public GameObject _breast;

	public GameObject _arm;

	public GameObject _leg;

	public GameObject _weapon11;

	public GameObject _weapon12;

	public GameObject _weapon21;

	public GameObject _weapon22;

	public GameObject _weaponSp;

	public bool _needBorn;

	public GameObject _bornEffect;

	public bool _noHurtAction;

	protected bool _attackIsPress;

	protected bool _defenseIsPress;

	protected bool _specialIsPress;

	protected bool _dodgeIsPress;

	protected bool _skillIsPress;

	protected bool _skillPressCache;

	protected bool _attackPressCache;

	protected bool _chargeIsPress;

	protected bool _actionKeyIsPress;

	protected bool _directionKeyIsPress;

	protected bool _attackCanSwitch;

	protected bool _hurtAniOver;

	protected int _attackLayer;

	protected int _attackColliLayer;

	protected int _attackNoneLayer;

	protected EW_HIT_TYPE _skillHitType;

	protected int _currentAniCodeIdx;

	protected GameObject[] _equiptInstance = new GameObject[10];

	protected IObjectEW[] _equip = new IObjectEW[10];

	protected int _currentWeaponSet;

	public ArrayList _currentWeapon;

	protected bool _inAttack;

	protected int _currentAttackIdx;

	protected bool _lockStateChange;

	protected ActionController[] _hitBackList = new ActionController[10];

	protected int _attackID;

	protected EW_HIT_TYPE _beHitType;

	[HideInInspector]
	public bool _isHitPlayer;

	protected int _hurtID;

	protected float _threshold;

	public float _thresholdMax;

	public float _chargeThresHoldMax;

	public bool _isSubChargeThreshold;

	protected EW_STATE_LIST _nextState;

	protected int _actionSwitchFlag;

	protected bool _inState;

	protected EW_STATE_LIST _currentState = EW_STATE_LIST.STATE_IDLE;

	public EW_State_code[] _stateCode = new EW_State_code[26];

	private SkillBase[] _allSkill;

	protected AttackBase[] _allAttack;

	protected float _godTime;

	protected float _reviveTime;

	protected HurtBase _hurtBase;

	protected AI _AI;

	private StateBase _stateBaseAni;

	protected DefenseBase _defenseBase;

	protected DashBase _dashBase;

	protected ReviveBase _reviveBase;

	protected ChargeBase _chargeBase;

	protected Gangnum _gangnum;

	protected EW_RUN_STATE _currentRunState;

	protected float _runSpeedScale = 1f;

	protected float _animationSpeedScale = 1f;

	private float _inWebTime;

	protected Transform _targetTransform;

	protected float _attackOffset;

	protected Transform _attackNodeTransform;

	public Action<GameObject> DeadNotification;

	public CharController _charController;

	protected float _beHitPower;

	protected LootTrigger _lootTrigger;

	public Transform _shadow;

	public bool _useRayCastShadow;

	public float _freezeSpeedPercent;

	public float _freezeAniPercent;

	[Anchor]
	public Transform _dotTransform;

	protected bool _isInitalized;

	protected bool _isBornOver;

	[NonSerialized]
	public List<BufferEffect> _selfBufferEffect;

	public Vector3 _gravity = Physics.gravity;

	protected float _avatar_buff_damange_scale;

	public Transform _bulletHitPoint;

	private bool _isElite;

	private bool _isUseNormalTex;

	protected bool _isSpawned;

	protected float _specialEquipDamageScale;

	protected float _specialEquipDefenseScale;

	private Vector3 _shadowPosition = new Vector3(0f, 100f, 0f);

	private bool _canMoveInskill;

	public bool IsPlayerSelf
	{
		get
		{
			return _isPlayerSelf;
		}
		set
		{
			_isPlayerSelf = value;
		}
	}

	public string Killer
	{
		get
		{
			return _killer;
		}
		set
		{
			_killer = value;
		}
	}

	public bool IsAlive
	{
		get
		{
			return HitPoint >= 0.01f;
		}
	}

	public int BulletRandSeed
	{
		get
		{
			return _bulletRandSeed;
		}
		set
		{
			_bulletRandSeed = value;
		}
	}

	public float[] Hit_Params
	{
		get
		{
			return _hit_params;
		}
	}

	public float[] Hit_Params_add
	{
		get
		{
			return _hit_params_add;
		}
	}

	public bool IsFullHP
	{
		get
		{
			return HitPoint >= _hit_params[0];
		}
	}

	public bool IsInDanger
	{
		get
		{
			return HitPoint < _dangerousHP;
		}
	}

	public float FullHpValue
	{
		get
		{
			if (_hit_params == null)
			{
				return 0f;
			}
			return _hit_params[0];
		}
		set
		{
			_hit_params[0] = value;
		}
	}

	public float FullMpValue
	{
		get
		{
			return _hit_params[18];
		}
	}

	public virtual float HitPoint
	{
		get
		{
			return _hitPoint;
		}
		set
		{
			_hitPoint = value;
			if (_bloodBar != null)
			{
				_bloodBar.ChangeValue(_hitPoint / _hit_params[0]);
				Logger.log(LOG_TYPE.NetworkDebug, "+++ bloodbar = " + _hitPoint);
			}
		}
	}

	public virtual float PowerPoint
	{
		get
		{
			return _powerPoint;
		}
		set
		{
			_powerPoint = value;
		}
	}

	public bool IsPowerPointFull
	{
		get
		{
			return _powerPoint == _hit_params[0];
		}
	}

	public virtual float StaminaPoint
	{
		get
		{
			return _staminaPoint;
		}
		set
		{
			_staminaPoint = value;
		}
	}

	public bool DefenseIsPress
	{
		get
		{
			return _defenseIsPress;
		}
		set
		{
			_defenseIsPress = value;
		}
	}

	public bool ChargeIsPress
	{
		get
		{
			return _chargeIsPress;
		}
	}

	public EW_HIT_TYPE SkillHitType
	{
		get
		{
			return _skillHitType;
		}
		set
		{
			_skillHitType = value;
		}
	}

	public int CurrentAniCodeIdx
	{
		get
		{
			return _currentAniCodeIdx;
		}
		set
		{
			_currentAniCodeIdx = value;
		}
	}

	public bool AttackCanSwitch
	{
		get
		{
			return _attackCanSwitch;
		}
		set
		{
			_attackCanSwitch = value;
			if (!_attackCanSwitch)
			{
				SetActionSwitchFlag(16);
			}
			else
			{
				ClearActionSwitchFlag(16);
			}
			UpdateRotation();
		}
	}

	public IObjectEW[] AllEquipments
	{
		get
		{
			return _equip;
		}
	}

	public bool InAttack
	{
		get
		{
			return _inAttack;
		}
		set
		{
			_inAttack = value;
		}
	}

	public EW_HIT_TYPE BeHitType
	{
		get
		{
			return _beHitType;
		}
		set
		{
			_beHitType = value;
		}
	}

	public short DefenseStep
	{
		get
		{
			return (short)_defenseBase.DefenseStep;
		}
		set
		{
			_defenseBase.ChangeStep((EW_DEFENCE_ACTION)value);
		}
	}

	public int AttackID
	{
		get
		{
			return _attackID;
		}
		set
		{
			EW_CONST.ATTACK_ID++;
			_attackID = EW_CONST.ATTACK_ID;
		}
	}

	public int ActionSwitchFlag
	{
		get
		{
			return _actionSwitchFlag;
		}
		set
		{
			_actionSwitchFlag = value;
		}
	}

	public short CurrentState
	{
		get
		{
			return (short)_currentState;
		}
		set
		{
			_currentState = (EW_STATE_LIST)value;
		}
	}

	public int CurrentAttackIdx
	{
		get
		{
			return _currentAttackIdx;
		}
		set
		{
			_currentAttackIdx = Mathf.Clamp(value, 0, _allAttack.Length);
		}
	}

	public AttackBase CurrentAttack
	{
		get
		{
			return _allAttack[_currentAttackIdx];
		}
	}

	public SkillBase CurrentAttackSkill
	{
		get
		{
			return _allSkill[0];
		}
	}

	public DefenseBase CurrentDefenseSkill
	{
		get
		{
			return _defenseBase;
		}
	}

	public ChargeBase CurrentChargeSkill
	{
		get
		{
			return _chargeBase;
		}
	}

	public AI AI_NPC
	{
		get
		{
			return _AI;
		}
	}

	public float RunSpeedScale
	{
		get
		{
			return _runSpeedScale;
		}
	}

	public Transform AttackNodeTransform
	{
		get
		{
			return _attackNodeTransform;
		}
	}

	public float AttackOffset
	{
		get
		{
			return _attackOffset;
		}
		set
		{
			_attackOffset = value;
		}
	}

	public bool IsInitalized
	{
		get
		{
			return _isInitalized;
		}
	}

	public bool IsBornOver
	{
		get
		{
			return _isBornOver;
		}
	}

	public bool IsElite
	{
		get
		{
			return _isElite;
		}
		set
		{
			_isElite = value;
		}
	}

	public bool IsUseNormalTex
	{
		get
		{
			return _isUseNormalTex;
		}
		set
		{
			_isUseNormalTex = value;
		}
	}

	public float SpecialEquipDamageScale
	{
		get
		{
			return _specialEquipDamageScale;
		}
	}

	public float SpecialEquipDefenseScale
	{
		get
		{
			return _specialEquipDefenseScale;
		}
	}

	public float GetDamagePercentFromPlayer(int index)
	{
		if (index < 0 || index > 1)
		{
			return 0f;
		}
		float num = _damageFromPlayer[index] / (_damageFromPlayer[0] + _damageFromPlayer[1] + _damageFromPlayer[2] + _damageFromPlayer[3]);
		Debug.Log("nid: " + index + "   " + _damageFromPlayer[0] + "   " + _damageFromPlayer[1] + "    " + Hit_Params[0] + "    " + num);
		return num;
	}

	public float GetHpPercent()
	{
		if (_hit_params == null)
		{
			return 0f;
		}
		return _hitPoint / _hit_params[0];
	}

	public int GetAnimationCode()
	{
		return _stateCode[(int)_currentState].code[CurrentAniCodeIdx];
	}

	public virtual void BufferEffectSource(ref GameObject sourceEffect, ref Transform bufferPos, ref bool isFollowOwner, EW_BUFFER_TYPE bufferType)
	{
	}

	public virtual void OnAddBuffEffect(BufferEffect bufferEffect)
	{
	}

	public virtual void OnUpdateBuffEffect(EW_BUFFER_TYPE bufferType, float deltaTime)
	{
	}

	public virtual void OnRemoveBuffEffect(EW_BUFFER_TYPE bufferType)
	{
	}

	public bool HasActionSwitchFlag(int iValue)
	{
		return (_actionSwitchFlag & (1 << iValue)) != 0;
	}

	public void SetActionSwitchFlag(int iValue)
	{
		_actionSwitchFlag |= 1 << iValue;
	}

	public void ClearActionSwitchFlag(int iValue)
	{
		_actionSwitchFlag &= ~(1 << iValue);
	}

	public void UsePotionAddHitPoint()
	{
		float num = Hit_Params[0];
		num *= GameManager.Instance.LateGameConst.HpPotionPercent;
		OnCure((int)num);
	}

	public void FullHitPoint()
	{
		OnCure(Hit_Params[0] / 2f);
	}

	public float GetManaPerCent()
	{
		return PowerPoint / Hit_Params[18];
	}

	public void UsePotionAddMana()
	{
		float num = Hit_Params[18];
		num *= GameManager.Instance.LateGameConst.RagePotionPercent;
		OnPowerFull(num);
	}

	public void FullManaPoint()
	{
		OnPowerFull(Hit_Params[18]);
	}

	public void SetAni(EW_STATE_LIST esl, int codeIdx)
	{
		if (esl == _currentState)
		{
			CurrentAniCodeIdx = codeIdx;
			base.AniViewer.OnChangeState(_stateCode[(int)esl].code[CurrentAniCodeIdx]);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		EW2U4ControllerWrite.Track(base.gameObject);   // CD-055: a controller-only character (the player): written per physics step
		_selfBufferEffect = new List<BufferEffect>();
		IsPlayerSelf = false;
		base.ObjectType = EW_OBJECT_TYPE.OBJ_ENEMY;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_charController = CharController.GetInstance(thisObject);
		if (_model != null && _modelNode != null)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_model, thisTransform.position, Quaternion.identity);
			_modelInstance = gameObject.transform.GetChild(0);
			Glu.EngineCompat.EW2U4Parent.Set(_modelInstance.transform, _modelNode); // PORT (CD-039): Unity 4.2.1 sibling order
			AnimationViewer animationViewer = _modelInstance.gameObject.AddComponent<AnimationViewer>();
			Transform transform = thisTransform.Find("ParticleListArray");
			if (transform != null)
			{
				animationViewer._particleListArray = transform.GetComponent<ParticleListArray>();
			}
			base.AniViewer = animationViewer;
			base.AniViewer._owner = this;
			_dotTransform = thisTransform.Find("Dot");
		}
		else
		{
			base.AniViewer = this.GetComponentInChildrenU4<AnimationViewer>();
			if (base.AniViewer != null)
			{
				base.AniViewer._owner = this;
			}
		}
		_attackNodeTransform = Utils.GetNode("attack_offset", thisObject).transform;
		_attackColliLayer = EW_CONST.LAYER_ENEMY_WEAPON;
		_attackNoneLayer = EW_CONST.LAYER_NONE;
		_currentWeapon = new ArrayList();
		_lootTrigger = thisObject.GetComponent<LootTrigger>();
		_buttonIntervalMax = _buttonInterval;
		if (NetworkManager.Instance != null && NetworkManager.Instance.IsMultiplayerEnabled)
		{
			SetActionSwitchFlag(19);
			if (!NetworkManager.Instance._isServer)
			{
				SetActionSwitchFlag(18);
				_charController.EnableCollision(false);
			}
			SetActionSwitchFlag(20);
		}
		if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode)
		{
			SetActionSwitchFlag(19);
			if (!PGSNetworkManager.Instance.IsServer)
			{
				SetActionSwitchFlag(18);
				_charController.EnableCollision(false);
			}
			SetActionSwitchFlag(20);
		}
		_charInfo = new CharInfo();
		if (_isInSuperNamekianMode)
		{
			SetActionSwitchFlag(4);
		}
		if (_modelInstance != null)
		{
			UpdateRender(_modelInstance.GetComponentsInChildrenU4<Renderer>());
		}
		else
		{
			UpdateRender(null);
		}
		for (int i = 0; i < _dotID.Length; i++)
		{
			_dotID[i] = -1;
		}
		_orginalScale = thisTransform.localScale;
	}

	public void SetMonsterName(MonsterName monsterName)
	{
		if (monsterName != null)
		{
			_monsterName = monsterName;
			Transform transform = base.transform.Find("bloodBarPos");
			if (transform != null)
			{
				_monsterName.Anchor = transform;
			}
		}
	}

	public void SetArrow(Arrow arrow)
	{
		_arrow = arrow;
		_arrow.Self = base.transform;
	}

	public void SetBloodBar(EZBloodBar bloodBar)
	{
		_bloodBar = bloodBar;
		Transform transform = base.transform.Find("bloodBarPos");
		if (transform != null)
		{
			_bloodBar.Anchor = transform;
			if (_id.Contains("Boss_d4_dragon"))
			{
				_bloodBar.SetFullHp();
			}
			else
			{
				_bloodBar.SetValue(1f);
			}
		}
	}

	protected void InitStateModule()
	{
		if (_modelInstance != null)
		{
			if ((bool)base.AniViewer)
			{
				base.AniViewer.RefreshAniInfo(_modelNode.GetComponent<AniClip>());
			}
		}
		else if ((bool)base.AniViewer)
		{
			base.AniViewer.RefreshAniInfo(null);
		}
		_allSkill = this.GetComponentsInChildrenU4<SkillBase>();
		if (_allSkill != null && _allSkill.Length != 0)
		{
			_allSkill[0].InitStateAni(ref _stateCode, ref _aniViewer);
		}
		_allAttack = this.GetComponentsInChildrenU4<AttackBase>();
		if (_allAttack != null)
		{
			for (int i = 0; i < _allAttack.Length; i++)
			{
				_allAttack[i].InitStateAni(ref _stateCode, ref _aniViewer);
			}
		}
		_hurtBase = this.GetComponentInChildrenU4<HurtBase>();
		if (_hurtBase != null)
		{
			_hurtBase.InitStateAni(ref _stateCode, ref _aniViewer);
		}
		_stateBaseAni = this.GetComponentInChildrenU4<StateBase>();
		if (_stateBaseAni != null)
		{
			_stateBaseAni.InitStateAni(ref _stateCode, ref _aniViewer);
		}
		if (!HasActionSwitchFlag(18))
		{
			_AI = this.GetComponentInChildrenU4<AI>();
		}
		_defenseBase = this.GetComponentInChildrenU4<DefenseBase>();
		if (_defenseBase != null)
		{
			_defenseBase.InitStateAni(ref _stateCode, ref _aniViewer);
		}
		_dashBase = this.GetComponentInChildrenU4<DashBase>();
		if (_dashBase != null)
		{
			_dashBase.InitStateAni(ref _stateCode, ref _aniViewer);
		}
		_reviveBase = this.GetComponentInChildrenU4<ReviveBase>();
		if (_reviveBase != null)
		{
			_reviveBase.InitStateAni(ref _stateCode, ref _aniViewer);
		}
		_chargeBase = this.GetComponentInChildrenU4<ChargeBase>();
		if (_chargeBase != null)
		{
			_chargeBase.InitStateAni(ref _stateCode, ref _aniViewer);
		}
		_gangnum = this.GetComponentInChildrenU4<Gangnum>();
		if (_gangnum != null)
		{
			_gangnum.InitStateAni(ref _stateCode, ref _aniViewer);
			_gangnum.IsMine = base.IsMine;
		}
	}

	protected override void Start()
	{
		Initialize();
	}

	public virtual void Initialize()
	{
		if (!_isInitalized)
		{
			_hit_params = new float[39];
			_hit_params_add = new float[39];
			if (_canAccetInput)
			{
				ClearActionSwitchFlag(17);
			}
			else
			{
				SetActionSwitchFlag(17);
			}
			if (base.ObjectType != EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				InitEquips();
			}
			InitStateModule();
			if (HasActionSwitchFlag(21))
			{
				_gravity = Vector3.zero;
			}
			_isInitalized = true;
		}
	}

	public virtual void ResetData()
	{
		if (_hit_params != null)
		{
			if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && GameManager.Instance.IsHardMode)
			{
				_hit_params[0] *= CombatController.Instance.HardModeConfData._enemyHpScale;
			}
			HitPoint = _hit_params[0];
			if (base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				_hit_params[18] = GameManager.Instance.LateGameConst.MPMaxForPlayer;
				_powerPoint = _hit_params[18];
				_dangerousHP = _hit_params[0] * 0.2f;
			}
			thisObject.layer = EW_CONST.LAYER_ENEMY;
			_lockStateChange = false;
			_thresholdMax = _hit_params[32];
			if (_hurtBase != null)
			{
				_threshold = _thresholdMax;
				_hurtBase._hitInfo.ThresHoldMax = _thresholdMax;
			}
		}
	}

	protected void ChangeState(int Function)
	{
		ChangeState((EW_STATE_LIST)Function);
	}

	protected virtual void ChangeState(EW_STATE_LIST Function)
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
		case EW_STATE_LIST.STATE_CHARGE:
			StartCoroutine(STATE_CHARGE());
			break;
		case EW_STATE_LIST.STATE_PROVOCATE:
			StartCoroutine(STATE_PROVOCATE());
			break;
		case EW_STATE_LIST.STATE_RUNRANDOM:
			StartCoroutine(STATE_RUNRANDOM());
			break;
		case EW_STATE_LIST.STATE_REVIVE:
			StartCoroutine(STATE_REVIVE());
			break;
		case EW_STATE_LIST.STATE_DODGE:
			StartCoroutine(STATE_DODGE());
			break;
		default:
			Debug.LogError("miss state function");
			StartCoroutine(STATE_IDLE());
			break;
		}
	}

	public virtual void ButtonAction(bool isPress, ButtonInput.BUTTONID buttonId)
	{
		switch (buttonId)
		{
		case ButtonInput.BUTTONID.ATTACK:
			_attackIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.SKILL1:
			_skillIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.SKILL2:
			if (GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_DEFENSE"))
			{
				_defenseIsPress = isPress;
			}
			break;
		case ButtonInput.BUTTONID.SKILL3:
			if (GameManager.Instance.PlayerProfile.SkillUnlock.ContainsKey("IDS_SKILL_CHARGE"))
			{
				_chargeIsPress = isPress;
			}
			break;
		case ButtonInput.BUTTONID.SKILL4:
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_dodgeIsPress = isPress;
			}
			break;
		case ButtonInput.BUTTONID.SPECIAL:
			_specialIsPress = isPress;
			break;
		case ButtonInput.BUTTONID.MAX:
			_attackIsPress = isPress;
			_skillIsPress = isPress;
			_dodgeIsPress = isPress;
			_defenseIsPress = isPress;
			_chargeIsPress = isPress;
			_specialIsPress = isPress;
			break;
		}
		if (HasActionSwitchFlag(14))
		{
			return;
		}
		switch (_currentState)
		{
		case EW_STATE_LIST.STATE_IDLE:
		case EW_STATE_LIST.STATE_RUN:
			if (_specialIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_RUN_SPECIAL);
			}
			else if (_defenseIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_DEFENCE);
			}
			else if (_dodgeIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_DODGE);
			}
			else if (_skillIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_SKILL);
			}
			else if (_chargeIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_CHARGE);
			}
			else if (_attackIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_ATTACK);
			}
			break;
		case EW_STATE_LIST.STATE_SKILL:
			if (_skillIsPress && AttackCanSwitch)
			{
				FireSkill();
			}
			else if (_attackIsPress && AttackCanSwitch)
			{
				SetNextState(EW_STATE_LIST.STATE_ATTACK);
			}
			else if (_skillIsPress)
			{
				_skillPressCache = true;
			}
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			if (_specialIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_RUN_SPECIAL))
				{
					AttackCanSwitch = false;
				}
			}
			else if (_defenseIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_DEFENCE))
				{
					AttackCanSwitch = false;
				}
			}
			else if (_dodgeIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_DODGE))
				{
					AttackCanSwitch = false;
				}
			}
			else if (_skillIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_SKILL))
				{
					AttackCanSwitch = false;
				}
			}
			else if (_chargeIsPress)
			{
				if (SetNextState(EW_STATE_LIST.STATE_CHARGE))
				{
					AttackCanSwitch = false;
				}
			}
			else if (_attackIsPress && AttackCanSwitch)
			{
				AttackCanSwitch = false;
				CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
				base.AniViewer.OnChangeState(_stateCode[(int)_currentState].code[CurrentAniCodeIdx]);
				_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
			}
			else if (_attackIsPress)
			{
				_attackPressCache = true;
			}
			break;
		case EW_STATE_LIST.STATE_CHARGE:
			if (CurrentChargeSkill.CurrentChargeStep == EW_CHARGE_ACTION.RELEASE && CurrentChargeSkill.CurrentChargingLv == 0)
			{
				if (_specialIsPress)
				{
					SetNextState(EW_STATE_LIST.STATE_RUN_SPECIAL);
				}
				else if (_defenseIsPress)
				{
					SetNextState(EW_STATE_LIST.STATE_DEFENCE);
				}
				else if (_dodgeIsPress)
				{
					SetNextState(EW_STATE_LIST.STATE_DODGE);
				}
				else if (_skillIsPress)
				{
					SetNextState(EW_STATE_LIST.STATE_SKILL);
				}
				else if (_attackIsPress)
				{
					SetNextState(EW_STATE_LIST.STATE_ATTACK);
				}
			}
			break;
		}
		_actionKeyIsPress = _attackIsPress || _skillIsPress || _defenseIsPress || _chargeIsPress || _specialIsPress || _dodgeIsPress;
	}

	protected void StickAction(bool isPress, Vector3 dir)
	{
		if (!IsBornOver)
		{
			return;
		}
		_directionKeyIsPress = isPress;
		_moveSpeed = dir;
		EW2U4Xf.Normalize(ref _moveSpeed);
		_stickDirection = _moveSpeed;
		_actionKeyIsPress = _attackIsPress || _skillIsPress || _defenseIsPress || _chargeIsPress || _specialIsPress;
		_actionKeyIsPress = _attackIsPress || _skillIsPress || _defenseIsPress || _chargeIsPress || _specialIsPress || _dodgeIsPress;
		if (HasActionSwitchFlag(14) || _actionKeyIsPress)
		{
			return;
		}
		switch (_currentState)
		{
		case EW_STATE_LIST.STATE_IDLE:
			if (_directionKeyIsPress && SetNextState(EW_STATE_LIST.STATE_RUN))
			{
				_directionKeyIsPress = true;
			}
			break;
		case EW_STATE_LIST.STATE_RUN:
			if (!_directionKeyIsPress)
			{
				SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			break;
		case EW_STATE_LIST.STATE_RUNRANDOM:
			if (!_directionKeyIsPress)
			{
				if (_AI.TargetActor != null)
				{
					_directionKeyIsPress = true;
					SetNextState(EW_STATE_LIST.STATE_RUN);
				}
				else
				{
					SetNextState(EW_STATE_LIST.STATE_IDLE);
				}
			}
			break;
		case EW_STATE_LIST.STATE_DEFENCE:
			if (_directionKeyIsPress && _defenseBase.DefenseStep == EW_DEFENCE_ACTION.RELEASE)
			{
				SetNextState(EW_STATE_LIST.STATE_RUN);
			}
			break;
		case EW_STATE_LIST.STATE_SKILL:
		case EW_STATE_LIST.STATE_DODGE:
			if (_directionKeyIsPress && AttackCanSwitch)
			{
				SetNextState(EW_STATE_LIST.STATE_RUN);
				AttackCanSwitch = false;
			}
			break;
		case EW_STATE_LIST.STATE_ATTACK:
			if (_directionKeyIsPress && AttackCanSwitch)
			{
				SetNextState(EW_STATE_LIST.STATE_RUN);
				AttackCanSwitch = false;
				_allAttack[_currentAttackIdx].NextAni();
			}
			break;
		case EW_STATE_LIST.STATE_CHARGE:
			if (_directionKeyIsPress && AttackCanSwitch)
			{
				SetNextState(EW_STATE_LIST.STATE_RUN);
				AttackCanSwitch = false;
			}
			break;
		}
	}

	protected virtual IEnumerator STATE_IDLE()
	{
		ClearActionSwitchFlag(0);
		_currentState = EW_STATE_LIST.STATE_IDLE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			if (PGSNetworkManager.UsingPGS)
			{
				if (base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !HasActionSwitchFlag(19) || PGSNetworkManager.Instance.IsServer)
				{
					base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
				}
			}
			else if (base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !HasActionSwitchFlag(19) || NetworkManager.Instance._isServer)
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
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

	private bool Dodge()
	{
		float pCost;
		if (HasEnoughStamina(_currentState, out pCost))
		{
			int currentState = (int)_currentState;
			StaminaPoint -= pCost;
			AttackCanSwitch = false;
			CurrentAniCodeIdx = 0;
			if ((bool)base.AniViewer)
			{
				base.AniViewer.OnChangeState(_stateCode[currentState].code[CurrentAniCodeIdx]);
			}
			SetActionSwitchFlag(0);
			return true;
		}
		_dodgeIsPress = false;
		return false;
	}

	protected virtual IEnumerator STATE_DODGE()
	{
		_currentState = EW_STATE_LIST.STATE_DODGE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		Dodge();
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, StandAniOver);
		UpdateRotation();
		while (_inState)
		{
			UpdateDodge();
			yield return null;
		}
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, StandAniOver);
		ChangeState(_nextState);
	}

	private void UpdateDodge()
	{
		Vector3 forward = EW2U4Xf.Forward(thisTransform);
		forward.y = 0f;
		float num = EW2U4Xf.Angle(forward, _stickDirection);
		float num2 = Mathf.Abs(_attackNodeTransform.localPosition.z) - _attackOffset;
		if (num > 0f && _stickDirection.sqrMagnitude != 0f && num2 > 0f)
		{
			float num3 = (float)(forward.z * _stickDirection.x - forward.x * _stickDirection.z); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
			if (num > Glu.EngineCompat.EW2FrameRate.Step(10f)) // CD-033: 10 deg per shipped 30 fps frame
			{
				num = Glu.EngineCompat.EW2FrameRate.Step(10f);
			}
			if (num3 > 0f)
			{
				EW2U4Xf.Rotate(thisTransform, Vector3.up, num);
			}
			else
			{
				EW2U4Xf.Rotate(thisTransform, Vector3.up, -num);
			}
		}
		forward = EW2U4Xf.Forward(thisTransform);
		EW2U4Xf.Normalize(ref forward);
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		forward *= num2;
		_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		forward.y = _gravity.y;
		_charController.Move(forward);
	}

	private void GotoNextState(int esl)
	{
		SetNextState((EW_STATE_LIST)esl);
	}

	private void GotoNextState(EW_STATE_LIST esl)
	{
		SetNextState(esl);
	}

	public void UpdateRunSpeed()
	{
		if (_inWebTime > 0f)
		{
			_inWebTime -= Time.deltaTime;
			if (_inWebTime <= 0f)
			{
				_runSpeedScale = 1f;
			}
		}
		if (HasActionSwitchFlag(11))
		{
			if (_runSpeedScale > _freezeSpeedPercent)
			{
				_runSpeedScale = _freezeSpeedPercent;
			}
		}
		else if (HasActionSwitchFlag(14))
		{
			_runSpeedScale = 0f;
		}
		else if (!HasActionSwitchFlag(14))
		{
			_runSpeedScale = 1f;
		}
		else if (HasActionSwitchFlag(29))
		{
			_runSpeedScale = 1.1f;
		}
		else if (HasActionSwitchFlag(30))
		{
			_runSpeedScale = 1.3f;
		}
		if (_inWebTime > 0f)
		{
			_runSpeedScale = GameManager.Instance.LateGameConst.InWebSpeed;
		}
		if (HasActionSwitchFlag(26))
		{
			float bufferEffectPercentValue = BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.SPEED);
			float bufferEffectPercentValue2 = BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.SUB_SPEED);
			_runSpeedScale += bufferEffectPercentValue - bufferEffectPercentValue2;
		}
		if (HasActionSwitchFlag(30))
		{
			_runSpeedScale = 1.3f;
		}
		if (HasActionSwitchFlag(27))
		{
			_runSpeedScale = 0.6f;
		}
		base.AniViewer.SetAniSpeed(_runSpeedScale);
	}

	protected virtual IEnumerator STATE_RUN()
	{
		ClearActionSwitchFlag(0);
		_beHitType = EW_HIT_TYPE.NORMAL;
		_currentState = EW_STATE_LIST.STATE_RUN;
		_runSpeedScale = 1f;
		if (HasActionSwitchFlag(3))
		{
			_runSpeedScale = 1.5f;
		}
		base.AniViewer.SetAniSpeed(_runSpeedScale);
		_currentRunState = EW_RUN_STATE.NORMAL;
		int rr = (int)_currentState;
		CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			if (_AI != null)
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx], true);
			}
			else
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
			}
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
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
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
				_AI.UpdateRun(ref timeCount);
			}
			UpdateRunSpeed();
			yield return null;
		}
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
		}
		_runSpeedScale = 1f;
		base.AniViewer.SetAniSpeed(_runSpeedScale);
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_RUNRANDOM()
	{
		_beHitType = EW_HIT_TYPE.NORMAL;
		_currentState = EW_STATE_LIST.STATE_RUNRANDOM;
		_runSpeedScale = 1f;
		_currentRunState = EW_RUN_STATE.NORMAL;
		int rr = (int)_currentState;
		CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
		}
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		SetActionSwitchFlag(16);
		float eventTimeCounter = _buttonInterval;
		if (eventTimeCounter < 0f)
		{
			eventTimeCounter = 0f;
		}
		float timeCount = 2.1f;
		_AI.EnterRunRandom(ref timeCount);
		_runSpeedScale = 1f;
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
			timeCount += Time.deltaTime;
			EW_RUN_STATE code = _AI.UpdateRandomRun(ref timeCount);
			if (code != _currentRunState && (int)code < _stateCode[rr].code.Length)
			{
				CurrentAniCodeIdx = (int)code;
				_currentRunState = code;
				base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
			}
			UpdateRunSpeed();
			yield return null;
		}
		ClearActionSwitchFlag(16);
		_runSpeedScale = 1f;
		base.AniViewer.SetAniSpeed(1f);
		ChangeState(_nextState);
	}

	public bool SetNextState(EW_STATE_LIST esl)
	{
		if (esl == EW_STATE_LIST.STATE_DIE && NetworkManager.Instance.IsPVPEnabled)
		{
			Logger.log(LOG_TYPE.PvPBattle, "ismine " + base.IsMine + " SetNextState" + esl);
		}
		if (!IsAlive && esl != EW_STATE_LIST.STATE_HURT && esl != EW_STATE_LIST.STATE_DIE && esl != EW_STATE_LIST.STATE_DESTORY)
		{
			esl = EW_STATE_LIST.STATE_DIE;
			_nextState = esl;
			_inState = false;
			_lockStateChange = true;
			return true;
		}
		if (esl == EW_STATE_LIST.STATE_SKILL && (!CurrentAttackSkill.IsEnabled() || _allSkill[0].AnimSeqCount < 1))
		{
			_skillIsPress = false;
			return false;
		}
		if (esl == EW_STATE_LIST.STATE_CHARGE && !CurrentChargeSkill.IsEnabled())
		{
			_chargeIsPress = false;
			return false;
		}
		if (esl == EW_STATE_LIST.STATE_DODGE && !HasEnoughStamina())
		{
			_dodgeIsPress = false;
			return false;
		}
		if (esl == EW_STATE_LIST.STATE_DIE)
		{
			_chargeIsPress = false;
		}
		if (!_lockStateChange)
		{
			if (esl == EW_STATE_LIST.STATE_DIE || esl == EW_STATE_LIST.STATE_DESTORY)
			{
				_lockStateChange = true;
			}
			if (_nextState < EW_STATE_LIST.STATE_HURT || _nextState == EW_STATE_LIST.STATE_DEFENCE || _nextState == EW_STATE_LIST.STATE_PROVOCATE || _nextState == EW_STATE_LIST.STATE_RUNRANDOM || _nextState == EW_STATE_LIST.STATE_REVIVE || _nextState == EW_STATE_LIST.STATE_RUN_SPECIAL || _nextState == EW_STATE_LIST.STATE_DODGE)
			{
				_nextState = esl;
				_inState = false;
				return true;
			}
			if (esl > _nextState)
			{
				_nextState = esl;
				_inState = false;
				return true;
			}
		}
		return false;
	}

	public bool SetNextState(EW_STATE_LIST esl, bool isForce)
	{
		if (isForce)
		{
			_nextState = esl;
			_inState = false;
			return true;
		}
		return SetNextState(esl);
	}

	private bool FireSkill()
	{
		float pCost;
		if (HasEnoughPower(_currentState, out pCost))
		{
			PowerPoint -= pCost;
			AttackCanSwitch = false;
			CurrentAniCodeIdx = _allSkill[0].AniCodeIdx;
			base.AniViewer.OnChangeState(_stateCode[(int)_currentState].code[CurrentAniCodeIdx]);
			_hit_params[17] = _allSkill[0].CurrentDamageScale;
			_godTime = _allSkill[0].CurrentGodTime;
			if (_godTime > 0f && ((_allSkill[0].CurrentPoint > 1 && NetworkManager.Instance.IsPVPEnabled) || !NetworkManager.Instance.IsPVPEnabled))
			{
				SetActionSwitchFlag(0);
			}
			_canMoveInskill = true;
			_skillPressCache = false;
			return true;
		}
		_skillIsPress = false;
		return false;
	}

	private void SkillOver(int param)
	{
		ClearHitBackList();
		AttackCanSwitch = true;
		int num = _allSkill[0].NextAni();
		if (num < 0)
		{
			_skillIsPress = false;
			_skillPressCache = false;
			ResetSkillCombo();
		}
		else if (_skillIsPress)
		{
			FireSkill();
		}
		if (AttackCanSwitch)
		{
			_buttonInterval = _buttonIntervalMax;
			if (_attackIsPress)
			{
				StickAction(_directionKeyIsPress, EW2U4Xf.Forward(thisTransform));
				ButtonAction(_attackIsPress, ButtonInput.BUTTONID.ATTACK);
			}
			StickAction(_directionKeyIsPress, EW2U4Xf.Forward(thisTransform));
		}
	}

	private void ChargeSkillOver(int param)
	{
		AttackCanSwitch = true;
	}

	protected void ResetSkillCombo()
	{
		if (_allSkill != null)
		{
			for (int i = 0; i < _allSkill.Length; i++)
			{
				_allSkill[i].ResetAllAttack();
			}
		}
	}

	private void SkillAniOver(int param)
	{
		if (!AttackCanSwitch)
		{
			return;
		}
		if (_specialIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_RUN_SPECIAL);
		}
		else if (_defenseIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DEFENCE);
		}
		else if (_skillIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_SKILL);
		}
		else if (_chargeIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_CHARGE);
		}
		else if (_attackIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_ATTACK);
			ResetSkillCombo();
		}
		else if (_directionKeyIsPress)
		{
			if (SetNextState(EW_STATE_LIST.STATE_RUN))
			{
				_directionKeyIsPress = true;
				ResetSkillCombo();
			}
		}
		else if (SetNextState(EW_STATE_LIST.STATE_IDLE))
		{
			_skillIsPress = false;
			ResetSkillCombo();
		}
	}

	protected void FireRangeDamage(int param)
	{
		AttackID++;
		Attacker attacker = _currentWeapon[0] as Attacker;
		attacker._attackID = AttackID;
		if (_currentState == EW_STATE_LIST.STATE_SKILL)
		{
			_allSkill[0].FireCapsuleDamage(thisTransform.position, attacker);
		}
		else if (_currentState == EW_STATE_LIST.STATE_CHARGE)
		{
			_chargeBase.FireCapsuleDamage(thisTransform.position, attacker);
		}
		else if (_currentState == EW_STATE_LIST.STATE_ATTACK || _currentState == EW_STATE_LIST.STATE_FLY)
		{
			if ((bool)_AI)
			{
				_allAttack[_currentAttackIdx].FireCapsuleDamage(thisTransform.position, attacker, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER);
			}
		}
		else if (_currentState == EW_STATE_LIST.STATE_REVIVE || HasActionSwitchFlag(27))
		{
			AttackRegionSys.FireCapsuleDamage(_reviveBase._damageRaduis, thisTransform.position, attacker, CombatController.Instance.Enemys, EW_OBJECT_TYPE.OBJ_ENEMY, 360f, _reviveBase._hitType);
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_damageSet = 65535;
				Hit_Params[17] = _avatar_buff_damange_scale;
				AttackRegionSys.FireCapsuleDamage(_reviveBase._damageRaduis, thisTransform.position, attacker, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER, 360f, _reviveBase._hitType);
			}
		}
		else if (_currentState == EW_STATE_LIST.STATE_DEFENCE)
		{
			_defenseBase.FireCapsuleDamage(attacker);
		}
	}

	public void FireRangeDamage(float angle, EW_HIT_TYPE eht, float range)
	{
		AttackID++;
		Attacker attacker = _currentWeapon[0] as Attacker;
		attacker._attackID = AttackID;
		if (base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			AttackRegionSys.FireCapsuleDamage(range, attacker._skillFireTransform.position, attacker, CombatController.Instance.Enemys, EW_OBJECT_TYPE.OBJ_ENEMY, angle, eht);
		}
		else if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
		{
			AttackRegionSys.FireCapsuleDamage(range, attacker._skillFireTransform.position, attacker, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER, angle, eht);
		}
	}

	private void UpdateSKill()
	{
		if (_godTime > 0f)
		{
			_godTime -= Time.deltaTime;
			if (_godTime <= 0f)
			{
				ClearActionSwitchFlag(0);
			}
		}
		Vector3 forward = EW2U4Xf.Forward(thisTransform);
		forward.y = 0f;
		float num = EW2U4Xf.Angle(forward, _stickDirection);
		float num2 = Mathf.Abs(_attackNodeTransform.localPosition.z) - _attackOffset;
		if (num > 0f && _stickDirection.sqrMagnitude != 0f && num2 > 0f)
		{
			float num3 = (float)(forward.z * _stickDirection.x - forward.x * _stickDirection.z); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
			if (num > Glu.EngineCompat.EW2FrameRate.Step(10f)) // CD-033: 10 deg per shipped 30 fps frame
			{
				num = Glu.EngineCompat.EW2FrameRate.Step(10f);
			}
			if (num3 > 0f)
			{
				EW2U4Xf.Rotate(thisTransform, Vector3.up, num);
			}
			else
			{
				EW2U4Xf.Rotate(thisTransform, Vector3.up, -num);
			}
		}
		forward = EW2U4Xf.Forward(thisTransform);
		EW2U4Xf.Normalize(ref forward);
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		forward *= num2;
		_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		forward.y = _gravity.y;
		if (SkillHitType == EW_HIT_TYPE.FORCE_BACK)
		{
			UpdateHitBackList(forward);
		}
		if (_canMoveInskill)
		{
			_charController.Move(forward);
		}
		if ((_skillIsPress || _skillPressCache) && AttackCanSwitch && FireSkill())
		{
			_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		}
	}

	private void SkillEnd(int param)
	{
		InAttack = false;
		for (int i = 0; i < _currentWeapon.Count; i++)
		{
			Attacker attacker = _currentWeapon[i] as Attacker;
			attacker._hitObject.layer = _attackNoneLayer;
			if ((bool)_weaponTrail[i])
			{
				_weaponTrail[i].Emit = false;
			}
		}
	}

	protected virtual IEnumerator STATE_SKILL()
	{
		_beHitType = EW_HIT_TYPE.NORMAL;
		if (_allAttack != null && _allAttack.Length != 0)
		{
			ClearHitBackList();
			AttackEnd(6);
			SkillHitType = EW_HIT_TYPE.NORMAL;
			_godTime = 0f;
			_attackIsPress = false;
			ResetAttackCombo();
			_currentState = EW_STATE_LIST.STATE_SKILL;
			UpdateRotation();
			_attackCanSwitch = false;
			int rr = (int)_currentState;
			_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
			FireSkill();
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, SkillAniOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsOver, SkillOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
			SetActionSwitchFlag(5);
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				SetActionSwitchFlag(8);
			}
			SetActionSwitchFlag(16);
			SetActionSwitchFlag(15);
			_moveSpeed = Vector3.zero;
			_nextState = EW_STATE_LIST.STATE_THREADHOLD;
			_inState = true;
			AttackCanSwitch = false;
			_canMoveInskill = true;
			_skillPressCache = false;
			while (_inState)
			{
				UpdateSKill();
				yield return null;
			}
			if ((bool)_AI)
			{
				_skillIsPress = false;
			}
			ClearActionSwitchFlag(5);
			ClearActionSwitchFlag(16);
			ClearActionSwitchFlag(15);
			ClearActionSwitchFlag(8);
			ClearActionSwitchFlag(0);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, SkillAniOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsOver, SkillOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
			UpdateRotation();
			SkillEnd(rr);
			SkillHitType = EW_HIT_TYPE.NORMAL;
			_canMoveInskill = true;
			ChangeState(_nextState);
			ChangeGameSpeed(100);
			AttackEnd(6);
		}
		else
		{
			ChangeState(EW_STATE_LIST.STATE_IDLE);
		}
	}

	protected virtual IEnumerator STATE_CHARGE()
	{
		_beHitType = EW_HIT_TYPE.NORMAL;
		AttackEnd(6);
		SkillHitType = EW_HIT_TYPE.NORMAL;
		_godTime = 0f;
		ResetAttackCombo();
		_currentState = EW_STATE_LIST.STATE_CHARGE;
		UpdateRotation();
		_attackCanSwitch = false;
		int rr = (int)_currentState;
		_hit_params[17] = 1f;
		_chargeBase.ResetAllAttack();
		_chargeBase.ChangeStep(EW_CHARGE_ACTION.PREPARE);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, SkillAniOver);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsOver, ChargeSkillOver);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
		SetActionSwitchFlag(5);
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			SetActionSwitchFlag(8);
		}
		else
		{
			SetActionSwitchFlag(9);
		}
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		AttackCanSwitch = false;
		_canMoveInskill = true;
		while (_inState)
		{
			_chargeBase.UpdateLogic();
			yield return null;
		}
		yield return null;
		_chargeBase.StopAllChargingParticleEffect();
		CameraController.Inst().StopPreserveEffect();
		SoundManager.Instance.StopSoundEffect("charging_loop");
		ClearActionSwitchFlag(5);
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(8);
		ClearActionSwitchFlag(0);
		ClearActionSwitchFlag(12);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, SkillAniOver);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsOver, SkillOver);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
		UpdateRotation();
		SkillEnd(rr);
		SkillHitType = EW_HIT_TYPE.NORMAL;
		_canMoveInskill = true;
		ChangeState(_nextState);
		ChangeGameSpeed(100);
		AttackEnd(6);
	}

	protected void ChangeGameSpeed(int param)
	{
		if (param < 100)
		{
			_inGameTimeScale = true;
			_aniViewer.RecoverToNormalSpeed();
		}
		else
		{
			_inGameTimeScale = false;
		}
		Time.timeScale = (float)param / 100f;
	}

	protected void RotateToTarget(int param)
	{
		if ((bool)_AI)
		{
			if (param == 1)
			{
				_AI.SeekEveryFrame = true;
				_AI.BeginToRotateToTarget();
			}
			else
			{
				_AI.SeekEveryFrame = false;
				_AI.EndToRotateToTarget();
			}
		}
	}

	protected void AttackOver(int param)
	{
		AttackCanSwitch = true;
		int num = _allAttack[_currentAttackIdx].NextAni();
		if (num < 0 || !_attackIsPress)
		{
			if ((bool)_AI && HasActionSwitchFlag(17))
			{
				_attackIsPress = false;
				_attackPressCache = false;
			}
			if (num < 0)
			{
				_attackPressCache = false;
			}
		}
		else
		{
			if ((bool)_AI)
			{
				_AI.BeginToRotateToTarget();
			}
			if (HasActionSwitchFlag(17))
			{
				NextAttack();
			}
			else if (_attackIsPress || _attackPressCache)
			{
				NextAttack();
			}
		}
		StickAction(_directionKeyIsPress, EW2U4Xf.Forward(thisTransform));
		if (_directionKeyIsPress && AttackCanSwitch)
		{
			SetNextState(EW_STATE_LIST.STATE_RUN);
			AttackCanSwitch = false;
		}
	}

	protected void ResetAttackCombo()
	{
		_currentAttackIdx = 0;
		if (_allAttack != null)
		{
			for (int i = 0; i < _allAttack.Length; i++)
			{
				_allAttack[i].ResetAllAttack();
			}
		}
	}

	protected void ResetAttackAndSkillCombo()
	{
		ResetSkillCombo();
		ResetAttackCombo();
	}

	protected void AttackAniOver(int param)
	{
		if (!AttackCanSwitch)
		{
			return;
		}
		if (_AI != null)
		{
			if (SetNextState(_AI.GetNextState(EW_STATE_LIST.STATE_ATTACK, _isHitPlayer)))
			{
				ResetAttackCombo();
			}
		}
		else if (SetNextState(EW_STATE_LIST.STATE_IDLE))
		{
			ResetAttackCombo();
		}
	}

	protected virtual void AttackStart(int param)
	{
		if (HasActionSwitchFlag(5))
		{
			InAttack = true;
			if ((bool)NetworkManager.Instance && NetworkManager.Instance._isShowDebugInfo && base.IsNetworkSyncEnabled && base.IsMine)
			{
				if (NetworkManager.Instance.IsPhotonEnabled)
				{
					SendRPC("OnRPCTestDelay", RPCMode.Others);
				}
				else
				{
					SendRPC("OnRPCTestDelayUnity", RPCMode.Others);
				}
			}
		}
		if ((bool)TutorialManager.Instance && TutorialManager.Instance.IsTutorialBlock && _AI != null)
		{
			CombatController.Instance.TutorialBlockReady(thisTransform.position);
		}
		for (int i = 0; i < _currentWeapon.Count; i++)
		{
			Attacker attacker = _currentWeapon[i] as Attacker;
			if (!InAttack || !attacker.CanHit((EW_WEAPON_TYPE)param))
			{
				continue;
			}
			if (this is Mechanism)
			{
				EW2U4ControllerPairHold.Watch(attacker._hitObject);   // CD-055: the fire trap's box, 4.2.1's pair rule vs a still player
			}
			attacker._hitObject.layer = _attackColliLayer;
			attacker.InAttack = true;
			AttackID++;
			attacker._attackID = AttackID;
			switch (_currentState)
			{
			case EW_STATE_LIST.STATE_ATTACK:
				_damageSet = _allAttack[_currentAttackIdx].DamageSet;
				if (_allAttack[_currentAttackIdx]._bladeSlide != null)
				{
					if ((bool)_weaponTrail[i])
					{
						_weaponTrail[i].SetMaterial(_allAttack[_currentAttackIdx]._bladeSlide);
						_weaponTrail[i].Emit = true;
					}
					if ((bool)_pawTrail[i])
					{
						_pawTrail[i].SetMaterial(_allAttack[_currentAttackIdx]._pawSlide);
						_pawTrail[i].Enable();
					}
				}
				if (_allAttack[_currentAttackIdx]._pawSlide != null && (bool)_pawTrail[i])
				{
					_pawTrail[i].SetMaterial(_allAttack[_currentAttackIdx]._pawSlide);
					_pawTrail[i].Enable();
				}
				attacker.HitType = _allAttack[_currentAttackIdx].CurrentAttackType;
				break;
			case EW_STATE_LIST.STATE_SKILL:
				_damageSet = _allSkill[0].DamageSet;
				if (_allSkill[0]._bladeSlide != null && (bool)_weaponTrail[i])
				{
					_weaponTrail[i].SetMaterial(_allSkill[_currentAttackIdx]._bladeSlide);
					_weaponTrail[i].Emit = true;
				}
				if (attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_MAIN && attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_SECONDARY)
				{
					_allSkill[0].GetAspDamage(_currentWeapon[0] as Attacker, attacker);
				}
				attacker.HitType = SkillHitType;
				break;
			case EW_STATE_LIST.STATE_DASH:
				_damageSet = _dashBase.DamageSet;
				Hit_Params[17] = _dashBase._damageScale;
				if (_dashBase._bladeSlide != null && (bool)_weaponTrail[i])
				{
					_weaponTrail[i].SetMaterial(_allSkill[_currentAttackIdx]._bladeSlide);
					_weaponTrail[i].Emit = true;
				}
				if (attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_MAIN && attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_SECONDARY)
				{
					_dashBase.GetAspDamage(_currentWeapon[0] as Attacker, attacker);
				}
				attacker.HitType = SkillHitType;
				break;
			case EW_STATE_LIST.STATE_REVIVE:
				_damageSet = 65535;
				break;
			case EW_STATE_LIST.STATE_BORN:
				_damageSet = 65535;
				if (_allAttack[0]._bladeSlide != null && (bool)_weaponTrail[i])
				{
					_weaponTrail[i].SetMaterial(_allAttack[0]._bladeSlide);
					_weaponTrail[i].Emit = true;
				}
				attacker.HitType = EW_HIT_TYPE.FORCE_KNOCK;
				break;
			case EW_STATE_LIST.STATE_DEFENCE:
				_damageSet = 65535;
				if (_defenseBase._bladeSlide != null && (bool)_weaponTrail[i])
				{
					_weaponTrail[i].SetMaterial(_defenseBase._bladeSlide);
					_weaponTrail[i].Emit = true;
				}
				if ((bool)_AI)
				{
					attacker.HitType = SkillHitType;
				}
				else
				{
					attacker.HitType = EW_HIT_TYPE.FORCE_KNOCK;
				}
				break;
			case EW_STATE_LIST.STATE_CHARGE:
				_damageSet = _chargeBase.DamageSet;
				if (_chargeBase._bladeSlide != null && (bool)_weaponTrail[i])
				{
					_weaponTrail[i].SetMaterial(_chargeBase._bladeSlide);
					_weaponTrail[i].Emit = true;
				}
				attacker.HitType = SkillHitType;
				break;
			}
		}
	}

	protected virtual void AttackEnd(int param)
	{
		bool inAttack = false;
		for (int i = 0; i < _currentWeapon.Count; i++)
		{
			Attacker attacker = _currentWeapon[i] as Attacker;
			if (attacker.CanHit((EW_WEAPON_TYPE)param))
			{
				attacker.InAttack = false;
				attacker._hitObject.layer = _attackNoneLayer;
				if ((bool)_weaponTrail[i])
				{
					_weaponTrail[i].Emit = false;
				}
				if ((bool)_pawTrail[i])
				{
					_pawTrail[i].Disable();
				}
			}
			if (attacker.InAttack)
			{
				inAttack = true;
			}
		}
		InAttack = inAttack;
		if (_currentState == EW_STATE_LIST.STATE_DEFENCE && !InAttack)
		{
			_defenseBase.AttackEnd();
		}
	}

	protected bool NextAttack()
	{
		_attackPressCache = false;
		AttackCanSwitch = false;
		CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
		if (!_allAttack[_currentAttackIdx].CurrentAttackBeRange)
		{
			base.AniViewer.OnChangeState(_stateCode[(int)_currentState].code[CurrentAniCodeIdx]);
		}
		else
		{
			base.AniViewer.OnChangeState(_stateCode[(int)_currentState].code[CurrentAniCodeIdx], EW_ANI_EVENT_TYPE.FIRE_BULLET, _allAttack[_currentAttackIdx].CurrentBulletID);
		}
		_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		return true;
	}

	protected virtual IEnumerator STATE_ATTACK()
	{
		_beHitType = EW_HIT_TYPE.NORMAL;
		if (_allAttack != null && _allAttack.Length != 0)
		{
			float attackTime = 0f;
			int attackCount = AttackID;
			_currentState = EW_STATE_LIST.STATE_ATTACK;
			AttackEnd(6);
			UpdateRotation();
			ResetSkillCombo();
			_skillIsPress = false;
			_isHitPlayer = false;
			_hit_params[17] = 1f;
			_attackCanSwitch = false;
			int rr = (int)_currentState;
			CurrentAniCodeIdx = _allAttack[_currentAttackIdx].AniCodeIdx;
			_allAttack[_currentAttackIdx].InitStateAni(ref _stateCode, ref _aniViewer);
			if (!_allAttack[_currentAttackIdx].CurrentAttackBeRange)
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
			}
			else
			{
				base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx], EW_ANI_EVENT_TYPE.FIRE_BULLET, _allAttack[_currentAttackIdx].CurrentBulletID);
			}
			_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, AttackAniOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsOver, AttackOver);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
			SetActionSwitchFlag(5);
			SetActionSwitchFlag(16);
			SetActionSwitchFlag(15);
			_moveSpeed = Vector3.zero;
			_nextState = EW_STATE_LIST.STATE_THREADHOLD;
			_inState = true;
			if ((bool)_AI)
			{
				_AI.OnEnterState(EW_STATE_LIST.STATE_ATTACK);
			}
			float timeCount = 0f;
			while (_inState)
			{
				attackTime += Time.deltaTime;
				if ((bool)_AI)
				{
					timeCount += Time.deltaTime;
					_AI.UpdateAttack(ref timeCount, Time.deltaTime);
				}
				Vector3 movement = EW2U4Xf.Forward(thisTransform);
				movement.y = 0f;
				EW2U4Xf.Normalize(ref movement);
				float len = Mathf.Abs(_attackNodeTransform.localPosition.z) - _attackOffset;
				if (len < 0f)
				{
					len = 0f;
				}
				movement *= len;
				_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
				movement.y = _gravity.y;
				_charController.Move(movement);
				if ((_attackIsPress || _attackPressCache) && AttackCanSwitch)
				{
					NextAttack();
				}
				yield return null;
			}
			ClearActionSwitchFlag(5);
			ClearActionSwitchFlag(16);
			ClearActionSwitchFlag(15);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, AttackAniOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsOver, AttackOver);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
			if ((bool)_AI)
			{
				_AI.OnLeaveState(EW_STATE_LIST.STATE_ATTACK);
				ButtonAction(false, ButtonInput.BUTTONID.MAX);
			}
			if (ConsoleManager.Instance.IsActive)
			{
				ConsoleManager.Instance.OutputToConsole("attack time is " + attackTime, EW_OUTPUT_TYPE.DAMAGE);
				ConsoleManager.Instance.OutputToConsole("attack count is " + (AttackID - attackCount), EW_OUTPUT_TYPE.DAMAGE);
				ConsoleManager.Instance.OutputToConsole("attack rate is " + (float)(AttackID - attackCount) / attackTime, EW_OUTPUT_TYPE.DAMAGE);
			}
			ChangeGameSpeed(100);
			UpdateRotation();
			ChangeState(_nextState);
			AttackEnd(6);
			_isHitPlayer = false;
		}
		else
		{
			ChangeState(EW_STATE_LIST.STATE_IDLE);
		}
	}

	protected void HurtAniOver(int param)
	{
		_hurtAniOver = true;
	}

	private void ConsiderDodgeState()
	{
		if (_hurtAniOver && NetworkManager.Instance.IsPVPEnabled && base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && _dodgeIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DODGE);
		}
	}

	public override void Spawn(AttributeList abl, string id)
	{
		_damageFromPlayer[0] = 0f;
		_damageFromPlayer[1] = 0f;
		_damageFromPlayer[2] = 0f;
		_damageFromPlayer[3] = 0f;
		if (base.IsMine)
		{
			_bulletRandSeed = CombatController.Instance._bulletRndPool.GetRndPoint();
		}
		DeadNotification = (Action<GameObject>)Delegate.Combine(DeadNotification, global::Glu.EngineCompat.EW2U4Delegate.Of(CombatController.Instance, __ew2t => new Action<GameObject>(__ew2t.ReceiveEnemyDead), "ReceiveEnemyDead"));
		_reviveTime = 0f;
		if (abl != null && !HasActionSwitchFlag(23))
		{
			if (_attributeList != null)
			{
				_attributeList._attribute = null;
				_attributeList = null;
			}
			_attributeList = abl;
		}
		_drop = false;
		_expIsAdd = false;
		Array.Copy(_attributeList._attribute, _hit_params, _hit_params.Length);
		EquitWeaponAndArmorData();
		GameManager.Instance.GetCurrentEndlessInfo(Hit_Params);
		ResetData();
		_id = id;
		StopAllCoroutines();
		ClearActionSwitchFlag(5);
		if (base.AniViewer != null)
		{
			base.AniViewer.ConnectFuntion(ref base.AniViewer.PlayParticleEffect, PlayParticleEffect);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsStart, AttackStart);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsEnd, AttackEnd);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.RotateToTarget, RotateToTarget);
			base.AniViewer.ConnectFuntion(ref base.AniViewer.FireBullet, FireBullet);
		}
		if (!_noHurtAction)
		{
			ClearActionSwitchFlag(7);
		}
		else
		{
			SetActionSwitchFlag(7);
		}
		if ((bool)_AI)
		{
			_AI.InitThreadManager();
			_targetTransform = _AI.TargetTransform;
			_currentAttackIdx = 0;
			_AI._owner = this;
			_AI.InitAttackModule(ref _allAttack);
			_AI.InitSkillModule(null, _dashBase);
			_AI.RestMinAttackAndSkillID();
			ResetAttackCombo();
			_AI.ConnectFuntion(ref _AI.KeyPress, ButtonAction);
			_AI.ConnectFuntion(ref _AI.StickPress, StickAction);
		}
		for (int i = 0; i < _dotID.Length; i++)
		{
			_dotID[i] = -1;
		}
		MaterialManager instance = MaterialManager.Instance;
		MaterialAnimUtil.RegisterActor(instance, this);
		GameObject player = CombatController.Instance.Player;
		lightPos = null;
		if (player != null)
		{
			lightPos = player.transform.Find("Terrain Light");
		}
		if (SceneSettings.g_lightInfo._isXRayEnabled && GameManager.Instance.LodLevel > GameManager.Instance.LateGameConst.LowerDeviceLodLevel)
		{
			_isSupportXRay = true;
		}
		if (IsElite)
		{
			MaterialAnimUtil.EnableActorWithRimLight(instance, thisObject, lightPos, SceneSettings.g_lightInfo, IsUseNormalTex, _rimColor, _customColor, _isSupportXRay);
		}
		else if (!IsUseNormalTex)
		{
			MaterialAnimUtil.EnableActor(instance, thisObject, lightPos, SceneSettings.g_lightInfo, _isSupportXRay);
		}
		for (int j = 0; j < _currentWeapon.Count; j++)
		{
			Attacker attacker = _currentWeapon[j] as Attacker;
			attacker.BaseValue = Hit_Params[(int)attacker._baseDamageType];
		}
		if (_needBorn)
		{
			ChangeState(EW_STATE_LIST.STATE_BORN);
		}
		else
		{
			ChangeState(EW_STATE_LIST.STATE_IDLE);
		}
		_isSpawned = true;
	}

	protected virtual IEnumerator STATE_HURT()
	{
		_currentState = EW_STATE_LIST.STATE_HURT;
		if (HasActionSwitchFlag(21))
		{
			_gravity = Physics.gravity;
		}
		int rr = (int)_currentState;
		ResetAttackCombo();
		float speedUp = 0f;
		bool isOnGround = false;
		float speedBack = 0f;
		_hurtAniOver = false;
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, HurtAniOver);
		Vector3 speedDirection = Vector3.zero;
		if (_hurtBase != null)
		{
			_hurtBase.CountHit(Mass, ref speedDirection, ref speedUp, ref speedBack, ref _currentAniCodeIdx, ref _threshold);
			if (CombatController.Instance.IsDragonLevel() && !CombatController.Instance.DragonNomalEnemy && base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && _beHitType == EW_HIT_TYPE.FORCE_KNOCK)
			{
				speedBack = 12f;
			}
			if (_beHitType == EW_HIT_TYPE.PARRYATT)
			{
			}
			UpdateRotation(180f, true, ref speedDirection);
			base.AniViewer.OnChangeState(_stateCode[rr].code[_currentAniCodeIdx]);
			_nextState = EW_STATE_LIST.STATE_THREADHOLD;
			_inState = true;
		}
		else
		{
			_nextState = EW_STATE_LIST.STATE_IDLE;
		}
		bool isKnockUp = false;
		float orgY = thisTransform.position.y;
		Vector3 speedUpDirection = new Vector3(0f, speedUp, 0f);
		if (speedUp > 0f)
		{
			isKnockUp = true;
			_charController.Move(new Vector3(0f, 0.1f, 0f));
			if (_beHitType != EW_HIT_TYPE.PARRYATT)
			{
				SetActionSwitchFlag(0);
			}
		}
		float timeLast = -1f;
		int dizzyPid = -1;
		if (_beHitType == EW_HIT_TYPE.FORCE_DOWN)
		{
			SetActionSwitchFlag(0);
			timeLast = _hurtBase._downTime;
		}
		else if (_beHitType == EW_HIT_TYPE.FORCE_UP)
		{
			thisTransform.position += new Vector3(0f, 0.8f, 0f); EW2U4NavAgent.NotifyTransform(thisTransform, 1); // CD-006 v6.1: 4.2.1 forwards the write to the agent at once
		}
		else if (_beHitType == EW_HIT_TYPE.FORCE_DIZZY)
		{
			timeLast = _hurtBase._dizzyTime;
			Vector3 pos = _hurtBase.transform.position;
			ParticleManager.Instance.InitPlayer(_hurtBase._dizzyEffect, -1f, ref pos, out dizzyPid);
			ParticleManager.Instance.PlayDirectly(dizzyPid);
		}
		if (_beHitType == EW_HIT_TYPE.FORCE_HURT || _beHitType == EW_HIT_TYPE.FORCE_KNOCK)
		{
			_beHitType = EW_HIT_TYPE.NORMAL;
		}
		while (_inState)
		{
			if (timeLast > 0f)
			{
				timeLast -= Time.deltaTime;
			}
			if (_charController.isGrounded())
			{
				if (speedUp > 0f && !isOnGround)
				{
					ClearActionSwitchFlag(0);
					isOnGround = true;
					if (!IsAlive)
					{
						_hurtBase.GetDeadAni(ref _currentAniCodeIdx, 2);
						base.AniViewer.OnChangeState(_stateCode[rr].code[_currentAniCodeIdx]);
					}
					else
					{
						_hurtBase.GetKnockFlyAni(ref _currentAniCodeIdx, 2);
						base.AniViewer.OnChangeState(_stateCode[rr].code[_currentAniCodeIdx]);
					}
				}
				if (speedBack > 0f)
				{
					if (isKnockUp)
					{
						speedBack = 0f;
					}
					speedUpDirection.y = -1f;
					_charController.SimpleMove(speedDirection * speedBack + speedUpDirection + _gravity);
					float reduceSpeed = 5f;
					if (speedBack < 5f)
					{
						reduceSpeed += 5f - speedBack;
					}
					speedBack -= reduceSpeed * Time.deltaTime;
				}
				ConsiderDodgeState();
			}
			else if (!isKnockUp)
			{
				if (speedBack > 0f)
				{
					speedUpDirection.y = -1f;
					_charController.Move(speedDirection * speedBack * Time.deltaTime + speedUpDirection * Time.deltaTime);
					float reduceSpeed2 = 5f;
					if (speedBack < 5f)
					{
						reduceSpeed2 += 5f - speedBack;
					}
					speedBack -= reduceSpeed2 * Time.deltaTime;
				}
				else
				{
					_charController.Move(_gravity);
				}
			}
			else
			{
				if (base.AniViewer.AllOver())
				{
					if (!IsAlive)
					{
						_hurtBase.GetDeadAni(ref _currentAniCodeIdx, 1);
						base.AniViewer.OnChangeState(_stateCode[rr].code[_currentAniCodeIdx]);
					}
					else
					{
						_hurtBase.GetKnockFlyAni(ref _currentAniCodeIdx, 1);
						base.AniViewer.OnChangeState(_stateCode[rr].code[_currentAniCodeIdx]);
					}
					_hurtAniOver = false;
				}
				float reduceSpeed3 = 1f;
				speedBack -= reduceSpeed3 * Time.deltaTime;
				if (speedBack < 0f)
				{
					speedBack = 0f;
				}
				if (speedUpDirection.y > 0f)
				{
					if (_beHitType == EW_HIT_TYPE.FORCE_UP)
					{
						speedUpDirection.y += _gravity.y * Time.deltaTime * 3f;
					}
					else
					{
						speedUpDirection.y += _gravity.y * Time.deltaTime;
					}
				}
				else if (_beHitType == EW_HIT_TYPE.FORCE_UP)
				{
					speedUpDirection.y += _gravity.y * Time.deltaTime * 4f;
				}
				else
				{
					speedUpDirection.y += _gravity.y * Time.deltaTime * 2f;
				}
				_charController.Move(speedUpDirection * Time.deltaTime + speedDirection * speedBack * Time.deltaTime);
			}
			if (base.AniViewer.AllOver())
			{
				_hurtAniOver = true;
			}
			if (((_hurtAniOver && timeLast <= 0f) || (_beHitType == EW_HIT_TYPE.FORCE_DIZZY && timeLast <= 0f)) && speedBack <= 0f && _charController.isGrounded())
			{
				if (!IsAlive)
				{
					if (isKnockUp)
					{
						SetNextState(EW_STATE_LIST.STATE_DESTORY);
					}
					else
					{
						SetNextState(EW_STATE_LIST.STATE_DIE);
					}
				}
				else if (isKnockUp || _beHitType == EW_HIT_TYPE.FORCE_DOWN)
				{
					SetNextState(EW_STATE_LIST.STATE_STAND);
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
		if (isKnockUp)
		{
			isKnockUp = false;
		}
		ParticleManager.Instance.StopParticle(dizzyPid, 0.2f);
		ClearActionSwitchFlag(0);
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		if (!_noHurtAction)
		{
			ClearActionSwitchFlag(7);
		}
		else
		{
			SetActionSwitchFlag(7);
		}
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			ClearActionSwitchFlag(7);
		}
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, HurtAniOver);
		if (_nextState != EW_STATE_LIST.STATE_RUN && _nextState != EW_STATE_LIST.STATE_STAND)
		{
			_moveSpeed = Vector3.zero;
		}
		if (HasActionSwitchFlag(21))
		{
			_gravity = Vector3.zero;
		}
		ChangeState(_nextState);
	}

	public virtual void ConsiderNextState(EW_STATE_LIST defaultState, bool condition)
	{
		if (_specialIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_RUN_SPECIAL);
		}
		else if (_defenseIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DEFENCE);
		}
		else if (_skillIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_SKILL);
		}
		else if (_dodgeIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_DODGE);
		}
		else if (_chargeIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_CHARGE);
		}
		else if (_attackIsPress)
		{
			SetNextState(EW_STATE_LIST.STATE_ATTACK);
		}
		else if (_directionKeyIsPress)
		{
			if (SetNextState(EW_STATE_LIST.STATE_RUN))
			{
				_directionKeyIsPress = true;
			}
		}
		else if (condition)
		{
			SetNextState(defaultState);
		}
	}

	protected void StandAniOver(int param)
	{
		AttackCanSwitch = true;
		ConsiderNextState(EW_STATE_LIST.STATE_IDLE, true);
	}

	protected virtual IEnumerator STATE_STAND()
	{
		_currentState = EW_STATE_LIST.STATE_STAND;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		CurrentAniCodeIdx = 0;
		base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, StandAniOver);
		while (_inState)
		{
			yield return null;
		}
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, StandAniOver);
		ChangeState(_nextState);
	}

	protected virtual IEnumerator STATE_PROVOCATE()
	{
		_currentState = EW_STATE_LIST.STATE_PROVOCATE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		CurrentAniCodeIdx = 0;
		base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx]);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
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

	public virtual void BornAniOver(int param)
	{
		if ((bool)_AI)
		{
			SetNextState(EW_STATE_LIST.STATE_RUN);
		}
		else if (HasActionSwitchFlag(20) && base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
		{
			SetNextState(EW_STATE_LIST.STATE_RUN);
		}
		else
		{
			SetNextState(EW_STATE_LIST.STATE_IDLE);
		}
		_isBornOver = true;
	}

	public void FaceToTargetSmooth()
	{
		if (_targetTransform != null)
		{
			Vector3 toDirection = _targetTransform.position - thisTransform.position;
			toDirection.y = 0f;
			EW2U4Xf.Normalize(ref toDirection);
			if (toDirection.sqrMagnitude > 0.9f)
			{
				Quaternion to = EW2U4Xf.FromToRotation(Vector3.forward, toDirection);
				to = EW2U4Xf.Slerp(EW2U4Xf.Rot(thisTransform), to, Glu.EngineCompat.EW2FrameRate.Factor(0.2f)); // CD-033: 0.2 per shipped 30 fps frame
				EW2U4Xf.SetRot(thisTransform, to);
			}
		}
	}

	public void FaceToTarget()
	{
		if (_targetTransform != null)
		{
			EW2U4Xf.SetForward(thisTransform, _targetTransform.position - thisTransform.position);
		}
	}

	public virtual void HandleBorn()
	{
	}

	protected virtual IEnumerator STATE_BORN()
	{
		if (IsElite)
		{
			MaterialAnimUtil.EnableActorWithRimLight(MaterialManager.Instance, thisObject, lightPos, SceneSettings.g_lightInfo, IsUseNormalTex, _rimColor, _customColor, false);
		}
		else if (!IsUseNormalTex)
		{
			MaterialAnimUtil.EnableActor(MaterialManager.Instance, thisObject, lightPos, SceneSettings.g_lightInfo, false);
		}
		_currentState = EW_STATE_LIST.STATE_BORN;
		if (HasActionSwitchFlag(21))
		{
			_gravity = Physics.gravity;
		}
		int rr = (int)_currentState;
		CurrentAniCodeIdx = 0;
		base.AniViewer.OnChangeState(_stateCode[rr].code[CurrentAniCodeIdx], true, 1f);
		ClearActionSwitchFlag(14);
		ClearActionSwitchFlag(11);
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		bool showBornEffect = false;
		SetActionSwitchFlag(0);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, BornAniOver);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
		int pid = -1;
		while (_inState)
		{
			if (_charController.isGrounded() && !showBornEffect)
			{
				Vector3 pos = thisTransform.position;
				ParticleManager.Instance.InitPlayer(_bornEffect, -1f, ref pos, out pid);
				ParticleManager.Instance.PlayDirectly(pid);
				showBornEffect = true;
				FaceToTarget();
				HandleBorn();
			}
			if (base.AniViewer.AllOver())
			{
				if ((bool)_AI)
				{
					SetNextState(EW_STATE_LIST.STATE_RUN);
				}
				else if (HasActionSwitchFlag(20) && base.IsMine)
				{
					SetNextState(EW_STATE_LIST.STATE_IDLE);
				}
			}
			yield return null;
		}
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, BornAniOver);
		ChangeGameSpeed(100);
		ClearActionSwitchFlag(0);
		if (HasActionSwitchFlag(21))
		{
			_gravity = Vector3.zero;
		}
		MaterialManager.Instance.SetMaterial(thisObject, EWShaderType.EWShaderType_XRay);
		if (IsElite)
		{
			MaterialAnimUtil.EnableActorWithRimLight(MaterialManager.Instance, thisObject, lightPos, SceneSettings.g_lightInfo, IsUseNormalTex, _rimColor, _customColor, _isSupportXRay);
		}
		else if (!IsUseNormalTex)
		{
			MaterialAnimUtil.EnableActor(MaterialManager.Instance, thisObject, lightPos, SceneSettings.g_lightInfo, _isSupportXRay);
		}
		ChangeState(_nextState);
	}

	protected virtual IEnumerator STATE_REVIVE()
	{
		return null;
	}

	protected virtual IEnumerator STATE_DIE()
	{
		CombatController.Instance.onReceiveEnemyKilled();
		_beHitType = EW_HIT_TYPE.NORMAL;
		HandleDie();
		_inState = true;
		while (_inState)
		{
			if (base.AniViewer == null || base.AniViewer.AllOver())
			{
				SetNextState(EW_STATE_LIST.STATE_DESTORY, true);
			}
			yield return null;
		}
		ChangeState(_nextState);
	}

	protected virtual void HandleDie()
	{
		_currentState = EW_STATE_LIST.STATE_DIE;
		thisObject.layer = EW_CONST.LAYER_DIE;
		int currentState = (int)_currentState;
		ResetAttackAndSkillCombo();
		_moveSpeed = Vector3.zero;
		CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[currentState].code[CurrentAniCodeIdx], true, 1f);
		}
		_inState = true;
		_moveSpeed = Vector3.zero;
		for (int i = 0; i < _dotID.Length; i++)
		{
			DotManager.Instance.ForceRemove(_dotID[i]);
			_dotID[i] = -1;
		}
		if (_bloodBar != null)
		{
			_bloodBar.OwnerDie();
		}
		string text = string.Empty;
		if (!_type.Equals("chest"))
		{
			if (_type.Equals("boss"))
			{
				text = "IDS_KILL_BOSS";
			}
			else if (_type.Equals("special") && GameManager.Instance.IsEndlessLevel() && !CombatController.Instance.IsDragonLevel())
			{
				text = "IDS_KILL_BOSS";
			}
		}
		if (text.Length > 0)
		{
			MessageController.Instance.ShowMessageNoName(MessageController.Instance.SHOW_INTERVAL, true, text, null);
		}
	}

	public bool HasEnoughPower(EW_STATE_LIST esl, out float pCost)
	{
		switch (esl)
		{
		case EW_STATE_LIST.STATE_SKILL:
			pCost = CurrentAttackSkill.CurrentRageCost;
			if (HasActionSwitchFlag(13) || HasActionSwitchFlag(3))
			{
				pCost = 0f;
			}
			if (PowerPoint >= pCost)
			{
				return true;
			}
			break;
		case EW_STATE_LIST.STATE_DEFENCE:
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				pCost = ((WarriorDefense)CurrentDefenseSkill).CurrentRagePrepareCostPvP;
				if (HasActionSwitchFlag(13) || HasActionSwitchFlag(3))
				{
					pCost = 0f;
				}
				if (PowerPoint >= pCost)
				{
					return true;
				}
			}
			break;
		}
		pCost = 0f;
		return false;
	}

	public bool HasEnoughStamina()
	{
		return StaminaPoint > GameManager.Instance.LateGameConst.StCost;
	}

	public bool HasEnoughStamina(EW_STATE_LIST esl, out float pCost)
	{
		if (esl == EW_STATE_LIST.STATE_DODGE)
		{
			pCost = GameManager.Instance.LateGameConst.StCost;
			if (HasActionSwitchFlag(3) || HasActionSwitchFlag(4))
			{
				pCost = 0f;
			}
			if (StaminaPoint >= pCost)
			{
				return true;
			}
		}
		pCost = 0f;
		return false;
	}

	protected void PlayParticleEffect(int esl)
	{
		switch ((EW_STATE_LIST)esl)
		{
		case EW_STATE_LIST.STATE_DEFENCE:
		{
			Attacker weapon = _currentWeapon[0] as Attacker;
			_defenseBase.PlayEffect(weapon);
			break;
		}
		case EW_STATE_LIST.STATE_SKILL:
		{
			Attacker attacker = _currentWeapon[0] as Attacker;
			Vector3 position = attacker._skillFireTransform.position;
			position.y = thisTransform.position.y + 0.01f;
			_allSkill[0].PlayHitEffect(0, position);
			break;
		}
		case EW_STATE_LIST.STATE_ATTACK:
		{
			Attacker attacker2 = _currentWeapon[0] as Attacker;
			Vector3 pos2 = attacker2._skillFireTransform.position;
			if (_allAttack[_currentAttackIdx]._fireTransform != null)
			{
				pos2 = _allAttack[_currentAttackIdx]._fireTransform.position;
			}
			else
			{
				pos2.y = thisTransform.position.y + 0.01f;
			}
			if (_allAttack[_currentAttackIdx].CurrentParticleEffect != null)
			{
				Transform anchor = null;
				if ((bool)_allAttack[_currentAttackIdx].CurrentParticleAnchor)
				{
					anchor = _allAttack[_currentAttackIdx].CurrentParticleAnchor;
				}
				bool currentParticleIsFollowTransform = _allAttack[_currentAttackIdx].CurrentParticleIsFollowTransform;
				int pid = -1;
				ParticleManager.Instance.PlayDirectly(_allAttack[_currentAttackIdx].CurrentParticleEffect, -1f, ref pos2, out pid, anchor);
				if (currentParticleIsFollowTransform)
				{
					ParticleManager.Instance.SetFollowTransform(pid, true);
				}
			}
			break;
		}
		case EW_STATE_LIST.STATE_BORN:
		{
			Vector3 pos = thisTransform.position;
			ParticleManager.Instance.PlayDirectly(_bornEffect, -1f, ref pos);
			break;
		}
		case EW_STATE_LIST.STATE_RUN:
			if (HasActionSwitchFlag(27))
			{
				_aniViewer._particleListArray.PlayParticle("tread_attack");
				SoundManager.Instance.PlaySoundEffectForceReplay("shake_ground");
			}
			break;
		case EW_STATE_LIST.STATE_IDLE:
		case EW_STATE_LIST.STATE_HURT:
		case EW_STATE_LIST.STATE_DIE:
		case EW_STATE_LIST.STATE_DESTORY:
		case EW_STATE_LIST.STATE_STAND:
			break;
		}
	}

	public void CharMoveByAni(bool sameToFace)
	{
		Vector3 forward = EW2U4Xf.Forward(thisTransform);
		forward.y = 0f;
		EW2U4Xf.Normalize(ref forward);
		float num = Mathf.Abs(_attackNodeTransform.localPosition.z) - _attackOffset;
		if (num < 0f)
		{
			num = 0f;
		}
		if (!sameToFace)
		{
			num = -num;
		}
		forward *= num;
		_attackOffset = Mathf.Abs(_attackNodeTransform.localPosition.z);
		forward.y = _gravity.y;
		_charController.Move(forward);
	}

	public void CharMoveDirectly(bool sameToFace, Vector3 speed)
	{
		_charController.Move(speed * Time.deltaTime);
		if (sameToFace)
		{
			speed.y = 0f;
			if (speed.sqrMagnitude > 0f)
			{
				EW2U4Xf.SetForward(thisTransform, speed);
			}
		}
	}

	protected virtual IEnumerator STATE_DEFENCE()
	{
		AttackEnd(6);
		_beHitType = EW_HIT_TYPE.NORMAL;
		_currentState = EW_STATE_LIST.STATE_DEFENCE;
		ResetAttackAndSkillCombo();
		float pCost = 0f;
		if (NetworkManager.Instance.IsPVPEnabled && HasEnoughPower(_currentState, out pCost))
		{
			PowerPoint -= pCost;
		}
		_defenseBase.ChangeStep(EW_DEFENCE_ACTION.PREPARE);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
		_attackOffset = 0f;
		_inState = true;
		while (_inState)
		{
			_defenseBase.UpdateLogic();
			yield return null;
		}
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.ChangeGameSpeed, ChangeGameSpeed);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, FireRangeDamage);
		_defenseBase.ChangeStep(EW_DEFENCE_ACTION.DISABLE);
		if (!_noHurtAction)
		{
			ClearActionSwitchFlag(7);
		}
		ChangeGameSpeed(100);
		AttackEnd(6);
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_THREADHOLD()
	{
		_currentState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		while (_inState)
		{
			yield return null;
		}
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_DESTORY()
	{
		thisObject.layer = EW_CONST.LAYER_DIE;
		_moveSpeed = Vector3.zero;
		_inState = true;
		_currentState = EW_STATE_LIST.STATE_DESTORY;
		float destroyTime = 2f;
		for (int i = 0; i < _dotID.Length; i++)
		{
			DotManager.Instance.ForceRemove(_dotID[i]);
			_dotID[i] = -1;
		}
		if (base.ObjectType != EW_OBJECT_TYPE.OBJ_MECHANISM)
		{
			MaterialManager.Instance.SetMaterial(thisObject, EWShaderType.EWShaderType_Dead);
			MaterialAnimUtil.FadeoutEffect(MaterialManager.Instance, thisObject, 0f, 2.5f);
		}
		if (_type.Equals("chest"))
		{
			DestroySelf();
			yield return null;
		}
		while (_inState)
		{
			if (destroyTime > 0f)
			{
				destroyTime -= Time.deltaTime;
				if (destroyTime <= 0f)
				{
					DestroySelf();
				}
			}
			yield return null;
		}
	}

	protected void DestroyBindComponents()
	{
		if (_bloodBar != null)
		{
			_bloodBar.Dismiss();
		}
		if (_monsterName != null)
		{
			_monsterName.Dismiss();
		}
		if (_arrow != null)
		{
			_arrow.Dismiss();
		}
		if (_networkcontroller != null)
		{
			if (GameObjectPool.Instance != null)
			{
				GameObjectPool.Instance.Release(_networkcontroller.gameObject);
			}
			_networkcontroller = null;
		}
	}

	protected void DestroySelf()
	{
		if (HasActionSwitchFlag(19))
		{
			if (PGSNetworkManager.UsingPGS)
			{
				if (PGSNetworkManager.Instance.IsServer)
				{
					SendRPC(base.gameObject.name, GetType().FullName, "OnRPCDestroyObject", RPCMode.All, base.Networkcontroller.guid);
				}
			}
			else if (NetworkManager.Instance._isServer)
			{
				SendRPC("OnRPCDestroyObject", RPCMode.All);
			}
		}
		else
		{
			OnDestroyObject();
		}
	}

	public void OnDestroyObject()
	{
		if (DeadNotification != null)
		{
			DeadNotification(base.gameObject);
			DeadNotification = null;
		}
		DestoryObject();
	}

	public virtual void OnDestroy()
	{
		StopAllCoroutines();
		DestoryObject();
		if (DotManager.Instance != null)
		{
			for (int i = 0; i < _dotID.Length; i++)
			{
				DotManager.Instance.ForceRemove(_dotID[i]);
				_dotID[i] = -1;
			}
		}
		if (MaterialManager.Instance != null)
		{
			MaterialManager.Instance.UnregisterMaterial(thisObject);
		}
		if (_attributeList != null)
		{
			if (base.ObjectType != EW_OBJECT_TYPE.OBJ_PLAYER && base.ObjectType != EW_OBJECT_TYPE.OBJ_MECHANISM)
			{
				_attributeList._attribute = null;
				_attributeList = null;
			}
			else
			{
				_attributeList = null;
			}
		}
		DeadNotification = null;
	}

	public virtual void DestoryObject()
	{
		if (base.AniViewer != null)
		{
			base.AniViewer.ResetAllInterface();
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsStart, AttackStart);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.AttackIsEnd, AttackEnd);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.RotateToTarget, RotateToTarget);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.PlayParticleEffect, PlayParticleEffect);
			base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireBullet, FireBullet);
		}
		if ((bool)_AI)
		{
			_AI.Reset();
		}
		MaterialManager instance = MaterialManager.Instance;
		if (instance != null)
		{
			MaterialAnimUtil.DisableActor(instance, thisObject);
		}
		DestroyBindComponents();
		_isSpawned = false;
		_inState = false;
	}

	private void UpdateMoveAndRotation()
	{
		if (HasActionSwitchFlag(14))
		{
			return;
		}
		if (_hit_params != null && !HasActionSwitchFlag(15))
		{
			_charController.Move(_moveSpeed * (Time.deltaTime * _hit_params[4] * _runSpeedScale) + _gravity);
		}
		if (!(EW2U4Xf.Normalized(_moveSpeed).sqrMagnitude > 0.9f) || HasActionSwitchFlag(16))
		{
			return;
		}
		Vector3 moveSpeed = _moveSpeed;
		moveSpeed.y = 0f;
		EW2U4Xf.Normalize(ref moveSpeed);
		if (moveSpeed.sqrMagnitude > 0.9f)
		{
			Quaternion to = EW2U4Xf.LookRotation(moveSpeed, Vector3.up);
			float num = 540f * Time.deltaTime;
			// CD-033 v4.1 (review 2026-12-11 m4): the gate counts per shipped 30 fps frame (540 x the shipped frame's game time > 1, i.e.
			// timeScale > 1/18): at 60 fps the raw gate failed under the dash slow motion (timeScale 0.1: 0.9) and moving actors stopped
			// steering, where the original turned them; the turn itself (num degrees) is already per time
			if (Glu.EngineCompat.EW2FrameRate.Shipped ? num > 1f : num / Glu.EngineCompat.EW2FrameRate.Frames > 1f)
			{
				EW2U4Xf.SetRot(thisTransform, EW2U4Xf.RotateTowards(EW2U4Xf.Rot(thisTransform), to, num));
			}
		}
	}

	protected void UpdateRotation()
	{
		UpdateRotation(ref _moveSpeed);
	}

	protected void UpdateRotation(ref Vector3 direction)
	{
		if (direction.sqrMagnitude > 0f && !HasActionSwitchFlag(16))
		{
			EW2U4Xf.SetForward(thisTransform, direction);
		}
	}

	protected void UpdateRotation(float angle, bool beForce, ref Vector3 direction)
	{
		if (direction.sqrMagnitude > 0f && (!HasActionSwitchFlag(16) || beForce))
		{
			EW2U4Xf.SetForward(thisTransform, direction);
			EW2U4Xf.Rotate(thisTransform, 0f, angle, 0f);
		}
	}

	protected virtual void Update()
	{
		if (!PGSNetworkManager.Instance.IsMultiplayerMode && CombatController._inPause)
		{
			return;
		}
		if (PGSNetworkManager.Instance.IsMultiplayerMode)
		{
			if (base.gameObject.tag == "Untagged" && base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
			{
				base.gameObject.tag = "enemy";
			}
			if ((bool)base.Networkcontroller)
			{
				PGSNetworkManager.Instance.ProcessNetworkSyncPacket(this);
			}
		}
		Vector3 zero = Vector3.zero;
		zero.y = -1f;
		UpdateMoveAndRotation();
		if (_reviveTime > 0f)
		{
			_reviveTime -= Time.deltaTime;
		}
		if (_shadow != null)
		{
			if (_charController.isGrounded())
			{
				zero.y = 0.1f;
				_shadow.position = thisTransform.position + zero;
			}
			else if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode && !base.IsMine && _currentState != EW_STATE_LIST.STATE_HURT)
			{
				zero.y = 0.1f;
				_shadow.position = thisTransform.position + zero;
			}
			else if (NetworkManager.Instance.IsMultiplayerEnabled && base.IsNetworkSyncEnabled && !base.IsMine && _currentState != EW_STATE_LIST.STATE_HURT)
			{
				zero.y = 0.1f;
				_shadow.position = thisTransform.position + zero;
			}
			else if (_useRayCastShadow)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(thisTransform.position, zero, out hitInfo, 30f, (int)EW_CONST.LAYER_PLANE_MASK))
				{
					zero.y = 0.1f;
					_shadow.position = hitInfo.point + zero;
				}
			}
			else
			{
				_shadow.position = _shadowPosition;
			}
		}
		if (!IsAlive)
		{
			if (null != _lootTrigger && !_drop && null != _attributeList && _attributeList.Data != null)
			{
				float monsterLootRate = _attributeList.Data._monsterLootRate;
				int monsterLootTime = _attributeList.Data._monsterLootTime;
				int lootType = _attributeList.Data._lootType;
				_lootTrigger.Loot(_id, lootType, monsterLootRate, monsterLootTime);
				_drop = true;
			}
			if (!_expIsAdd)
			{
				if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && null != _attributeList && _attributeList.Data != null && CombatController.Instance != null)
				{
					CombatController.Instance.EnemyDeadAddXp((int)_hit_params[33]);
				}
				_expIsAdd = true;
			}
		}
		if (_buttonInterval > 0f)
		{
			_buttonInterval -= Time.deltaTime;
		}
		if (_selfBufferEffect != null && _selfBufferEffect.Count > 0)
		{
			for (int i = 0; i < _selfBufferEffect.Count; i++)
			{
				_selfBufferEffect[i].Update(Time.deltaTime);
			}
		}
		if (NetworkManager.Instance.IsPVPEnabled && base.Networkcontroller != null && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
		{
			if (!CombatController.Instance.IsLevelStart)
			{
				if (base.Networkcontroller.lerpEnabled)
				{
					base.Networkcontroller.SetSyncUpdateLerpEnabled(false);
				}
			}
			else if (!base.Networkcontroller.lerpEnabled)
			{
				base.Networkcontroller.SetSyncUpdateLerpEnabled(true);
			}
		}
		if (base.IsMine)
		{
			_staminaRecoverTimeInterval += Time.deltaTime;
			if (_staminaRecoverTimeInterval > 1f)
			{
				StaminaPoint += GameManager.Instance.LateGameConst.StRecoverPerSec;
				_staminaRecoverTimeInterval = 0f;
			}
		}
	}

	public bool IsBuffEffecting(EW_BUFFER_TYPE type)
	{
		int index = 0;
		return IsBuffEffecting(type, ref index);
	}

	public bool IsBuffEffecting(EW_BUFFER_TYPE type, ref int index)
	{
		if (_selfBufferEffect != null && _selfBufferEffect.Count > 0)
		{
			for (int i = 0; i < _selfBufferEffect.Count; i++)
			{
				if (type == _selfBufferEffect[i].BufferType)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void StartDot(EW_HIT_DOT_TYPE_SET dotType, int idx, bool needPlayEffect)
	{
		switch (dotType)
		{
		case EW_HIT_DOT_TYPE_SET.FREEZE:
			ClearActionSwitchFlag(14);
			ClearActionSwitchFlag(11);
			if (DotManager.Instance.DotArray[idx].ValueTotal <= 1f)
			{
				SetActionSwitchFlag(14);
				MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtDotFreezeColor, DotManager.Instance.DotArray[idx].LifeTime);
				base.AniViewer.SetAniSpeed(0f);
				_charController.Move(Vector3.zero);
			}
			else
			{
				SetActionSwitchFlag(11);
			}
			if (needPlayEffect)
			{
				ParticleManager.Instance.PlayDirectly(DotManager.Instance.DotArray[idx].ParticleID);
			}
			break;
		case EW_HIT_DOT_TYPE_SET.FIRE:
			if (needPlayEffect)
			{
				ParticleManager.Instance.PlayDirectly(DotManager.Instance.DotArray[idx].ParticleID);
			}
			if (IsPlayerSelf)
			{
				MaterialManager.Instance.SetMaterial(thisObject, EWShaderType.EWShaderType_OnFire);
			}
			break;
		case EW_HIT_DOT_TYPE_SET.BLOOD:
			if (needPlayEffect)
			{
				ParticleManager.Instance.PlayDirectly(DotManager.Instance.DotArray[idx].ParticleID);
			}
			break;
		case EW_HIT_DOT_TYPE_SET.POISON:
			if (needPlayEffect)
			{
				ParticleManager.Instance.PlayDirectly(DotManager.Instance.DotArray[idx].ParticleID);
			}
			break;
		}
	}

	private void UpdateDot(EW_HIT_DOT_TYPE_SET dotType, float param1)
	{
		switch (dotType)
		{
		case EW_HIT_DOT_TYPE_SET.POISON:
		case EW_HIT_DOT_TYPE_SET.FIRE:
		case EW_HIT_DOT_TYPE_SET.BLOOD:
			if (!HasActionSwitchFlag(0) && !HasActionSwitchFlag(1) && !HasActionSwitchFlag(2) && !HasActionSwitchFlag(3))
			{
				ReduceHp(param1, "dot", false, dotType);
				if (!CheatManager._disableHitInfo)
				{
					Debug.Log("----------------------------------------------------------------------- ");
					Debug.Log(dotType.ToString() + " dot damage = " + param1);
					Debug.Log("Dot target = " + thisObject.name);
					Debug.Log("----------------------------------------------------------------------- ");
				}
				if (!IsAlive && base.IsMine)
				{
					SetNextState(EW_STATE_LIST.STATE_DIE);
				}
			}
			break;
		}
	}

	private void EndDot(EW_HIT_DOT_TYPE_SET dotType, int idx)
	{
		if (ParticleManager.Instance != null)
		{
			ParticleManager.Instance.StopParticle(DotManager.Instance.DotArray[idx].ParticleID, 0.3f);
		}
		if (!(DotManager.Instance != null))
		{
			return;
		}
		switch (dotType)
		{
		case EW_HIT_DOT_TYPE_SET.FREEZE:
			if (HasActionSwitchFlag(14) && IsAlive)
			{
				_moveSpeed = Vector3.zero;
				SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			ClearActionSwitchFlag(11);
			ClearActionSwitchFlag(14);
			if (DotManager.Instance.DotArray[idx].ValueTotal <= 1f)
			{
				base.AniViewer.SetAniSpeed(1f);
			}
			else
			{
				base.AniViewer.SetAniSpeed(1f);
			}
			break;
		case EW_HIT_DOT_TYPE_SET.FIRE:
			if (IsPlayerSelf && MaterialManager.Instance != null)
			{
				if (_isSupportXRay)
				{
					MaterialManager.Instance.SetMaterial(thisObject, EWShaderType.EWShaderType_XRay);
				}
				else
				{
					MaterialManager.Instance.SetMaterial(thisObject, EWShaderType.EWShaderType_Default);
				}
			}
			break;
		}
		DotManager.Instance.RemoveAt(idx);
	}

	public void AddDot(EW_HIT_DOT_TYPE_SET dotType, float p1, float p2)
	{
		if (HasActionSwitchFlag(2) || HasActionSwitchFlag(3) || HasActionSwitchFlag(0) || HasActionSwitchFlag(1) || HasActionSwitchFlag(22) || !IsAlive)
		{
			return;
		}
		int curIdx = -1;
		int num = 0;
		bool flag = true;
		bool flag2 = false;
		for (int i = 0; i < _dotID.Length; i++)
		{
			if (!flag2 && (_dotID[i] < 0 || DotManager.Instance.DotArray[_dotID[i]].DotType == EW_HIT_DOT_TYPE_SET.UNVALID))
			{
				num = i;
				curIdx = _dotID[i];
				flag2 = true;
			}
			if (_dotID[i] >= 0 && DotManager.Instance.DotArray[_dotID[i]].DotType == dotType)
			{
				flag = false;
			}
		}
		if (dotType != EW_HIT_DOT_TYPE_SET.FREEZE)
		{
		}
		if (flag)
		{
			DotManager.Instance.AddDot(dotType, p2, (int)p1, this, StartDot, UpdateDot, EndDot, curIdx, out _dotID[num]);
		}
	}

	public void AddAndLengthenDot(EW_HIT_DOT_TYPE_SET dotType, float p1, float p2)
	{
		if (HasActionSwitchFlag(2) || HasActionSwitchFlag(3) || HasActionSwitchFlag(0) || HasActionSwitchFlag(1) || HasActionSwitchFlag(22) || !IsAlive)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _dotID.Length; i++)
		{
			if (_dotID[i] >= 0 && DotManager.Instance.DotArray[_dotID[i]].DotType == dotType)
			{
				if (DotManager.Instance.DotArray[_dotID[i]].LifeTime < p1)
				{
					DotManager.Instance.DotArray[_dotID[i]].LifeTime += DotManager.Instance.DotRefreshTime;
				}
				if (DotManager.Instance.DotArray[_dotID[i]].ValuePerTimes < p2 / p1)
				{
					DotManager.Instance.DotArray[_dotID[i]].ValuePerTimes = p1 / p2;
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			AddDot(dotType, p1, p2);
		}
	}

	public void OnHurt(BulletBase bullet, Vector3 pos)
	{
		OnHurt(bullet, pos, bullet._hitType);
	}

	public virtual void DamageFromWho(float damage, ActionController ac)
	{
		if (base.IsMine && ac.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			PlayerWarrior playerWarrior = ac as PlayerWarrior;
			_damageFromPlayer[playerWarrior._NID] += damage;
		}
	}

	public virtual void ReduceHp(float changeValue, string killer, bool isCriticalHit, EW_HIT_DOT_TYPE_SET ehdt)
	{
		if (HasActionSwitchFlag(4))
		{
			changeValue = 0f;
		}
		if (base.IsMine)
		{
			HitPoint -= changeValue;
		}
		if (TutorialManager.Instance.IsTutorialLevel && IsPlayerSelf && HitPoint < 2f)
		{
			HitPoint = 2f;
		}
		if (ConsoleManager.Instance.IsActive)
		{
		}
		_killer = killer;
		if (IsPlayerSelf)
		{
			GameManager.Instance.DamageTotal++;
		}
		if (base.ObjectType == EW_OBJECT_TYPE.OBJ_MECHANISM)
		{
			return;
		}
		if (isCriticalHit)
		{
			MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtCriticalFlashColor, GameManager.Instance.LateGameConst.HurtFlashTime);
		}
		else if (killer == "dot")
		{
			switch (ehdt)
			{
			case EW_HIT_DOT_TYPE_SET.FREEZE:
				break;
			case EW_HIT_DOT_TYPE_SET.POISON:
				MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtDotPoisonColor, GameManager.Instance.LateGameConst.HurtFlashTime);
				break;
			case EW_HIT_DOT_TYPE_SET.FIRE:
				MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtDotFireColor, GameManager.Instance.LateGameConst.HurtFlashTime);
				break;
			case EW_HIT_DOT_TYPE_SET.BLOOD:
				MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtDotBloodColor, GameManager.Instance.LateGameConst.HurtFlashTime);
				break;
			default:
				MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtFlashColor, GameManager.Instance.LateGameConst.HurtFlashTime);
				break;
			}
		}
		else
		{
			MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtFlashColor, GameManager.Instance.LateGameConst.HurtFlashTime);
		}
	}

	private void OnHurt(BulletBase bullet, Vector3 pos, EW_HIT_TYPE eht)
	{
		if (HasActionSwitchFlag(2) || HasActionSwitchFlag(3) || HasActionSwitchFlag(0) || HasActionSwitchFlag(1) || !IsAlive || _reviveTime > 0f || bullet._owner == this || bullet._isOnWebEffect || bullet._isOnDotEffect)
		{
			return;
		}
		float damageTotal = 0f;
		if (HasActionSwitchFlag(0) || HasActionSwitchFlag(1) || _hurtID == bullet._attackID || !bullet.CanHit)
		{
			return;
		}
		if (HasActionSwitchFlag(10))
		{
			Vector3 direction = bullet.FirePoint - thisTransform.position;
			if (bullet._owner != null && bullet._owner.IsAlive)
			{
				direction = bullet._owner.thisTransform.position - thisTransform.position;
			}
			if (!Onblock(bullet._attackID, direction, true))
			{
				bullet.CountHit(this, AddDot, out damageTotal);
				ReduceHp(damageTotal, "bullet", false, EW_HIT_DOT_TYPE_SET.UNVALID);
				if (bullet._owner != null)
				{
					DamageFromWho(damageTotal, bullet._owner);
				}
				if (!IsAlive && base.IsMine)
				{
					SetNextState(EW_STATE_LIST.STATE_DIE);
				}
			}
			bullet.OnBlock();
		}
		else
		{
			bullet.CountHit(this, AddDot, out damageTotal);
			bullet.HitTimesCurrentFrame = 0;
			CountHurt(damageTotal, bullet._owner, bullet._attackID, bullet._hitEffectTime, eht, false, bullet, false);
			if (_beHitType != EW_HIT_TYPE.PARRYATT)
			{
				BulletBase.PlayHitEffect(bullet, base.ObjectType, ref pos);
			}
		}
	}

	public void OnHurt(Attacker attacker, Vector3 pos)
	{
		bool canBlock;
		bool isBlock;
		bool isCriticalHit;
		float damage;
		EW_HIT_DAMAGE_TYPE damageType;
		if (CountDamage(attacker, attacker.HitType, out canBlock, out isBlock, out isCriticalHit, out damage, out damageType))
		{
			OnHurt(attacker, pos, attacker.HitType, canBlock, isBlock, isCriticalHit, damage, damageType);
		}
	}

	private bool checkWhenPvP(EW_HIT_TYPE eht)
	{
		return !NetworkManager.Instance.IsPVPEnabled || eht == EW_HIT_TYPE.FORCE_BACK;
	}

	private void CountNewHitType(EW_HIT_TYPE eht, out EW_HIT_TYPE newHitType, out bool inHit, EW_HIT_TYPE srcType)
	{
		if ((HasActionSwitchFlag(7) && eht == EW_HIT_TYPE.NORMAL) || HasActionSwitchFlag(8) || (HasActionSwitchFlag(9) && (eht == EW_HIT_TYPE.FORCE_BACK || eht == EW_HIT_TYPE.FORCE_HURT)) || (eht < _beHitType && srcType != EW_HIT_TYPE.FORCE_BACK) || (eht == EW_HIT_TYPE.FORCE_DIZZY && srcType == EW_HIT_TYPE.FORCE_DIZZY) || (eht == EW_HIT_TYPE.FORCE_DOWN && srcType == EW_HIT_TYPE.FORCE_DOWN) || (eht == EW_HIT_TYPE.FORCE_UP && srcType == EW_HIT_TYPE.FORCE_UP) || HasActionSwitchFlag(14))
		{
			newHitType = srcType;
			inHit = false;
			return;
		}
		if (!IsAlive && (eht != EW_HIT_TYPE.FORCE_KNOCK || eht == EW_HIT_TYPE.FORCE_UP))
		{
			eht = EW_HIT_TYPE.NORMAL;
		}
		newHitType = eht;
		inHit = true;
	}

	private void AddHitBackList(ActionController ac)
	{
		for (int i = 0; i < _hitBackList.Length; i++)
		{
			if (_hitBackList[i] == null)
			{
				_hitBackList[i] = ac;
				break;
			}
			if (_hitBackList[i] == ac)
			{
				break;
			}
		}
	}

	private void RemoveHitBackList(ActionController ac)
	{
		for (int i = 0; i < _hitBackList.Length; i++)
		{
			if (_hitBackList[i] == ac)
			{
				_hitBackList[i] = null;
				for (int j = i; j < _hitBackList.Length - 1; j++)
				{
					_hitBackList[j] = _hitBackList[j + 1];
				}
				_hitBackList[_hitBackList.Length - 1] = null;
				break;
			}
		}
	}

	private void UpdateHitBackList(Vector3 movement)
	{
		for (int i = 0; i < _hitBackList.Length; i++)
		{
			if (_hitBackList[i] != null && _hitBackList[i].IsAlive)
			{
				Vector3 vector = _hitBackList[i].thisTransform.position - thisTransform.position;
				vector.y = 0f;
				_hitBackList[i]._charController.Move(movement);
				EW2U4Xf.SetForward(_hitBackList[i].thisTransform, -EW2U4Xf.Forward(thisTransform));
			}
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.collider is CharacterController)
		{
			return; // CD-032: Unity 4.2.1 reports no controller-against-controller hits (ControllerHitReport::onControllerHit records nothing)
		}
		if (_currentState == EW_STATE_LIST.STATE_SKILL)
		{
			ActionController component = hit.collider.gameObject.GetComponent<ActionController>();
			if (component != null && component._canBlockHitBack)
			{
				_canMoveInskill = false;
			}
		}
		else
		{
			if (_currentState != EW_STATE_LIST.STATE_RUN || base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY)
			{
				return;
			}
			ActionController component2 = hit.collider.gameObject.GetComponent<ActionController>();
			if (!(component2 != null) || component2.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || !(_targetTransform != null))
			{
				return;
			}
			Vector3 vector = component2.thisTransform.position - _targetTransform.position;
			vector.y = 0f;
			Vector3 vector2 = thisTransform.position - _targetTransform.position;
			vector2.y = 0f;
			if (vector.sqrMagnitude < vector2.sqrMagnitude)
			{
				vector2 = thisTransform.position - component2.thisTransform.position;
				vector2.y = 0f;
				float z = vector2.z;
				vector2.z = vector2.x;
				vector2.x = z;
				EW2U4Xf.Normalize(ref vector2);
				if ((bool)_AI)
				{
					_AI.CommandEvent(COMMAND_TYPE.STICK_PRESS, vector2);
				}
			}
		}
	}

	public void ClearHitBackList()
	{
		for (int i = 0; i < _hitBackList.Length; i++)
		{
			_hitBackList[i] = null;
		}
	}

	private bool Onblock(int id, Vector3 direction, bool isBullet)
	{
		_hurtID = id;
		return _defenseBase.Onblock(ref direction, isBullet);
	}

	public float GetNewDamageByBuffEffect(float damageTotal)
	{
		float num = 0f;
		float num2 = 0f;
		if (HasActionSwitchFlag(28) && HasActionSwitchFlag(24))
		{
			num = BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.POTION_ADD_ATTACK);
		}
		if (!HasActionSwitchFlag(28) && HasActionSwitchFlag(24))
		{
			num2 = BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.ATTACK) - BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.SUB_ATTACK);
		}
		damageTotal += damageTotal * (num + num2);
		return damageTotal;
	}

	public float GetNewDefenseByBuffEffect(float defenseTotal)
	{
		float num = 0f;
		float num2 = 0f;
		if (HasActionSwitchFlag(28) && HasActionSwitchFlag(25))
		{
			num = BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.POTION_ADD_DEFENSE);
		}
		if (!HasActionSwitchFlag(28) && HasActionSwitchFlag(25))
		{
			num2 = BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.DEFENSE) - BufferEffect.GetBufferEffectPercentValue(this, EW_BUFFER_TYPE.SUB_DEFENSE);
		}
		defenseTotal += defenseTotal * (num + num2);
		return defenseTotal;
	}

	private void CountHurt(float damage, ActionController ac, int hurtID, float effectTime, EW_HIT_TYPE eht, bool isCriticalHit, object orgObj, bool needDumping)
	{
		ConsoleManager.Instance.OutputToConsole(ac.thisObject.name + " damage to " + thisObject.name + " = " + damage, EW_OUTPUT_TYPE.DAMAGE);
		DamageFromWho(damage, ac);
		ReduceHp(damage, ac._id, isCriticalHit, EW_HIT_DOT_TYPE_SET.UNVALID);
		ac.EventHitTarget();
		PowerPoint += GameManager.Instance.LateGameConst.MPGetWhenHurt;
		_hurtID = hurtID;
		if (_AI != null)
		{
			_AI.SetThreat(damage, ac);
		}
		if (IsAlive)
		{
			ac._isHitPlayer = true;
		}
		bool inHit = true;
		CountNewHitType(eht, out _beHitType, out inHit, _beHitType);
		if (inHit)
		{
			if (_beHitType > EW_HIT_TYPE.NORMAL && IsPlayerSelf)
			{
				ComboCounter.Instance.CurrentCount = 0;
			}
			if (_beHitType == EW_HIT_TYPE.FORCE_BACK && thisObject.tag != "dragon" && thisObject.tag != "crystal")
			{
				if (orgObj.GetType().ToString() == "BulletBase")
				{
					BulletBase bulletBase = (BulletBase)orgObj;
					bulletBase.AddHitBackList(this);
				}
				else
				{
					ac.AddHitBackList(this);
				}
			}
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				if (_currentState == EW_STATE_LIST.STATE_CHARGE)
				{
					if (!_isSubChargeThreshold)
					{
						_threshold = _chargeThresHoldMax;
						_isSubChargeThreshold = true;
					}
				}
				else
				{
					if (_isSubChargeThreshold)
					{
						_threshold = _thresholdMax;
					}
					_isSubChargeThreshold = false;
				}
			}
			if (damage < _threshold && eht == EW_HIT_TYPE.NORMAL)
			{
				_threshold -= damage;
				if (!IsAlive && base.IsMine)
				{
					SetNextState(EW_STATE_LIST.STATE_DIE);
				}
			}
			else
			{
				_threshold -= damage;
				if (_hurtBase != null)
				{
					_hurtBase._hitInfo.AttackTransform = ac.thisTransform;
					_hurtBase._hitInfo.SelfHitpoint = HitPoint;
					_hurtBase._hitInfo.Damage = damage;
					_hurtBase._hitInfo.ThresHold = _threshold;
					_hurtBase._hitInfo.BeHitType = _beHitType;
					if (_beHitType == EW_HIT_TYPE.FORCE_DIZZY)
					{
						_hurtBase._dizzyTime = effectTime;
					}
				}
				if (damage < _thresholdMax || _hurtBase._hitInfo.FlySpeedUp <= 0f || _beHitType == EW_HIT_TYPE.FORCE_DIZZY || _beHitType == EW_HIT_TYPE.FORCE_DOWN || _beHitType == EW_HIT_TYPE.FORCE_HURT)
				{
					if (!IsAlive)
					{
						if (base.IsMine)
						{
							SetNextState(EW_STATE_LIST.STATE_DIE);
						}
					}
					else if (base.IsMine)
					{
						SetNextState(EW_STATE_LIST.STATE_HURT);
					}
				}
				else
				{
					if (!IsAlive && base.IsMine)
					{
						thisObject.layer = EW_CONST.LAYER_DIE;
					}
					if (base.IsMine)
					{
						SetNextState(EW_STATE_LIST.STATE_HURT);
					}
				}
			}
		}
		else if (!IsAlive && base.IsMine)
		{
			SetNextState(EW_STATE_LIST.STATE_DIE);
		}
		if (needDumping)
		{
			if ((bool)ac.AniViewer && !_inGameTimeScale && ac._useDual)
			{
				ac.AniViewer.SlowDownAnimation(GameManager.Instance.LateGameConst.DualDumpingSUp, GameManager.Instance.LateGameConst.DualDumpingSDown, GameManager.Instance.LateGameConst.DualDumpingSMin, GameManager.Instance.LateGameConst.DualDumpingSMinTime);
			}
			else if ((bool)ac.AniViewer && !_inGameTimeScale && !ac._useDual)
			{
				ac.AniViewer.SlowDownAnimation(GameManager.Instance.LateGameConst.HeavyDumpingSUp, GameManager.Instance.LateGameConst.HeavyDumpingSDown, GameManager.Instance.LateGameConst.HeavyDumpingSMin, GameManager.Instance.LateGameConst.HeavyDumpingSMinTime);
			}
		}
	}

	private bool CountDamage(Attacker attacker, EW_HIT_TYPE eht, out bool canBlock, out bool isBlock, out bool isCriticalHit, out float damage, out EW_HIT_DAMAGE_TYPE damageType)
	{
		isCriticalHit = false;
		canBlock = false;
		isBlock = false;
		damage = 0f;
		damageType = EW_HIT_DAMAGE_TYPE.PHYSICAL;
		if (!IsAlive || _reviveTime > 0f || !_isSpawned)
		{
			return false;
		}
		if (HasActionSwitchFlag(0) || HasActionSwitchFlag(1) || _hurtID == attacker._attackID)
		{
			return false;
		}
		if (eht == EW_HIT_TYPE.PARRYATT)
		{
			ClearActionSwitchFlag(0);
			ClearActionSwitchFlag(8);
		}
		attacker.CountHit(this, attacker.Owner._damageSet, out damage, out isCriticalHit, out damageType);
		return true;
	}

	public void OnHurt(Attacker attacker, Vector3 pos, EW_HIT_TYPE eht, bool canBlock, bool isBlock, bool isCriticalHit, float damage, EW_HIT_DAMAGE_TYPE damageType)
	{
		if (_defenseBase != null && _defenseBase.CanBlock())
		{
			canBlock = true;
			isBlock = Onblock(attacker._attackID, attacker.Owner.thisTransform.position - thisTransform.position, false);
		}
		if (canBlock)
		{
			if (!isBlock)
			{
				attacker.HitPlayer(this, AddDot);
				ReduceHp(damage, attacker.Owner._id, isCriticalHit, EW_HIT_DOT_TYPE_SET.UNVALID);
				DamageFromWho(damage, attacker.Owner);
				if (!IsAlive && base.IsMine)
				{
					SetNextState(EW_STATE_LIST.STATE_DIE);
				}
			}
			else
			{
				_defenseBase.BlockTarget(attacker, eht);
			}
			return;
		}
		attacker.HitPlayer(this, AddDot);
		CountHurt(damage, attacker.Owner, attacker._attackID, attacker._hitEffectTime, eht, isCriticalHit, attacker.Owner, true);
		if (_beHitType != EW_HIT_TYPE.PARRYATT)
		{
			if (_id.Contains("Dragon_crystal"))
			{
				attacker.PlayHitSFX(isCriticalHit);
			}
			else
			{
				attacker.PlayHitEffect(base.ObjectType, ref pos, isCriticalHit, damageType);
			}
		}
	}

	public virtual void OnMechanismCure(float curePoint)
	{
		OnCure(curePoint);
	}

	public virtual void OnCure(float curePoint)
	{
		HitPoint += curePoint;
	}

	public virtual void OnPowerFull(float point)
	{
		PowerPoint += point;
	}

	public void EventHitTarget()
	{
		if (_currentState != EW_STATE_LIST.STATE_SKILL && _currentState != EW_STATE_LIST.STATE_DEFENCE && _currentState != EW_STATE_LIST.STATE_CHARGE)
		{
			PowerPoint += GameManager.Instance.LateGameConst.MPGetWhenAttack + ComboCounter.Instance.CurrentPowerPointIncrease;
		}
		if (_currentState == EW_STATE_LIST.STATE_DASH)
		{
			_dashBase._isHitTarget = true;
		}
	}

	public void OnHurtRegion(Attacker attacker, EW_HIT_TYPE eht)
	{
		if (attacker.Owner == this)
		{
			return;
		}
		if (eht == EW_HIT_TYPE.PARRYATT)
		{
			ClearActionSwitchFlag(0);
		}
		if (HasActionSwitchFlag(2) || HasActionSwitchFlag(3) || HasActionSwitchFlag(0) || HasActionSwitchFlag(1))
		{
			return;
		}
		EW_HIT_DAMAGE_TYPE damageType = EW_HIT_DAMAGE_TYPE.PHYSICAL;
		bool canBlock;
		bool isBlock;
		bool isCriticalHit;
		float damage;
		if (HasActionSwitchFlag(20) && attacker.Owner.IsNetworkSyncEnabled && base.IsNetworkSyncEnabled && attacker.Owner.IsMine)
		{
			int num = 0;
			for (int i = 0; i < attacker.Owner._currentWeapon.Count; i++)
			{
				if (attacker == (Attacker)attacker.Owner._currentWeapon[i])
				{
					num = i;
					break;
				}
			}
			if (CountDamage(attacker, eht, out canBlock, out isBlock, out isCriticalHit, out damage, out damageType))
			{
				if (PGSNetworkManager.UsingPGS)
				{
					SendRPC(base.gameObject.name, GetType().FullName, "OnNetworkHurt", RPCMode.All, attacker.Owner.name, (!(attacker.Owner.Networkcontroller != null)) ? null : attacker.Owner.Networkcontroller.guid, base.Networkcontroller.guid, thisTransform.position, damage, (int)eht, num, isCriticalHit, (int)damageType);
				}
				else if (NetworkManager.Instance.IsPhotonEnabled)
				{
					int viewID = attacker.Owner.Networkcontroller._thisPhotonViewRPC.viewID;
					SendRPC("OnRPCHurtPhoton", RPCMode.All, viewID, thisTransform.position, damage, (int)eht, num, isCriticalHit, (int)damageType);
				}
				else
				{
					NetworkViewID viewID2 = attacker.Owner.Networkcontroller._thisNetworkViewRPC.viewID;
					SendRPC("OnRPCHurtUnity", RPCMode.All, viewID2, thisTransform.position, damage, (int)eht, num, isCriticalHit, (int)damageType);
				}
			}
		}
		else if (CountDamage(attacker, eht, out canBlock, out isBlock, out isCriticalHit, out damage, out damageType))
		{
			OnHurt(attacker, thisTransform.position, eht, canBlock, isBlock, isCriticalHit, damage, damageType);
		}
	}

	public void OnHurtRegion(Attacker attacker)
	{
		OnHurtRegion(attacker, EW_HIT_TYPE.NORMAL);
	}

	public void OnHurtRegion(BulletBase bullet, EW_HIT_TYPE eht)
	{
		OnHurt(bullet, thisTransform.position, eht);
	}

	public void OnHurtRegion(BulletBase bullet)
	{
		OnHurtRegion(bullet, EW_HIT_TYPE.NORMAL);
	}

	private void OnTriggerExit(Collider collision)
	{
		if (collision.gameObject.layer == EW_CONST.LAYER_WEB && _currentState == EW_STATE_LIST.STATE_RUN)
		{
			_runSpeedScale = GameManager.Instance.LateGameConst.InWebSpeed;
			_inWebTime = GameManager.Instance.LateGameConst.InWebTime;
			return;
		}
		MessageReciever component = collision.gameObject.GetComponent<MessageReciever>();
		if (component == null)
		{
			return;
		}
		if (component.parent != null && component.parent.ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK)
		{
			if (_currentState == EW_STATE_LIST.STATE_HURT && _beHitType == EW_HIT_TYPE.FORCE_BACK)
			{
				Attacker parent = component.parent;
				if (parent.HitType == EW_HIT_TYPE.FORCE_BACK)
				{
					parent.Owner.RemoveHitBackList(this);
				}
			}
		}
		else
		{
			if (!(component._bParent != null) || component._bParent.ObjectType != EW_OBJECT_TYPE.OBJ_BULLET)
			{
				return;
			}
			BulletBase bParent = component._bParent;
			if (bParent._hitType == EW_HIT_TYPE.FORCE_BACK)
			{
				bParent.RemoveHitBackList(this);
			}
			if (bParent._isOnWebEffect && _currentState == EW_STATE_LIST.STATE_RUN)
			{
				if (!HasActionSwitchFlag(11) && !HasActionSwitchFlag(14))
				{
					_runSpeedScale = 1f;
				}
				_inWebTime = 0f;
			}
		}
	}

	private void OnTriggerStay(Collider collision)
	{
		if (!EW2U4TriggerStay.AllowStay(this, collision)) return;   // CD-077: 4.2.1 sends no Stay in a pair's Enter step (D1)
		if (HasActionSwitchFlag(2) || HasActionSwitchFlag(3))
		{
			return;
		}
		if (collision.gameObject.layer == EW_CONST.LAYER_WEB && _currentState == EW_STATE_LIST.STATE_RUN)
		{
			_runSpeedScale = GameManager.Instance.LateGameConst.InWebSpeed;
			_inWebTime = GameManager.Instance.LateGameConst.InWebTime;
			return;
		}
		MessageReciever component = collision.gameObject.GetComponent<MessageReciever>();
		if (!(component == null) && component._bParent != null && component._bParent.ObjectType == EW_OBJECT_TYPE.OBJ_BULLET)
		{
			BulletBase bParent = component._bParent;
			if (bParent._isOnWebEffect && _currentState == EW_STATE_LIST.STATE_RUN)
			{
				_runSpeedScale = GameManager.Instance.LateGameConst.InWebSpeed;
				_inWebTime = GameManager.Instance.LateGameConst.InWebTime;
			}
			if (bParent._isOnDotEffect)
			{
				AddAndLengthenDot(bParent._dotType, bParent._dotTime, bParent._dotValueTotal);
			}
		}
	}

	private void OnTriggerEnter(Collider collision)
	{
		EW2U4TriggerStay.NoteEnter(this, collision);   // CD-077 (D1)
		if (HasActionSwitchFlag(2) || HasActionSwitchFlag(3))
		{
			return;
		}
		if (collision.gameObject.layer == EW_CONST.LAYER_WEB && _currentState == EW_STATE_LIST.STATE_RUN)
		{
			_runSpeedScale = GameManager.Instance.LateGameConst.InWebSpeed;
			_inWebTime = GameManager.Instance.LateGameConst.InWebTime;
			return;
		}
		MessageReciever component = collision.gameObject.GetComponent<MessageReciever>();
		if (component == null)
		{
			return;
		}
		if (component.parent != null && component.parent.ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK)
		{
			Attacker parent = component.parent;
			if (parent.Owner == this)
			{
				return;
			}
			Vector3 position = thisTransform.position;
			if (HasActionSwitchFlag(20) && parent.Owner.IsNetworkSyncEnabled)
			{
				if (!base.IsNetworkSyncEnabled || !parent.Owner.IsMine)
				{
					return;
				}
				int num = 0;
				for (int i = 0; i < parent.Owner._currentWeapon.Count; i++)
				{
					if (parent == (Attacker)parent.Owner._currentWeapon[i])
					{
						num = i;
						break;
					}
				}
				EW_HIT_TYPE hitType = parent.HitType;
				EW_HIT_DAMAGE_TYPE damageType = EW_HIT_DAMAGE_TYPE.PHYSICAL;
				bool canBlock;
				bool isBlock;
				bool isCriticalHit;
				float damage;
				if (CountDamage(parent, hitType, out canBlock, out isBlock, out isCriticalHit, out damage, out damageType))
				{
					if (PGSNetworkManager.UsingPGS)
					{
						SendRPC(base.gameObject.name, GetType().FullName, "OnNetworkHurt", RPCMode.All, parent.Owner.name, (!(parent.Owner.Networkcontroller != null)) ? null : parent.Owner.Networkcontroller.guid, base.Networkcontroller.guid, thisTransform.position, damage, (int)hitType, num, isCriticalHit, (int)damageType);
					}
					else if (NetworkManager.Instance.IsPhotonEnabled)
					{
						int viewID = parent.Owner.Networkcontroller._thisPhotonViewRPC.viewID;
						SendRPC("OnRPCHurtPhoton", RPCMode.All, viewID, position, damage, (int)hitType, num, isCriticalHit, (int)damageType);
					}
					else
					{
						NetworkViewID viewID2 = parent.Owner.Networkcontroller._thisNetworkViewRPC.viewID;
						SendRPC("OnRPCHurtUnity", RPCMode.All, viewID2, position, damage, (int)hitType, num, isCriticalHit, (int)damageType);
					}
				}
			}
			else
			{
				if (base.ObjectType == EW_OBJECT_TYPE.OBJ_MECHANISM)
				{
					parent.Owner.Hit_Params[17] = 1f;
				}
				OnHurt(parent, position);
			}
		}
		else if (component._bParent != null && component._bParent.ObjectType == EW_OBJECT_TYPE.OBJ_BULLET)
		{
			BulletBase bParent = component._bParent;
			if (bParent._isOnWebEffect && _currentState == EW_STATE_LIST.STATE_RUN)
			{
				_runSpeedScale = GameManager.Instance.LateGameConst.InWebSpeed;
				_inWebTime = GameManager.Instance.LateGameConst.InWebTime;
			}
			else
			{
				Vector3 position2 = thisTransform.position;
				OnHurt(bParent, position2);
			}
		}
	}

	protected void SetRenderQueue(Transform model, int renderQueue)
	{
		Transform[] componentsInChildren = model.GetComponentsInChildrenU4<Transform>();
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.gameObject.GetComponent<Renderer>() != null)
			{
				for (int j = 0; j < transform.gameObject.GetComponent<Renderer>().materials.Length; j++)
				{
					transform.gameObject.GetComponent<Renderer>().materials[j].renderQueue = renderQueue;
					{ Material m079 = transform.gameObject.GetComponent<Renderer>().materials[j]; Glu.EngineCompat.EW2U4XRayQueue.Forget(m079); Glu.EngineCompat.EW2U4XRayQueue.Apply(m079); } // CD-079 (one .materials read, final audit c-5)
				}
			}
		}
	}

	protected virtual void InitEquip(GameObject prototype, EW_EQUIP_TYPE equipPart)
	{
		if (prototype != null)
		{
			_equiptInstance[(int)equipPart] = UnityEngine.Object.Instantiate(prototype) as GameObject;
		}
		else
		{
			_equiptInstance[(int)equipPart] = null;
		}
	}

	public void EquipAllIds(string[] equipmentIds, int weaponLv)
	{
		int num = 10;
		if (equipmentIds != null && equipmentIds.Length == num)
		{
			GameObject[] equipments = new GameObject[num];
			GameManager.Instance.PlayerProfile.GetEquipmentInstanceWithIds(equipments, equipmentIds, weaponLv);
			EquipAllIntance(equipments);
		}
	}

	public void EquipAllIntance(GameObject[] equipments)
	{
		for (int i = 0; i < 10; i++)
		{
			InitEquipInstance(equipments[i], (EW_EQUIP_TYPE)i);
		}
		GetEquipLogic(ref _equiptInstance, 0);
		EquitWeaponAndArmorModule();
	}

	protected void InitEquipInstance(GameObject prototype, EW_EQUIP_TYPE equipPart)
	{
		if (prototype != null)
		{
			_equiptInstance[(int)equipPart] = prototype;
		}
		else
		{
			_equiptInstance[(int)equipPart] = null;
		}
	}

	protected virtual void DestoryEquips(GameObject[] equipList)
	{
	}

	protected virtual void ForecUpdateAllEquipsAndData(GameObject[] equipments)
	{
	}

	protected virtual void InitEquips()
	{
		InitEquip(_helm, EW_EQUIP_TYPE.HELM);
		InitEquip(_breast, EW_EQUIP_TYPE.BREAST);
		InitEquip(_shoulder, EW_EQUIP_TYPE.SHOUDER);
		InitEquip(_arm, EW_EQUIP_TYPE.ARM);
		InitEquip(_leg, EW_EQUIP_TYPE.LEG);
		InitEquip(_weapon11, EW_EQUIP_TYPE.WEAPON_1_1);
		InitEquip(_weapon12, EW_EQUIP_TYPE.WEAPON_1_2);
		InitEquip(_weapon21, EW_EQUIP_TYPE.WEAPON_2_1);
		InitEquip(_weapon22, EW_EQUIP_TYPE.WEAPON_2_2);
		InitEquip(_weaponSp, EW_EQUIP_TYPE.WEAPON_SP);
		GetEquipLogic(ref _equiptInstance, 0);
		EquitWeaponAndArmorModule();
	}

	public void LevelUpTo(int level)
	{
	}

	protected void GetEquipLogic(ref GameObject[] equipInstances, int currentWeaponSet)
	{
		if (!base.IsMine)
		{
			Debug.Log("GetEquipLogic.......");
		}
		for (int i = 0; i < _equip.Length; i++)
		{
			if (equipInstances[i] != null)
			{
				if (currentWeaponSet == 1 && (i == 5 || i == 6))
				{
					equipInstances[i].SetActive(false);
					continue;
				}
				if (currentWeaponSet == 0 && (i == 7 || i == 8))
				{
					equipInstances[i].SetActive(false);
					continue;
				}
				equipInstances[i].SetActive(true);
				_equip[i] = equipInstances[i].GetComponent<IObjectEW>();
			}
		}
	}

	protected virtual void EquitWeaponAndArmorModule()
	{
		bool flag = false;
		for (int i = 0; i < 10; i++)
		{
			if (_equiptInstance[i] != null && _equiptInstance[i].activeInHierarchy)
			{
				_equip[i] = _equiptInstance[i].GetComponent<IObjectEW>();
				if (_equip[i] != null && _equip[i].ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK)
				{
					string text = string.Empty;
					Attacker attacker = _equip[i] as Attacker;
					attacker.Owner = this;
					_currentWeapon.Add(attacker);
					attacker._hitObject.layer = _attackNoneLayer;
					switch (attacker.WeaponType)
					{
					case EW_WEAPON_TYPE.WEAPON_MAIN:
						if (!flag)
						{
							flag = true;
							text = "node_left_weapon";
						}
						else
						{
							text = "node_right_weapon";
							attacker.WeaponType = EW_WEAPON_TYPE.WEAPON_SECONDARY;
						}
						break;
					}
					EquipList component = _equiptInstance[i].GetComponent<EquipList>();
					if (component != null && component._modelList != null)
					{
						attacker.ModelList = component._modelList;
						for (int j = 0; j < component._modelList.Length; j++)
						{
							if (component._modelList[j]._name.Length > 0 && component._modelList[j]._model != null)
							{
								if (text.Length != 0)
								{
									Glu.EngineCompat.EW2U4Parent.Set(component._modelList[j]._model.transform, Utils.GetNode(text, thisObject).transform); // PORT (CD-039): Unity 4.2.1 sibling order
								}
								else
								{
									Glu.EngineCompat.EW2U4Parent.Set(component._modelList[j]._model.transform, Utils.GetNode(component._modelList[j]._name, thisObject).transform); // PORT (CD-039): Unity 4.2.1 sibling order
								}
								component._modelList[j]._model.transform.localPosition = Vector3.zero;
								component._modelList[j]._model.transform.localRotation = Quaternion.identity;
								component._modelList[j]._model.transform.localScale = component._modelList[j]._model.transform.parent.localScale;
							}
						}
					}
				}
				else
				{
					EquipList component2 = _equiptInstance[i].GetComponent<EquipList>();
					if (component2 != null && component2._modelList != null)
					{
						for (int k = 0; k < component2._modelList.Length; k++)
						{
							if (component2._modelList[k]._name.Length > 0 && component2._modelList[k]._model != null)
							{
								Glu.EngineCompat.EW2U4Parent.Set(component2._modelList[k]._model.transform, Utils.GetNode(component2._modelList[k]._name, thisObject).transform); // PORT (CD-039): Unity 4.2.1 sibling order
								component2._modelList[k]._model.transform.localPosition = Vector3.zero;
								component2._modelList[k]._model.transform.localRotation = Quaternion.identity;
								component2._modelList[k]._model.transform.localScale = component2._modelList[k]._model.transform.parent.localScale;
							}
						}
					}
				}
				Glu.EngineCompat.EW2U4Parent.Set(_equiptInstance[i].transform, thisTransform); // PORT (CD-039): Unity 4.2.1 sibling order
				_equiptInstance[i].transform.localPosition = Vector3.zero;
				SetRenderQueue(_equiptInstance[i].transform, 2000);
			}
			else if (_equiptInstance[i] != null && !_equiptInstance[i].activeInHierarchy)
			{
				Glu.EngineCompat.EW2U4Parent.Set(_equiptInstance[i].transform, thisTransform); // PORT (CD-039): Unity 4.2.1 sibling order
			}
		}
		if (BladeSlide.isEffectOn)
		{
			_weaponTrail = new BladeSlide[_currentWeapon.Count];
			_pawTrail = new PawSlide[_currentWeapon.Count];
			for (int l = 0; l < _currentWeapon.Count; l++)
			{
				_weaponTrail[l] = (_currentWeapon[l] as Attacker)._weaponTrail;
				_pawTrail[l] = (_currentWeapon[l] as Attacker)._pawTrail;
			}
			return;
		}
		_weaponTrail = new BladeSlide[_currentWeapon.Count];
		_pawTrail = new PawSlide[_currentWeapon.Count];
		for (int m = 0; m < _currentWeapon.Count; m++)
		{
			_weaponTrail[m] = null;
			_pawTrail[m] = null;
		}
		for (int n = 0; n < _currentWeapon.Count; n++)
		{
			Attacker attacker2 = _currentWeapon[n] as Attacker;
			attacker2._weaponTrail = null;
			BladeSlide componentInChildren = attacker2._hitObject.GetComponentInChildrenU4<BladeSlide>();
			if (componentInChildren != null)
			{
				UnityEngine.Object.Destroy(componentInChildren);
			}
		}
	}

	public virtual void EquitWeaponAndArmorData()
	{
		if (!base.IsMine)
		{
			ConsoleManager.Instance.OutputToConsole("EquitWeaponAndArmorData ", EW_OUTPUT_TYPE.NETWORK);
		}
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
				attacker._hitObject.layer = _attackNoneLayer;
				attacker.AddToTarget(ref _hit_params, ref baseValue);
				if (attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_MAIN && attacker.WeaponType != EW_WEAPON_TYPE.WEAPON_SECONDARY)
				{
					attacker.BaseValue = (_currentWeapon[0] as Attacker).BaseValue / 4f;
				}
				if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && GameManager.Instance.IsHardMode)
				{
					attacker.BaseValue *= CombatController.Instance.HardModeConfData._enemyAttScale;
				}
			}
			else if (_equip[num].ObjectType == EW_OBJECT_TYPE.OBJ_ARMOR)
			{
				Defender defender = _equip[num] as Defender;
				defender.AddToTarget(ref _hit_params, ref _baseDefence);
			}
			if (base.IsMine && (_equip[num].ObjectType == EW_OBJECT_TYPE.OBJ_ARMOR || _equip[num].ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK))
			{
				if (!GameManager.Instance.PlayerProfile.IsEquipedItemDataValid((EW_EQUIP_TYPE)num))
				{
					GameManager.Instance.PlayerProfile.IsDataValid = false;
					GameManager.Instance.SetEquipmentDataInValidFlg((EW_EQUIP_TYPE)num);
				}
				else if (AppManager._isStageBuild)
				{
					GameManager.Instance.ClearEquipmentDataInValidFlg((EW_EQUIP_TYPE)num);
				}
			}
		}
		if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && GameManager.Instance.IsHardMode)
		{
			for (int i = 0; i < EW_CONST.EW_HIT_DAMAGE_SET.Length; i++)
			{
				int num2 = (int)EW_CONST.EW_HIT_DAMAGE_SET[i];
				_hit_params[num2] *= CombatController.Instance.HardModeConfData._enemyAttScale;
			}
		}
		_hit_params[18] = GameManager.Instance.LateGameConst.MPMaxForPlayer;
		_staminaPoint = GameManager.Instance.LateGameConst.StMaxForPlayer;
		_charInfo._totalHp = _hit_params[0];
		_charInfo._totalRage = _hit_params[18];
		_charInfo._damagePerHit = 0f;
		_charInfo._armor = 0f;
		if (base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && NetworkManager.Instance.IsMultiplayerEnabled)
		{
			PlayerWarrior playerWarrior = (PlayerWarrior)this;
			ConsoleManager.Instance.OutputToConsole("Info : player nid = " + playerWarrior._NID, EW_OUTPUT_TYPE.DAMAGE);
		}
		for (num = 0; num < EW_CONST.EW_HIT_DAMAGE_SET.Length; num++)
		{
			int num3 = (int)EW_CONST.EW_HIT_DAMAGE_SET[num];
			int num4 = (int)EW_CONST.EW_HIT_DEFENCE_SET[num];
			_charInfo._damagePerHit += Hit_Params[num3];
			ConsoleManager.Instance.OutputToConsole("attack  Hit_Params[" + EW_CONST.EW_HIT_DAMAGE_SET[num].ToString() + "] = " + Hit_Params[num3], EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("defense  Hit_Params[" + EW_CONST.EW_HIT_DAMAGE_SET[num].ToString() + "] = " + Hit_Params[num4], EW_OUTPUT_TYPE.DAMAGE);
			_charInfo._armor += Hit_Params[num4];
		}
		_charInfo._criticalChance = _hit_params[2] * 100f;
		_charInfo._criticalDamage = _hit_params[3] * 100f;
		if (ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole("total hp = " + _charInfo._totalHp, EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("total hp = " + _charInfo._totalHp, EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("total rage = " + _charInfo._totalRage, EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("total damage = " + _charInfo._damagePerHit, EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("total armor = " + _charInfo._armor, EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("total critical chance = " + _charInfo._criticalChance + "%", EW_OUTPUT_TYPE.DAMAGE);
			ConsoleManager.Instance.OutputToConsole("total critical damage = " + _charInfo._criticalDamage + "%", EW_OUTPUT_TYPE.DAMAGE);
		}
	}

	protected void FireBullet(int param, EW_ANI_EVENT_TYPE eventType, int eventParam)
	{
		if (_currentState == EW_STATE_LIST.STATE_DEFENCE)
		{
			_defenseBase.FireBullet();
		}
		if (_currentState == EW_STATE_LIST.STATE_CHARGE)
		{
			_chargeBase.FireBullet();
		}
		else if (eventType == EW_ANI_EVENT_TYPE.FIRE_BULLET && eventParam > -1)
		{
			BulletArray bulletArray = _allAttack[0]._bulletArray;
			BulletInfo bulletInfo = bulletArray._bulletInfo[eventParam];
			if (bulletInfo._isEmitter)
			{
				BulletEmitterInfo bulletEmitterInfo = bulletArray._emitterInfo[bulletInfo._emitterIndex];
				BulletInfo bif = bulletArray._bulletInfo[bulletEmitterInfo._bulletIdx];
				bulletInfo._fireIntervalMS = bulletEmitterInfo._fireIntervalMS;
				BulletBase.FireBullet(this, bif, bulletInfo);
			}
			else
			{
				BulletBase.FireBullet(this, bulletInfo, null);
			}
		}
	}

	public bool KillSelf()
	{
		if (!_lockStateChange)
		{
			StopAllCoroutines();
			base.AniViewer.ResetAllInterface();
			if ((bool)_AI)
			{
				_AI.Reset();
			}
			DestroySelf();
			_lockStateChange = true;
			_currentState = EW_STATE_LIST.STATE_DESTORY;
			return true;
		}
		return false;
	}

	public void AddComboCount()
	{
		if (IsPlayerSelf)
		{
			ComboCounter.Instance.CurrentCount++;
			if (ComboCounter.Instance.CurrentCount > GameManager.Instance.MaxComboHit)
			{
				GameManager.Instance.MaxComboHit = ComboCounter.Instance.CurrentCount;
			}
		}
	}

	public Transform ActiveWeapon(EW_WEAPON_TYPE ewt, int nodeIdx)
	{
		Transform result = null;
		if (_nodeArrayName != null && _nodeArrayName.Length != 0 && _nodeArray == null)
		{
			_nodeArray = new Transform[_nodeArrayName.Length];
			for (int i = 0; i < _nodeArrayName.Length; i++)
			{
				_nodeArray[i] = Utils.GetNode(_nodeArrayName[i], thisObject).transform;
			}
		}
		for (int j = 0; j < _currentWeapon.Count; j++)
		{
			Attacker attacker = _currentWeapon[j] as Attacker;
			if (attacker.WeaponType == ewt)
			{
				EquipList component = attacker.thisObject.GetComponent<EquipList>();
				if (nodeIdx < _nodeArray.Length)
				{
					result = SetWeaponNode(component, _nodeArray[nodeIdx]);
					break;
				}
			}
		}
		if (_orgTransform == null)
		{
			result = _orgTransform;
			_changeWeaponType = ewt;
		}
		return result;
	}

	public Transform SetWeaponNode(EW_WEAPON_TYPE ewt, Transform node)
	{
		Transform result = null;
		for (int i = 0; i < _currentWeapon.Count; i++)
		{
			Attacker attacker = _currentWeapon[i] as Attacker;
			if (attacker.WeaponType == ewt)
			{
				EquipList component = attacker.thisObject.GetComponent<EquipList>();
				result = SetWeaponNode(component, node);
				break;
			}
		}
		return result;
	}

	public Transform SetWeaponNode(EquipList el, Transform node)
	{
		Transform transform = null;
		for (int i = 0; i < el._modelList.Length; i++)
		{
			if (el._modelList[i]._name.Length > 0 && el._modelList[i]._model != null)
			{
				if (transform == null)
				{
					transform = el._modelList[i]._model.transform.parent;
				}
				Glu.EngineCompat.EW2U4Parent.Set(el._modelList[i]._model.transform, node); // PORT (CD-039): Unity 4.2.1 sibling order
				el._modelList[i]._model.transform.localPosition = Vector3.zero;
				el._modelList[i]._model.transform.localRotation = Quaternion.identity;
				el._modelList[i]._model.transform.localScale = node.localScale;
			}
		}
		return transform;
	}

	public bool IsSetCameraAniEnabled(int param)
	{
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && base.IsNetworkSyncEnabled && !base.IsMine)
		{
			if (NetworkManager.Instance.IsPVPEnabled && base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && (CurrentState == 3 || CurrentState == 2 || CurrentState == 4 || CurrentState == 10) && HasActionSwitchFlag(27))
			{
				return true;
			}
			return false;
		}
		if (base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && (CurrentState == 3 || CurrentState == 2 || CurrentState == 4 || CurrentState == 10) && !HasActionSwitchFlag(27))
		{
			return false;
		}
		if (CurrentState == 15 && _chargeBase != null)
		{
			return _chargeBase.IsSetCameraAniEnabled(param);
		}
		return true;
	}

	public bool CanHaveDotEffect(float dotChance)
	{
		if (dotChance > 0f && CombatController.Instance._bulletRndPool != null && dotChance > CombatController.Instance._bulletRndPool.Next(ref _bulletRandSeed))
		{
			return true;
		}
		return false;
	}

	public void PlayEffect(string effectName)
	{
		if (HasActionSwitchFlag(20) && base.IsMine)
		{
			if (PGSNetworkManager.UsingPGS)
			{
				SendRPC(base.gameObject.name, GetType().FullName, "OnRPCPlayEffect", RPCMode.Others, effectName, base.Networkcontroller.guid);
				base.AniViewer._particleListArray.PlayParticle(effectName);
				return;
			}
			SendRPC("OnRPCPlayEffect", RPCMode.Others, effectName);
		}
		base.AniViewer._particleListArray.PlayParticle(effectName);
	}

	public void SetLayer(int layer)
	{
		if (!NetworkManager.Instance.IsPVPEnabled && HasActionSwitchFlag(20) && base.IsMine)
		{
			if (PGSNetworkManager.UsingPGS)
			{
				SendRPC(base.gameObject.name, GetType().FullName, "OnRPCSetLayer", RPCMode.Others, layer);
				thisObject.layer = layer;
				return;
			}
			SendRPC("OnRPCSetLayer", RPCMode.Others, layer);
		}
		thisObject.layer = layer;
	}

	public bool IsNeedSyncTransfrom()
	{
		return true;
	}

	public virtual void OnHandleSepcialEquipmentSkill(EQUIPMENT_SKILL_TYPE specialEquipmentSkillType)
	{
	}

	public override void OnNetworkInstance()
	{
		if (!base.IsMine)
		{
			SetActionSwitchFlag(21);
		}
		Initialize();
	}

	public void OnRPCChangeState(int stateCode, bool force, int eventType, int eventParam, string guid)
	{
		if (!(base.Networkcontroller.guid != guid))
		{
			if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
			{
			}
			if (base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER || base.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY || IsBornOver)
			{
				base.AniViewer._currentEventType = (EW_ANI_EVENT_TYPE)eventType;
				base.AniViewer._currentEventParam = eventParam;
				ClearHitBackList();
				base.AniViewer.OnChangeStateInteral(stateCode, force, 1f);
			}
		}
	}

	public void UpdateGeneric(Hashtable _networkData, string guid)
	{
		if (base.Networkcontroller.guid != guid || (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && !IsBornOver))
		{
			return;
		}
		BulletRandSeed = (int)_networkData[NetworkSync_Reliable.NetworkDataType.bulletRandSeed];
		CurrentState = (short)_networkData[NetworkSync_Reliable.NetworkDataType.currentState];
		CurrentAttackIdx = (int)_networkData[NetworkSync_Reliable.NetworkDataType.currentAttackIdx];
		if (base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			PlayerWarrior playerWarrior = (PlayerWarrior)this;
			playerWarrior.FullHpValue = (float)_networkData[NetworkSync_Reliable.NetworkDataType.maxhitPoint];
			playerWarrior.HitPoint = (float)_networkData[NetworkSync_Reliable.NetworkDataType.hitPoint];
			ActionSwitchFlag = (int)_networkData[NetworkSync_Reliable.NetworkDataType.actionSwitchFlag];
			if (playerWarrior.HasActionSwitchFlag(28) && playerWarrior.HasActionSwitchFlag(25) && !playerWarrior.IsDedendBuffActive)
			{
				playerWarrior.AddPotionDefBuff();
			}
			if (playerWarrior.HasActionSwitchFlag(28) && playerWarrior.HasActionSwitchFlag(24) && !playerWarrior.IsAttackGBuffActive)
			{
				playerWarrior.AddPotionAttBuff();
			}
			DefenseStep = (short)_networkData[NetworkSync_Reliable.NetworkDataType.defenseStep];
			playerWarrior.Level = (int)_networkData[NetworkSync_Reliable.NetworkDataType.level];
			CombatController.Instance._hud.SetLevelText(playerWarrior._NID, playerWarrior.Level);
			playerWarrior.CurrentChargeSkill.CurrentChargingLv = (short)_networkData[NetworkSync_Reliable.NetworkDataType.currentChargingLv];
			if ((short)_networkData[NetworkSync_Reliable.NetworkDataType.chargeStep] == 2 || !HasActionSwitchFlag(12))
			{
				playerWarrior.CurrentChargeSkill.StopAllChargingParticleEffect();
				SoundManager.Instance.StopSoundEffect("charging_loop");
			}
		}
		else
		{
			HitPoint = (float)_networkData[NetworkSync_Reliable.NetworkDataType.hitPoint];
			if (CurrentState == 8)
			{
				SetNextState(EW_STATE_LIST.STATE_DESTORY, true);
			}
			else if (CurrentState == 3 || CurrentState == 7)
			{
				ClearActionSwitchFlag(0);
			}
		}
	}

	public void OnRPCDestroyObject(string guid)
	{
		Logger.log(LOG_TYPE.Normal, "OnRPCDestroyObject() guid = " + guid + " Networkcontroller.guid = " + base.Networkcontroller.guid);
		if (!(base.Networkcontroller.guid != guid))
		{
			OnDestroyObject();
		}
	}

	public void OnRPCBind(string _id, string guid)
	{
		if (!(base.Networkcontroller.guid != guid))
		{
			Logger.log(LOG_TYPE.Normal, "OnRPCBind + guid = " + base.Networkcontroller.guid + ", objtype =" + base.ObjectType);
			if (base.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
			{
				StartCoroutine(GameManager.Instance.OnBind(base.Networkcontroller.Observer.gameObject, _id));
			}
		}
	}

	public void UpdateTranslation(Vector3 newPosition, Vector3 newScale, Quaternion newRotation, string guid)
	{
		if (!(guid != base.Networkcontroller.guid))
		{
			base.gameObject.transform.position = newPosition;
			EW2U4Xf.SetRot(base.gameObject.transform, newRotation);
			base.gameObject.transform.localScale = newScale;
			EW2U4NavAgent.NotifyTransform(base.gameObject.transform, 1 | 2 | 8); // CD-006 v6.1: as 4.2.1's TransformChanged
		}
	}

	public void OnNetworkHurt(string attackerGameobjectName, string attackerGuid, string guid, Vector3 pos, float damage, int eht, int currWeaponIdx, bool isCriticalHit, int damageType)
	{
		if (base.Networkcontroller.guid != guid)
		{
			return;
		}
		GameObject gameObject = PGSNetworkManager.Instance.GetPreviousFoundGameObject(attackerGameobjectName);
		if (gameObject == null)
		{
			gameObject = GameObject.Find(attackerGameobjectName);
		}
		if (gameObject == null)
		{
			Logger.logError(LOG_TYPE.Normal, "OnNetworkHurt(), unable to find Gameobject = " + attackerGameobjectName);
		}
		else if (!string.IsNullOrEmpty(attackerGuid))
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(gameObject.tag);
			if (array.Length == 0)
			{
				Logger.logError(LOG_TYPE.Normal, "OnNetworkHurt(), unable to find attackers with tag  = " + gameObject.tag);
				return;
			}
			GameObject[] array2 = array;
			foreach (GameObject gameObject2 in array2)
			{
				ActionController component = gameObject2.GetComponent<ActionController>();
				if (component != null && component.Networkcontroller != null && component.Networkcontroller.guid == attackerGuid)
				{
					HandleRPCHurt(component.gameObject, pos, damage, eht, currWeaponIdx, isCriticalHit, damageType);
					break;
				}
			}
		}
		else
		{
			Logger.log(LOG_TYPE.Normal, "OnNetworkHurt Props!");
			HandleRPCHurt(gameObject, pos, damage, eht, currWeaponIdx, isCriticalHit, damageType);
		}
	}

	public void HandleRPCHurt(GameObject attackerPlayer, Vector3 pos, float damage, int eht, int currWeaponIdx, bool isCriticalHit, int damageType)
	{
		if (attackerPlayer == null)
		{
			Logger.logError(LOG_TYPE.Normal, "Didn't find attacker player");
			return;
		}
		IObjectEW component = attackerPlayer.GetComponent<IObjectEW>();
		if (component.ObjectType != EW_OBJECT_TYPE.OBJ_PLAYER && component.ObjectType == base.ObjectType)
		{
			return;
		}
		ActionController actionController = (ActionController)component;
		Attacker attacker = actionController._currentWeapon[currWeaponIdx] as Attacker;
		attacker._attackID = ++attacker.Owner.AttackID;
		attacker.HitType = (EW_HIT_TYPE)eht;
		if (HasActionSwitchFlag(0) || HasActionSwitchFlag(1))
		{
			Logger.logError(LOG_TYPE.Normal, "HandleRPCHurt() IN GOD MODE = " + base.name + ", attacker = " + attackerPlayer.name);
			return;
		}
		OnHurt(attacker, pos, attacker.HitType, false, false, isCriticalHit, damage, (EW_HIT_DAMAGE_TYPE)damageType);
		if (NetworkManager.Instance.IsPVPEnabled && base.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && !base.IsMine && BeHitType != EW_HIT_TYPE.FORCE_DIZZY)
		{
			BeHitType = EW_HIT_TYPE.NORMAL;
		}
	}

	public void OnRPCPlayEffect(string effectName, string guid)
	{
		if (!(guid != base.Networkcontroller.guid))
		{
			Logger.log(LOG_TYPE.Normal, "OnRPCPlayEffect() Playing effectName " + effectName);
			base.AniViewer._particleListArray.PlayParticle(effectName);
		}
	}

	public void OnRPCShowShield(bool isShow)
	{
		if (isShow)
		{
			CameraController.Inst().Is3rdRoleCameraEnabled = false;
		}
		((EnemyBossDragon)this).OnShowShield(isShow);
	}

	public void OnRPCSetNextBossState(int state)
	{
		EnemyBossDragon enemyBossDragon = (EnemyBossDragon)this;
		if (!enemyBossDragon)
		{
			return;
		}
		enemyBossDragon.BossState = (EW_ENEMY_STATE_STAGE)state;
		if (enemyBossDragon.BossState == EW_ENEMY_STATE_STAGE.STAGE_2 || enemyBossDragon.BossState == EW_ENEMY_STATE_STAGE.STAGE_5)
		{
			enemyBossDragon.SetActionSwitchFlag(1);
			if (CombatController.Instance._crystalWallGroupCollide != null)
			{
				CombatController.Instance._crystalWallGroupCollide.SetActive(true);
			}
		}
		else if (enemyBossDragon.BossState == EW_ENEMY_STATE_STAGE.FLY_1 || enemyBossDragon.BossState == EW_ENEMY_STATE_STAGE.FLY_2)
		{
			enemyBossDragon.SetActionSwitchFlag(1);
			if (CombatController.Instance._crystalWallGroupCollide != null)
			{
				CombatController.Instance._crystalWallGroupCollide.SetActive(false);
			}
		}
		else
		{
			enemyBossDragon.ClearActionSwitchFlag(1);
		}
	}

	public void OnRPCSetBossIsGod(bool isGod)
	{
		if (isGod)
		{
			SetActionSwitchFlag(1);
		}
		else
		{
			ClearActionSwitchFlag(1);
		}
	}
}
