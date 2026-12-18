using UnityEngine;

public class ReviveBase : MonoBehaviour
{
	public string[] _aniClipName;

	public EW_HIT_TYPE _hitType;

	public float _reviveDamagePercent;

	public float _damageRaduis;

	public float _reviveTime;

	private int _currnetAniPoint;

	private int[] _aniCode;

	public int CurrnetAniPoint
	{
		get
		{
			return _currnetAniPoint;
		}
	}

	public int NextAni
	{
		get
		{
			_currnetAniPoint++;
			if (_currnetAniPoint < _aniClipName.Length)
			{
				return _currnetAniPoint;
			}
			_currnetAniPoint = 0;
			return -1;
		}
	}

	private void Start()
	{
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 13;
		if (_aniCode != null)
		{
			stateCode[num].code = _aniCode;
			return;
		}
		_aniCode = new int[_aniClipName.Length];
		for (int i = 0; i < _aniClipName.Length; i++)
		{
			_aniCode[i] = aniViewer.GetAniCode(_aniClipName[i]);
			aniViewer.SetAniLoop(_aniCode[i], WrapMode.Once);
		}
		stateCode[num].code = _aniCode;
	}
}
