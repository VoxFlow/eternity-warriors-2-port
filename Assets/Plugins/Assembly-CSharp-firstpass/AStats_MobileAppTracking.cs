using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

public class AStats_MobileAppTracking : MonoBehaviour
{
	private interface Implementation : IDisposable
	{
		void TrackActionOpens();

		long GetCumulativeTime();

		void SetCumulativeTime(long time);

		bool IsEventHandled(string id);

		void SetEventHandled(string id, bool handled);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct Event
	{
		public float Time { get; set; }

		public string Id { get; set; }
	}

	public class DummyImplementation : IDisposable, Implementation
	{
		public void TrackActionOpens()
		{
		}

		public long GetCumulativeTime()
		{
			return 0L;
		}

		public void SetCumulativeTime(long time)
		{
		}

		public bool IsEventHandled(string id)
		{
			return false;
		}

		public void SetEventHandled(string id, bool handled)
		{
		}

		public void Dispose()
		{
		}
	}

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	public class AndroidImplementation : IDisposable, Implementation
	{
		private AndroidJavaClass matClass;

		public AndroidImplementation()
		{
			matClass = JniUtils.FindClass("com.glu.plugins.astats.mobileapptracking.MobileAppTrackerGlu");
		}

		public long GetCumulativeTime()
		{
			return matClass.CallStaticSafe<long>("getCumulativeTime", new object[0]);
		}

		public void SetCumulativeTime(long time)
		{
			matClass.CallStaticSafe("setCumulativeTime", time);
		}

		public bool IsEventHandled(string id)
		{
			return matClass.CallStaticSafe<bool>("isEventHandled", new object[1] { id });
		}

		public void SetEventHandled(string id, bool handled)
		{
			matClass.CallStaticSafe("setEventHandled", id, handled);
		}

		public void TrackActionOpens()
		{
			matClass.CallStaticSafe("trackOpens");
		}

		public void Dispose()
		{
			if (matClass != null)
			{
				matClass.Dispose();
				matClass = null;
			}
		}
	}
#endif

	private const float UpdateInterval = 60f;

	private Queue<Event> pendingEvents;

	private float cumulativeTime;

	private float prevTime;

	private float nextUpdateTime;

	private long previousStoredTime;

	private Implementation impl;

	private static IEnumerable<Event> GetAllEvents()
	{
		return new Event[3]
		{
			new Event
			{
				Time = 900f,
				Id = "event_15"
			},
			new Event
			{
				Time = 1800f,
				Id = "event_30"
			},
			new Event
			{
				Time = 3600f,
				Id = "event_60"
			}
		}.OrderBy((Event e) => e.Time);
	}

	private void Awake()
	{
		pendingEvents = new Queue<Event>(GetAllEvents());
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		impl = new AndroidImplementation();
#else
		impl = new DummyImplementation();
#endif
	}

	private void Start()
	{
		previousStoredTime = impl.GetCumulativeTime();
		cumulativeTime = previousStoredTime;
		prevTime = Time.realtimeSinceStartup;
		HandleTimeUpdate();
	}

	private void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - prevTime;
		if (!(num <= 0f))
		{
			prevTime = realtimeSinceStartup;
			cumulativeTime += num;
			HandleTimeUpdate();
		}
	}

	private void OnApplicationPause(bool paused)
	{
		prevTime = Time.realtimeSinceStartup;
		if (paused)
		{
			SaveState();
		}
		else
		{
			impl.TrackActionOpens();
		}
	}

	private void OnDestroy()
	{
		SaveState();
		if (impl != null)
		{
			impl.Dispose();
			impl = null;
		}
	}

	private void HandleTimeUpdate()
	{
		if (cumulativeTime < nextUpdateTime)
		{
			return;
		}
		while (pendingEvents.Any())
		{
			Event obj = pendingEvents.Peek();
			float time = obj.Time;
			if (cumulativeTime < time)
			{
				break;
			}
			if (!impl.IsEventHandled(obj.Id))
			{
				AStats.MobileAppTracking.TrackAction(obj.Id);
				impl.SetEventHandled(obj.Id, true);
			}
			pendingEvents.Dequeue();
		}
		SaveState();
		nextUpdateTime = cumulativeTime + 60f;
		if (pendingEvents.Any())
		{
			nextUpdateTime = Math.Min(pendingEvents.Peek().Time, nextUpdateTime);
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void SaveState()
	{
		long num = (long)cumulativeTime;
		if (previousStoredTime != num)
		{
			impl.SetCumulativeTime(num);
			previousStoredTime = num;
		}
	}
}
