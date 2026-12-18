using System;
using UnityEngine;

[AddComponentMenu("Trigger/Trigger")]
public class Trigger : MonoBehaviour
{
	public enum TYPE
	{
		ENEMY_SPAWN = 0,
		CLOSE_DOOR = 1,
		MECHANISM_ONCE = 2,
		MECHANISM_ONCE_AUTOLOOP = 3,
		MECHANISM_LOOP = 4,
		MECHANISM_AUTO_ACTIVE = 5,
		MECHANISM_DESTROYABLE = 6,
		BRANCH_ENEMY_SPAWN = 7,
		TUTORIAL = 8,
		TUTORIAL_BLOCK = 9,
		CAMERA_NORMAL = 10,
		CAMERA_FOCUS = 11,
		MECHANISM_BUFF = 12,
		CAMERA_PVP_ARENA = 13,
		CAMERA_PVP_NORMAL = 14
	}

	public TYPE Type;

	public int _triggerId;

	private BoxCollider _bc;

	public EquipAttList AttributeListOverride;

	public Action<Collider, Collider, int, TRIGGER_STATE> HandleTrigger;

	public int TriggerId
	{
		get
		{
			if ((Type == TYPE.ENEMY_SPAWN || Type == TYPE.BRANCH_ENEMY_SPAWN) && (_triggerId < 0 || _triggerId > 29))
			{
				Logger.logError(LOG_TYPE.Normal, "TriggerID is wrong: " + _triggerId);
				return 0;
			}
			return _triggerId;
		}
	}

	public bool IsTriggerEnabled
	{
		set
		{
			_bc.enabled = value;
		}
	}

	private void Awake()
	{
		if (Type != TYPE.MECHANISM_AUTO_ACTIVE && Type != TYPE.MECHANISM_DESTROYABLE)
		{
			_bc = GetComponent<BoxCollider>();
			_bc.isTrigger = true;
		}
	}

	private void Start()
	{
		switch (Type)
		{
		case TYPE.ENEMY_SPAWN:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.EnemySpawnTrigger));
			break;
		case TYPE.CLOSE_DOOR:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.CloseDoorTrigger));
			break;
		case TYPE.MECHANISM_ONCE:
		case TYPE.MECHANISM_ONCE_AUTOLOOP:
		case TYPE.MECHANISM_LOOP:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.ActiveMechanismTrigger));
			break;
		case TYPE.BRANCH_ENEMY_SPAWN:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.BranchEnemySpawnTrigger));
			break;
		case TYPE.TUTORIAL:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(TutorialManager.HandleTrigger));
			break;
		case TYPE.TUTORIAL_BLOCK:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.OnTutorialBlock));
			break;
		case TYPE.MECHANISM_BUFF:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Combine(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.HandleMechanismBuffTrigger));
			break;
		case TYPE.MECHANISM_AUTO_ACTIVE:
		case TYPE.MECHANISM_DESTROYABLE:
		case TYPE.CAMERA_NORMAL:
		case TYPE.CAMERA_FOCUS:
			break;
		}
	}

	public void OnDestroy()
	{
		switch (Type)
		{
		case TYPE.ENEMY_SPAWN:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.EnemySpawnTrigger));
			break;
		case TYPE.CLOSE_DOOR:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.CloseDoorTrigger));
			break;
		case TYPE.MECHANISM_ONCE:
		case TYPE.MECHANISM_ONCE_AUTOLOOP:
		case TYPE.MECHANISM_LOOP:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.ActiveMechanismTrigger));
			break;
		case TYPE.BRANCH_ENEMY_SPAWN:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.BranchEnemySpawnTrigger));
			break;
		case TYPE.TUTORIAL:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(TutorialManager.HandleTrigger));
			break;
		case TYPE.TUTORIAL_BLOCK:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.OnTutorialBlock));
			break;
		case TYPE.MECHANISM_BUFF:
			HandleTrigger = (Action<Collider, Collider, int, TRIGGER_STATE>)Delegate.Remove(HandleTrigger, new Action<Collider, Collider, int, TRIGGER_STATE>(CombatController.HandleMechanismBuffTrigger));
			break;
		}
		HandleTrigger = null;
	}

	public void OnTriggerEnter(Collider other)
	{
		if (!other.gameObject.tag.Equals("Player"))
		{
			return;
		}
		if (HandleTrigger != null)
		{
			if (Type != TYPE.MECHANISM_LOOP && Type != TYPE.MECHANISM_BUFF)
			{
				IsTriggerEnabled = false;
			}
			HandleTrigger(_bc, other, TriggerId, TRIGGER_STATE.ENTER);
		}
		else if (Type == TYPE.CAMERA_NORMAL)
		{
			ActionController component = other.gameObject.GetComponent<ActionController>();
			if (component.IsMine)
			{
				CombatController.Instance.OnRPCChangeCameraState(3, 2, null);
			}
		}
		else if (Type == TYPE.CAMERA_FOCUS)
		{
			ActionController component2 = other.gameObject.GetComponent<ActionController>();
			if (component2.IsMine)
			{
				CombatController.Instance.OnRPCChangeCameraState(4, 1, "cameraTrigger_Focus_" + _triggerId);
			}
		}
		else if (Type == TYPE.CAMERA_PVP_NORMAL)
		{
			ActionController component3 = other.gameObject.GetComponent<ActionController>();
			if (component3.IsMine)
			{
				CombatController.Instance.OnRPCChangeCameraState(3, 1, null);
			}
		}
		else if (Type == TYPE.CAMERA_PVP_ARENA)
		{
			ActionController component4 = other.gameObject.GetComponent<ActionController>();
			if (component4.IsMine)
			{
				CombatController.Instance.OnRPCChangeCameraState(2, 1, null);
			}
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag.Equals("Player") && HandleTrigger != null && Type == TYPE.MECHANISM_LOOP)
		{
			HandleTrigger(_bc, other, TriggerId, TRIGGER_STATE.EXIT);
		}
	}
}
