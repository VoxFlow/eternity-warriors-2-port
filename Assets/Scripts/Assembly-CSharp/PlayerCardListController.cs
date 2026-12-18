using System.Collections;
using System.Collections.Generic;
using Glu.Plugins.ASocial;
using UnityEngine;

public class PlayerCardListController : MonoBehaviour
{
	public GameObject _playerCardBoxPrefab;

	public List<PhotonPlayer> _playerList = new List<PhotonPlayer>();

	private bool _isLocked;

	public List<GameObject> _playerlist;

	private PlayerCardBoxController[] playCardControllers;

	public bool IsLocked
	{
		get
		{
			return _isLocked;
		}
		set
		{
			_isLocked = value;
		}
	}

	private void Awake()
	{
		playCardControllers = new PlayerCardBoxController[_playerlist.Count];
		for (int i = 0; i < _playerlist.Count; i++)
		{
			playCardControllers[i] = _playerlist[i].GetComponent<PlayerCardBoxController>();
			playCardControllers[i].gameObject.SetActive(false);
		}
	}

	private void OnDestory()
	{
		if (!PGSNetworkManager.UsingPGS)
		{
			StopUpdatePlayerList();
		}
	}

	public void Show()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			NetworkManager.Instance.NID = ((!PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator) ? 1 : 0);
			for (int i = 0; i < PlayGameServices.Participants.Count; i++)
			{
				playCardControllers[i].SetupPlayerCard(PlayGameServices.Participants[i]);
				playCardControllers[i].gameObject.SetActive(true);
			}
			if (PGSNetworkManager.Instance.LocalParticipant.IsRoomCreator)
			{
				RoomController.Instance._startButton.SetActive(true);
			}
		}
		else
		{
			ResetData();
			PlayerCardBoxController[] array = playCardControllers;
			foreach (PlayerCardBoxController playerCardBoxController in array)
			{
				playerCardBoxController.ResetPrefab();
			}
			StartUpdatePlayerList();
		}
	}

	public void Hide()
	{
		if (!PGSNetworkManager.UsingPGS)
		{
			StopUpdatePlayerList();
		}
	}

	private void StartUpdatePlayerList()
	{
		StartCoroutine("UpdatePlayerCardList");
	}

	private void StopUpdatePlayerList()
	{
		StopCoroutine("UpdatePlayerCardList");
	}

	public void ResetData()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			return;
		}
		_playerList.Clear();
		int num = 2;
		if (NetworkManager.Instance.IsPVPEnabled && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_DEATHMARCH)
		{
			num = 4;
		}
		for (int i = 0; i < playCardControllers.Length; i++)
		{
			if (i < num)
			{
				playCardControllers[i].SetupPlayerCard(null);
				if (!playCardControllers[i].gameObject.activeSelf)
				{
					playCardControllers[i].gameObject.SetActive(true);
				}
			}
			else if (playCardControllers[i].gameObject.activeSelf)
			{
				playCardControllers[i].gameObject.SetActive(false);
			}
		}
		if (PhotonNetwork.room == null)
		{
			return;
		}
		if (PhotonNetwork.room.playerCount < PhotonNetwork.room.maxPlayers)
		{
			PhotonNetwork.room.open = true;
			if (NetworkManager.Instance._multiConnMode != NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				PhotonNetwork.room.visible = true;
			}
			if (PhotonNetwork.room.playerCount > 1 && PvPManager.Instance.PvPGameMode == PvPManager.PVP_GameMode.PVP_DEATHMARCH)
			{
				if (NetworkManager.IsMasterClient)
				{
					RoomController.Instance._startButton.SetActive(true);
					NetworkManager.Instance._isServer = true;
				}
			}
			else
			{
				RoomController.Instance._startButton.SetActive(false);
			}
		}
		else
		{
			PhotonNetwork.room.open = false;
			if (NetworkManager.Instance._multiConnMode != NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				PhotonNetwork.room.visible = false;
			}
			if (NetworkManager.Instance._isServer)
			{
				RoomController.Instance._startButton.SetActive(true);
			}
		}
	}

	public int CompareIndices(PhotonPlayer p1, PhotonPlayer p2)
	{
		return p1.ID - p2.ID;
	}

	public IEnumerator UpdatePlayerCardList()
	{
		while (true)
		{
			PhotonPlayer[] players = PhotonNetwork.playerList;
			ResetData();
			for (int i = 0; i < players.Length; i++)
			{
				_playerList.Add(players[i]);
			}
			if (_playerList.Count > 0)
			{
				Glu.EngineCompat.EW2U4Sort.Sort(_playerList, CompareIndices); // PORT (CD-038): the shipped corlib's List.Sort order for equal elements
			}
			for (int j = 0; j < _playerList.Count; j++)
			{
				PhotonPlayer player = _playerList[j];
				if (player.isLocal)
				{
					NetworkManager.Instance.NID = j;
				}
				playCardControllers[j].SetupPlayerCard(player);
			}
			yield return null;
		}
	}
}
