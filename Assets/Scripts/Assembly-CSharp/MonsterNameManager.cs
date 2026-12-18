using UnityEngine;

public class MonsterNameManager : MonoBehaviour
{
	public GameObject _monsterName;

	private static MonsterNameManager _instance;

	public static MonsterNameManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(MonsterNameManager)) as MonsterNameManager;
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

	public GameObject GetNamePrefab()
	{
		return _monsterName;
	}
}
