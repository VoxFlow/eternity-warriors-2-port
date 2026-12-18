// CD-001 (COMPAT_DEBT.md): offline re-implementation of the Unity 4 built-in networking API removed in Unity 2018.2.
// Surface = every member the shipped EW2 IL references (Reports/P2/net/net_census.tsv); enum values and value-type
// layouts from the shipped Unity 4.2.1 UnityEngine.dll (Reports/P2/net/unityengine_421_net_types.txt).
// Behaviour = Unity 4 while disconnected, measured on the 4.5.4f1 oracle (Reports/P2/net/oracle45/netprobe.txt, SUPPORTED).
// In the shipped flow NetworkManager.Awake enables Photon, so the legacy path is reached only through CheatManager.
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace UnityEngine
{
	public enum RPCMode
	{
		Server = 0,
		Others = 1,
		All = 2,
		OthersBuffered = 5,
		AllBuffered = 6
	}

	public enum ConnectionTesterStatus
	{
		Error = -2,
		Undetermined = -1,
		PrivateIPNoNATPunchthrough = 0,
		PrivateIPHasNATPunchThrough = 1,
		PublicIPIsConnectable = 2,
		PublicIPPortBlocked = 3,
		PublicIPNoServerStarted = 4,
		LimitedNATPunchthroughPortRestricted = 5,
		LimitedNATPunchthroughSymmetric = 6,
		NATpunchthroughFullCone = 7,
		NATpunchthroughAddressRestrictedCone = 8
	}

	public enum NetworkConnectionError
	{
		NoError = 0,
		RSAPublicKeyMismatch = 21,
		InvalidPassword = 23,
		ConnectionFailed = 15,
		TooManyConnectedPlayers = 18,
		ConnectionBanned = 22,
		AlreadyConnectedToServer = 16,
		AlreadyConnectedToAnotherServer = -1,
		CreateSocketOrThreadFailure = -2,
		IncorrectParameters = -3,
		EmptyConnectTarget = -4,
		InternalDirectConnectFailed = -5,
		NATTargetNotConnected = 69,
		NATTargetConnectionLost = 71,
		NATPunchthroughFailed = 73
	}

	public enum NetworkDisconnection
	{
		LostConnection = 20,
		Disconnected = 19
	}

	public enum NetworkStateSynchronization
	{
		Off = 0,
		ReliableDeltaCompressed = 1,
		Unreliable = 2
	}

	public enum NetworkPeerType
	{
		Disconnected = 0,
		Server = 1,
		Client = 2,
		Connecting = 3
	}

	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public sealed class RPC : Attribute
	{
	}

	public struct NetworkPlayer
	{
		internal int index;

		internal NetworkPlayer(int index)
		{
			this.index = index;
		}

		static readonly string s_Guid = NewGuid();

		static string NewGuid()
		{
			System.Random r = new System.Random();
			return ((ulong)(uint)r.Next() << 32 | (uint)r.Next()).ToString();
		}

		static string s_LocalIP;

		// Oracle: Network.player (-1) reports the machine's LAN IPv4, port 0, a per-run RakNet guid, an unassigned external
		// address and port 65535. Other indices are never read by EW2 (INFERRED: same unassigned values).
		public string ipAddress { get { return index == -1 ? LocalIP() : "UNASSIGNED_SYSTEM_ADDRESS"; } }
		public int port { get { return 0; } }
		public string guid { get { return index == -1 ? s_Guid : "0"; } }
		public string externalIP { get { return "UNASSIGNED_SYSTEM_ADDRESS"; } }
		public int externalPort { get { return 65535; } }

		static string LocalIP()
		{
			if (s_LocalIP != null) return s_LocalIP;
			s_LocalIP = "127.0.0.1";
			try
			{
				foreach (IPAddress a in Dns.GetHostAddresses(Dns.GetHostName()))
				{
					if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) { s_LocalIP = a.ToString(); break; }
				}
			}
			catch (Exception)
			{
			}
			return s_LocalIP;
		}

		public override string ToString() { return index.ToString(); }
		public override int GetHashCode() { return index.GetHashCode(); }
		public override bool Equals(object other) { return other is NetworkPlayer && ((NetworkPlayer)other).index == index; }
		public static bool operator ==(NetworkPlayer lhs, NetworkPlayer rhs) { return lhs.index == rhs.index; }
		public static bool operator !=(NetworkPlayer lhs, NetworkPlayer rhs) { return lhs.index != rhs.index; }
	}

	public struct NetworkViewID
	{
		// Shipped layout has three private ints; here a = id, b = level prefix, c = 1 for a scene id, 0 for an allocated id.
		int a;
		int b;
		int c;

		internal NetworkViewID(int id, int levelPrefix, int type)
		{
			a = id; b = levelPrefix; c = type;
		}

		internal bool IsScene { get { return c == 1; } }

		public static NetworkViewID unassigned { get { return default(NetworkViewID); } }

		// Oracle: "SceneID: 1 Level Prefix: 0" for a scene view, "AllocatedID: 0" otherwise.
		public override string ToString() { return c == 1 ? "SceneID: " + a + " Level Prefix: " + b : "AllocatedID: " + a; }
		public override int GetHashCode() { return a ^ b << 8 ^ c << 16; }
		public override bool Equals(object other) { return other is NetworkViewID && (NetworkViewID)other == this; }
		public static bool operator ==(NetworkViewID lhs, NetworkViewID rhs) { return lhs.a == rhs.a && lhs.b == rhs.b && lhs.c == rhs.c; }
		public static bool operator !=(NetworkViewID lhs, NetworkViewID rhs) { return !(lhs == rhs); }
	}

	public struct NetworkMessageInfo
	{
		double m_TimeStamp;
		NetworkPlayer m_Sender;
		NetworkViewID m_ViewID;

		public double timestamp { get { return m_TimeStamp; } }
		public NetworkPlayer sender { get { return m_Sender; } }
	}

	// Only handed to OnSerializeNetworkView, which never runs while disconnected (oracle: 0 calls with an observed,
	// ReliableDeltaCompressed view). Present so the game's serializers compile.
	public sealed class BitStream
	{
		internal BitStream()
		{
		}

		public bool isWriting { get { return false; } }

		public void Serialize(ref short value) { }
		public void Serialize(ref int value) { }
		public void Serialize(ref float value) { }
		public void Serialize(ref Quaternion value) { }
		public void Serialize(ref Vector3 value) { }
	}

	public sealed class Network
	{
		static readonly NetworkPlayer[] s_NoConnections = new NetworkPlayer[0];
		static bool s_TesterLogged;

		public static NetworkPeerType peerType { get { return NetworkPeerType.Disconnected; } }
		public static bool isServer { get { return false; } }
		public static bool isClient { get { return false; } }
		public static NetworkPlayer[] connections { get { return s_NoConnections; } }
		public static NetworkPlayer player { get { return new NetworkPlayer(-1); } }

		// Oracle: RakNet time, seconds since machine start (Network.time - realtimeSinceStartup was ~15 days on the probe machine).
		public static double time { get { return (double)Stopwatch.GetTimestamp() / Stopwatch.Frequency; } }

		// Set-only in the game's IL; no getter is provided rather than inventing defaults.
		public static int maxConnections { set { } }
		public static bool isMessageQueueRunning { set { } }

		public static bool HavePublicAddress() { return false; }
		public static int GetAveragePing(NetworkPlayer player) { return -1; }
		public static int GetLastPing(NetworkPlayer player) { return -1; }
		public static void SetSendingEnabled(int group, bool enabled) { }

		public static NetworkViewID AllocateViewID()
		{
			Debug.LogError("Failed to allocate view id because no NetworkView's were available to allocate from. You should increase the minimum client NetworkViewID count.");
			return default(NetworkViewID);
		}

		// Oracle: NoError, an error log, peer stays Disconnected, no connection callback.
		public static NetworkConnectionError Connect(string GUID)
		{
			Debug.LogError("Cannot resolve facilitator address, make sure you are connected to the internet before connecting to a server with NAT punchthrough enabled");
			return NetworkConnectionError.NoError;
		}

		// Not probed: Unity 4 would start a local server. Hosting is not available in the offline port (PLATFORM_ADAPTER,
		// CD-001); reachable only after CheatManager disables Photon.
		public static NetworkConnectionError InitializeServer(int connections, int listenPort, bool useNat)
		{
			Debug.LogError("LegacyNetworking (offline port): InitializeServer is not available.");
			return NetworkConnectionError.CreateSocketOrThreadFailure;
		}

		// Oracle: Undetermined; the first test logs that the tester address cannot be resolved.
		public static ConnectionTesterStatus TestConnection()
		{
			LogTesterOnce();
			return ConnectionTesterStatus.Undetermined;
		}

		public static ConnectionTesterStatus TestConnectionNAT()
		{
			LogTesterOnce();
			return ConnectionTesterStatus.Undetermined;
		}

		static void LogTesterOnce()
		{
			if (s_TesterLogged) return;
			s_TesterLogged = true;
			Debug.LogError("Cannot resolve connection tester address, you must be connected to the internet before performing this or set the address to something accessible to you.");
		}
	}
}
