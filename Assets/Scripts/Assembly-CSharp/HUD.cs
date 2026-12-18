using UnityEngine;

public class HUD : MonoBehaviour
{
	public SpriteText _pvpRoundTimerText;

	private static HUD instance;

	public SpriteText _time;

	public PackedSprite _timerBackground;

	public SpriteText _level;

	public PackedSprite _xpPercent;

	public SpriteText _pvpRoundText;

	public PackedSprite _headRed;

	public PackedSprite _frameRed;

	public PackedSprite _energyFull;

	public BuffUI _buffUI;

	private Vector2 _xpSize;

	public GameObject _sc;

	public GameObject _hc;

	private Vector2 _tmpSize;

	private int _lastTime;

	public HUD_PLAYER_INFO[] playersHudInfo = new HUD_PLAYER_INFO[2];

	public GameObject[] _nidList = new GameObject[2];

	private bool _headFlashFlag;

	private bool _frameFlashFlag;

	private float _headTimer = 0.2f;

	private float _frameTimer = 0.3f;

	private float _headAlpha = 0.3f;

	private float _frameAlpha = 0.4f;

	private float _headSpeed;

	private float _frameSpeed;

	public Transform _rewanTrans1;

	public Transform _rewanTrans2;

	public Transform _titleTransform;

	public Transform _otherTitleTrasnform;

	public GameObject _titleText;

	private GameObject _selfTitle;

	private GameObject _selfTitleText;

	private GameObject _otherTitle;

	public GameObject _otherTitleText;

	public SpriteText _oTitleText;

	public Transform _dragonBloodBar;

	public Transform _pvpAnchor;

	public Transform _timer;

	public Transform _player2Info;

	public SpriteBase[] _roundSigns;

	public UIPanel[] _pnls_roundResultIndicator;

	public Color _xpColor;

	public static HUD Instance
	{
		get
		{
			return instance;
		}
	}

	public void ShowOtherTitle()
	{
		int otherDragpnPoint = GameManager.Instance.OtherDragpnPoint;
		DragonTitleData dragonTitleData = GameManager.Instance.GetDragonTitleData(otherDragpnPoint);
		_otherTitle = Object.Instantiate(dragonTitleData.PicPrefab) as GameObject;
		Glu.EngineCompat.EW2U4Parent.Set(_otherTitle.transform, _otherTitleTrasnform); // PORT (CD-039): Unity 4.2.1 sibling order
		_otherTitle.transform.localPosition = new Vector3(-21f, -67f, 0f);
		_otherTitle.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
		_oTitleText.Text = LanguageTextManager.GetString(dragonTitleData._name);
	}

	public void HideOtherTitle()
	{
		if (_otherTitle != null && _otherTitleText != null)
		{
			_otherTitle.SetActive(false);
			_otherTitleText.SetActive(false);
		}
	}

	public void ShowSelfTitle()
	{
		if (!TutorialManager.Instance.IsTutorialLevel)
		{
			int dragonPoint = GameManager.Instance.PlayerProfile.DragonPoint;
			DragonTitleData dragonTitleData = GameManager.Instance.GetDragonTitleData(dragonPoint);
			_selfTitle = Object.Instantiate(dragonTitleData.PicPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(_selfTitle.transform, _titleTransform); // PORT (CD-039): Unity 4.2.1 sibling order
			_selfTitle.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			_selfTitleText = Object.Instantiate(_titleText) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(_selfTitleText.transform, _titleTransform); // PORT (CD-039): Unity 4.2.1 sibling order
			_selfTitleText.transform.localScale = new Vector3(1f, 1f, 1f);
			SpriteText componentInChildren = _selfTitleText.GetComponentInChildrenU4<SpriteText>();
			componentInChildren.Text = LanguageTextManager.GetString(dragonTitleData._name);
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
			{
				_selfTitle.transform.localPosition = new Vector3(-21f, 20f, 0f);
				_selfTitleText.transform.localPosition = new Vector3(-6f, 18f, 0f);
			}
			else
			{
				_selfTitle.transform.localPosition = new Vector3(-21f, 20f, 0f);
				_selfTitleText.transform.localPosition = new Vector3(-6f, 18f, 0f);
			}
		}
	}

	private void OnDestroy()
	{
		if (_selfTitle != null)
		{
			Object.Destroy(_selfTitle);
		}
		if (_selfTitleText != null)
		{
			Object.Destroy(_selfTitle);
		}
		if (_otherTitle != null)
		{
			Object.Destroy(_otherTitle);
		}
	}

	private void Awake()
	{
		instance = this;
		playersHudInfo[0].RenderEnabled(true);
		SetTimer(-1f);
		Color white = Color.white;
		white.a = 0f;
		_headRed.Color = white;
		_frameRed.Color = white;
		_headSpeed = _headAlpha / _headTimer;
		_frameSpeed = _headAlpha / _frameTimer;
		_xpSize.x = _xpPercent.width;
		_xpSize.y = _xpPercent.height;
		ShowSelfTitle();
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			_xpPercent.Color = _xpColor;
		}
		_pvpRoundText.Text = LanguageTextManager.GetString("IDS_PVP_SUMMARY_ROUND");
	}

