using System;
using UnityEngine;

[Serializable]
public class TutorialGame
{
	public string _id = "NA";

	public bool _enable = true;

	public TutorialGameType _type;

	public float _percent;

	public int _maxTimes = 3;

	public GameObject _textPrefab;

	public string _strId = "NA";

	public float _time;

	public GameObject _uiPrefab;
}
