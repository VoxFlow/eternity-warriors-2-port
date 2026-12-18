using System.Collections;
using UnityEngine;

public class MechanismSimple : MonoBehaviour
{
	public Animation anim;

	public Animation animDoorVortex;

	public float cameraInterval;

	public GameObject _lightingEnabledModel;

	public GameObject _normalModel;

	private void Start()
	{
		if ((bool)_lightingEnabledModel)
		{
			_lightingEnabledModel.SetActive(true);
			_normalModel.SetActive(false);
		}
	}

	private void Update()
	{
	}

	private void OnDoorActive()
	{
		if ((bool)_lightingEnabledModel)
		{
			_lightingEnabledModel.SetActive(false);
			_normalModel.SetActive(true);
		}
		StartCoroutine(OnDoorOpen());
	}

	private void OnDoorClose()
	{
		ChangeDoorState(false);
	}

	private IEnumerator OnDoorOpen()
	{
		ChangeDoorState(true);
		SoundManager.Instance.PlaySoundEffect("door_open");
		anim.Play("open");
		string message = LanguageTextManager.GetString("IDS_DOOR_OPEN");
		MessageController.Instance.AddMessage(message, MessageController.Instance.SHOW_INTERVAL, true);
		float animationDuraction = anim.GetClip("open").length;
		yield return new EW2U4WaitForSeconds(animationDuraction + 1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		CameraController.Inst().SetFeatureCamera(null, cameraInterval, null, string.Empty);
		yield return new EW2U4WaitForSeconds(cameraInterval); // CD-041: Unity 4.2.1 WaitForSeconds frame
	}

	private void ChangeDoorState(bool open)
	{
		GameObject gameObject = _normalModel.transform.Find("doorMesh").gameObject;
		if (open)
		{
			CombatController.Instance.StopTimer(EW_Timer.WAVE_LIMITED);
			CombatController.Instance._hud.SetTimer(-1f);
			gameObject.GetComponent<Collider>().enabled = false;
			CombatController.Instance.SetDoorArrow(gameObject.transform);
		}
		else
		{
			gameObject.GetComponent<Collider>().enabled = true;
			CombatController.Instance.RemoveDoorArrow();
		}
	}
}
