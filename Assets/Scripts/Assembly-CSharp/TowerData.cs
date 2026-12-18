using System;

[Serializable]
public class TowerData
{
	public string _towerId;

	public int _index;

	public string _towerName;

	public bool _isDungeon;

	public int _unlockLevel;

	public string unlockDescStringId;

	public string preTowerId;

	public int _recommendLevel;

	public HardModeConf _hardModeConf;
}
