using System;
using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AAds;
using Glu.Plugins.AInAppPurchase;
using Glu.Plugins.AMiscUtils;
using Glu.Plugins.AUnityInstaller;
using UnityEngine;

public class AAds : MonoBehaviour
{
	public class Tapjoy
	{
		public const string TJC_DISPLAY_AD_SIZE_320X50 = "320x50";

		public const string TJC_DISPLAY_AD_SIZE_640x100 = "640x100";

		public const string TJC_DISPLAY_AD_SIZE_768x90 = "768x90";

		private const string LastInterstitialTimestampProperty = "AAds.Tapjoy.LastInterstitialTimestamp";

		private const string SupportedPlacementsProperty = "TAPJOY_SUPPORTED_PLACEMENTS";

		private const string InterstitialTimeoutSecondsProperty = "TAPJOY_INTERSTITIAL_TIMEOUT_SECONDS";

		private static ICollection<string> supportedPlacements;

		private static long interstitialTimeoutSeconds;

		internal static bool Initialized { get; private set; }

		internal static bool InterstitialTimeoutPassed
		{
			get
			{
				DateTime utcNow = DateTime.UtcNow;
				DateTime lastInterstitialTimestamp = GetLastInterstitialTimestamp();
				if (lastInterstitialTimestamp > utcNow || (utcNow - lastInterstitialTimestamp).TotalSeconds >= (double)interstitialTimeoutSeconds)
				{
					return true;
				}
				return false;
			}
		}

		public static void Init(string gameObjectName, string adSize = "640x100")
		{
			Tapjoy_Init(gameObjectName, AJavaTools.Properties.GetTapjoyAppID(), AJavaTools.Properties.GetTapjoySecretKey(), adSize);
			Initialized = true;
			supportedPlacements = GetSupportedPlacements();
			string property = AJavaTools.Properties.GetProperty("TAPJOY_INTERSTITIAL_TIMEOUT_SECONDS");
			if (!long.TryParse(property, out interstitialTimeoutSeconds))
			{
				interstitialTimeoutSeconds = 1200L;
			}
		}

		public static void SetPadding(int left, int top, int right, int bottom)
		{
			Tapjoy_SetPadding(left, top, right, bottom);
		}

		public static void Show(int width, int height, int gravity)
		{
			Tapjoy_Show(width, height, gravity);
		}

		public static void Hide()
		{
			Tapjoy_Hide();
		}

		public static bool IsAvailable()
		{
			return Tapjoy_IsAvailable();
		}

		public static void Launch(bool showFSA = true)
		{
			if (showFSA)
			{
				ShowFullScreenAd();
			}
			Tapjoy_Launch();
		}

		public static void ShowFullScreenAd()
		{
			Tapjoy_ShowFullScreenAd();
		}

		public static void ActionComplete(string actionID)
		{
			Tapjoy_ActionComplete(actionID);
		}

		public static void GetPoints()
		{
			Tapjoy_GetPoints();
		}

		public static void ClearPoints()
		{
			Tapjoy_ClearPoints();
		}

		public static string GetUserID()
		{
			return Tapjoy_GetUserID();
		}

		public static void SetUserID(string userID)
		{
			Tapjoy_SetUserID(userID);
		}

		internal static bool CanShowInterstitial(string placement)
		{
			if (supportedPlacements != null && supportedPlacements.Contains(placement))
			{
				return true;
			}
			return false;
		}

		internal static void ShowInterstitial(string placement)
		{
			if (CanShowInterstitial(placement))
			{
				UpdateLastInterstitialTimestamp();
				ShowFullScreenAd();
			}
		}

		internal static void HandlePause()
		{
			Tapjoy_HandlePause();
		}

		internal static void HandleResume()
		{
			Tapjoy_HandleResume();
		}

		private static DateTime GetLastInterstitialTimestamp()
		{
			string s = PlayerPrefs.GetString("AAds.Tapjoy.LastInterstitialTimestamp");
			long result;
			if (long.TryParse(s, out result))
			{
				try
				{
					return DateTime.FromBinary(result);
				}
				catch (ArgumentException)
				{
				}
			}
			return DateTime.MinValue;
		}

		private static void UpdateLastInterstitialTimestamp()
		{
			PlayerPrefs.SetString("AAds.Tapjoy.LastInterstitialTimestamp", DateTime.UtcNow.ToBinary().ToString());
			PlayerPrefs.Save();
		}

