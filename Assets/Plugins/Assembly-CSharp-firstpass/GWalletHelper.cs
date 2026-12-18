using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.XPath;
using Glu.Plugins.AAds;
using Glu.Plugins.AInAppPurchase;
using Glu.Plugins.AMiscUtils;
using Glu.Plugins.GWalletHelper_Private;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class GWalletHelper : MonoBehaviour
{
	public struct GWCombinedBillingRecommendation_Unity
	{
		public bool isSubscription;

		public GWIAPRecommendation_Unity iap;

		public GWSubscriptionRecommendation_Unity sub;
	}

	private const string VERSION = "2.4.1";

	private const string GWALLET_SERVER_STAGE = "http://gwallet-stage.glu.com/wallet-server/";

	private const string GWALLET_SERVER_CERTIFICATION = "http://gwallet-cert.glu.com/wallet-server/";

	private const string GWALLET_SERVER_PREPROD = "http://gwallet-pp.glu.com/wallet-server/";

	private const string GWALLET_SERVER_LIVE = "http://gwallet.glu.com/wallet-server/";

	private const string LocalHardCurrencyKey = "large_hadron_collider_identifier";

	private const string DefaultPassword = "gluheartandroid!";

	private const string EVENT_NOTIFICATION_IMPRESSION = "NOTIFICATION_IMPRESSION";

	private const string EVENT_NOTIFICATION_CLICKTHROUGH = "NOTIFICATION_CLICKTHROUGH";

	private const string EVENT_SESSION_START = "SESSION_START";

	private const string EVENT_SESSION_END = "SESSION_END";

	public const string NOTIFICATION_LOCATION_BANK = "BANK";

	public const string NOTIFICATION_LOCATION_STORE = "STORE";

	public const string NOTIFICATION_LOCATION_LAUNCH = "LAUNCH";

	private const string NOTIFICATION_DISPLAY_TYPE_OUT_OF_GAME = "OUT_OF_GAME";

	private const string NOTIFICATION_NOTE_TYPE_ANNOUNCEMENT = "ANNOUNCEMENT";

	private const string NOTIFICATION_NOTE_TYPE_INTERSTITIAL = "INTERSTITIAL";

	private const string NOTIFICATION_NOTE_TYPE_INCENTIVIZED_INTERSTITIAL = "INCENTIVIZED_INTERSTITIAL";

	private const string NOTIFICATION_NOTE_TYPE_VGP = "VGP";

	private const string NOTIFICATION_NOTE_TYPE_IAP = "IAP";

	private const string NOTIFICATION_NOTE_TYPE_SUBSCRIPTION_IAP = "SUBSCRIPTION_IAP";

	private const string NOTIFICATION_NOTE_TYPE_LAUNCH_GAME = "LAUNCH_GAME";

	private const string NOTIFICATION_NOTE_TYPE_ANNOUNCEMENT_TEXT = "ANNOUNCEMENT_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_INTERSTITIAL_TEXT = "INTERSTITIAL_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_INCENTIVIZED_INTERSTITIAL_TEXT = "INCENTIVIZED_INTERSTITIAL_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_VGP_TEXT = "VGP_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_IAP_TEXT = "IAP_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_SUBSCRIPTION_IAP_TEXT = "SUBSCRIPTION_IAP_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_LAUNCH_GAME_TEXT = "LAUNCH_GAME_TEXT";

	private const string NOTIFICATION_NOTE_TYPE_PLAYHAVEN = "PLAYHAVEN";

	private static GameObject go;

	private static bool gwalletEnabled;

	private static int transactionId;

	private int balance;

	private float lastCFAttempt;

	private static bool disableBackKeyThisUpdate;

	public static GWSubscriptionRecommendation_Unity[] subscription_recommendations;

	public static GWIAPRecommendation_Unity[] iap_recommendations;

	public static GWCombinedBillingRecommendation_Unity[] combined_recommendations;

	public static string[] owned_subscriptions;

	private static GWNotification_Unity[] notification_recommendations;

	private static int? lhc;

	private static bool location_launch_loaded;

	private static bool location_store_loaded;

	private static bool location_bank_loaded;

	private static string activeNotificationType;

	private static int activeNotificationID;

	private static string activeNotificationURI;

	public static int LocalHardCurrency
	{
		get
		{
			if (!lhc.HasValue)
			{
				throw new InvalidOperationException("GWalletHelper is not initialized");
			}
			return lhc.Value;
		}
		set
		{
			string clearText = value.ToString();
			string password = AJavaTools.DeviceInfo.GetAndroidID() ?? "gluheartandroid!";
			Preferences preferences = new Preferences();
			preferences.SetString("large_hadron_collider_identifier", Base64Encode(Encrypt(clearText, password)));
			preferences.WriteAsXml(GetSharedPreferencesPath());
			lhc = value;
			OnBalanceChanged();
		}
	}

	public static void Init(GameObject gameObject)
	{
		string gWalletSKU = AJavaTools.Properties.GetGWalletSKU();
		Log("GWalletHelper Version: 2.4.1");
		gwalletEnabled = !string.IsNullOrEmpty(gWalletSKU) && GWallet.IsDeviceSupported();
		go = gameObject;
		TransferHardCurrencyFromPlayerPrefs();
		try
		{
			lhc = ReadLocalHardCurrency();
		}
		catch (Exception ex)
		{
			LogError("Error reading local hard currency: " + ex.ToString());
			lhc = 0;
		}
		if (gwalletEnabled)
		{
			gameObject.AddComponent<GWalletHelper>();
		}
		else
		{
			OnBalanceChanged();
		}
	}

	private static int GetNextTransactionId()
	{
		return ++transactionId;
	}

	private static string AppendTranscactionId(string text)
	{
		return text + " [#" + GetNextTransactionId() + "]";
	}

	private void Awake()
	{
		transactionId = 0;
		string storeProvider = GetStoreProvider();
		string gWalletSKU = AJavaTools.Properties.GetGWalletSKU();
		GWallet.Init(storeProvider, gWalletSKU, (!EW2Shipped.DebugBuild) ? "http://gwallet.glu.com/wallet-server/" : "http://gwallet-pp.glu.com/wallet-server/", base.gameObject.name, "onGWalletEvent");
		Log("GWallet Version: " + GWallet.GetVersion());
		GWallet.LogEvent("Session Start", "SESSION_START");
		CheckBillingRecommendations();
		CheckNotifications();
	}

	private void Update()
	{
		GWallet.Update((int)Time.deltaTime);
		if (LocalHardCurrency > 0 && Time.realtimeSinceStartup - lastCFAttempt > 10f)
		{
			lastCFAttempt = Time.realtimeSinceStartup;
			int pReturnBalance = -1;
			if (GWallet.AddCurrency((uint)LocalHardCurrency, "Pre-existing balance added to gWallet", "CREDIT_BALANCE_CARRIED_FORWARD", ref pReturnBalance) == eGWalletCompletionStatus.GWALLET_SUCCESS)
			{
				Log("Balance carry forward successful, zeroing local hard currency");
				LocalHardCurrency = 0;
			}
		}
		int pReturnBalance2 = balance;
		GWallet.GetBalance(ref pReturnBalance2);
		if (pReturnBalance2 != balance)
		{
			balance = pReturnBalance2;
			Log("Received new balance");
			OnBalanceChanged();
		}
	}

	private static void OnBalanceChanged()
	{
		go.SendMessage("onGWalletBalanceChanged");
	}

	private void LateUpdate()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && !disableBackKeyThisUpdate)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && !disableBackKeyThisUpdate)
