using System.Collections;
using System.Threading;
using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

internal class PhotonHandler : Photon.MonoBehaviour, IPhotonPeerListener
{
	public static PhotonHandler SP;

	public int updateInterval;

	public int updateIntervalOnSerialize;

	private int nextSendTickCount;

	private int nextSendTickCountOnSerialize;

	private void Awake()
	{
		if (SP != null && SP != this && SP.gameObject != null)
		{
			Object.DestroyImmediate(SP.gameObject);
		}
		SP = this;
		EW2U4DontDestroy.Apply(base.gameObject);
		updateInterval = 1000 / PhotonNetwork.sendRate;
		updateIntervalOnSerialize = 1000 / PhotonNetwork.sendRateOnSerialize;
	}

	private void Update()
	{
	}

	protected void OnApplicationQuit()
	{
		PhotonNetwork.Disconnect();
	}

	protected void EW2_OnLevelWasLoaded(int level) // CD-035: sent by EW2U4LevelLoaded in Unity 4.2.1 order
	{
		PhotonNetwork.networkingPeer.NewSceneLoaded();
		if (PhotonNetwork.automaticallySyncScene)
		{
			SetSceneInProps();
		}
	}

	protected void OnJoinedRoom()
	{
		PhotonNetwork.networkingPeer.AutomaticallySyncScene();
	}

	protected void OnCreatedRoom()
	{
		if (PhotonNetwork.automaticallySyncScene)
		{
			SetSceneInProps();
		}
	}

	protected internal void SetSceneInProps()
	{
		if (PhotonNetwork.isMasterClient)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["curScn"] = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
			PhotonNetwork.room.SetCustomProperties(hashtable);
		}
	}

	public static void StartThread()
	{
		Thread thread = new Thread(MyThread);
		thread.Start();
	}

	public static void MyThread()
	{
		while (PhotonNetwork.networkingPeer != null && PhotonNetwork.networkingPeer.IsSendingOnlyAcks)
		{
			while (PhotonNetwork.networkingPeer.SendAcksOnly())
			{
			}
			Thread.Sleep(50);
		}
	}

	public void DebugReturn(DebugLevel level, string message)
	{
		switch (level)
		{
		case DebugLevel.ERROR:
			Debug.LogError(message);
			return;
		case DebugLevel.WARNING:
			Debug.LogWarning(message);
			return;
		case DebugLevel.INFO:
			if (PhotonNetwork.logLevel >= PhotonLogLevel.Informational)
			{
				Debug.Log(message);
				return;
			}
			break;
		}
		if (level == DebugLevel.ALL && PhotonNetwork.logLevel == PhotonLogLevel.Full)
		{
			Debug.Log(message);
		}
	}

	public void OnOperationResponse(OperationResponse operationResponse)
	{
	}

	public void OnStatusChanged(StatusCode statusCode)
	{
	}

	public void OnEvent(EventData photonEvent)
	{
	}
}
