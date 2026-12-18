using UnityEngine;

public class TutorialDataGame : ScriptableObject
{
	public TutorialGame[] _tutorials;

	public TutorialGame[] Tutorials
	{
		get
		{
			return _tutorials;
		}
	}
}
