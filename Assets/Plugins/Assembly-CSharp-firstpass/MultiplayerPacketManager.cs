using System;
using System.Collections;
using System.IO;
using Glu.Plugins.ASocial;
using UnityEngine;

public class MultiplayerPacketManager : MonoBehaviour
{
	private const float HEARTBEAT_INTERVAL = 3f;

	private const float FIRST_WARNING_TIME = 7f;

	private const float SECOND_WARNING_TIME = 14f;

	private const float TRIGGER_DISCONNECTION_TIME = 20f;

	private static MultiplayerPacketManager instance;

	private bool mInitialized;

	private bool mMatchInProgress;

	private int mToastCounter;

	private int mTotalPacketsSent;

	private int mTotalPacketsReceived;

	private float mTimeSincePreviousUpdate;

	private float mTimeSinceLastPacketReceived;

	private float mTimeSinceHBPacketReceived;

	private float mTimeSinceHBPacketSent;

	private string receivedPacketsFileName = AJavaTools.GameInfo.GetExternalFilesPath() + "/ReceivedData.txt";

	private string sentPacketsFileName = AJavaTools.GameInfo.GetExternalFilesPath() + "/SentData.txt";

	public static MultiplayerPacketManager Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject gameObject = new GameObject("MPM_GO");
				gameObject.AddComponent<MultiplayerPacketManager>();
				EW2U4DontDestroy.Apply(gameObject);
				instance = gameObject.GetComponent<MultiplayerPacketManager>();
			}
			return instance;
		}
	}

	public static event EventHandler<ReceivedPacketEventArgs> onPacketReceived;

	public static event EventHandler<EventArgs> onTriggerDisconnectionHandler;

	public void Init()
	{
		PlayGameServices.onMPMessageReceivedHandler += onMPMessageReceived;
		PlayGameServices.onRoomConnectedHandler += onConnectedToMatch;
		PlayGameServices.SubscribeToConnectivityTriggerer();
		Packet.SendMessage = (Action<object, byte[], bool>)Delegate.Combine(Packet.SendMessage, new Action<object, byte[], bool>(SendMessage));
		mInitialized = true;
		Reset();
	}

	public void Reset()
	{
		mTotalPacketsSent = 0;
		mTotalPacketsReceived = 0;
		mTimeSincePreviousUpdate = 0f;
		mTimeSinceLastPacketReceived = 0f;
		mTimeSinceHBPacketReceived = 0f;
		mTimeSinceHBPacketSent = 0f;
		mMatchInProgress = false;
		mToastCounter = 0;
		if (EW2Shipped.DebugBuild)
		{
			if (File.Exists(receivedPacketsFileName))
			{
				File.Delete(receivedPacketsFileName);
			}
			if (File.Exists(sentPacketsFileName))
			{
				File.Delete(sentPacketsFileName);
			}
			FileInfo fileInfo = new FileInfo(receivedPacketsFileName);
			fileInfo.Directory.Create();
			File.Create(receivedPacketsFileName).Close();
			fileInfo = new FileInfo(sentPacketsFileName);
			fileInfo.Directory.Create();
			File.Create(sentPacketsFileName).Close();
		}
	}

	public void ToggleHeartBeatUpdate(float seconds)
	{
		if (seconds > 20f)
		{
			Debug.LogError("DO NOT disable heartbeat over 20secs!!!");
		}
		mMatchInProgress = false;
		StartCoroutine(PauseHeart(seconds));
	}

	private IEnumerator PauseHeart(float seconds)
	{
		yield return new EW2U4WaitForSeconds(seconds); // CD-041: Unity 4.2.1 WaitForSeconds frame
		mMatchInProgress = true;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (mInitialized && mMatchInProgress)
		{
			SendHeartBeat();
			float num = Time.realtimeSinceStartup - mTimeSinceLastPacketReceived;
			if (num > 20f)
			{
				MultiplayerPacketManager.onTriggerDisconnectionHandler(this, null);
				mMatchInProgress = false;
			}
			else if ((num > 14f && mToastCounter < 2) || (num > 7f && mToastCounter < 1))
			{
				mToastCounter++;
				AJavaTools.UI.ShowToast(LanguageTextManager.GetString("IDS_NO_CONNECTION_WARNING_ANDROID"));
			}
			if (EW2Shipped.DebugBuild && Time.realtimeSinceStartup - mTimeSincePreviousUpdate > 5f)
			{
				mTimeSincePreviousUpdate = Time.realtimeSinceStartup;
				Debug.LogWarning("mTotalPacketsReceived = " + mTotalPacketsReceived + " mTotalPacketsSent = " + mTotalPacketsSent);
			}
		}
	}

	private void onConnectedToMatch(object sender, EventArgs args)
	{
		mMatchInProgress = true;
		mTimeSinceHBPacketSent = (mTimeSinceHBPacketReceived = (mTimeSinceLastPacketReceived = Time.realtimeSinceStartup));
	}

	private void OnDestory()
	{
		PlayGameServices.onMPMessageReceivedHandler -= onMPMessageReceived;
		PlayGameServices.UnSubscribeToConnectivityTriggerer();
		PlayGameServices.onRoomConnectedHandler -= onConnectedToMatch;
		Packet.SendMessage = (Action<object, byte[], bool>)Delegate.Remove(Packet.SendMessage, new Action<object, byte[], bool>(SendMessage));
	}

	private void SendHeartBeat()
	{
		float num = Math.Max(Time.realtimeSinceStartup - mTimeSinceHBPacketReceived, Time.realtimeSinceStartup - mTimeSinceHBPacketSent);
		if (num > 3f)
		{
			Packet packet = Packet.BuildPacketToWrite("Heartbeat", string.Empty, string.Empty, string.Empty, string.Empty);
			packet.SendPacket(false);
		}
	}

	private void SendMessage(object sender, byte[] data, bool reliable)
	{
		mTotalPacketsSent++;
		mTimeSinceHBPacketSent = (mTimeSinceHBPacketReceived = Time.realtimeSinceStartup);
		PlayGameServices.SendMessage(data, reliable);
		if (EW2Shipped.DebugBuild)
		{
			Packet packet = (Packet)sender;
			File.AppendAllText(sentPacketsFileName, string.Concat("[", mTotalPacketsSent, " ,", DateTime.Now, "] GO=", packet.GetGameObjectName(), " COMP=", packet.GetComponentName(), " Method=", packet.GetMethodName(), " GUID=", packet.NetworkOwnerIdentifier(), " Params=", packet.GetParameters(), "\n\n"));
		}
	}

	private void onMPMessageReceived(object sender, MessageArgs args)
	{
		mTotalPacketsReceived++;
		ReceivedPacketEventArgs e = new ReceivedPacketEventArgs(Packet.BuildPacketToRead(args.GetMessage()));
		mTimeSinceLastPacketReceived = (mTimeSinceHBPacketReceived = Time.realtimeSinceStartup);
		Packet packet = e.GetPacket();
		if (!(packet.GetParticipantsID() == "Heartbeat"))
		{
			MultiplayerPacketManager.onPacketReceived(this, e);
		}
		if (EW2Shipped.DebugBuild)
		{
			File.AppendAllText(receivedPacketsFileName, string.Concat("[", mTotalPacketsReceived, " ,", DateTime.Now, "] GO=", packet.GetGameObjectName(), " COMP=", packet.GetComponentName(), " Method=", packet.GetMethodName(), " GUID=", packet.NetworkOwnerIdentifier(), " Params=", packet.GetParameters(), "\n\n"));
		}
	}
}
