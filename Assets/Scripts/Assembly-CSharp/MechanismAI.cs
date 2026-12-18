public class MechanismAI : AI
{
	public bool _isAttackAutoLoop;

	public float _holdTimeInAttack = 3f;

	public override void EnterIdle(ref float timeCount)
	{
	}

	public override void UpdateIdle(ref float timeCount)
	{
		if (timeCount > _holdTimeInIdle)
		{
			timeCount = 0f;
			if (_isAttackAutoLoop)
			{
				CommandEvent(COMMAND_TYPE.KEY_PRESS, ButtonInput.BUTTONID.ATTACK);
			}
		}
	}

	public override void UpdateAttack(ref float timeCount, float deltaTime)
	{
		if (timeCount > _holdTimeInAttack)
		{
			timeCount = 0f;
			CommandEvent(COMMAND_TYPE.KEY_RELEASE, ButtonInput.BUTTONID.ATTACK);
		}
	}
}
