using UnityEngine;

public class SingletonSpawner : MonoBehaviour
{
	public GameObject _prefab;

	private void Awake()
	{
		Object.Instantiate(_prefab);
		Object.Destroy(base.gameObject);
	}
}
