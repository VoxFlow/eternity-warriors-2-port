using UnityEngine;

public class NetworkSyncController : MonoBehaviour
{
	protected struct SyncData
	{
		public Vector3 pos;

		public Quaternion rotation;
	}

	protected const int _smooth = 5;

	protected bool _isSyncUpdateLerpEnabled;

	protected SyncData _syncDataSend;

	protected SyncData _syncDataRecv;

	protected Transform _transform;

	public NetworkComponentController networkController;

	public bool IsSyncUpdateLerpEnabled
	{
		set
		{
			_isSyncUpdateLerpEnabled = value;
		}
	}

	protected IObjectEW _obj
	{
		get
		{
			return networkController.Observer;
		}
	}

	protected ActionController _controller
	{
		get
		{
			return (ActionController)networkController.Observer;
		}
	}

	public virtual void Awake()
	{
		_transform = base.transform;
		_syncDataSend = default(SyncData);
		_syncDataRecv = default(SyncData);
	}

	public virtual void Start()
	{
		_isSyncUpdateLerpEnabled = true;
		_syncDataSend.pos = Vector3.zero;
		_syncDataSend.rotation = Quaternion.identity;
		_syncDataRecv.pos = Vector3.zero;
		_syncDataRecv.rotation = Quaternion.identity;
	}

	public void bind()
	{
	}

	public virtual void Update()
	{
		if (!(_syncDataRecv.pos == Vector3.zero) && !(_syncDataRecv.rotation == Quaternion.identity))
		{
		}
	}

	protected virtual void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			_syncDataSend.pos = _controller.thisTransform.position;
			_syncDataSend.rotation = EW2U4Xf.Rot(_controller.thisTransform);
			if (_controller.IsNeedSyncTransfrom())
			{
				stream.Serialize(ref _syncDataSend.pos);
				stream.Serialize(ref _syncDataSend.rotation);
			}
		}
		else if (_controller.IsNeedSyncTransfrom())
		{
			stream.Serialize(ref _syncDataRecv.pos);
			stream.Serialize(ref _syncDataRecv.rotation);
		}
	}

	protected virtual void OnSerializeNetworkView(BitStream stream, NetworkMessageInfo info)
	{
		if (stream.isWriting)
		{
			_syncDataSend.pos = _controller.thisTransform.position;
			_syncDataSend.rotation = EW2U4Xf.Rot(_controller.thisTransform);
			stream.Serialize(ref _syncDataSend.pos);
			stream.Serialize(ref _syncDataSend.rotation);
		}
		else
		{
			stream.Serialize(ref _syncDataRecv.pos);
			stream.Serialize(ref _syncDataRecv.rotation);
			_isSyncUpdateLerpEnabled = true;
		}
	}
}