		private static ICollection<string> GetSupportedPlacements()
		{
			string property = AJavaTools.Properties.GetProperty("TAPJOY_SUPPORTED_PLACEMENTS", string.Empty);
			IEnumerable<string> collection = from p in property.Split('|')
				select p.Trim() into p
				where !p.IsEmpty()
				select p;
			return new HashSet<string>(collection);
		}
	}

	public class Custom
	{
		public const int TYPEFACE_DEFAULT = 0;

		public const int TYPEFACE_DEFAULT_BOLD = 1;

		public const int TYPEFACE_MONOSPACE = 2;

		public const int TYPEFACE_SANS_SERIF = 3;

		public const int TYPEFACE_SERIF = 4;

		public const int STYLE_NORMAL = 0;

		public const int STYLE_BOLD = 1;

		public const int STYLE_ITALICS = 2;

		public const int COLOR_BLACK = -16777216;

		public const int COLOR_BLUE = -16776961;

		public const int COLOR_CYAN = -16711681;

		public const int COLOR_DKGRAY = -12303292;

		public const int COLOR_GRAY = -7829368;

		public const int COLOR_GREEN = -16711936;

		public const int COLOR_LTGRAY = -3355444;

		public const int COLOR_MAGENTA = -65281;

		public const int COLOR_RED = -65536;

		public const int COLOR_WHITE = -1;

		public const int COLOR_YELLOW = -256;

		public static void Init(string tag, string gameObjectName, string mainImage, string altImage = "")
		{
			Custom_Init(tag, gameObjectName, mainImage, altImage);
		}

		public static void SetPadding(string tag, int left, int top, int right, int bottom)
		{
			Custom_SetPadding(tag, left, top, right, bottom);
		}

		public static void Show(string tag, int width, int height, int gravity)
		{
			Custom_Show(tag, width, height, gravity);
		}

		public static void Hide(string tag)
		{
			Custom_Hide(tag);
		}

		public static void HideAll()
		{
			Custom_HideAll();
		}

		public static bool IsAvailable(string tag)
		{
			return Custom_IsAvailable(tag);
		}

		public static bool IsActive(string tag)
		{
			return Custom_IsActive(tag);
		}

		public static void SetText(string tag, string text, int typeface, int style, float size, int color)
		{
			Custom_SetText(tag, text, typeface, style, size, color);
		}

		public static void Attach(string tag, string toTag)
		{
			Custom_Attach(tag, toTag);
		}

		public static int GetSourceWidth(string tag)
		{
			return Custom_GetSourceWidth(tag);
		}

		public static int GetSourceHeight(string tag)
		{
			return Custom_GetSourceHeight(tag);
		}
	}

	public static class PlayHaven
	{
		private const string moreGamesShownTimestampProperty = "PHBC";

		private const int maxBadgeCount = 9;

		public const string RESOLUTION_SUCCESS = "buy";

		public const string RESOLUTION_CANCEL = "cancel";

		public const string RESOLUTION_ERROR = "error";

		[Obsolete("Obsolete since 2.10.1")]
		public static string phGameObjectName = string.Empty;

		private static Uri sPurchaseUri;

		private static Uri sAAdsUri;

		internal static bool Initialized { get; private set; }

		public static event EventHandler<CustomActionEventArgs> CustomActionReceived;

		public static void Init(string gameObjectName)
		{
			if (Initialized)
			{
				throw new InvalidOperationException("Can initialize once");
			}
			string packageName = AJavaTools.GameInfo.GetPackageName();
			sPurchaseUri = new Uri("glu://{0}/Glu/Plugins/AInAppPurchase/Product/".Fmt(packageName));
			sAAdsUri = new Uri("glu://{0}/Glu/Plugins/AAds/".Fmt(packageName));
			AJavaTools.GetPluginsGameObject().AddComponent<AAds_PlayHavenComponent>();
			PlayHaven.CustomActionReceived = (EventHandler<CustomActionEventArgs>)Delegate.Combine(PlayHaven.CustomActionReceived, new EventHandler<CustomActionEventArgs>(OnCustomActionReceived));
			PlayHaven_Init(AJavaTools.GetPluginsGameObject().name, AJavaTools.Properties.GetPlayHavenToken(), AJavaTools.Properties.GetPlayHavenSecret());
			Initialized = true;
		}

