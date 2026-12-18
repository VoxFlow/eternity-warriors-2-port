using System;

[Serializable]
public class Requirement
{
	[Serializable]
	public enum CheckResult
	{
		Success = 0,
		FailedMinimumLevel = 1,
		FailedRequiredTags = 2,
		FailedExcludedTags = 4
	}

	public int _minimumLevel;

	public string _dragonUnlockBossId;

	public string[] _requiredTags;

	public string[] _excludedTags;

	public string[] ExcludedTags
	{
		get
		{
			return _excludedTags;
		}
	}

	public int MinimumLevel
	{
		get
		{
			return _minimumLevel;
		}
	}

	public string[] RequiredTags
	{
		get
		{
			return _requiredTags;
		}
	}
}
