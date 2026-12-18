using UnityEngine;

public class CycleList
{
	private int _start;

	private int _count;

	private int _max;

	public int Count
	{
		get
		{
			return _count;
		}
		set
		{
			_count = value;
		}
	}

	public int Remaining
	{
		get
		{
			return _max - _count;
		}
	}

	public CycleList(int count, int max)
	{
		_start = 0;
		_count = 0;
		_max = max;
		AddPoints(count);
	}

	public void RemoveHead(int count)
	{
		_start = (_start + count) % _max;
		_count = Mathf.Max(0, _count - count);
	}

	public void RemoveTail(int count)
	{
		_count = Mathf.Max(0, _count - count);
	}

	public int AddPoints(int count)
	{
		if (_count + count > _max)
		{
			count = _max - _count;
		}
		_count += count;
		return count;
	}

	public int GetIndex(int count)
	{
		if (count < _count)
		{
			return (_start + count) % _max;
		}
		return 0;
	}
}
