using System;

[Serializable]
public class MBoxData
{
	public string _id;

	public int _weight;

	public int _level;

	public int _count;

	private int _currentCount;

	public int CurrentCount
	{
		get
		{
			return _currentCount;
		}
		set
		{
			_currentCount = value;
		}
	}
}
