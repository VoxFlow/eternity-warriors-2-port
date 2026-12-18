using UnityEngine;

public class test : MonoBehaviour
{
	public Transform targ;

	private UnityEngine.AI.NavMeshAgent nv;

	private void Start()
	{
		nv = GetComponent<UnityEngine.AI.NavMeshAgent>();
	}

	private void Update()
	{
		nv.destination = targ.position;
	}
}
