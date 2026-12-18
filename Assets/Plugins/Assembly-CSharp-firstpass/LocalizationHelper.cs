using UnityEngine;

// Public release (2026-12-02, second review R7, the user: "Blank stored, redirect active"): the PlayHaven / Tapjoy / Flurry keys
// and the per-user notification URLs are blanked (""); no code reads their getters (only getBuildType / getRateGameURL are called).
public class LocalizationHelper
{
	private const string VERSION = "0.0.1";

	private static string LOCALIZED_BUILD_TYPE;

	private static string LOCALIZED_PLAYHAVEN_APP_ID;

	private static string LOCALIZED_PLAYHAVEN_SECRET_KEY;

	private static string LOCALIZED_TAPJOY_APP_ID;

	private static string LOCALIZED_TAPJOY_SECRET_KEY;

	private static string LOCALIZED_TAPJOY_PPA_ID;

	private static string LOCALIZED_FLURRY_KEY;

	private static string LOCALIZED_RATE_GAME_URL;

	private static string LOCALIZED_FORCE_UPGRADE_URL;

	private static string LOCALIZED_SERVER_NOTIFICATION_URL;

	private static string LOCALIZED_SERVER_NOTIFICATION_SKU;

	public static string getBuildType
	{
		get
		{
			return AJavaTools.Properties.GetBuildType();
		}
	}

	public static string getBuildLocal
	{
		get
		{
			return AJavaTools.Properties.GetBuildLocale();
		}
	}

