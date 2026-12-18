// CD-004 (COMPAT_DEBT.md): desktop implementation of the com.glu.plugins.AJavaTools Java side (AJavaTools 2.8.0).
// AJavaTools.AJT*_ bindings call these when not running on an Android device (p4_ajt_adapter.py).
// Each method states the shipped Java behaviour it mirrors (smali in Original_extract/apktool, digest in
// Reports/P4/ajt_java_bodies.txt). Device facts come from the PC; app facts from the shipped manifest; resources from the
// shipped APK (android_strings.json, properties.bytes = res/raw/properties.dat). SharedPreferences "ajt" -> PlayerPrefs "ajt.".
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class AJTDesktop
	{
		// Shipped AndroidManifest.xml (PROVEN): package, versionName, versionCode.
		public const string PackageName = "com.glu.ewarriors2";
		public const string VersionName = "4.3.1";
		public const int VersionCode = 435;

		static string s_LocaleLanguage;
		static string s_LocaleCountry;
		static bool s_RunCountIncremented;
		static bool s_RunCountThisVersionIncremented;
		static Dictionary<string, string> s_Properties;
		static Dictionary<string, AndroidValues> s_Resources;

		class AndroidValues
		{
			public Dictionary<string, string> s = new Dictionary<string, string>();
			public Dictionary<string, string[]> a = new Dictionary<string, string[]>();
		}

		static void Log(string msg)
		{
		}

		// ---- AJTDeviceInfo
		// Java: View/Display width and height in pixels. Desktop: the game window.
		public static int GetScreenWidth() { return Screen.width; }
		public static int GetScreenHeight() { return Screen.height; }

		static float Dpi { get { return Screen.dpi > 0f ? Screen.dpi : 96f; } }

		// Java: sqrt((widthPixels/xdpi)^2 + (heightPixels/ydpi)^2).
		public static double GetScreenDiagonalInches()
		{
			double w = Screen.width / Dpi, h = Screen.height / Dpi;
			return Math.Sqrt(w * w + h * h);
		}

		// Java: Configuration.screenLayout & 0xF. Desktop: Android's size buckets on the window in dp
		// (xlarge >= 960x720 dp, large >= 640x480, normal >= 470x320, else small).
		public static int GetScreenLayout()
		{
			float s = 160f / Dpi;
			float lo = Mathf.Min(Screen.width, Screen.height) * s, hi = Mathf.Max(Screen.width, Screen.height) * s;
			if (hi >= 960f && lo >= 720f) return 4;
			if (hi >= 640f && lo >= 480f) return 3;
			if (hi >= 470f && lo >= 320f) return 2;
			return 1;
		}

		// Java: Locale.getDefault().getLanguage() (lower case, legacy ISO 639 codes iw/in/ji).
		public static string GetDeviceLanguage()
		{
			if (s_LocaleLanguage != null) return s_LocaleLanguage;
			return JavaLanguageCode(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
		}

		// java.util.Locale keeps the legacy ISO 639 codes for Hebrew, Indonesian and Yiddish; .NET's invariant culture ("iv") has none.
		public static string JavaLanguageCode(string iso)
		{
			string l = (iso ?? "").ToLowerInvariant();
			if (l == "iv") return "";
			if (l == "he") return "iw";
			if (l == "id") return "in";
			if (l == "yi") return "ji";
			return l;
		}

		// Java: Locale.getDefault().getCountry() (upper case, may be empty).
		public static string GetDeviceCountry()
		{
			if (s_LocaleCountry != null) return s_LocaleCountry;
			try
			{
				CultureInfo c = CultureInfo.CurrentCulture;
				if (c.IsNeutralCulture || c.Name.Length == 0) return "";
				return new RegionInfo(c.Name).TwoLetterISORegionName.ToUpperInvariant();
			}
			catch (Exception)
			{
				return "";
			}
		}

		// Java: Locale.setDefault(new Locale(language[, country])) and updateConfiguration: later reads and resource lookups use it.
		public static void SetDeviceLocale(string language, string country)
		{
			s_LocaleLanguage = language == null ? "" : language.ToLowerInvariant();
			s_LocaleCountry = string.IsNullOrEmpty(country) ? "" : country.ToUpperInvariant();
		}

		// Java: Build.VERSION.SDK_INT. Desktop: no Android API level (not read by EW2 code outside AJavaTools).
		public static int GetDeviceSDKVersion() { return 0; }

		// Java: Environment.getExternalStorageState() == "mounted". Desktop: the save folder is always available. Android device
		// (2026-12-03, final audit decision 6): the real state, read live as the Java did.
		public static bool IsExternalStorageMounted()
		{
#if !UNITY_EDITOR && UNITY_ANDROID
			return AndroidStorageMounted();
#else
			return true;
#endif
		}

		// Java: true if a su / GameCIH package is installed. Desktop: none of those packages exist.
		public static bool IsDeviceRooted() { return false; }

		// Java: Settings.Secure "android_id" (64-bit, 16 hex digits). Desktop: a stable per-machine value of the same shape.
		public static string GetAndroidID()
		{
			string id = SystemInfo.deviceUniqueIdentifier ?? "";
			id = Regex.Replace(id.ToLowerInvariant(), "[^0-9a-f]", "");
			return id.Length >= 16 ? id.Substring(0, 16) : id.PadLeft(16, '0');
		}

		// Desktop folder layout (CD-004 v2, P5e): the device's two storage roots under the player's persistent data folder, so
		// paths the game derives from them keep Android's relations (GWalletHelper reads <files>/../shared_prefs).
		//   app data dir   /data/data/<package>        -> <persistentDataPath>         (files/, shared_prefs/)
		//   external root  getExternalStorageDirectory -> <persistentDataPath>/sdcard  (Android/data/<package>/files)
		// 2026-11-10 (CD-004): the device answers these from Java, which the game also calls from MonoBehaviour field initializers
		// (MultiplayerPacketManager -> GameInfo.GetExternalFilesPath); Unity 6 forbids Application.persistentDataPath there (editor:
		// UnityException), so the path is read once before the first scene and kept.
		// 2026-11-30 (CD-049 v2, KB learn pass 12 item 5: topic 27 L-PLAT-28, porting preferences #10 "the ORIGINAL save system on
		// Android"): on an Android device the app data dir is the real one, Activity.getFilesDir()'s parent (/data/user/0/<package>),
		// as the shipped Java GameInfo.GetFilesPath answered: the save (GameManager.SaveFilePath = <files>/savegame) and the
		// shared_prefs it reads live in INTERNAL storage again. Unity 6's persistentDataPath is the EXTERNAL files dir when storage is
		// mounted at start, else the internal one, so it can switch between launches (L-PLAT-28: a "new game" with the save in the
		// other folder). Saves of earlier port builds (<persistentDataPath>/files) are copied once (MigrateAndroidSave). PC and the
		// editor keep the desktop layout under persistentDataPath (the platform's own place, AppData LocalLow).
		// 2026-12-03 (CD-066, user decision on final audit S8 #3, as Dragon Slayer's CD-74 / audit F03): Unity gives Editor Play and
		// the Windows player one persistentDataPath (LocalLow/<company>/<product>, measured: the Unity 6 editor answers
		// .../glu/E_ Warriors 2), so Editor Play overwrote the player's save and wallet and the game's platform rule then threw the
		// other's save away as foreign. Editor Play keeps its files in <persistentDataPath>/Editor; players are unchanged. Editor
		// PlayerPrefs are already separate (HKCU\Software\Unity\UnityEditor\<company>\<product>).
		// 2026-12-18 (release verify v2.1, the folders on disk): the Unity 6 editor now answers .../glu/E. Warriors 2 (Unity's
		// product name), so Editor Play's save is E. Warriors 2/Editor/files/savegame.bin; the player's is E_ Warriors 2/files.
		// 2026-12-03 (CD-004 v3, final audit decision 6, option A): on an Android device the external root is pinned too:
		// <getExternalFilesDir(null)>/sdcard, read once before the first scene. It was <persistentDataPath>/sdcard, which is that same
		// folder while Unity picks the external files dir (storage mounted at start) but moved to the internal files dir otherwise,
		// so the wallet ledger (<external root>/.gwallet/gwm.dat) could appear empty on one launch and return on the next. Modern
		// Android gives an app no write access to the shared root the original used (/sdcard/.gwallet, shared by Glu titles); the
		// app's own external folder is the nearest place that keeps the original's storage class (external, survives updates, removed
		// on uninstall). With storage unmounted the wallet answers GWALLET_ERROR_NO_SHARED_STORAGE as libgwallet did
		// (GWalletDesktop.GWallet_getDeviceStatus), so the ledger is never written to another folder.
		static string s_DataPath, s_AppDataPath, s_ExternalRoot;
		static string Store(string pdp)
		{
#if UNITY_EDITOR
			return Path.Combine(pdp, "Editor");
#else
			return pdp;
#endif
		}
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void CacheDataPath()
		{
			s_DataPath = Store(Application.persistentDataPath);
#if !UNITY_EDITOR && UNITY_ANDROID
			s_AppDataPath = AndroidAppDataDir();
			s_ExternalRoot = AndroidExternalRoot();
#endif
		}
		static string DataPath { get { return s_DataPath ?? (s_DataPath = Store(Application.persistentDataPath)); } }
		static string ExternalRoot { get { return s_ExternalRoot ?? Path.Combine(DataPath, "sdcard"); } }
		static string AppDataPath { get { string d = DataPath; return s_AppDataPath ?? d; } }

#if !UNITY_EDITOR && UNITY_ANDROID
		static AndroidJavaObject Activity()
		{
			using (AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				return up.GetStatic<AndroidJavaObject>("currentActivity");
		}

		// Java: Environment.getExternalStorageState() == Environment.MEDIA_MOUNTED
		static bool AndroidStorageMounted()
		{
			try
			{
				using (AndroidJavaClass env = new AndroidJavaClass("android.os.Environment"))
					return env.CallStatic<string>("getExternalStorageState") == env.GetStatic<string>("MEDIA_MOUNTED");
			}
			catch (Exception e)
			{
				Log("getExternalStorageState failed (" + e.Message + "): storage taken as unmounted");
				return false;
			}
		}

		// <getExternalFilesDir(null)>/sdcard. getExternalFilesDir answers null while storage is unmounted; the folder is then the
		// same path built from getExternalStorageDirectory() (the platform's own layout), so the root never moves between launches.
		static string AndroidExternalRoot()
		{
			try
			{
				string files = null;
				using (AndroidJavaObject act = Activity())
				{
					// raw JNI: a bare null argument gives Unity no signature to look the method up by (it would ask for (Object))
					IntPtr cls = AndroidJNI.GetObjectClass(act.GetRawObject());
					IntPtr mid = AndroidJNI.GetMethodID(cls, "getExternalFilesDir", "(Ljava/lang/String;)Ljava/io/File;");
					IntPtr dir = AndroidJNI.CallObjectMethod(act.GetRawObject(), mid, new jvalue[1]);
					AndroidJNI.DeleteLocalRef(cls);
					if (dir != IntPtr.Zero)
					{
						using (AndroidJavaObject d = new AndroidJavaObject(dir)) files = d.Call<string>("getAbsolutePath");
						AndroidJNI.DeleteLocalRef(dir);
					}
					if (files == null)
					{
						using (AndroidJavaClass env = new AndroidJavaClass("android.os.Environment"))
						using (AndroidJavaObject ext = env.CallStatic<AndroidJavaObject>("getExternalStorageDirectory"))
							files = Path.Combine(Path.Combine(Path.Combine(Path.Combine(ext.Call<string>("getAbsolutePath"), "Android"), "data"), act.Call<string>("getPackageName")), "files");
					}
				}
				return Path.Combine(files, "sdcard");
			}
			catch (Exception e)
			{
				Log("external files dir failed (" + e.Message + "): the external root stays under persistentDataPath " + Application.persistentDataPath);
				return null;
			}
		}

		// Java: getFilesDir().getParent()
		static string AndroidAppDataDir()
		{
			try
			{
				using (AndroidJavaObject act = Activity())
				using (AndroidJavaObject dir = act.Call<AndroidJavaObject>("getFilesDir"))
					return Path.GetDirectoryName(dir.Call<string>("getAbsolutePath"));
			}
			catch (Exception e)
			{
				Log("getFilesDir failed (" + e.Message + "): saves stay under persistentDataPath " + Application.persistentDataPath);
				return null;
			}
		}

#endif

		static string Dir(string path)
		{
			// final audit a-12 (2026-12-10): storage unmounted or unwritable -> the path is still returned, as the Java getters returned
			// theirs without creating anything (IsGluDebug then reads false: File.Exists does not throw)
			try { Directory.CreateDirectory(path); }
			catch (IOException) { }
			catch (UnauthorizedAccessException) { }
			return path;
		}

		// Java: Environment.getExternalStorageDirectory().getPath() (exists on a device with storage mounted). Stand-in: the external
		// root above (Android device: pinned; PC and editor: <store>/sdcard).
		public static string GetExternalStorageDirectory() { return Dir(ExternalRoot); }

		// Java: File(<external storage>/.gludebug).exists().
		public static bool IsGluDebug() { return File.Exists(Path.Combine(GetExternalStorageDirectory(), ".gludebug")); }

		// ---- AJTGameInfo
		public static string GetPackageName() { return PackageName; }
		public static string GetVersionName() { return VersionName; }
		public static int GetVersionCode() { return VersionCode; }

		// Java: Activity.getFilesDir() (created on demand) and getExternalFilesDir(null) = <external storage>/Android/data/
		// <package>/files (created on demand). The app data dir's shared_prefs/ exists on a device from the first
		// SharedPreferences write (AJavaTools' run counts at launch), so it is created with files/.
		public static string GetFilesPath()
		{
			Dir(Path.Combine(AppDataPath, "shared_prefs"));
			return Dir(Path.Combine(AppDataPath, "files"));
		}

		public static string GetExternalFilesPath() { return Dir(Path.Combine(Path.Combine(Path.Combine(Path.Combine(GetExternalStorageDirectory(), "Android"), "data"), PackageName), "files")); }

		// ---- AJTUI
		// Java: Resources.getString(getIdentifier("string/" + key)) then String.format(text, replacements);
		// on any exception returns the key.
		public static string GetString(string key, string[] replacements)
		{
			try
			{
				string text = FindString(key);
				if (text == null) throw new KeyNotFoundException(key);
				return JavaFormat(text, replacements);
			}
			catch (Exception)
			{
				return key;
			}
		}

		// Java: identifier 0 -> empty array; else getStringArray, each item String.format-ed only when replacements
		// were given (no catch in Java).
		public static string[] GetStringArray(string key, string[] replacements)
		{
			string[] items = FindArray(key);
			if (items == null) return new string[0];
			string[] r = (string[])items.Clone();
			if (replacements != null && replacements.Length > 0)
			{
				for (int i = 0; i < r.Length; i++) r[i] = JavaFormat(r[i], replacements);
			}
			return r;
		}

		// Android qualifier fallback per entry: values-ll-rCC, values-ll, values.
		static IEnumerable<string> Qualifiers()
		{
			string l = GetDeviceLanguage(), c = GetDeviceCountry();
			if (l.Length > 0 && c.Length > 0) yield return l + "-r" + c;
			if (l.Length > 0) yield return l;
			yield return "";
		}

		static string FindString(string key)
		{
			LoadResources();
			foreach (string q in Qualifiers())
			{
				AndroidValues v;
				string text;
				if (s_Resources.TryGetValue(q, out v) && v.s.TryGetValue(key, out text)) return text;
			}
			return null;
		}

		static string[] FindArray(string key)
		{
			LoadResources();
			foreach (string q in Qualifiers())
			{
				AndroidValues v;
				string[] a;
				if (s_Resources.TryGetValue(q, out v) && v.a.TryGetValue(key, out a)) return a;
			}
			return null;
		}

		static void LoadResources()
		{
			if (s_Resources != null) return;
			s_Resources = new Dictionary<string, AndroidValues>();
			TextAsset t = (TextAsset)Resources.Load("ajt/android_strings", typeof(TextAsset));
			if (t == null)
			{
				return;
			}
			// Lines from p4_android_strings.py: qualifier \t s \t name \t text  |  qualifier \t a \t name \t index \t text
			foreach (string line in t.text.Split('\n'))
			{
				if (line.Length == 0) continue;
				string[] f = line.Split('\t');
				AndroidValues v;
				if (!s_Resources.TryGetValue(f[0], out v)) s_Resources[f[0]] = v = new AndroidValues();
				if (f[1] == "s")
				{
					v.s[f[2]] = Unescape(f[3]);
				}
				else
				{
					string[] a;
					int i = int.Parse(f[3]);
					v.a.TryGetValue(f[2], out a);
					if (a == null || a.Length <= i) Array.Resize(ref a, i + 1);
					a[i] = Unescape(f[4]);
					v.a[f[2]] = a;
				}
			}
		}

		static string Unescape(string s)
		{
			return s.IndexOf('\\') < 0 ? s : s.Replace("\\t", "\t").Replace("\\n", "\n").Replace("\\\\", "\\");
		}

		// Java String.format subset used by Android resources: %s %d %f %% %n with optional n$ index, flags and width.
		static readonly Regex s_Fmt = new Regex(@"%(?:(\d+)\$)?([-#+ 0,(]*)(\d+)?(?:\.(\d+))?([sSdfn%])");

		static string JavaFormat(string text, string[] args)
		{
			int next = 0;
			return s_Fmt.Replace(text, m =>
			{
				char conv = m.Groups[5].Value[0];
				if (conv == '%') return "%";
				if (conv == 'n') return "\n";
				int idx = m.Groups[1].Success ? int.Parse(m.Groups[1].Value) - 1 : next++;
				if (args == null || idx >= args.Length) throw new FormatException("MissingFormatArgument");
				string a = args[idx];
				// String arguments only (the binding passes String[]); Java throws for %d/%f with a String.
				if (conv != 's' && conv != 'S') throw new FormatException("IllegalFormatConversion");
				string v = conv == 'S' ? (a ?? "null").ToUpperInvariant() : a ?? "null";
				if (m.Groups[3].Success)
				{
					int w = int.Parse(m.Groups[3].Value);
					v = m.Groups[2].Value.Contains("-") ? v.PadRight(w) : v.PadLeft(w);
				}
				return v;
			});
		}

		// ---- AJTUtil
		// Java: SharedPreferences ajt "runcount", returns the stored value and stores value + 1 once per process.
		public static int GetRunCount()
		{
			int v = PlayerPrefs.GetInt("ajt.runcount", 0);
			if (!s_RunCountIncremented)
			{
				PlayerPrefs.SetInt("ajt.runcount", v + 1);
				PlayerPrefs.Save();
				s_RunCountIncremented = true;
			}
			return v;
		}

		// Java: same with key "runcount-<versionCode>".
		public static int GetRunCountThisVersion()
		{
			string k = "ajt.runcount-" + VersionCode;
			int v = PlayerPrefs.GetInt(k, 0);
			if (!s_RunCountThisVersionIncremented)
			{
				PlayerPrefs.SetInt(k, v + 1);
				PlayerPrefs.Save();
				s_RunCountThisVersionIncremented = true;
			}
			return v;
		}

		// Java: ajt "restored" flag (set by the Android backup agent), cleared once read. Desktop: no backup agent writes it.
		public static bool IsDataRestored()
		{
			bool v = PlayerPrefs.GetInt("ajt.restored", 0) != 0;
			if (v)
			{
				PlayerPrefs.DeleteKey("ajt.restored");
				PlayerPrefs.Save();
			}
			return v;
		}

		// Java: first call per version code returns "dl-type-<vc>" (default "aaa", written by the OBB downloader) and sets
		// "dl-reported-<vc>"; later calls return "old".
		public static string GetOBBDownloadPlan()
		{
			string rep = "ajt.dl-reported-" + VersionCode;
			if (PlayerPrefs.GetInt(rep, 0) != 0) return "old";
			string r = PlayerPrefs.GetString("ajt.dl-type-" + VersionCode, "aaa");
			PlayerPrefs.SetInt(rep, 1);
			PlayerPrefs.Save();
			return r;
		}

		// Java: "DEVELOPMENT_BUILD" -> "false"; else the AES/CBC-encrypted res/raw/properties.dat (or an override
		// <files>/properties-<versionCode>.dat) loaded as java.util.Properties; missing key -> null.
		public static string GetProperty(string key)
		{
			if (key != null && key.Equals("DEVELOPMENT_BUILD")) return "false";
			LoadProperties();
			string v;
			return key != null && s_Properties.TryGetValue(key, out v) ? v : null;
		}

		static void LoadProperties()
		{
			if (s_Properties != null) return;
			s_Properties = new Dictionary<string, string>();
			byte[] enc = null;
			string over = Path.Combine(GetFilesPath(), "properties-" + VersionCode + ".dat");
			if (File.Exists(over))
			{
				Log("Found properties.dat override");
				enc = File.ReadAllBytes(over);
			}
			else
			{
				TextAsset t = (TextAsset)Resources.Load("ajt/properties", typeof(TextAsset));
				if (t != null) enc = t.bytes;
			}
			if (enc == null)
			{
				return;
			}
			try
			{
				using (Aes aes = Aes.Create())
				{
					aes.Mode = CipherMode.CBC;
					aes.Padding = PaddingMode.PKCS7;
					aes.Key = PropertiesKey.Key;
					aes.IV = PropertiesKey.IV;
					byte[] plain = aes.CreateDecryptor().TransformFinalBlock(enc, 0, enc.Length);
					LoadJavaProperties(Latin1(plain), s_Properties);
				}
			}
			catch (Exception)
			{
			}
		}

		// java.util.Properties.load(InputStream) reads ISO-8859-1.
		static string Latin1(byte[] b)
		{
			char[] c = new char[b.Length];
			for (int i = 0; i < b.Length; i++) c[i] = (char)b[i];
			return new string(c);
		}

		// java.util.Properties.load: '#'/'!' comments, key ends at unescaped '=', ':' or whitespace, '\' line continuation,
		// escapes \t \n \r \f \uXXXX and \<char>; leading whitespace of keys and values dropped; later keys win.
		static void LoadJavaProperties(string text, Dictionary<string, string> into)
		{
			string[] raw = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
			for (int i = 0; i < raw.Length; i++)
			{
				string line = raw[i].TrimStart(' ', '\t', '\f');
				if (line.Length == 0 || line[0] == '#' || line[0] == '!') continue;
				while (EndsWithOddBackslashes(line) && i + 1 < raw.Length)
				{
					line = line.Substring(0, line.Length - 1) + raw[++i].TrimStart(' ', '\t', '\f');
				}
				int k = 0;
				StringBuilder key = new StringBuilder();
				while (k < line.Length && line[k] != '=' && line[k] != ':' && line[k] != ' ' && line[k] != '\t' && line[k] != '\f')
				{
					k = ReadChar(line, k, key);
				}
				while (k < line.Length && (line[k] == ' ' || line[k] == '\t' || line[k] == '\f')) k++;
				if (k < line.Length && (line[k] == '=' || line[k] == ':')) k++;
				while (k < line.Length && (line[k] == ' ' || line[k] == '\t' || line[k] == '\f')) k++;
				StringBuilder val = new StringBuilder();
				while (k < line.Length) k = ReadChar(line, k, val);
				into[key.ToString()] = val.ToString();
			}
		}

		static bool EndsWithOddBackslashes(string s)
		{
			int n = 0;
			for (int i = s.Length - 1; i >= 0 && s[i] == '\\'; i--) n++;
			return (n & 1) == 1;
		}

		static int ReadChar(string s, int i, StringBuilder o)
		{
			if (s[i] != '\\' || i + 1 >= s.Length)
			{
				o.Append(s[i]);
				return i + 1;
			}
			char c = s[i + 1];
			if (c == 'u' && i + 5 < s.Length)
			{
				o.Append((char)Convert.ToInt32(s.Substring(i + 2, 4), 16));
				return i + 6;
			}
			o.Append(c == 't' ? '\t' : c == 'n' ? '\n' : c == 'r' ? '\r' : c == 'f' ? '\f' : c);
			return i + 2;
		}

		// Java: if the package is installed, launch it and return true; else open altURL (if any) and return false.
		// Desktop: no Android packages; the alt URL (a store page) is logged, not opened.
		public static bool LaunchGame(string packageName, string altURL)
		{
			Log("LaunchGame(" + packageName + ") not installed; alt URL not opened: " + altURL);
			return false;
		}

		// ---- UI that is not modal for game flow. Toast: native on the Android build (CD-004 v2, AJTAndroidDialog), logged on PC
		public static void ShowToast(string message)
		{
#if !UNITY_EDITOR && UNITY_ANDROID
			AJTAndroidDialog.ShowToast(message);
#else
			Log("Toast: " + message);
#endif
		}
		public static void LoadWebView(string url, string gameObjectName) { Log("LoadWebView not available: " + url); }
		public static void RelaunchGame() { Log("RelaunchGame not available on desktop"); }
		public static void ShowNotificationPrompt(string gameObjectName, string callbackName) { Log("ShowNotificationPrompt not available"); }

		// ---- Alerts: modal, with the Java callback contract: native AlertDialogs on the Android build (CD-004 v2, AJTAndroidDialog),
		// the Unity-drawn AJTDesktopDialog on PC
		public static void ShowAlert(string gameObjectName, string callbackName, string title, string message, string buttonPositive, string buttonNegative, string buttonNeutral)
		{
#if !UNITY_EDITOR && UNITY_ANDROID
			AJTAndroidDialog.ShowAlert(gameObjectName, callbackName, title, message, buttonPositive, buttonNegative, buttonNeutral);
#else
			// CD-004 v3 (2026-12-02, the user's PC play session: "On PC it shouldn't be asking for Notifications permission, that's
			// Android only"): the first-run notification opt-in (GameManager -> onNotificationAlert) is not shown on the desktop. PC
			// has no notifications, and the 4.2.1 editor (the PC oracle) shows nothing: the shipped call goes to the Java plugin
			// through CallStaticSafe, a no-op off-device, so the callback never fires there either.
			if (callbackName == "onNotificationAlert")
			{
				Log("ShowAlert skipped on the desktop: the notification opt-in (" + title + ")");
				return;
			}
			AJTDesktopDialog.ShowAlert(gameObjectName, callbackName, title, message, buttonPositive, buttonNegative, buttonNeutral);
#endif
		}

		public static void ShowExitPrompt(string gameObjectName, string callbackName)
		{
			string t = GetString("exit_prompt_title", new string[0]), m = GetString("exit_prompt_message", new string[0]);
			string x = GetString("exit_prompt_button_exit", new string[0]), c = GetString("exit_prompt_button_cancel", new string[0]);
#if !UNITY_EDITOR && UNITY_ANDROID
			AJTAndroidDialog.ShowExitPrompt(gameObjectName, callbackName, t, m, x, c);
#else
			AJTDesktopDialog.ShowExitPrompt(gameObjectName, callbackName, t, m, x, c);
#endif
		}

		public static void CancelAlert()
		{
#if !UNITY_EDITOR && UNITY_ANDROID
			AJTAndroidDialog.CancelAlert();
#else
			AJTDesktopDialog.Cancel();
#endif
		}
	}
}
