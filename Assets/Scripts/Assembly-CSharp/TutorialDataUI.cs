using UnityEngine;

public class TutorialDataUI : ScriptableObject
{
	public TutorialUI[] _tutorials;

	public TutorialUI[] Tutorials
	{
		get
		{
			return _tutorials;
		}
	}
}
