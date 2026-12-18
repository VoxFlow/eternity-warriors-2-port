using UnityEngine;

public class HurtBase : MonoBehaviour
{
	public string[] _tinyHurt;

	public string[] _normalHurt;

	public string[] _knockback;

	public string[] _knockDie;

	public string[] _recoil;

	public string[] _down;

	public string[] _dizzy;

	private int[] _hurtCode;

	public HitInfo _hitInfo;

	public float _downTime;

	public float _dizzyTime;

	public Transform thisTransform;

	public GameObject _dizzyEffect;

	public HitInfo AttackHitInfo
	{
		get
		{
			return _hitInfo;
		}
		set
		{
			_hitInfo = value;
		}
	}

	private void Awake()
	{
		thisTransform = base.transform;
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 6;
		if (_hurtCode != null && _hurtCode.Length != 0)
		{
			stateCode[num].code = _hurtCode;
			return;
		}
		_hurtCode = new int[_tinyHurt.Length + _normalHurt.Length + _knockback.Length + _knockDie.Length + _recoil.Length + _down.Length + _dizzy.Length];
		int num2 = 0;
		for (int i = 0; i < _tinyHurt.Length; i++)
		{
			_hurtCode[i] = aniViewer.GetAniCode(_tinyHurt[i]);
			aniViewer.SetAniLoop(_hurtCode[i], WrapMode.Once);
			aniViewer.SetAniInitiative(_hurtCode[i], false);
			num2++;
		}
		for (int i = 0; i < _normalHurt.Length; i++)
		{
			_hurtCode[num2] = aniViewer.GetAniCode(_normalHurt[i]);
			aniViewer.SetAniLoop(_hurtCode[num2], WrapMode.Once);
			aniViewer.SetAniInitiative(_hurtCode[num2], false);
			num2++;
		}
		for (int i = 0; i < _knockback.Length; i++)
		{
			_hurtCode[num2] = aniViewer.GetAniCode(_knockback[i]);
			aniViewer.SetAniLoop(_hurtCode[num2], WrapMode.Once);
			aniViewer.SetAniInitiative(_hurtCode[num2], false);
			num2++;
		}
		for (int i = 0; i < _knockDie.Length; i++)
		{
			_hurtCode[num2] = aniViewer.GetAniCode(_knockDie[i]);
			aniViewer.SetAniLoop(_hurtCode[num2], WrapMode.Once);
			aniViewer.SetAniInitiative(_hurtCode[num2], false);
			num2++;
		}
		for (int i = 0; i < _recoil.Length; i++)
		{
			_hurtCode[num2] = aniViewer.GetAniCode(_recoil[i]);
			aniViewer.SetAniLoop(_hurtCode[num2], WrapMode.Once);
			aniViewer.SetAniInitiative(_hurtCode[num2], false);
			num2++;
		}
		for (int i = 0; i < _down.Length; i++)
		{
			_hurtCode[num2] = aniViewer.GetAniCode(_down[i]);
			aniViewer.SetAniLoop(_hurtCode[num2], WrapMode.Once);
			aniViewer.SetAniInitiative(_hurtCode[num2], false);
			num2++;
		}
		for (int i = 0; i < _dizzy.Length; i++)
		{
			_hurtCode[num2] = aniViewer.GetAniCode(_dizzy[i]);
			aniViewer.SetAniLoop(_hurtCode[num2], WrapMode.Loop);
			aniViewer.SetAniInitiative(_hurtCode[num2], false);
			num2++;
		}
		stateCode[num].code = _hurtCode;
	}

	public void GetDeadAni(ref int idx, int step)
	{
		idx = _tinyHurt.Length + _normalHurt.Length + _knockback.Length + step;
	}

	public void GetKnockFlyAni(ref int idx, int step)
	{
		idx = _tinyHurt.Length + _normalHurt.Length + step;
	}

