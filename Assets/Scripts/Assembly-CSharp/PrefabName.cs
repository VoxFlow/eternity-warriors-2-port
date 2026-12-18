using UnityEngine;

[AddComponentMenu("Utils/Prefab Name")]
public class PrefabName : MonoBehaviour
{
	public string _prefabName;

	public string Name
	{
		get
		{
			return _prefabName;
		}
	}

	private void OnEnable()
	{
		if (_prefabName == null || _prefabName.Length == 0)
		{
			Debug.LogWarning("Empty prefab name", this);
		}
	}
}
