using System;
using System.Collections.Generic;
using Glu.Plugins.AAds.SessionM;
using Glu.Plugins.AAds.Utils;
using Glu.Plugins.AMiscUtils;
using Glu.Plugins.AUnityInstaller;
using UnityEngine;

namespace Glu.Plugins.AAds.Implementation
{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	public sealed class AndroidSessionM : IDisposable, ISessionM
	{
		private const string SessionMJavaClass = "com.glu.plugins.aads.unity.UnitySessionM";

		private readonly GameObject _gameObject;

		private readonly string _appId;

		private string _instanceId;

		private AndroidJavaObject _javaSessionM;

		private AAds_SessionMAndroidImpl _component;

		private SessionStatus _lastSessionStatus;

		private SessionError _lastError;

		private bool _launchingPortal;

		private UserInfo _userInfo;

		public bool AutoPresentModeEnabled
		{
			get
			{
				return _javaSessionM.CallSafe<bool>("isAutoPresentModeEnabled", new object[0]);
			}
			set
			{
				_javaSessionM.CallSafe("setAutoPresentModeEnabled", value);
			}
		}

		public bool Supported
		{
			get
			{
				if (_lastSessionStatus == SessionStatus.StartedOnline || _lastSessionStatus == SessionStatus.StartedOffline)
				{
					return true;
				}
				return false;
			}
		}

		public event EventHandler<SessionMSessionStatusChangedEventArgs> SessionStatusChanged;

		public event EventHandler<PortalStatusEventArgs> PortalStatusChanged;

		public event EventHandler<SessionMUnclaimedAchievementReceivedEventArgs> UnclaimedAchievementReceived;

		public event EventHandler<SessionMUserInfoChangedEventArgs> UserInfoChanged;

		public AndroidSessionM(GameObject gameObject, string appId)
		{
			_gameObject = gameObject;
			_appId = appId;
			_userInfo = new UserInfo();
		}

		public void Init()
		{
			try
			{
				string text = "{0}+{1:x8}".Fmt("com.glu.plugins.aads.unity.UnitySessionM", GetHashCode());
				_javaSessionM = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnitySessionM", _appId, _gameObject.name);
				_component = _gameObject.AddComponent<AAds_SessionMAndroidImpl>();
				_component.SessionStatusChanged += OnSessionStatusChanged;
				_component.ActivityStatusChanged += OnActivityStatusChanged;
				_component.UnclaimedAchievementReceived += OnUnclaimedAchievementReceived;
				_component.UserInfoChanged += OnUserInfoChanged;
				_component.SessionFailed += OnSessionFailed;
				using (AndroidJavaObject androidJavaObject = _javaSessionM.CallSafe<AndroidJavaObject>("getListener", new object[0]))
				{
					UnityLauncherActivity.AddListener(text, androidJavaObject.GetRawObject());
				}
				_instanceId = text;
			}
			catch (Exception)
			{
				Destroy();
				throw;
			}
		}

		public void Dispose()
		{
			Destroy();
		}

		public void LaunchPortal()
		{
			if (_lastSessionStatus != SessionStatus.StartedOffline && _lastSessionStatus != SessionStatus.StartedOnline)
			{
				RaisePortalChangedEvent(ActivityStatus.Unavailable);
				return;
			}
			_javaSessionM.CallSafe("launchPortal");
			_launchingPortal = true;
		}

		public void LogAction(string action)
		{
			_javaSessionM.CallSafe("logAction", action);
		}

		public void ShowAchievement()
		{
			_javaSessionM.CallSafe("showAchievement");
		}

		public AchievementInfo GetLastUnclaimedAchievement()
		{
			string[] data = _javaSessionM.CallSafe<string[]>("getLastUnclaimedAchievement", new object[0]);
			return ParseAchievementInfo(data);
		}

		public SessionStatus GetSessionStatus()
		{
			return (SessionStatus)_javaSessionM.CallSafe<int>("getSessionStatus", new object[0]);
		}

		public UserInfo GetUserInfo()
		{
			return _userInfo;
		}

		private static AchievementInfo ParseAchievementInfo(IList<string> data)
		{
			if (data.Count == 0)
			{
				return null;
			}
			int num = 0;
			string action = data[num++];
			string message = data[num++];
			string name = data[num++];
			bool custom = int.Parse(data[num++]) != 0;
			int pointValue = int.Parse(data[num++]);
			return new AchievementInfo(action, message, name, custom, pointValue);
		}

		private void RaisePortalChangedEvent(ActivityStatus status)
		{
			SessionError sessionError = _lastError;
			if (status == ActivityStatus.Unavailable && sessionError == SessionError.Ok)
			{
				sessionError = SessionError.NetworkError;
			}
			this.PortalStatusChanged.Raise(this, new PortalStatusEventArgs(status, sessionError));
		}

		private void Destroy()
		{
			if (_instanceId != null)
			{
				UnityLauncherActivity.RemoveListener(_instanceId);
				_instanceId = null;
			}
			if (_javaSessionM != null)
			{
				_javaSessionM.CallSafe("destroy");
				_javaSessionM.Dispose();
				_javaSessionM = null;
			}
			if (_component != null)
			{
				UnityEngine.Object.Destroy(_component);
				_component = null;
			}
		}

		private void OnSessionStatusChanged(string message)
		{
			IList<string> list = SerializationUtils.SplitPipeSeparatedString(message);
			SessionStatus sessionStatus = (SessionStatus)int.Parse(list[0]);
			if (sessionStatus == SessionStatus.StartedOnline || sessionStatus == SessionStatus.StartedOffline || sessionStatus == SessionStatus.Starting)
			{
				_lastError = SessionError.Ok;
			}
			_lastSessionStatus = sessionStatus;
			this.SessionStatusChanged.Raise(this, new SessionMSessionStatusChangedEventArgs(sessionStatus, _lastError));
		}

		private void OnActivityStatusChanged(string message)
		{
			IList<string> list = SerializationUtils.SplitPipeSeparatedString(message);
			ActivityStatus activityStatus = (ActivityStatus)int.Parse(list[0]);
			if (_launchingPortal)
			{
				if (activityStatus == ActivityStatus.Dismissed || activityStatus == ActivityStatus.Unavailable)
				{
					_launchingPortal = false;
				}
				RaisePortalChangedEvent(activityStatus);
			}
		}

		private void OnUnclaimedAchievementReceived(string message)
		{
			AchievementInfo lastUnclaimedAchievement = GetLastUnclaimedAchievement();
			this.UnclaimedAchievementReceived.Raise(this, new SessionMUnclaimedAchievementReceivedEventArgs(lastUnclaimedAchievement));
		}

		private void OnUserInfoChanged(string message)
		{
			int[] array = _javaSessionM.CallSafe<int[]>("getUserInfo", new object[0]);
			int pointBalance = 0;
			int unclaimedAchievementCount = 0;
			int unclaimedAchievementValue = 0;
			bool optedOut = false;
			if (array.Length > 0)
			{
				int num = 0;
				pointBalance = array[num++];
				unclaimedAchievementCount = array[num++];
				unclaimedAchievementValue = array[num++];
				optedOut = array[num++] != 0;
			}
			_userInfo.PointBalance = pointBalance;
			_userInfo.UnclaimedAchievementCount = unclaimedAchievementCount;
			_userInfo.UnclaimedAchievementValue = unclaimedAchievementValue;
			_userInfo.OptedOut = optedOut;
			this.UserInfoChanged.Raise(this, new SessionMUserInfoChangedEventArgs(_userInfo));
		}

		private void OnSessionFailed(string message)
		{
			IList<string> list = SerializationUtils.SplitPipeSeparatedString(message);
			SessionError error = (_lastError = (SessionError)int.Parse(list[0]));
			this.SessionStatusChanged.Raise(this, new SessionMSessionStatusChangedEventArgs(_lastSessionStatus, error));
		}
	}
#endif
}
