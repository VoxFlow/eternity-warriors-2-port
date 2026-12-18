using System.Collections;
using System.Collections.Generic;
using EW2;
using UnityEngine;

public class TowerSelectButtonController : MonoBehaviour
{
	public UIButton _selectButton;

	public string _towerId;

	public Transform _anchor;

	public SpriteText _towerName;

	public SpriteText _towerUnlockRequirementText;

	public PackedSprite _lockIcon;

	public bool _isDungeon;

	public Camera _mainCamera;

	private Camera _uiCamera;

	private Transform _transform;

	public SpriteText _playersOnlineText;

	private Dictionary<string, int> _lobbyPlayerOnlineDic;

	private int _playerOnlineTotalCountInTower;

	private bool _locked;

	private void Awake()
	{
		_transform = base.transform;
		_uiCamera = UIManager.mainCamera;
		_lobbyPlayerOnlineDic = new Dictionary<string, int>();
	}

	private void OnDestroy()
	{
		StopCoroutine("UpdatePlayerCountInLobbies");
		_lobbyPlayerOnlineDic.Clear();
		_lobbyPlayerOnlineDic = null;
	}

	public void RefreshLockStats()
	{
		TowerData towerData = GameManager.Instance.GetTowerData(_towerId);
		if (GameManager.Instance.PlayerProfile.IsTowerUnLocked(_towerId))
		{
			_selectButton.controlIsEnabled = true;
			_selectButton.AddInputDelegate(OnButtonTapped);
			_selectButton.Data = _towerId;
			_locked = false;
			if (towerData._recommendLevel == 0)
			{
				_towerUnlockRequirementText.Text = string.Empty;
			}
			else
			{
				_towerUnlockRequirementText.Text = string.Format(LanguageTextManager.GetString("IDS_RECOMMENDED_LEVEL"), towerData._recommendLevel);
			}
		}
		else
		{
			if (_isDungeon)
			{
				string format = LanguageTextManager.GetString(towerData.unlockDescStringId);
				_towerUnlockRequirementText.Text = string.Format(format, towerData._unlockLevel);
			}
			else
			{
				string format2 = LanguageTextManager.GetString(towerData.unlockDescStringId);
				string towerName = GameManager.Instance.GetTowerName(towerData.preTowerId);
				_towerUnlockRequirementText.Text = string.Format(format2, towerName);
			}
			_locked = true;
			_selectButton.Data = null;
			_selectButton.controlIsEnabled = false;
		}
		_towerName.Text = GameManager.Instance.GetTowerName(_towerId);
	}

	private void Start()
	{
		if (null != GameManager.Instance)
		{
			RefreshLockStats();
		}
	}

	public void Show(bool show)
	{
		if (show)
		{
			_towerUnlockRequirementText.Hide(false);
			_towerName.Hide(false);
			_selectButton.Hide(false);
			_selectButton.controlIsEnabled = !_locked;
			_lockIcon.Hide(!_locked);
		}
		else
		{
			_towerUnlockRequirementText.Hide(true);
			_towerName.Hide(true);
			_selectButton.Hide(true);
			_lockIcon.Hide(true);
			_selectButton.controlIsEnabled = false;
		}
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay || PGSNetworkManager.UsingPGS)
		{
			_playersOnlineText.Hide(true);
			return;
		}
		_towerUnlockRequirementText.Hide(true);
		_playersOnlineText.Hide(false);
		if (show)
		{
			StartCoroutine("UpdatePlayerCountInLobbies");
		}
		else
		{
			StopCoroutine("UpdatePlayerCountInLobbies");
		}
	}

	private void OnEventDisconnectFromServer()
	{
		StopCoroutine("UpdatePlayerCountInLobbies");
	}

	private IEnumerator UpdatePlayerCountInLobbies()
	{
		MatchMakingData data = GameManager.Instance.GetMatchMakingData(_towerId);
		while (true)
		{
			_playerOnlineTotalCountInTower = 0;
			if (PhotonNetwork.Lobbies != null)
			{
				_lobbyPlayerOnlineDic.Clear();
				foreach (LobbyInfo lobbyInfo in PhotonNetwork.Lobbies)
				{
					_lobbyPlayerOnlineDic[lobbyInfo.Name] = lobbyInfo.UserCount;
				}
				if (_lobbyPlayerOnlineDic.ContainsKey(_towerId))
				{
					_playerOnlineTotalCountInTower = _lobbyPlayerOnlineDic[_towerId];
				}
				if (data != null)
				{
					EW2.LobbyInfo[] lobbyInfo2 = data._lobbyInfo;
					foreach (EW2.LobbyInfo lobbyInfo3 in lobbyInfo2)
					{
						if (_lobbyPlayerOnlineDic.ContainsKey(lobbyInfo3._lobbyID))
						{
							_playerOnlineTotalCountInTower += _lobbyPlayerOnlineDic[lobbyInfo3._lobbyID];
						}
					}
				}
			}
			_playersOnlineText.Text = string.Format(LanguageTextManager.GetString("IDS_PLAYERS_ONLINE"), _playerOnlineTotalCountInTower);
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
	}

	private void LateUpdate()
	{
		if (_mainCamera != null && _uiCamera != null && _anchor != null)
		{
			Vector3 position = _mainCamera.WorldToViewportPoint(_anchor.position);
			position.z = 200f;
			Vector3 vector = _uiCamera.ViewportToWorldPoint(position);
			_transform.position = new Vector3(vector.x, vector.y, _transform.position.z);
			if (!_locked)
			{
				_selectButton.SetSize(_selectButton.width, _selectButton.height);
			}
		}
	}

	public void OnButtonTapped(ref POINTER_INFO ptr)
	{
		if (ptr.evt != POINTER_INFO.INPUT_EVENT.TAP)
		{
			return;
		}
		string text = (string)ptr.targetObj.Data;
		if (text == null || !(null != GameManager.Instance))
		{
			return;
		}
		GameManager.Instance.SelectedTowerId = text;
		if ((text == "dungeon_05" || text == "dungeon_05_h") && !GameManager.Instance.IsServerTimeValid())
		{
			GameManager.Instance.requestServerTime();
			PopupManager.Instance.showMessClosePopup(LanguageTextManager.GetString("IDS_GET_SERVER_TIME_ERROR"));
		}
		else if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			HomeUIController.Instance.GoToLevelSelect();
		}
		else
		{
			HomeUIController.Instance.OnShowLobbyUI();
		}
		if (!AirPlayManager.Instance.SplitScreenEnabled && GameManager.Instance.SelectedGameMode != GameManager.GameMode.Multiplay)
		{
			if (text == "dungeon_04")
			{
				PluginManager.Instance.ShowPlayHaven("dragon_lair_launch");
			}
			if (text == "dungeon_05")
			{
				PluginManager.Instance.ShowPlayHaven("boss_rush_launch");
			}
		}
	}
}
