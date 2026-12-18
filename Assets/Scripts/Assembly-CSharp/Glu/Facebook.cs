using System;
using UnityEngine;

namespace Glu
{
	public static class Facebook
	{
		private static class platform
		{
			public static void Init()
			{
				Debug.Log("Not implemented");
			}

			public static string GetAppID()
			{
				return string.Empty;
			}

			public static bool IsLoggedIn()
			{
				Debug.Log("Not implemented");
				return false;
			}

			public static void Login(string permissions)
			{
				Debug.Log("Not implemented");
				if (loginDelayedCall != null)
				{
					loginDelayedCall();
				}
				loginDelayedCall = null;
			}

			public static void Logout()
			{
				Debug.Log("Not implemented");
			}

			public static void GetUserInfo()
			{
				Debug.Log("Not implemented");
				if (userInfoDelayedCall != null)
				{
					userInfoDelayedCall();
				}
				userInfoDelayedCall = null;
				if (userInfoCallback != null)
				{
					userInfoCallback(null, null);
				}
			}

			public static void SendRequestToFriend(string requestText, string notificationText)
			{
				Debug.Log("Not implemented");
			}

			public static void PostMessageToWall(string messageText)
			{
				Debug.Log("Not implemented");
			}

			public static void PostLinkToWall(string linkUrl, string pictureUrl, string name, string caption, string descriptionText)
			{
				Debug.Log("Not implemented");
			}

			public static void PostHighScoreToFeed(int highscore)
			{
				Debug.Log("Not implemented");
			}
		}

		private static Action loginDelayedCall;

		private static Action userInfoDelayedCall;

		private static Action<string, string> userInfoCallback;

		public static ulong? UserID { get; private set; }

		public static string UserName { get; private set; }

		public static string UserFirstName { get; private set; }

		public static string AccessToken { get; private set; }

		static Facebook()
		{
			platform.Init();
		}

		public static bool IsLoggedIn()
		{
			return platform.IsLoggedIn();
		}

		public static string GetAppID()
		{
			return platform.GetAppID();
		}

		public static void Login()
		{
			if (!platform.IsLoggedIn())
			{
				platform.Login("email");
			}
		}

		public static void Logout()
		{
			if (platform.IsLoggedIn())
			{
				platform.Logout();
			}
		}

		public static void GetUserInfo(Action<string, string> callback)
		{
			if (platform.IsLoggedIn())
			{
				userInfoCallback = callback;
				platform.GetUserInfo();
			}
		}

		public static void GetUserInfo(Action<string, string> callback, bool loginIfNeeded)
		{
			if (platform.IsLoggedIn())
			{
				userInfoCallback = callback;
				platform.GetUserInfo();
			}
			else if (loginIfNeeded)
			{
				userInfoCallback = callback;
				Login();
			}
		}

		public static void SendRequestToFriend(string requestText, string notificationText, bool loginIfNeeded)
		{
			if (requestText == null)
			{
				throw new ArgumentNullException("Request text must not be null.");
			}
			if (requestText.Equals(string.Empty))
			{
				throw new ArgumentException("Request text must not be empty.");
			}
			if (platform.IsLoggedIn())
			{
				platform.SendRequestToFriend(requestText, notificationText);
			}
			else if (loginIfNeeded)
			{
				loginDelayedCall = delegate
				{
					platform.SendRequestToFriend(requestText, notificationText);
				};
				Login();
			}
		}

		public static void SendRequestToFriend(string requestText, string notificationText)
		{
			SendRequestToFriend(requestText, notificationText, false);
		}

		public static void PostMessageToWall(string messageText, bool loginIfNeeded)
		{
			if (messageText == null)
			{
				throw new ArgumentNullException("Message text must not be null.");
			}
			if (messageText.Equals(string.Empty))
			{
				throw new ArgumentException("Message text must not be empty.");
			}
			if (platform.IsLoggedIn())
			{
				platform.PostMessageToWall(messageText);
			}
			else if (loginIfNeeded)
			{
				loginDelayedCall = delegate
				{
					platform.PostMessageToWall(messageText);
				};
				Login();
			}
		}

		public static void PostMessageToWall(string messageText)
		{
			PostMessageToWall(messageText, false);
		}

		public static void PostLinkToWall(string linkUrl, string pictureUrl, string name, string caption, string descriptionText, bool loginIfNeeded)
		{
			if (linkUrl == null)
			{
				throw new ArgumentNullException("Link URL must not be null.");
			}
			if (linkUrl.Equals(string.Empty))
			{
				throw new ArgumentException("Link URL must not be empty.");
			}
			if (platform.IsLoggedIn())
			{
				platform.PostLinkToWall(linkUrl, pictureUrl, name, caption, descriptionText);
			}
			else if (loginIfNeeded)
			{
				loginDelayedCall = delegate
				{
					platform.PostLinkToWall(linkUrl, pictureUrl, name, caption, descriptionText);
				};
				Login();
			}
		}

		public static void PostLinkToWall(string linkUrl, string pictureUrl, string name, string caption, string descriptionText)
		{
			PostLinkToWall(linkUrl, pictureUrl, name, caption, descriptionText, false);
		}

		public static void PublishScoreToFeed(int score, bool loginIfNeeded)
		{
			if (platform.IsLoggedIn())
			{
				platform.PostHighScoreToFeed(score);
			}
			else if (loginIfNeeded)
			{
				userInfoDelayedCall = delegate
				{
					platform.PostHighScoreToFeed(score);
				};
				platform.Login("publish_actions");
			}
		}

		public static void PublishScoreToFeed(int score)
		{
			PublishScoreToFeed(score, false);
		}
	}
}
