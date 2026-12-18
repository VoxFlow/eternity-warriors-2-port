using System;
using System.Collections;
using Glu.Plugins.ASocial;
using UnityEngine;

public class PlayerWarrior : ActionController
{
	public int _NID;

	public string _NickName = string.Empty;

	private int _level;

	public static bool equipmentFormPrefab;

	public Action<int, float, float> OnPlayerHPChange;

	public Action<int, float> OnPowerPointChange;

	public Action<int, float> OnStaminaPointChange;

	public Transform _criticalBarPos;

	public BufferEffectsConf[] _BufferEffects;

	public Transform _bufferEffectPos;

	private bool _isAttackBuffActive;

	private bool _canDance;

	public int _specialEquipmentSkillType;

	private float[] _specialEquipSkillRatios = new float[8];

	private float[] _specialEquipSkillValues = new float[8];

	private bool _isDefendBuffActive;

	private string _rank = string.Empty;

	private int _totalScore;

	public int Level
	{
		get
		{
			return _level;
		}
		set
		{
			_level = value;
		}
	}

	public bool IsAttackGBuffActive
	{
		get
		{
			return _isAttackBuffActive;
		}
		set
		{
			_isAttackBuffActive = value;
		}
	}

	public bool IsDedendBuffActive
	{
		get
		{
			return _isDefendBuffActive;
		}
		set
		{
			_isDefendBuffActive = value;
		}
	}

	public override float HitPoint
	{
		get
		{
			return _hitPoint;
		}
		set
		{
			float arg = _hitPoint / _hit_params[0];
			_hitPoint = value;
			if (_hitPoint > _hit_params[0])
			{
				_hitPoint = _hit_params[0];
			}
			if (OnPlayerHPChange != null)
			{
				OnPlayerHPChange(_NID, _hitPoint / _hit_params[0], arg);
			}
		}
	}

	public bool DanceIsCD
	{
		get
		{
			return _gangnum != null && _gangnum.IsEnabled();
		}
	}

	public bool CanDance
	{
		get
		{
			return _gangnum != null && _canDance;
		}
	}

	public string Rank
	{
		get
		{
			return _rank;
		}
	}

	public int TotalScore
	{
		get
		{
			return _totalScore;
		}
	}

	public override float PowerPoint
	{
		get
		{
			return _powerPoint;
		}
		set
		{
			_powerPoint = Mathf.Clamp(value, 0f, _hit_params[18]);
			if (OnPowerPointChange != null)
			{
				OnPowerPointChange(_NID, _powerPoint / _hit_params[18]);
			}
		}
	}

	public override float StaminaPoint
	{
		get
		{
			return _staminaPoint;
		}
		set
		{
			_staminaPoint = Mathf.Clamp(value, 0f, GameManager.Instance.LateGameConst.StMaxForPlayer);
			if (OnStaminaPointChange != null)
			{
				OnStaminaPointChange(_NID, _staminaPoint / 100f);
			}
		}
	}

