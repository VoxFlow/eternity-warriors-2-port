using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PvPRewardListController : MonoBehaviour
{
	public HandControl handCtrl;

	public UIButton _dailyRewardBtn;

	public UIButton _totalTimeRewardBtn;

	public SpriteText _dailyRewardNumber;

	public SpriteText _dailyRewardProcess;

	public UIProgressBar _processBar;

	public SpriteText _totalNum;

	public SpriteText _nextNumber;

	public SpriteText _totalRewardNum;

	public SpriteText _nextRewardNum;

	public GameObject _nextObj;

	public UIButton _back;

	public UIPanel _panel;

	private bool waitAFrame;

	private static PvPRewardListController _instance;

	public static PvPRewardListController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_dailyRewardBtn.scriptWithMethodToInvoke = this;
		_totalTimeRewardBtn.scriptWithMethodToInvoke = this;
		_dailyRewardBtn.methodToInvoke = "getDailyReward";
		_totalTimeRewardBtn.methodToInvoke = "getTotalTimeReward";
		_back.scriptWithMethodToInvoke = this;
		_back.methodToInvoke = "hide";
	}

	private void Start()
	{
	}

	private void Update()
	{
		if ((bool)HomeUIController.Instance)
		{
			if (waitAFrame)
			{
				waitAFrame = false;
				HomeUIController.Instance.isShowingRewards = false;
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetKeyUp(KeyCode.Escape) && HomeUIController.Instance.isShowingRewards)
#else
			if (EW2Keys.GetKeyUp(KeyCode.Escape) && HomeUIController.Instance.isShowingRewards)
#endif
			{
				hide();
			}
		}
	}

	private void getDailyReward()
	{
		GameManager.Instance.PlayerProfile.HasGetPvPDailyReward = true;
		GWalletHelper.AddCurrency(PvPManager.Instance.DailyReward, "CREDIT_IN_GAME_AWARD", "PvP Daily Reward");
		GameManager.Instance.Save();
		PopupManager.Instance.ShowHcScPopup(PvPManager.Instance.DailyReward, 0, _dailyRewardBtn.transform.position);
		_dailyRewardBtn.controlIsEnabled = false;
		PluginManager.Instance.trackGainHc("HC_GAME", PvPManager.Instance.DailyReward);
		PluginManager.Instance.trackPvPDailyReward(PvPManager.Instance.DailyReward, false);
		PvPUIController.Instance._rewardSign.Hide(!_totalTimeRewardBtn.controlIsEnabled);
	}

	private void getTotalTimeReward()
	{
		HttpManager.Instance.requestPvPTimesReward();
		PopupManager.Instance.ShowTextPopup(LanguageTextManager.GetString("IDS_PVP_CONNECTING"));
	}

	public void onGetPvPTimeReward(bool isOk)
	{
		PopupManager.Instance.Close();
		if (isOk)
		{
			GWalletHelper.AddCurrency(PvPManager.Instance.CurrentPvPTimesReward, "CREDIT_IN_GAME_AWARD", "PvP Time Reward");
			GameManager.Instance.PlayerProfile.HasGetPvPTimeReward = true;
			GameManager.Instance.Save();
			PopupManager.Instance.ShowHcScPopup(PvPManager.Instance.CurrentPvPTimesReward, 0, _totalTimeRewardBtn.transform.position);
			PluginManager.Instance.trackGainHc("HC_GAME", PvPManager.Instance.CurrentPvPTimesReward);
			PluginManager.Instance.trackPvPDailyReward(PvPManager.Instance.CurrentPvPTimesReward, true);
		}
		setup();
	}

	public void show()
	{
		if ((bool)HomeUIController.Instance)
		{
			HomeUIController.Instance.isShowingRewards = true;
		}
		HomeStatesBarController.Instance.Show(false);
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		_panel.BringIn();
	}

	public void hide()
	{
		waitAFrame = true;
		PvPUIController.Instance.show();
		HomeStatesBarController.Instance.Show(true);
		_panel.Dismiss();
	}

	public void reset()
	{
		_dailyRewardBtn.controlIsEnabled = false;
		_totalTimeRewardBtn.controlIsEnabled = false;
		_dailyRewardNumber.Text = PvPManager.Instance.DailyReward + string.Empty;
		_nextObj.SetActive(true);
	}

	public void setup()
	{
		reset();
		int num = ((GameManager.Instance.PlayerProfile.DailyPvPTime <= PvPManager.Instance.DailyRewardTimes) ? GameManager.Instance.PlayerProfile.DailyPvPTime : PvPManager.Instance.DailyRewardTimes);
		int dailyRewardTimes = PvPManager.Instance.DailyRewardTimes;
		_dailyRewardProcess.Text = num + "/" + dailyRewardTimes;
		_processBar.Value = (float)num / (float)dailyRewardTimes;
		if (!GameManager.Instance.PlayerProfile.HasGetPvPDailyReward)
		{
			if (num >= dailyRewardTimes)
			{
				_dailyRewardBtn.controlIsEnabled = true;
			}
			else
			{
				_dailyRewardBtn.controlIsEnabled = false;
			}
		}
		_totalRewardNum.Text = PvPManager.Instance.CurrentPvPTimesReward + string.Empty;
		_totalNum.Text = PvPManager.Instance.PvPTimes + string.Empty;
		if (PvPManager.Instance.CurrentPvPTimesReward == 0)
		{
			_totalTimeRewardBtn.controlIsEnabled = false;
		}
		else if (!GameManager.Instance.PlayerProfile.HasGetPvPTimeReward)
		{
			_totalTimeRewardBtn.controlIsEnabled = true;
		}
		else
		{
			_totalTimeRewardBtn.controlIsEnabled = false;
		}
		if (PvPManager.Instance.NextPvPTimesReward > 0)
		{
			_nextRewardNum.Text = PvPManager.Instance.NextPvPTimesReward + string.Empty;
			_nextNumber.Text = PvPManager.Instance.NextPvPTimeLevel + string.Empty;
		}
		else
		{
			_nextObj.SetActive(false);
		}
		PvPUIController.Instance._rewardSign.Hide(!_dailyRewardBtn.controlIsEnabled && !_totalTimeRewardBtn.controlIsEnabled);
	}
}
