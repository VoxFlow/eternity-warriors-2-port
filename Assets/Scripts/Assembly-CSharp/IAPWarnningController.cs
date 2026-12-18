using System.Collections;
using UnityEngine;

public class IAPWarnningController : MonoBehaviour
{
	private bool _firstBoot = true;

	public IEnumerator Start()
	{
		yield return null;
		if (_firstBoot)
		{
			string warnningMessage = "THIS GAME IS FREE TO PLAY, BUT YOU CAN CHOOSE TO PAY FOR SOME EXTRA THINGS. YOU CAN DISABLE IN-APP PURCHASING BY ADJUSING YOUR DEVICE SETTINGS.";
			string buttonText = "Continue";
			PopupManager.Instance.ShowGeneralPopup(warnningMessage, buttonText, this, "GoToGame");
		}
		else
		{
			GoToGame();
		}
	}

	private void Update()
	{
	}

	private void GoToGame()
	{
		if (TutorialManager.Instance.IsTutorialLevelFinish)
		{
			TutorialManager.Instance.IsTutorialLevel = false;
			GameManager.Instance.GotoState(GameManager.State.HOME);
			return;
		}
		GameManager.Instance.IsSinglePlayer = true;
		if ((bool)NetworkManager.Instance)
		{
			NetworkManager.Instance._isServer = false;
		}
		TutorialManager.Instance.IsTutorialLevel = true;
		GameManager.Instance.SelectedStageId = GameManager.Instance.LevelManager.GetTutorialLevel();
		GameManager.Instance.GotoState(GameManager.State.COMBAT);
	}
}
