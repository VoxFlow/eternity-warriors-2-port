using UnityEngine;

public class ArrowManager : MonoBehaviour
{
	public GameObject _arrowUp;

	public GameObject _door;

	public GameObject[] _playerIndicators = new GameObject[2];

	private static ArrowManager _instance;

	public GameObject ArrowUp
	{
		get
		{
			return _arrowUp;
		}
	}

	public GameObject Door
	{
		get
		{
			return _door;
		}
	}

	public GameObject[] PlayerIndicators
	{
		get
		{
			return _playerIndicators;
		}
	}

	public static ArrowManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(ArrowManager)) as ArrowManager;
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
}