		public static void Show(string placement)
		{
			OnShow(placement);
			PlayHaven_Show(placement);
		}

		public static void ShowSync(string placement)
		{
			OnShow(placement);
			PlayHaven_ShowSync(placement);
		}

		public static void ReportResolution(string sku, int quantity, string resolution)
		{
			PlayHaven_ReportResolution(sku, quantity, resolution);
		}

		public static int GetBadgeCount()
		{
			string value = PlayerPrefs.GetString("PHBC");
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					DateTime dateTime = Convert.ToDateTime(value);
					return Math.Min((DateTime.UtcNow - dateTime).Days, 9);
				}
				catch (FormatException)
				{
				}
			}
			return 0;
		}

		internal static void OnCustomAction(string message)
		{
			string[] array = message.Split(' ');
			if (array.Length < 2)
			{
				throw new ArgumentException("Invalid message", "message");
			}
			Uri uri = new Uri(array[1]);
			PlayHaven.CustomActionReceived.Raise(null, new CustomActionEventArgs(array[0], uri));
		}

		private static void OnShow(string placement)
		{
			if (placement == "more_games")
			{
				string value = DateTime.UtcNow.ToString();
				PlayerPrefs.SetString("PHBC", value);
				PlayerPrefs.Save();
			}
		}

		private static void OnCustomActionReceived(object sender, CustomActionEventArgs e)
		{
			Uri uri = e.Uri;
			bool flag = e.Method.EqualsIgnoreCase("GET");
			if (sPurchaseUri.IsBaseOf(uri) && flag)
			{
				string sku = uri.Segments[sPurchaseUri.Segments.Length].TrimEnd('/');
				AInAppPurchase.RequestPurchase(sku);
			}
			else if (sAAdsUri.IsBaseOf(uri))
			{
				List<string> list = (from s in uri.Segments.Skip(sAAdsUri.Segments.Length)
					select s.TrimEnd('/')).ToList();
				if (list.Count >= 2 && list[0] == "Advertising" && list[1] == "OfferWall" && flag)
				{
					Advertising.LaunchOfferWall();
				}
				else if (list.Count >= 2 && list[0] == "KInvite" && list[1] == "Invite" && flag)
				{
					KInvite.Launch();
				}
			}
		}
	}

	public class Amazon
	{
		public const string AD_SIZE_300x50 = "300x50";

		public const string AD_SIZE_300x250 = "300x250";

		public const string AD_SIZE_320x50 = "320x50";

		public const string AD_SIZE_600x90 = "600x90";

		public const string AD_SIZE_728x90 = "728x90";

		public const string AD_SIZE_1024x50 = "1024x50";

		public static void Init(string adSize = "600x90")
		{
			Amazon_Init(AJavaTools.Properties.GetAmazonAdAppID(), adSize);
		}

		public static void SetPadding(int left, int top, int right, int bottom)
		{
			Amazon_SetPadding(left, top, right, bottom);
		}

		public static void Show(int width, int height, int gravity)
		{
			Amazon_Show(width, height, gravity);
		}

		public static void Hide()
		{
			Amazon_Hide();
		}
	}

	public class ChartBoost
	{
		public static void Init()
		{
			CB_Init(AJavaTools.Properties.GetChartBoostAppID(), AJavaTools.Properties.GetChartBoostAppSignature());
		}

		public static void LogEvent(string eventID)
		{
			CB_SendEvent(eventID);
		}

		public static void StartSession()
		{
			CB_StartSession();
		}

		public static void Show(string placement)
		{
			CB_Show(placement);
		}

		internal static void OnDestroy()
		{
			CB_OnDestroy();
		}
	}

	public const int GRAVITY_BOTTOM = 80;

	public const int GRAVITY_CENTER = 17;

	public const int GRAVITY_CENTER_HORIZONTAL = 1;

	public const int GRAVITY_CENTER_VERTICAL = 16;

	public const int GRAVITY_LEFT = 3;

	public const int GRAVITY_RIGHT = 5;

	public const int GRAVITY_TOP = 48;

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	private static AndroidJavaClass _aads;

	private static AndroidJavaClass _tapjoy;

	private static AndroidJavaClass _custom;

	private static AndroidJavaClass _playhaven;

	private static AndroidJavaClass _amazon;

	private static AndroidJavaClass _cb;

	public static AndroidJavaClass aads
	{
		get
		{
			if (_aads == null)
			{
				_aads = JniUtils.FindClass("com.glu.plugins.aads.AAds");
			}
			return _aads;
		}
	}

	public static AndroidJavaClass tapjoy
	{
		get
		{
			if (_tapjoy == null)
			{
				_tapjoy = JniUtils.FindClass("com.glu.plugins.aads.tapjoy.TapjoyGlu");
			}
			return _tapjoy;
		}
	}

	public static AndroidJavaClass custom
	{
		get
		{
			if (_custom == null)
			{
				_custom = JniUtils.FindClass("com.glu.plugins.aads.custom.CustomGlu");
			}
			return _custom;
		}
	}

	public static AndroidJavaClass playhaven
	{
		get
		{
			if (_playhaven == null)
			{
				_playhaven = JniUtils.FindClass("com.glu.plugins.aads.playhaven.PlayHavenGlu");
			}
			return _playhaven;
		}
	}

	public static AndroidJavaClass amazon
	{
		get
		{
			if (_amazon == null)
			{
				_amazon = JniUtils.FindClass("com.glu.plugins.aads.amazon.AmazonGlu");
			}
			return _amazon;
		}
	}

	public static AndroidJavaClass CB
	{
		get
		{
			if (_cb == null)
			{
				_cb = JniUtils.FindClass("com.glu.plugins.aads.chartboost.ChartboostGlu");
			}
			return _cb;
		}
	}
