public class CurrentLvlData
{
	private LevelData _levelData;

	private EndlessData _endlessData;

	private int _currentLoopCount;

	public LevelData CurrentLevelData
	{
		get
		{
			return _levelData;
		}
		set
		{
			_levelData = value;
		}
	}

	public EndlessData CurrentEndlessData
	{
		get
		{
			return _endlessData;
		}
		set
		{
			_endlessData = value;
		}
	}

	public int CurrentLoopCount
	{
		get
		{
			return _currentLoopCount;
		}
		set
		{
			_currentLoopCount = value;
		}
	}

	public CurrentLvlData()
	{
		_levelData = null;
		_endlessData = null;
		_currentLoopCount = -1;
	}

	public void Clear()
	{
		_levelData = null;
		_endlessData = null;
		_currentLoopCount = -1;
	}
}
