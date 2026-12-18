using Glu.EngineCompat;
using UnityEngine;

public class SysCharController : CharController
{
	private CharacterController _cc;

	public override float Raduis
	{
		get
		{
			return _cc.radius;
		}
	}

	public override void Move(Vector3 motion)
	{
		if (_cc == null)
		{
			Debug.LogError("must have CharacterController");
		}
		Vector3 position = _thisTransform.position;
		if (!EW2U4CharacterMove.Move(_cc, motion)) // CD-032: Unity 4.2.1's PhysX 2.8 controller for the wide capsules (radius >= 1)
		{
			_cc.Move(motion);
		}
		EW2U4NavAgent.NotifyMove(_thisTransform); // CD-006 v5: Unity 4 re-syncs the NavMeshAgent after every Move
		position = _thisTransform.position - position;
		_motion = position;
	}

	public override bool isGrounded()
	{
		bool? grounded = EW2U4CharacterMove.IsGrounded(_cc); // CD-032
		return grounded ?? _cc.isGrounded;
	}

	protected override void Init()
	{
		_cc = base.gameObject.GetComponent<CharacterController>();
		if (_cc == null)
		{
			Debug.LogError("must have CharacterController");
		}
		EW2U4CharacterMove.Register(_cc); // CD-032: every controller is an obstacle for the emulated ones
	}

	private void OnDestroy()
	{
		EW2U4CharacterMove.Unregister(_cc); // CD-032
	}
}
