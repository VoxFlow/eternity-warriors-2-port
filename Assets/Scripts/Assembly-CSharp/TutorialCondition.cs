using System;
using UnityEngine;

[Serializable]
public class TutorialCondition
{
	public ConditionType _type;

	public int _valueInt;

	public string _valueStr = "NA";

	private float _beginTime;

	private bool _isOK;

	public bool IsOk
	{
		get
		{
			return _isOK;
		}
	}

	public void Reset()
	{
		_isOK = false;
		_beginTime = 0f;
	}

	public void BeginCheck()
	{
		if (_type == ConditionType.pickup_money)
		{
			TutorialManager instance = TutorialManager.Instance;
			instance.OnEventPickMoney = (Action)Delegate.Combine(instance.OnEventPickMoney, new Action(OnEventPickMoney));
		}
		else if (_type == ConditionType.pickup_weapon)
		{
			TutorialManager instance2 = TutorialManager.Instance;
			instance2.OnEventPickWeapon = (Action)Delegate.Combine(instance2.OnEventPickWeapon, new Action(OnEventPickWeapon));
		}
		else if (_type == ConditionType.destroy_box)
		{
			TutorialManager instance3 = TutorialManager.Instance;
			instance3.OnEventDestroyChest = (Action)Delegate.Combine(instance3.OnEventDestroyChest, new Action(OnEventDestroyBox));
		}
		else if (_type == ConditionType.press_button)
		{
			TutorialManager instance4 = TutorialManager.Instance;
			instance4.OnEventPressButton = (Action<int>)Delegate.Combine(instance4.OnEventPressButton, new Action<int>(OnEventPressButton));
		}
		else if (_type == ConditionType.trigger_id)
		{
			TutorialManager instance5 = TutorialManager.Instance;
			instance5.OnEventTrigger = (Action<int>)Delegate.Combine(instance5.OnEventTrigger, new Action<int>(OnEventTrigger));
		}
		else if (_type == ConditionType.timer)
		{
			_beginTime = Time.realtimeSinceStartup;
		}
	}

	public void EndCheck()
	{
		if (_type == ConditionType.pickup_money)
		{
			TutorialManager instance = TutorialManager.Instance;
			instance.OnEventPickMoney = (Action)Delegate.Remove(instance.OnEventPickMoney, new Action(OnEventPickMoney));
		}
		else if (_type == ConditionType.pickup_weapon)
		{
			TutorialManager instance2 = TutorialManager.Instance;
			instance2.OnEventPickWeapon = (Action)Delegate.Remove(instance2.OnEventPickWeapon, new Action(OnEventPickWeapon));
		}
		else if (_type == ConditionType.destroy_box)
		{
			TutorialManager instance3 = TutorialManager.Instance;
			instance3.OnEventDestroyChest = (Action)Delegate.Remove(instance3.OnEventDestroyChest, new Action(OnEventDestroyBox));
		}
		else if (_type == ConditionType.press_button)
		{
			TutorialManager instance4 = TutorialManager.Instance;
			instance4.OnEventPressButton = (Action<int>)Delegate.Remove(instance4.OnEventPressButton, new Action<int>(OnEventPressButton));
		}
		else if (_type == ConditionType.trigger_id)
		{
			TutorialManager instance5 = TutorialManager.Instance;
			instance5.OnEventTrigger = (Action<int>)Delegate.Remove(instance5.OnEventTrigger, new Action<int>(OnEventTrigger));
		}
	}

	public void OnEventPressButton(int id)
	{
		if (id == _valueInt)
		{
			_isOK = true;
		}
	}

	public void OnEventTrigger(int id)
	{
		if (id == _valueInt)
		{
			_isOK = true;
		}
	}

	public void OnEventPickMoney()
	{
		_isOK = true;
	}

	public void OnEventPickWeapon()
	{
		_isOK = true;
	}

	public void OnEventDestroyBox()
	{
		_isOK = true;
	}

	public void Check()
	{
		if (_type == ConditionType.kill_number)
		{
			if (TutorialManager.Instance.TotalKill >= _valueInt)
			{
				_isOK = true;
			}
		}
		else if (_type == ConditionType.tutorial_id)
		{
			_isOK = TutorialManager.Instance.IsFinish(_valueStr);
		}
		else if (_type == ConditionType.timer)
		{
			if (Time.realtimeSinceStartup - _beginTime >= (float)_valueInt)
			{
				_isOK = true;
			}
		}
		else if (_type == ConditionType.auto_Complete)
		{
			_isOK = true;
		}
	}
}
