using UnityEngine;

[AddComponentMenu("Network Sync/Component Controller")]
public class NetworkComponentController : MonoBehaviour
{
	protected Transform _transform;

	public GameObject _photonSyncCom;

	public GameObject _networkSyncCom;

	public PhotonView _thisPhotonViewRPC;

	public PhotonView _thisPhotonViewReliable;

	public PhotonView _thisPhotonViewUnreliable;

	public NetworkView _thisNetworkViewRPC;

	public NetworkView _thisNetworkViewReliable;

	public NetworkView _thisNetworkViewUnreliable;

	private NetworkSyncController[] syncControllers;

	private static int instanceCount;

	public string ownerID;

	public string guid;

	private IObjectEW _observer;

	public bool lerpEnabled;

	public string strViewID
	{
		get
		{
			if (NetworkManager.Instance.IsPhotonEnabled)
			{
				return _thisPhotonViewRPC.viewID.ToString();
			}
			return _thisNetworkViewRPC.viewID.ToString();
		}
	}

	public IObjectEW Observer
	{
		get
		{
			return _observer;
		}
	}

	public void Reset()
	{
		NetworkSyncController[] array = syncControllers;
		foreach (NetworkSyncController networkSyncController in array)
		{
			networkSyncController.Start();
		}
	}

	private void Awake()
	{
		_transform = base.transform;
		syncControllers = this.GetComponentsInChildrenU4<NetworkSyncController>();
	}

	private void Start()
	{
		if (NetworkManager.Instance.IsPhotonEnabled)
		{
			_networkSyncCom.SetActive(false);
		}
		else
		{
			_photonSyncCom.SetActive(false);
		}
	}

	public void SetSyncUpdateLerpEnabled(bool isEnabled)
	{
		NetworkSyncController[] array = syncControllers;
		foreach (NetworkSyncController networkSyncController in array)
		{
			networkSyncController.IsSyncUpdateLerpEnabled = isEnabled;
		}
		lerpEnabled = isEnabled;
	}

	public void BindNetworkViewByPhoton(IObjectEW obj, int reliable_ID, int UnReliable_ID, int RPC_ID)
	{
		_observer = obj;
		Glu.EngineCompat.EW2U4Parent.Set(_transform, obj.gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		obj.Networkcontroller = this;
		_thisPhotonViewReliable.viewID = reliable_ID;
		_thisPhotonViewUnreliable.viewID = UnReliable_ID;
		_thisPhotonViewRPC.viewID = RPC_ID;
		Reset();
		_observer.OnNetworkInstance();
	}

	public void BindNetworkViewByUnity(IObjectEW obj, NetworkViewID reliable_ID, NetworkViewID UnReliable_ID, NetworkViewID RPC_ID)
	{
		_observer = obj;
		Glu.EngineCompat.EW2U4Parent.Set(_transform, obj.gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		obj.Networkcontroller = this;
		_thisNetworkViewReliable.viewID = reliable_ID;
		_thisNetworkViewUnreliable.viewID = UnReliable_ID;
		_thisNetworkViewRPC.viewID = RPC_ID;
		Reset();
		_observer.OnNetworkInstance();
	}

	public void BindNetworkObject(IObjectEW obj)
	{
		_observer = obj;
		Glu.EngineCompat.EW2U4Parent.Set(_transform, obj.gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		obj.Networkcontroller = this;
		Reset();
		_observer.OnNetworkInstance();
	}
}
