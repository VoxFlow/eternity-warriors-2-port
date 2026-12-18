using UnityEngine;

public class Gangnum : MonoBehaviour
{
	public string[] _aniClipName;

	public MeshRenderer _efffectRender;

	public MeshRenderer _efffectGroundRender;

	private int _currnetAniPoint;

	public float _cdTime;

	public string _soundEffect;

	public int _aniLoopCount;

	private bool _isMine;

	private float _cdTimeRemaining;

	private int[] _aniCode;

	public int CurrnetAniPoint
	{
		get
		{
			return _currnetAniPoint;
		}
	}

	public bool IsMine
	{
		set
		{
			_isMine = value;
		}
	}

	public int NextAni
	{
		get
		{
			_cdTimeRemaining = _cdTime;
			if (_aniCode.Length > 1)
			{
				_currnetAniPoint = Random.Range(0, _aniCode.Length - 1);
			}
			else
			{
				_currnetAniPoint = 0;
			}
			return _currnetAniPoint;
		}
	}

	private void Awake()
	{
		_efffectRender.enabled = false;
		_efffectGroundRender.enabled = false;
		_cdTime = GameManager.Instance.LateGameConst.GangnamCDTime;
		_aniLoopCount = GameManager.Instance.LateGameConst.GangnamAniLoopCount;
		_isMine = false;
	}

	private void Start()
	{
	}

	public int GetEndAni()
	{
		if (_currnetAniPoint < _aniCode.Length - 1)
		{
			_currnetAniPoint = _aniCode.Length - 1;
			return _currnetAniPoint;
		}
		return -1;
	}

	public void SetEnabled(bool isEnabled)
	{
		_efffectRender.enabled = isEnabled;
		_efffectGroundRender.enabled = isEnabled;
		if (isEnabled)
		{
			SoundManager.Instance.PlaySoundEffect(_soundEffect);
			CombatController.Instance.GangnanMusic = _soundEffect;
		}
		else
		{
			SoundManager.Instance.StopSoundEffect(_soundEffect);
			CombatController.Instance.GangnanMusic = string.Empty;
		}
	}

	public void OnDestroy()
	{
		if (_efffectRender != null)
		{
			_efffectRender.enabled = false;
		}
		if (_efffectGroundRender != null)
		{
			_efffectGroundRender.enabled = false;
		}
		if (SoundManager.Instance != null)
		{
			SoundManager.Instance.StopSoundEffect(_soundEffect);
		}
	}

	public bool IsEnabled()
	{
		if (_cdTimeRemaining > 0f)
		{
			return false;
		}
		return true;
	}

	private void Update()
	{
		if (!_isMine)
		{
			return;
		}
		if (_cdTimeRemaining > Time.deltaTime)
		{
			_cdTimeRemaining -= Time.deltaTime;
			CombatController.Instance._buttonInput._specialCDTime.Text = ((int)_cdTimeRemaining + 1).ToString();
			CombatController.Instance._buttonInput._specialCDMask.GetComponent<Renderer>().enabled = true;
			CombatController.Instance._buttonInput.SetButtonState(ButtonInput.BUTTONID.SPECIAL, false);
			return;
		}
		_cdTimeRemaining = 0f;
		if (CombatController.Instance._buttonInput._specialCDTime.Text.Length > 0)
		{
			CombatController.Instance._buttonInput._specialCDTime.Text = string.Empty;
			CombatController.Instance._buttonInput.SetButtonState(ButtonInput.BUTTONID.SPECIAL, true);
		}
		CombatController.Instance._buttonInput._specialCDMask.GetComponent<Renderer>().enabled = false;
	}

	public void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
		int num = 19;
		if (_aniCode != null)
		{
			stateCode[num].code = _aniCode;
			return;
		}
		_aniCode = new int[_aniClipName.Length];
		for (int i = 0; i < _aniClipName.Length; i++)
		{
			_aniCode[i] = aniViewer.GetAniCode(_aniClipName[i]);
			aniViewer.SetAniLoop(_aniCode[i], WrapMode.Loop);
		}
		aniViewer.SetAniLoop(_aniCode[_aniClipName.Length - 1], WrapMode.Once);
		stateCode[num].code = _aniCode;
	}
}
