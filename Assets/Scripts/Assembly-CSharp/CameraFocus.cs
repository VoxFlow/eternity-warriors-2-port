using System.Collections;
using UnityEngine;

public class CameraFocus : MonoBehaviour
{
	public float _cameraStayTimeSecond = 1f;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnLookAt()
	{
		StartCoroutine(OnHandleStay());
	}

	private IEnumerator OnHandleStay()
	{
		yield return new EW2U4WaitForSeconds(_cameraStayTimeSecond); // CD-041: Unity 4.2.1 WaitForSeconds frame
		CombatController.Instance.UpdateCameraCutScene();
	}

	private void OnLookAtAndHandleSpawnEnemy()
	{
		StartCoroutine(OnDelayCameraBackToPlayer());
	}

	private void OnLookAtInBattleEnd()
	{
		CombatController.Instance.EndCameraCutScene();
		StartCoroutine(OnDelayCameraBackToPlayer());
	}

	private IEnumerator OnDelayCameraBackToPlayer()
	{
		yield return new EW2U4WaitForSeconds(_cameraStayTimeSecond); // CD-041: Unity 4.2.1 WaitForSeconds frame
		CombatController.Instance.CameraBackToPlayer();
	}

	private void OnPVPLookAtBegin()
	{
		StartCoroutine(OnDelayCameraBackToPlayer());
	}

	private void OnPVPLookAtNextRound()
	{
	}
}
