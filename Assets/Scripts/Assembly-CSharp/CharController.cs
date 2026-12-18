using UnityEngine;

public class CharController : MonoBehaviour
{
	protected Transform _thisTransform;

	protected Vector3 _motion;

	protected static int _playerLayer;

	protected static int _enemyLayer;

	private bool _isCollideWithWall;

	private bool _isCollideWithOther;

	private float _ew2PushWindow; // CD-033: one push-out per shipped 30 fps frame, its size the motion of a shipped frame

	public virtual float Raduis
	{
		get
		{
			return 0f;
		}
	}

	public virtual void Move(Vector3 motion)
	{
	}

	public virtual bool isGrounded()
	{
		return true;
	}

	public static CharController GetInstance(GameObject go)
	{
		CharController charController = go.GetComponent<CharController>();
		if (charController == null)
		{
			CharacterController component = go.GetComponent<CharacterController>();
			charController = ((!(component != null)) ? ((CharController)go.AddComponent<PlaneCharController>()) : ((CharController)go.AddComponent<SysCharController>()));
		}
		return charController;
	}

	public virtual void EnableCollision(bool enabled)
	{
	}

	public void SimpleMove(Vector3 speed)
	{
		Move(speed * Time.deltaTime);
	}

	protected virtual void Init()
	{
	}

	private void Awake()
	{
		_thisTransform = base.transform;
		_playerLayer = LayerMask.NameToLayer("player");
		_enemyLayer = LayerMask.NameToLayer("enemy");
		_motion = Vector3.zero;
		_isCollideWithWall = false;
		_isCollideWithOther = false;
		Init();
	}

	private void Start()
	{
	}

	private void ProcessCollision(Collider collision)
	{
		if (collision.gameObject.layer == _playerLayer || collision.gameObject.layer == _enemyLayer)
		{
			float raduis = Raduis;
			Vector3 position = _thisTransform.position;
			position.y = 0f;
			float num = (collision.bounds.extents.x + collision.bounds.extents.z) * 0.5f;
			Vector3 center = collision.bounds.center;
			center.y = 0f;
			float num2 = Vector3.Distance(position, center);
			float num3 = (float)(raduis + num - num2); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
			if (num3 > 0f)
			{
				Vector3 vector = center - position;
				vector.y = 0f;
				EW2U4Xf.Normalize(ref vector);
				Vector3 motion = _motion;
				motion.y = 0f;
				float magnitude = motion.magnitude;
				Move(-vector * (magnitude / Mathf.Max(Glu.EngineCompat.EW2FrameRate.Frames, 0.001f))); // CD-033: the motion of a shipped frame
				// CD-033 v4 (review E1): Move stored the push (a shipped frame's motion) as _motion; scale it back to a rendered frame's
				// motion, else a following push with no other Move between would divide it again and grow by 1 / Frames each window
				if (!Glu.EngineCompat.EW2FrameRate.Shipped) _motion *= Glu.EngineCompat.EW2FrameRate.Frames;
				_isCollideWithOther = true;
			}
		}
	}

	private void OnTriggerEnter(Collider collision)
	{
		EW2U4TriggerStay.NoteEnter(this, collision);   // CD-077 (D1)
		if (!_isCollideWithWall && collision.gameObject.tag == "wall")
		{
			_isCollideWithWall = true;
		}
		else if (!_isCollideWithOther)
		{
			ProcessCollision(collision);
		}
	}

	private void OnTriggerStay(Collider collision)
	{
		if (!EW2U4TriggerStay.AllowStay(this, collision)) return;   // CD-077: 4.2.1 sends no Stay in a pair's Enter step (D1)
		if (!_isCollideWithWall && !_isCollideWithOther)
		{
			ProcessCollision(collision);
		}
	}

	private void OnTriggerExit(Collider collision)
	{
		_isCollideWithWall = false;
	}

	private void LateUpdate()
	{
		if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDue(ref _ew2PushWindow)) // CD-033
		{
			_isCollideWithOther = false;
		}
	}
}
