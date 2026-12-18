using UnityEngine;

public class SkillCameraEditorScene : MonoBehaviour
{
	public CameraController Controller;

	public string PrevewSkill;

	protected bool isStarted;

	private void Start()
	{
		isStarted = false;
	}

	private void Update()
	{
		if (!isStarted && Controller != null && Controller.skillCamera != null && Controller.skillCamera._skillCameraList != null)
		{
			int index = Controller.skillCamera.GetIndex(PrevewSkill);
			Controller.PreviewSkillCamera(index);
			isStarted = true;
		}
	}
}
