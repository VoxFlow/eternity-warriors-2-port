using System.Collections.Generic;
using UnityEngine;

public class RoomCardListController : MonoBehaviour
{
	public GameObject _roomCardBoxPrefab;

	public int _roomCountPerPage = 9;

	private int _randomRoomCount;

	private bool _isLocked;

	private float _refreshTimeInterval;

	private UIPageScrollList _roomlist;

	private IList<RoomInfo> _roomsInfo;

	private GameObject _roomCardBox;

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

	public IList<RoomInfo> RoomsInfo
	{
		get
		{
			return _roomsInfo;
		}
	}
}
