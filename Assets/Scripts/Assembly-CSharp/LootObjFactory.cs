using System.Collections.Generic;
using UnityEngine;

public class LootObjFactory : MonoBehaviour
{
	public GameObject[] _lootList;

	public GameObject _moneyObject;

	private static Dictionary<string, GameObject> _lootTable;

	private static LootObjFactory _instance;

	public static LootObjFactory Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(LootObjFactory)) as LootObjFactory;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		_lootTable = new Dictionary<string, GameObject>();
		for (int i = 0; i < _lootList.Length; i++)
		{
			_lootTable[_lootList[i].name] = _lootList[i];
		}
	}

	private void Update()
	{
	}

	public static void GenerateLoot(Vector3 pos, string id)
	{
		GameObject prefab = _lootTable[id];
		GameManager.Instance.InstanceObject(prefab, pos, Quaternion.identity);
	}
}
