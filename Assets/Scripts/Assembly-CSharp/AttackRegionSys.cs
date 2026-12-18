using System.Collections.Generic;
using UnityEngine;

public class AttackRegionSys : MonoBehaviour
{
	private static RangeEffect[] _rangeEffectArray;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static void FireRangeEffectLast()
	{
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, Attacker attacker, List<ActionController> targetPool, EW_OBJECT_TYPE objType, EW_OBJECT_TYPE objType1, float angle, EW_HIT_TYPE eht)
	{
		foreach (ActionController item in targetPool)
		{
			Vector3 vector = item.thisTransform.position - target;
			vector.y = 0f;
			float sqrMagnitude = vector.sqrMagnitude;
			float num = (radius + item._charController.Raduis) * (radius + item._charController.Raduis);
			if ((item.ObjectType != objType && item.ObjectType != objType1) || !(num > sqrMagnitude))
			{
				continue;
			}
			bool flag = true;
			if (angle < 360f)
			{
				Vector3 vector2 = item.thisTransform.position - attacker.Owner.thisTransform.position;
				Vector3 forward = EW2U4Xf.Forward(attacker.Owner.thisTransform);
				float num2 = EW2U4Xf.Angle(vector2, forward);
				if (num2 > angle)
				{
					flag = false;
				}
			}
			if (flag)
			{
				ActionController actionController = item;
				actionController.OnHurtRegion(attacker, eht);
			}
		}
	}

	public static void FireCapsuleDot(float radius, Vector3 target, List<ActionController> targetPool, EW_OBJECT_TYPE objType, float angle, EW_HIT_DOT_TYPE_SET ehdt, float dotTime, float dotValue, ActionController ac)
	{
		if (dotTime.Equals(0f) || dotValue.Equals(0f))
		{
			return;
		}
		float num = radius * radius;
		foreach (ActionController item in targetPool)
		{
			if (item == ac)
			{
				continue;
			}
			Vector3 vector = item.thisTransform.position - target;
			vector.y = 0f;
			float sqrMagnitude = vector.sqrMagnitude;
			if (item.ObjectType != objType || !(num > sqrMagnitude))
			{
				continue;
			}
			bool flag = true;
			if (angle < 360f)
			{
				Vector3 vector2 = item.thisTransform.position - ac.thisTransform.position;
				Vector3 forward = EW2U4Xf.Forward(ac.thisTransform);
				float num2 = EW2U4Xf.Angle(vector2, forward);
				if (num2 > angle)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				continue;
			}
			ActionController actionController = item as ActionController;
			if (actionController.HasActionSwitchFlag(0) || actionController.HasActionSwitchFlag(1))
			{
				continue;
			}
			actionController.AddDot(ehdt, dotTime, dotValue);
			actionController.DamageFromWho(dotValue, ac);
			if (actionController.HasActionSwitchFlag(20) && actionController.IsNetworkSyncEnabled)
			{
				if (PGSNetworkManager.UsingPGS)
				{
					actionController.SendRPC(actionController.name, actionController.GetType().FullName, "OnRPCAddDot", RPCMode.Others, (int)ehdt, dotTime, dotValue);
					break;
				}
				actionController.SendRPC("OnRPCAddDot", RPCMode.Others, (int)ehdt, dotTime, dotValue);
			}
		}
	}

	public static void SDFireCapsuleDamage(float radius, Vector3 target, Attacker attacker, List<ActionController> targetPool, EW_OBJECT_TYPE objType, EW_OBJECT_TYPE objType1)
	{
		FireCapsuleDamage(radius, target, attacker, targetPool, objType, objType1, 360f, EW_HIT_TYPE.NORMAL);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, Attacker attacker, List<ActionController> targetPool, EW_OBJECT_TYPE objType)
	{
		FireCapsuleDamage(radius, target, attacker, targetPool, objType, objType, 360f, EW_HIT_TYPE.NORMAL);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, Attacker attacker, List<ActionController> targetPool, EW_OBJECT_TYPE objType, float angle, EW_HIT_TYPE eht)
	{
		FireCapsuleDamage(radius, target, attacker, targetPool, objType, objType, angle, eht);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, Attacker attacker, List<ActionController> targetPool, EW_OBJECT_TYPE objType, float angle)
	{
		FireCapsuleDamage(radius, target, attacker, targetPool, objType, objType, angle, EW_HIT_TYPE.NORMAL);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, BulletBase bullet, List<ActionController> targetPool, EW_OBJECT_TYPE objType, EW_OBJECT_TYPE objType1, float angle, EW_HIT_TYPE eht)
	{
		float num = radius * radius;
		foreach (ActionController item in targetPool)
		{
			Vector3 vector = item.thisTransform.position - target;
			vector.y = 0f;
			float sqrMagnitude = vector.sqrMagnitude;
			if ((item.ObjectType != objType && item.ObjectType != objType1) || !(num > sqrMagnitude))
			{
				continue;
			}
			bool flag = true;
			if (angle < 360f)
			{
				Vector3 vector2 = item.thisTransform.position - bullet.thisTransform.position;
				vector2.y = 0f;
				Vector3 forward = EW2U4Xf.Forward(bullet.thisTransform);
				forward.y = 0f;
				float num2 = EW2U4Xf.Angle(vector2, forward);
				if (num2 > angle)
				{
					flag = false;
				}
			}
			if (flag)
			{
				ActionController actionController = item as ActionController;
				actionController.OnHurtRegion(bullet, eht);
			}
		}
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, BulletBase bullet, List<ActionController> targetPool, EW_OBJECT_TYPE objType, EW_OBJECT_TYPE objType1)
	{
		FireCapsuleDamage(radius, target, bullet, targetPool, objType, objType1, 360f, EW_HIT_TYPE.NORMAL);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, BulletBase bullet, List<ActionController> targetPool, EW_OBJECT_TYPE objType)
	{
		FireCapsuleDamage(radius, target, bullet, targetPool, objType, objType, 360f, EW_HIT_TYPE.NORMAL);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, BulletBase bullet, List<ActionController> targetPool, EW_OBJECT_TYPE objType, float angle, EW_HIT_TYPE eht)
	{
		FireCapsuleDamage(radius, target, bullet, targetPool, objType, objType, angle, eht);
	}

	public static void FireCapsuleDamage(float radius, Vector3 target, BulletBase bullet, List<ActionController> targetPool, EW_OBJECT_TYPE objType, float angle)
	{
		FireCapsuleDamage(radius, target, bullet, targetPool, objType, objType, angle, EW_HIT_TYPE.NORMAL);
	}
}