#endif

	public static void Init(GameObject gameObject = null)
	{
		AAds_Init(EW2Shipped.DebugBuild);
		if (gameObject == null)
		{
			gameObject = AJavaTools.GetPluginsGameObject();
		}
		gameObject.AddComponent<AAds>();
		Advertising.Init();
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			if (Tapjoy.Initialized)
			{
				Tapjoy.HandlePause();
			}
		}
		else if (Tapjoy.Initialized)
		{
			Tapjoy.HandleResume();
		}
	}

	private void OnDestroy()
	{
		ChartBoost.OnDestroy();
		Advertising.Destroy();
	}

	private static void AAds_Init(bool debug)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		aads.CallStaticSafe("init", debug);
#else
#endif
	}

	private static void Tapjoy_Init(string gameObjectName, string appID, string secretKey, string adSize)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		using (AndroidJavaObject androidJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlatformEnvironment"))
		{
			using (AndroidJavaObject androidJavaObject2 = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityTapjoyCallbacks", gameObjectName))
			{
				tapjoy.CallStaticSafe("init", androidJavaObject, androidJavaObject2, appID, secretKey, adSize);
			}
		}
#else
#endif
	}

	private static void Tapjoy_SetPadding(int left, int top, int right, int bottom)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("setPadding", left, top, right, bottom);
#else
#endif
	}

	private static void Tapjoy_Show(int width, int height, int gravity)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("show", width, height, gravity);
#else
#endif
	}

	private static void Tapjoy_Hide()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("hide");
#else
#endif
	}

	private static bool Tapjoy_IsAvailable()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return tapjoy.CallStaticSafe<bool>("isAvailable", new object[0]);
#else
		return false;
#endif
	}

	private static void Tapjoy_Launch()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("launch");
#else
#endif
	}

	private static void Tapjoy_ShowFullScreenAd()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("showFullScreenAd");
#else
#endif
	}

	private static void Tapjoy_ActionComplete(string actionID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("actionComplete", actionID);
#else
#endif
	}

	private static void Tapjoy_GetPoints()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("getPoints");
#else
#endif
	}

	private static void Tapjoy_ClearPoints()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("clearPoints");
#else
#endif
	}

	private static string Tapjoy_GetUserID()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return tapjoy.CallStaticSafe<string>("getUserID", new object[0]);
#else
		return "";
#endif
	}

	public static void Tapjoy_SetUserID(string userID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("setUserID", userID);
#else
#endif
	}

	public static void Tapjoy_HandlePause()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("onPause");
#else
#endif
	}

	public static void Tapjoy_HandleResume()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		tapjoy.CallStaticSafe("onResume");
