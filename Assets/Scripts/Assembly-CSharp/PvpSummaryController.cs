using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PvpSummaryController : MonoBehaviour
{
	public UIPanel _pnl_this;

	public List<UIPanel> pnls = new List<UIPanel>();

	public SpriteText _txt_title;

	public SpriteText _txt_resultP1;

	public SpriteText _txt_resultP2;

	public SpriteText _txt_resultScoreP1;

	public SpriteText _txt_resultScoreP2;

	public SpriteText _txt_resultChangeScoreP1;

	public SpriteText _txt_resultChangeScoreP2;

	public SpriteText _txt_resultPowerP1;

	public SpriteText _txt_resultPowerP2;

	public SpriteText _txt_idP1;

	public SpriteText _txt_idP2;

	public SpriteText _txt_nicknameP1;

	public SpriteText _txt_nicknameP2;

	public SpriteText _txt_moneyP1;

	public SpriteText _txt_moneyP2;

	public SpriteText _txt_streakCountP1;

	public SpriteText _txt_streakCountP2;

	public SpriteText _txt_streakBonusP1;

	public SpriteText _txt_streakBonusP2;

	public SpriteText _tipsText;

	public SpriteText _lbl_resultScoreP1;

	public SpriteText _lbl_resultScoreP2;

	public SpriteText _lbl_resultScoreChangeP1;

	public SpriteText _lbl_resultScoreChangeP2;

	public SpriteText _lbl_resultPowerP1;

	public SpriteText _lbl_resultPowerP2;

	public SpriteText _lbl_resultStreakBonusP1;

	public SpriteText _lbl_resultStreakBonusP2;

	public PackedSprite _pckSpr_bonusBoxP1;

	public PackedSprite _pckSpr_bonusBoxP2;

	public PackedSprite _pckSpr_resultWinBGP1;

	public PackedSprite _pckSpr_resultWinBGP2;

	public PackedSprite _pckSpr_resultLoseBGP1;

	public PackedSprite _pckSpr_resultLoseBGP2;

	public PackedSprite _pckSpr_resultDrawBGP1;

	public PackedSprite _pckSpr_resultDrawBGP2;

	public PackedSprite _waitingIcon;

	public UIButton _btn_left;

	public float[] intervals;

	public GameObject _gcAlias;

	public GameObject _gcAlias2;

	public GCUI _gcName1;

	public GCUI _gcName2;

	public ParticleSystem _parSys_bonusFlashP1;

	public ParticleSystem _parSys_bonusFlashP2;

	private int _bonusMoneyP1;

	private int _bonusMoneyP2;

	private string _resultP1 = string.Empty;

	private string _resultP2 = string.Empty;

	private int _resultScoreP1;

	private int _resultOrgnScoreP1;

	private int _resultOrgnScoreP2;

	private int _resultScoreP2;

	private int _resultPowerP1;

	private int _resultPowerP2;

	private int _resultRankP1;

	private int _resultRankP2;

	private float _resultRateP1;

	private float _resultRateP2;

	private int _resultStreakP1;

	private int _resultStreakP2;

	private int _resultStreakBonusP1;

	private int _resultStreakBonusP2;

	private int _totalScore;

	public Color colorResultTextWin;

	public Color colorResultTextLose;

	public Color colorResultTextDraw;

	private bool _isShowingVictory;

	private bool _allStageCleared;

	private bool _isShowing;

	private static PvpSummaryController _instance;

	private HandControl _handControl;

	public string pnlName_result;

	public string pnlName_scoreChange;

	public string pnlName_streakScoreChange;

	public string pnlName_bonus1;

	public string pnlName_bonus2;

	public string pnlName_boxAnim;

	public float interval_boxAnim;

	public int scoreDelta = 1;

	public float scoreChangeInterval = 0.05f;

	public float scoreVacilateOffset = 1f;

	public Color scoreColorIncrease = Color.green;

	public Color scoreColorDecrease = Color.red;

	private bool finishApplyChange;

	public bool IsShowing
	{
		get
		{
			return _isShowing;
		}
	}

	public static PvpSummaryController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
		_handControl = GetComponent<HandControl>();
	}

	private void Start()
	{
		_txt_title.Text = LanguageTextManager.GetString("IDS_PVPSUMMTITLE");
		_tipsText.Text = string.Empty;
		_btn_left.Text = LanguageTextManager.GetString("IDS_PVPSUMMRETURN");
		_btn_left.scriptWithMethodToInvoke = this;
		_btn_left.methodToInvoke = "OnBtnClicked_LeftButton";
	}

	private void Update()
	{
		EW2U4Xf.Rotate(_waitingIcon.transform, Vector3.back, Glu.EngineCompat.EW2FrameRate.Step(5f)); // CD-033: 5 deg per shipped frame
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && _isShowingVictory)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && _isShowingVictory)
#endif
		{
			GoBack();
		}
	}

	public void OnBtnClicked_LeftButton()
	{
		GoBack();
	}

	public void GoBack()
	{
		Hide();
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			CombatController.Instance.BackToGCLobby();
		}
		else if (NetworkManager.Instance.IsPVPEnabled)
		{
			_isShowingVictory = false;
			if (PvPManager.Instance.IsPractice)
			{
				CombatController.Instance.BackToPracticeLobby();
			}
			else
			{
				CombatController.Instance.BackToPvpLobby();
			}
		}
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.Reset();
		}
	}

	public void ShowVictory()
	{
		_pnl_this.AddTempTransitionDelegate(AfterBringIn);
		SetupVictory();
		_isShowing = true;
		if (CombatController.Instance._pauseWindow.IsShowing())
		{
			CombatController.Instance._pauseWindow.MoveOut();
		}
		_pnl_this.BringIn();
		NetworkManager.Instance.IsShowDisconnectMsg = false;
		NetworkManager.Instance.IsMultiplayerEnabled = false;
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
	}

	public void Hide()
	{
		_isShowing = false;
		StopAllCoroutines();
		_pnl_this.Dismiss();
	}

	public void SetupVictory()
	{
		SetButtonState(false);
		foreach (UIPanel pnl in pnls)
		{
			pnl.Dismiss();
		}
		_pckSpr_resultWinBGP1.gameObject.SetActive(false);
		_pckSpr_resultWinBGP2.gameObject.SetActive(false);
		_pckSpr_resultLoseBGP1.gameObject.SetActive(false);
		_pckSpr_resultLoseBGP2.gameObject.SetActive(false);
		_pckSpr_resultDrawBGP1.gameObject.SetActive(false);
		_pckSpr_resultDrawBGP2.gameObject.SetActive(false);
		_pckSpr_bonusBoxP1.Hide(true);
		_pckSpr_bonusBoxP2.Hide(true);
		_pckSpr_bonusBoxP1.StopAnim();
		_pckSpr_bonusBoxP2.StopAnim();
		_txt_moneyP1.Text = LanguageTextManager.GetString("IDS_PVPSUMMNOTAVAILABLE");
		_txt_moneyP2.Text = LanguageTextManager.GetString("IDS_PVPSUMMNOTAVAILABLE");
		_lbl_resultScoreP1.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLRANKSCORE");
		_lbl_resultScoreP2.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLRANKSCORE");
		_lbl_resultScoreChangeP1.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLRANKSCORECHANGE");
		_lbl_resultScoreChangeP2.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLRANKSCORECHANGE");
		_lbl_resultPowerP1.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLPOWERSCORE");
		_lbl_resultPowerP2.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLPOWERSCORE");
		_lbl_resultStreakBonusP1.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLSTREAKBONUS");
		_lbl_resultStreakBonusP2.Text = LanguageTextManager.GetString("IDS_PVPSUMMLBLSTREAKBONUS");
		_txt_resultP1.Text = string.Empty;
		_txt_resultP2.Text = string.Empty;
		_txt_resultScoreP1.Text = string.Empty;
		_txt_resultScoreP2.Text = string.Empty;
		_txt_resultChangeScoreP1.Text = string.Empty;
		_txt_resultChangeScoreP2.Text = string.Empty;
		_txt_resultPowerP1.Text = string.Empty;
		_txt_resultPowerP2.Text = string.Empty;
		_txt_idP1.Text = string.Empty;
		_txt_idP2.Text = string.Empty;
		_txt_nicknameP1.Text = string.Empty;
		_txt_nicknameP2.Text = string.Empty;
		_txt_streakBonusP1.Text = string.Empty;
		_txt_streakBonusP2.Text = string.Empty;
		_txt_streakCountP1.Text = string.Empty;
		_txt_streakCountP2.Text = string.Empty;
		_tipsText.Text = LanguageTextManager.GetString("IDS_PVPSUMMBATTLEFINISHED");
		ResetGCName();
		_resultScoreP1 = PvPManager.Instance.RankScore;
		_resultOrgnScoreP1 = PvPManager.Instance.orgnScore;
		_resultPowerP1 = PvPManager.Instance.PowerScore;
		_resultP1 = PvPManager.Instance.MatchReultString;
		_bonusMoneyP1 = PvPManager.Instance.scBonus;
		_resultStreakBonusP1 = PvPManager.Instance.SelfStreakBonus;
		_resultStreakP1 = GameManager.Instance.PlayerProfile.PvPWinningStreak;
		_resultOrgnScoreP2 = PvPManager.Instance.OtherOrgnScore;
		_resultScoreP2 = PvPManager.Instance.OtherRankScore;
		_resultPowerP2 = PvPManager.Instance.OtherPowerScore;
		_bonusMoneyP2 = PvPManager.Instance.otherScBonus;
		_resultStreakBonusP2 = PvPManager.Instance.OtherStreakBonus;
		_resultStreakP2 = PvPManager.Instance.OtherWinningStreak;
		if (CombatController.Instance.PlayerController._NID == 0)
		{
			_txt_idP1.Text = "1P";
			_txt_idP2.Text = "2P";
		}
		else
		{
			_txt_idP1.Text = "2P";
			_txt_idP2.Text = "1P";
		}
		if (_resultP1 == "win")
		{
			_resultP1 = LanguageTextManager.GetString("IDS_PVPSUMMWIN");
			_resultP2 = LanguageTextManager.GetString("IDS_PVPSUMMLOSE");
			_pckSpr_resultWinBGP1.gameObject.SetActive(true);
			_pckSpr_resultLoseBGP2.gameObject.SetActive(true);
			_txt_resultP1.Color = colorResultTextWin;
			_txt_resultP2.Color = colorResultTextLose;
			if (_resultStreakP1 > 1)
			{
				_txt_streakCountP1.Hide(false);
			}
			else
			{
				_txt_streakCountP1.Hide(true);
			}
			_txt_streakCountP2.Hide(true);
		}
		else if (_resultP1 == "lose")
		{
			_resultP1 = LanguageTextManager.GetString("IDS_PVPSUMMLOSE");
			_resultP2 = LanguageTextManager.GetString("IDS_PVPSUMMWIN");
			_pckSpr_resultWinBGP2.gameObject.SetActive(true);
			_pckSpr_resultLoseBGP1.gameObject.SetActive(true);
			_txt_resultP1.Color = colorResultTextLose;
			_txt_resultP2.Color = colorResultTextWin;
			_txt_streakCountP1.Hide(true);
			if (_resultStreakP2 > 1)
			{
				_txt_streakCountP2.Hide(false);
			}
			else
			{
				_txt_streakCountP2.Hide(true);
			}
		}
		else
		{
			_resultP1 = LanguageTextManager.GetString("IDS_PVPSUMMDRAW");
			_resultP2 = LanguageTextManager.GetString("IDS_PVPSUMMDRAW");
			_pckSpr_resultLoseBGP1.gameObject.SetActive(true);
			_pckSpr_resultLoseBGP2.gameObject.SetActive(true);
			_txt_resultP1.Color = colorResultTextDraw;
			_txt_resultP2.Color = colorResultTextDraw;
			_txt_streakCountP1.Hide(true);
			_txt_streakCountP2.Hide(true);
		}
		_txt_resultP1.Text += _resultP1;
		_txt_resultP2.Text += _resultP2;
		_txt_resultScoreP1.Text += _resultOrgnScoreP1;
		_txt_resultScoreP2.Text += _resultOrgnScoreP2;
		int num = _resultScoreP1 - _resultOrgnScoreP1 - _resultStreakBonusP1;
		int num2 = _resultScoreP2 - _resultOrgnScoreP2 - _resultStreakBonusP2;
		SpriteText txt_resultChangeScoreP = _txt_resultChangeScoreP1;
		txt_resultChangeScoreP.Text = txt_resultChangeScoreP.Text + ((num < 0) ? "-" : "+") + Mathf.Abs(num);
		SpriteText txt_resultChangeScoreP2 = _txt_resultChangeScoreP2;
		txt_resultChangeScoreP2.Text = txt_resultChangeScoreP2.Text + ((num2 < 0) ? "-" : "+") + Mathf.Abs(num2);
		_txt_resultPowerP1.Text += _resultPowerP1;
		_txt_resultPowerP2.Text += _resultPowerP2;
		_txt_moneyP1.Text = LanguageTextManager.GetString("IDS_BONUS") + _bonusMoneyP1;
		_txt_moneyP2.Text = LanguageTextManager.GetString("IDS_BONUS") + _bonusMoneyP2;
		_txt_streakBonusP1.Text = _resultStreakBonusP1.ToString();
		_txt_streakBonusP2.Text = _resultStreakBonusP2.ToString();
		_txt_streakCountP1.Text = string.Format(LanguageTextManager.GetString("IDS_PVPSTREAKCOUNT"), _resultStreakP1) + "(+" + _resultStreakBonusP1 + ")";
		_txt_streakCountP2.Text = string.Format(LanguageTextManager.GetString("IDS_PVPSTREAKCOUNT"), _resultStreakP2) + "(+" + _resultStreakBonusP2 + ")";
		if (PvPManager.Instance.IsPractice)
		{
			_txt_resultScoreP1.gameObject.SetActive(false);
			_txt_resultScoreP2.gameObject.SetActive(false);
			_txt_resultChangeScoreP1.gameObject.SetActive(false);
			_txt_resultChangeScoreP2.gameObject.SetActive(false);
			_lbl_resultScoreP1.gameObject.SetActive(false);
			_lbl_resultScoreP2.gameObject.SetActive(false);
			_lbl_resultScoreChangeP1.gameObject.SetActive(false);
			_lbl_resultScoreChangeP2.gameObject.SetActive(false);
			_txt_streakCountP1.gameObject.SetActive(false);
			_txt_streakCountP2.gameObject.SetActive(false);
			_txt_streakBonusP1.gameObject.SetActive(false);
			_txt_streakBonusP2.gameObject.SetActive(false);
			_lbl_resultStreakBonusP1.gameObject.SetActive(false);
			_lbl_resultStreakBonusP2.gameObject.SetActive(false);
		}
	}

	public void AfterBringIn(UIPanelBase panel, EZTransition transition)
	{
		StartCoroutine(StartSummaryAni());
	}

	public void SetButtonState(bool show)
	{
		_btn_left.Hide(!show);
		if (NetworkManager.Instance._isServer)
		{
			_waitingIcon.Hide(true);
			_tipsText.Text = string.Empty;
		}
		else
		{
			_waitingIcon.Hide(!show);
			_tipsText.Text = LanguageTextManager.GetString("IDS_MULTI_WAIT_HOST");
		}
		if (_allStageCleared)
		{
			_waitingIcon.Hide(true);
			_tipsText.Text = LanguageTextManager.GetString("IDS_ALL_LEVEL_CLEARED");
		}
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			_waitingIcon.Hide(true);
			_tipsText.Text = LanguageTextManager.GetString("IDS_PVPSUMMBATTLEFINISHED");
		}
	}

	private IEnumerator StartSummaryAni()
	{
		SoundManager.Instance.PlaySoundEffect("ui_summary_victory");
		for (int i = 0; i < pnls.Count; i++)
		{
			if (pnls[i].gameObject.name == pnlName_result)
			{
				SoundManager.Instance.PlaySoundEffect("ui_summary_rank");
			}
			else if (pnls[i].gameObject.name == pnlName_bonus1)
			{
				SoundManager.Instance.PlaySoundEffect("ui_summary_bonus");
				_txt_moneyP1.Hide(true);
				_txt_moneyP2.Hide(true);
			}
			pnls[i].BringIn();
			if (pnls[i].gameObject.name == pnlName_scoreChange || pnls[i].gameObject.name == pnlName_streakScoreChange)
			{
				yield return new EW2U4WaitForSeconds(0.5f); // CD-041: Unity 4.2.1 WaitForSeconds frame
				if (pnls[i].gameObject.name == pnlName_scoreChange)
				{
					StartCoroutine(ApplyChangeToRankScore(false));
				}
				else
				{
					StartCoroutine(ApplyChangeToRankScore(true));
				}
				while (!finishApplyChange)
				{
					yield return null;
				}
			}
			else if (pnls[i].gameObject.name == pnlName_bonus2)
			{
				StartBonusOpenAni();
				yield return new EW2U4WaitForSeconds(interval_boxAnim); // CD-041: Unity 4.2.1 WaitForSeconds frame
				_txt_moneyP1.Hide(false);
				_txt_moneyP2.Hide(false);
			}
			yield return new EW2U4WaitForSeconds(intervals[i]); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		CombatController.Instance.AlertAddItemToInventory();
		SetButtonState(true);
		IntentionManager.Instance.isCombatFinish = true;
		IntentionManager.Instance.onExitCombat();
		_isShowingVictory = true;
		if ((bool)MultiplayerPacketManager.Instance)
		{
			MultiplayerPacketManager.Instance.Reset();
		}
	}

	private IEnumerator ApplyChangeToRankScore(bool streak)
	{
		finishApplyChange = false;
		if (PvPManager.Instance.IsPractice)
		{
			yield return null;
			finishApplyChange = true;
		}
		int orgnScoreP1;
		int orgnScoreP2;
		int finalScoreP1;
		int finalScoreP2;
		if (!streak)
		{
			orgnScoreP1 = _resultOrgnScoreP1;
			orgnScoreP2 = _resultOrgnScoreP2;
			finalScoreP1 = _resultScoreP1 - _resultStreakBonusP1;
			finalScoreP2 = _resultScoreP2 - _resultStreakBonusP2;
		}
		else
		{
			orgnScoreP1 = _resultScoreP1 - _resultStreakBonusP1;
			orgnScoreP2 = _resultScoreP2 - _resultStreakBonusP2;
			finalScoreP1 = _resultScoreP1;
			finalScoreP2 = _resultScoreP2;
		}
		bool finishP1 = false;
		bool finishP2 = false;
		Color beforeColor = _txt_resultScoreP1.Color;
		Vector3 beforeResultScorePosP1 = _txt_resultScoreP1.transform.position;
		Vector3 beforeResultScorePosP2 = _txt_resultScoreP2.transform.position;
		int dir = 1;
		bool ScoreIncreaseP1 = false;
		bool ScoreIncreaseP2 = false;
		ScoreIncreaseP1 = ((orgnScoreP1 < finalScoreP1) ? true : false);
		ScoreIncreaseP2 = ((orgnScoreP2 < finalScoreP2) ? true : false);
		while (!finishApplyChange)
		{
			if (ScoreIncreaseP1)
			{
				if (orgnScoreP1 < finalScoreP1 && !finishP1)
				{
					orgnScoreP1 += scoreDelta;
					_txt_resultScoreP1.SetColor(scoreColorIncrease);
					_txt_resultScoreP1.transform.position = new Vector3(_txt_resultScoreP1.transform.position.x, _txt_resultScoreP1.transform.position.y + scoreVacilateOffset * (float)dir, _txt_resultScoreP1.transform.position.z);
					_txt_resultScoreP1.Text = orgnScoreP1.ToString();
				}
				else
				{
					finishP1 = true;
					_txt_resultScoreP1.Text = finalScoreP1.ToString();
					_txt_resultScoreP1.SetColor(beforeColor);
					_txt_resultScoreP1.transform.position = new Vector3(beforeResultScorePosP1.x, beforeResultScorePosP1.y, beforeResultScorePosP1.z);
				}
			}
			else if (orgnScoreP1 > finalScoreP1 && !finishP1)
			{
				orgnScoreP1 -= scoreDelta;
				_txt_resultScoreP1.SetColor(scoreColorDecrease);
				_txt_resultScoreP1.transform.position = new Vector3(_txt_resultScoreP1.transform.position.x, _txt_resultScoreP1.transform.position.y + scoreVacilateOffset * (float)dir, _txt_resultScoreP1.transform.position.z);
				_txt_resultScoreP1.Text = orgnScoreP1.ToString();
			}
			else
			{
				finishP1 = true;
				_txt_resultScoreP1.Text = finalScoreP1.ToString();
				_txt_resultScoreP1.SetColor(beforeColor);
				_txt_resultScoreP1.transform.position = new Vector3(beforeResultScorePosP1.x, beforeResultScorePosP1.y, beforeResultScorePosP1.z);
			}
			if (ScoreIncreaseP2)
			{
				if (orgnScoreP2 < finalScoreP2 && !finishP2)
				{
					orgnScoreP2 += scoreDelta;
					_txt_resultScoreP2.SetColor(scoreColorIncrease);
					_txt_resultScoreP2.transform.position = new Vector3(_txt_resultScoreP2.transform.position.x, _txt_resultScoreP2.transform.position.y + scoreVacilateOffset * (float)dir, _txt_resultScoreP2.transform.position.z);
					_txt_resultScoreP2.Text = orgnScoreP2.ToString();
				}
				else
				{
					finishP2 = true;
					_txt_resultScoreP2.Text = finalScoreP2.ToString();
					_txt_resultScoreP2.SetColor(beforeColor);
					_txt_resultScoreP2.transform.position = new Vector3(beforeResultScorePosP2.x, beforeResultScorePosP2.y, beforeResultScorePosP2.z);
				}
			}
			else if (orgnScoreP2 > finalScoreP2 && !finishP2)
			{
				orgnScoreP2 -= scoreDelta;
				_txt_resultScoreP2.SetColor(scoreColorDecrease);
				_txt_resultScoreP2.transform.position = new Vector3(_txt_resultScoreP2.transform.position.x, _txt_resultScoreP2.transform.position.y + scoreVacilateOffset * (float)dir, _txt_resultScoreP2.transform.position.z);
				_txt_resultScoreP2.Text = orgnScoreP2.ToString();
			}
			else
			{
				finishP2 = true;
				_txt_resultScoreP2.Text = finalScoreP2.ToString();
				_txt_resultScoreP2.SetColor(beforeColor);
				_txt_resultScoreP2.transform.position = new Vector3(beforeResultScorePosP2.x, beforeResultScorePosP2.y, beforeResultScorePosP2.z);
			}
			if (finishP1 && finishP2)
			{
				finishApplyChange = true;
			}
			dir *= -1;
			yield return new EW2U4WaitForSeconds(scoreChangeInterval); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private void StartBonusOpenAni()
	{
		_pckSpr_bonusBoxP1.Hide(false);
		_pckSpr_bonusBoxP2.Hide(false);
		_pckSpr_bonusBoxP1.PlayAnim(0);
		_pckSpr_bonusBoxP2.PlayAnim(0);
		Glu.EngineCompat.EW2U4Shuriken.Play(_parSys_bonusFlashP1); // PORT (CD-063): Unity 4.2.1 Shuriken rules
		Glu.EngineCompat.EW2U4Shuriken.Play(_parSys_bonusFlashP2); // PORT (CD-063): Unity 4.2.1 Shuriken rules
	}

	private void ResetGCName()
	{
		Texture texture = _gcAlias.GetComponent<Renderer>().sharedMaterial.GetTexture("_MainTex");
		if (texture != null)
		{
			Object.Destroy(texture);
			texture = null;
		}
		texture = _gcAlias2.GetComponent<Renderer>().sharedMaterial.GetTexture("_MainTex");
		if (texture != null)
		{
			Object.Destroy(texture);
			texture = null;
		}
	}
}
