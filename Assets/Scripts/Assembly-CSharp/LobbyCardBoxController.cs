using System.Collections;
using EW2;
using UnityEngine;

public class LobbyCardBoxController : MonoBehaviour
{
	public SpriteText _lobbyCardName;

	public SpriteText _playersOnlineCount;

	public PackedSprite _waitingIcon;

	public SpriteText _waitingText;

	public UIButton _matchButton;

	private EW2.LobbyInfo _lobbyInfo;

	private bool _isMatching;

	private string _lobbyID;

	private bool _needLocked;

	public bool IsMatching
	{
		get
		{
			return _isMatching;
		}
	}

	public string LobbyID
	{
		get
		{
			return _lobbyID;
		}
	}

	private void Start()
	{
		_matchButton.scriptWithMethodToInvoke = this;
		_isMatching = false;
		_waitingText.Text = LanguageTextManager.GetString("IDS_PVP_SEARCHING");
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		EW2U4Xf.Rotate(_waitingIcon.transform, Vector3.back, Glu.EngineCompat.EW2FrameRate.Step(5f)); // CD-033: 5 deg per shipped frame
	}

	public void Init(EW2.LobbyInfo info)
	{
		_matchButton.Text = LanguageTextManager.GetString("IDS_BUTTON_MATCH");
		_matchButton.scriptWithMethodToInvoke = this;
		_matchButton.methodToInvoke = "Match";
		_isMatching = false;
		_lobbyInfo = info;
		_lobbyCardName.Text = LanguageTextManager.GetString(info._lobbyNameIDS);
		_lobbyID = info._lobbyID;
		_playersOnlineCount.Hide(true);
		_waitingText.Hide(true);
		_waitingIcon.Hide(true);
		_matchButton.Hide(false);
		bool flag = false;
		if ("dungeon_05" == GameManager.Instance.SelectedTowerId || "dungeon_05_h" == GameManager.Instance.SelectedTowerId)
		{
			flag = true;
		}
		if (flag)
		{
			int index = BossRushManager.Instance.getIndex(info._levelIdArr[0]);
			if (BossRushManager.Instance.getRemainTimes(index) == 0)
			{
				_needLocked = true;
				_matchButton.SetControlState(UIButton.CONTROL_STATE.DISABLED);
			}
		}
		bool flag2 = true;
		for (int i = 0; i < info._levelIdArr.Length; i++)
		{
			LevelData level_data = null;
			if (!GameManager.Instance.ResolveLevelData(info._levelIdArr[i], out level_data))
			{
				break;
			}
			if (!GameManager.Instance.PlayerProfile.IsLevelUnLocked(level_data._levelId))
			{
				flag2 = false;
				break;
			}
		}
		if (!flag2)
		{
			_matchButton.SetControlState(UIButton.CONTROL_STATE.DISABLED);
		}
		else if (!_needLocked)
		{
			_matchButton.SetControlState(UIButton.CONTROL_STATE.NORMAL);
		}
		_playersOnlineCount.Text = string.Format(LanguageTextManager.GetString("IDS_PLAYERS_ONLINE"), 0);
	}

	public void ClearLobbyInfo()
	{
		_lobbyInfo = null;
		_lobbyCardName.Text = string.Empty;
		_playersOnlineCount.Hide(true);
		_waitingText.Hide(true);
		_waitingIcon.Hide(true);
		_matchButton.Hide(true);
	}

	private void Match()
	{
		HomeUIController.Instance.isShowingMatchPlayerCancel = true;
		if ("dungeon_05" == GameManager.Instance.SelectedTowerId || "dungeon_05_h" == GameManager.Instance.SelectedTowerId)
		{
			for (int i = 0; i < _lobbyInfo._levelIdArr.Length; i++)
			{
				int index = BossRushManager.Instance.getIndex(_lobbyInfo._levelIdArr[i]);
				bool isHc = false;
				int reward = BossRushManager.Instance.getReward(out isHc, index);
				if (isHc && GameManager.Instance.checkIsHCWillFull(reward))
				{
					return;
				}
			}
		}
		PluginManager.Instance.trackPVEMatchMakingRules("Match_Attempt");
		_isMatching = true;
		LobbyController.Instance.StartMatching(_lobbyInfo);
		_matchButton.Text = LanguageTextManager.GetString("IDS_AS_CANCEL_TITLE");
		_matchButton.methodToInvoke = "Cancel";
		_waitingText.Hide(false);
		_waitingIcon.Hide(false);
		_playersOnlineCount.Hide(true);
		StartCoroutine(CoolDownMatch(5, true));
	}

	private void Cancel()
	{
		if (PGSNetworkManager.UsingPGS && (bool)PGSNetworkManager.Instance)
		{
			PGSNetworkManager.Instance.ResetRoom();
		}
		PluginManager.Instance.trackPVEMatchMakingRules("Match_Cancel");
		_isMatching = false;
		_matchButton.methodToInvoke = "Match";
		LobbyController.Instance.StopMatching();
		_waitingText.Hide(true);
		_playersOnlineCount.Hide(true);
		StartCoroutine(CoolDownMatch(10, false));
		HomeUIController.Instance.isShowingMatchPlayerCancel = false;
	}

	private IEnumerator CoolDownMatch(int seconds, bool isMatch)
	{
		yield return new EW2U4WaitForSeconds(seconds); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (isMatch)
		{
			_matchButton.SetControlState(UIButton.CONTROL_STATE.NORMAL);
			yield break;
		}
		_matchButton.Text = LanguageTextManager.GetString("IDS_BUTTON_MATCH");
		_waitingIcon.Hide(true);
		LobbyController.Instance.Show();
	}
}
