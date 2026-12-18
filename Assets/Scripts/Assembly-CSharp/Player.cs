public class Player : ActionController
{
	protected override void Awake()
	{
		base.ObjectType = EW_OBJECT_TYPE.OBJ_PLAYER;
		base.Awake();
	}
}
