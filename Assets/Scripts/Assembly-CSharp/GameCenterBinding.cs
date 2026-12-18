using System.Runtime.InteropServices;
using UnityEngine;

public class GameCenterBinding
{
#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern bool _gameCenterIsGameCenterAvailable();

	public static bool isGameCenterAvailable()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return _gameCenterIsGameCenterAvailable();
		}
		return false;
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterAuthenticateLocalPlayer();

	public static void authenticateLocalPlayer()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterAuthenticateLocalPlayer();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern bool _gameCenterIsPlayerAuthenticated();

	public static bool isPlayerAuthenticated()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return _gameCenterIsPlayerAuthenticated();
		}
		return false;
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern string _gameCenterPlayerAlias();

	public static string playerAlias()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return _gameCenterPlayerAlias();
		}
		return string.Empty;
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern string _gameCenterPlayerIdentifier();

	public static string playerIdentifier()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return _gameCenterPlayerIdentifier();
		}
		return string.Empty;
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern bool _gameCenterIsUnderage();

	public static bool isUnderage()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return _gameCenterIsUnderage();
		}
		return false;
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterRetrieveFriends();

	public static void retrieveFriends()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterRetrieveFriends();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterLoadPlayerData(string playerIds, bool loadProfileImages);

	public static void loadPlayerData(string[] playerIdArray, bool loadProfileImages)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterLoadPlayerData(string.Join(",", playerIdArray), loadProfileImages);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterLoadProfilePhotoForLocalPlayer();

	public static void loadProfilePhotoForLocalPlayer()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterLoadProfilePhotoForLocalPlayer();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterLoadLeaderboardLeaderboardTitles();

	public static void loadLeaderboardTitles()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterLoadLeaderboardLeaderboardTitles();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterReportScore(long score, string leaderboardId);

	public static void reportScore(long score, string leaderboardId)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterReportScore(score, leaderboardId);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterShowLeaderboardWithTimeScope(int timeScope);

	public static void showLeaderboardWithTimeScope(GameCenterLeaderboardTimeScope timeScope)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterShowLeaderboardWithTimeScope((int)timeScope);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterShowLeaderboardWithTimeScopeAndLeaderboardId(int timeScope, string leaderboardId);

	public static void showLeaderboardWithTimeScopeAndLeaderboard(GameCenterLeaderboardTimeScope timeScope, string leaderboardId)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterShowLeaderboardWithTimeScopeAndLeaderboardId((int)timeScope, leaderboardId);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterRetrieveScores(bool friendsOnly, int timeScope, int start, int end);

	public static void retrieveScores(bool friendsOnly, GameCenterLeaderboardTimeScope timeScope, int start, int end)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterRetrieveScores(friendsOnly, (int)timeScope, start, end);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterRetrieveScoresForLeaderboard(bool friendsOnly, int timeScope, int start, int end, string leaderboardId);

	public static void retrieveScores(bool friendsOnly, GameCenterLeaderboardTimeScope timeScope, int start, int end, string leaderboardId)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterRetrieveScoresForLeaderboard(friendsOnly, (int)timeScope, start, end, leaderboardId);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterRetrieveScoresForPlayerId(string playerId);

	public static void retrieveScoresForPlayerId(string playerId)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterRetrieveScoresForPlayerId(playerId);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterRetrieveScoresForPlayerIdAndLeaderboard(string playerId, string leaderboardId);

	public static void retrieveScoresForPlayerId(string playerId, string leaderboardId)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterRetrieveScoresForPlayerIdAndLeaderboard(playerId, leaderboardId);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterReportAchievement(string identifier, float percent);

	public static void reportAchievement(string identifier, float percent)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterReportAchievement(identifier, percent);
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterGetAchievements();

	public static void getAchievements()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterGetAchievements();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterResetAchievements();

	public static void resetAchievements()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterResetAchievements();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterShowAchievements();

	public static void showAchievements()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterShowAchievements();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterRetrieveAchievementMetadata();

	public static void retrieveAchievementMetadata()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterRetrieveAchievementMetadata();
		}
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern void _gameCenterShowCompletionBannerForAchievements();

	public static void showCompletionBannerForAchievements()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			_gameCenterShowCompletionBannerForAchievements();
		}
	}
}
