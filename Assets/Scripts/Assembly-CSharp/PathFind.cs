using System;
using System.Collections;
using UnityEngine;

public class PathFind : MonoBehaviour
{
	private enum TRACE_MODE
	{
		BY_POINT = 0,
		BY_TRANSFORM = 1
	}

	public delegate void EventHandle(ref Vector3 direction);

	private bool _beActive;

	private float _msgFrequency;

	private float _targDistance;

	private float _targDistanceSqrt;

	private Transform _srcTransform;

	private Transform _targTransform;

	public EventHandle CurrentDirection;

	private Vector3 _direction;

	public void BeginToFinding(Transform src, Transform targ, EventHandle eventReceiver, float msgFrequency, float targDistance)
	{
		_beActive = true;
		_srcTransform = src;
		_targTransform = targ;
		CurrentDirection = (EventHandle)Delegate.Combine(CurrentDirection, eventReceiver);
		_msgFrequency = msgFrequency;
		_targDistance = targDistance;
		_targDistanceSqrt = _targDistance * _targDistance;
		StartCoroutine(PathFindingTransform());
	}

	public void EndPathFinding()
	{
		_beActive = false;
		CurrentDirection = null;
	}

	private IEnumerator PathFindingTransform()
	{
		while (_beActive)
		{
			if (_targDistanceSqrt > (_srcTransform.position - _targTransform.position).sqrMagnitude)
			{
				_direction = Vector3.zero;
			}
			else
			{
				_direction = WayPoint.GetForwardDirection(_srcTransform.position, _targTransform.position);
				EW2U4Xf.Normalize(ref _direction);
			}
			if (CurrentDirection != null)
			{
				CurrentDirection(ref _direction);
			}
			yield return new EW2U4WaitForSeconds(_msgFrequency); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}
}
