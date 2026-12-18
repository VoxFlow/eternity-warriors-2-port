using UnityEngine;

public class LeaderboardIdManager : MonoBehaviour
{
	private static LeaderboardIdManager _instance;

	public LeaderboardData[] _leaderboardTable;

	public static LeaderboardIdManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(LeaderboardIdManager)) as LeaderboardIdManager;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		EW2U4DontDestroy.Apply(this);
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public string GetLeaderboardGameCenterId(string name)
	{
		LeaderboardData[] leaderboardTable = _leaderboardTable;
		foreach (LeaderboardData leaderboardData in leaderboardTable)
		{
			if (leaderboardData.Name == name)
			{
				return leaderboardData.GameCenterId;
			}
		}
		return null;
	}
}
