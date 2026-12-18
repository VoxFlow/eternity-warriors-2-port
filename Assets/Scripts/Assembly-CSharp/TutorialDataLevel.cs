using UnityEngine;

public class TutorialDataLevel : ScriptableObject
{
	public Tutorial[] _tutorials;

	public Tutorial[] Tutorials
	{
		get
		{
			return _tutorials;
		}
	}
}
