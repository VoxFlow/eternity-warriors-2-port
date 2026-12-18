using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using ExitGames.Client.Photon;
using UnityEngine;

public class PhotonStatsTracker115 : MonoBehaviour
{
	private const string AnalyticsWebSubmitUrl = "http://dev-clientstats-service.exitgames.com/data/publish/";

	private const string AnalyticsWebViewUrl = "";

	private const string PlayerPrefsTrackerKey = "StatsTackerSession";

	public string version = "0.5";

	public bool TrackingEnabled = true;

	public int TrackingInterval = 2000;

	public int TrackingQueueLimit = 150;

	public bool SendStatisticsOnTimeout = true;

	public bool SendStatisticsOnExit = true;

	public static bool StatisticsButton;

	public Rect ButtonPosRect = new Rect(0f, 100f, 200f, 50f);

	public int SaveToPrefsIntervals = 5;

	public string outputFileName = "stats_output.txt";

	private Stopwatch stopwatch = new Stopwatch();

	private int nextTimeToTrack;

	private Thread trackingThread;

	private Queue<int[]> statsDataQueue;

	private Queue<int[]> incomingPacketsStatsQueue;

	private Queue<int[]> outgoingPacketsStatsQueue;

	private Dictionary<int, string> trackedEvents;

	private string[] statsParamsLabels = new string[8] { "Time", "Ping", "Send delta", "Dispatch delta", "Max Ev-Exec Time", "Max Ev-Exec EvCode", "Max Response-Exec Time", "Max Response-Exec OpCode" };

	private string[] packetStatsParamsLabels = new string[5] { "Time", "Total Packet Bytes", "Total Messages", "Total Packet Count", "Total Commands in Packets" };

	private DateTime trackingIntervalStartTime;

	private DateTime trackingIntervalEndTime;

	private bool saveStatsToPlayerPrefs;

	private int startTickCount;

	private int unsavedTrackingsCount;

	public void Awake()
	{
		PhotonNetwork.NetworkStatisticsEnabled = true;
		startTickCount = Environment.TickCount;
		statsDataQueue = new Queue<int[]>();
		incomingPacketsStatsQueue = new Queue<int[]>();
		outgoingPacketsStatsQueue = new Queue<int[]>();
		trackedEvents = new Dictionary<int, string>();
		if (!EW2Shipped.IsEditor && PlayerPrefs.HasKey("StatsTackerSession"))
		{
			UnityEngine.Debug.Log("Found StatsTracker session in PlayerPrefs. Sending it now as 'crashed'.");
			string stringToSend = PlayerPrefs.GetString("StatsTackerSession");
			SendStatsViaWWW(stringToSend, true);
		}
		SaveStatsToPlayerPrefs(AllStatsToJavaScript());
	}

