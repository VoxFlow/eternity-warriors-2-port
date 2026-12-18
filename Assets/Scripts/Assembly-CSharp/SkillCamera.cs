using System;
using UnityEngine;

[Serializable]
public class SkillCamera
{
	public string _cameraName;

	public float _fadeIn;

	public float _last;

	public float _fadeOut;

	public float _horizontalRotation;

	public float _verticalRotation;

	public float _radius;

	public float _fieldOfView;

	public string _shakeEffect;

	public float _shakeTime;

	private void Start()
	{
	}

	public void RunCamera(float percent, ref Camera cam, ref Transform trans)
	{
		Vector3 position = trans.position;
		position = EW2U4Xf.AngleAxis(_horizontalRotation * percent, Vector3.up) * position;
		position = EW2U4Xf.AngleAxis(_verticalRotation * percent, Vector3.Cross(Vector3.up, EW2U4Xf.Normalized(position))) * position;
		position += EW2U4Xf.Normalized(position) * (_radius * percent);
		trans.position = position;
		cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, _fieldOfView, percent);
	}

	public void RunCamera(float percent, ref Camera cam, ref Transform trans, SkillCamera lastCam)
	{
		Vector3 position = trans.position;
		position = EW2U4Xf.AngleAxis(_horizontalRotation * percent + lastCam._horizontalRotation * (1f - percent), Vector3.up) * position;
		position = EW2U4Xf.AngleAxis(_verticalRotation * percent + lastCam._verticalRotation * (1f - percent), Vector3.Cross(Vector3.up, EW2U4Xf.Normalized(position))) * position;
		position += EW2U4Xf.Normalized(position) * (_radius * percent + lastCam._radius * (1f - percent));
		trans.position = position;
		cam.fieldOfView = Mathf.Lerp(lastCam._fieldOfView, _fieldOfView, percent);
	}
}
