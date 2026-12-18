using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LateList<T> : ICollection<T>, IList<T>, IEnumerable, IEnumerable<T> where T : UnityEngine.Object
{
	public class Enumerator : IDisposable, IEnumerator, IEnumerator<T>
	{
		private LateList<T> _list;

		private int index = -1;

		object IEnumerator.Current
		{
			get
			{
				return Current;
			}
		}

		public T Current
		{
			get
			{
				return _list[index];
			}
		}

		public Enumerator(LateList<T> list)
		{
			_list = list;
		}

		public bool MoveNext()
		{
			if (index > _list.Count)
			{
				return false;
			}
			return ++index < _list.Count;
		}

		public void Reset()
		{
			index = -1;
		}

		public void Dispose()
		{
		}
	}

	private IList<T> _sourceList;

	private IList<string> _sourceIds;

	public T this[int index]
	{
		get
		{
			return (!(_sourceList[index] != null)) ? AssetId.FromId<T>(_sourceIds[index]) : _sourceList[index];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public int Count
	{
		get
		{
			return _sourceList.Count;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return true;
		}
	}

	public int Length
	{
		get
		{
			return _sourceList.Count;
		}
	}

	public LateList(IList<T> sourceList, IList<string> sourceIds)
	{
		_sourceList = sourceList;
		_sourceIds = sourceIds;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public int IndexOf(T item)
	{
		throw new NotSupportedException();
	}

	public void Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return new Enumerator(this);
	}

	public void Add(T item)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(T item)
	{
		throw new NotSupportedException();
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		throw new NotSupportedException();
	}

	public bool Remove(T item)
	{
		throw new NotSupportedException();
	}
}
