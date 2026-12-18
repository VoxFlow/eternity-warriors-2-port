using UnityEngine;

public class TowerViewAnimation : MonoBehaviour
{
	public Transform negative;

	public Transform positive;

	public FeatureCamera featureCamera;

	private Vector3 originPosition;

	private Vector3 originTranslation;

	private Vector3 cameraPosition;

	private void Start()
	{
		originPosition = base.gameObject.transform.position;
		originTranslation = featureCamera.Translation;
		cameraPosition = featureCamera.Translation + originPosition;
	}

	public void ResetPosition()
	{
		base.gameObject.transform.position = originPosition;
		featureCamera.Translation = originTranslation;
	}

	public void Move(float distance)
	{
		Vector3 position = positive.position;
		Vector3 position2 = base.gameObject.transform.position;
		if (distance < 0f)
		{
			distance = -distance;
			position = negative.position;
		}
		Vector3 vector = position - position2;
		distance = Mathf.Min(distance, vector.sqrMagnitude);
		if (distance >= 0.01f)
		{
			Vector3 vector2 = position2 + EW2U4Xf.Normalized(vector) * distance;
			base.gameObject.transform.position = vector2;
			featureCamera.Translation = cameraPosition - vector2;
		}
	}
}
