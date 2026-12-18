using UnityEngine;

public class FeatureCamera : MonoBehaviour
{
	public Vector3 Translation;

	public float FieldOfView;

	public Vector2 ClipPlanes;

	public Transform Target;

	private void Start()
	{
	}

	public void UpdateLocal(float percent, FeatureCamera fromTrans, ref Camera cam, ref Transform targetTrans)
	{
		targetTrans.position = Vector3.Lerp(fromTrans.Translation, Translation, percent);
		cam.fieldOfView = Mathf.Lerp(fromTrans.FieldOfView, FieldOfView, percent);
		cam.nearClipPlane = Mathf.Lerp(fromTrans.ClipPlanes.x, ClipPlanes.x, percent);
		cam.farClipPlane = Mathf.Lerp(fromTrans.ClipPlanes.y, ClipPlanes.y, percent);
	}

	public void UpdateLocal(ref Camera cam, ref Transform targetTrans)
	{
		targetTrans.position = Translation;
		cam.fieldOfView = FieldOfView;
		cam.nearClipPlane = ClipPlanes.x;
		cam.farClipPlane = ClipPlanes.y;
	}
}
