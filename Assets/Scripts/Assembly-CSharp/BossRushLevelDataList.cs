using UnityEngine;

public class BossRushLevelDataList : ScriptableObject
{
	public BossRushLevelData[] _levels;

	public int _refreshHour;

	public int _refreshMin;

	public BossRushLevelData[] Levels
	{
		get
		{
			return _levels;
		}
	}
}
