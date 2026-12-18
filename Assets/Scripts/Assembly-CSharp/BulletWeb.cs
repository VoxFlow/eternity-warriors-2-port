using System;
using UnityEngine;

[Serializable]
public class BulletWeb : BulletBase
{
	public BulletStateInfo[] _bulletStateInfo;

	public float _debufferLastTime;

	private string GetAni(EW_BULLET_STATE ebs)
	{
		BulletStateInfo[] bulletStateInfo = _bulletStateInfo;
		foreach (BulletStateInfo bulletStateInfo2 in bulletStateInfo)
		{
			if (ebs == bulletStateInfo2._state)
			{
				return bulletStateInfo2._aniName;
			}
		}
		return null;
	}

	public override void ChangeState(EW_BULLET_STATE ebs)
	{
		_currentState = ebs;
		switch (ebs)
		{
		case EW_BULLET_STATE.INFIRE:
			_aniViewSimple.PlayAni(GetAni(ebs));
			_isGrounded = false;
			break;
		case EW_BULLET_STATE.DESTROY:
			if (_isGrounded)
			{
				_aniViewSimple.PlayAni(GetAni(ebs));
				_isGrounded = false;
				_isOnWebEffect = true;
				if (_dotType != EW_HIT_DOT_TYPE_SET.UNVALID)
				{
					_isOnDotEffect = true;
				}
				EW2U4ControllerPairHold.Watch(_effectBox);   // CD-055: the landed web's box, 4.2.1's pair rule vs a still player
				_effectBox.layer = EW_CONST.LAYER_ENEMY_WEAPON;
				_attackBox.layer = EW_CONST.LAYER_NONE;
			}
			else
			{
				DestroyBullet();
			}
			break;
		}
	}

	protected override void UpdateLogic()
	{
		if (_currentState == EW_BULLET_STATE.INFIRE)
		{
			if (Glu.EngineCompat.EW2FrameRate.ShippedFrameDue(ref _ew2HitWindow) && base.HitTimesCurrentFrame < _maxHitPerTime) // CD-033: one hit tick per shipped frame
			{
				base.HitTotal--;
				if (base.HitTotal <= 0)
				{
					ChangeState(EW_BULLET_STATE.DESTROY);
				}
			}
			if (_lifTime > 0f)
			{
				_lifTime -= Time.deltaTime;
			}
			else
			{
				ChangeState(EW_BULLET_STATE.DESTROY);
			}
			if (_currentSpeed < _finalSpeed)
			{
				_currentSpeed += _accelPerSec * Time.deltaTime;
			}
			_moveSpeed += Physics.gravity * Time.deltaTime * _gScale;
			Vector3 vector = _moveSpeed * _currentSpeed * Time.deltaTime;
			thisTransform.position += vector;
		}
		else if (_currentState == EW_BULLET_STATE.DESTROY)
		{
			for (int i = 0; i < _bulletEffect.Length; i++)
			{
				if (_bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.HEAD || _bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.TRAIL)
				{
					ParticleManager.Instance.StopParticle(_bulletEffect[i]._particleID, 0.1f);
				}
				else if (_bulletEffect[i]._particleType == EW_BULLET_PARTICLE_TYPE.DEAD)
				{
					Vector3 pos = _bulletEffect[i]._transform.position;
					ParticleManager.Instance.PlayDirectly(_bulletEffect[i]._particleToPlay, -1f, ref pos, _bulletEffect[i]._transform);
				}
			}
			if (_boomAtDead)
			{
				base.HitTimesCurrentFrame = 100;
				base.HitTotal = 1;
				Explode();
			}
			ChangeState(EW_BULLET_STATE.WAITFORDIE);
		}
		else if (_currentState == EW_BULLET_STATE.WAITFORDIE && _debufferLastTime > 0f)
		{
			_debufferLastTime -= Time.deltaTime;
			if (_debufferLastTime <= 0f)
			{
				GameManager.Instance.DestoryObject(thisObject, 0.1f);
			}
		}
	}
}
