using System;
using System.Collections.Generic;
using Glu.Plugins.AAds.Implementation;
using Glu.Plugins.AAds.SessionM;
using Glu.Plugins.AAds.Utils;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds
{
	public static class SessionMFacade
	{
		private class AJavaToolsImpl
		{
			public string SessionMApplicationId
			{
				get
				{
					return global::AJavaTools.Properties.GetProperty("SESSIONM_APPID");
				}
			}

			public GameObject GetPluginsGameObject()
			{
				return global::AJavaTools.GetPluginsGameObject();
			}

			public string GetString(string id)
			{
				return global::AJavaTools.UI.GetString(id);
			}

			public void ShowToast(string message)
			{
				global::AJavaTools.UI.ShowToast(message);
			}
		}

		private const string GenericErrorMessageKey = "sessionm_generic_error";

		private static AJavaToolsImpl ajt;

		private static ISessionM inst;

		private static DynamicMonoBehaviour destroyer;

		private static bool shouldShowBuiltInMessages;

		private static IDictionary<SessionError, string> errorMessages;

		[Obsolete("Use Initialized")]
		public static bool IsInitialized
		{
			get
			{
				return Initialized;
			}
		}

		public static bool Initialized
		{
			get
			{
				return inst != null;
			}
		}

		[Obsolete("Use Supported")]
		public static bool IsSupported
		{
			get
			{
				return Supported;
			}
		}

		public static bool Supported
		{
			get
			{
				return GetInstance().Supported;
			}
		}

		[Obsolete("Use AutoPresentModeEnabled")]
		public static bool IsAutoPresentModeEnabled
		{
			get
			{
				return AutoPresentModeEnabled;
			}
			set
			{
				AutoPresentModeEnabled = value;
			}
		}

		public static bool AutoPresentModeEnabled
		{
			get
			{
				return GetInstance().AutoPresentModeEnabled;
			}
			set
			{
				GetInstance().AutoPresentModeEnabled = value;
			}
		}

		[Obsolete("Use ShowBuiltInMessages")]
		public static bool ShouldShowBuiltInMessages
		{
			get
			{
				return ShowBuiltInMessages;
			}
			set
			{
				ShowBuiltInMessages = value;
			}
		}

		public static bool ShowBuiltInMessages
		{
			get
			{
				GetInstance();
				return shouldShowBuiltInMessages;
			}
			set
			{
				GetInstance();
				shouldShowBuiltInMessages = value;
			}
		}

		private static AJavaToolsImpl AJavaTools
		{
			get
			{
				if (ajt == null)
				{
					ajt = new AJavaToolsImpl();
				}
				return ajt;
			}
		}

		public static event EventHandler<PortalStatusEventArgs> PortalStatusChanged
		{
			add
			{
				GetInstance().PortalStatusChanged += value;
			}
			remove
			{
				GetInstance().PortalStatusChanged -= value;
			}
		}

		public static event EventHandler<SessionMUserInfoChangedEventArgs> UserInfoChanged
		{
			add
			{
				GetInstance().UserInfoChanged += value;
			}
			remove
			{
				GetInstance().UserInfoChanged -= value;
			}
		}

		public static void Init()
		{
			AssertNotInitialized();
			bool flag = false;
			bool flag2 = false;
			flag2 = true;
			ISessionM sessionM = null;
			if (flag2)
			{
				if (!AJavaTools.SessionMApplicationId.IsEmpty())
				{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					sessionM = new AndroidSessionM(AJavaTools.GetPluginsGameObject(), AJavaTools.SessionMApplicationId);
#else
					sessionM = new DummySessionM();
#endif
				}
				else
				{
					flag = true;
				}
			}
			if (sessionM == null)
			{
				if (!flag)
				{
					throw new NotImplementedException("No implementation for platform");
				}
				sessionM = new DummySessionM();
			}
			Init(sessionM);
		}

		public static void Init(ISessionM impl)
		{
			AssertNotInitialized();
			if (impl == null)
			{
				throw new ArgumentNullException("impl");
			}
			try
			{
				impl.Init();
				impl.PortalStatusChanged += delegate(object sender, PortalStatusEventArgs e)
				{
					if (ShowBuiltInMessages && e.Status == ActivityStatus.Unavailable)
					{
						ShowBuiltInErrorMessage(e.Error);
					}
				};
				destroyer = DynamicMonoBehaviour.Create(AJavaTools.GetPluginsGameObject(), typeof(SessionMFacade).FullName);
				destroyer.Destroyed += delegate
				{
					Destroy();
				};
				Dictionary<SessionError, string> dictionary = new Dictionary<SessionError, string>();
				dictionary.Add(SessionError.NetworkError, "sessionm_network_error");
				errorMessages = dictionary;
				shouldShowBuiltInMessages = true;
				inst = impl;
			}
			catch (Exception)
			{
				Destroy();
				throw;
			}
		}

		public static void Destroy()
		{
			if (destroyer != null)
			{
				destroyer.Dispose();
				destroyer = null;
			}
			if (inst != null)
			{
				inst.Dispose();
				inst = null;
			}
			ajt = null;
			shouldShowBuiltInMessages = false;
			errorMessages = null;
		}

		public static void LogAction(string action)
		{
			ISessionM instance = GetInstance();
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			instance.LogAction(action);
		}

		public static void ShowAchievement()
		{
			GetInstance().ShowAchievement();
		}

		public static void LaunchPortal()
		{
			GetInstance().LaunchPortal();
		}

		public static AchievementInfo GetLastUnclaimedAchievement()
		{
			return GetInstance().GetLastUnclaimedAchievement();
		}

		public static SessionStatus GetSessionStatus()
		{
			return GetInstance().GetSessionStatus();
		}

		public static UserInfo GetUserInfo()
		{
			return GetInstance().GetUserInfo();
		}

		public static string GetErrorMessage(SessionError error)
		{
			if (error == SessionError.Ok)
			{
				return null;
			}
			string value;
			if (!errorMessages.TryGetValue(error, out value))
			{
				value = "sessionm_generic_error";
			}
			if (value != null)
			{
				string text = AJavaTools.GetString(value);
				if (!text.IsEmpty())
				{
					return text;
				}
			}
			return value;
		}

		private static ISessionM GetInstance()
		{
			if (!Initialized)
			{
				throw new InvalidOperationException("SessionMFacade is not initialized");
			}
			return inst;
		}

		private static void AssertNotInitialized()
		{
			if (Initialized)
			{
				throw new InvalidOperationException("SessionMFacade can be initalized only once");
			}
		}

		private static void ShowBuiltInErrorMessage(SessionError error)
		{
			if (error != SessionError.Ok)
			{
				string errorMessage = GetErrorMessage(error);
				if (errorMessage != null)
				{
					AJavaTools.ShowToast(errorMessage);
				}
			}
		}
	}
}
