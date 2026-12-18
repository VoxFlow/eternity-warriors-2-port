using UnityEngine;

public class Billboard : MonoBehaviour
{
	public bool _isAxisRelatived;

	public bool _isVerticalRotate;

	protected Vector3 _axisMask;

	protected Transform _parentTrans;

	protected Transform _grandparentTrans;

	private void Start()
	{
		_axisMask = Vector3.one;
		if (_isAxisRelatived)
		{
			if (_isVerticalRotate)
			{
				_axisMask.x = 0f;
			}
			else
			{
				_axisMask.y = 0f;
			}
		}
		_parentTrans = base.gameObject.transform.parent.transform;
	}

	private void Update()
	{
		CameraController cameraController = CameraController.Inst();
		if (cameraController != null)
		{
			Transform transform = cameraController.MainCamera.gameObject.transform;
			Vector3 a = _parentTrans.worldToLocalMatrix.MultiplyPoint(transform.position);
			a = Vector3.Scale(a, _axisMask);
			Quaternion localRotation = EW2U4Xf.FromToRotation(Vector3.forward, a);
			EW2U4Xf.SetLocalRot(base.gameObject.transform, localRotation);
		}
	}
}
