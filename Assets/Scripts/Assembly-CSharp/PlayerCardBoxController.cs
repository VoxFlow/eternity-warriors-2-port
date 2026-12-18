using System.Collections;
using Glu.Plugins.ASocial;
using UnityEngine;

public class PlayerCardBoxController : MonoBehaviour
{
	public SpriteText _NIDText;

	public SpriteText _playerName;

	public SpriteText _playerLevel;

	public GameObject _playerProfilePhoto;

	public GameObject _playerNamePic;

	public Transform _titleIconAnchor;

	public GCUI _gcName;

	private bool _initialized;

	private void Start()
	{
		if (_playerProfilePhoto != null)
		{
			_playerProfilePhoto.SetActive(false);
		}
		_playerName.Hide(false);
		if (_playerProfilePhoto != null)
		{
			_playerProfilePhoto.SetActive(false);
		}
		if (_playerNamePic != null)
		{
			_playerNamePic.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		_initialized = false;
	}

	private void Update()
	{
	}

	public void ResetPrefab()
	{
		_initialized = false;
		_playerName.Hide(false);
		if (_playerProfilePhoto != null)
		{
			_playerProfilePhoto.SetActive(false);
		}
		if (_playerNamePic != null)
		{
			_playerNamePic.SetActive(false);
		}
	}

	public void SetupPlayerCard(PlayGameServices.Participant participant)
	{
		if (string.IsNullOrEmpty(participant.ParticipantID))
		{
			return;
		}
		Logger.log(LOG_TYPE.Normal, "*** SetupPlayerCard() for Player with Display Name = " + participant.DisplayName);
		_playerName.Text = participant.DisplayName;
		NetworkManager.PlayerCustomPropertiesType playerCustomPropertiesType = NetworkManager.PlayerCustomPropertiesType.INVALID;
		Hashtable hashtable = null;
		hashtable = ((!(participant.ParticipantID == PlayGameServices.ParticipantID)) ? ((Hashtable)PGSNetworkManager.Instance.ParticipantsInfo[participant.ParticipantID]) : PGSNetworkManager.Instance.PlayerInfo);
		foreach (string key in hashtable.Keys)
		{
			if (key == NetworkManager.PlayerCustomPropertiesType.Level.ToString())
			{
				playerCustomPropertiesType = NetworkManager.PlayerCustomPropertiesType.Level;
			}
			else if (key == NetworkManager.PlayerCustomPropertiesType.Title.ToString())
			{
				playerCustomPropertiesType = NetworkManager.PlayerCustomPropertiesType.Title;
			}
			string text2 = (string)hashtable[key];
			switch (playerCustomPropertiesType)
			{
			case NetworkManager.PlayerCustomPropertiesType.Level:
				_playerLevel.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL"), text2);
				break;
			case NetworkManager.PlayerCustomPropertiesType.Title:
			{
				DragonTitleData dragonTitleData = GameManager.Instance.GetDragonTitleData(text2);
				if (null != _titleIconAnchor)
				{
					Transform transform = _titleIconAnchor.Find("icon");
					if (null != transform)
					{
						Object.Destroy(transform.gameObject);
					}
					GameObject gameObject = Object.Instantiate(dragonTitleData.PicPrefab) as GameObject;
					gameObject.name = "icon";
					Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _titleIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
					gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
				}
				break;
			}
			}
		}
	}

	public void SetupPlayerCard(PhotonPlayer player)
	{
		if (player != null)
		{
			_playerName.Text = NetworkManager.Instance.GetPlayerNameFull(player.name);
			_playerLevel.Text = string.Empty;
			NetworkManager.PlayerCustomPropertiesType playerCustomPropertiesType = NetworkManager.PlayerCustomPropertiesType.INVALID;
			{
				foreach (string key in player.customProperties.Keys)
				{
					if (key == NetworkManager.PlayerCustomPropertiesType.Level.ToString())
					{
						playerCustomPropertiesType = NetworkManager.PlayerCustomPropertiesType.Level;
					}
					else if (key == NetworkManager.PlayerCustomPropertiesType.Title.ToString())
					{
						playerCustomPropertiesType = NetworkManager.PlayerCustomPropertiesType.Title;
					}
					string arg = (string)player.customProperties[key];
					switch (playerCustomPropertiesType)
					{
					case NetworkManager.PlayerCustomPropertiesType.Level:
						_playerLevel.Text = string.Format(LanguageTextManager.GetString("IDS_LEVEL"), arg);
						break;
					}
				}
				return;
			}
		}
		_playerName.Text = LanguageTextManager.GetString("IDS_WAITING");
		_playerLevel.Text = string.Empty;
	}

	public void SetGCProfilePhotoAndName(string playerId, string playerName)
	{
		if (!_initialized)
		{
			_initialized = true;
			_playerName.Text = LanguageTextManager.GetString("IDS_PVP_GC_NAME_ERROR");
			if (_gcName != null)
			{
				_gcName.GCIds = new string[1] { playerId };
				_gcName.load(true);
			}
		}
	}
}
