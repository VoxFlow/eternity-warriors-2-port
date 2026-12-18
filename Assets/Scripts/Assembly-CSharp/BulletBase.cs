using UnityEngine;

public class BulletBase : IObjectEW
{
	public delegate void DotHandle(EW_HIT_DOT_TYPE_SET dotType, float p1, float p2);

	public ActionController _owner;

	public Transform _trailPoint;

	public Transform _headPoint;

	public EW_HIT_TYPE _hitType;

	public float _damage;

	public EW_HIT_DAMAGE_TYPE_INDEX_TABLE _damageType;

	public BulletRangeAttack[] _bulletRangeAttack;

	public EW_HIT_DOT_TYPE_SET _dotType;

	public float _dotTime;

	public float _dotValueTotal;

	public bool _canPenetrate;

	public int _maxHitPerTime;

	public int _maxHitTotal;

	protected int _hitTimesCurrentFrame;

	protected float _ew2HitWindow; // CD-033: the per-frame hit budget counts shipped 30 fps frames

	protected int _hitTotal;

	protected bool _inRangeFire;

	protected int _currentRangeID;

	protected Vector3 _firePoint;

	public float _finalSpeed;

	public float _currentSpeed;

	public float _accelPerSec;

	public float _hitEffectTime;

	public string _hitSound;

	public string _fireSound;

	public GameObject _attackBox;

	public GameObject _colliderBox;

	public GameObject _effectBox;

	public int _attackID;

	public BladeSlide _trackTrail;

	public float _lifTime;

	public BulletParticleEffect[] _bulletEffect;

	public float _gScale;

	public bool _boomAtDead;

	public bool _boomAtHit;

	public bool _hasAttackEffect;

	public string _boomSFX;

	protected Vector3 _moveSpeed;

	protected EW_BULLET_STATE _currentState;

	public AnimationViewerSimple _aniViewSimple;

	public bool _isOnWebEffect;

	public bool _isOnDotEffect;

	public bool _isGrounded;

	protected ActionController[] _hitBackList = new ActionController[10];

	private bool _canDot;

	public bool InRangeFire
	{
		set
		{
			_inRangeFire = value;
		}
	}

	public Vector3 FirePoint
	{
		get
		{
			return _firePoint;
		}
		set
		{
			_firePoint = value;
		}
	}

	public int HitTimesCurrentFrame
	{
		get
		{
			return _hitTimesCurrentFrame;
		}
		set
		{
			_hitTimesCurrentFrame = value;
		}
	}

	public int HitTotal
	{
		get
		{
			return _hitTotal;
		}
		set
		{
			_hitTotal = value;
		}
	}

