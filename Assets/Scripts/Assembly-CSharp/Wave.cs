using System;

[Serializable]
public class Wave
{
	public int _mode;

	public int _triggerId;

	public float _triggerRatePercent;

	public EnemySpawnData[] _enemySpawnDataList;

	public int TriggerID
	{
		get
		{
			if (_triggerId < 0 || _triggerId > 29)
			{
				Logger.logError(LOG_TYPE.MapManager, "TriggerID is wrong: " + _triggerId);
				return 0;
			}
			return _triggerId;
		}
	}
}
