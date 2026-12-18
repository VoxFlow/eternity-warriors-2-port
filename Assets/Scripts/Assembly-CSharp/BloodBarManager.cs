using UnityEngine;

public class BloodBarManager : MonoBehaviour
{
	public GameObject[] bars;

	private static BloodBarManager _instance;

	public static BloodBarManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(BloodBarManager)) as BloodBarManager;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public GameObject GetBloodBar(int index)
	{
		if (bars == null)
		{
			return null;
		}
		if (index < 0 || index > bars.Length - 1)
		{
			return null;
		}
		return bars[index];
	}
}