#else
#endif
	}

	private static void Custom_Init(string tag, string gameObjectName, string mainImage, string altImage)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("init", tag, gameObjectName, mainImage, altImage);
#else
#endif
	}

	private static void Custom_SetPadding(string tag, int left, int top, int right, int bottom)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("setPadding", tag, left, top, right, bottom);
#else
#endif
	}

	private static void Custom_Show(string tag, int width, int height, int gravity)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("show", tag, width, height, gravity);
#else
#endif
	}

	private static void Custom_Hide(string tag)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("hide", tag);
#else
#endif
	}

	private static void Custom_HideAll()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("hideAll");
#else
#endif
	}

	private static bool Custom_IsAvailable(string tag)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return custom.CallStaticSafe<bool>("isAvailable", new object[1] { tag });
#else
		return false;
#endif
	}

	private static bool Custom_IsActive(string tag)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return custom.CallStaticSafe<bool>("isActive", new object[1] { tag });
#else
		return false;
#endif
	}

	private static void Custom_SetText(string tag, string text, int typeface, int style, float size, int color)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("setText", tag, text, typeface, style, size, color);
#else
#endif
	}

	private static void Custom_Attach(string tag, string toTag)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		custom.CallStaticSafe("attach", tag, toTag);
#else
#endif
	}

	private static int Custom_GetSourceWidth(string tag)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return custom.CallStaticSafe<int>("getSourceWidth", new object[1] { tag });
#else
		return 0;
#endif
	}

	private static int Custom_GetSourceHeight(string tag)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return custom.CallStaticSafe<int>("getSourceHeight", new object[1] { tag });
#else
		return 0;
#endif
	}

	private static void PlayHaven_Init(string gameObjectName, string token, string secret)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		using (AndroidJavaObject androidJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlatformEnvironment"))
		{
			using (AndroidJavaObject androidJavaObject2 = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlayHavenCallbacks", gameObjectName, AJavaTools.GameInfo.GetPackageName()))
			{
				playhaven.CallStaticSafe("init", androidJavaObject, androidJavaObject2, token, secret);
				UnityLauncherActivity.AddStaticListener("com.glu.plugins.aads.playhaven.PlayHavenGlu");
			}
		}
#else
#endif
	}

	private static void PlayHaven_Show(string placement)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		playhaven.CallStaticSafe("show", placement);
#else
#endif
	}

	private static void PlayHaven_ShowSync(string placement)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		playhaven.CallStaticSafe("showSync", placement);
#else
#endif
	}

	private static void PlayHaven_ReportResolution(string sku, int quantity, string resolution)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		playhaven.CallStaticSafe("reportResolution", sku, quantity, resolution);
#else
#endif
	}

	private static void Amazon_Init(string appID, string adSize)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		amazon.CallStaticSafe("init", appID, adSize);
#else
#endif
	}

	private static void Amazon_SetPadding(int left, int top, int right, int bottom)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		amazon.CallStaticSafe("setPadding", left, top, right, bottom);
#else
#endif
	}

	private static void Amazon_Show(int width, int height, int gravity)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		amazon.CallStaticSafe("show", width, height, gravity);
#else
#endif
	}

	private static void Amazon_Hide()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		amazon.CallStaticSafe("hide");
#else
#endif
	}

	private static void CB_Init(string AppID, string AppSecret)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		using (AndroidJavaObject androidJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlatformEnvironment"))
		{
			CB.CallStaticSafe("init", androidJavaObject, AppID, AppSecret);
		}
		using (AndroidJavaObject androidJavaObject2 = JniUtils.Instantiate("com.glu.plugins.aads.unity.ChartboostGluActivityListener"))
		{
			UnityLauncherActivity.AddListener("com.glu.plugins.aads.chartboost.ChartboostGlu", androidJavaObject2.GetRawObject());
		}
#else
#endif
	}

	private static void CB_StartSession()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		CB.CallStaticSafe("startSession");
#else
#endif
	}

	private static void CB_SendEvent(string eventID)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		CB.CallStaticSafe("sendEvent", eventID);
#else
#endif
	}

	private static void CB_Show(string placement)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		CB.CallStaticSafe("show", placement);
#else
#endif
	}

	private static void CB_OnDestroy()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (CB != null)
		{
			CB.CallStaticSafe("onDestroy");
		}
#else
#endif
	}
}
