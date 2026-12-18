using System.Collections;
using UnityEngine;

public class PlayerSimple : ActionController
{
	public GameObject _levelUpEffect;

	public GameObject _reviveEffect;

	public GameObject _rageEffect;

	public static bool equipmentFormPrefab;

	public Camera _menuCamera;

	public Transform _player;

	public Transform _hidePlayerTrans;

	public Vector3 _dualWeaponScale;

	public Vector3 _heavyWeaponScale;

	private Vector3 _playerOriginPos;

	private bool _isShow = true;

	private static PlayerSimple _instance;

	public bool IsShow
	{
		get
		{
			return _isShow;
		}
		set
		{
			_isShow = value;
		}
	}

	public static PlayerSimple Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(PlayerSimple)) as PlayerSimple;
			}
			return _instance;
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		_instance = null;
	}

	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_PLAYER;
		_canAccetInput = true;
		_nextState = EW_STATE_LIST.STATE_IDLE;
		_currentWeaponSet = 0;
		_attackColliLayer = EW_CONST.LAYER_PLAYER_WEAPON;
		_attackNoneLayer = EW_CONST.LAYER_NONE;
		SetActionSwitchFlag(7);
		base.IsPlayerSelf = true;
	}

	public void Show(bool showAll)
	{
		if (showAll)
		{
			IsShow = true;
			_player.position = _playerOriginPos;
		}
		else
		{
			_player.position = _hidePlayerTrans.position;
			IsShow = false;
		}
	}

	protected override void DestoryEquips(GameObject[] equipList)
	{
		if (equipList == null)
		{
			return;
		}
		for (int i = 0; i < equipList.Length; i++)
		{
			if (!(equipList[i] != null))
			{
				continue;
			}
			EquipList component = equipList[i].GetComponent<EquipList>();
			if (component != null && component._modelList != null)
			{
				for (int j = 0; j < component._modelList.Length; j++)
				{
					if (component._modelList[j]._name.Length > 0 && component._modelList[j]._model != null)
					{
						Glu.EngineCompat.EW2U4Parent.Set(component._modelList[j]._model.transform, component.transform); // PORT (CD-039): Unity 4.2.1 sibling order
						component._modelList[j]._model.transform.localPosition = Vector3.zero;
						component._modelList[j]._model.transform.localRotation = Quaternion.identity;
						component._modelList[j]._model.transform.localScale = component.transform.localScale;
					}
				}
			}
			IObjectEW component2 = _equiptInstance[i].GetComponent<IObjectEW>();
			if (component2 != null && component2.ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK)
			{
				Attacker attacker = _equip[i] as Attacker;
				_currentWeapon.Remove(attacker);
				attacker._hitObject.layer = _attackNoneLayer;
			}
			Glu.EngineCompat.EW2U4Parent.Set(equipList[i].transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			equipList[i].transform.localPosition = Vector3.zero;
			Object.Destroy(equipList[i]);
			equipList[i] = null;
		}
	}

	protected override void ForecUpdateAllEquipsAndData(GameObject[] equipments)
	{
		for (int i = 0; i < _hit_params.Length; i++)
		{
			_hit_params[i] = 0f;
		}
		_hit_params[0] = GameManager.Instance.PlayerProfile.GetCurrentLevelHp();
		_hit_params[6] = 0f;
		_hit_params[5] = 0f;
		if (equipments[5] != null && equipments[6] != null)
		{
			GameManager.Instance._playerWithDual = true;
			_useDual = true;
		}
		else
		{
			GameManager.Instance._playerWithDual = false;
			_useDual = false;
		}
		DestoryEquips(_equiptInstance);
		EquipAllIntance(equipments);
		EquitWeaponAndArmorData();
	}

	protected override void EquitWeaponAndArmorModule()
	{
		bool flag = false;
		for (int i = 0; i < 10; i++)
		{
			if (_equiptInstance[i] != null && _equiptInstance[i].activeInHierarchy)
			{
				Vector3 vector = new Vector3(1f, 1f, 1f);
				_equip[i] = _equiptInstance[i].GetComponent<IObjectEW>();
				if (_equip[i] != null && _equip[i].ObjectType == EW_OBJECT_TYPE.OBJ_ATTACK)
				{
					string text = string.Empty;
					Attacker attacker = _equip[i] as Attacker;
					attacker.Owner = this;
					_currentWeapon.Add(attacker);
					attacker._hitObject.layer = _attackNoneLayer;
					vector = ((!_useDual) ? _heavyWeaponScale : _dualWeaponScale);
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
								if (_useDual)
								{
									component._modelList[j]._model.transform.localScale = vector;
								}
								else
								{
									component._modelList[j]._model.transform.localScale = component._modelList[j]._model.transform.parent.localScale;
								}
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
			for (int l = 0; l < _currentWeapon.Count; l++)
			{
				_weaponTrail[l] = (_currentWeapon[l] as Attacker)._weaponTrail;
			}
		}
		else
		{
			_weaponTrail = new BladeSlide[_currentWeapon.Count];
			for (int m = 0; m < _currentWeapon.Count; m++)
			{
				_weaponTrail[m] = null;
			}
		}
	}

	public void UpdateEquips()
	{
		InitEquips();
		if (IsShow)
		{
			Show(false);
		}
		else
		{
			Show(true);
		}
		SetNextState(EW_STATE_LIST.STATE_IDLE);
	}

	protected override void InitEquips()
	{
		if (equipmentFormPrefab)
		{
			GameObject[] array = new GameObject[10];
			array[3] = _arm;
			array[0] = _helm;
			array[2] = _breast;
			array[1] = _shoulder;
			array[4] = _leg;
			array[5] = _weapon11;
			array[6] = _weapon12;
			array[7] = _weapon21;
			array[8] = _weapon22;
			array[9] = _weaponSp;
			GameObject[] array2 = new GameObject[10];
			for (int i = 0; i < array.Length; i++)
			{
				if (!(array[i] != null))
				{
					continue;
				}
				GameObject gameObject = Object.Instantiate(array[i]) as GameObject;
				AttackerSet component = gameObject.GetComponent<AttackerSet>();
				if (component != null && component._attackerSet != null)
				{
					if (i == 6)
					{
						i--;
					}
					for (int j = 0; j < component._attackerSet.Length; j++)
					{
						array2[i] = Object.Instantiate(component._attackerSet[j]) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(array2[i].transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
						component._attackerSet[j] = null;
						Attacker component2 = array2[i].GetComponent<Attacker>();
						component2._isSingle = true;
						i++;
					}
					Object.Destroy(gameObject);
				}
				else
				{
					array2[i] = gameObject;
				}
			}
			ForecUpdateAllEquipsAndData(array2);
		}
		else if (GameManager.Instance != null)
		{
			GameObject[] equipments = new GameObject[10];
			GameManager.Instance.PlayerProfile.GetEquipmentInstance(equipments);
			ForecUpdateAllEquipsAndData(equipments);
		}
		MaterialManager instance = MaterialManager.Instance;
		instance.UnregisterMaterial(thisObject);
		MaterialAnimUtil.RegisterActor(instance, this);
		MaterialAnimUtil.EnableActor(instance, thisObject, null, null, false);
		for (int k = 0; k < _equiptInstance.Length; k++)
		{
			if (_equiptInstance[k] != null)
			{
				Attacker component3 = _equiptInstance[k].GetComponent<Attacker>();
				if (component3 != null && (component3.WeaponType == EW_WEAPON_TYPE.WEAPON_MAIN || component3.WeaponType == EW_WEAPON_TYPE.WEAPON_SECONDARY))
				{
					MaterialAnimUtil.SetWeaponLevel(instance, component3.WeaponCraftLvl, component3);
				}
			}
		}
	}

	protected override void Start()
	{
		_playerOriginPos = new Vector3(_player.position.x, _player.position.y, _player.position.z);
		Initialize();
		InitEquips();
		base.AniViewer.ConnectFuntion(ref base.AniViewer.PlayParticleEffect, base.PlayParticleEffect);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsStart, AttackStart);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsEnd, AttackEnd);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.FireBullet, base.FireBullet);
		HitPoint = _hit_params[0];
		_hit_params[18] = 100f;
		PowerPoint = _hit_params[18];
		if (!_noHurtAction)
		{
			ClearActionSwitchFlag(7);
		}
		else
		{
			SetActionSwitchFlag(7);
		}
		ChangeState((int)_nextState);
	}

	private IEnumerator SetDefaultMaterial()
	{
		float timer = 3f;
		while (timer > 0f)
		{
			timer -= Time.deltaTime;
			yield return null;
		}
		MaterialManager.Instance.SetMaterial(thisObject, EWShaderType.EWShaderType_Default);
	}

	public override void ResetData()
	{
		if (_hit_params != null)
		{
			HitPoint = _hit_params[0];
			_hit_params[18] = 100f;
			PowerPoint = _hit_params[18];
			thisObject.layer = EW_CONST.LAYER_PLAYER;
			_lockStateChange = false;
		}
	}

	protected override void Update()
	{
	}

	protected override IEnumerator STATE_IDLE()
	{
		_currentState = EW_STATE_LIST.STATE_IDLE;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		if (_useDual)
		{
			base.CurrentAniCodeIdx = 1;
		}
		else
		{
			base.CurrentAniCodeIdx = 0;
		}
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		float timeCount = base.AniViewer.GetCurrentAniLength() * (float)Random.Range(1, 2);
		while (_inState)
		{
			timeCount -= Time.deltaTime;
			if (timeCount < 0f)
			{
				if (_useDual)
				{
					SetNextState(EW_STATE_LIST.STATE_IDLE_DUAL1);
				}
				else
				{
					SetNextState(EW_STATE_LIST.STATE_IDLE_1);
				}
			}
			yield return null;
		}
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_IDLE_1()
	{
		_currentState = EW_STATE_LIST.STATE_IDLE_1;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = Random.Range(0, _stateCode[rr].code.Length);
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_IDLE;
		_inState = true;
		while (_inState)
		{
			if (base.AniViewer.AllOver())
			{
				SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			yield return null;
		}
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_IDLE_DUAL1()
	{
		_currentState = EW_STATE_LIST.STATE_IDLE_DUAL1;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = Random.Range(0, _stateCode[rr].code.Length);
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_IDLE;
		_inState = true;
		while (_inState)
		{
			if (base.AniViewer.AllOver())
			{
				SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			yield return null;
		}
		ChangeState(_nextState);
	}

	protected override void ChangeState(EW_STATE_LIST Function)
	{
		switch (Function)
		{
		case EW_STATE_LIST.STATE_IDLE:
			StartCoroutine(STATE_IDLE());
			break;
		case EW_STATE_LIST.STATE_IDLE_DUAL1:
			StartCoroutine(STATE_IDLE_DUAL1());
			break;
		case EW_STATE_LIST.STATE_IDLE_1:
			StartCoroutine(STATE_IDLE_1());
			break;
		default:
			Debug.LogError("miss state function");
			StartCoroutine(STATE_IDLE());
			break;
		}
	}

	public void Rotate(float angle)
	{
		EW2U4Xf.Rotate(base.transform, new Vector3(0f, angle, 0f));
	}
}