#endif
		{
			if (AAds.Custom.IsActive("LAUNCH"))
			{
				AAds.Custom.Hide("LAUNCH");
				AAds.Custom.Hide("LAUNCH-close");
				SendMessage("onGWalletDisplayDismissed", false);
			}
			else if (AAds.Custom.IsActive("BANK"))
			{
				AAds.Custom.Hide("BANK");
				AAds.Custom.Hide("BANK-close");
				SendMessage("onGWalletDisplayDismissed", false);
			}
			else if (AAds.Custom.IsActive("STORE"))
			{
				AAds.Custom.Hide("STORE");
				AAds.Custom.Hide("STORE-close");
				SendMessage("onGWalletDisplayDismissed", false);
			}
		}
		disableBackKeyThisUpdate = false;
	}

	private void OnApplicationPause(bool pause)
	{
		Log("GWalletHelper.OnApplicationPause( " + pause + " )");
		if (pause)
		{
			GWallet.Pause();
			GWallet.LogEvent("Session End", "SESSION_END");
		}
		else
		{
			GWallet.Resume();
			GWallet.LogEvent("Session Start", "SESSION_START");
		}
	}

	private void OnDestroy()
	{
		gwalletEnabled = false;
		lhc = null;
		go = null;
		Log("GWalletHelper.OnApplicationQuit()");
		GWallet.LogEvent("Session End", "SESSION_END");
		GWallet.Destroy();
	}

	public static bool IsDeviceSupported()
	{
		return gwalletEnabled;
	}

	public static bool IsSubscriptionRecommendationAvailable()
	{
		return subscription_recommendations != null && subscription_recommendations.Length > 0;
	}

	public static bool IsIAPRecommendationAvailable()
	{
		return iap_recommendations != null && iap_recommendations.Length > 0;
	}

	public static bool IsBillingRecommendationAvailable()
	{
		return IsSubscriptionRecommendationAvailable() || IsIAPRecommendationAvailable();
	}

	public static bool IsGWalletDisplayActive()
	{
		if (AAds.Custom.IsActive("LAUNCH") || AAds.Custom.IsActive("STORE") || AAds.Custom.IsActive("BANK"))
		{
			return true;
		}
		return false;
	}

	private static int ReadLocalHardCurrency()
	{
		Preferences preferences = Preferences.CreateFromXml(GetSharedPreferencesPath());
		string text = preferences.GetString("large_hadron_collider_identifier");
		if (!text.IsEmpty())
		{
			string password = AJavaTools.DeviceInfo.GetAndroidID() ?? "gluheartandroid!";
			return int.Parse(Decrypt(Base64Decode(text), password));
		}
		return 0;
	}

	private static IEnumerable<XPathNavigator> Traverse(XPathNodeIterator iter)
	{
		foreach (XPathNavigator item in iter)
		{
			yield return item;
		}
	}

	public static int GetBalance()
	{
		if (IsDeviceSupported())
		{
			int pReturnBalance = 0;
			eGWalletCompletionStatus eGWalletCompletionStatus2 = GWallet.GetBalance(ref pReturnBalance);
			if (eGWalletCompletionStatus2 == eGWalletCompletionStatus.GWALLET_SUCCESS)
			{
				return pReturnBalance;
			}
			LogError("GWallet GetBalance Failed - Error Code: " + eGWalletCompletionStatus2);
		}
		return LocalHardCurrency;
	}

	public static void AddCurrency(int amount, string type, string desc)
	{
		Log("GWalletHelper.AddCurrency( " + amount + ", " + type + ", " + desc + " )");
		if (amount == 0)
		{
			return;
		}
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount", amount, "amount < 0");
		}
		if (IsDeviceSupported())
		{
			int pReturnBalance = -1;
			eGWalletCompletionStatus eGWalletCompletionStatus2 = GWallet.AddCurrency((uint)amount, AppendTranscactionId(desc), type, ref pReturnBalance);
			if (eGWalletCompletionStatus2 == eGWalletCompletionStatus.GWALLET_SUCCESS)
			{
				return;
			}
			LogError("GWallet AddCurrency Failed - Error Code: " + eGWalletCompletionStatus2);
		}
		LocalHardCurrency += amount;
	}

	public static void SubtractCurrency(int amount, string type, string desc)
	{
		Log("GWalletHelper.SubtractCurrency( " + amount + ", " + type + ", " + desc + " )");
		if (amount == 0)
		{
			return;
		}
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount", amount, "amount < 0");
		}
		if (IsDeviceSupported())
		{
			int pReturnBalance = -1;
			eGWalletCompletionStatus eGWalletCompletionStatus2 = GWallet.SubtractCurrency((uint)amount, AppendTranscactionId(desc), type, ref pReturnBalance);
			if (eGWalletCompletionStatus2 == eGWalletCompletionStatus.GWALLET_SUCCESS)
			{
				return;
			}
			LogError("GWallet SubtractCurrency Failed - Error Code: " + eGWalletCompletionStatus2);
		}
		LocalHardCurrency -= amount;
	}

	public static void AddSoftCurrency(int amount, string type, string desc)
	{
		Log("GWalletHelper.AddSoftCurrency( " + amount + ", " + type + ", " + desc + " )");
		if (amount == 0)
		{
			return;
		}
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount", amount, "amount < 0");
		}
		if (IsDeviceSupported())
		{
			eGWalletCompletionStatus eGWalletCompletionStatus2 = GWallet.AddSoftCurrency(amount, AppendTranscactionId(desc), type);
			if (eGWalletCompletionStatus2 != eGWalletCompletionStatus.GWALLET_SUCCESS)
			{
				Log("GWallet AddSoftCurrency Failed - Error Code: " + eGWalletCompletionStatus2);
			}
		}
	}

	public static void SubtractSoftCurrency(int amount, string type, string desc)
	{
		Log("GWalletHelper.SubtractSoftCurrency( " + amount + ", " + type + ", " + desc + " )");
		if (amount == 0)
		{
			return;
		}
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount", amount, "amount < 0");
		}
		if (IsDeviceSupported())
		{
			eGWalletCompletionStatus eGWalletCompletionStatus2 = GWallet.SubtractSoftCurrency(amount, AppendTranscactionId(desc), type);
			if (eGWalletCompletionStatus2 != eGWalletCompletionStatus.GWALLET_SUCCESS)
			{
				Log("GWallet SubtractSoftCurrency Failed - Error Code: " + eGWalletCompletionStatus2);
			}
		}
	}

	public static string GetStoreProvider()
	{
		if (AJavaTools.Properties.IsBuildAmazon())
		{
			return "AMAZON_APPSTORE_FOR_ANDROID";
		}
		return "ANDROID_MARKET";
	}

	public static void TransferHardCurrencyFromPlayerPrefs()
	{
		string sharedPreferencesPath = GetSharedPreferencesPath();
		if (!File.Exists(sharedPreferencesPath))
		{
			string text = null;
			if (PlayerPrefs.HasKey("large_hadron_collider_identifier"))
			{
				text = PlayerPrefs.GetString("large_hadron_collider_identifier");
			}
			else
			{
				if (true)
				{
					string filesPath = AJavaTools.GameInfo.GetFilesPath();
					filesPath = Path.GetDirectoryName(filesPath);
					filesPath = Path.Combine(filesPath, "shared_prefs");
					string path = Path.Combine(filesPath, AJavaTools.GameInfo.GetPackageName()) + ".xml";
					try
					{
						text = Preferences.CreateFromXml(path).GetString("large_hadron_collider_identifier");
					}
					catch (IOException ex)
					{
						LogError("Failed to read from prefs: " + ex.ToString());
					}
				}
			}
			Preferences preferences = new Preferences();
			if (!text.IsEmpty())
			{
				preferences.SetString("large_hadron_collider_identifier", text);
			}
			preferences.WriteAsXml(sharedPreferencesPath);
		}
		if (PlayerPrefs.HasKey("large_hadron_collider_identifier"))
		{
			PlayerPrefs.DeleteKey("large_hadron_collider_identifier");
			PlayerPrefs.Save();
		}
	}

	private static string GetSharedPreferencesPath()
	{
		string path = Application.persistentDataPath;
		if (true)
		{
			path = AJavaTools.GameInfo.GetFilesPath();
			path = Path.GetDirectoryName(path);
			path = Path.Combine(path, "shared_prefs");
		}
		return Path.Combine(path, "GWalletHelper") + ".xml";
	}

	private void CheckBillingRecommendations()
	{
		Log("GWalletHelper.CheckBillingRecommendations()");
		int numSubscriptionPlans = GWallet.GetNumSubscriptionPlans();
		owned_subscriptions = new string[numSubscriptionPlans];
		for (int i = 0; i < numSubscriptionPlans; i++)
		{
			GWSubscriptionPlan_Unity subscriptionPlan = default(GWSubscriptionPlan_Unity);
			GWallet.GetSubscriptionPlanAtIndex(i, ref subscriptionPlan);
			owned_subscriptions[i] = subscriptionPlan.m_planName;
		}
		bool flag = false;
		int numSubscriptionRecommendations = GWallet.GetNumSubscriptionRecommendations();
		if (subscription_recommendations == null || numSubscriptionRecommendations != subscription_recommendations.Length)
		{
			subscription_recommendations = new GWSubscriptionRecommendation_Unity[numSubscriptionRecommendations];
			flag = true;
		}
		Log("Number of recommended subscriptions: " + numSubscriptionRecommendations);
		GWSubscriptionRecommendation_Unity[] array = new GWSubscriptionRecommendation_Unity[numSubscriptionRecommendations];
		for (int j = 0; j < numSubscriptionRecommendations; j++)
		{
			GWallet.GetSubscriptionRecommendationAtIndex(j, ref array[j]);
		}
		for (int k = 0; k < numSubscriptionRecommendations; k++)
		{
			int num = k;
			for (int l = k + 1; l < numSubscriptionRecommendations; l++)
			{
				if (array[l].m_displayOrder < array[num].m_displayOrder)
				{
					num = l;
				}
			}
			if (num != k)
			{
				GWSubscriptionRecommendation_Unity gWSubscriptionRecommendation_Unity = array[k];
				array[k] = array[num];
				array[num] = gWSubscriptionRecommendation_Unity;
			}
		}
		for (int m = 0; m < numSubscriptionRecommendations; m++)
		{
			string storeSkuCode = subscription_recommendations[m].m_storeSkuCode;
			Log("subscription[" + m + "]: " + array[m].m_planName + " " + array[m].m_storeSkuCode + " " + array[m].m_displayUrl);
			array[m].m_storeSkuCode = array[m].m_storeSkuCode.Trim();
			subscription_recommendations[m] = array[m];
			if (storeSkuCode == null || !storeSkuCode.Equals(subscription_recommendations[m].m_storeSkuCode))
			{
				Log("Found new subscription");
				flag = true;
			}
		}
		if (flag)
		{
			Log("Received new subscription recommendations");
			SendMessage("onGWalletSubscriptionRecommendationsChanged");
		}
		bool flag2 = false;
		numSubscriptionRecommendations = GWallet.GetNumIAPRecommendations();
		if (iap_recommendations == null || numSubscriptionRecommendations != iap_recommendations.Length)
		{
			iap_recommendations = new GWIAPRecommendation_Unity[numSubscriptionRecommendations];
			flag2 = true;
		}
		Log("Number of recommended iaps: " + numSubscriptionRecommendations);
		GWIAPRecommendation_Unity[] array2 = new GWIAPRecommendation_Unity[numSubscriptionRecommendations];
		for (int n = 0; n < numSubscriptionRecommendations; n++)
		{
			GWallet.GetIAPRecommendationAtIndex(n, ref array2[n]);
		}
		for (int num2 = 0; num2 < numSubscriptionRecommendations; num2++)
		{
			int num3 = num2;
			for (int num4 = num2 + 1; num4 < numSubscriptionRecommendations; num4++)
			{
				if (array2[num4].m_displayOrder < array2[num3].m_displayOrder)
				{
					num3 = num4;
				}
			}
			if (num3 != num2)
			{
				GWIAPRecommendation_Unity gWIAPRecommendation_Unity = array2[num2];
				array2[num2] = array2[num3];
				array2[num3] = gWIAPRecommendation_Unity;
			}
		}
		for (int num5 = 0; num5 < numSubscriptionRecommendations; num5++)
		{
			string storeSkuCode2 = iap_recommendations[num5].m_storeSkuCode;
			Log("iap[" + num5 + "]: " + array2[num5].m_itemName + " " + array2[num5].m_storeSkuCode + " " + array2[num5].m_displayUrl);
			array2[num5].m_storeSkuCode = array2[num5].m_storeSkuCode.Trim();
			iap_recommendations[num5] = array2[num5];
			if (storeSkuCode2 == null || !storeSkuCode2.Equals(iap_recommendations[num5].m_storeSkuCode))
			{
				Log("Found new iap");
				flag2 = true;
			}
		}
		if (flag2)
		{
			Log("Received new iap recommendations");
			SendMessage("onGWalletIAPRecommendationsChanged");
		}
		if (flag2 || flag)
		{
			CombineRecommendations();
		}
	}

	private void CombineRecommendations()
	{
		Log("GWalletHelper.CombineRecommendations()");
		combined_recommendations = new GWCombinedBillingRecommendation_Unity[((subscription_recommendations != null) ? subscription_recommendations.Length : 0) + ((iap_recommendations != null) ? iap_recommendations.Length : 0)];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string iAPOrdering = AJavaTools.Properties.GetIAPOrdering();
		for (int i = 0; i < iAPOrdering.Length; i++)
		{
			if (iAPOrdering[i] == 'i' && iap_recommendations != null && num2 < iap_recommendations.Length)
			{
				combined_recommendations[num].isSubscription = false;
				combined_recommendations[num].iap = iap_recommendations[num2];
				num++;
				num2++;
			}
			else if (iAPOrdering[i] == 's' && subscription_recommendations != null && num3 < subscription_recommendations.Length)
			{
				combined_recommendations[num].isSubscription = true;
				combined_recommendations[num].sub = subscription_recommendations[num3];
				num++;
				num3++;
			}
		}
		for (int j = 0; j < combined_recommendations.Length; j++)
		{
			Log("combined: " + combined_recommendations[j].isSubscription + " " + ((!combined_recommendations[j].isSubscription) ? combined_recommendations[j].iap.m_storeSkuCode : combined_recommendations[j].sub.m_storeSkuCode));
		}
		SendMessage("onGWalletBillingRecommendationsChanged");
	}

	private void CheckNotifications()
	{
		Log("GWalletHelper.CheckNotifications()");
		int numNotifications = GWallet.GetNumNotifications();
		if (numNotifications <= 0)
		{
			return;
		}
		if (notification_recommendations == null || numNotifications != notification_recommendations.Length)
		{
			notification_recommendations = new GWNotification_Unity[numNotifications];
		}
		Log("Number of notifications: " + numNotifications);
		for (int i = 0; i < numNotifications; i++)
		{
			int id = notification_recommendations[i].m_id;
			GWallet.GetNotificationAtIndex(i, ref notification_recommendations[i]);
			Log("notification[" + i + "]: " + notification_recommendations[i].m_id + " " + notification_recommendations[i].m_consumed + " " + notification_recommendations[i].m_displayType + " " + notification_recommendations[i].m_notificationType + " " + notification_recommendations[i].m_message);
			if (notification_recommendations[i].m_consumed || notification_recommendations[i].m_displayType.Equals("OUT_OF_GAME"))
			{
				continue;
			}
			if (id == notification_recommendations[i].m_id)
			{
				Log("Already added this notification");
			}
			else if ((notification_recommendations[i].m_displayType.Equals("LAUNCH") && !location_launch_loaded) || (notification_recommendations[i].m_displayType.Equals("STORE") && !location_store_loaded) || (notification_recommendations[i].m_displayType.Equals("BANK") && !location_bank_loaded))
			{
				if (notification_recommendations[i].m_notificationType.Equals("ANNOUNCEMENT"))
				{
					AAds.Custom.Init(notification_recommendations[i].m_displayType, base.gameObject.name, notification_recommendations[i].m_message, string.Empty);
				}
				else if (notification_recommendations[i].m_notificationType.Equals("INTERSTITIAL") || notification_recommendations[i].m_notificationType.Equals("INCENTIVIZED_INTERSTITIAL") || notification_recommendations[i].m_notificationType.Equals("VGP") || notification_recommendations[i].m_notificationType.Equals("IAP") || notification_recommendations[i].m_notificationType.Equals("SUBSCRIPTION_IAP") || notification_recommendations[i].m_notificationType.Equals("LAUNCH_GAME"))
				{
					AAds.Custom.Init(notification_recommendations[i].m_displayType, base.gameObject.name, notification_recommendations[i].m_message, string.Empty);
					AAds.Custom.Init(notification_recommendations[i].m_displayType + "-close", base.gameObject.name, "close", string.Empty);
					AAds.Custom.Attach(notification_recommendations[i].m_displayType + "-close", notification_recommendations[i].m_displayType);
				}
				if (notification_recommendations[i].m_displayType.Equals("LAUNCH"))
				{
					location_launch_loaded = true;
				}
				if (notification_recommendations[i].m_displayType.Equals("STORE"))
				{
					location_store_loaded = true;
				}
				if (notification_recommendations[i].m_displayType.Equals("BANK"))
				{
					location_bank_loaded = true;
				}
			}
		}
	}

	public static bool ShowNotification(string location)
	{
		Log("GWalletHelper.ShowNotification( " + location + " )");
		if (!IsDeviceSupported())
		{
			return false;
		}
		if (notification_recommendations != null)
		{
			for (int i = 0; i < notification_recommendations.Length; i++)
			{
				Log("notification[" + i + "]: " + notification_recommendations[i].m_id + " " + notification_recommendations[i].m_consumed + " " + notification_recommendations[i].m_displayType + " " + notification_recommendations[i].m_message);
				if (!notification_recommendations[i].m_consumed && notification_recommendations[i].m_displayType.Equals(location))
				{
					if (notification_recommendations[i].m_notificationType.Equals("ANNOUNCEMENT"))
					{
						AAds.Custom.Show(notification_recommendations[i].m_displayType, Screen.width, Screen.height, 17);
						GWallet.LogEvent(Convert.ToString(notification_recommendations[i].m_id), "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("INTERSTITIAL") || notification_recommendations[i].m_notificationType.Equals("INCENTIVIZED_INTERSTITIAL") || notification_recommendations[i].m_notificationType.Equals("LAUNCH_GAME"))
					{
						AAds.Custom.Show(notification_recommendations[i].m_displayType, Screen.width, Screen.height, 17);
						AAds.Custom.Show(notification_recommendations[i].m_displayType + "-close", Screen.width / 10, Screen.width / 10, 53);
						GWallet.LogEvent(Convert.ToString(notification_recommendations[i].m_id), "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("VGP") || notification_recommendations[i].m_notificationType.Equals("IAP") || notification_recommendations[i].m_notificationType.Equals("SUBSCRIPTION_IAP"))
					{
						AAds.Custom.Show(notification_recommendations[i].m_displayType, Screen.width, Screen.height, 17);
						AAds.Custom.Show(notification_recommendations[i].m_displayType + "-close", Screen.width / 10, Screen.width / 10, 53);
						GWallet.LogEvent(notification_recommendations[i].m_id + "-" + notification_recommendations[i].m_uri, "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("ANNOUNCEMENT_TEXT"))
					{
						AJavaTools.UI.ShowAlert(go.name, "onAnnouncementClick", "Alert", notification_recommendations[i].m_message, "OK", string.Empty, string.Empty);
						GWallet.LogEvent(Convert.ToString(notification_recommendations[i].m_id), "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("INTERSTITIAL_TEXT") || notification_recommendations[i].m_notificationType.Equals("INCENTIVIZED_INTERSTITIAL_TEXT"))
					{
						AJavaTools.UI.ShowAlert(go.name, "onInterstitialClick", "Alert", notification_recommendations[i].m_message, "Go", "Cancel", string.Empty);
						GWallet.LogEvent(Convert.ToString(notification_recommendations[i].m_id), "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("VGP_TEXT"))
					{
						AJavaTools.UI.ShowAlert(go.name, "onVGPClick", "Alert", notification_recommendations[i].m_message, "Get", "Cancel", string.Empty);
						GWallet.LogEvent(notification_recommendations[i].m_id + "-" + notification_recommendations[i].m_uri, "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("IAP_TEXT"))
					{
						AJavaTools.UI.ShowAlert(go.name, "onIAPClick", "Alert", notification_recommendations[i].m_message, "Buy", "Cancel", string.Empty);
						GWallet.LogEvent(notification_recommendations[i].m_id + "-" + notification_recommendations[i].m_uri, "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("SUBSCRIPTION_IAP_TEXT"))
					{
						AJavaTools.UI.ShowAlert(go.name, "onSubscriptionClick", "Alert", notification_recommendations[i].m_message, "Subscribe", "Cancel", string.Empty);
						GWallet.LogEvent(notification_recommendations[i].m_id + "-" + notification_recommendations[i].m_uri, "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("LAUNCH_GAME_TEXT"))
					{
						AJavaTools.UI.ShowAlert(go.name, "onLaunchGameClick", "Alert", notification_recommendations[i].m_message, "Launch", "Cancel", string.Empty);
						GWallet.LogEvent(Convert.ToString(notification_recommendations[i].m_id), "NOTIFICATION_IMPRESSION");
					}
					else if (notification_recommendations[i].m_notificationType.Equals("PLAYHAVEN"))
					{
						Advertising.ShowInterstitial(notification_recommendations[i].m_message);
						GWallet.LogEvent(Convert.ToString(notification_recommendations[i].m_id), "NOTIFICATION_IMPRESSION");
					}
					activeNotificationType = notification_recommendations[i].m_notificationType;
					activeNotificationID = notification_recommendations[i].m_id;
					activeNotificationURI = notification_recommendations[i].m_uri;
					notification_recommendations[i].m_consumed = true;
					GWallet.SetNotificationConsumed(notification_recommendations[i].m_id);
					disableBackKeyThisUpdate = true;
					return true;
				}
			}
		}
		return false;
	}

	private void onCustomTap(string info)
	{
		string[] array = info.Split('|');
		string text = array[0];
		string text2 = array[1];
		float num = float.Parse(array[2]);
		float num2 = float.Parse(array[3]);
		Log("Unity: onCustomTap [" + text + "] " + text2 + " at (" + num + "," + num2 + ")");
		if (text.Equals("LAUNCH") || text.Equals("STORE") || text.Equals("BANK"))
		{
			Log("Tapped on a " + activeNotificationType + " notification");
			if (activeNotificationType.Equals("ANNOUNCEMENT"))
			{
				GWallet.LogEvent(Convert.ToString(activeNotificationID), "NOTIFICATION_CLICKTHROUGH");
			}
			else if (activeNotificationType.Equals("INTERSTITIAL") || activeNotificationType.Equals("INCENTIVIZED_INTERSTITIAL"))
			{
				GWallet.LogEvent(Convert.ToString(activeNotificationID), "NOTIFICATION_CLICKTHROUGH");
				Application.OpenURL(activeNotificationURI);
			}
			else if (activeNotificationType.Equals("LAUNCH_GAME"))
			{
				GWallet.LogEvent(Convert.ToString(activeNotificationID), "NOTIFICATION_CLICKTHROUGH");
				string text3 = null;
				if (AJavaTools.Properties.IsBuildGoogle())
				{
					text3 = "market://details?id=" + activeNotificationURI;
				}
				else if (AJavaTools.Properties.IsBuildAmazon())
				{
					text3 = "amzn://apps/android?p=" + activeNotificationURI;
				}
				if (text3 != null)
				{
					AJavaTools.Util.LaunchGame(activeNotificationURI, text3);
				}
				else
				{
					LogError(string.Format("Store '{0}' is not supported", AJavaTools.Properties.GetBuildType()));
				}
			}
			else if (activeNotificationType.Equals("VGP"))
			{
				GWallet.LogEvent(activeNotificationID + "-" + activeNotificationURI, "NOTIFICATION_CLICKTHROUGH");
				SendMessage("onGWalletLaunchItem", activeNotificationURI);
			}
			else if (activeNotificationType.Equals("IAP"))
			{
				GWallet.LogEvent(activeNotificationID + "-" + activeNotificationURI, "NOTIFICATION_CLICKTHROUGH");
				AInAppPurchase.RequestPurchase(activeNotificationURI);
			}
			else if (activeNotificationType.Equals("SUBSCRIPTION_IAP"))
			{
				GWallet.LogEvent(activeNotificationID + "-" + activeNotificationURI, "NOTIFICATION_CLICKTHROUGH");
				AInAppPurchase.RequestPurchase(activeNotificationURI, ItemType.Subscription, "subscription");
			}
			AAds.Custom.Hide("LAUNCH");
			AAds.Custom.Hide("BANK");
			AAds.Custom.Hide("STORE");
			AAds.Custom.Hide("LAUNCH-close");
			AAds.Custom.Hide("BANK-close");
			AAds.Custom.Hide("STORE-close");
			if (text.StartsWith("LAUNCH"))
			{
				location_launch_loaded = false;
			}
			if (text.StartsWith("STORE"))
			{
				location_store_loaded = false;
			}
			if (text.StartsWith("BANK"))
			{
				location_bank_loaded = false;
			}
			SendMessage("onGWalletDisplayDismissed", false);
		}
		else if (text.EndsWith("-close"))
		{
			AAds.Custom.Hide("LAUNCH");
			AAds.Custom.Hide("BANK");
			AAds.Custom.Hide("STORE");
			AAds.Custom.Hide("LAUNCH-close");
			AAds.Custom.Hide("BANK-close");
			AAds.Custom.Hide("STORE-close");
			if (text.StartsWith("LAUNCH"))
			{
				location_launch_loaded = false;
			}
			if (text.StartsWith("STORE"))
			{
				location_store_loaded = false;
			}
			if (text.StartsWith("BANK"))
			{
				location_bank_loaded = false;
			}
			SendMessage("onGWalletDisplayDismissed", false);
		}
	}

	private void onAnnouncementClick(string info)
	{
		Log("GWalletHelper.onAnnouncementClick()");
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			GWallet.LogEvent(Convert.ToString(activeNotificationID), "NOTIFICATION_CLICKTHROUGH");
		}
	}

	private void onInterstitialClick(string info)
	{
		Log("GWalletHelper.onInterstitialClick()");
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			GWallet.LogEvent(Convert.ToString(activeNotificationID), "NOTIFICATION_CLICKTHROUGH");
			Application.OpenURL(activeNotificationURI);
		}
	}

	private void onLaunchGameClick(string info)
	{
		Log("GWalletHelper.onLaunchGameClick()");
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			GWallet.LogEvent(Convert.ToString(activeNotificationID), "NOTIFICATION_CLICKTHROUGH");
			string text = null;
			if (AJavaTools.Properties.IsBuildGoogle())
			{
				text = "market://details?id=" + activeNotificationURI;
			}
			else if (AJavaTools.Properties.IsBuildAmazon())
			{
				text = "amzn://apps/android?p=" + activeNotificationURI;
			}
			if (text != null)
			{
				AJavaTools.Util.LaunchGame(activeNotificationURI, text);
			}
			else
			{
				LogError(string.Format("Store '{0}' is not supported", AJavaTools.Properties.GetBuildType()));
			}
		}
	}

	private void onVGPClick(string info)
	{
		Log("GWalletHelper.onVGPClick()");
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			GWallet.LogEvent(activeNotificationID + "-" + activeNotificationURI, "NOTIFICATION_CLICKTHROUGH");
			SendMessage("onGWalletLaunchItem", activeNotificationURI);
		}
	}

	private void onIAPClick(string info)
	{
		Log("GWalletHelper.onIAPClick()");
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			GWallet.LogEvent(activeNotificationID + "-" + activeNotificationURI, "NOTIFICATION_CLICKTHROUGH");
			AInAppPurchase.RequestPurchase(activeNotificationURI);
		}
	}

	private void onSubscriptionClick(string info)
	{
		Log("GWalletHelper.onSubscriptionClick()");
		int num = Convert.ToInt32(info);
		if (num == -1)
		{
			GWallet.LogEvent(activeNotificationID + "-" + activeNotificationURI, "NOTIFICATION_CLICKTHROUGH");
			AInAppPurchase.RequestPurchase(activeNotificationURI, ItemType.Subscription, "subscription");
		}
	}

	private void onGWalletEvent(string rawCallbackString)
	{
		Log("Unity: onGWalletEvent( " + rawCallbackString + " )");
		GWCallbackResponse_Unity callbackResponseData = default(GWCallbackResponse_Unity);
		GWallet.ParseCallbackResponse(ref callbackResponseData, rawCallbackString);
		Log(string.Concat("Unity: onGWalletEvent: ", callbackResponseData.m_completedCallType, " ", callbackResponseData.m_completionStatus, " ", callbackResponseData.m_completionMessage));
		CheckBillingRecommendations();
		CheckNotifications();
	}

	private static void Log(string message)
	{
		if (EW2Shipped.DebugBuild || AJavaTools.DeviceInfo.IsGluDebug())
		{
			Debug.Log("[GWH] " + message);
		}
	}

	private static void LogWarning(string message)
	{
		if (EW2Shipped.DebugBuild || AJavaTools.DeviceInfo.IsGluDebug())
		{
			Debug.LogWarning("[GWH] " + message);
		}
	}

	private static void LogError(string message)
	{
		if (EW2Shipped.DebugBuild || AJavaTools.DeviceInfo.IsGluDebug())
		{
			Debug.LogError("[GWH] " + message);
		}
	}

	private static byte[] GetBytes(string str)
	{
		byte[] array = new byte[str.Length * 2];
		Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
		return array;
	}

	private static string GetString(byte[] bytes)
	{
		char[] array = new char[bytes.Length / 2];
		Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
		return new string(array);
	}

	// CD-070 (2026-12-07, LP14-1, OWE-1; Dragon Slayer CD-58): Unity 4.2.1's Mono UnicodeEncoding copied UTF-16 units raw; Unity 6's
	// replaces unpaired surrogates (AES output turned into chars by GetString) with U+FFFD, so 22 % of stored values never decrypt
	// (Reports/LP14/wallet_roundtrip: 4.2.1 Mono 0 / 25,728 failures, Unity 6 5,711 / 25,728, this copy 0 and stored strings equal to 4.2.1's).
	// The raw copy (GetBytes / GetString above) is the 4.2.1 behaviour; the stored format is unchanged.
	private static string Base64Encode(string toEncode)
	{
		byte[] bytes = GetBytes(toEncode);
		return Convert.ToBase64String(bytes);
	}

	private static string Base64Decode(string encodedData)
	{
		byte[] bytes = Convert.FromBase64String(encodedData);
		return GetString(bytes);
	}

	private static string Decrypt(string cipherText, string password)
	{
		if (password.Length > 16)
		{
			password = password.Substring(0, 16);
		}
		else if (password.Length < 16)
		{
			password += "gluheartandroid!".Substring(0, 16 - password.Length);
		}
		byte[] bytes = GetBytes(cipherText);
		byte[] bytes2 = Encoding.ASCII.GetBytes(password);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		ICryptoTransform cryptoTransform = rijndaelManaged.CreateDecryptor(bytes2, bytes2);
		MemoryStream stream = new MemoryStream(bytes);
		CryptoStream cryptoStream = new CryptoStream(stream, cryptoTransform, CryptoStreamMode.Read);
		byte[] array = new byte[bytes.Length];
		cryptoStream.Read(array, 0, array.Length);
		return GetString(array);
	}

	private static string Encrypt(string clearText, string password)
	{
		if (password.Length > 16)
		{
			password = password.Substring(0, 16);
		}
		else if (password.Length < 16)
		{
			password += "gluheartandroid!".Substring(0, 16 - password.Length);
		}
		byte[] bytes = GetBytes(clearText);
		byte[] bytes2 = Encoding.ASCII.GetBytes(password);
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		ICryptoTransform cryptoTransform = rijndaelManaged.CreateEncryptor(bytes2, bytes2);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return GetString(memoryStream.ToArray());
	}
}