	public void AddSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE iValue)
	{
		_specialEquipmentSkillType |= 1 << (int)iValue;
	}

	public void ClearSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE iValue)
	{
		_specialEquipmentSkillType &= ~(1 << (int)iValue);
	}

	public bool HasSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE iValue)
	{
		return (_specialEquipmentSkillType & (1 << (int)iValue)) != 0;
	}

	protected override void Awake()
	{
		Logger.log(LOG_TYPE.NetworkDebug, "spawn PlayerWarrior");
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_PLAYER;
		_canAccetInput = true;
		if (_needBorn)
		{
			_nextState = EW_STATE_LIST.STATE_BORN;
		}
		else
		{
			_nextState = EW_STATE_LIST.STATE_IDLE;
		}
		_currentWeaponSet = 0;
		_attackColliLayer = EW_CONST.LAYER_PLAYER_WEAPON;
		_attackNoneLayer = EW_CONST.LAYER_NONE;
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			SetActionSwitchFlag(7);
		}
		if (HasActionSwitchFlag(19))
		{
			Logger.log(LOG_TYPE.Normal, "Awake() setting RPC_ENABLED!");
			base.IsPlayerSelf = false;
			SetActionSwitchFlag(20);
		}
		else
		{
			Logger.log(LOG_TYPE.Normal, "Awake() NOT ENABLED = RPC_ENABLED!");
			base.IsPlayerSelf = true;
		}
		if (CombatController.Instance != null)
		{
			CombatController.Instance.Players.Add(base.gameObject);
			CombatController.Instance.PlayerControllers.Add(this);
		}
		SetScoresAndRank(0, string.Empty);
	}

	public override void OnDestroy()
	{
		OnPlayerHPChange = null;
		OnPowerPointChange = null;
		if ((bool)CombatController.Instance)
		{
			if (base.IsPlayerSelf && (bool)GameManager.Instance)
			{
				PlayerProfile playerProfile = GameManager.Instance.PlayerProfile;
				playerProfile.OnLevelUp = (Action<int>)Delegate.Remove(playerProfile.OnLevelUp, new Action<int>(OnLevelUp));
			}
			OnRemoveFromThreat();
			if ((bool)CombatController.Instance._hud && (bool)CombatController.Instance._hud.playersHudInfo[_NID])
			{
				int updateIdx = HUD.Instance.GetUpdateIdx(_NID);
				CombatController.Instance._hud.playersHudInfo[updateIdx].RenderEnabled(false);
				if (updateIdx != _NID)
				{
					CombatController.Instance._hud.playersHudInfo[0]._nidText.SetActive(false);
					Glu.EngineCompat.EW2U4Parent.Set(CombatController.Instance._hud.playersHudInfo[1]._nidText.transform, CombatController.Instance._hud.playersHudInfo[0].transform); // PORT (CD-039): Unity 4.2.1 sibling order
					CombatController.Instance._hud.playersHudInfo[1]._nidText.SetActive(true);
				}
				CombatController.Instance._hud.HideOtherTitle();
				if (!base.IsMine)
				{
					CombatController.Instance.HideReviveButton();
				}
			}
		}
		if ((bool)MaterialManager.Instance)
		{
			MaterialManager.Instance.UnregisterMaterial(thisObject);
		}
		if ((bool)_arrow && (bool)GameManager.Instance)
		{
			_arrow.Dismiss();
			GameManager.Instance.DestoryObject(_arrow.gameObject);
		}
		BufferEffect.StopAllBuffer(this);
		if (_networkcontroller != null)
		{
			if ((bool)GameManager.Instance)
			{
				GameManager.Instance.DestoryObject(_networkcontroller.gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(_networkcontroller.gameObject);
			}
			_networkcontroller = null;
		}
		base.OnDestroy();
	}

	public override void BufferEffectSource(ref GameObject sourceEffect, ref Transform bufferPos, ref bool isFollowOwner, EW_BUFFER_TYPE bufferType)
	{
		int num = -1;
		for (int i = 0; i < 16; i++)
		{
			if (_BufferEffects[i].Name == bufferType)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			Debug.LogError(string.Concat("Haven't found the buffer effect[", bufferType, "] in BufferEffect in ", thisObject));
		}
		else
		{
			sourceEffect = _BufferEffects[num]._BufferEffect;
			bufferPos = _bufferEffectPos;
			isFollowOwner = _BufferEffects[num]._IsFollowOwner;
		}
	}

	public void OnLevelUp(int level)
	{
		PlayEffect("LevelUp");
		UpdateDataFromLevel();
	}

	public void Revive()
	{
		if (HasActionSwitchFlag(20) && base.IsMine)
		{
			SendRPC("OnRPCRevive", RPCMode.All);
		}
	}

	public void OnRevive()
	{
		Logger.log(LOG_TYPE.PvPBattle, "OnRevive");
		if (base.IsMine)
		{
			GameObject node = Utils.GetNode("CameraTarget", thisObject);
			CameraController cameraController = CameraController.Inst();
			cameraController.SetTarget(node.transform);
		}
		base.AniViewer._particleListArray.PlayParticle("Revive");
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			SetLayer(EW_CONST.LAYER_PLAYER);
			base.Networkcontroller.SetSyncUpdateLerpEnabled(true);
			return;
		}
		Transform child = CombatController.Instance._playerspawn.transform.GetChild(PGSNetworkManager.Instance.LocalParticipant.ParticipantIndex);
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1 && !CombatController.Instance.IsLevelStart)
		{
			SpawnPointInfo component = child.GetComponent<SpawnPointInfo>();
			if ((bool)component)
			{
				EW2U4Xf.SetRot(thisTransform, EW2U4Xf.AngleAxis(component._spawnFaceToAngle, Vector3.up));
			}
			thisTransform.position = child.position;
			EW2U4ControllerWrite.NoteWrite(thisTransform);   // CD-055: 4.2.1 counts a position write, same value included (CK4)
		}
		if (base.IsMine)
		{
			SetLayer(EW_CONST.LAYER_PLAYER);
		}
		else
		{
			SetLayer(EW_CONST.LAYER_PLAYER_2);
		}
	}

	public override void OnHandleSepcialEquipmentSkill(EQUIPMENT_SKILL_TYPE specialEquipmentSkillType)
	{
		if (!HasSpecialEquipmentSkill(specialEquipmentSkillType))
		{
			return;
		}
		float num = UnityEngine.Random.Range(0.01f, 1f);
		if (num > _specialEquipSkillRatios[(int)specialEquipmentSkillType])
		{
			return;
		}
		switch (specialEquipmentSkillType)
		{
		case EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_BY_CURE_MECHANISM:
			if (!base.IsPowerPointFull)
			{
				PowerPoint += _hit_params[18] * _specialEquipSkillValues[(int)specialEquipmentSkillType];
			}
			break;
		case EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_CRITIAL:
			if (!base.IsPowerPointFull)
			{
				PowerPoint += _specialEquipSkillValues[(int)specialEquipmentSkillType];
				CombatController.Instance.ShowFloatUpRageRecover(_specialEquipSkillValues[(int)specialEquipmentSkillType]);
			}
			break;
		case EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_MAX:
			_hit_params[18] = GameManager.Instance.LateGameConst.MPMaxForPlayer * (1f + _specialEquipSkillValues[(int)specialEquipmentSkillType]);
			ConsoleManager.Instance.OutputToConsole("total rage = " + _hit_params[18], EW_OUTPUT_TYPE.DAMAGE);
			break;
		case EQUIPMENT_SKILL_TYPE.EXTRA_PVP_DEFENSE_SCALE:
			_specialEquipDefenseScale = _specialEquipSkillValues[(int)specialEquipmentSkillType];
			ConsoleManager.Instance.OutputToConsole("total pvp special defense scale = " + _specialEquipDefenseScale + ", player nid[" + _NID + "]", EW_OUTPUT_TYPE.DAMAGE);
			break;
		case EQUIPMENT_SKILL_TYPE.EXTRA_PVP_DAMAGE_SCALE:
			_specialEquipDamageScale = _specialEquipSkillValues[(int)specialEquipmentSkillType];
			ConsoleManager.Instance.OutputToConsole("total pvp special damage scale = " + _specialEquipDamageScale + ", player nid[" + _NID + "]", EW_OUTPUT_TYPE.DAMAGE);
			break;
		}
	}

	public override void OnCure(float curePoint)
	{
		base.OnCure(curePoint);
		PlayEffect("Cure");
	}

	public override void OnPowerFull(float point)
	{
		base.OnPowerFull(point);
		PlayEffect("Rage");
	}

	public void AddPotionAttBuff()
	{
		BufferEffect.AddBufferTo(this, (float)GameManager.Instance.LateGameConst.AttackBuffEffect / 100f, EW_BUFFER_TYPE.POTION_ADD_ATTACK);
		IsAttackGBuffActive = true;
		SetActionSwitchFlag(28);
		SetActionSwitchFlag(24);
	}

	public void AddPotionDefBuff()
	{
		BufferEffect.AddBufferTo(this, (float)GameManager.Instance.LateGameConst.DefendBuffEffect / 100f, EW_BUFFER_TYPE.POTION_ADD_DEFENSE);
		IsDedendBuffActive = true;
		SetActionSwitchFlag(28);
		SetActionSwitchFlag(25);
	}

	public override void OnAddBuffEffect(BufferEffect bufferEffect)
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			CombatController.Instance._hud.addBuff(_NID, bufferEffect.BufferType);
		}
		_selfBufferEffect.Add(bufferEffect);
		switch (bufferEffect.BufferType)
		{
		case EW_BUFFER_TYPE.ATTACK:
			SetActionSwitchFlag(24);
			break;
		case EW_BUFFER_TYPE.DEFENSE:
			SetActionSwitchFlag(25);
			break;
		case EW_BUFFER_TYPE.CURE:
		{
			float bufferEffectPercentValue7 = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			StartCoroutine("UpdateCureBuff", bufferEffectPercentValue7);
			break;
		}
		case EW_BUFFER_TYPE.CURE_IMMEDINTLY:
		{
			float bufferEffectPercentValue3 = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			OnCure(base.FullHpValue * bufferEffectPercentValue3);
			break;
		}
		case EW_BUFFER_TYPE.RAGE:
		{
			float bufferEffectPercentValue2 = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			StartCoroutine("UpdateRageBuff", bufferEffectPercentValue2);
			break;
		}
		case EW_BUFFER_TYPE.RAGE_IMMEDINTLY:
		{
			float bufferEffectPercentValue4 = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			OnPowerFull(base.FullMpValue * bufferEffectPercentValue4);
			break;
		}
		case EW_BUFFER_TYPE.SPEED:
		case EW_BUFFER_TYPE.SUB_SPEED:
			SetActionSwitchFlag(26);
			break;
		case EW_BUFFER_TYPE.AVATAR:
			SetActionSwitchFlag(27);
			_avatar_buff_damange_scale = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			StartCoroutine("UpdateAvatarBuffEffect", 2);
			break;
		case EW_BUFFER_TYPE.POTION_ADD_ATTACK:
			SetActionSwitchFlag(28);
			SetActionSwitchFlag(5);
			break;
		case EW_BUFFER_TYPE.POTION_ADD_DEFENSE:
			SetActionSwitchFlag(28);
			SetActionSwitchFlag(25);
			break;
		case EW_BUFFER_TYPE.ON_FIRE:
		{
			float bufferEffectPercentValue6 = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			if (HasActionSwitchFlag(20) && base.IsNetworkSyncEnabled)
			{
				SendRPC("OnRPCAddDot", RPCMode.Others, 28, bufferEffect.TimeRemaining, base.FullHpValue * bufferEffectPercentValue6);
			}
			AddDot(EW_HIT_DOT_TYPE_SET.FIRE, bufferEffect.TimeRemaining, base.FullHpValue * bufferEffectPercentValue6);
			break;
		}
		case EW_BUFFER_TYPE.ON_ICE:
		{
			float bufferEffectPercentValue5 = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			MaterialAnimUtil.FlashActor(MaterialManager.Instance, thisObject, GameManager.Instance.LateGameConst.HurtDotFreezeColor, bufferEffect.TimeRemaining);
			StopCoroutine("UpdateBuffFreeze");
			StartCoroutine("UpdateBuffFreeze", bufferEffectPercentValue5);
			break;
		}
		case EW_BUFFER_TYPE.ON_POISON:
		{
			float bufferEffectPercentValue = BufferEffect.GetBufferEffectPercentValue(this, bufferEffect.BufferType);
			if (HasActionSwitchFlag(20) && base.IsNetworkSyncEnabled)
			{
				SendRPC("OnRPCAddDot", RPCMode.Others, 26, bufferEffect.TimeRemaining, base.FullHpValue * bufferEffectPercentValue);
			}
			AddDot(EW_HIT_DOT_TYPE_SET.POISON, bufferEffect.TimeRemaining, HitPoint * bufferEffectPercentValue);
			break;
		}
		case EW_BUFFER_TYPE.SUB_ATTACK:
		case EW_BUFFER_TYPE.SUB_DEFENSE:
			break;
		}
	}

	private IEnumerator UpdateCureBuff(float val)
	{
		while (true)
		{
			OnCure(base.FullHpValue * val);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private IEnumerator UpdateRageBuff(float val)
	{
		while (true)
		{
			OnPowerFull(base.FullMpValue * val);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private IEnumerator UpdateBuffFreeze(float chance)
	{
		RndPool<float> rndPool = new RndPool<float>((long)Time.realtimeSinceStartup, 10, 0f, 1f);
		while (true)
		{
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			if (chance >= rndPool.Next())
			{
				AddDot(EW_HIT_DOT_TYPE_SET.FREEZE, 2f, 0f);
			}
		}
	}

	private IEnumerator UpdateAvatarBuffEffect(float time)
	{
		float ToTargetTransformScale = 2f;
		Vector3 orginalScale = _orginalScale;
		float intervalTimer = 0f;
		while (intervalTimer <= time)
		{
			yield return null;
			intervalTimer += Time.deltaTime;
			thisTransform.localScale = Vector3.Lerp(orginalScale, ToTargetTransformScale * orginalScale, intervalTimer / time);
			EW2U4ControllerWrite.NoteWrite(thisTransform);   // CD-055: a scale write, same value included (CK9)
		}
	}

	private IEnumerator ReturnNormal(float time)
	{
		Vector3 orginalScale = thisTransform.localScale;
		float intervalTimer = 0f;
		float ew2Window = 0f; // CD-033 v4: the compounding Lerp runs once per shipped 30 fps frame (and on the exit iteration)
		while (intervalTimer <= time)
		{
			yield return null;
			intervalTimer += Time.deltaTime;
			if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDue(ref ew2Window) || intervalTimer > time) thisTransform.localScale = Vector3.Lerp(thisTransform.localScale, _orginalScale, intervalTimer / time);
			EW2U4ControllerWrite.NoteWrite(thisTransform);   // CD-055 (CK9)
			Vector3 pos = new Vector3(thisTransform.position.x, 0f, thisTransform.position.z);
			if (thisTransform.position.y < 0f)
			{
				thisTransform.position = pos;
				EW2U4ControllerWrite.NoteWrite(thisTransform);   // CD-055 (CK4)
			}
		}
	}

	public override void OnUpdateBuffEffect(EW_BUFFER_TYPE bufferType, float deltaTime)
	{
	}

	public override void OnRemoveBuffEffect(EW_BUFFER_TYPE bufferType)
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			CombatController.Instance._hud.removeBuff(_NID, bufferType);
		}
		switch (bufferType)
		{
		case EW_BUFFER_TYPE.ATTACK:
			ClearActionSwitchFlag(24);
			break;
		case EW_BUFFER_TYPE.DEFENSE:
			ClearActionSwitchFlag(10);
			break;
		case EW_BUFFER_TYPE.CURE:
			StopCoroutine("UpdateCureBuff");
			break;
		case EW_BUFFER_TYPE.RAGE:
			StopCoroutine("UpdateRageBuff");
			break;
		case EW_BUFFER_TYPE.SPEED:
		case EW_BUFFER_TYPE.SUB_SPEED:
			ClearActionSwitchFlag(26);
			break;
		case EW_BUFFER_TYPE.AVATAR:
			ClearActionSwitchFlag(27);
			_avatar_buff_damange_scale = 0f;
			StartCoroutine("ReturnNormal", 2);
			break;
		case EW_BUFFER_TYPE.ON_ICE:
			StopCoroutine("UpdateBuffFreeze");
			break;
		case EW_BUFFER_TYPE.POTION_ADD_ATTACK:
			ClearActionSwitchFlag(28);
			ClearActionSwitchFlag(24);
			break;
		case EW_BUFFER_TYPE.POTION_ADD_DEFENSE:
			ClearActionSwitchFlag(28);
			ClearActionSwitchFlag(10);
			break;
		case EW_BUFFER_TYPE.CURE_IMMEDINTLY:
		case EW_BUFFER_TYPE.RAGE_IMMEDINTLY:
		case EW_BUFFER_TYPE.SUB_ATTACK:
		case EW_BUFFER_TYPE.SUB_DEFENSE:
		case EW_BUFFER_TYPE.ON_FIRE:
		case EW_BUFFER_TYPE.ON_POISON:
			break;
		}
	}

	public override void OnNetworkInstance()
	{
		Debug.Log("OnNetworkInstance Player isMine = " + base.IsMine);
		if (base.IsMine)
		{
			Logger.log(LOG_TYPE.NetworkDebug, "Player New object instanted by me");
			Logger.log(LOG_TYPE.NetworkDebug, "OnNetworkInstance with me pos = " + thisTransform.position);
			if (PGSNetworkManager.UsingPGS)
			{
				PlayGameServices.Participant localParticipant = PGSNetworkManager.Instance.LocalParticipant;
				_NID = ((!localParticipant.IsRoomCreator) ? 1 : 0);
				Logger.logError(LOG_TYPE.NetworkDebug, "OnNetworkInstance _NID = " + _NID);
				_NickName = obfuscateName(localParticipant.DisplayName);
				CombatController.Instance.OnSetNickNameText(_NID, _NickName);
				base.IsPlayerSelf = true;
				Initialize();
				return;
			}
			_NID = NetworkManager.Instance.NID;
			_NickName = NetworkManager.Instance.NickName;
			CombatController.Instance.OnSetNickNameText(_NID, _NickName);
			base.IsPlayerSelf = true;
		}
		else
		{
			SetActionSwitchFlag(17);
			_canAccetInput = false;
			SetActionSwitchFlag(21);
			GameObject node = Utils.GetNode("Direction_halo", thisObject);
			node.SetActive(false);
		}
		Initialize();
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
			UnityEngine.Object.Destroy(equipList[i]);
			equipList[i] = null;
		}
	}

	protected override void ForecUpdateAllEquipsAndData(GameObject[] equipments)
	{
		Array.Copy(_attributeList._attribute, _hit_params, Mathf.Min(_hit_params.Length, _attributeList._attribute.Length));
		UpdateDataFromLevel();
		DestoryEquips(_equiptInstance);
		EquipAllIntance(equipments);
		EquitWeaponAndArmorData();
		string[] array = new string[10];
		GameManager.Instance.PlayerProfile.GetEquipmentItemIds(array);
		ActiveEquipmentSkill(array);
		if (HasActionSwitchFlag(20) && base.IsMine)
		{
			string text = string.Join(",", array);
			string[] array2 = new string[39];
			for (int i = 0; i < base.Hit_Params.Length; i++)
			{
				string text2 = base.Hit_Params[i].ToString();
				array2[i] = text2;
			}
			string text3 = string.Join(",", array2);
			Attacker attacker = CombatController.Instance.PlayerController._currentWeapon[0] as Attacker;
			SendRPC("OnRPCRebindEquip", RPCMode.OthersBuffered, text, text3, attacker.WeaponCraftLvl, base.FullHpValue);
		}
		Attacker attacker2 = _currentWeapon[0] as Attacker;
		if (!attacker2._isSingle)
		{
		}
	}

	public void ActiveEquipmentSkill(string[] itemIds)
	{
		_canDance = false;
		CombatController.Instance._buttonInput.SetButtonActive(ButtonInput.BUTTONID.SPECIAL, false);
		EQUIPMENT_SKILL_TYPE eST = EQUIPMENT_SKILL_TYPE.NORMAL;
		AddSpecialEquipmentSkill(eST);
		foreach (string text in itemIds)
		{
			if (!GameManager.Instance.IsSpecialEquipment(text, ref eST))
			{
				continue;
			}
			SetActionSwitchFlag(31);
			AddSpecialEquipmentSkill(eST);
			switch (eST)
			{
			case EQUIPMENT_SKILL_TYPE.GANGNUM_STYLE_DANCE:
				if (CombatController.Instance.CanUseGangnan)
				{
					_canDance = true;
					CombatController.Instance._buttonInput.SetButtonActive(ButtonInput.BUTTONID.SPECIAL, true);
				}
				break;
			case EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_BY_CURE_MECHANISM:
			case EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_CRITIAL:
				GameManager.Instance.GetSpecialEquipmentInfo(text, ref _specialEquipSkillRatios, ref _specialEquipSkillValues);
				break;
			case EQUIPMENT_SKILL_TYPE.EXTRA_RECOVER_MP_MAX:
			case EQUIPMENT_SKILL_TYPE.EXTRA_PVP_DAMAGE_SCALE:
			case EQUIPMENT_SKILL_TYPE.EXTRA_PVP_DEFENSE_SCALE:
				GameManager.Instance.GetSpecialEquipmentInfo(text, ref _specialEquipSkillRatios, ref _specialEquipSkillValues);
				ConsoleManager.Instance.OutputToConsole("active pvp special equip id = " + text + ", player nid[" + _NID + "]", EW_OUTPUT_TYPE.DAMAGE);
				OnHandleSepcialEquipmentSkill(eST);
				break;
			}
		}
	}

	protected override void InitEquips()
	{
		if (equipmentFormPrefab)
		{
			base.InitEquips();
			EquitWeaponAndArmorData();
		}
		else if (GameManager.Instance != null)
		{
			GameObject[] equipments = new GameObject[10];
			GameManager.Instance.PlayerProfile.GetEquipmentInstance(equipments);
			ForecUpdateAllEquipsAndData(equipments);
		}
	}

	private void UpdateDataFromLevel()
	{
		if (!base.IsMine)
		{
			return;
		}
		_level = GameManager.Instance.PlayerProfile.CurrentLevel;
		_hit_params[0] = GameManager.Instance.PlayerProfile.GetCurrentLevelHp();
		for (int i = 0; i < 10; i++)
		{
			if (_equip[i] != null && _equiptInstance[i] != null && _equiptInstance[i].activeInHierarchy && _equip[i].ObjectType == EW_OBJECT_TYPE.OBJ_ARMOR)
			{
				Defender defender = _equip[i] as Defender;
				_hit_params[0] += defender.Hit_Params_equip[0];
			}
		}
		HitPoint = _hit_params[0];
		_dangerousHP = _hit_params[0] * 0.2f;
		_hit_params[18] = GameManager.Instance.LateGameConst.MPMaxForPlayer;
	}

	protected override void Start()
	{
		Logger.log(LOG_TYPE.Normal, "Start() " + base.IsMine);
		if (HasActionSwitchFlag(20) && base.IsMine)
		{
			int currentDamageLvl = base.CurrentAttackSkill.CurrentDamageLvl;
			int currentRageLvl = base.CurrentAttackSkill.CurrentRageLvl;
			int currentSpecialLvl = base.CurrentAttackSkill.CurrentSpecialLvl;
			int currentDamageLvl2 = base.CurrentDefenseSkill.CurrentDamageLvl;
			int currentRageLvl2 = base.CurrentDefenseSkill.CurrentRageLvl;
			int currentSpecialLvl2 = base.CurrentDefenseSkill.CurrentSpecialLvl;
			int currentDamageLvl3 = base.CurrentChargeSkill.CurrentDamageLvl;
			int currentRageLvl3 = base.CurrentChargeSkill.CurrentRageLvl;
			int currentSpecialLvl3 = base.CurrentChargeSkill.CurrentSpecialLvl;
			string text = GameCenterBinding.playerAlias();
			if (NetworkManager.Instance.IsPVPEnabled && !PvPManager.Instance.IsUsingGameCenter)
			{
				text = HttpManager.Instance.GCID;
			}
			SendRPC("OnRPCGetPlayerInfo", RPCMode.OthersBuffered, _NID, _NickName, currentDamageLvl, currentRageLvl, currentSpecialLvl, currentDamageLvl2, currentRageLvl2, currentSpecialLvl2, currentDamageLvl3, currentRageLvl3, currentSpecialLvl3, GameManager.Instance.PlayerProfile.DragonPoint, GameManager.Instance.CanSelfGetArenaReward, PvPManager.Instance.Score, PvPManager.Instance.PowerScore, GameManager.Instance.PlayerProfile.PvPWinningStreak, text);
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				_attackColliLayer = EW_CONST.LAYER_PLAYER_WEAPON;
				thisObject.layer = EW_CONST.LAYER_PLAYER;
			}
			else if (base.IsMine)
			{
				_attackColliLayer = EW_CONST.LAYER_PLAYER_WEAPON;
				thisObject.layer = EW_CONST.LAYER_PLAYER;
			}
			else
			{
				_attackColliLayer = EW_CONST.LAYER_PLAYER_WEAPON_2;
				thisObject.layer = EW_CONST.LAYER_PLAYER_2;
			}
			StartCoroutine(BindPlayerIndicator(_NID));
		}
		if ((CombatController.Instance.IsDragonLevel() || CombatController.Instance.IsArenaLevel()) && GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			StartCoroutine(BindPlayerIndicatorInDragon());
		}
		_reviveTime = 0f;
		Initialize();
		if (_isPlayerSelf)
		{
			CombatController.Instance.PlayerController = this;
		}
		OnPlayerHPChange = (Action<int, float, float>)Delegate.Combine(OnPlayerHPChange, global::Glu.EngineCompat.EW2U4Delegate.Of(CombatController.Instance, __ew2t => new Action<int, float, float>(__ew2t.OnPlayerHPChange), "OnPlayerHPChange"));
		OnPowerPointChange = (Action<int, float>)Delegate.Combine(OnPowerPointChange, global::Glu.EngineCompat.EW2U4Delegate.Of(CombatController.Instance, __ew2t => new Action<int, float>(__ew2t.OnPowerPointChange), "OnPowerPointChange"));
		OnStaminaPointChange = (Action<int, float>)Delegate.Combine(OnStaminaPointChange, global::Glu.EngineCompat.EW2U4Delegate.Of(CombatController.Instance, __ew2t => new Action<int, float>(__ew2t.OnStaminaPointChange), "OnStaminaPointChange"));
		if (base.IsMine)
		{
			Array.Copy(_attributeList._attribute, _hit_params, Mathf.Min(_hit_params.Length, _attributeList._attribute.Length));
			InitEquips();
			ResetData();
		}
		BindCameraAndLight();
		AiManager.Instance.CurrentTicketsCount = 0;
		if (!base.IsMine)
		{
			SetActionSwitchFlag(17);
		}
		if (!HasActionSwitchFlag(17))
		{
			CombatController.Instance._buttonInput.ConnectionFunction(ButtonAction);
			CombatController.Instance._joyStick.ConnectionFunction(base.StickAction);
		}
		base.AniViewer.ConnectFuntion(ref base.AniViewer.PlayParticleEffect, base.PlayParticleEffect);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsStart, AttackStart);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AttackIsEnd, AttackEnd);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.FireBullet, base.FireBullet);
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			_chargeThresHoldMax = HitPoint * GameManager.Instance.LateGameConst.ChargeThreshold;
			_thresholdMax = GameManager.Instance.PlayerProfile.getCurrentThreshold() * HitPoint;
			if (_hurtBase != null)
			{
				_threshold = _thresholdMax;
				_hurtBase._hitInfo.ThresHoldMax = _thresholdMax;
			}
		}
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
		ClearActionSwitchFlag(2);
		ClearActionSwitchFlag(3);
		ClearActionSwitchFlag(27);
		ChangeState((int)_nextState);
		MaterialManager instance = MaterialManager.Instance;
		MaterialAnimUtil.RegisterActor(instance, this);
		if (SceneSettings.g_lightInfo._isXRayEnabled && GameManager.Instance.LodLevel > GameManager.Instance.LateGameConst.LowerDeviceLodLevel)
		{
			_isSupportXRay = true;
		}
		MaterialAnimUtil.EnableHero(instance, thisObject, SceneSettings.g_lightInfo, _isSupportXRay);
		if (base.IsMine)
		{
			EZCriticalBar.Instance.Anchor = _criticalBarPos;
		}
		_isSpawned = true;
		for (int i = 0; i < _equiptInstance.Length; i++)
		{
			if (_equiptInstance[i] != null)
			{
				Attacker component = _equiptInstance[i].GetComponent<Attacker>();
				if (component != null && (component.WeaponType == EW_WEAPON_TYPE.WEAPON_MAIN || component.WeaponType == EW_WEAPON_TYPE.WEAPON_SECONDARY))
				{
					MaterialAnimUtil.SetWeaponLevel(instance, component.WeaponCraftLvl, component);
				}
			}
		}
	}

	protected override IEnumerator STATE_DIE()
	{
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1 && PGSNetworkManager.Instance.IsMultiplayerMode && base.IsMine)
		{
			CameraController.Inst().SetCameraAnimationByName("pvpKillPlayer");
			SendRPC("OnRPCSetTimeScale", RPCMode.All, 0.5f);
		}
		HandleDie();
		float timeCount = 0f;
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		while (_inState)
		{
			if (base.AniViewer.AllOver() && NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1 && PGSNetworkManager.Instance.IsMultiplayerMode && base.IsMine)
			{
				SendRPC("OnRPCSetTimeScale", RPCMode.All, 1f);
			}
			timeCount += Time.deltaTime;
			if (timeCount > 4f)
			{
				if (HasSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE.AUTO_REVIVE_ONCE))
				{
					OnHandleAutoRevive();
				}
				else if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_DEATHMARCH)
				{
					Resurge();
				}
			}
			yield return null;
		}
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		Debug.Log("STATE_DIE _nextState = " + _nextState);
		ChangeState(_nextState);
	}

	protected override void HandleDie()
	{
		base.HandleDie();
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			RemoveFromThreat();
		}
		if (!(CombatController.Instance != null))
		{
			return;
		}
		bool isShowResurgeWindow = true;
		if (HasSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE.AUTO_REVIVE_ONCE) || NetworkManager.Instance.IsPVPEnabled)
		{
			isShowResurgeWindow = false;
		}
		if (HasSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE.AUTO_REVIVE_ONCE))
		{
			return;
		}
		if (HasActionSwitchFlag(19))
		{
			if ((NetworkManager.Instance.IsPVPEnabled && base.IsMine) || !NetworkManager.Instance.IsPVPEnabled)
			{
				CombatController.Instance.PlayerDeadNotification(base.IsMine, isShowResurgeWindow);
				SendRPC("OnRPCPlayerDead", RPCMode.Others);
			}
		}
		else
		{
			CombatController.Instance.PlayerDeadNotification(true, isShowResurgeWindow);
		}
	}

	public override void HandleBorn()
	{
	}

	public void Resurge()
	{
		Revive();
		SetNextState(EW_STATE_LIST.STATE_REVIVE, true);
	}

	public void PVPRespawn()
	{
		Revive();
		SetNextState(EW_STATE_LIST.STATE_PVP_RESPAWN, true);
	}

	public void Die()
	{
		SetNextState(EW_STATE_LIST.STATE_DIE, true);
	}

	private void RebornAniOver(int param)
	{
		_inState = false;
	}

	private void BindCameraAndLight()
	{
		if ((bool)CombatController.Instance && base.IsPlayerSelf)
		{
			SceneSettings g_lightInfo = SceneSettings.g_lightInfo;
			if (g_lightInfo != null)
			{
				g_lightInfo.BindLightingData();
			}
			PlayerProfile playerProfile = GameManager.Instance.PlayerProfile;
			playerProfile.OnLevelUp = (Action<int>)Delegate.Combine(playerProfile.OnLevelUp, new Action<int>(OnLevelUp));
		}
	}

	public IEnumerator BindPlayerIndicator(int NID)
	{
		if (!CombatController.Instance.Player)
		{
			yield return new EW2U4WaitForSeconds(0.2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			yield return StartCoroutine(BindPlayerIndicator(NID));
			yield break;
		}
		GameObject playerIndicator = ArrowManager.Instance.PlayerIndicators[NID];
		playerIndicator = GameManager.Instance.InstanceObject(playerIndicator, Vector3.zero, Quaternion.identity);
		Arrow arrow = playerIndicator.GetComponent<Arrow>();
		arrow.PlayerTransform = CombatController.Instance.Player.transform;
		arrow.Self = thisTransform;
		if (base.IsMine)
		{
			arrow._type = ARROW_TYPE.PLAYER_INDICATOR;
		}
		else
		{
			arrow._type = ARROW_TYPE.AVATAR_INDICATOR;
		}
		arrow.Anchor = Utils.GetNode("IndicatorPoint", thisObject).transform;
		SetArrow(arrow);
	}

	public IEnumerator BindPlayerIndicatorInDragon()
	{
		GameObject playerIndicator = ArrowManager.Instance.PlayerIndicators[0];
		playerIndicator = GameManager.Instance.InstanceObject(playerIndicator, Vector3.zero, Quaternion.identity);
		Arrow arrow = playerIndicator.GetComponent<Arrow>();
		arrow.PlayerTransform = CombatController.Instance.Player.transform;
		arrow.Self = thisTransform;
		arrow._type = ARROW_TYPE.PLAYER_INDICATOR;
		arrow.Anchor = Utils.GetNode("IndicatorPoint", thisObject).transform;
		SetArrow(arrow);
		yield break;
	}

	protected override IEnumerator STATE_REVIVE()
	{
		_currentState = EW_STATE_LIST.STATE_REVIVE;
		thisObject.layer = EW_CONST.LAYER_DIE;
		int rr = (int)_currentState;
		HitPoint = 1f;
		base.CurrentAniCodeIdx = _reviveBase.CurrnetAniPoint;
		base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		SetActionSwitchFlag(0);
		_inState = true;
		_moveSpeed = Vector3.zero;
		_hit_params[17] = _reviveBase._reviveDamagePercent;
		if (CombatController.Instance != null)
		{
			_hit_params[17] = GameManager.Instance.LateGameConst.ReviveDamage;
			if (CombatController.Instance.IsDragonLevel() && !CombatController.Instance.DragonNomalEnemy)
			{
				_hit_params[17] = GameManager.Instance.LateGameConst.ReviveDamageForDragon;
			}
		}
		if (HasSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE.AUTO_REVIVE_ONCE))
		{
			_hit_params[17] = GameManager.Instance.LateGameConst.ReviveDamageForAutoRevive;
		}
		SetActionSwitchFlag(5);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.ChangeGameSpeed, base.ChangeGameSpeed);
		base.AniViewer.ConnectFuntion(ref base.AniViewer.FireRangeDamage, base.FireRangeDamage);
		_damageSet = 65535;
		while (_inState)
		{
			if (base.AniViewer.AllOver())
			{
				if (_reviveBase.NextAni > 0)
				{
					base.CurrentAniCodeIdx = _reviveBase.CurrnetAniPoint;
					base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
				}
				else
				{
					SetNextState(EW_STATE_LIST.STATE_IDLE, true);
				}
			}
			yield return null;
		}
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.ChangeGameSpeed, base.ChangeGameSpeed);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.FireRangeDamage, base.FireRangeDamage);
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(5);
		ClearActionSwitchFlag(0);
		_reviveTime = _reviveBase._reviveTime;
		_hit_params[17] = 1f;
		float hpValue = HitPoint;
		float powerValue = PowerPoint;
		Spawn();
		if (HasSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE.AUTO_REVIVE_ONCE))
		{
			HitPoint = hpValue + base.FullHpValue * GameManager.Instance.LateGameConst.FancyHatHpRecoverPercent;
			ClearSpecialEquipmentSkill(EQUIPMENT_SKILL_TYPE.AUTO_REVIVE_ONCE);
			PowerPoint = powerValue;
		}
		AddToThreat();
	}

	protected override IEnumerator STATE_STAND()
	{
		_currentState = EW_STATE_LIST.STATE_STAND;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		base.AniViewer.ConnectFuntion(ref base.AniViewer.AnimationOver, base.StandAniOver);
		SetActionSwitchFlag(0);
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		while (_inState)
		{
			yield return null;
		}
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(0);
		base.AniViewer.DisconnectFuntion(ref base.AniViewer.AnimationOver, base.StandAniOver);
		ChangeState(_nextState);
	}

	protected IEnumerator STATE_PVP_RESPAWN()
	{
		Logger.log(LOG_TYPE.PvPBattle, "STATE_PVP_RESPAWN");
		ClearActionSwitchFlag(0);
		_currentState = EW_STATE_LIST.STATE_PVP_RESPAWN;
		_beHitType = EW_HIT_TYPE.NORMAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		if ((bool)base.AniViewer)
		{
			base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx]);
		}
		_moveSpeed = Vector3.zero;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_inState = true;
		while (_inState)
		{
			if (base.AniViewer.AllOver())
			{
				Logger.log(LOG_TYPE.PvPBattle, "respawn over");
				ResetData();
				SetNextState(EW_STATE_LIST.STATE_IDLE);
			}
			yield return null;
		}
		ChangeState(_nextState);
	}

	public override void ResetData()
	{
		if (_hit_params == null)
		{
			return;
		}
		HitPoint = _hit_params[0];
		PowerPoint = _hit_params[18];
		if (NetworkManager.Instance.IsPVPEnabled && base.IsMine)
		{
			StaminaPoint = GameManager.Instance.LateGameConst.StMaxForPlayer;
			_thresholdMax = GameManager.Instance.PlayerProfile.getCurrentThreshold() * _hit_params[0];
			if (_hurtBase != null)
			{
				_threshold = _thresholdMax;
				_hurtBase._hitInfo.ThresHoldMax = _thresholdMax;
			}
		}
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			thisObject.layer = EW_CONST.LAYER_PLAYER;
		}
		else if (base.IsMine)
		{
			thisObject.layer = EW_CONST.LAYER_PLAYER;
		}
		else
		{
			_attackColliLayer = EW_CONST.LAYER_PLAYER_WEAPON_2;
			thisObject.layer = EW_CONST.LAYER_PLAYER_2;
		}
		_lockStateChange = false;
	}

	public void Spawn()
	{
		ResetData();
		ChangeState(EW_STATE_LIST.STATE_IDLE);
	}

	public void RemoveFromThreat()
	{
		if (HasActionSwitchFlag(20))
		{
			SendRPC("OnRPCRemoveFromThreat", RPCMode.Server);
		}
		else if (!HasActionSwitchFlag(19))
		{
			OnRemoveFromThreat();
		}
	}

	public void OnRemoveFromThreat()
	{
		foreach (ActionController enemy in CombatController.Instance.Enemys)
		{
			if (enemy != null && enemy.AI_NPC != null)
			{
				enemy.AI_NPC.RemoveThreatTarget(this);
			}
		}
		CombatController.Instance.Players.Remove(thisObject);
		CombatController.Instance.PlayerControllers.Remove(this);
	}

	public void AddToThreat()
	{
		if (HasActionSwitchFlag(20))
		{
			Logger.log(LOG_TYPE.Normal, "AddToThreat() THIS IS GOOD!");
			SendRPC("OnRPCAddToThreat", RPCMode.Server);
		}
		else if (!HasActionSwitchFlag(19))
		{
			Logger.logError(LOG_TYPE.Normal, "AddToThreat() THIS IS NOT GOOD!");
			OnAddToThreat();
		}
	}

	public void OnAddToThreat()
	{
		if (!CombatController.Instance.Players.Contains(thisObject))
		{
			CombatController.Instance.Players.Add(thisObject);
		}
		if (!CombatController.Instance.PlayerControllers.Contains(this))
		{
			CombatController.Instance.PlayerControllers.Add(this);
		}
		foreach (ActionController enemy in CombatController.Instance.Enemys)
		{
			if (enemy != null && enemy.AI_NPC != null)
			{
				Logger.log(LOG_TYPE.Normal, "OnAddToThreat() addding to threat!");
				enemy.AI_NPC.SetThreat(10f, this);
			}
		}
	}

	public void OnHandleAutoRevive()
	{
		if (base.IsMine)
		{
			Resurge();
			FlurryManager.Instance.SendEvent_FancyHatRevive(GameManager.Instance.SelectedStageId, GameManager.Instance.PlayerProfile.CurrentLevel);
		}
		IObjectEW[] allEquipments = base.AllEquipments;
		foreach (IObjectEW objectEW in allEquipments)
		{
			if (objectEW != null)
			{
				objectEW.SendMessage("DisableFancyHatEffect", SendMessageOptions.DontRequireReceiver);
			}
		}
		if (HasActionSwitchFlag(19) && base.IsMine)
		{
			SendRPC("OnRPCAutoRevive", RPCMode.Others);
		}
	}

	public void SetScoresAndRank(int totalScore, string rank)
	{
		_totalScore = totalScore;
		_rank = rank;
	}

	private IEnumerator STATE_IDLE_SPECIAL()
	{
		_currentState = EW_STATE_LIST.STATE_IDLE_SPECIAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = 0;
		base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
		SetActionSwitchFlag(16);
		SetActionSwitchFlag(15);
		SetActionSwitchFlag(0);
		_moveSpeed = Vector3.zero;
		_inState = true;
		while (_inState)
		{
			yield return null;
		}
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(0);
		ChangeState(_nextState);
	}

	private void StartGangnum()
	{
		if (HasActionSwitchFlag(20))
		{
			SendRPC("OnRPCGangnumEnabled", RPCMode.All, true, base.Networkcontroller.guid);
		}
		else if (!HasActionSwitchFlag(19))
		{
			OnGangnumEnabled(true);
		}
	}

	private void StopGangnum()
	{
		if (HasActionSwitchFlag(20))
		{
			SendRPC("OnRPCGangnumEnabled", RPCMode.All, false, base.Networkcontroller.guid);
		}
		else if (!HasActionSwitchFlag(19))
		{
			OnGangnumEnabled(false);
		}
	}

	public void OnGangnumEnabled(bool isEnabled)
	{
		foreach (Attacker item in _currentWeapon)
		{
			item.DisableWeapon(isEnabled);
		}
		_gangnum.SetEnabled(isEnabled);
	}

	private IEnumerator STATE_RUN_SPECIAL()
	{
		_currentState = EW_STATE_LIST.STATE_RUN_SPECIAL;
		int rr = (int)_currentState;
		base.CurrentAniCodeIdx = _gangnum.NextAni;
		Vector3 angleDirection = EW2U4Xf.EulerAngles(CameraController.Inst().MainCamera.transform);
		base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
		SetActionSwitchFlag(16);
		_runSpeedScale = 0.3f;
		StartGangnum();
		SetActionSwitchFlag(0);
		_moveSpeed = Vector3.zero;
		_inState = true;
		float timeCount = base.AniViewer.GetCurrentAniLength() * (float)_gangnum._aniLoopCount;
		while (_inState)
		{
			angleDirection = EW2U4Xf.Forward(CameraController.Inst().MainCamera.transform);
			angleDirection.y = 0f;
			if (!angleDirection.Equals(Vector3.zero))
			{
				EW2U4Xf.SetForward(thisTransform, -angleDirection);
				if (!_moveSpeed.Equals(Vector3.zero))
				{
					float angleV = EW2U4Xf.Angle(_moveSpeed, EW2U4Xf.Forward(thisTransform));
					if (angleV > 45f && angleV < 135f)
					{
						Vector3 ms = EW2U4Xf.Normalized(_moveSpeed);
						float zz = ms.z * EW2U4Xf.Forward(thisTransform).x - ms.x * EW2U4Xf.Forward(thisTransform).z;
						if (zz > 0f)
						{
							EW2U4Xf.Rotate(thisTransform, Vector3.up, -20f);
						}
						else if (zz < 0f)
						{
							EW2U4Xf.Rotate(thisTransform, Vector3.up, 20f);
						}
					}
				}
			}
			if (timeCount > 0f)
			{
				timeCount -= Time.deltaTime;
			}
			else
			{
				base.CurrentAniCodeIdx = _gangnum.GetEndAni();
				if (base.CurrentAniCodeIdx < 0)
				{
					SetNextState(EW_STATE_LIST.STATE_IDLE);
				}
				else
				{
					base.AniViewer.OnChangeState(_stateCode[rr].code[base.CurrentAniCodeIdx], true, 1f);
					timeCount = base.AniViewer.GetCurrentAniLength();
					SetActionSwitchFlag(15);
				}
			}
			yield return null;
		}
		AddToThreat();
		_runSpeedScale = 1f;
		StopGangnum();
		ClearActionSwitchFlag(16);
		ClearActionSwitchFlag(15);
		ClearActionSwitchFlag(0);
		ChangeState(_nextState);
	}

	public void ForceToIdleSP()
	{
		if (base.IsAlive)
		{
			SetNextState(EW_STATE_LIST.STATE_IDLE_SPECIAL, true);
		}
	}

	public void ForceToFireParry(Vector3 tarPos)
	{
		if (base.IsAlive)
		{
			_defenseBase.ForceFireParry(tarPos);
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
		case EW_STATE_LIST.STATE_CHARGE:
			StartCoroutine(STATE_CHARGE());
			break;
		case EW_STATE_LIST.STATE_REVIVE:
			StartCoroutine(STATE_REVIVE());
			break;
		case EW_STATE_LIST.STATE_IDLE_SPECIAL:
			StartCoroutine(STATE_IDLE_SPECIAL());
			break;
		case EW_STATE_LIST.STATE_RUN_SPECIAL:
			StartCoroutine(STATE_RUN_SPECIAL());
			break;
		case EW_STATE_LIST.STATE_PVP_RESPAWN:
			StartCoroutine(STATE_PVP_RESPAWN());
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

	public new void SendRPC(string methodName, RPCMode mode, params object[] args)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			SendRPC(base.name, GetType().FullName, methodName, mode, args);
		}
		else
		{
			base.SendRPC(methodName, mode, args);
		}
	}

	public void OnRPCRebindEquip(string strEquipmentIds, string strHitParams, int weaponLv, float maxHp)
	{
		Logger.log(LOG_TYPE.Normal, "PlayerWarrior.OnRPCRebindEquip " + base.IsMine);
		if (!base.IsMine)
		{
			string[] equipmentIds = strEquipmentIds.Split(',');
			EquipAllIds(equipmentIds, weaponLv);
			string[] array = strHitParams.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				base.Hit_Params[i] = float.Parse(array[i]);
			}
			EquitWeaponAndArmorData();
			base.FullHpValue = maxHp;
			HitPoint = maxHp;
		}
	}

	private void OnRPCGetPlayerInfo(int NID, string nickName, int dashDamageLvl, int dashRageLvl, int dashSpecialLvl, int defenseDamageLvl, int defenseRageLvl, int defenseSpecialLvl, int chargeDamageLvl, int chargeRageLvl, int chargeSpecialLvl, int dragonPoint, bool canGetReward, int rankScore, int powerScore, int pvpWinningStreak, string gamecenterNickname)
	{
		Logger.log(LOG_TYPE.Normal, "PlayerWarrior.OnRPCGetPlayerInfo " + base.IsMine);
		if (base.IsMine)
		{
			return;
		}
		GameManager.Instance.OtherDragpnPoint = dragonPoint;
		CombatController.Instance._hud.ShowOtherTitle();
		_NID = NID;
		_NickName = obfuscateClientName(nickName);
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			thisObject.layer = EW_CONST.LAYER_PLAYER;
		}
		else
		{
			if (base.IsMine)
			{
				thisObject.layer = EW_CONST.LAYER_PLAYER;
			}
			else
			{
				thisObject.layer = EW_CONST.LAYER_PLAYER_2;
			}
			NetworkManager.Instance.MatchClientAlias = nickName;
		}
		GameManager.Instance.CanOtherGetArenaReward = canGetReward;
		CombatController.Instance.OnSetNickNameText(_NID, _NickName);
		CombatController.Instance.OnSetDetailInfo(_NID);
		StartCoroutine(BindPlayerIndicator(NID));
		base.CurrentAttackSkill.SetSkillData(dashDamageLvl, dashRageLvl, dashSpecialLvl);
		((WarriorDefense)base.CurrentDefenseSkill).SetSkillData(defenseDamageLvl, defenseRageLvl, defenseSpecialLvl);
		base.CurrentChargeSkill.SetSkillData(chargeDamageLvl, chargeRageLvl, chargeSpecialLvl);
		PvPManager.Instance.ResetOtherData();
		PvPManager.Instance.OtherRankScore = rankScore;
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			PvPManager.Instance.startBattle();
		}
		PvPManager.Instance.OtherPowerScore = powerScore;
		PvPManager.Instance.OtherNickname = nickName;
		PvPManager.Instance.OtherWinningStreak = pvpWinningStreak;
	}

	public void OnRPCRemoveFromThreat()
	{
		if (PGSNetworkManager.Instance.IsServer)
		{
			OnRemoveFromThreat();
		}
	}

	public void OnRPCAddToThreat()
	{
		if (PGSNetworkManager.Instance.IsServer)
		{
			OnAddToThreat();
		}
	}

	public void OnRPCAutoRevive()
	{
		Logger.log(LOG_TYPE.Normal, "PlayerWarrior.OnRPCAutoRevive " + base.IsMine);
		if (!base.IsMine)
		{
			OnHandleAutoRevive();
		}
	}

	public void OnRPCGangnumEnabled(bool isEnabled, string guid)
	{
		Logger.log(LOG_TYPE.Normal, "PlayerWarrior.OnRPCGangnumEnabled " + base.IsMine);
		if (!(guid != base.Networkcontroller.guid))
		{
			OnGangnumEnabled(isEnabled);
		}
	}

	public void OnRPCGetFinalScore(int totalScore, string rank)
	{
		if (ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole("OnRPCGetFinalScore " + totalScore, EW_OUTPUT_TYPE.NETWORK);
		}
		SetScoresAndRank(totalScore, rank);
	}

	public void OnRPCAddDot(int dotType, float p1, float p2)
	{
		Logger.log(LOG_TYPE.Normal, "PlayerWarrior.OnRPCAddDot " + base.IsMine);
		AddDot((EW_HIT_DOT_TYPE_SET)dotType, p1, p2);
	}

	private string obfuscateClientName(string inputName)
	{
		if (string.IsNullOrEmpty(inputName))
		{
			return "Guest";
		}
		if (inputName.Length < 2)
		{
			return inputName;
		}
		return inputName.Substring(0, 2) + ".." + inputName.Substring(inputName.Length - 2, 2);
	}

	public static string obfuscateName(string inputName)
	{
		if (string.IsNullOrEmpty(inputName))
		{
			return "Guest";
		}
		if (inputName.Length < 10)
		{
			return inputName;
		}
		return inputName.Substring(0, 4) + ".." + inputName.Substring(inputName.Length - 4, 4);
	}

	public void OnRPCRevive()
	{
		OnRevive();
	}

	[RPC]
	public void OnRPCPlayerDead()
	{
		if (!NetworkManager.Instance.IsPVPEnabled || !base.IsMine)
		{
			if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
			{
				CombatController.Instance.PlayerAcceptInput = false;
				CombatController.Instance.IsLevelStart = false;
				CameraController.Inst().SetCameraAnimationByName("pvpKillPlayer");
			}
			CombatController.Instance.PlayerDeadNotification(base.IsMine, false);
			base.Networkcontroller.SetSyncUpdateLerpEnabled(false);
		}
	}

	[RPC]
	public void OnRPCSetTimeScale(float timeScale)
	{
		Time.timeScale = timeScale;
	}

	[RPC]
	public void OnRPCSetLayer(int layer)
	{
		thisObject.layer = layer;
	}
}
