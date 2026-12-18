using UnityEngine;

public class DestroyOnCollison : MonoBehaviour
{
	public BulletBase _target;

	private bool _shouldDestroy;

	private void Start()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!_shouldDestroy && !_target._canPenetrate)
		{
			base.gameObject.GetComponent<Collider>().enabled = false;
			_shouldDestroy = true;
			_target.ChangeState(EW_BULLET_STATE.DESTROY);
		}
	}

	private void OnTriggerEnter(Collider collision)
	{
		if (!_shouldDestroy)
		{
			if (collision.gameObject.tag == "ground")
			{
				_target._isGrounded = true;
			}
			if ((!(base.gameObject.GetComponent<Collider>().tag == "bt_emitter") || !(collision.gameObject.tag == "ground")) && (!(collision.gameObject.tag == "shield") || _target._owner.ObjectType != EW_OBJECT_TYPE.OBJ_ENEMY))
			{
				BulletBase.PlayHitSFX(_target);
				base.gameObject.GetComponent<Collider>().enabled = false;
				_shouldDestroy = true;
				_target.ChangeState(EW_BULLET_STATE.DESTROY);
			}
		}
	}

	private void Update()
	{
	}
}
