using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Utils/Game Object Pool")]
public class GameObjectPool : MonoBehaviour
{
	private class Pool
	{
		public GameObject Prefab;

		public Stack<GameObject> FreeStack = new Stack<GameObject>(50);
	}

	private static GameObjectPool _instance;

	public static bool _disable;

	private Dictionary<GameObject, Pool> _pools = new Dictionary<GameObject, Pool>(20);

	private Dictionary<GameObject, Pool> _objects = new Dictionary<GameObject, Pool>(100);

	public static GameObjectPool Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(GameObjectPool)) as GameObjectPool;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		ClearCache();
		_instance = null;
	}

	public void Awake()
	{
	}

	public GameObject AcquireLocal(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		return AcquireLocal(prefab, position, rotation, true);
	}

	public GameObject AcquireLocal(GameObject prefab, Vector3 position, Quaternion rotation, bool usePool)
	{
		Pool value = null;
		if (usePool && !_pools.TryGetValue(prefab, out value))
		{
			value = new Pool();
			value.Prefab = prefab;
			_pools.Add(prefab, value);
		}
		GameObject gameObject = null;
		if ((value != null && value.FreeStack.Count == 0) || !usePool)
		{
			gameObject = GameManager.Instance.InstanceObjectLocal(prefab, position, rotation);
		}
		else
		{
			gameObject = value.FreeStack.Pop();
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			gameObject.transform.localPosition = prefab.transform.localPosition;
			EW2U4Xf.SetLocalRot(gameObject.transform, EW2U4Xf.LocalRot(prefab.transform));
			gameObject.transform.localScale = prefab.transform.localScale;
			gameObject.transform.position = position;
			EW2U4Xf.SetRot(gameObject.transform, rotation);
			gameObject.SetActive(true);
			Glu.EngineCompat.EW2U4CharacterMove.Activated(gameObject); // PORT (CD-032 v8.9): Unity 4.2.1 recreates the 2.8 controller at activation
			Glu.EngineCompat.EW2U4Shuriken.Unpark(gameObject); // PORT (CD-063): Unity 4.2.1 Shuriken rules (a pooled object switched on goes on with its kept particles)
		}
		_objects.Add(gameObject, value);
		return gameObject;
	}

	public GameObject Acquire(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		return Acquire(prefab, position, rotation, true);
	}

	public GameObject Acquire(GameObject prefab, Vector3 position, Quaternion rotation, bool usePool)
	{
		Pool value = null;
		if (usePool && !_pools.TryGetValue(prefab, out value))
		{
			value = new Pool();
			value.Prefab = prefab;
			_pools.Add(prefab, value);
		}
		GameObject gameObject = null;
		if ((value != null && value.FreeStack.Count == 0) || !usePool)
		{
			gameObject = GameManager.Instance.InstanceObjectLocal(prefab, position, rotation);
		}
		else
		{
			gameObject = value.FreeStack.Pop();
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			gameObject.transform.localPosition = prefab.transform.localPosition;
			EW2U4Xf.SetLocalRot(gameObject.transform, EW2U4Xf.LocalRot(prefab.transform));
			gameObject.transform.localScale = prefab.transform.localScale;
			gameObject.transform.position = position;
			EW2U4Xf.SetRot(gameObject.transform, rotation);
			gameObject.SetActive(true);
			Glu.EngineCompat.EW2U4CharacterMove.Activated(gameObject); // PORT (CD-032 v8.9): Unity 4.2.1 recreates the 2.8 controller at activation
			Glu.EngineCompat.EW2U4Shuriken.Unpark(gameObject); // PORT (CD-063): Unity 4.2.1 Shuriken rules (a pooled object switched on goes on with its kept particles)
		}
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay)
		{
			IObjectEW component = gameObject.GetComponent<IObjectEW>();
			if ((bool)component && (component.ObjectType == EW_OBJECT_TYPE.OBJ_PLAYER || component.ObjectType == EW_OBJECT_TYPE.OBJ_ENEMY))
			{
				NetworkManager.Instance.BindNetworkComponent(gameObject, prefab.name, position, rotation);
			}
		}
		_objects.Add(gameObject, value);
		return gameObject;
	}

	public void Release(GameObject go)
	{
		Release(go, true);
	}

	public void Release(GameObject go, bool usePool)
	{
		Pool value;
		if (_disable || !usePool)
		{
			GameManager.Instance.DestoryObject(go);
		}
		else if (_objects.TryGetValue(go, out value))
		{
			_objects.Remove(go);
			Glu.EngineCompat.EW2U4Shuriken.Park(go); // PORT (CD-063): Unity 4.2.1 Shuriken rules (read before the re-parent and the switch-off)
			value.FreeStack.Push(go);
			Glu.EngineCompat.EW2U4Parent.Set(go.transform, base.transform); // PORT (CD-039): Unity 4.2.1 sibling order
			go.SetActive(false);
		}
	}

	public void ClearCache()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<GameObject, Pool> pool in _pools)
		{
			foreach (GameObject item in pool.Value.FreeStack)
			{
				if (GameManager.Instance != null)
				{
					GameManager.Instance.DestoryObject(item);
				}
			}
			pool.Value.FreeStack.Clear();
			list.Add(pool.Key);
		}
		foreach (GameObject item2 in list)
		{
			Pool value;
			if (_pools.TryGetValue(item2, out value) && !_objects.ContainsValue(value))
			{
				_pools.Remove(item2);
			}
		}
		Resources.UnloadUnusedAssets();
	}
}
