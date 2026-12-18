using System;
using UnityEngine;

public class SpawnPointInfo : MonoBehaviour
{
	public float _spawnFaceToAngle;

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		float f = (float)Math.PI / 180f * _spawnFaceToAngle;
		Vector3 one = Vector3.one;
		one.x = EW2U4Xf.Forward(base.transform).x * Mathf.Cos(f) + EW2U4Xf.Forward(base.transform).z * Mathf.Sin(f);
		one.z = (-EW2U4Xf.Forward(base.transform).x) * Mathf.Sin(f) + EW2U4Xf.Forward(base.transform).z * Mathf.Cos(f);
		one.y = EW2U4Xf.Forward(base.transform).y;
		Gizmos.DrawSphere(base.transform.position, 0.2f);
		Gizmos.DrawRay(base.transform.position, one * 5f);
	}
}
