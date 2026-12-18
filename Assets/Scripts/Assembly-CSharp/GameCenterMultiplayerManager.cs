using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class GameCenterMultiplayerManager : MonoBehaviour
{
	public static bool IsConnneted;

	public static bool IsCreatVoiceChannel;

	public static event Action matchmakerCancelled;

	public static event Action<string> matchmakerFailedEvent;

	public static event Action<int> matchmakerFoundMatch;

	public static event Action friendRequestControllerFinished;

	public static event Action<string> playerConnected;

	public static event Action<string> playerDisconnected;

	public static event Action<string> playerConnectionFailed;

	public static event Action inviteRequestWasReceived;

	public static event Action<string> playerBeganSpeaking;

	public static event Action<string> playerStoppedSpeaking;

	public static event Action<string> findMatchFailed;

	public static event Action<int> findMatchFinished;

	public static event Action<string> addPlayersToMatchFailed;

	public static event Action<string> findActivityFailed;

	public static event Action<int> findActivityFinished;

	public static event Action<string> findActivityForGroupFailed;

	public static event Action<int> findActivityForGroupFinished;

	public static event Action<string> retrieveMatchesBestScoresFailed;

	public static event Action<List<GameCenterScore>> retrieveMathesBestScoresFinished;

	private void Awake()
	{
		base.gameObject.name = GetType().ToString();
		EW2U4DontDestroy.Apply(this);
		IsConnneted = false;
	}

	private void OnDestroy()
	{
		GameCenterMultiplayerManager.matchmakerCancelled = null;
		GameCenterMultiplayerManager.matchmakerFoundMatch = null;
		GameCenterMultiplayerManager.friendRequestControllerFinished = null;
		GameCenterMultiplayerManager.playerConnected = null;
		GameCenterMultiplayerManager.playerDisconnected = null;
		GameCenterMultiplayerManager.playerConnectionFailed = null;
		GameCenterMultiplayerManager.inviteRequestWasReceived = null;
		GameCenterMultiplayerManager.playerBeganSpeaking = null;
		GameCenterMultiplayerManager.playerStoppedSpeaking = null;
		GameCenterMultiplayerManager.findMatchFailed = null;
		GameCenterMultiplayerManager.findMatchFinished = null;
		GameCenterMultiplayerManager.addPlayersToMatchFailed = null;
		GameCenterMultiplayerManager.findActivityFailed = null;
		GameCenterMultiplayerManager.findActivityFinished = null;
		GameCenterMultiplayerManager.findActivityForGroupFailed = null;
		GameCenterMultiplayerManager.findActivityForGroupFinished = null;
		GameCenterMultiplayerManager.retrieveMatchesBestScoresFailed = null;
		GameCenterMultiplayerManager.retrieveMathesBestScoresFinished = null;
		GameCenterMultiplayerManager.matchmakerFailedEvent = null;
	}

	public void matchmakerWasCancelled(string empty)
	{
		IsConnneted = false;
		GameCenterMultiplayerBinding.enableVoiceChat(false);
		if (GameCenterMultiplayerManager.matchmakerCancelled != null)
		{
			GameCenterMultiplayerManager.matchmakerCancelled();
		}
	}

	public void matchmakerFailed(string error)
	{
		IsConnneted = false;
		GameCenterMultiplayerBinding.enableVoiceChat(false);
		if (GameCenterMultiplayerManager.matchmakerFailedEvent != null)
		{
			GameCenterMultiplayerManager.matchmakerFailedEvent(error);
		}
	}

	public void matchmakerFoundMatchWithExpectedPlayerCount(string playerCount)
	{
		IsConnneted = true;
		int obj = int.Parse(playerCount);
		if (GameCenterMultiplayerManager.matchmakerFoundMatch != null)
		{
			GameCenterMultiplayerManager.matchmakerFoundMatch(obj);
		}
	}

	public void friendRequestComposeViewControllerDidFinish(string empty)
	{
		if (GameCenterMultiplayerManager.friendRequestControllerFinished != null)
		{
			GameCenterMultiplayerManager.friendRequestControllerFinished();
		}
	}

	public void playerDidConnectToMatch(string playerId)
	{
		IsConnneted = true;
		if (GameCenterMultiplayerManager.playerConnected != null)
		{
			GameCenterMultiplayerManager.playerConnected(playerId);
		}
	}

	public void playerDidDisconnectFromMatch(string playerId)
	{
		IsConnneted = false;
		GameCenterMultiplayerBinding.enableVoiceChat(false);
		if (GameCenterMultiplayerManager.playerDisconnected != null)
		{
			GameCenterMultiplayerManager.playerDisconnected(playerId);
		}
	}

	public void connectionWithPlayerFailed(string playerId)
	{
		IsConnneted = false;
		GameCenterMultiplayerBinding.enableVoiceChat(false);
		if (GameCenterMultiplayerManager.playerConnectionFailed != null)
		{
			GameCenterMultiplayerManager.playerConnectionFailed(playerId);
		}
	}

	public void inviteRequestReceived(string emtpy)
	{
		if (GameCenterMultiplayerManager.inviteRequestWasReceived != null)
		{
			GameCenterMultiplayerManager.inviteRequestWasReceived();
		}
	}

	public void InviteDone()
	{
		Debug.Log("InviteDone");
	}

	public void playerIsSpeaking(string playerId)
	{
		if (GameCenterMultiplayerManager.playerBeganSpeaking != null)
		{
			GameCenterMultiplayerManager.playerBeganSpeaking(playerId);
		}
	}

	public void playerIsSilent(string playerId)
	{
		if (GameCenterMultiplayerManager.playerStoppedSpeaking != null)
		{
			GameCenterMultiplayerManager.playerStoppedSpeaking(playerId);
		}
	}

	public void findMatchProgramaticallyFailed(string error)
	{
		if (GameCenterMultiplayerManager.findMatchFailed != null)
		{
			GameCenterMultiplayerManager.findMatchFailed(error);
		}
	}

	public void findMatchProgramaticallyFinishedWithExpectedPlayerCount(string playerCount)
	{
		int obj = int.Parse(playerCount);
		if (GameCenterMultiplayerManager.findMatchFinished != null)
		{
			GameCenterMultiplayerManager.findMatchFinished(obj);
		}
	}

	public void addPlayersToCurrentMatchFailed(string error)
	{
		if (GameCenterMultiplayerManager.addPlayersToMatchFailed != null)
		{
			GameCenterMultiplayerManager.addPlayersToMatchFailed(error);
		}
	}

	public void findAllActivityFailed(string error)
	{
		if (GameCenterMultiplayerManager.findActivityFailed != null)
		{
			GameCenterMultiplayerManager.findActivityFailed(error);
		}
	}

	public void findAllActivityFinished(string activity)
	{
		int obj = int.Parse(activity);
		if (GameCenterMultiplayerManager.findActivityFinished != null)
		{
			GameCenterMultiplayerManager.findActivityFinished(obj);
		}
	}

	public void findAllActivityForPlayerGroupFailed(string error)
	{
		if (GameCenterMultiplayerManager.findActivityForGroupFailed != null)
		{
			GameCenterMultiplayerManager.findActivityForGroupFailed(error);
		}
	}

	public void findAllActivityForPlayerGroupFinished(string activity)
	{
		int obj = int.Parse(activity);
		if (GameCenterMultiplayerManager.findActivityForGroupFinished != null)
		{
			GameCenterMultiplayerManager.findActivityForGroupFinished(obj);
		}
	}

	public void retrieveMatchesBestScoresDidFail(string error)
	{
		if (GameCenterMultiplayerManager.retrieveMatchesBestScoresFailed != null)
		{
			GameCenterMultiplayerManager.retrieveMatchesBestScoresFailed(error);
		}
	}

	public void retrieveMatchesBestScoresDidFinish(string jsonScores)
	{
		List<GameCenterScore> obj = GameCenterScore.fromJSON(jsonScores);
		if (GameCenterMultiplayerManager.retrieveMathesBestScoresFinished != null)
		{
			GameCenterMultiplayerManager.retrieveMathesBestScoresFinished(obj);
		}
	}

	public static void receivedRawBytes(byte[] bytes)
	{
		string text = Encoding.UTF8.GetString(bytes);
		Debug.Log("receivedRawBytes: " + text);
	}
}
