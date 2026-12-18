using UnityEngine;

public class DontDestroy : MonoBehaviour
{
	private void Awake()
	{
		EW2U4DontDestroy.Apply(base.transform.gameObject);
	}
}