	public bool CanHit
	{
		get
		{
			return _hitTimesCurrentFrame > 0 && _hitTotal > 0;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_BULLET;
		ChangeState(EW_BULLET_STATE.THRESHOLD);
	}

	public void CountHit(ActionController ac, DotHandle dotSH, out float damageTotal)
	{
		float num = 0f;
		if (_inRangeFire)
		{
			int num2 = (int)EW_CONST.EW_HIT_DEFENCE_SET[(int)_bulletRangeAttack[_currentRangeID]._rangeDamageType];
			float num3 = ((!NetworkManager.Instance.IsPVPEnabled) ? (_bulletRangeAttack[_currentRangeID]._rangeDamage - ac.Hit_Params[num2]) : (_owner.GetNewDamageByBuffEffect(_bulletRangeAttack[_currentRangeID]._rangeDamage) - ac.GetNewDefenseByBuffEffect(ac.Hit_Params[num2])));
			if (num3 <= 0f)
			{
				num3 = 0f;
			}
			num3 *= EW_CONST.DAMAGE_SCALE[(int)_bulletRangeAttack[_currentRangeID]._rangeDamageType];
			num += num3;
			num += _damage;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				num *= 1f + (_owner.SpecialEquipDamageScale - ac.SpecialEquipDefenseScale);
			}
			if (num < 1f)
			{
				num = 1f;
			}
			damageTotal = num;
		}
		else
		{
			int num4 = (int)EW_CONST.EW_HIT_DEFENCE_SET[(int)_damageType];
			float num3;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				float newDamageByBuffEffect = _owner.GetNewDamageByBuffEffect(_damage);
				float newDefenseByBuffEffect = ac.GetNewDefenseByBuffEffect(ac.Hit_Params[num4]);
				num3 = newDamageByBuffEffect - newDefenseByBuffEffect;
				if (num3 <= 0f)
				{
					num3 = 0.05f * newDamageByBuffEffect;
				}
				ConsoleManager.Instance.OutputToConsole("player nid = " + ((PlayerWarrior)_owner)._NID + " , bullet hit = " + _damage + ", ac defense = " + newDefenseByBuffEffect + " , ret = " + num3, EW_OUTPUT_TYPE.DAMAGE);
			}
			else
			{
				num3 = _damage - ac.Hit_Params[num4];
				if (num3 <= 0f)
				{
					num3 = 0f;
				}
			}
			num += num3;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				num *= 1f + (_owner.SpecialEquipDamageScale - ac.SpecialEquipDefenseScale);
			}
			num *= EW_CONST.DAMAGE_SCALE[(int)_damageType];
			if (num < 1f)
			{
				num = 1f;
			}
			damageTotal = num;
			ConsoleManager.Instance.OutputToConsole("Final Bullet Hurt = " + damageTotal, EW_OUTPUT_TYPE.DAMAGE);
			if (_canDot && _dotType != EW_HIT_DOT_TYPE_SET.UNVALID && dotSH != null)
			{
				if (_dotType != EW_HIT_DOT_TYPE_SET.FREEZE)
				{
					_dotValueTotal += damageTotal;
				}
				dotSH(_dotType, _dotTime, _dotValueTotal);
				ac.DamageFromWho(_dotValueTotal, _owner);
			}
		}
		HitTimesCurrentFrame--;
	}

	private void Update()
	{
		UpdateLogic();
	}

	public void ClearHitBackList()
	{
		for (int i = 0; i < _hitBackList.Length; i++)
		{
			_hitBackList[i] = null;
		}
	}

	public void AddHitBackList(ActionController ac)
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

	public void RemoveHitBackList(ActionController ac)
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

	protected virtual void UpdateLogic()
	{
		if (_currentState == EW_BULLET_STATE.INFIRE)
		{
			if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDue(ref _ew2HitWindow) && HitTimesCurrentFrame < _maxHitPerTime) // CD-033
			{
				HitTotal--;
				if (HitTotal <= 0)
				{
					ChangeState(EW_BULLET_STATE.DESTROY);
				}
				else if (HitTotal <= 1)
				{
					_canPenetrate = false;
				}
				HitTimesCurrentFrame = _maxHitPerTime;
			}
			if (_lifTime > 0f)
			{
				_lifTime -= Time.deltaTime;
			}
			else
			{
				ChangeState(EW_BULLET_STATE.DESTROY);
			}
			if (_currentSpeed < _finalSpeed)
			{
				_currentSpeed += _accelPerSec * Time.deltaTime;
			}
			_moveSpeed += Physics.gravity * Time.deltaTime * _gScale;
			Vector3 vector = _moveSpeed * _currentSpeed * Time.deltaTime;
			thisTransform.position += vector;
			UpdateHitBackList(vector + Physics.gravity);
		}
		else if (_currentState == EW_BULLET_STATE.DESTROY)
		{
			DestroyBullet();
			ChangeState(EW_BULLET_STATE.WAITFORDIE);
		}
	}

	private void CountDamage()
	{
	}

	public void DestroyBullet()
	{
		DestroyBullet(this, true);
	}

	public static void DestroyBullet(BulletBase bt, bool playDeadEffect)
	{
		for (int i = 0; i < bt._bulletEffect.Length; i++)
		{
			if (bt._bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.HEAD || bt._bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.TRAIL)
			{
				ParticleManager.Instance.StopParticle(bt._bulletEffect[i]._particleID, 0.1f);
			}
			else if (bt._bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.DEAD && playDeadEffect)
			{
				Vector3 pos = bt._bulletEffect[i]._transform.position;
				ParticleManager.Instance.PlayDirectly(bt._bulletEffect[i]._particleToPlay, -1f, ref pos, bt._bulletEffect[i]._transform);
			}
		}
		if (bt._boomAtDead)
		{
			bt.HitTimesCurrentFrame = 100;
			bt.HitTotal = 1;
			bt.Explode();
		}
		GameManager.Instance.DestoryObject(bt.thisObject, 0.1f);
	}

	public virtual void Fire(Vector3 direction)
	{
		if (_fireSound.Length > 0)
		{
			SoundManager.Instance.PlaySoundEffect(_fireSound, thisTransform.position);
		}
		ChangeState(EW_BULLET_STATE.INFIRE);
		_moveSpeed = direction;
		EW2U4Xf.SetForward(thisTransform, direction);
	}

	public static void PlayHitEffect(BulletBase bt, EW_OBJECT_TYPE objT, ref Vector3 point)
	{
		if (bt._hasAttackEffect)
		{
			for (int i = 0; i < bt._bulletEffect.Length; i++)
			{
				if (bt._bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.HIT)
				{
					Vector3 pos = bt._bulletEffect[i]._transform.position;
					ParticleManager.Instance.PlayDirectly(bt._bulletEffect[i]._particleToPlay, -1f, ref pos);
				}
			}
		}
		PlayHitSFX(bt);
	}

	public static void PlayHitSFX(BulletBase bt)
	{
		if (bt._hitSound.Length != 0)
		{
			SoundManager.Instance.PlaySoundEffect(bt._hitSound, bt.thisTransform.position);
		}
	}

	public void OnBlock()
	{
		if (!_inRangeFire)
		{
			HitTimesCurrentFrame = 0;
		}
	}

	public virtual void ChangeState(EW_BULLET_STATE ebs)
	{
		_currentState = ebs;
		if (_currentState == EW_BULLET_STATE.INFIRE || _currentState == EW_BULLET_STATE.DESTROY)
		{
			ClearHitBackList();
		}
	}

	public void Explode()
	{
		for (int i = 0; i < _bulletRangeAttack.Length; i++)
		{
			_inRangeFire = true;
			EW_CONST.ATTACK_ID++;
			_currentRangeID = i;
			_attackID = EW_CONST.ATTACK_ID;
			AttackRegionSys.FireCapsuleDamage(_bulletRangeAttack[i]._fireRange, thisTransform.position, this, CombatController.Instance.PlayerControllers, EW_OBJECT_TYPE.OBJ_PLAYER, 360f, _bulletRangeAttack[i]._rangeHitType);
			if (_boomSFX.Length != 0)
			{
				SoundManager.Instance.PlaySoundEffect(_boomSFX, thisTransform.position);
			}
		}
	}

	public static void FireBullet(ActionController owner, BulletInfo bif, BulletInfo emitter)
	{
		BulletInfo bulletInfo = null;
		bulletInfo = ((emitter == null) ? bif : emitter);
		for (int i = 0; i < bulletInfo._firePort.Length; i++)
		{
			GameObject gameObject = GameManager.Instance.InstanceObject(bulletInfo._bullet, bulletInfo._firePort[i].position, Quaternion.identity);
			BulletBase bulletBase = null;
			if (emitter != null)
			{
				BulletChain component = gameObject.GetComponent<BulletChain>();
				component.Bullet_Info = bif;
				component._fireTimeIntervalMS = emitter._fireIntervalMS;
				bulletBase = component;
			}
			else
			{
				bulletBase = gameObject.GetComponent<BulletBase>();
			}
			bulletBase._dotTime = bulletInfo._dotTime;
			bulletBase._dotType = bulletInfo._dotType;
			bulletBase._canDot = owner.CanHaveDotEffect(bulletInfo._dotChance);
			bulletBase._isOnWebEffect = false;
			bulletBase._isOnDotEffect = false;
			bulletBase._damageType = bulletInfo._damageType;
			bulletBase._damage = (bulletInfo._damage + owner._charInfo._damagePerHit * bulletInfo._damagePercentFromOwner) * bulletInfo._damageTotalScale;
			if (NetworkManager.Instance.IsPVPEnabled && emitter == null)
			{
				PlayerWarrior playerWarrior = (PlayerWarrior)owner;
				ConsoleManager.Instance.OutputToConsole("player nid = " + playerWarrior._NID + " , _damagePerHit = " + owner._charInfo._damagePerHit + ", _bif._damageTotalScale = " + bulletInfo._damageTotalScale, EW_OUTPUT_TYPE.DAMAGE);
				bulletBase._damage += 49f - Mathf.Pow((int)(bulletBase._damage / 12f + 1f), 1.05f) * 4.28f - (float)((int)((bulletBase._damage + 3000f) / 5000f) * 180) - (float)((int)(bulletBase._damage / 2250f) * 180) - (float)((int)(bulletBase._damage / 2900f) * 220);
				ConsoleManager.Instance.OutputToConsole("player nid = " + playerWarrior._NID + " , bullet hit = " + bulletBase._damage, EW_OUTPUT_TYPE.DAMAGE);
			}
			bulletBase._dotValueTotal = bulletInfo._dotValueTotal;
			bulletBase._currentSpeed = bulletInfo._currentSpeed;
			bulletBase._finalSpeed = bulletInfo._finalSpeed;
			bulletBase._lifTime = bulletInfo._lifTime;
			if (owner.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				PlayerWarrior playerWarrior2 = (PlayerWarrior)owner;
				if (!NetworkManager.Instance.IsPVPEnabled)
				{
					bulletBase._attackBox.layer = EW_CONST.LAYER_PLAYER_WEAPON;
				}
				else if (playerWarrior2.IsMine)
				{
					bulletBase._attackBox.layer = EW_CONST.LAYER_PLAYER_WEAPON;
				}
				else
				{
					bulletBase._attackBox.layer = EW_CONST.LAYER_PLAYER_WEAPON_2;
				}
			}
			else
			{
				bulletBase._attackBox.layer = EW_CONST.LAYER_ENEMY_WEAPON;
			}
			if (bulletBase._effectBox != null)
			{
				bulletBase._effectBox.layer = EW_CONST.LAYER_NONE;
			}
			if (owner != null)
			{
				owner.AttackID++;
			}
			bulletBase._attackID = owner.AttackID;
			bulletBase._owner = owner;
			bulletBase._hasAttackEffect = false;
			bulletBase.HitTimesCurrentFrame = (bulletBase._maxHitPerTime = bulletInfo._maxHitPerTime);
			bulletBase.HitTotal = (bulletBase._maxHitTotal = bulletInfo._maxHitTotal);
			bulletBase._bulletRangeAttack = bulletInfo._bulletRangeAttack;
			bulletBase._boomAtDead = bulletInfo._boomAtDead;
			bulletBase._gScale = bulletInfo._gScale;
			bulletBase._isGrounded = false;
			bulletBase._inRangeFire = false;
			bulletBase._hitType = bulletInfo._hitType;
			bulletBase._hitEffectTime = bulletInfo._hitEffectTime;
			bulletBase._firePoint = owner.thisTransform.position;
			if (bulletInfo._useFirePortAngle)
			{
				bulletBase.Fire(EW2U4Xf.Normalized(bulletInfo._firePort[i].GetChild(0).position - bulletInfo._firePort[i].position));
			}
			else if (owner != null && owner.AI_NPC != null && owner.AI_NPC.TargetActor != null)
			{
				Vector3 vector = owner.AI_NPC.TargetActor._bulletHitPoint.position - bulletInfo._firePort[i].position;
				Vector3 forward = EW2U4Xf.Forward(owner.thisTransform);
				float num = vector.x * vector.x + vector.z * vector.z;
				float num2 = forward.x * forward.x + forward.z * forward.z;
				forward.y = vector.y * Mathf.Sqrt(num2 / num);
				EW2U4Xf.Normalize(ref forward);
				if (forward == Vector3.zero)
				{
					forward = EW2U4Xf.Forward(owner.thisTransform);
				}
				bulletBase.Fire(forward);
			}
			else
			{
				bulletBase.Fire(EW2U4Xf.Forward(owner.thisTransform));
			}
			if ((bool)bulletBase._trackTrail)
			{
				bulletBase._trackTrail.Emit = true;
			}
			for (int j = 0; j < bulletBase._bulletEffect.Length; j++)
			{
				if (bulletBase._bulletEffect[j]._particleType == EW_BULLET_PARTICLE_TYPE.HEAD || bulletBase._bulletEffect[j]._particleType == EW_BULLET_PARTICLE_TYPE.TRAIL || bulletBase._bulletEffect[j]._particleType == EW_BULLET_PARTICLE_TYPE.NOANCHOR)
				{
					Vector3 pos = bulletBase._bulletEffect[j]._transform.position;
					ParticleManager.Instance.PlayDirectly(bulletBase._bulletEffect[j]._particleToPlay, -1f, ref pos, out bulletBase._bulletEffect[j]._particleID, bulletBase._bulletEffect[j]._transform);
				}
				else if (bulletBase._bulletEffect[j]._particleType == EW_BULLET_PARTICLE_TYPE.HIT)
				{
					bulletBase._hasAttackEffect = true;
				}
			}
		}
	}
}
