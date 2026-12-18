using System;

[Serializable]
public class MapData
{
	public string _mapId;

	public string _name;

	public string _desc;

	public string _sceneId;

	public int _areaId;

	public string _victoryJudgeStr;

	public int _victoryNumber;

	public string _failJudgeStr;

	public int _failNumber;

	public string _rewardStr;

	public int _rewardAmount;

	public string _spawnMode;

	public string _mapEffectMode;

	public float _mapEffectValue;

	public Wave[] _waveGroup;

	public Wave[] _branchGroup;

	public AllWave[] _allWaveGroup;
}