	public void CountHit(float mass, ref Vector3 speedDirection, ref float speedUp, ref float speedBack, ref int aniCodeIdx, ref float threasold)
	{
		bool flag = false;
		float thresHoldMax = AttackHitInfo.ThresHoldMax;
		aniCodeIdx = 0;
		bool flag2 = false;
		if (_hitInfo.BeHitType == EW_HIT_TYPE.FORCE_KNOCK || _hitInfo.BeHitType == EW_HIT_TYPE.FORCE_UP || AttackHitInfo.SelfHitpoint < 0.01f)
		{
			flag = true;
			speedUp = AttackHitInfo.FlySpeedUp;
			speedBack = AttackHitInfo.FlySpeedBack;
			if (AttackHitInfo.SelfHitpoint < 0.01f)
			{
				aniCodeIdx = _tinyHurt.Length + _normalHurt.Length + _knockback.Length;
			}
			else
			{
				aniCodeIdx = _tinyHurt.Length + _normalHurt.Length;
			}
		}
		else
		{
			flag = false;
		}
		Vector3 forward = EW2U4Xf.Forward(AttackHitInfo.AttackTransform);
		forward.y = 0f;
		Vector3 rhs = thisTransform.position - AttackHitInfo.AttackTransform.position;
		rhs.y = 0f;
		if (Vector3.Dot(forward, rhs) >= 0.5f)
		{
			flag2 = true;
		}
		if (flag2)
		{
			speedDirection = EW2U4Xf.Forward(AttackHitInfo.AttackTransform);
			speedDirection.y = 0f;
		}
		else
		{
			speedDirection = thisTransform.position - AttackHitInfo.AttackTransform.position;
			speedDirection.y = 0f;
		}
		EW2U4Xf.Normalize(ref speedDirection);
		if (_hitInfo.BeHitType == EW_HIT_TYPE.NORMAL)
		{
			if (!flag)
			{
				speedBack = AttackHitInfo.SpeedMax;
				aniCodeIdx = _tinyHurt.Length + Random.Range(0, _normalHurt.Length);
			}
		}
		else if (_hitInfo.BeHitType == EW_HIT_TYPE.PARRYATT)
		{
			speedBack = _hitInfo.RecoilSpeedBack;
			aniCodeIdx = _tinyHurt.Length + _normalHurt.Length + _knockback.Length + _knockDie.Length;
		}
		else if (_hitInfo.BeHitType == EW_HIT_TYPE.FORCE_HURT)
		{
			speedBack = _hitInfo.SpeedMax;
			aniCodeIdx = _tinyHurt.Length;
		}
		else if (_hitInfo.BeHitType == EW_HIT_TYPE.FORCE_DOWN)
		{
			speedBack = 0f;
			speedDirection = thisTransform.position - AttackHitInfo.AttackTransform.position;
			speedDirection.y = 0f;
			aniCodeIdx = _tinyHurt.Length + _normalHurt.Length + _knockback.Length + _knockDie.Length + _recoil.Length;
		}
		else if (_hitInfo.BeHitType == EW_HIT_TYPE.FORCE_DIZZY)
		{
			speedBack = 0f;
			speedDirection = thisTransform.position - AttackHitInfo.AttackTransform.position;
			speedDirection.y = 0f;
			aniCodeIdx = _tinyHurt.Length + _normalHurt.Length + _knockback.Length + _knockDie.Length + _recoil.Length + _down.Length;
		}
		else if (_hitInfo.BeHitType == EW_HIT_TYPE.FORCE_BACK)
		{
			if (!(AttackHitInfo.SelfHitpoint < 0.01f))
			{
				speedBack = 0f;
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					speedBack = 8f;
				}
				aniCodeIdx = _tinyHurt.Length;
			}
		}
		else if (_hitInfo.BeHitType == EW_HIT_TYPE.FORCE_UP && speedUp > 0f)
		{
			speedBack = 1f;
			speedUp *= _hitInfo.UpSpeedScale;
		}
		threasold = thresHoldMax;
	}
}
