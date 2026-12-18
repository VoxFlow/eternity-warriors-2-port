using System.Collections.Generic;
using UnityEngine;

public class THREAT_ACTOR
{
	public List<THREAT> _threatList = new List<THREAT>();

	private THREAT _currentThreatTarget;

	public Transform CurrentTarget
	{
		get
		{
			if (_currentThreatTarget != null)
			{
				return _currentThreatTarget.Target.thisTransform;
			}
			return null;
		}
	}

	public ActionController CurrentActor
	{
		get
		{
			if (_currentThreatTarget != null)
			{
				return _currentThreatTarget.Target;
			}
			return null;
		}
	}

	public void SetThreat(float damage, ActionController targ)
	{
		int num = (int)damage;
		if (num <= 0)
		{
			num = 1;
		}
		int num2 = _threatList.FindIndex((THREAT tt) => tt.Target == targ);
		if (num2 >= 0)
		{
			_threatList[num2].Threat += num;
		}
		else
		{
			THREAT item = new THREAT(num, targ);
			num2 = _threatList.Count;
			_threatList.Add(item);
		}
		if (_threatList.Count == 1)
		{
			_currentThreatTarget = _threatList[0];
		}
		else if ((double)_threatList[num2].Threat > (double)_currentThreatTarget.Threat + (double)_currentThreatTarget.Threat * 0.1)
		{
			_currentThreatTarget = _threatList[num2];
		}
	}

	public void Clear()
	{
		_threatList.Clear();
		_currentThreatTarget = null;
	}

	public void RemoveThreatTarget(ActionController targ)
	{
		if (_threatList.Count == 0)
		{
			_currentThreatTarget = null;
			return;
		}
		int num = _threatList.FindIndex((THREAT tt) => tt.Target == targ);
		if (num >= 0)
		{
			_threatList.RemoveAt(num);
		}
		if (_threatList.Count == 0)
		{
			_currentThreatTarget = null;
		}
		else if (_threatList.Count == 1)
		{
			_currentThreatTarget = _threatList[0];
		}
		else
		{
			if (!(targ == _currentThreatTarget.Target))
			{
				return;
			}
			int ttValue = 0;
			num = _threatList.FindIndex(delegate(THREAT tt)
			{
				bool flag = tt.Threat > ttValue;
				if (flag)
				{
					ttValue = tt.Threat;
				}
				return flag;
			});
			if (num >= 0)
			{
				_currentThreatTarget = _threatList[num];
			}
			else
			{
				_currentThreatTarget = _threatList[0];
			}
		}
	}
}
