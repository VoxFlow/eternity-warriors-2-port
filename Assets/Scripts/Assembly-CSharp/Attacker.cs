using UnityEngine;

public class Attacker : EquipBase
{
	public delegate void DotHandle(EW_HIT_DOT_TYPE_SET dotType, float p1, float p2);

	private HIT_CoreBase[] _hit_CoreBase;

	private EW_HIT_TYPE _hitType;

	public Transform _skillFireTransform;

	public Transform _defenceRecoilTransform;

	public string _hitSound;

	public string _criticleHitSound;

	public float _hitEffectTime;

	public GameObject _hitObject;

	public BladeSlide _weaponTrail;

	public PawSlide _pawTrail;

	public EW_WEAPON_TYPE _weaponType;

	private bool _inAttack;

	public int _attackID;

	public bool _isSingle;

	private int _weaponCraftLvl;

	private MODEL_LIST[] _modelList;

	private int _forgeMaxLv = 1;

	[HideInInspector]
	public float _baseDamageScale = 1f;

	public int ForgeMaxLv
	{
		get
		{
			return _forgeMaxLv;
		}
	}

	public MODEL_LIST[] ModelList
	{
		set
		{
			_modelList = value;
		}
	}

	public int WeaponCraftLvl
	{
		get
		{
			return _weaponCraftLvl;
		}
		set
		{
			_weaponCraftLvl = value;
		}
	}

	public float ParamScaleMain
	{
		get
		{
			if (_isSingle)
			{
				return 1f;
			}
			return 1f;
		}
	}

	public float ParamScaleMagic
	{
		get
		{
			if (_isSingle)
			{
				return 0.5f;
			}
			return 1f;
		}
	}

