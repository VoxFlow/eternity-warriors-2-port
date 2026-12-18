using UnityEngine;

public class RoomCardBoxController : MonoBehaviour
{
	private string _roomID;

	public SpriteText _roomName;

	public SpriteText _levelName;

	public SpriteText _stageName;

	public SpriteText _membersInfo;

	public UIButton _joinButton;

	public SpriteText _playerLevelText;

	public Transform _titleIconAnchor;

	private string guid;

	private bool _isLocked;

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
		_joinButton.Text = LanguageTextManager.GetString("IDS_JOIN");
		_roomName.Text = string.Empty;
		_stageName.Text = string.Empty;
		_levelName.Text = string.Empty;
		_membersInfo.Text = string.Empty;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void OnJoin()
	{
		NetworkManager.Instance._multiConnMode = NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE;
		NetworkManager.Instance.JoinRoom(_roomID, guid);
	}

	private void OnEnable()
	{
	}
}
