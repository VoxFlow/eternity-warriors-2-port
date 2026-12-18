using Glu.Plugins.ASocial;
using UnityEngine;

public class PGSLobbyController : MonoBehaviour
{
	private static PGSLobbyController _instance;

	public SpriteText _title;

	public SpriteText _autoMatchButtonText;

	public UIButton _inviteFriendsButton;

	public UIButton _viewInvitesButton;

	public UIButton _createRoomButton;

	public static PGSLobbyController Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = Object.Instantiate(Resources.Load("PGSLobbyPanel")) as GameObject;
				HomeUIController.Instance._panelManager.AddChild(gameObject);
				_instance = gameObject.GetComponent("PGSLobbyController") as PGSLobbyController;
			}
			return _instance;
		}
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		Logger.log(LOG_TYPE.Normal, "PSGLobby OnDestroy()");
		_instance = null;
	}

	public void Show()
	{
		_instance.gameObject.SetActive(true);
		_title.Text = LanguageTextManager.GetString("IDS_LOBBY");
		_autoMatchButtonText.Text = LanguageTextManager.GetString("IDS_QUICK_JOIN");
		_inviteFriendsButton.Text = LanguageTextManager.GetString("IDS_INVITES_FRIEND");
		_inviteFriendsButton.methodToInvoke = "InviteFriends";
		_inviteFriendsButton.scriptWithMethodToInvoke = this;
		_viewInvitesButton.Text = LanguageTextManager.GetString("IDS_VIEW_INVITES");
		_createRoomButton.Text = LanguageTextManager.GetString("IDS_MASSAGE_CREATING_ROOM_ANDROID");
		HandControl componentInChildren = this.GetComponentInChildrenU4<HandControl>();
		if ((bool)componentInChildren && (bool)IGMPadCtrlManager.Instance)
		{
			IGMPadCtrlManager.Instance.CurPadCtrl = componentInChildren;
		}
	}

	public void BackToMainMenu()
	{
		HomeUIController.Instance.isShowingTowerSelect = false;
		HomeUIController.Instance.isShowingStageSelect = false;
		HomeUIController.Instance.isShowingMultiplayerRoom = false;
		HomeUIController.Instance.isShowingMultiplayLobby = false;
		HomeUIController.Instance.GoToHome();
	}

	private void AutoMatch()
	{
		Debug.Log("AutoMatch");
		if (!PlayGameServices.IsSignedIn)
		{
			PlayGameServices.SignIn();
		}
		else
		{
			PGSNetworkManager.Instance.AutoMatch();
		}
	}

	private void createRoom()
	{
		Debug.Log("createRoom");
		PGSNetworkManager.Instance.Reset();
		PGSNetworkManager.Instance._isAutoMatchMode = true;
		GoToCreateRoom();
	}

	private void InviteFriends()
	{
		Debug.Log("InviteFriends");
		PGSNetworkManager.Instance.Reset();
		PGSNetworkManager.Instance._isAutoMatchMode = false;
		GoToCreateRoom();
	}

	private void ViewInvites()
	{
		Debug.Log("ViewInvites");
		PlayGameServices.ViewInvites();
	}

	public void GoToCreateRoom()
	{
		RoomController.Instance.Clear();
		HomeUIController.Instance.GoToStageSelect();
	}
}