	public EW_WEAPON_TYPE WeaponType
	{
		get
		{
			return _weaponType;
		}
		set
		{
			_weaponType = value;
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

	public EW_HIT_TYPE HitType
	{
		get
		{
			return _hitType;
		}
		set
		{
			_hitType = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_ATTACK;
		_hit_CoreBase = GetComponents<HIT_CoreBase>();
		_weaponTrail = this.GetComponentInChildrenU4<BladeSlide>();
		_pawTrail = this.GetComponentInChildrenU4<PawSlide>();
	}

	public override void Init()
	{
		_hit_Params = new float[39];
		GetBaseDamage();
		CountWeaponParams();
		_inAttack = false;
		if (_owner.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			_forgeMaxLv = (short)GameManager.Instance.PlayerProfile.getEquippedWeaponMaxForgeLv();
		}
	}

	private void GetBaseDamage()
	{
		_baseValue = _attributeList._equipAttributes[0].HitValues * ParamScaleMain;
		_baseDamageType = (EW_HIT_DAMAGE_TYPE)_attributeList._equipAttributes[0].HitParames;
	}

	public bool CanHit(EW_WEAPON_TYPE weaponType)
	{
		if (weaponType == WeaponType || weaponType == EW_WEAPON_TYPE.MAX || (weaponType == EW_WEAPON_TYPE.DOUBLE && (WeaponType == EW_WEAPON_TYPE.WEAPON_MAIN || WeaponType == EW_WEAPON_TYPE.WEAPON_SECONDARY)))
		{
			return true;
		}
		return false;
	}

	public override void AddToTarget(ref float[] target, ref float baseValue)
	{
		Init();
		if (WeaponType == EW_WEAPON_TYPE.WEAPON_MAIN || WeaponType == EW_WEAPON_TYPE.WEAPON_SECONDARY)
		{
			for (int i = 0; i < 39; i++)
			{
				target[i] += _hit_Params[i];
			}
		}
	}

	public void CountHit(ActionController ac, int damageSet, out float damageTotal, out bool beCriticalHit, out EW_HIT_DAMAGE_TYPE ehdt)
	{
		float num = 0f;
		beCriticalHit = false;
		string text = string.Empty;
		if (!CheatManager._disableHitInfo)
		{
			text += "-----------------------------------------------------------------------\n";
			text += "Begin to count Damage per Hit\n";
			text = text + "Attack Target: " + _owner.thisObject.name + "\n";
			text = text + "Hurt Target: " + ac.thisObject.name + "\n";
		}
		int num2 = 0;
		int num3 = -1;
		ehdt = _baseDamageType;
		for (num2 = 0; num2 < EW_CONST.EW_HIT_DAMAGE_SET.Length; num2++)
		{
			if (!Utils.HasFlag(num2 + 1, damageSet))
			{
				continue;
			}
			int num4 = (int)EW_CONST.EW_HIT_DAMAGE_SET[num2];
			int num5 = (int)EW_CONST.EW_HIT_DEFENCE_SET[num2];
			float num6 = ((EW_CONST.EW_HIT_DAMAGE_SET[num2] != _baseDamageType) ? (base.Owner.Hit_Params[num4] * _baseDamageScale + base.Owner.Hit_Params_add[num4]) : (_baseValue + base.Owner.Hit_Params_add[num4]));
			if (num6 > 0f)
			{
				int num7 = Random.Range(0, 100);
				if (num7 > num3)
				{
					ehdt = EW_CONST.EW_HIT_DAMAGE_SET[num2];
					num3 = num7;
				}
			}
			if (NetworkManager.Instance.IsPVPEnabled && _owner.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && ac.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				num6 = base.Owner.GetNewDamageByBuffEffect(num6);
				float defenseTotal = ac.Hit_Params[num5];
				defenseTotal = ac.GetNewDefenseByBuffEffect(defenseTotal);
				if (ForgeMaxLv <= 0)
				{
					_forgeMaxLv = 1;
				}
				num6 = ((EW_CONST.EW_HIT_DAMAGE_SET[num2] == _baseDamageType) ? ((!(num6 > defenseTotal)) ? (num6 * 0.1f) : ((2f * num6 - defenseTotal) / (float)ForgeMaxLv + 30f)) : ((!(num6 > defenseTotal)) ? (num6 * 0.1f) : (5f * num6 - defenseTotal / 5f + 10f)));
			}
			else
			{
				num6 -= ac.Hit_Params[num5];
			}
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				num6 *= 1f + (base.Owner.SpecialEquipDamageScale - ac.SpecialEquipDefenseScale);
			}
			if (num6 <= 0f)
			{
				num6 = 0f;
			}
			num6 *= EW_CONST.DAMAGE_SCALE[num2];
			num += num6;
			if (!CheatManager._disableHitInfo && num6 > 0.01f)
			{
				string text2 = text;
				text = text2 + EW_CONST.EW_HIT_DAMAGE_SET[num2].ToString() + " Damage hurt (add) = " + num6 + "\n";
				text += "++++++++++++++++++++++++++++++++++++\n";
			}
		}
		if (num < 1f)
		{
			num = 1f;
		}
		float num8 = Random.Range(0f, 1f);
		if (!base.Owner.IsPlayerSelf)
		{
			if (num8 < base.Owner.Hit_Params[2])
			{
				num += num * base.Owner.Hit_Params[3];
				beCriticalHit = true;
				string text2 = text;
				text = text2 + "this is a critical hit, daamge = " + num + "\n";
			}
		}
		else if (num8 < base.Owner.Hit_Params[2] + ComboCounter.Instance.CurrentCriChaIncrease)
		{
			num += num * (base.Owner.Hit_Params[3] + ComboCounter.Instance.CurrentCriDamIncrease);
			beCriticalHit = true;
			if (base.Owner.HasActionSwitchFlag(31))
			{
				base.Owner.OnHandleSepcialEquipmentSkill(EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_CRITIAL);
			}
			string text2 = text;
			text = text2 + "this is a critical hit, daamge = " + num + "\n";
		}
		damageTotal = num * base.Owner.Hit_Params[17];
		if (!CheatManager._disableHitInfo)
		{
			string text2 = text;
			text = text2 + "Final damage before scale= " + num + "\n";
			text2 = text;
			text = text2 + "Final damage= " + damageTotal + "\n";
			text += "End to count Damage per Hit\n";
			text2 = text;
			text = text2 + ac.thisObject.name + " current hp befor hit = " + ac.HitPoint + "\n";
			text += "-----------------------------------------------------------------------\n\n";
			Debug.Log(text, null);
		}
		if (base.Owner.HasActionSwitchFlag(3))
		{
			damageTotal = ac.Hit_Params[0] * 10f + 1f;
		}
	}

	public void HitPlayer(ActionController ac, DotHandle dotSH)
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < EW_CONST.EW_HIT_DOT_SET.Length; i++)
		{
			int num3 = (int)EW_CONST.EW_HIT_DOT_SET[i];
			int num4 = (int)EW_CONST.EW_HIT_DOT_VALUE_SET[i];
			if (!(base.Owner.Hit_Params[num3] > 1f))
			{
				continue;
			}
			num = base.Owner.Hit_Params[num3];
			num2 = base.Owner.Hit_Params[num4];
			if (dotSH != null)
			{
				dotSH(EW_CONST.EW_HIT_DOT_SET[i], num, num2);
				if (_owner != null)
				{
					ac.DamageFromWho(num2, _owner);
				}
			}
			break;
		}
		base.Owner.AddComboCount();
	}

