using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class GameCenterMultiplayerEventListener : MonoBehaviour
{
	private const string HOST_MODE = "HostMode";

	private const string CLIENT_MODE = "ClientMode";

	private const string NORMAL_MODE = "NormalMode";

	private const string PVP_MODE = "PvPMode";

	private bool wasReceivedRemotedModeMessage;

	private void Start()
	{
		GameCenterMultiplayerManager.matchmakerCancelled += matchmakerCancelled;
		GameCenterMultiplayerManager.matchmakerFoundMatch += matchmakerFoundMatch;
		GameCenterMultiplayerManager.matchmakerFailedEvent += matchmakerFailedEvent;
		GameCenterMultiplayerManager.friendRequestControllerFinished += friendRequestControllerFinished;
		GameCenterMultiplayerManager.playerConnected += playerConnected;
		GameCenterMultiplayerManager.playerDisconnected += playerDisconnected;
		GameCenterMultiplayerManager.playerConnectionFailed += playerConnectionFailed;
		GameCenterMultiplayerManager.inviteRequestWasReceived += inviteRequestWasReceived;
		GameCenterMultiplayerManager.playerBeganSpeaking += playerBeganSpeaking;
		GameCenterMultiplayerManager.playerStoppedSpeaking += playerStoppedSpeaking;
		GameCenterMultiplayerManager.findMatchFailed += findMatchFailed;
		GameCenterMultiplayerManager.findMatchFinished += findMatchFinished;
		GameCenterMultiplayerManager.addPlayersToMatchFailed += addPlayersToMatchFailed;
		GameCenterMultiplayerManager.findActivityFailed += findActivityFailed;
		GameCenterMultiplayerManager.findActivityFinished += findActivityFinished;
		GameCenterMultiplayerManager.findActivityForGroupFailed += findActivityForGroupFailed;
		GameCenterMultiplayerManager.findActivityForGroupFinished += findActivityForGroupFinished;
		GameCenterMultiplayerManager.retrieveMatchesBestScoresFailed += retrieveMatchesBestScoresFailed;
		GameCenterMultiplayerManager.retrieveMathesBestScoresFinished += retrieveMatchesBestScoresFinished;
		GCReceiver.wasReceivedRawBytes += wasReceivedRawBytes;
		GCReceiver.wasReceivedRoomName += wasReceivedRoomName;
		GCReceiver.wasReceivedSwitchToHost += wasReceivedSwitchToHost;
		GCReceiver.wasReceivedHostStatusIDS += wasReceivedHostStatusIDS;
		GCReceiver.wasReceivedHostServerRegion += wasReceivedHostServerRegion;
		GCReceiver.wasReceivedHostLeaveRoom += wasReceivedHostLeaveRoom;
		GCReceiver.wasReceivedRemoteMode += wasReceivedRemoteMode;
		GCReceiver.wasReceivedClientJoinRoomFaild += wasReceivedClientJoinRoomFaild;
		EW2U4DontDestroy.Apply(base.gameObject);
	}

	private void OnDestroy()
	{
	}

	public void matchmakerCancelled()
	{
		Debug.Log("matchmakerCancelled");
		HomeUIController.Instance.GoToHome();
		wasReceivedRemotedModeMessage = false;
	}

	public void playerConnectionFailed(string error)
	{
		Debug.Log("playerConnectionFailed: " + error);
		wasReceivedRemotedModeMessage = false;
	}

	[ContextMenu("inviteRequestWasReceived")]
	public void matchmakerFailedEvent(string error)
	{
		Debug.Log("matchmakerFailedEvent: " + error);
		HomeUIController.Instance.GoToHome();
		wasReceivedRemotedModeMessage = false;
	}

	public void inviteRequestWasReceived()
	{
		Debug.Log("inviteRequestWasReceived");
		if (!(TutorialManager.Instance != null) || (!TutorialManager.Instance.IsTutorialUI && !TutorialManager.Instance.IsTutorialLevel && !TutorialManager.Instance.IsTutorialBlock && !TutorialManager.Instance.IsTutorialSkill && !TutorialManager.Instance.IsTutorialUpgradeFail))
		{
			StartCoroutine(HandleInvite());
		}
	}

	public IEnumerator HandleInvite()
	{
		while (true)
		{
			if (GameManager.Instance != null)
			{
				if (PopupManager.Instance != null)
				{
					break;
				}
				yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			}
			else
			{
				yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			}
		}
		ShowInviteNotification();
	}

	public void ShowInviteNotification()
	{
		string midMessage = LanguageTextManager.GetString("IDS_MULTI_INVITE");
		ButtonConfig buttonConfig = new ButtonConfig();
		buttonConfig._text = LanguageTextManager.GetString("IDS_BUTTON_YES");
		buttonConfig.script = this;
		buttonConfig._method = "showInviteInterface";
		ButtonConfig buttonConfig2 = new ButtonConfig();
		buttonConfig2._text = LanguageTextManager.GetString("IDS_BUTTON_NO");
		buttonConfig2.script = this;
		buttonConfig2._method = "IngoreInvite";
		PopupManager.Instance.ShowPopup(string.Empty, midMessage, string.Empty, string.Empty, null, buttonConfig, null, buttonConfig2, null);
	}

	public void IngoreInvite()
	{
		PopupManager.Instance.Close();
	}

	public void showInviteInterface()
	{
		Debug.Log("showInviteInterface");
		PopupManager.Instance.Close();
		NetworkManager.Instance._isGCHost = false;
		if (CombatController.Instance != null)
		{
			CombatController.Instance._pauseWindow.OnMainMenu();
			TutorialManager.Instance.IsTutorialUI = false;
			TutorialManager.Instance.IsTutorialSkill = false;
			GameManager.Instance.GCInviteState = 1;
		}
		else if (HomeUIController.Instance != null)
		{
			if (PvPUIController.Instance != null && PvPUIController.Instance.IsShowing)
			{
				PvPUIController.Instance.hide(false);
				NetworkManager.Instance.IsPVPEnabled = false;
			}
			HomeUIController.Instance.GoToHome();
			GameManager.Instance.GCInviteState = 2;
		}
		else
		{
			GameManager.Instance.GCInviteState = 3;
		}
		wasReceivedRemotedModeMessage = false;
	}

	private void playerDisconnected(string playerId)
	{
		Debug.Log("playerDisconnected: " + playerId);
		NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		GameCenterMultiplayerBinding.disconnectFromMatch();
		NetworkManager.Instance.PopUpErrorMessage(LanguageTextManager.GetString("IDS_GAMECENTER_CONNECTION_DISCONNECTED"), LanguageTextManager.GetString("IDS_BUTTON_CLOSE"), "OnHandleDisconnected");
		if (HomeUIController.Instance != null)
		{
			HomeUIController.Instance.GoToHome();
		}
		wasReceivedRemotedModeMessage = false;
	}

	private void playerConnected(string playerId)
	{
		Debug.Log("playerConnected: " + playerId);
		if ((bool)ConsoleManager.Instance)
		{
			ConsoleManager.Instance.OutputToConsole("playerConnected playerId = " + playerId, EW_OUTPUT_TYPE.NETWORK);
		}
		SendModeToRemotePlayer();
	}

	private void matchmakerFoundMatch(int count)
	{
		Debug.Log("NetworkManager.Instance._isGCHost = " + NetworkManager.Instance._isGCHost);
		if ((bool)ConsoleManager.Instance)
		{
			ConsoleManager.Instance.OutputToConsole("matchmakerFoundMatch count = " + count, EW_OUTPUT_TYPE.NETWORK);
		}
		Debug.Log("wasReceivedRemotedModeMessage = " + wasReceivedRemotedModeMessage);
		if (wasReceivedRemotedModeMessage)
		{
			wasReceivedRemotedModeMessage = false;
		}
		else
		{
			NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
			NetworkManager.Instance.StartCoroutine("DoCheckingTimeOut", EW2_TimeOutType.MATCHING);
		}
		if (count > 0)
		{
			Debug.Log("myPlayerID = " + GameCenterBinding.playerIdentifier());
			Debug.Log("Haven't got friend playerID yet!");
		}
		else
		{
			SendModeToRemotePlayer();
			Debug.Log("matchmakerFoundMatch with expected player count: " + count);
		}
	}

	private void friendRequestControllerFinished()
	{
		Debug.Log("friendRequestControllerFinished");
	}

	public void playerBeganSpeaking(string playerId)
	{
		Debug.Log("playerBeganSpeaking: " + playerId);
	}

	public void playerStoppedSpeaking(string playerId)
	{
		Debug.Log("playerStoppedSpeaking: " + playerId);
	}

	public void findMatchFailed(string error)
	{
		Debug.Log("findMatchFailed: " + error);
	}

	public void findMatchFinished(int count)
	{
		Debug.Log("findMatchFinished with expected count: " + count);
	}

	public void addPlayersToMatchFailed(string error)
	{
		Debug.Log("addPlayersToMatchFailed: " + error);
	}

	public void findActivityFailed(string error)
	{
		Debug.Log("findActivityFailed: " + error);
	}

	public void findActivityFinished(int count)
	{
		Debug.Log("findActivityFinished with count: " + count);
	}

	public void findActivityForGroupFailed(string error)
	{
		Debug.Log("findActivityForGroupFailed: " + error);
	}

	public void findActivityForGroupFinished(int count)
	{
		Debug.Log("findActivityForGroupFinished with count: " + count);
	}

	public void retrieveMatchesBestScoresFailed(string error)
	{
		Debug.Log("retrieveMatchesBestScoresFailed: " + error);
	}

	private void retrieveMatchesBestScoresFinished(List<GameCenterScore> scores)
	{
		foreach (GameCenterScore score in scores)
		{
			Debug.Log(score);
		}
	}

	private void wasReceivedRawBytes(byte[] bytes)
	{
	}

	private void wasReceivedHostServerRegion(byte[] bytes)
	{
		string text = Encoding.UTF8.GetString(bytes);
		Debug.Log("wasReceivedRawBytes: " + text);
		GameCenterLobbyController.Instance.HostServerAddress = text;
	}

	private void wasReceivedRoomName(byte[] bytes)
	{
		string text = Encoding.UTF8.GetString(bytes);
		Debug.Log("wasReceivedRawBytes: " + text);
		GameCenterLobbyController.Instance.InvitedRoomName = text;
		if (GameCenterLobbyController.Instance.IsAutoJoinEnabled)
		{
			GameCenterLobbyController.Instance.IsAutoJoinEnabled = false;
			GameCenterLobbyController.Instance.Join();
		}
		else
		{
			GameCenterLobbyController.Instance._JoinButton.Hide(false);
		}
	}

	private void wasReceivedSwitchToHost(byte[] bytes)
	{
		NetworkManager.Instance._isGCHost = true;
		GameCenterLobbyController.Instance.OnHostChanged();
	}

	private void wasReceivedHostStatusIDS(byte[] bytes)
	{
		string key = Encoding.UTF8.GetString(bytes);
		GameCenterLobbyController.Instance._hostStatusInfo.Text = LanguageTextManager.GetString(key);
	}

	private void wasReceivedHostLeaveRoom(byte[] bytes)
	{
		GameCenterLobbyController.Instance.IsAutoJoinEnabled = true;
		RoomController.Instance.BackToLobby();
	}

	private void wasReceivedRemoteMode(byte[] bytes)
	{
		if ((bool)ConsoleManager.Instance)
		{
			ConsoleManager.Instance.OutputToConsole("wasReceivedRemoteMode", EW_OUTPUT_TYPE.NETWORK);
		}
		string text = Encoding.UTF8.GetString(bytes);
		Debug.Log("wasReceivedRemoteMode str = " + text);
		string[] array = text.Split(',');
		string text2 = array[0];
		if (GameCenterManager.Instance != null)
		{
			GameCenterManager.Instance.OpponentPlayerLevel = int.Parse(array[1]);
		}
		string text3 = array[2];
		string text4 = array[3];
		Debug.Log("wasReceivedRemoteMode : remoteMode = " + text2);
		Debug.Log("wasReceivedRemoteMode : OpponentPlayerLevel = " + array[1]);
		Debug.Log("wasReceivedMultiplayerMode MultiplayereMode = " + text3);
		Debug.Log("wasReceivedRemoteMode : remotePlayerID = " + text4);
		Debug.Log("wasReceivedRemoteMode : NetworkManager.Instance._isGCHost = " + NetworkManager.Instance._isGCHost);
		if (!NetworkManager.Instance._isGCHost)
		{
			bool flag = text3.Equals("PvPMode");
			NetworkManager.Instance.IsPVPEnabled = flag;
			PvPManager.Instance.IsPractice = flag;
			PvPManager.Instance.IsUsingGameCenter = flag;
			if (flag && PvPManager.Instance.LeftTimes <= 0)
			{
				Debug.Log("wasReceivedRemoteMode : not enough power for pvp");
				GameCenterMultiplayerBinding.disconnectFromMatch();
				NetworkManager.Instance.IsPVPEnabled = false;
				PvPManager.Instance.IsPractice = false;
				PvPManager.Instance.IsUsingGameCenter = false;
				if (PvPUIController.Instance != null)
				{
					PvPUIController.Instance.showAddPowerPopup(true);
				}
				return;
			}
		}
		if (text2.Equals("HostMode") && NetworkManager.Instance._isGCHost)
		{
			decideHostMode(text4);
		}
		NetworkManager.Instance.StopCoroutine("DoCheckingTimeOut");
		StateMessagePopupManager.Instance.Close();
		GameCenterLobbyController.Instance.IsAutoJoinEnabled = true;
		GameCenterMultiplayerBinding.enableVoiceChat(true);
		PhotonNetwork.PhotonServerSettings.ServerAddress = NetworkManager.Instance.GetStoragedServerAddress();
		HomeUIController.Instance.DoToGCLobby();
		wasReceivedRemotedModeMessage = true;
	}

	private void SendModeToRemotePlayer()
	{
		string empty = string.Empty;
		empty = ((!NetworkManager.Instance._isGCHost) ? "ClientMode" : "HostMode");
		empty = empty + "," + GameManager.Instance.PlayerProfile.CurrentLevel;
		empty = empty + "," + ((!NetworkManager.Instance.IsPVPEnabled) ? "NormalMode" : "PvPMode");
		empty = empty + "," + GameCenterBinding.playerIdentifier();
		byte[] bytes = Encoding.UTF8.GetBytes(empty);
		GameCenterMultiplayerBinding.sendRawMessageToAllPeers("GCReceiver", "receivedRemoteMode", bytes, true);
		Debug.Log("SendModeToRemotePlayer remotePlayerID = " + GameCenterMultiplayerBinding.GetFirstMatchPlayId());
		if ((bool)ConsoleManager.Instance)
		{
			ConsoleManager.Instance.OutputToConsole("SendModeToRemotePlayer strData = " + empty, EW_OUTPUT_TYPE.NETWORK);
		}
	}

	private void wasReceivedClientJoinRoomFaild(byte[] bytes)
	{
		if (bytes.Length > 0 && NetworkManager.Instance._isGCHost && NetworkManager.Instance.IsMultiplayerEnabled)
		{
			string text = Encoding.UTF8.GetString(bytes);
			byte[] bytes2 = Encoding.UTF8.GetBytes(PhotonNetwork.room.name);
			GameCenterMultiplayerBinding.sendRawMessageToPeers(new string[1] { text }, "GCReceiver", "receivedRoomName", bytes2, true);
		}
	}

	private void decideHostMode(string remotePlayerID)
	{
		Debug.Log("remote player id hash :" + remotePlayerID.GetHashCode());
		Debug.Log("my id hash :" + GameCenterBinding.playerIdentifier().GetHashCode());
		if (remotePlayerID.GetHashCode() > GameCenterBinding.playerIdentifier().GetHashCode())
		{
			NetworkManager.Instance._isGCHost = true;
		}
		else
		{
			NetworkManager.Instance._isGCHost = false;
		}
		GameCenterLobbyController.Instance.IsAutoJoinEnabled = true;
		GameCenterLobbyController.Instance.OnHostChanged();
	}
}
