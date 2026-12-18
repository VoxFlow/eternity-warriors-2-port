using System.Collections;
using UnityEngine;

[AddComponentMenu("Network Sync/Sync UnReliable Component")]
public class NetworkSync_Reliable : NetworkSyncController
{
	protected struct SyncData_R
	{
		public float hitPoint;

		public float maxhitPoint;

		public int bulletRandSeed;

		public short currentAttackIdx;

		public int actionSwitchFlag;

		public short currentState;

		public short defenseStep;

		public int level;

		public short currentChargingLv;

		public short chargeStep;
	}

	public enum NetworkDataType
	{
		hitPoint = 0,
		maxhitPoint = 1,
		bulletRandSeed = 2,
		actionSwitchFlag = 3,
		currentState = 4,
		defenseStep = 5,
		level = 6,
		currentChargingLv = 7,
		chargeStep = 8,
		currentAttackIdx = 9
	}

	public Vector3 prevPos;

	public Vector3 curPosDiff;

	public Vector3 prevScale;

	public Vector3 curScale;

	public Quaternion prevRotation;

	public Quaternion currRotDiff;

	private Hashtable prevData = new Hashtable();

	private bool bIsDataSet;

	public static NetworkSync_Reliable Instance;

	public bool forceUpdate;

	protected SyncData_R _syncDataSend_R;

	protected SyncData_R _syncDataRecv_R;

	public override void Awake()
	{
		base.Awake();
		_syncDataSend_R = default(SyncData_R);
		_syncDataRecv_R = default(SyncData_R);
		Instance = this;
		if (PGSNetworkManager.UsingPGS && PGSNetworkManager.Instance.IsMultiplayerMode && (bool)base._controller)
		{
			prevPos.x = base._controller.thisTransform.position.x;
			prevPos.y = base._controller.thisTransform.position.y;
			prevPos.z = base._controller.thisTransform.position.z;
			prevScale.x = base._controller.thisTransform.localScale.x;
			prevScale.y = base._controller.thisTransform.localScale.y;
			prevScale.z = base._controller.thisTransform.localScale.z;
			prevRotation.x = EW2U4Xf.Rot(base._controller.thisTransform).x;
			prevRotation.y = EW2U4Xf.Rot(base._controller.thisTransform).y;
			prevRotation.z = EW2U4Xf.Rot(base._controller.thisTransform).z;
			prevRotation.w = EW2U4Xf.Rot(base._controller.thisTransform).w;
			SetNetworkData();
		}
	}