	public void Update()
	{
		if (!StatisticsButton)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Tab) && Input.GetKey(KeyCode.LeftShift))
		{
			StatisticsButton = !StatisticsButton;
			TrackingEnabled = true;
		}
		if (TrackingEnabled)
		{
			if (trackingThread == null)
			{
				trackingThread = new Thread(StatsThreadDelegate);
				trackingThread.IsBackground = true;
				trackingThread.Start();
			}
		}
		else if (trackingThread != null)
		{
			trackingThread.Abort();
			trackingThread = null;
		}
		if (PhotonNetwork.networkingPeer.TrafficStatsEnabled != TrackingEnabled)
		{
			PhotonNetwork.networkingPeer.TrafficStatsEnabled = TrackingEnabled;
		}
		if (SaveToPrefsIntervals != 0 && unsavedTrackingsCount >= SaveToPrefsIntervals)
		{
			unsavedTrackingsCount = 0;
			SaveStatsToPlayerPrefs(AllStatsToJavaScript());
			AddStringToOutputFile(AllStatsToJavaScript());
		}
	}

	public void OnGUI()
	{
		if (!StatisticsButton)
		{
			return;
		}
		GUILayout.BeginArea(ButtonPosRect);
		GUILayout.Label("Tracking Stats");
		if (TrackingEnabled)
		{
			if (GUILayout.Button("Send Now"))
			{
				string text = AllStatsToJavaScript();
				SendStatsViaWWW(text, false);
				AddStringToOutputFile(text);
			}
			if (GUILayout.Button("Disable"))
			{
				TrackingEnabled = false;
			}
		}
		else if (GUILayout.Button("Enable"))
		{
			TrackingEnabled = true;
		}
		GUILayout.EndArea();
	}

	private void StatsThreadDelegate()
	{
		nextTimeToTrack = TrackingInterval;
		TrafficStatsGameLevel trafficStatsGameLevel = PhotonNetwork.networkingPeer.TrafficStatsGameLevel;
		stopwatch.Start();
		while (true)
		{
			int num = (int)stopwatch.ElapsedMilliseconds;
			int num2 = nextTimeToTrack - num;
			if (num2 > 15)
			{
				Thread.Sleep(num2);
				continue;
			}
			nextTimeToTrack = num + TrackingInterval;
			unsavedTrackingsCount++;
			while (statsDataQueue.Count > TrackingQueueLimit)
			{
				lock (statsDataQueue)
				{
					statsDataQueue.Dequeue();
				}
				lock (incomingPacketsStatsQueue)
				{
					incomingPacketsStatsQueue.Dequeue();
				}
				lock (outgoingPacketsStatsQueue)
				{
					outgoingPacketsStatsQueue.Dequeue();
				}
			}
			statsDataQueue.Enqueue(new int[8]
			{
				num,
				PhotonNetwork.GetPing(),
				trafficStatsGameLevel.LongestDeltaBetweenSending,
				trafficStatsGameLevel.LongestDeltaBetweenDispatching,
				trafficStatsGameLevel.LongestEventCallback,
				trafficStatsGameLevel.LongestEventCallbackCode,
				trafficStatsGameLevel.LongestOpResponseCallback,
				trafficStatsGameLevel.LongestOpResponseCallbackOpCode
			});
			incomingPacketsStatsQueue.Enqueue(new int[5]
			{
				num,
				PhotonNetwork.networkingPeer.TrafficStatsIncoming.TotalPacketBytes,
				PhotonNetwork.networkingPeer.TrafficStatsGameLevel.TotalIncomingMessageCount,
				PhotonNetwork.networkingPeer.TrafficStatsIncoming.TotalPacketCount,
				PhotonNetwork.networkingPeer.TrafficStatsIncoming.TotalCommandsInPackets
			});
			outgoingPacketsStatsQueue.Enqueue(new int[5]
			{
				num,
				PhotonNetwork.networkingPeer.TrafficStatsOutgoing.TotalPacketBytes,
				PhotonNetwork.networkingPeer.TrafficStatsGameLevel.TotalOutgoingMessageCount,
				PhotonNetwork.networkingPeer.TrafficStatsOutgoing.TotalPacketCount,
				PhotonNetwork.networkingPeer.TrafficStatsOutgoing.TotalCommandsInPackets
			});
		}
	}

	public void TrackEvent(string eventTxt)
	{
		int num = (int)stopwatch.ElapsedMilliseconds;
		if (trackedEvents.ContainsKey(num))
		{
			Dictionary<int, string> dictionary2;
			Dictionary<int, string> dictionary = (dictionary2 = trackedEvents);
			int key2;
			int key = (key2 = num);
			string text = dictionary2[key2];
			dictionary[key] = text + "," + eventTxt;
		}
		else
		{
			trackedEvents.Add(num, eventTxt);
		}
	}

	private string AllStatsToJavaScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.AppendFormat("\"appid\":\"{0}\",\n\"timeutc\":{1},\n\"version\":\"{2}\",\n\"format\":\"{3}\",\n", PhotonNetwork.PhotonServerSettings.AppID, UtcUnixTimestamp(), PhotonNetwork.networkingPeer.mAppVersion, version);
		stringBuilder.AppendFormat("\"client\":{0},\n", ConvertToJavaScript(statsDataQueue, statsParamsLabels));
		stringBuilder.AppendFormat("\"in\":{0},\n", ConvertToJavaScript(incomingPacketsStatsQueue, packetStatsParamsLabels));
		stringBuilder.AppendFormat("\"out\":{0},\n", ConvertToJavaScript(outgoingPacketsStatsQueue, packetStatsParamsLabels));
		stringBuilder.AppendFormat("\"events\":{0}", ConvertToJavaScript(trackedEvents));
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private object ConvertToJavaScript(Dictionary<int, string> trackedEvents)
	{
		if (trackedEvents == null || trackedEvents.Count < 1)
		{
			return "[]";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		int num = 0;
		foreach (KeyValuePair<int, string> trackedEvent in trackedEvents)
		{
			stringBuilder.AppendFormat("[{0},\"{1}\"]", trackedEvent.Key, trackedEvent.Value);
			if (num != trackedEvents.Count - 1)
			{
				stringBuilder.Append(",");
			}
			num++;
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	private string ConvertToJavaScript(Queue<int[]> packetsStatsQueue, string[] paramsLabels)
	{
		if (packetsStatsQueue == null || packetsStatsQueue.Count <= 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		lock (packetsStatsQueue)
		{
			stringBuilder.Append(ToJsArray(paramsLabels));
			stringBuilder.Append(",\n");
			int num = 0;
			foreach (int[] item in packetsStatsQueue)
			{
				stringBuilder.Append(ToJsArray(item));
				if (num != packetsStatsQueue.Count - 1)
				{
					stringBuilder.Append(",\n");
				}
				num++;
			}
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	public void OnApplicationQuit()
	{
		if (trackingThread != null)
		{
			try
			{
				trackingThread.Abort();
			}
			catch
			{
			}
		}
		if (SendStatisticsOnExit)
		{
			TrackEvent("OnApplicationQuit");
			if (startTickCount == Environment.TickCount)
			{
				TrackEvent("Environment.TickCount not updated since start. Is: " + Environment.TickCount);
			}
			SendStatsViaWWW(AllStatsToJavaScript(), false);
		}
		PlayerPrefs.DeleteKey("StatsTackerSession");
	}

	public void OnDisconnectedFromPhoton()
	{
		TrackEvent("OnDisconnectedFromPhoton");
	}

	public void OnConnectedToPhoton()
	{
		TrackEvent("ConnectedToPhoton");
	}

	public void OnJoinedRoom()
	{
		TrackEvent("OnJoinedRoom");
	}

	public void OnConnectionFail(DisconnectCause disconnectCause)
	{
		TrackEvent(disconnectCause.ToString());
		if (disconnectCause == DisconnectCause.TimeoutDisconnect && SendStatisticsOnTimeout)
		{
			SendStatsViaWWW(AllStatsToJavaScript(), false);
		}
	}

	public static string ToJsArray(string[] txts)
	{
		return "[\"" + string.Join("\",\"", txts) + "\"]";
	}

	public static string ToJsArray(int[] values)
	{
		if (values == null || values.Length < 1)
		{
			return "[]";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		for (int i = 0; i < values.Length - 1; i++)
		{
			stringBuilder.AppendFormat("{0},", values[i]);
		}
		stringBuilder.AppendFormat("{0}]", values[values.Length - 1]);
		return stringBuilder.ToString();
	}

	public long UtcUnixTimestamp()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
	}

	private void SendStatsViaWWW(string stringToSend, bool crash)
	{
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("applicationId", PhotonNetwork.PhotonServerSettings.AppID);
		wWWForm.AddField("data", stringToSend);
		if (crash)
		{
			wWWForm.AddField("crash", 1);
		}
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		WWW wWW = new WWW("http://dev-clientstats-service.exitgames.com/data/publish/", wWWForm);
#pragma warning restore 0618
		UnityEngine.Debug.Log("Sent tracked statistics:\n" + stringToSend);
	}

	private void SaveStatsToPlayerPrefs(string stringToSave)
	{
		PlayerPrefs.SetString("StatsTackerSession", stringToSave);
	}

	private void AddStringToOutputFile(string appendedString)
	{
		string path = Application.temporaryCachePath + "/" + outputFileName;
		using (StreamWriter streamWriter = File.AppendText(path))
		{
			streamWriter.WriteLine(appendedString);
			streamWriter.WriteLine(string.Empty);
			streamWriter.Close();
		}
	}
}
