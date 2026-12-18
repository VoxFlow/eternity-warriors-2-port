using UnityEngine;

public class GroupVisible : MonoBehaviour
{
	public VisibleGroup[] _groups;

	public int _showGroupIndex;

	public bool _isSwitch;

	private void Awake()
	{
	}

	private void Start()
	{
		visible(_showGroupIndex, true);
	}

	private void Update()
	{
	}

	public void showGroup(int index)
	{
		if (_isSwitch && _showGroupIndex != index)
		{
			visible(_showGroupIndex, false);
		}
		_showGroupIndex = index;
		visible(index, true);
	}

	public void hideGroup(int index)
	{
		if (index == _showGroupIndex)
		{
			_showGroupIndex = -1;
			visible(index, false);
		}
	}

	private void visible(int index, bool isShow)
	{
		GameObject[] members = _groups[index]._members;
		foreach (GameObject gameObject in members)
		{
			gameObject.SetActive(isShow);
		}
	}

	public void showGroup(string name)
	{
		for (int i = 0; i < _groups.Length; i++)
		{
			if (_groups[i]._name == name)
			{
				showGroup(i);
				break;
			}
		}
	}

	public void hideGroup(string name)
	{
		for (int i = 0; i < _groups.Length; i++)
		{
			if (_groups[i]._name == name)
			{
				hideGroup(i);
				break;
			}
		}
	}
}
