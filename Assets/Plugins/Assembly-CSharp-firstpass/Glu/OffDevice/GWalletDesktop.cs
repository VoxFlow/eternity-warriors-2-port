// CD-009 (COMPAT_DEBT.md), PLATFORM_ADAPTER: desktop stand-in for the native gWallet library (libgwallet.so,
// "2.6.2-20121220") behind GWallet.cs's GWallet_* imports. User decision 2026-11-03 (option A): the device is SUPPORTED
// (a Play-store install has a Google account) and the Glu wallet server is dead, which the native library turns into a
// local ledger: balance = credits - debits of the persisted outgoing queue, no account, nothing ever answered.
// Source = Reports/P5e/gwallet_java_bodies.txt (native code read with IDA; addresses there). Members keep the exports'
// names and return codes so GWallet.cs calls them unchanged. Storage: <external storage>/.gwallet/gwm.dat as on the
// device (AJTDesktop.GetExternalStorageDirectory), JSON instead of the native AES+MD5 format (REPRESENTATION only).
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class GWalletDesktop
	{
		// GWUtils::transactionTypeToStr order
		const int CREDIT = 0, DEBIT = 1;
		const int SUCCESS = 0, NEGATIVE_BALANCE = 5, MISSING_REQUIRED_FIELD = 10, NOT_INITIALIZED = 12, NOT_LOADED = 13;

		[Serializable]
		class Entry
		{
			public int type;
			public uint amount;
			public string store;
			public string activityType;
			public string description;
		}

		[Serializable]
		class Ledger
		{
			public List<Entry> queue = new List<Entry>();
		}

		static bool s_initialised;
		static bool s_loaded;      // native data-file manager state: getBalance answers NOT_LOADED until the first update
		static bool s_fileMerged;  // the persisted queue has been read into s_queue (see Enqueue)
		static string s_storeProvider = "";
		static string s_callbackObject = "";
		static string s_callbackMethod = "";
		static readonly List<Entry> s_queue = new List<Entry>();
		// second review 2026-12-02 (S6): the balance sums of s_queue, kept until the queue changes (Clear in init, Add in Enqueue,
		// InsertRange in MergeFile each set s_sumStale). The game asks for the balance every frame; the sum is the same walk as before,
		// made once per change instead of once per frame (same order, same unchecked wrap). Entries are never changed once queued.
		static bool s_sumStale = true;
		static int s_credits, s_debits;

		static string FilePath
		{
			get { return Path.Combine(Path.Combine(AJTDesktop.GetExternalStorageDirectory(), ".gwallet"), "gwm.dat"); }
		}

		// checkDevicePreconditions 0x1fcc8: no Google account -> 2, else shared storage not mounted -> 1 NO_SHARED_STORAGE, else
		// SUCCESS. Account: always present (option A). Storage (2026-12-03, final audit decision 6): PC and the editor always have
		// it; an Android device answers Environment.getExternalStorageState(), asked once per process as libgwallet did
		// (GWalletCallbackJNI::isMediaMounted 0x22920 keeps its first answer). Unmounted at that moment: the wallet stays
		// uninitialised for the run and the game uses GWalletHelper's own balance, the original's path on such a device.
		const int NO_SHARED_STORAGE = 1;
		static int s_storage = -1;
		public static int GWallet_getDeviceStatus()
		{
			if (s_storage < 0) s_storage = AJTDesktop.IsExternalStorageMounted() ? 1 : 0;
			return s_storage == 1 ? SUCCESS : NO_SHARED_STORAGE;
		}

		// GWallet::init: supported device -> initialised; the in-memory queue is reset and the data files are reloaded on the
		// next update. storeProvider/sku/serverURL are stored (the server is never contacted). The balance-query sync
		// message it enqueues carries no transaction (no balance effect) and is not modelled.
		public static void GWallet_init(string storeProvider, string sku, string serverURL, IntPtr context)
		{
			if (GWallet_getDeviceStatus() != SUCCESS)
			{
				return;
			}
			s_initialised = true;
			s_storeProvider = storeProvider ?? "";
			s_queue.Clear();
			s_sumStale = true;
			s_loaded = false;
			s_fileMerged = false;
		}

		public static bool GWallet_isDebugEnabled() { return false; }

		public static void GWallet_setCallBackHandler(string objectName, string methodName)
		{
			// the native handler answers server responses only; with the server dead it is never called
			s_callbackObject = objectName ?? "";
			s_callbackMethod = methodName ?? "";
		}

		// GWallet::HandleUpdate: the first update after init loads the data files (C# passes (int)Time.deltaTime, normally 0,
		// so the native reload timer never fires again)
		public static void GWallet_update(int updateTimeInMS)
		{
			if (!s_initialised || s_loaded)
			{
				return;
			}
			MergeFile();
			s_loaded = true;
		}

		public static void GWallet_onSuspend() { Save(); }
		public static void GWallet_onDestroy() { Save(); }
		public static void GWallet_onResume() { }

		// getBalance 0x1ff7c: b = account balance (none offline) + credits - debits of this store's queued transactions
		public static int GWallet_getBalance(ref int balance)
		{
			balance = 0;
			int dev = GWallet_getDeviceStatus();   // 2026-12-03: device preconditions first, as the native member (status 1 possible on Android)
			if (dev != SUCCESS)
			{
				return dev;
			}
			if (!s_initialised)
			{
				return NOT_INITIALIZED;
			}
			if (!s_loaded)
			{
				return NOT_LOADED;
			}
			if (s_sumStale)
			{
				int credits = 0, debits = 0;
				foreach (Entry e in s_queue)
				{
					if (e.store != s_storeProvider)
					{
						continue;
					}
					unchecked
					{
						if (e.type == CREDIT)
						{
							credits += (int)e.amount;
						}
						else if (e.type == DEBIT)
						{
							debits += (int)e.amount;
						}
					}
				}
				s_credits = credits;
				s_debits = debits;
				s_sumStale = false;
			}
			balance = unchecked(s_credits - s_debits);
			return SUCCESS;
		}

		// addCurrency 0x20590: device check only, queue a credit (amount 0 accepted: GWallet.LogEvent), return the enqueue
		// status; the balance out-value comes from getBalance (0 while not initialised/loaded)
		public static int GWallet_addCurrency(uint amount, string description, string eventType, ref int balance)
		{
			balance = 0;
			int dev = GWallet_getDeviceStatus();   // 2026-12-03: device preconditions first, as the native member (status 1 possible on Android)
			if (dev != SUCCESS)
			{
				return dev;
			}
			Enqueue(CREDIT, amount, description, eventType);
			GWallet_getBalance(ref balance);
			return SUCCESS;
		}

		// subtractCurrency 0x2041c: refuses only when the balance is known and (uint)balance < amount (ARM unsigned compare:
		// a negative ledger is not refused); while not initialised/loaded the check is skipped and the debit queued anyway
		public static int GWallet_subtractCurrency(uint amount, string description, string eventType, ref int balance)
		{
			balance = 0;
			int dev = GWallet_getDeviceStatus();   // 2026-12-03: device preconditions first, as the native member (status 1 possible on Android)
			if (dev != SUCCESS)
			{
				return dev;
			}
			int r = GWallet_getBalance(ref balance);
			if (r == SUCCESS && (uint)balance < amount)
			{
				return NEGATIVE_BALANCE;
			}
			Enqueue(DEBIT, amount, description, eventType);
			return GWallet_getBalance(ref balance);
		}

		// LogRawEvent 0x206b8 (events, soft currency): no balance effect; the native queue keeps them, nothing reads them
		public static int GWallet_LogEvent(string description, string eventType) { return RawEvent(eventType); }
		public static int GWallet_addSoftCurrency(int amount, string description, string eventType) { return RawEvent(eventType); }
		public static int GWallet_subtractSoftCurrency(int amount, string description, string eventType) { return RawEvent(eventType); }

		static int RawEvent(string eventType)
		{
			return string.IsNullOrEmpty(eventType) ? MISSING_REQUIRED_FIELD : GWallet_getDeviceStatus();   // 0x206b8: field check, then device
		}

		// subscribe 0x1fd40: queued, never answered offline (never a subscriber)
		public static int GWallet_subscribeWithReceipt(string storeReceipt, string subscriberUserId) { return SUCCESS; }

		// no account offline: every account-backed query is empty
		public static bool GWallet_isSubscriber() { return false; }
		public static int GWallet_getAccountId() { return -1; }
		// GWUser field +0x64: no consumer; value not decompiled (spec: AMBIGUOUS), the C# default is used
		public static int GWallet_getUserId() { return 0; }
		public static string GWallet_getAccountEmail() { return ""; }
		public static string GWallet_getUserStatus() { return "UNKNOWN"; }
		public static string GWallet_getVersion() { return "2.6.2-20121220"; }
		public static int GWallet_getNumNotifications() { return 0; }
		public static bool GWallet_getNotificationAtIndex(int index, ref GWNotification_Unity notification) { return false; }
		public static bool GWallet_setNotificationConsumed(int index) { return false; }
		public static int GWallet_getNumAdvertisements() { return 0; }
		public static bool GWallet_getAdvertisementAtIndex(int index, ref _GWAdvertisement_Unity advertisement) { return false; }
		public static bool GWallet_disposeOfAdvertisement(ref _GWAdvertisement_Unity advertisement) { return false; }
		public static int GWallet_getNumSubscriptionPlans() { return 0; }
		public static bool GWallet_getSubscriptionPlanAtIndex(int index, ref GWSubscriptionPlan_Unity subscriptionPlan) { return false; }
		public static int GWallet_getNumSubscriptionRecommendations() { return 0; }
		public static bool GWallet_getSubscriptionRecommendationAtIndex(int index, ref GWSubscriptionRecommendation_Unity subscriptionRecommendation) { return false; }
		public static int GWallet_getNumIAPRecommendations() { return 0; }
		public static bool GWallet_getIAPRecommendationAtIndex(int index, ref GWIAPRecommendation_Unity iapRecommendation) { return false; }

		// libgwut is not in the APK and nothing calls it
		public static void GWUT_Unity_RunTests() { }

		// GWUtils::gwCompletionStatusToStr 0x2e594
		static readonly string[] s_status = new string[15]
		{
			"GWALLET_SUCCESS", "GWALLET_ERROR_NO_SHARED_STORAGE", "GWALLET_ERROR_NO_GMAIL_CREDENTIAL",
			"GWALLET_ERROR_INVALID_SHARED_DATA", "GWALLET_ERROR_BUSY", "GWALLET_ERROR_NEGATIVE_BALANCE",
			"GWALLET_ERROR_INVALID_VERSION_PAST", "GWALLET_ERROR_INVALID_VERSION_FUTURE", "GWALLET_ERROR_DEVICE_OFFLINE",
			"GWALLET_ERROR_FROM_SERVER", "GWALLET_ERROR_MISSING_REQUIRED_FIELD", "GWALLET_ERROR_CUSTOMER_SUPPORT",
			"GWALLET_ERROR_NOT_INITIALIZED", "GWALLET_ERROR_NOT_LOADED", "GWALLET_ERROR_NOT_SUBSCRIBER"
		};

		public static string GWallet_getStringResult(int value)
		{
			return value >= 0 && value < s_status.Length ? s_status[value] : "GWALLET_ERROR_UNKNOWN";
		}

		// addToOutgoingQueue: append and persist the whole queue. A transaction queued before the first load is kept with the
		// persisted ones (INFERRED: the native load/enqueue order was not decompiled; the game's first write follows Init).
		static void Enqueue(int type, uint amount, string description, string activityType)
		{
			if (!s_fileMerged)
			{
				MergeFile();
			}
			Entry e = new Entry();
			e.type = type;
			e.amount = amount;
			e.store = s_storeProvider;
			e.activityType = activityType ?? "";
			e.description = description ?? "";
			s_queue.Add(e);
			s_sumStale = true;
			Save();
		}

		static void MergeFile()
		{
			if (s_fileMerged)
			{
				return;
			}
			if (!File.Exists(FilePath))
			{
				s_fileMerged = true;
				return;
			}
			// v1.x (second review 2026-12-02, S5): the file is read BEFORE the ledger counts as merged. An unreadable or corrupt file
			// used to leave it merged with an empty queue, so the next transaction's Save overwrote the file (all hard currency lost).
			// Now such a file is moved aside whole (gwm.dat.unreadable-<UTC time>, kept for recovery) and the ledger starts empty;
			// a readable file behaves exactly as before.
			Ledger l = null;
			bool readable = true;
			try
			{
#if UNITY_5_3_OR_NEWER
				l = JsonUtility.FromJson<Ledger>(File.ReadAllText(FilePath));
#else
				// Unity 4.2 (EW-2-Ref421): no JsonUtility; the same file, read by LedgerJson below (shop_ref2, 2026-11-19: a queue kept
				// in memory only lost the hard currency across a relaunch, which the device's ledger file keeps)
				l = LedgerJson.Read(File.ReadAllText(FilePath));
#endif
			}
			catch (Exception e)
			{
				readable = false;
				Debug.LogError("GWalletDesktop: the ledger file cannot be read (" + e.GetType().Name + ": " + e.Message + ")");
			}
			if (readable && l == null)
			{
				readable = false;   // LedgerJson.Read answers null for text it cannot read; JsonUtility for an empty file
				Debug.LogError("GWalletDesktop: the ledger file holds no ledger");
			}
			if (!readable)
			{
				try
				{
					string aside = FilePath + ".unreadable-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
					File.Move(FilePath, aside);
					Debug.LogError("GWalletDesktop: the unreadable ledger was kept as " + aside + "; the ledger starts empty");
				}
				catch (Exception e)
				{
					// neither readable nor movable: stay unmerged, so Save never replaces it
					Debug.LogError("GWalletDesktop: the unreadable ledger could not be moved aside (" + e.Message + "); nothing will be saved this session");
					return;
				}
			}
			s_fileMerged = true;
			if (l != null && l.queue != null)
			{
				s_queue.InsertRange(0, l.queue);
				s_sumStale = true;
			}
		}

#if !UNITY_5_3_OR_NEWER
		// JsonUtility's text for exactly this shape, {"queue":[{"type":0,"amount":5,"store":"..","activityType":"..","description":".."}]},
		// written and read by hand for Unity 4.2 (fields in declaration order, strings escaped as JSON). Read accepts any field order,
		// whitespace, unknown fields and the JSON string escapes; anything else makes the whole file unreadable (null), as a JsonUtility
		// parse error would.
		static class LedgerJson
		{
			static readonly System.Globalization.CultureInfo IC = System.Globalization.CultureInfo.InvariantCulture;

			public static string Write(Ledger l)
			{
				System.Text.StringBuilder b = new System.Text.StringBuilder("{\"queue\":[");
				for (int i = 0; i < l.queue.Count; i++)
				{
					Entry e = l.queue[i];
					if (i > 0) b.Append(',');
					b.Append("{\"type\":").Append(e.type.ToString(IC)).Append(",\"amount\":").Append(e.amount.ToString(IC)).Append(",\"store\":");
					Str(b, e.store);
					b.Append(",\"activityType\":");
					Str(b, e.activityType);
					b.Append(",\"description\":");
					Str(b, e.description);
					b.Append('}');
				}
				return b.Append("]}").ToString();
			}

			static void Str(System.Text.StringBuilder b, string v)
			{
				b.Append('"');
				foreach (char c in v ?? "")
				{
					if (c == '"' || c == '\\') b.Append('\\').Append(c);
					else if (c == '\n') b.Append("\\n");
					else if (c == '\r') b.Append("\\r");
					else if (c == '\t') b.Append("\\t");
					else if (c < ' ') b.Append("\\u").Append(((int)c).ToString("x4", IC));
					else b.Append(c);
				}
				b.Append('"');
			}

			public static Ledger Read(string t)
			{
				int i = 0;
				try
				{
					Ledger l = new Ledger();
					Expect(t, ref i, '{');
					if (Peek(t, ref i) == '}') return l;
					while (true)
					{
						string k = ReadStr(t, ref i);
						Expect(t, ref i, ':');
						if (k == "queue")
						{
							Expect(t, ref i, '[');
							if (Peek(t, ref i) == ']') i++;
							else
								while (true)
								{
									l.queue.Add(ReadEntry(t, ref i));
									char c = Next(t, ref i);
									if (c == ']') break;
									if (c != ',') return null;
								}
						}
						else Skip(t, ref i);
						char d = Next(t, ref i);
						if (d == '}') return l;
						if (d != ',') return null;
					}
				}
				catch (Exception) { return null; }
			}

			static Entry ReadEntry(string t, ref int i)
			{
				Entry e = new Entry();
				e.store = ""; e.activityType = ""; e.description = "";
				Expect(t, ref i, '{');
				if (Peek(t, ref i) == '}') { i++; return e; }
				while (true)
				{
					string k = ReadStr(t, ref i);
					Expect(t, ref i, ':');
					if (k == "type") e.type = int.Parse(ReadNum(t, ref i), IC);
					else if (k == "amount") e.amount = uint.Parse(ReadNum(t, ref i), IC);
					else if (k == "store") e.store = ReadStr(t, ref i);
					else if (k == "activityType") e.activityType = ReadStr(t, ref i);
					else if (k == "description") e.description = ReadStr(t, ref i);
					else Skip(t, ref i);
					char c = Next(t, ref i);
					if (c == '}') return e;
					if (c != ',') throw new FormatException("entry");
				}
			}

			static char Peek(string t, ref int i)
			{
				while (i < t.Length && char.IsWhiteSpace(t[i])) i++;
				if (i >= t.Length) throw new FormatException("end of text");
				return t[i];
			}

			static char Next(string t, ref int i) { char c = Peek(t, ref i); i++; return c; }

			static void Expect(string t, ref int i, char c) { if (Next(t, ref i) != c) throw new FormatException("expected " + c); }

			static string ReadNum(string t, ref int i)
			{
				Peek(t, ref i);
				int s = i;
				while (i < t.Length && (char.IsDigit(t[i]) || t[i] == '-' || t[i] == '+')) i++;
				if (i == s) throw new FormatException("number");
				return t.Substring(s, i - s);
			}

			static string ReadStr(string t, ref int i)
			{
				Expect(t, ref i, '"');
				System.Text.StringBuilder b = new System.Text.StringBuilder();
				while (true)
				{
					char c = t[i++];
					if (c == '"') return b.ToString();
					if (c != '\\') { b.Append(c); continue; }
					char x = t[i++];
					if (x == 'n') b.Append('\n');
					else if (x == 'r') b.Append('\r');
					else if (x == 't') b.Append('\t');
					else if (x == 'b') b.Append('\b');
					else if (x == 'f') b.Append('\f');
					else if (x == 'u') { b.Append((char)Convert.ToInt32(t.Substring(i, 4), 16)); i += 4; }
					else if (x == '"' || x == '\\' || x == '/') b.Append(x);
					else throw new FormatException("escape");
				}
			}

			// the value of a field this shape does not have: a string, a number, true / false / null, or a nested object / array
			static void Skip(string t, ref int i)
			{
				char c = Peek(t, ref i);
				if (c == '"') { ReadStr(t, ref i); return; }
				if (c == '{' || c == '[')
				{
					int depth = 0;
					do
					{
						char d = Peek(t, ref i);
						if (d == '"') { ReadStr(t, ref i); continue; }
						i++;
						if (d == '{' || d == '[') depth++;
						else if (d == '}' || d == ']') depth--;
					} while (depth > 0);
					return;
				}
				int s = i;
				while (i < t.Length && t[i] != ',' && t[i] != '}' && t[i] != ']' && !char.IsWhiteSpace(t[i])) i++;
				if (i == s) throw new FormatException("value");
			}
		}
#endif

		static void Save()
		{
			if (!s_fileMerged)
			{
				return; // nothing read yet: writing now would replace the persisted queue with a partial one
			}
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
			Ledger l = new Ledger();
			l.queue.AddRange(s_queue);
			string tmp = FilePath + ".tmp";
#if UNITY_5_3_OR_NEWER
			string text = JsonUtility.ToJson(l);
#else
			string text = LedgerJson.Write(l);   // Unity 4.2 (EW-2-Ref421): see MergeFile
#endif
			// second review S16 (2026-12-02): another process holding gwm.dat for a moment (a scanner, an indexer, a backup) made
			// File.Replace throw "Unable to remove the file to be replaced", and the exception reached the game's addCurrency /
			// subtractCurrency caller. Now: up to 3 attempts 20 ms apart; if all fail the transaction stays in the in-memory queue
			// (every Save writes the whole queue, so the next save carries it) and one warning is logged per failure streak.
			Exception last = null;
			for (int attempt = 0; attempt < 3; attempt++)
			{
				if (attempt > 0) System.Threading.Thread.Sleep(20);
				try
				{
					File.WriteAllText(tmp, text);
					if (File.Exists(FilePath))
					{
						File.Replace(tmp, FilePath, null);
					}
					else
					{
						File.Move(tmp, FilePath);
					}
					if (s_savePending) Debug.LogWarning("GWalletDesktop: ledger saved after " + s_saveFailures + " failed save(s)");
					s_savePending = false;
					s_saveFailures = 0;
					return;
				}
				catch (IOException e) { last = e; }
				catch (UnauthorizedAccessException e) { last = e; }
			}
			s_saveFailures++;
			if (!s_savePending) Debug.LogWarning("GWalletDesktop: ledger not saved (kept in memory, retried at the next save): " + last);
			s_savePending = true;
		}

		// S16: a save that failed three times; the next Save writes the whole queue (SaveFailures is read by the lock check probe)
		static bool s_savePending;
		static int s_saveFailures;
		internal static int SaveFailures { get { return s_saveFailures; } }
	}
}
#endif
