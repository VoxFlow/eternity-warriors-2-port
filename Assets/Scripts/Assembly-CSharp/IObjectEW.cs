using System;
using System.Reflection;
using Glu.Plugins.ASocial;
using UnityEngine;

public class IObjectEW : MonoBehaviour
{
	private EW_OBJECT_TYPE _objectType;

	protected AnimationViewer _aniViewer;

	protected bool AniIsOver;

	public float Mass;

	public Material _bodyMaterial;

	public Renderer _bodyRender;

	public Material[] _bodyMaterials;

	public Renderer[] _bodyRenders;

	[HideInInspector]
	public Transform thisTransform;

	[HideInInspector]
	public GameObject thisObject;

	protected NetworkComponentController _networkcontroller;

	public EW_OBJECT_TYPE ObjectType
	{
		get
		{
			return _objectType;
		}
		set
		{
			_objectType = value;
		}
	}

	public AnimationViewer AniViewer
	{
		get
		{
			return _aniViewer;
		}
		set
		{
			_aniViewer = value;
		}
	}

	public NetworkComponentController Networkcontroller
	{
		get
		{
			return _networkcontroller;
		}
		set
		{
			_networkcontroller = value;
		}
	}

	public bool IsMine
	{
		get
		{
			if (GameManager.Instance == null || GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
			{
				return true;
			}
			if (_networkcontroller == null)
			{
				return true;
			}
			if (PGSNetworkManager.UsingPGS)
			{
				if (_networkcontroller.ownerID == PGSNetworkManager.Instance.LocalParticipant.ParticipantID)
				{
					return true;
				}
				return false;
			}
			if (NetworkManager.Instance.IsPhotonEnabled)
			{
				return _networkcontroller._thisPhotonViewRPC.isMine;
			}
			return _networkcontroller._thisNetworkViewRPC.isMine;
		}
	}

	public bool IsNetworkSyncEnabled
	{
		get
		{
			if (PGSNetworkManager.UsingPGS)
			{
				return true;
			}
			return _networkcontroller != null && (_networkcontroller._thisPhotonViewRPC != null || _networkcontroller._thisNetworkViewRPC != null);
		}
	}

	protected virtual void Awake()
	{
		thisTransform = base.transform;
		thisObject = base.gameObject;
	}

	protected void UpdateRender(Renderer[] rd)
	{
		if (rd != null)
		{
			_bodyRenders = rd;
		}
		if (_bodyRender != null && _bodyMaterial != null)
		{
			_bodyRender.material = _bodyMaterial;
		}
		if (_bodyRenders != null && _bodyMaterials != null && _bodyMaterials.Length > 0 && _bodyRenders.Length > 0)
		{
			for (int i = 0; i < _bodyRenders.Length; i++)
			{
				_bodyRenders[i].material = _bodyMaterials[i];
			}
		}
	}

	protected virtual void Start()
	{
	}

	public virtual void Spawn(AttributeList abl, string id)
	{
	}

	public virtual void OnNetworkInstance()
	{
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
			_networkcontroller._thisPhotonViewRPC.RPC(methodName, target, args);
		}
		else if (PGSNetworkManager.UsingPGS)
		{
			Logger.logError(LOG_TYPE.Normal, "TODO TODO TODO... IObjectEW.SendMessage() methodName " + methodName + " for gameobject = " + base.gameObject.name);
		}
		else
		{
			_networkcontroller._thisNetworkViewRPC.RPC(methodName, mode, args);
		}
	}

	public void SendRPC(string gameObjectName, string componentName, string methodName, RPCMode mode, params object[] args)
	{
		if (!PGSNetworkManager.UsingPGS)
		{
			return;
		}
		Packet packet = ((!PGSNetworkManager.NetworkSync_Methods.Contains(methodName)) ? Packet.BuildPacketToWrite(PlayGameServices.ParticipantID, gameObjectName, componentName, methodName, args) : Packet.BuildPacketToWriteForNetworkSyncObject(PlayGameServices.ParticipantID, gameObjectName, componentName, methodName, Networkcontroller.guid, args));
		bool reliable = false;
		switch (methodName)
		{
		case "OnRPCBind":
		case "OnRPCRebindEquip":
		case "OnRPCGetPlayerInfo":
		case "OnRPCRevive":
			reliable = true;
			break;
		}
		Type type = GetType();
		MethodInfo method = type.GetMethod(methodName);
		switch (mode)
		{
		case RPCMode.All:
		case RPCMode.AllBuffered:
			packet.SendPacket(reliable);
			if (!InvokeMethod(packet))
			{
				Logger.logError(LOG_TYPE.Normal, "IObjectEW.SendMessage() Unable to invoke method " + methodName + " for gameobject = " + gameObjectName + " ComponentName = " + componentName);
			}
			break;
		case RPCMode.Others:
		case RPCMode.OthersBuffered:
			packet.SendPacket(reliable);
			break;
		case RPCMode.Server:
			if (PGSNetworkManager.Instance.IsServer)
			{
				if (!InvokeMethod(packet))
				{
					Logger.logError(LOG_TYPE.Normal, "IObjectEW.SendMessage() Unable to invoke method " + methodName + " for gameobject = " + gameObjectName + " ComponentName = " + componentName);
				}
			}
			else
			{
				packet.SendPacket(reliable);
			}
			break;
		case (RPCMode)3:
		case (RPCMode)4:
			break;
		}
	}

	private bool InvokeMethod(Packet p)
	{
		MonoBehaviour monoBehaviour = (MonoBehaviour)base.gameObject.GetComponent(p.GetComponentName());
		Type type = monoBehaviour.GetType();
		if (type != null && type.FullName == p.GetComponentName())
		{
			try
			{
				type.InvokeMember(p.GetMethodName(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, Type.DefaultBinder, monoBehaviour, p.GetParameters());
				return true;
			}
			catch (Exception ex)
			{
				Logger.log(LOG_TYPE.Normal, ex.ToString());
			}
		}
		return false;
	}

	public void SendRPCToPlayer(string methodName, PhotonPlayer player, params object[] args)
	{
		_networkcontroller._thisPhotonViewRPC.RPC(methodName, player, args);
	}

	public void SendRPCToPlayer(string methodName, NetworkPlayer player, params object[] args)
	{
		_networkcontroller._thisNetworkViewRPC.RPC(methodName, player, args);
	}
}
