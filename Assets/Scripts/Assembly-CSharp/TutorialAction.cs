using System;
using UnityEngine;

[Serializable]
public class TutorialAction
{
	public ActionType _type;

	public HudState _hud;

	public string _strId = "NA";

	public string _strIdGamepad = "NA";

	public float _time;

	public GameObject _uiPrefab;
}