	public static string getPlayHavenAppID
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (text == "google" && text2 == "ko")
			{
				LOCALIZED_PLAYHAVEN_APP_ID = "";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_PLAYHAVEN_APP_ID = "";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_PLAYHAVEN_APP_ID = "";
			}
			else if (text == "amazon")
			{
				LOCALIZED_PLAYHAVEN_APP_ID = "";
			}
			else
			{
				LOCALIZED_PLAYHAVEN_APP_ID = "";
			}
			return LOCALIZED_PLAYHAVEN_APP_ID;
		}
	}

	public static string getPlayHavenSecretkey
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (text == "google" && text2 == "ko")
			{
				LOCALIZED_PLAYHAVEN_SECRET_KEY = "";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_PLAYHAVEN_SECRET_KEY = "";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_PLAYHAVEN_SECRET_KEY = "";
			}
			else if (text == "amazon")
			{
				LOCALIZED_PLAYHAVEN_SECRET_KEY = "";
			}
			else
			{
				LOCALIZED_PLAYHAVEN_SECRET_KEY = "";
			}
			return LOCALIZED_PLAYHAVEN_SECRET_KEY;
		}
	}

	public static string getTapjoyAppID
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (text == "google" && text2 == "ko")
			{
				LOCALIZED_TAPJOY_APP_ID = "";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_TAPJOY_APP_ID = "";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_TAPJOY_APP_ID = "";
			}
			else if (text == "amazon")
			{
				LOCALIZED_TAPJOY_APP_ID = "";
			}
			else
			{
				LOCALIZED_TAPJOY_APP_ID = "";
			}
			return LOCALIZED_TAPJOY_APP_ID;
		}
	}

	public static string getTapjoySecretkey
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (text == "google" && text2 == "ko")
			{
				LOCALIZED_TAPJOY_SECRET_KEY = "";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_TAPJOY_SECRET_KEY = "";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_TAPJOY_SECRET_KEY = "";
			}
			else if (text == "amazon")
			{
				LOCALIZED_TAPJOY_SECRET_KEY = "";
			}
			else
			{
				LOCALIZED_TAPJOY_SECRET_KEY = "";
			}
			return LOCALIZED_TAPJOY_SECRET_KEY;
		}
	}

	public static string getTapjoyPPAID
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (text == "google" && text2 == "ko")
			{
				LOCALIZED_TAPJOY_PPA_ID = "";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_TAPJOY_PPA_ID = "";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_TAPJOY_PPA_ID = "";
			}
			else if (text == "amazon")
			{
				LOCALIZED_TAPJOY_PPA_ID = "";
			}
			else
			{
				LOCALIZED_TAPJOY_PPA_ID = "";
			}
			return LOCALIZED_TAPJOY_PPA_ID;
		}
	}

	public static string getFlurryKey
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (EW2Shipped.DebugBuild)
			{
				if (text == "google" && text2 == "ko")
				{
					LOCALIZED_FLURRY_KEY = "";
				}
				else if (text == "google" && text2 == "ja")
				{
					LOCALIZED_FLURRY_KEY = "";
				}
				else if (text == "google" && text2 == "zh")
				{
					LOCALIZED_FLURRY_KEY = "";
				}
				else if (text == "amazon")
				{
					LOCALIZED_FLURRY_KEY = "";
				}
				else
				{
					LOCALIZED_FLURRY_KEY = "";
				}
			}
			else if (text == "google" && text2 == "ko")
			{
				LOCALIZED_FLURRY_KEY = "";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_FLURRY_KEY = "";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_FLURRY_KEY = "";
			}
			else if (text == "amazon")
			{
				LOCALIZED_FLURRY_KEY = "";
			}
			else
			{
				LOCALIZED_FLURRY_KEY = "";
			}
			return LOCALIZED_FLURRY_KEY;
		}
	}

	public static string getRateGameURL
	{
		get
		{
			string text = getBuildType;
			if (text.Contains("google"))
			{
				LOCALIZED_RATE_GAME_URL = "market://details?id=" + AJavaTools.GameInfo.GetPackageName();
			}
			else
			{
				LOCALIZED_RATE_GAME_URL = "amzn://apps/android?p=" + AJavaTools.GameInfo.GetPackageName();
			}
			return Glu.Plugins.OffDevice.EW2StoreLink.ForPlatform(LOCALIZED_RATE_GAME_URL);   // CD-044 (L-PLAT-19): PC opens the Play Store page in the browser
		}
	}

	public static string getServerNotificationURL
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (EW2Shipped.DebugBuild)
			{
				if (text == "google" && text2 == "ko")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else if (text == "google" && text2 == "ja")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else if (text == "google" && text2 == "zh")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else if (text == "google" && text2 == "de")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else if (text == "google" && text2 == "fr")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else if (text == "google" && text2 == "pt")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else if (text == "amazon")
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
				else
				{
					LOCALIZED_SERVER_NOTIFICATION_URL = "";
				}
			}
			else if (text == "google" && text2 == "ko")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_Korea/notifications.txt";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_Japan/notifications.txt";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_China/notifications.txt";
			}
			else if (text == "google" && text2 == "de")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_German/notifications.txt";
			}
			else if (text == "google" && text2 == "fr")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_France/notifications.txt";
			}
			else if (text == "google" && text2 == "pt")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_Portuguese/notifications.txt";
			}
			else if (text == "amazon")
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2_Amazon/notifications.txt";
			}
			else
			{
				LOCALIZED_SERVER_NOTIFICATION_URL = "http://gluservices.s3.amazonaws.com/PushNotifications/EternityWarriors2/EW2/notifications.txt";
			}
			Debug.Log("LocalizationHelper: LOCALIZED_SERVER_NOTIFICATION_URL -" + LOCALIZED_SERVER_NOTIFICATION_URL);
			return LOCALIZED_SERVER_NOTIFICATION_URL;
		}
	}

	public static string getServerNotificationSKU
	{
		get
		{
			string text = getBuildType;
			string text2 = getBuildLocal;
			if (text == "google" && text2 == "ko")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_KOREA";
			}
			else if (text == "google" && text2 == "ja")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_JAPAN";
			}
			else if (text == "google" && text2 == "zh")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_CHINA";
			}
			else if (text == "google" && text2 == "de")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_GERMAN";
			}
			else if (text == "google" && text2 == "fr")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_FRANCE";
			}
			else if (text == "google" && text2 == "pt")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_PORTUGUESE";
			}
			else if (text == "amazon")
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2_AMAZON";
			}
			else
			{
				LOCALIZED_SERVER_NOTIFICATION_SKU = "ETERNITY_WARRIORS_2";
			}
			Debug.Log("LocalizationHelper: LOCALIZED_SERVER_NOTIFICATION_SKU -" + LOCALIZED_SERVER_NOTIFICATION_SKU);
			return LOCALIZED_SERVER_NOTIFICATION_SKU;
		}
	}
}
