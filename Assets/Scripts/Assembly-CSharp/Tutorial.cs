using System;

[Serializable]
public class Tutorial
{
	public string _id = "NA";

	public bool _enable = true;

	public TutorialCondition[] _enterConditions = new TutorialCondition[0];

	public TutorialAction[] _enterActions = new TutorialAction[0];

	public TutorialCondition[] _exitConditions = new TutorialCondition[0];

	public TutorialAction[] _exitActions = new TutorialAction[0];

	private bool _finish;

	private bool _active;

	public bool Finish
	{
		get
		{
			return _finish;
		}
		set
		{
			_finish = value;
		}
	}

	public void Reset()
	{
		_finish = false;
		_active = false;
		TutorialCondition[] enterConditions = _enterConditions;
		foreach (TutorialCondition tutorialCondition in enterConditions)
		{
			tutorialCondition.Reset();
		}
		TutorialCondition[] exitConditions = _exitConditions;
		foreach (TutorialCondition tutorialCondition2 in exitConditions)
		{
			tutorialCondition2.Reset();
		}
	}

	public void BeginEnterCheck()
	{
		TutorialCondition[] enterConditions = _enterConditions;
		foreach (TutorialCondition tutorialCondition in enterConditions)
		{
			tutorialCondition.BeginCheck();
		}
	}

	public void EndEnterCheck()
	{
		TutorialCondition[] enterConditions = _enterConditions;
		foreach (TutorialCondition tutorialCondition in enterConditions)
		{
			tutorialCondition.EndCheck();
		}
	}

	public void BeginExitCheck()
	{
		TutorialCondition[] exitConditions = _exitConditions;
		foreach (TutorialCondition tutorialCondition in exitConditions)
		{
			tutorialCondition.BeginCheck();
		}
	}

	public void EndExitCheck()
	{
		TutorialCondition[] exitConditions = _exitConditions;
		foreach (TutorialCondition tutorialCondition in exitConditions)
		{
			tutorialCondition.EndCheck();
		}
	}

	public bool EnterCheck()
	{
		bool result = true;
		TutorialCondition[] enterConditions = _enterConditions;
		foreach (TutorialCondition tutorialCondition in enterConditions)
		{
			tutorialCondition.Check();
			if (!tutorialCondition.IsOk)
			{
				result = false;
			}
		}
		return result;
	}

	public bool ExitCheck()
	{
		bool result = true;
		TutorialCondition[] exitConditions = _exitConditions;
		foreach (TutorialCondition tutorialCondition in exitConditions)
		{
			tutorialCondition.Check();
			if (!tutorialCondition.IsOk)
			{
				result = false;
			}
		}
		return result;
	}

	public void Update()
	{
		if (_finish)
		{
			return;
		}
		if (_active)
		{
			if (ExitCheck())
			{
				EndExitCheck();
				_finish = true;
				TutorialManager.Instance.ExitTutorialLevel(this);
			}
		}
		else if (EnterCheck())
		{
			EndEnterCheck();
			_active = true;
			TutorialManager.Instance.EnterTutorialLevel(this);
			BeginExitCheck();
		}
	}
}
