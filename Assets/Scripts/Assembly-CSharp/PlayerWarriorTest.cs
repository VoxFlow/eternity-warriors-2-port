public class PlayerWarriorTest : ActionController
{
	protected override void Awake()
	{
		base.Awake();
		_nextState = EW_STATE_LIST.STATE_IDLE;
		_currentWeaponSet = 0;
		_charController = GetComponent<CharController>();
		base.ObjectType = EW_OBJECT_TYPE.OBJ_PLAYER;
	}
}