	private void SetNetworkData()
	{
		if ((bool)base._controller)
		{
			bIsDataSet = true;
			prevData[NetworkDataType.hitPoint] = base._controller.HitPoint;
			prevData[NetworkDataType.bulletRandSeed] = base._controller.BulletRandSeed;
			prevData[NetworkDataType.currentState] = base._controller.CurrentState;
			prevData[NetworkDataType.currentAttackIdx] = base._controller.CurrentAttackIdx;
			if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				PlayerWarrior playerWarrior = (PlayerWarrior)base._controller;
				prevData[NetworkDataType.maxhitPoint] = playerWarrior.FullHpValue;
				prevData[NetworkDataType.actionSwitchFlag] = base._controller.ActionSwitchFlag;
				prevData[NetworkDataType.defenseStep] = base._controller.DefenseStep;
				prevData[NetworkDataType.level] = playerWarrior.Level;
				prevData[NetworkDataType.currentChargingLv] = playerWarrior.CurrentChargeSkill.CurrentChargingLv;
				prevData[NetworkDataType.chargeStep] = (short)playerWarrior.CurrentChargeSkill.CurrentChargeStep;
			}
		}
	}

	public override void Start()
	{
		base.Start();
		_syncDataSend_R.hitPoint = 0f;
		_syncDataSend_R.maxhitPoint = 0f;
		_syncDataSend_R.bulletRandSeed = 0;
		_syncDataSend_R.actionSwitchFlag = 0;
		_syncDataSend_R.currentState = 0;
		_syncDataSend_R.defenseStep = 0;
		_syncDataSend_R.level = 0;
		_syncDataSend_R.currentChargingLv = 0;
		_syncDataSend_R.chargeStep = 0;
		_syncDataSend_R.currentAttackIdx = 0;
		_syncDataRecv_R.hitPoint = 0f;
		_syncDataRecv_R.maxhitPoint = 0f;
		_syncDataRecv_R.bulletRandSeed = 0;
		_syncDataRecv_R.actionSwitchFlag = 0;
		_syncDataRecv_R.currentState = 0;
		_syncDataRecv_R.defenseStep = 0;
		_syncDataRecv_R.level = 0;
		_syncDataRecv_R.currentChargingLv = 0;
		_syncDataRecv_R.chargeStep = 0;
		_syncDataRecv_R.currentAttackIdx = 0;
	}

	private void OnEnable()
	{
		base.enabled = true;
	}

	public override void Update()
	{
		if (!PGSNetworkManager.UsingPGS || !PGSNetworkManager.Instance.IsMultiplayerMode || !base._controller || !base._controller.IsMine)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		curPosDiff.x = prevPos.x - base._controller.thisTransform.position.x;
		curPosDiff.y = prevPos.y - base._controller.thisTransform.position.y;
		curPosDiff.z = prevPos.z - base._controller.thisTransform.position.z;
		curScale.x = prevScale.x - base._controller.thisTransform.localScale.x;
		curScale.y = prevScale.y - base._controller.thisTransform.localScale.y;
		curScale.z = prevScale.z - base._controller.thisTransform.localScale.z;
		currRotDiff.x = prevRotation.x - EW2U4Xf.Rot(base._controller.thisTransform).x;
		currRotDiff.y = prevRotation.y - EW2U4Xf.Rot(base._controller.thisTransform).y;
		currRotDiff.z = prevRotation.z - EW2U4Xf.Rot(base._controller.thisTransform).z;
		currRotDiff.w = prevRotation.w - EW2U4Xf.Rot(base._controller.thisTransform).w;
		if (Mathf.Abs(curPosDiff.x) > 0.001f || Mathf.Abs(curPosDiff.y) > 0.001f || Mathf.Abs(curPosDiff.z) > 0.001f)
		{
			flag = true;
		}
		if (curScale.x > 0f || curScale.y > 0f || curScale.z > 0f)
		{
			flag2 = true;
		}
		if (Mathf.Abs(currRotDiff.x) > 0.01f || Mathf.Abs(currRotDiff.y) > 0.01f || Mathf.Abs(currRotDiff.z) > 0.01f || Mathf.Abs(currRotDiff.w) > 0.01f)
		{
			flag3 = true;
		}
		if (flag || flag3 || flag2 || forceUpdate)
		{
			forceUpdate = false;
			base._controller.SendRPC(base._controller.thisObject.name, base._controller.GetComponent<ActionController>().GetType().FullName, PGSNetworkManager.NetworkSync_Methods[0], RPCMode.Others, base._controller.thisTransform.position, base._controller.thisTransform.localScale, EW2U4Xf.Rot(base._controller.thisTransform), base._controller.Networkcontroller.guid);
			prevPos.x = base._controller.thisTransform.position.x;
			prevPos.y = base._controller.thisTransform.position.y;
			prevPos.z = base._controller.thisTransform.position.z;
			prevScale.x = base._controller.thisTransform.localScale.x;
			prevScale.y = base._controller.thisTransform.localScale.y;
			prevScale.z = base._controller.thisTransform.localScale.z;
			prevRotation.x = EW2U4Xf.Rot(base._controller.thisTransform).x;
			prevRotation.y = EW2U4Xf.Rot(base._controller.thisTransform).y;
			prevRotation.z = EW2U4Xf.Rot(base._controller.thisTransform).z;
			prevRotation.w = EW2U4Xf.Rot(base._controller.thisTransform).w;
		}
		bool flag4 = false;
		if (!bIsDataSet)
		{
			flag4 = true;
			SetNetworkData();
		}
		if (prevData == null || prevData.Count <= 0)
		{
			return;
		}
		bool flag5 = false;
		if ((float)prevData[NetworkDataType.hitPoint] != base._controller.HitPoint || (int)prevData[NetworkDataType.bulletRandSeed] != base._controller.BulletRandSeed || (short)prevData[NetworkDataType.currentState] != base._controller.CurrentState || (int)prevData[NetworkDataType.currentAttackIdx] != base._controller.CurrentAttackIdx)
		{
			flag5 = true;
		}
		if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			PlayerWarrior playerWarrior = (PlayerWarrior)base._controller;
			if ((float)prevData[NetworkDataType.maxhitPoint] != playerWarrior.FullHpValue || (int)prevData[NetworkDataType.actionSwitchFlag] != base._controller.ActionSwitchFlag || (short)prevData[NetworkDataType.defenseStep] != base._controller.DefenseStep || (int)prevData[NetworkDataType.level] != playerWarrior.Level || (short)prevData[NetworkDataType.currentChargingLv] != playerWarrior.CurrentChargeSkill.CurrentChargingLv || (short)prevData[NetworkDataType.chargeStep] != (short)playerWarrior.CurrentChargeSkill.CurrentChargeStep)
			{
				flag5 = true;
			}
		}
		if (flag5 || flag4)
		{
			SetNetworkData();
			base._controller.SendRPC(base._controller.thisObject.name, base._controller.GetComponent<ActionController>().GetType().FullName, PGSNetworkManager.NetworkSync_Methods[2], RPCMode.Others, prevData, base._controller.Networkcontroller.guid);
		}
	}

	protected override void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			if ((bool)base._controller)
			{
				_syncDataSend_R.hitPoint = base._controller.HitPoint;
				_syncDataSend_R.bulletRandSeed = base._controller.BulletRandSeed;
				_syncDataSend_R.currentState = base._controller.CurrentState;
				_syncDataSend_R.currentAttackIdx = (short)base._controller.CurrentAttackIdx;
				if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
				{
					PlayerWarrior playerWarrior = (PlayerWarrior)base._controller;
					_syncDataSend_R.maxhitPoint = playerWarrior.FullHpValue;
					_syncDataSend_R.actionSwitchFlag = base._controller.ActionSwitchFlag;
					_syncDataSend_R.defenseStep = base._controller.DefenseStep;
					_syncDataSend_R.level = playerWarrior.Level;
					_syncDataSend_R.currentChargingLv = playerWarrior.CurrentChargeSkill.CurrentChargingLv;
					_syncDataSend_R.chargeStep = (short)playerWarrior.CurrentChargeSkill.CurrentChargeStep;
				}
			}
			stream.Serialize(ref _syncDataSend_R.hitPoint);
			stream.Serialize(ref _syncDataSend_R.bulletRandSeed);
			stream.Serialize(ref _syncDataSend_R.currentState);
			stream.Serialize(ref _syncDataSend_R.currentAttackIdx);
			if ((bool)base._controller && base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				stream.Serialize(ref _syncDataSend_R.maxhitPoint);
				stream.Serialize(ref _syncDataSend_R.actionSwitchFlag);
				stream.Serialize(ref _syncDataSend_R.defenseStep);
				stream.Serialize(ref _syncDataSend_R.level);
				stream.Serialize(ref _syncDataSend_R.currentChargingLv);
				stream.Serialize(ref _syncDataSend_R.chargeStep);
			}
			return;
		}
		stream.Serialize(ref _syncDataRecv_R.hitPoint);
		stream.Serialize(ref _syncDataRecv_R.bulletRandSeed);
		stream.Serialize(ref _syncDataRecv_R.currentState);
		stream.Serialize(ref _syncDataRecv_R.currentAttackIdx);
		if (!base._controller)
		{
			return;
		}
		if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			stream.Serialize(ref _syncDataRecv_R.maxhitPoint);
			stream.Serialize(ref _syncDataRecv_R.actionSwitchFlag);
			stream.Serialize(ref _syncDataRecv_R.defenseStep);
			stream.Serialize(ref _syncDataRecv_R.level);
			stream.Serialize(ref _syncDataRecv_R.currentChargingLv);
			stream.Serialize(ref _syncDataRecv_R.chargeStep);
		}
		else if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY && !base._controller.IsBornOver)
		{
			return;
		}
		base._controller.BulletRandSeed = _syncDataRecv_R.bulletRandSeed;
		base._controller.CurrentState = _syncDataRecv_R.currentState;
		base._controller.CurrentAttackIdx = _syncDataRecv_R.currentAttackIdx;
		if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			PlayerWarrior playerWarrior2 = (PlayerWarrior)base._controller;
			playerWarrior2.FullHpValue = _syncDataRecv_R.maxhitPoint;
			playerWarrior2.HitPoint = _syncDataRecv_R.hitPoint;
			base._controller.ActionSwitchFlag = _syncDataRecv_R.actionSwitchFlag;
			if (playerWarrior2.HasActionSwitchFlag(28) && playerWarrior2.HasActionSwitchFlag(25) && !playerWarrior2.IsDedendBuffActive)
			{
				playerWarrior2.AddPotionDefBuff();
			}
			if (playerWarrior2.HasActionSwitchFlag(28) && playerWarrior2.HasActionSwitchFlag(24) && !playerWarrior2.IsAttackGBuffActive)
			{
				playerWarrior2.AddPotionAttBuff();
			}
			base._controller.DefenseStep = _syncDataRecv_R.defenseStep;
			playerWarrior2.Level = _syncDataRecv_R.level;
			CombatController.Instance._hud.SetLevelText(playerWarrior2._NID, playerWarrior2.Level);
			playerWarrior2.CurrentChargeSkill.CurrentChargingLv = _syncDataRecv_R.currentChargingLv;
			if (_syncDataRecv_R.chargeStep == 2 || !base._controller.HasActionSwitchFlag(12))
			{
				playerWarrior2.CurrentChargeSkill.StopAllChargingParticleEffect();
				SoundManager.Instance.StopSoundEffect("charging_loop");
			}
		}
		else
		{
			if (base._controller.HitPoint > 0f)
			{
				base._controller.HitPoint = _syncDataRecv_R.hitPoint;
			}
			if (base._controller.CurrentState == 8)
			{
				base._controller.SetNextState(EW_STATE_LIST.STATE_DESTORY, true);
			}
			else if (base._controller.CurrentState == 3 || base._controller.CurrentState == 7)
			{
				base._controller.ClearActionSwitchFlag(0);
			}
		}
	}

	protected override void OnSerializeNetworkView(BitStream stream, NetworkMessageInfo info)
	{
		if (stream.isWriting)
		{
			if ((bool)base._controller)
			{
				_syncDataSend_R.hitPoint = base._controller.HitPoint;
				_syncDataSend_R.bulletRandSeed = base._controller.BulletRandSeed;
				if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
				{
					PlayerWarrior playerWarrior = (PlayerWarrior)base._controller;
					_syncDataSend_R.maxhitPoint = playerWarrior.FullHpValue;
					_syncDataSend_R.actionSwitchFlag = base._controller.ActionSwitchFlag;
					_syncDataSend_R.currentState = base._controller.CurrentState;
					_syncDataSend_R.defenseStep = base._controller.DefenseStep;
					_syncDataSend_R.level = playerWarrior.Level;
					_syncDataSend_R.currentChargingLv = playerWarrior.CurrentChargeSkill.CurrentChargingLv;
					_syncDataSend_R.chargeStep = (short)playerWarrior.CurrentChargeSkill.CurrentChargeStep;
				}
			}
			stream.Serialize(ref _syncDataSend_R.hitPoint);
			stream.Serialize(ref _syncDataSend_R.bulletRandSeed);
			if ((bool)base._controller && base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
			{
				stream.Serialize(ref _syncDataSend_R.actionSwitchFlag);
				stream.Serialize(ref _syncDataSend_R.currentState);
				stream.Serialize(ref _syncDataSend_R.defenseStep);
				stream.Serialize(ref _syncDataSend_R.level);
				stream.Serialize(ref _syncDataSend_R.currentChargingLv);
				stream.Serialize(ref _syncDataSend_R.chargeStep);
			}
			return;
		}
		stream.Serialize(ref _syncDataRecv_R.hitPoint);
		stream.Serialize(ref _syncDataRecv_R.bulletRandSeed);
		if (!base._controller)
		{
			return;
		}
		if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			stream.Serialize(ref _syncDataRecv_R.maxhitPoint);
			stream.Serialize(ref _syncDataRecv_R.actionSwitchFlag);
			stream.Serialize(ref _syncDataRecv_R.currentState);
			stream.Serialize(ref _syncDataRecv_R.defenseStep);
			stream.Serialize(ref _syncDataRecv_R.level);
			stream.Serialize(ref _syncDataRecv_R.currentChargingLv);
			stream.Serialize(ref _syncDataRecv_R.chargeStep);
		}
		base._controller.BulletRandSeed = _syncDataRecv_R.bulletRandSeed;
		if (base._controller.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER)
		{
			PlayerWarrior playerWarrior2 = (PlayerWarrior)base._controller;
			playerWarrior2.HitPoint = _syncDataRecv_R.hitPoint;
			playerWarrior2.FullHpValue = _syncDataRecv_R.maxhitPoint;
			base._controller.ActionSwitchFlag = _syncDataRecv_R.actionSwitchFlag;
			base._controller.CurrentState = _syncDataRecv_R.currentState;
			base._controller.DefenseStep = _syncDataRecv_R.defenseStep;
			playerWarrior2.Level = _syncDataRecv_R.level;
			CombatController.Instance._hud.SetLevelText(playerWarrior2._NID, playerWarrior2.Level);
			playerWarrior2.CurrentChargeSkill.CurrentChargingLv = _syncDataRecv_R.currentChargingLv;
			if (_syncDataRecv_R.chargeStep == 2 || !base._controller.HasActionSwitchFlag(12))
			{
				playerWarrior2.CurrentChargeSkill.StopAllChargingParticleEffect();
			}
		}
		else if (base._controller.HitPoint > 0f)
		{
			base._controller.HitPoint = _syncDataRecv_R.hitPoint;
		}
	}
}
