public class EnemyStakes : ActionController
{
	protected override void Awake()
	{
		base.Awake();
		SetActionSwitchFlag(8);
		_dotTransform = thisTransform;
		SetActionSwitchFlag(23);
	}
}