	private void UpdateDotSys()
	{
		for (int i = 0; i < _hit_CoreBase.Length; i++)
		{
		}
	}

	private void CountWeaponParams()
	{
		base.Hit_Params_equip[(int)_attributeList._equipAttributes[0].HitParames] += _attributeList._equipAttributes[0].HitValues * ParamScaleMain;
		for (int i = 1; i < _attributeList._equipAttributes.Length; i++)
		{
			if (_attributeList._equipAttributes[i].HitParames == EW_HIT_PARAMS.CRITICAL_STRIKE_CHANCE || _attributeList._equipAttributes[i].HitParames == EW_HIT_PARAMS.CRITICAL_STRIKE_DAMAGE)
			{
				base.Hit_Params_equip[(int)_attributeList._equipAttributes[i].HitParames] += _attributeList._equipAttributes[i].HitValues / 100f * ParamScaleMagic;
			}
			else
			{
				base.Hit_Params_equip[(int)_attributeList._equipAttributes[i].HitParames] += _attributeList._equipAttributes[i].HitValues * ParamScaleMagic;
			}
		}
	}

	public void PlayHitSFX(bool isCriticalHit)
	{
		if (isCriticalHit)
		{
			if (_criticleHitSound.Length != 0)
			{
				SoundManager.Instance.PlaySoundEffect(_criticleHitSound);
			}
		}
		else if (_hitSound.Length != 0)
		{
			SoundManager.Instance.PlaySoundEffect(_hitSound);
		}
	}

	private void Update()
	{
	}

	public void PlayHitEffect(EW_OBJECT_TYPE objT, ref Vector3 point, bool isCriticalHit, EW_HIT_DAMAGE_TYPE ehdt)
	{
		if ((objT == EW_OBJECT_TYPE.OBJ_ENEMY || objT == EW_OBJECT_TYPE.OBJ_PLAYER) && isCriticalHit)
		{
			CameraController.Inst().SetCameraAnimation(0);
			if (objT == EW_OBJECT_TYPE.OBJ_ENEMY && _owner.IsMine)
			{
				EZCriticalBar.Instance.Show(true);
			}
			else if (NetworkManager.Instance.IsPVPEnabled && _owner.IsMine)
			{
				EZCriticalBar.Instance.Show(true);
			}
		}
		CommonHitEffect.Instance.PlayHitEffect(ehdt, objT, isCriticalHit, ref point);
		if (objT != EW_OBJECT_TYPE.OBJ_MECHANISM)
		{
			PlayHitSFX(isCriticalHit);
		}
	}

	public void DisableWeapon(bool disableWeapon)
	{
		for (int i = 0; i < _modelList.Length; i++)
		{
			if (_modelList[i] != null && _modelList[i]._model != null)
			{
				_modelList[i]._model.SetActive(!disableWeapon);
			}
		}
	}

	private void OnDestroy()
	{
		_modelList = null;
	}
}
