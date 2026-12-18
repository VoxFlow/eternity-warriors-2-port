using System;
using System.Collections.Generic;

namespace Glu
{
	public static class Tapjoy
	{
		public enum OfferwallState
		{
			Open = 0,
			Closed = 1,
			Failed = 2
		}

		public class TapjoyLogger : Logger
		{
			public static void Debug(string format, params object[] args)
			{
				string message = string.Format(format, args);
				Logger.log(LOG_TYPE.Tapjoy, message, false);
			}
		}

		public delegate void VideoAdStateChangedHandler(bool videoIsPlaying);

		public delegate void OfferwallStateChangedHandler(OfferwallState state);

		private static TapjoyInterfaceInternal _instanceRef;

		private static bool _isInitialized;

		private static string _appId;

		private static string _userId;

		public static string appId
		{
			get
			{
				return _appId;
			}
		}

		public static string userId
		{
			get
			{
				return _userId;
			}
		}

		public static bool isVideoPlaying
		{
			get
			{
				return _instance.isVideoPlaying;
			}
		}

		public static bool isOfferwallOpen
		{
			get
			{
				return _instance.isOfferwallOpen;
			}
		}

		private static TapjoyInterfaceInternal _instance
		{
			get
			{
				if ((object)_instanceRef == null)
				{
					_instanceRef = TapjoyInterfaceInternal.CreateInstance();
				}
				return _instanceRef;
			}
		}

		public static event VideoAdStateChangedHandler onVideoAdStateChanged
		{
			add
			{
				TapjoyLogger.Debug("onVideoAdStateChanged event added");
				if (_instance.videoAdStateChangedHandler == null)
				{
					_instance.videoAdStateChangedHandler = global::Glu.EngineCompat.EW2U4Delegate.Of(value, __ew2t => new VideoAdStateChangedHandler(__ew2t.Invoke), "Invoke");
					return;
				}
				TapjoyInterfaceInternal instance = _instance;
				instance.videoAdStateChangedHandler = (VideoAdStateChangedHandler)Delegate.Combine(instance.videoAdStateChangedHandler, value);
			}
			remove
			{
				TapjoyLogger.Debug("onVideoAdStateChanged event removed");
				if (_isInitialized && _instance.videoAdStateChangedHandler != null)
				{
					TapjoyInterfaceInternal instance = _instance;
					instance.videoAdStateChangedHandler = (VideoAdStateChangedHandler)Delegate.Remove(instance.videoAdStateChangedHandler, value);
				}
			}
		}

		public static event OfferwallStateChangedHandler onOfferwallStateChanged
		{
			add
			{
				TapjoyLogger.Debug("onOfferwallStateChanged event added");
				if (_instance.offerwallStateChangedHandler == null)
				{
					_instance.offerwallStateChangedHandler = global::Glu.EngineCompat.EW2U4Delegate.Of(value, __ew2t => new OfferwallStateChangedHandler(__ew2t.Invoke), "Invoke");
					return;
				}
				TapjoyInterfaceInternal instance = _instance;
				instance.offerwallStateChangedHandler = (OfferwallStateChangedHandler)Delegate.Combine(instance.offerwallStateChangedHandler, value);
			}
			remove
			{
				TapjoyLogger.Debug("onOfferwallStateChanged event removed");
				if (_isInitialized && _instance.offerwallStateChangedHandler != null)
				{
					TapjoyInterfaceInternal instance = _instance;
					instance.offerwallStateChangedHandler = (OfferwallStateChangedHandler)Delegate.Remove(instance.offerwallStateChangedHandler, value);
				}
			}
		}

		public static void Initialize(string appId, string secretKey, bool showVideoAds)
		{
			Initialize(appId, secretKey, showVideoAds, null);
		}

		public static void Initialize(string appId, string secretKey, bool showVideoAds, string userId)
		{
			if (!_isInitialized)
			{
				_appId = appId;
				_userId = userId;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (!showVideoAds)
				{
					dictionary.Add("TJC_OPTION_DISABLE_VIDEOS", "true");
				}
				TapjoyPlugin.EnableLogging(true);
				if (userId != null)
				{
					TapjoyPlugin.SetUserID(userId);
				}
				TapjoyPlugin.RequestTapjoyConnect(appId, secretKey, dictionary);
				_isInitialized = true;
				TapjoyLogger.Debug("Tapjoy initialized successfully");
			}
		}

		public static void OpenOfferwall()
		{
			TapjoyLogger.Debug("Opening Tapjoy offerwall...");
			TapjoyPlugin.ShowOffers();
			_instance.isOfferwallOpen = true;
			if (_instance.offerwallStateChangedHandler != null)
			{
				_instance.offerwallStateChangedHandler(OfferwallState.Open);
			}
		}

		public static uint GetPoints()
		{
			return _instance.serverTapjoyPoints;
		}

		public static void ConsumePoints(uint points)
		{
			if (points <= _instance.serverTapjoyPoints)
			{
				TapjoyLogger.Debug("Points consumed:{0}", points);
				TapjoyPlugin.SpendTapPoints((int)points);
				_instance.serverTapjoyPoints -= points;
			}
		}

		public static void ActionComplete(string actionId)
		{
			TapjoyLogger.Debug("Action tracked:{0}", actionId);
			TapjoyPlugin.ActionComplete(actionId);
		}
	}
}