	private void Start()
	{
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			if (PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_1VS1)
			{
				_player2Info.position = new Vector3(_pvpAnchor.position.x, _pvpAnchor.position.y, _player2Info.position.z);
			}
			_timer.localPosition = new Vector3(_timer.localPosition.x, _timer.localPosition.y, 0f);
			HomeStatesBarController.Instance.Show(false);
			_rewanTrans1.Translate(new Vector3(0f, 0f, -500f));
			_rewanTrans2.Translate(new Vector3(0f, 0f, -500f));
		}
		else
		{
			_timer.localPosition = new Vector3(_timer.localPosition.x, _timer.localPosition.y, -500f);
			HomeStatesBarController.Instance.Show(true);
		}
		SpriteBase[] roundSigns = _roundSigns;
		foreach (SpriteBase spriteBase in roundSigns)
		{
			spriteBase.Hide(true);
		}
	}

	public void ShowRoundSigns(int round, int index)
	{
		if (!PvPManager.Instance.infiniteMode)
		{
			_roundSigns[index].Hide(false);
			_pnls_roundResultIndicator[round - 1].BringIn();
		}
	}

	public void DisableBuyButton()
	{
		UIButton componentInChildren = _sc.GetComponentInChildrenU4<UIButton>();
		if (componentInChildren != null)
		{
			componentInChildren.controlIsEnabled = false;
		}
		UIButton componentInChildren2 = _hc.GetComponentInChildrenU4<UIButton>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.controlIsEnabled = false;
		}
	}

	public void EnableBuyButton()
	{
		UIButton componentInChildren = _sc.GetComponentInChildrenU4<UIButton>();
		if (componentInChildren != null)
		{
			componentInChildren.controlIsEnabled = true;
		}
		UIButton componentInChildren2 = _hc.GetComponentInChildrenU4<UIButton>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.controlIsEnabled = true;
		}
	}

	public void SetHudState(HudState hudState)
	{
		_sc.SetActive(hudState._sc);
		_hc.SetActive(hudState._hc);
		if (TutorialManager.Instance.IsTutorialLevel)
		{
			if (HomeStatesBarController.Instance != null)
			{
				HomeStatesBarController.Instance.DisableBuyButton();
			}
		}
		else if (HomeStatesBarController.Instance != null)
		{
			HomeStatesBarController.Instance.EnableBuyButton();
		}
	}

	public void HeadFlash(bool active)
	{
		if (!_headFlashFlag)
		{
			_headFlashFlag = true;
			Color white = Color.white;
			white.a = 0f;
			_headRed.Color = white;
			_headSpeed = _headAlpha / _headTimer;
		}
	}

	public void FrameFlash(bool active)
	{
		if (!_frameFlashFlag)
		{
			_frameFlashFlag = true;
			Color white = Color.white;
			white.a = 0f;
			_frameRed.Color = white;
			_frameSpeed = _headAlpha / _headTimer;
		}
	}

	public void Update()
	{
		if (_headFlashFlag)
		{
			Color color = _headRed.Color;
			color.a += Time.deltaTime * _headSpeed;
			if (color.a > _headAlpha)
			{
				color.a = _headAlpha;
				_headSpeed *= -1f;
			}
			if (color.a < 0f)
			{
				color.a = 0f;
				_headFlashFlag = false;
			}
			_headRed.Color = color;
		}
		if (_frameFlashFlag)
		{
			Color color2 = _frameRed.Color;
			color2.a += Time.deltaTime * _frameSpeed;
			if (color2.a > _frameAlpha)
			{
				color2.a = _frameAlpha;
				_frameSpeed *= -1f;
			}
			if (color2.a < 0f)
			{
				color2.a = 0f;
				_frameFlashFlag = false;
			}
			_frameRed.Color = color2;
		}
	}

	public void SetLevelText(string text)
	{
		_level.Text = text;
	}

	public void SetXpPrecent(float percent)
	{
		_xpPercent.SetSize(_xpSize.x * percent, _xpSize.y);
	}

	public void SetTimer(float time)
	{
		if (_time.IsHidden())
		{
			if (time > 0f)
			{
				_time.Hide(false);
				_timerBackground.Hide(false);
			}
		}
		else if (time < 0f)
		{
			_time.Hide(true);
			_timerBackground.Hide(true);
		}
		int num = (int)time;
		if (_lastTime != num)
		{
			_lastTime = num;
			int num2 = num / 60;
			int num3 = num % 60;
			_time.Text = num2 + ":" + num3;
		}
	}

	public void SetNickNameText(int nid, string nickName)
	{
		int updateIdx = GetUpdateIdx(nid);
		playersHudInfo[updateIdx].SetNickNameText(nickName, 1f);
		playersHudInfo[updateIdx].RenderEnabled(true);
	}

	public void SetLevelText(int nid, int level)
	{
		int updateIdx = GetUpdateIdx(nid);
		playersHudInfo[updateIdx].SetLevelText(level.ToString());
		playersHudInfo[updateIdx].RenderEnabled(true);
	}

	public void SetDetailInfo(int nid)
	{
		int updateIdx = GetUpdateIdx(nid);
		if (nid != updateIdx)
		{
			Vector3 position = playersHudInfo[updateIdx]._nidText.transform.position;
			playersHudInfo[updateIdx]._nidText.transform.position = playersHudInfo[nid]._nidText.transform.position;
			playersHudInfo[nid]._nidText.transform.position = position;
		}
	}

	public void changeHpValue(int nid, float toTarget)
	{
		int updateIdx = GetUpdateIdx(nid);
		playersHudInfo[updateIdx].changeHpValue(toTarget);
		if (0f >= toTarget)
		{
			if (updateIdx != 0 && !playersHudInfo[updateIdx]._headIconDeath.GetComponent<Renderer>().enabled && !NetworkManager.Instance.IsPVPEnabled)
			{
				MessageController.Instance.AddMessage(LanguageTextManager.GetString("IDS_FRIEND_DEAD"));
			}
			playersHudInfo[updateIdx].setDeadState(true);
			if (updateIdx == 1 && !NetworkManager.Instance.IsPVPEnabled)
			{
				CombatController.Instance.ShowReviveButton();
			}
		}
		else if (0f < toTarget)
		{
			playersHudInfo[updateIdx].setDeadState(false);
			if (updateIdx == 1)
			{
				CombatController.Instance.HideReviveButton();
			}
		}
	}

	public void setHpValue(int nid, float toTarget)
	{
		int updateIdx = GetUpdateIdx(nid);
		playersHudInfo[updateIdx].setHpValue(toTarget);
	}

	public void changeEnergyValue(int nid, float toTarget)
	{
		int updateIdx = GetUpdateIdx(nid);
		playersHudInfo[updateIdx].changeEnergyValue(toTarget);
		if (updateIdx == 0)
		{
			if (toTarget >= 1f && playersHudInfo[updateIdx].GetEnergyPercent() < 0.99f)
			{
				ManaFullHandle(true);
			}
			else
			{
				ManaFullHandle(false);
			}
		}
	}

	public void setEnergyValue(int nid, float toTarget)
	{
		int updateIdx = GetUpdateIdx(nid);
		playersHudInfo[updateIdx].setEnergyValue(toTarget);
	}

	public void addBuff(int nid, EW_BUFFER_TYPE type)
	{
		int updateIdx = GetUpdateIdx(nid);
		_buffUI.addBuff(type, updateIdx);
	}

	public void removeBuff(int nid, EW_BUFFER_TYPE type)
	{
		int updateIdx = GetUpdateIdx(nid);
		_buffUI.removeBuff(updateIdx, type);
	}

	public void alterBuff(int nid, EW_BUFFER_TYPE type)
	{
		int updateIdx = GetUpdateIdx(nid);
		_buffUI.alterBuff(updateIdx, type);
	}

	public int GetUpdateIdx(int nid)
	{
		if (PGSNetworkManager.UsingPGS)
		{
			if ((NetworkManager.Instance.IsPVPEnabled || (!NetworkManager.Instance.IsPVPEnabled && PGSNetworkManager.Instance.IsMultiplayerMode)) && nid == 0)
			{
				return NetworkManager.Instance.NID;
			}
			if (nid == NetworkManager.Instance.NID)
			{
				return 0;
			}
			return nid;
		}
		if ((NetworkManager.Instance.IsPVPEnabled || (!NetworkManager.Instance.IsPVPEnabled && NetworkManager.Instance.IsMultiplayerEnabled)) && nid == 0)
		{
			return NetworkManager.Instance.NID;
		}
		if (nid == NetworkManager.Instance.NID)
		{
			return 0;
		}
		return nid;
	}

	public void ManaFullHandle(bool isFull)
	{
		if (isFull)
		{
			_energyFull.Hide(false);
			if (!_energyFull.IsAnimating())
			{
				_energyFull.PlayAnim(0);
			}
		}
		else
		{
			_energyFull.Hide(true);
			_energyFull.StopAnim();
		}
	}
}
