using UnityEngine;

public class MechanismEventListener : MonoBehaviour
{
	private GameObject obj;

	private void Awake()
	{
		obj = base.gameObject;
	}

	private void OnObjDesappear()
	{
		obj.SetActive(false);
	}
}
