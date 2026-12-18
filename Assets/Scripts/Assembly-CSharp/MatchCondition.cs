using System;

[Serializable]
public class MatchCondition
{
	public string _id;

	public string _condition;

	public MatchCondition()
	{
	}

	public MatchCondition(MatchCondition c)
	{
		_id = c._id;
		_condition = c._condition;
	}
}
