using System;
using UnityEngine;

public class GCReceiver : MonoBehaviour
{
	public static event Action<byte[]> wasReceivedRawBytes;

	public static event Action<byte[]> wasReceivedRoomName;

	public static event Action<byte[]> wasReceivedHostStatusIDS;

	public static event Action<byte[]> wasReceivedSwitchToHost;

	public static event Action<byte[]> wasReceivedHostServerRegion;

	public static event Action<byte[]> wasReceivedHostLeaveRoom;

	public static event Action<byte[]> wasReceivedRemoteMode;

	public static event Action<byte[]> wasReceivedClientJoinRoomFaild;

	private void Start()
	{
	}

	private void OnDestroy()
	{
		GCReceiver.wasReceivedRawBytes = null;
		GCReceiver.wasReceivedRoomName = null;
		GCReceiver.wasReceivedHostStatusIDS = null;
		GCReceiver.wasReceivedSwitchToHost = null;
		GCReceiver.wasReceivedHostServerRegion = null;
		GCReceiver.wasReceivedHostLeaveRoom = null;
		GCReceiver.wasReceivedRemoteMode = null;
	}

	public static void receivedRawBytes(byte[] bytes)
	{
		if (GCReceiver.wasReceivedRawBytes != null)
		{
			GCReceiver.wasReceivedRawBytes(bytes);
		}
	}

	public static void receivedRoomName(byte[] bytes)
	{
		if (GCReceiver.wasReceivedRoomName != null)
		{
			GCReceiver.wasReceivedRoomName(bytes);
		}
	}

	public static void receivedSwitchToHost(byte[] bytes)
	{
		if (GCReceiver.wasReceivedSwitchToHost != null)
		{
			GCReceiver.wasReceivedSwitchToHost(bytes);
		}
	}

	public static void receivedHostStatusIDS(byte[] bytes)
	{
		if (GCReceiver.wasReceivedHostStatusIDS != null)
		{
			GCReceiver.wasReceivedHostStatusIDS(bytes);
		}
	}

	public static void receivedHostServerRegion(byte[] bytes)
	{
		if (GCReceiver.wasReceivedHostServerRegion != null)
		{
			GCReceiver.wasReceivedHostServerRegion(bytes);
		}
	}

	public static void receivedHostLeaveRoom(byte[] bytes)
	{
		if (GCReceiver.wasReceivedHostLeaveRoom != null)
		{
			GCReceiver.wasReceivedHostLeaveRoom(bytes);
		}
	}

	public static void receivedRemoteMode(byte[] bytes)
	{
		if (GCReceiver.wasReceivedRemoteMode != null)
		{
			GCReceiver.wasReceivedRemoteMode(bytes);
		}
	}

	public static void receivedClientJoinRoomFaild(byte[] bytes)
	{
		if (GCReceiver.wasReceivedClientJoinRoomFaild != null)
		{
			GCReceiver.wasReceivedClientJoinRoomFaild(bytes);
		}
	}
}
