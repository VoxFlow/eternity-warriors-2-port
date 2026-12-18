using UnityEngine;

[AddComponentMenu("Network Sync/RPC Controller  Component")]
public class NetworkRPCController : MonoBehaviour
{
	protected Transform _transform;

	public NetworkComponentController networkController;

	protected IObjectEW _obj
	{
		get
		{
			return networkController.Observer;
		}
	}

	protected ActionController _controller
	{
		get
		{
			return (ActionController)networkController.Observer;
		}
	}

	protected PlayerWarrior _player
	{
		get
		{
			if (_obj.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				return (PlayerWarrior)networkController.Observer;
			}
			return null;
		}
	}

	private void Awake()
	{
		_transform = base.transform;
	}

	private void Start()
	{
	}

	[RPC]
	public void OnRPCChangeState(int stateCode, bool force, int eventType, int eventParam)
	{
		if (_controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			Logger.log(LOG_TYPE.NetworkDebug, "OnRPCChangeState + viewID = " + _controller.Networkcontroller.strViewID + ", isMine = " + _controller.IsMine);
		}
		else if (_controller.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && !_controller.IsBornOver)
		{
			return;
		}
		_controller.AniViewer._currentEventType = (EW_ANI_EVENT_TYPE)eventType;
		_controller.AniViewer._currentEventParam = eventParam;
		_controller.ClearHitBackList();
		_controller.AniViewer.OnChangeStateInteral(stateCode, force, 1f);
	}

	[RPC]
	public void OnRPCBind(string _id)
	{
		if (_controller.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY)
		{
			StartCoroutine(GameManager.Instance.OnBind(_controller.Networkcontroller.Observer.gameObject, _id));
			Logger.log(LOG_TYPE.NetworkDebug, "OnRPCBind + viewID = " + _controller.Networkcontroller.strViewID + ",objtype =" + _controller.ObjectType);
		}
	}

	[RPC]
	public void OnRPCHurtPhoton(int attackerPlayerViewID, Vector3 pos, float damage, int eht, int currWeaponIdx, bool isCriticalHit, int damageType)
	{
		PhotonView photonView = PhotonView.Find(attackerPlayerViewID);
		GameObject attackerPlayer = photonView.transform.root.gameObject;
		HandleRPCHurt(attackerPlayer, pos, damage, eht, currWeaponIdx, isCriticalHit, damageType);
	}

	[RPC]
	public void OnRPCHurtUnity(NetworkViewID attackerPlayerViewID, Vector3 pos, float damage, int eht, int currWeaponIdx, bool isCriticalHit, int damageType)
	{
		NetworkView networkView = NetworkView.Find(attackerPlayerViewID);
		GameObject attackerPlayer = networkView.transform.root.gameObject;
		HandleRPCHurt(attackerPlayer, pos, damage, eht, currWeaponIdx, isCriticalHit, damageType);
	}

	public void HandleRPCHurt(GameObject attackerPlayer, Vector3 pos, float damage, int eht, int currWeaponIdx, bool isCriticalHit, int damageType)
	{
		if (attackerPlayer == null)
		{
			Logger.logError(LOG_TYPE.NetworkDebug, "Don't find attacker player");
			return;
		}
		IObjectEW component = attackerPlayer.GetComponent<IObjectEW>();
		if (component.ObjectType != EW_OBJECT_TYPE.OBJ_PLAYER && component.ObjectType == _controller.ObjectType)
		{
			return;
		}
		ActionController actionController = (ActionController)component;
		Attacker attacker = actionController._currentWeapon[currWeaponIdx] as Attacker;
		attacker._attackID = ++attacker.Owner.AttackID;
		attacker.HitType = (EW_HIT_TYPE)eht;
		if (!_controller.HasActionSwitchFlag(0) && !_controller.HasActionSwitchFlag(1))
		{
			_controller.OnHurt(attacker, pos, attacker.HitType, false, false, isCriticalHit, damage, (EW_HIT_DAMAGE_TYPE)damageType);
			if (NetworkManager.Instance.IsPVPEnabled && _controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER && !_controller.IsMine && _controller.BeHitType != EW_HIT_TYPE.FORCE_DIZZY)
			{
				_controller.BeHitType = EW_HIT_TYPE.NORMAL;
			}
		}
	}

	[RPC]
	protected void OnRPCDestroyObject()
	{
		_controller.OnDestroyObject();
	}

	[RPC]
	private void OnRPCRemoveFromThreat()
	{
		if (NetworkManager.Instance._isServer)
		{
			_player.OnRemoveFromThreat();
		}
	}

	[RPC]
	private void OnRPCAddToThreat()
	{
		if (NetworkManager.Instance._isServer)
		{
			_player.OnAddToThreat();
		}
	}

