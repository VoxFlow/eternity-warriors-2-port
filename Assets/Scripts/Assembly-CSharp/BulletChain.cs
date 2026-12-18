using UnityEngine;

public class BulletChain : BulletBase
{
	private CharController _charController;

	private float _timeElapsed;

	private float _lifeTimeElapsed;

	public int _fireTimeIntervalMS;

	private BulletInfo _bulletInfo;

	public BulletInfo Bullet_Info
	{
		get
		{
			return _bulletInfo;
		}
		set
		{
			_bulletInfo = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		_charController = CharController.GetInstance(thisObject);
		_charController.EnableCollision(false);
		_lifeTimeElapsed = 0f;
		_timeElapsed = 0f;
	}

	private void Update()
	{
		UpdateLogic();
		_charController.Move(EW2U4Xf.Forward(thisTransform) * _finalSpeed * Time.deltaTime);
		_timeElapsed += 1000f * Time.deltaTime;
		if (_lifeTimeElapsed == 0f)
		{
			Fire(_owner, Bullet_Info);
		}
		if (_timeElapsed > (float)_fireTimeIntervalMS && !CombatController._inPause && !CombatController.Instance._resureWindow.IsShowing())
		{
			Fire(_owner, Bullet_Info);
			_timeElapsed = 0f;
		}
		_lifeTimeElapsed += Time.deltaTime;
		if (_lifeTimeElapsed > _lifTime)
		{
			Object.Destroy(thisObject);
		}
	}

	public override void Fire(Vector3 direction)
	{
		if (_fireSound.Length > 0)
		{
			SoundManager.Instance.PlaySoundEffect(_fireSound, thisTransform.position);
		}
		ChangeState(EW_BULLET_STATE.INFIRE);
		EW2U4Xf.SetForward(thisTransform, direction);
	}

	private void Fire(ActionController owner, BulletInfo bif)
	{
		Vector3 position = thisTransform.position;
		Vector3 position2 = bif._firePort[0].position;
		bif._firePort[0].position = position;
		BulletBase.FireBullet(_owner, Bullet_Info, null);
		bif._firePort[0].position = position2;
	}
}
