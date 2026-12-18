using System.Collections;

public class EnemySkeleton : ActionController
{
	protected override void Awake()
	{
		base.Awake();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_ENEMY;
		_canAccetInput = false;
		_nextState = EW_STATE_LIST.STATE_THREADHOLD;
		_currentWeaponSet = 0;
		_attackNodeTransform = Utils.GetNode("attack_offset", thisObject).transform;
		_attackColliLayer = EW_CONST.LAYER_ENEMY_WEAPON;
		_attackNoneLayer = EW_CONST.LAYER_NONE;
		_currentWeapon = new ArrayList();
		if (PGSNetworkManager.UsingPGS && base.gameObject.tag == "Untagged")
		{
			base.gameObject.tag = "enemy";
		}
	}

	public override void OnNetworkInstance()
	{
		base.OnNetworkInstance();
	}
}
