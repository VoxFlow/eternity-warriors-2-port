using System;

[Serializable]
public class LeaderboardData
{
	public string _title;

	public string _gameCenterId;

	public string Name
	{
		get
		{
			return _title;
		}
	}

	public string GameCenterId
	{
		get
		{
			return _gameCenterId;
		}
	}
}