	[RPC]
	private void OnRPCGetPlayerInfo(int NID, string nickName, int dashDamageLvl, int dashRageLvl, int dashSpecialLvl, int defenseDamageLvl, int defenseRageLvl, int defenseSpecialLvl, int chargeDamageLvl, int chargeRageLvl, int chargeSpecialLvl, int dragonPoint, bool canGetReward, int rankScore, int powerScore, int pvpWinningStreak, string gamecenterNickname)
	{
		GameManager.Instance.OtherDragpnPoint = dragonPoint;
		CombatController.Instance._hud.ShowOtherTitle();
		_player._NID = NID;
		_player._NickName = nickName;
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			_player.thisObject.layer = EW_CONST.LAYER_PLAYER;
		}
		else
		{
			if (_player.IsMine)
			{
				_player.thisObject.layer = EW_CONST.LAYER_PLAYER;
			}
			else
			{
				_player.thisObject.layer = EW_CONST.LAYER_PLAYER_2;
			}
			NetworkManager.Instance.MatchClientAlias = gamecenterNickname;
		}
		GameManager.Instance.CanOtherGetArenaReward = canGetReward;
		CombatController.Instance.OnSetNickNameText(_player._NID, _player._NickName);
		CombatController.Instance.OnSetDetailInfo(_player._NID);
		_player.StartCoroutine(_player.BindPlayerIndicator(NID));
		ConsoleManager.Instance.OutputToConsole("player nid = " + _player._NID + " , chargeDamageLvl = " + chargeDamageLvl + ", chargeRageLvl = " + chargeRageLvl + ",chargeSpecialLvl =  " + chargeSpecialLvl, EW_OUTPUT_TYPE.DAMAGE);
		_player.CurrentAttackSkill.SetSkillData(dashDamageLvl, dashRageLvl, dashSpecialLvl);
		((WarriorDefense)_player.CurrentDefenseSkill).SetSkillData(defenseDamageLvl, defenseRageLvl, defenseSpecialLvl);
		_player.CurrentChargeSkill.SetSkillData(chargeDamageLvl, chargeRageLvl, chargeSpecialLvl);
		PvPManager.Instance.ResetOtherData();
		PvPManager.Instance.OtherRankScore = rankScore;
		PvPManager.Instance.OtherPowerScore = powerScore;
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			PvPManager.Instance.startBattle();
		}
		PvPManager.Instance.OtherNickname = nickName;
		PvPManager.Instance.OtherWinningStreak = pvpWinningStreak;
	}

	[RPC]
	private void OnRPCRebindEquip(string strEquipmentIds, string strHitParams, int weaponLv, float maxHp)
	{
		string[] array = strEquipmentIds.Split(',');
		_player.EquipAllIds(array, weaponLv);
		string[] array2 = strHitParams.Split(',');
		for (int i = 0; i < array2.Length; i++)
		{
			_player.Hit_Params[i] = float.Parse(array2[i]);
			ConsoleManager.Instance.OutputToConsole("OnRPCRebindEquip Hit_Params[" + i + "] = " + _player.Hit_Params[i], EW_OUTPUT_TYPE.NETWORK);
		}
		_player.EquitWeaponAndArmorData();
		_player.ActiveEquipmentSkill(array);
		_player.FullHpValue = maxHp;
		_player.HitPoint = maxHp;
	}

	[RPC]
	protected void OnRPCPlayEffect(string effectName)
	{
		_player.AniViewer._particleListArray.PlayParticle(effectName);
	}

	[RPC]
	protected void OnRPCRevive()
	{
		_player.OnRevive();
	}

	[RPC]
	protected void OnRPCPlayerDead()
	{
		Logger.log(LOG_TYPE.PvPBattle, "OnRPCPlayerDead");
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
		{
			CombatController.Instance.PlayerAcceptInput = false;
			CombatController.Instance.IsLevelStart = false;
			CameraController.Inst().SetCameraAnimationByName("pvpKillPlayer");
		}
		CombatController.Instance.PlayerDeadNotification(_player.IsMine, false);
		_controller.Networkcontroller.SetSyncUpdateLerpEnabled(false);
	}

	[RPC]
	protected void OnRPCSetTimeScale(float timeScale)
	{
		Time.timeScale = timeScale;
	}

	[RPC]
	protected void OnRPCSetLayer(int layer)
	{
		Logger.log(LOG_TYPE.PvPBattle, "receive setlayer: " + LayerMask.LayerToName(layer));
		_obj.thisObject.layer = layer;
	}

	[RPC]
	protected void OnRPCGetFinalScore(int totalScore, string rank)
	{
		if (ConsoleManager.Instance.IsActive)
		{
			ConsoleManager.Instance.OutputToConsole("OnRPCGetFinalScore " + totalScore, EW_OUTPUT_TYPE.NETWORK);
		}
		_player.SetScoresAndRank(totalScore, rank);
	}

	[RPC]
	private void OnRPCGangnumEnabled(bool isEnabled)
	{
		_player.OnGangnumEnabled(isEnabled);
	}

	[RPC]
	private void OnRPCAddDot(int dotType, float p1, float p2)
	{
		if ((bool)_player)
		{
			_player.AddDot((EW_HIT_DOT_TYPE_SET)dotType, p1, p2);
		}
	}

	[RPC]
	private void OnRPCAutoRevive()
	{
		_player.OnHandleAutoRevive();
	}

	[RPC]
	private void OnRPCShowShield(bool isShow)
	{
		if (isShow)
		{
			CameraController.Inst().Is3rdRoleCameraEnabled = false;
		}
		((EnemyBossDragon)_controller).OnShowShield(isShow);
	}

	[RPC]
	private void OnRPCSetNextBossState(int state)
	{
		EnemyBossDragon enemyBossDragon = (EnemyBossDragon)_controller;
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

	[RPC]
	private void OnRPCSetBossIsGod(bool isGod)
	{
		if (isGod)
		{
			_controller.SetActionSwitchFlag(1);
		}
		else
		{
			_controller.ClearActionSwitchFlag(1);
		}
	}

	[RPC]
	public void OnRPCTestDelay(PhotonMessageInfo info)
	{
		NetworkManager.Instance.DelayTimeRPC = PhotonNetwork.time - info.timestamp;
	}

	[RPC]
	public void OnRPCTestDelayUnity(NetworkMessageInfo info)
	{
		NetworkManager.Instance.DelayTimeRPC = Network.time - info.timestamp;
	}
}
