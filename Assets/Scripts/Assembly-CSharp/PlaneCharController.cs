using UnityEngine;

public class PlaneCharController : CharController
{
	private Vector3 _lastPos;

	private bool _isGrounded = true;

	private bool _isEnableCollision;

	private float _radius;

	public override float Raduis
	{
		get
		{
			return _radius;
		}
	}

	public override void Move(Vector3 motion)
	{
		if (_isEnableCollision)
		{
			MoveWithCollision(motion);
		}
		else
		{
			MoveWithoutCollision(motion);
		}
	}

	protected void MoveWithCollision(Vector3 motion)
	{
		Vector3 newPos = _lastPos + motion;
		_isGrounded = CollisionTile._currentTile.UpdateTransform(ref newPos, _lastPos);
		_thisTransform.localPosition = newPos;
		EW2U4NavAgent.NotifyMove(_thisTransform); // CD-006 v6.3: 4.2.1's SetLocalPosition sends TransformChanged on every write, a zero move too (IDA 0x714320)
		_motion = newPos - _lastPos;
		_lastPos = newPos;
	}

	protected void MoveWithoutCollision(Vector3 motion)
	{
		Vector3 localPosition = _thisTransform.localPosition;
		Vector3 newPos = localPosition + motion;
		_isGrounded = CollisionTile._currentTile.UpdateTransform(ref newPos, localPosition);
		_motion = newPos - localPosition;
		_thisTransform.localPosition = newPos;
		EW2U4NavAgent.NotifyMove(_thisTransform); // CD-006 v6.3 (as above)
	}

	public override bool isGrounded()
	{
		return _isGrounded;
	}

	protected override void Init()
	{
		base.Init();
		_lastPos = _thisTransform.localPosition;
		CollisionTile._currentTile.FallDownToGround(ref _lastPos);
		_isGrounded = true;
		_radius = (base.gameObject.GetComponent<Collider>().bounds.extents.x + base.gameObject.GetComponent<Collider>().bounds.extents.z) * 0.5f;
	}

	private void OnEnable()
	{
		Init();
	}

	public override void EnableCollision(bool enabled)
	{
		_isEnableCollision = enabled;
	}
}
