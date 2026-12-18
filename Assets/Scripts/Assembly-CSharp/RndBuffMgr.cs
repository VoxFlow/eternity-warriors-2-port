using Glu.Plugins.ASocial;
using UnityEngine;

public class RndBuffMgr : MonoBehaviour
{
	public int ID;

	public float reactiveIntervalMin;

	public float reactiveIntervalMax;

	private bool _isActive;

	private float _timeInterval;

	private MechanismBuff[] rndBuffArr;

	private PhotonView _photonView;

	public PhotonView PhotonView
	{
		get
		{
			if (_photonView == null)
			{
				_photonView = GetComponent<PhotonView>();
			}
			return _photonView;
		}
	}

	private void Awake()
	{
		if (NetworkManager.Instance.IsPhotonEnabled)
		{
			PhotonView.viewID = 3 + ID;
			PhotonView.synchronization = ViewSynchronization.Off;
			base.GetComponent<NetworkView>().enabled = false;
		}
	}

	private void Start()
	{
		rndBuffArr = this.GetComponentsInChildrenU4<MechanismBuff>();
		for (int i = 0; i < rndBuffArr.Length; i++)
		{
			rndBuffArr[i].Mgr = this;
			rndBuffArr[i].ID = i;
		}
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.IsMasterClient)
		{
			Reset();
		}
		else
		{
			Reset();
		}
	}

	private void Update()
	{
		if ((bool)CombatController.Instance && CombatController.Instance.IsLevelStart && !_isActive)
		{
			if (_timeInterval < Time.deltaTime)
			{
				_timeInterval = 0f;
				OnActive();
			}
			else
			{
				_timeInterval -= Time.deltaTime;
			}
		}
	}

	private void OnActive()
	{
		_isActive = true;
		int num = Random.Range(0, rndBuffArr.Length);
		int randomBuffIdx = rndBuffArr[num].GetRandomBuffIdx();
		if (PGSNetworkManager.Instance.IsMultiplayerMode)
		{
			if (NetworkManager.IsMasterClient)
			{
				Packet packet = Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, base.gameObject.name, GetComponent<RndBuffMgr>().name, "OnRPCActiveRndBuff", ID, num, randomBuffIdx);
				packet.SendPacket(true);
				OnRPCActiveRndBuff(ID, num, randomBuffIdx);
			}
		}
		else
		{
			OnRPCActiveRndBuff(ID, num, randomBuffIdx);
		}
	}

	public void Reset()
	{
		_timeInterval = Random.Range(reactiveIntervalMin, reactiveIntervalMax);
		_isActive = false;
	}

	private void OnRPCActiveRndBuff(int ownerID, int id, int buff_type_idx)
	{
		if (ID == ownerID)
		{
			rndBuffArr[id].SendMessage("OnActiveByIdx", buff_type_idx);
		}
	}

	public void SendRPC(string methodName, RPCMode mode, params object[] args)
	{
		if (NetworkManager.Instance.IsPhotonEnabled)
		{
			PhotonTargets target;
			switch (mode)
			{
			case RPCMode.All:
				target = PhotonTargets.All;
				break;
			case RPCMode.AllBuffered:
				target = PhotonTargets.AllBuffered;
				break;
			case RPCMode.Others:
				target = PhotonTargets.Others;
				break;
			case RPCMode.OthersBuffered:
				target = PhotonTargets.OthersBuffered;
				break;
			case RPCMode.Server:
				target = PhotonTargets.MasterClient;
				break;
			default:
				target = PhotonTargets.All;
				break;
			}
			PhotonView.RPC(methodName, target, args);
		}
		else
		{
			base.GetComponent<NetworkView>().RPC(methodName, mode, args);
		}
	}
}
