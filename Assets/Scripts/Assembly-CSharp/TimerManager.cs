using System;
using System.Collections.Generic;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
	private LinkedList<TimerEvent> _timeListReal = new LinkedList<TimerEvent>();

	private LinkedList<TimerEvent> _timeList = new LinkedList<TimerEvent>();

	private float _totalSeconds;

	private float _totalSecondsReal;

	private float _lastTime;

	private static TimerManager _instance;

	public static TimerManager Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Start()
	{
		_lastTime = Time.realtimeSinceStartup;
	}

	private void Update()
	{
		float num = Time.realtimeSinceStartup - _lastTime;
		_lastTime = Time.realtimeSinceStartup;
		_totalSecondsReal += num;
		_totalSeconds += Time.deltaTime;
		checkEvent(_timeList, _totalSeconds);
		checkEvent(_timeListReal, _totalSecondsReal);
		cleanDeleted(_timeList, _totalSeconds);
		cleanDeleted(_timeListReal, _totalSecondsReal);
	}

	private void Awake()
	{
		_totalSeconds = 0f;
		_totalSecondsReal = 0f;
		_instance = this;
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void register(DateTime dt, TimerCallBack cb)
	{
		register(dt, cb, 0);
	}

	public void register(DateTime dt, TimerCallBack cb, int id)
	{
		float next = (float)dt.Subtract(DateTime.UtcNow).TotalSeconds;
		register(next, cb, id, false);
	}

	public void register(float next, TimerCallBack cb, bool isLoop)
	{
		register(next, cb, 0, isLoop);
	}

	public void register(float next, TimerCallBack cb, int id, bool isLoop)
	{
		TimerEvent ne = new TimerEvent(next, cb, isLoop, id);
		register(ne, _timeList, _totalSeconds);
	}

	public void register(float next, TimerCallBack cb, int id, bool isLoop, bool isReal)
	{
		TimerEvent ne = new TimerEvent(next, cb, isLoop, id);
		if (isReal)
		{
			register(ne, _timeListReal, _totalSecondsReal);
		}
		else
		{
			register(ne, _timeList, _totalSeconds);
		}
	}

	public void register(float next, TimerCallBack cb, bool isLoop, bool isReal)
	{
		register(next, cb, 0, isLoop, isReal);
	}

	public void registerReal(DateTime dt, TimerCallBack cb)
	{
		registerReal(dt, cb, 0);
	}

	public void registerReal(DateTime dt, TimerCallBack cb, int id)
	{
		float next = (float)dt.Subtract(DateTime.UtcNow).TotalSeconds;
		registerReal(next, cb, id, false);
	}

	public void registerReal(float next, TimerCallBack cb, bool isLoop)
	{
		registerReal(next, cb, 0, isLoop);
	}

	public void registerReal(float next, TimerCallBack cb, int id, bool isLoop)
	{
		TimerEvent ne = new TimerEvent(next, cb, isLoop, id);
		register(ne, _timeListReal, _totalSecondsReal);
	}

	private void register(TimerEvent ne, LinkedList<TimerEvent> list, float totalTime)
	{
		ne._targetTime = ne._nextTime + totalTime - ne._offsetTime;
		LinkedListNode<TimerEvent> linkedListNode;
		for (linkedListNode = list.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			TimerEvent value = linkedListNode.Value;
			if (value._targetTime >= ne._targetTime)
			{
				break;
			}
		}
		if (linkedListNode == null)
		{
			list.AddLast(ne);
		}
		else
		{
			list.AddBefore(linkedListNode, ne);
		}
	}

	public TimerSpan registerSpan()
	{
		return new TimerSpan(_totalSeconds);
	}

	public void getSpanTime(TimerSpan ts)
	{
		ts._end = _totalSeconds;
	}

	private void checkEvent(LinkedList<TimerEvent> list, float totalTime)
	{
		LinkedListNode<TimerEvent> linkedListNode = list.First;
		List<TimerEvent> list2 = new List<TimerEvent>();
		while (linkedListNode != null)
		{
			TimerEvent value = linkedListNode.Value;
			if (value._isDelete)
			{
				linkedListNode = linkedListNode.Next;
				continue;
			}
			if (value._targetTime > totalTime)
			{
				break;
			}
			value._offsetTime = totalTime - value._targetTime;
			value._callBack.onTimeUp(value._id, value._offsetTime);
			if (value._isLoop)
			{
				int num = (int)(value._offsetTime / value._nextTime);
				value._offsetTime -= value._nextTime * (float)num;
				list2.Add(value.clone());
			}
			value.delete();
			linkedListNode = linkedListNode.Next;
		}
		foreach (TimerEvent item in list2)
		{
			register(item, list, totalTime);
		}
	}

	private void cleanDeleted(LinkedList<TimerEvent> list, float totalTime)
	{
		LinkedListNode<TimerEvent> linkedListNode = list.First;
		while (linkedListNode != null)
		{
			TimerEvent value = linkedListNode.Value;
			LinkedListNode<TimerEvent> node = linkedListNode;
			linkedListNode = linkedListNode.Next;
			if (value._isDelete)
			{
				list.Remove(node);
			}
			else if (value._targetTime > totalTime)
			{
				break;
			}
		}
	}

	private float removeEvent(TimerCallBack callBack, int id, LinkedList<TimerEvent> list, float totalTime)
	{
		for (LinkedListNode<TimerEvent> linkedListNode = list.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			TimerEvent value = linkedListNode.Value;
			if (value._callBack == callBack && value._id == id)
			{
				value._callBack = null;
				value.delete();
				return value._targetTime - totalTime;
			}
		}
		return 0f;
	}

	public float removeEvent(TimerCallBack callBack)
	{
		return removeEvent(callBack, 0, _timeList, _totalSeconds);
	}

	public float removeEventReal(TimerCallBack callBack)
	{
		return removeEvent(callBack, 0, _timeListReal, _totalSecondsReal);
	}

	public float removeEvent(TimerCallBack callBack, bool isReal)
	{
		if (isReal)
		{
			return removeEvent(callBack, 0, _timeListReal, _totalSecondsReal);
		}
		return removeEvent(callBack, 0, _timeList, _totalSeconds);
	}

	public float removeEvent(TimerCallBack callBack, int id)
	{
		return removeEvent(callBack, id, _timeList, _totalSeconds);
	}

	public float removeEventReal(TimerCallBack callBack, int id)
	{
		return removeEvent(callBack, id, _timeListReal, _totalSecondsReal);
	}

	public float removeEvent(TimerCallBack callBack, int id, bool isReal)
	{
		if (isReal)
		{
			return removeEvent(callBack, id, _timeListReal, _totalSecondsReal);
		}
		return removeEvent(callBack, id, _timeList, _totalSeconds);
	}

	public void removeAllOfOne(TimerCallBack callBack)
	{
		removeAllOfOne(callBack, _timeList);
	}

	public void removeAllOfOneReal(TimerCallBack callBack)
	{
		removeAllOfOne(callBack, _timeListReal);
	}

	public void removeAllOfOne(TimerCallBack callBack, bool isReal)
	{
		if (isReal)
		{
			removeAllOfOne(callBack, _timeListReal);
		}
		else
		{
			removeAllOfOne(callBack, _timeList);
		}
	}

	private void removeAllOfOne(TimerCallBack callBack, LinkedList<TimerEvent> list)
	{
		for (LinkedListNode<TimerEvent> linkedListNode = list.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			TimerEvent value = linkedListNode.Value;
			if (value._callBack == callBack)
			{
				value._callBack = null;
				value.delete();
			}
		}
	}
}
