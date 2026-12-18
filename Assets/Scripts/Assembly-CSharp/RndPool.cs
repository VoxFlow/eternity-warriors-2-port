using UnityEngine;

public class RndPool<T>
{
	private long _rSeed;

	private int _rPoint;

	private float _rMin;

	private float _rMax;

	private T[] _pool;

	private static long A = 48271L;

	private static long M = 2147483647L;

	private static double Q = M / A;

	private static double R = M % A;

	public RndPool(long seed, int len, float min, float max)
	{
		_rPoint = 0;
		_rSeed = seed;
		_rMin = min;
		_rMax = max;
		int num = 0;
		_pool = null;
		_pool = new T[len];
		for (num = 0; num < len; num++)
		{
			object obj = (float)num / (float)len * (_rMax - _rMin) + _rMin;
			_pool[num] = (T)obj;
		}
		for (num = 1; num < len; num++)
		{
			int num2 = RandomValue(0, num);
			T val = _pool[num];
			_pool[num] = _pool[num2];
			_pool[num2] = val;
		}
	}

	private double RandomValue()
	{
		long num = (long)((double)A * ((double)_rSeed % Q) - R * ((double)_rSeed / Q));
		if (num >= 0)
		{
			_rSeed = num;
		}
		else
		{
			_rSeed = num + M;
		}
		return (double)_rSeed / (double)M;
	}

	private int RandomValue(int min, int max)
	{
		if (max == min)
		{
			return min;
		}
		return (int)(RandomValue() * (double)(max - min) + (double)min);
	}

	public T Next()
	{
		_rPoint++;
		if (_rPoint >= _pool.Length)
		{
			_rPoint = 0;
		}
		return _pool[_rPoint];
	}

	public T Next(ref int currPoint)
	{
		currPoint++;
		if (currPoint >= _pool.Length)
		{
			currPoint = 0;
		}
		return _pool[currPoint];
	}

	public T Get(int rPoint)
	{
		rPoint = Mathf.Clamp(rPoint, 0, _pool.Length);
		return _pool[rPoint];
	}

	public int GetRndPoint()
	{
		return RandomValue(0, _pool.Length);
	}

	private static void shuffle(double seed)
	{
	}

	public void shuffle()
	{
		shuffle(ref _pool, _pool.Length);
	}

	private void swap(ref T[] arr, int i, int j)
	{
		T val = arr[i];
		arr[i] = arr[j];
		arr[j] = val;
	}

	private void shuffle(ref T[] arr, int len)
	{
		for (int i = 0; i < len; i++)
		{
			swap(ref arr, i, Random.Range(i, len - 1));
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
