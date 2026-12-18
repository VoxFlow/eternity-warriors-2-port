using System.Collections;
using Glu.Plugins.ASocial;
using UnityEngine;

public class RoomController : MonoBehaviour
{
	private static RoomController _instance;

	public PlayerCardListController _playerListController;

	public SpriteText _roomNameText;

	public SpriteText _levelNameText;

	public SpriteText _stageNameText;

	public GameObject _gcRoomNameText;

	public GameObject _startButton;

	public SpriteText _startButtonText;

	public SpriteText _waitingText;

	public PackedSprite _infoBG;

	public PackedSprite _infoLine;

	public HandControl handCtrl;

	public static RoomController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(RoomController)) as RoomController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		_startButtonText.Text = LanguageTextManager.GetString("IDS_START");
		_waitingText.Text = string.Empty;
	}

	public void Clear()
	{
		_roomNameText.Text = string.Empty;
		_levelNameText.Text = string.Empty;
		_stageNameText.Text = string.Empty;
		_waitingText.Text = string.Empty;
		_playerListController.ResetData();
	}

	public void Show()
	{
		_infoBG.GetComponent<Renderer>().enabled = true;
		_infoLine.GetComponent<Renderer>().enabled = true;
		_playerListController.Show();
		if (PGSNetworkManager.UsingPGS)
		{
			if (_gcRoomNameText != null)
			{
				_gcRoomNameText.GetComponent<Renderer>().enabled = false;
			}
			foreach (PlayGameServices.Participant participant in PlayGameServices.Participants)
			{
				if (participant.IsRoomCreator)
				{
					_roomNameText.Text = string.Format(LanguageTextManager.GetString("IDS_ROOM"), participant.DisplayName);
				}
			}
			if (!PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator)
			{
				_waitingText.Text = LanguageTextManager.GetString("IDS_MULTI_WAIT_HOST");
			}
			NetworkManager.RoomCustomPropertiesType roomCustomPropertiesType = NetworkManager.RoomCustomPropertiesType.INVALID;
			Hashtable roomInfo = PGSNetworkManager.Instance.RoomInfo;
			string text = string.Empty;
			foreach (string key in roomInfo.Keys)
			{
				if (key == NetworkManager.RoomCustomPropertiesType.LevelID.ToString())
				{
					roomCustomPropertiesType = NetworkManager.RoomCustomPropertiesType.LevelID;
				}
				string text3 = roomInfo[key].ToString();
				if (roomCustomPropertiesType == NetworkManager.RoomCustomPropertiesType.LevelID)
				{
					text = text3;
				}
			}
			string strTowerName = null;
			string strLevelName = null;
			string strDifficulty = null;
			if (!GameManager.Instance.ResolveLevelInfo(text, out strTowerName, out strLevelName, out strDifficulty))
			{
				Logger.logError(LOG_TYPE.Normal, "Dont have that level = " + text);
				BackToLobby();
			}
			_levelNameText.Text = strTowerName;
			_stageNameText.Text = strLevelName;
			return;
		}
		RoomInfo room = PhotonNetwork.room;
		if (NetworkManager.Instance != null && NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			if (_gcRoomNameText != null)
			{
				_gcRoomNameText.GetComponent<Renderer>().enabled = true;
			}
			string empty = string.Empty;
			if (NetworkManager.Instance._isGCHost)
			{
				empty = string.Format(LanguageTextManager.GetString("IDS_ROOM"), GameCenterBinding.playerAlias());
				SetGCRoomNameText(empty, 0.8f);
			}
			else
			{
				empty = string.Format(LanguageTextManager.GetString("IDS_ROOM"), NetworkManager.Instance.MatchClientAlias);
				SetGCRoomNameText(empty, 0.8f);
			}
		}
		else
		{
			if (_gcRoomNameText != null)
			{
				_gcRoomNameText.GetComponent<Renderer>().enabled = false;
			}
			_roomNameText.Text = string.Format(LanguageTextManager.GetString("IDS_ROOM"), NetworkManager.Instance.GetPlayerNameFull(room.name));
		}
		string text4 = string.Empty;
		foreach (string key2 in room.customProperties.Keys)
		{
			if (key2 == NetworkManager.RoomCustomPropertiesType.LevelID.ToString())
			{
				string text6 = room.customProperties[key2].ToString();
				text4 = text6;
				break;
			}
		}
		string strTowerName2 = null;
		string strLevelName2 = null;
		string strDifficulty2 = null;
		if (!GameManager.Instance.ResolveLevelInfo(text4, out strTowerName2, out strLevelName2, out strDifficulty2))
		{
			Logger.logError(LOG_TYPE.Normal, "Dont have that level = " + text4);
			BackToLobby();
		}
		if (!NetworkManager.Instance.IsPVPEnabled)
		{
			_levelNameText.Text = strTowerName2;
			_stageNameText.Text = strLevelName2;
		}
		else
		{
			_infoBG.GetComponent<Renderer>().enabled = false;
			_infoLine.GetComponent<Renderer>().enabled = false;
		}
		if (!NetworkManager.IsMasterClient)
		{
			_waitingText.Text = LanguageTextManager.GetString("IDS_MULTI_WAIT_HOST");
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
	}

	public void Hide()
	{
		_playerListController.Hide();
	}

	public void BackToLobby()
	{
		HomeUIController.Instance.isShowingMultiplayerRoom = false;
		HomeUIController.Instance.isShowingStageSelect = false;
		HomeUIController.Instance.isShowingTowerSelect = false;
		if (PGSNetworkManager.UsingPGS)
		{
			PGSNetworkManager.Instance.Reset();
			PopupManager.Instance.Close();
			HomeUIController.Instance.DoGoToLobby();
			return;
		}
		_playerListController.Hide();
		PopupManager.Instance.Close();
		NetworkManager.Instance.LeaveRoom();
		IntentionManager.Instance.NetState = IntentionManager.NetworkState.none;
		PluginManager.Instance.trackBackRoom();
		if (NetworkManager.Instance._multiConnMode != NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			if (!NetworkManager.Instance.IsPVPEnabled)
			{
				HomeUIController.Instance.DoGoToLobby();
			}
			else
			{
				HomeUIController.Instance.DoGotoPVPLobby();
			}
		}
		else if (!NetworkManager.Instance.IsPVPEnabled)
		{
			HomeUIController.Instance.DoToGCLobby();
		}
		else
		{
			HomeUIController.Instance.DoGotoPVPLobby();
		}
	}

	private void StartLevel()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_fight");
			NetworkManager.Instance.StartLevel();
			return;
		}
		SoundManager.Instance.PlaySoundEffect("ui_button_fight");
		PhotonNetwork.room.open = false;
		PhotonNetwork.room.visible = false;
		NetworkManager.Instance.StartLevel();
	}

	public void SetGCRoomNameText(string nickName, float scale)
	{
	}
}
