// CD-001 (COMPAT_DEBT.md): offline stand-in for the Unity 4 NetworkView component (native class 148, removed in Unity 2018.2).
// Serialized fields keep the Unity 4 names; scene and prefab instances are converted from class 148 by
// Inventory/tools/p2_convert_networkview.py (m_Converted = 1). Behaviour while disconnected per the 4.5.4f1 oracle
// (Reports/P2/net/oracle45/netprobe.txt, SUPPORTED):
//  - a scene view keeps its scene id ("SceneID: n Level Prefix: 0"), owner 0, isMine false;
//  - a runtime-added or instantiated view is "AllocatedID: 0", owner = Network.player, isMine true;
//  - a runtime-added view observes its Transform, state synchronization ReliableDeltaCompressed;
//  - Find returns the first registered view with that id; RPC logs an error and never invokes locally.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
	[DisallowMultipleComponent]
	public sealed class NetworkView : MonoBehaviour
	{
		[Serializable]
		struct SerializedViewID
		{
			public int m_ID;
			public int m_Type;
		}

		[SerializeField]
		NetworkStateSynchronization m_StateSynchronization = NetworkStateSynchronization.ReliableDeltaCompressed;

		[SerializeField]
		Component m_Observed;

		[SerializeField]
		SerializedViewID m_ViewID;

		[SerializeField, HideInInspector]
		bool m_Converted;

		NetworkViewID m_RuntimeID;

		static readonly List<NetworkView> s_Views = new List<NetworkView>();

		void Awake()
		{
			if (!m_Converted && m_Observed == null)
			{
				m_Observed = transform;
			}
			bool sceneId = m_ViewID.m_Type == 1 && FindScene(m_ViewID.m_ID) == null;
			m_RuntimeID = sceneId ? new NetworkViewID(m_ViewID.m_ID, 0, 1) : default(NetworkViewID);
			s_Views.Add(this);
		}

		void OnDestroy()
		{
			s_Views.Remove(this);
		}

		static NetworkView FindScene(int id)
		{
			for (int i = 0; i < s_Views.Count; i++)
			{
				if (s_Views[i].m_RuntimeID == new NetworkViewID(id, 0, 1)) return s_Views[i];
			}
			return null;
		}

		public NetworkViewID viewID
		{
			get { return m_RuntimeID; }
			set { m_RuntimeID = value; }
		}

		public NetworkPlayer owner { get { return m_RuntimeID.IsScene ? new NetworkPlayer(0) : Network.player; } }

		public bool isMine { get { return owner == Network.player; } }

		public Component observed
		{
			get { return m_Observed; }
			set { m_Observed = value; }
		}

		public NetworkStateSynchronization stateSynchronization
		{
			get { return m_StateSynchronization; }
			set { m_StateSynchronization = value; }
		}

		public void RPC(string name, RPCMode mode, params object[] args)
		{
			Debug.LogError("Can't send RPC function since no connection was started.");
		}

		public void RPC(string name, NetworkPlayer target, params object[] args)
		{
			Debug.LogError("Can't send RPC function since no connection was started.");
		}

		public static NetworkView Find(NetworkViewID viewID)
		{
			for (int i = 0; i < s_Views.Count; i++)
			{
				if (s_Views[i].m_RuntimeID == viewID) return s_Views[i];
			}
			return null;
		}
	}
}
