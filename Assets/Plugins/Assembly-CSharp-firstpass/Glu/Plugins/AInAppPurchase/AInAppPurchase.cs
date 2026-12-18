using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Glu.Plugins.AInAppPurchase.Dependencies;
using Glu.Plugins.AInAppPurchase.Implementation;
using Glu.Plugins.AInAppPurchase.Utils;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AInAppPurchase
{
	public class AInAppPurchase : IDisposable
	{
		private static SingletonHelper2<AInAppPurchase> singleton = new SingletonHelper2<AInAppPurchase>();

		private Glu.Plugins.AMiscUtils.Logger log;

		private IInAppPurchase impl;

		private IList<Receipt> receipts;

		private ICollection<string> knownTokens;

		private IDictionary<string, ItemDescription> items;

		private StatsLoggingHandler statsLogging;

		private InAppPurchaseProperties properties;

		public static bool Connected
		{
			get
			{
				return singleton.CallIfInitialized(false, (AInAppPurchase i) => i.impl.Connected);
			}
		}

		public static string UserId
		{
			get
			{
				return singleton.CallIfInitialized(null, (AInAppPurchase i) => i.impl.UserId);
			}
		}

		public static bool Initialized
		{
			get
			{
				return singleton.Initialized;
			}
		}

		[Obsolete("Use Connected. Since 2.3.0")]
		public static bool IsConnected
		{
			get
			{
				return Connected;
			}
		}

		[Obsolete("Use IsSupported(StoreCapability.Billing). Since 2.3.0")]
		public static bool IsBillingSupported
		{
			get
			{
				return IsSupported(StoreCapability.Billing);
			}
		}

		[Obsolete("Use IsSupported(StoreCapability.Subscriptions). Since 2.3.0")]
		public static bool IsSubscriptionSupported
		{
			get
			{
				return IsSupported(StoreCapability.Subscriptions);
			}
		}

		[Obsolete("Use UserId. Since 2.3.0")]
		public static string UserID
		{
			get
			{
				return UserId;
			}
		}

		public static event EventHandler<ReceiptReceivedEventArgs> ReceiptReceived;

		public static event EventHandler<PurchasePendingEventArgs> PurchasePending;

		public static event EventHandler<ReceiptReceivedEventArgs> PurchaseConfirmed;

		public static event EventHandler<ReceiptReceivedEventArgs> PurchaseFailed;

		public static event EventHandler<ReceiptReceivedEventArgs> PurchaseCancelled;

		public static event EventHandler<StoreItemsReceivedEventArgs> StoreItemsReceived;

		public static event EventHandler<ConnectionStatusChangedEventArgs> ConnectionStatusChanged;

		private AInAppPurchase()
		{
			log = new Glu.Plugins.AMiscUtils.Logger("AInAppPurchase");
			receipts = new List<Receipt>();
			knownTokens = new HashSet<string>();
			items = new Dictionary<string, ItemDescription>();
		}

		public static void Init()
		{
			InAppPurchaseProperties inAppPurchaseProperties = new InAppPurchaseProperties();
			InitImpl(inAppPurchaseProperties);
		}

		public static void Init(InAppPurchaseProperties properties)
		{
			InitImpl(properties);
		}

		public static void Destroy()
		{
			singleton.Destroy();
		}

		public static void RequestPurchase(string sku, ItemType itemType = ItemType.InAppPurchase, string developerPayload = null)
		{
			singleton.Call(delegate(AInAppPurchase i)
			{
				i.impl.RequestPurchase(sku, itemType, developerPayload);
				i.statsLogging.LogPurchaseRequested(sku);
			});
		}

		public static void QueryOwnedItems()
		{
			singleton.Call(delegate(AInAppPurchase i)
			{
				i.impl.QueryOwnedItems();
			});
		}

		public static void QueryStoreItems(IList<string> skus)
		{
			singleton.Call(delegate(AInAppPurchase i)
			{
				i.impl.QueryStoreItems(skus);
			});
		}

		public static bool IsSupported(StoreCapability capability)
		{
			return singleton.Call((AInAppPurchase i) => i.impl.IsSupported(capability));
		}

		public static IList<Receipt> GetReceipts()
		{
			return singleton.Call(delegate(AInAppPurchase i)
			{
				lock (i.receipts)
				{
					return new ReadOnlyCollection<Receipt>(i.receipts);
				}
			});
		}

		public static Receipt GetReceiptBySku(string sku)
		{
			Contract.RequiresNotNull(sku, "sku");
			return singleton.Call(delegate(AInAppPurchase i)
			{
				lock (i.receipts)
				{
					return i.receipts.FirstOrDefault((Receipt r) => sku == r.Sku);
				}
			});
		}

		public static Receipt GetReceiptByToken(string token)
		{
			Contract.RequiresNotNull(token, "token");
			return singleton.Call(delegate(AInAppPurchase i)
			{
				lock (i.receipts)
				{
					return i.receipts.FirstOrDefault((Receipt r) => r.Token == token);
				}
			});
		}

		public static IList<ItemDescription> GetItems()
		{
			return singleton.Call(delegate(AInAppPurchase i)
			{
				lock (i.items)
				{
					return new ReadOnlyCollection<ItemDescription>(i.items.Values.ToList());
				}
			});
		}

		internal static void Confirm(Receipt receipt, ResponseOrigin origin)
		{
			singleton.Call(delegate(AInAppPurchase i)
			{
				i.impl.Confirm(receipt);
				AInAppPurchase.PurchaseConfirmed.Raise(i, ReceiptReceivedEventArgs.CreateConfirmed(receipt, origin));
			});
		}

		internal static void Reject(Exception failure, Receipt receipt, ResponseOrigin origin)
		{
			singleton.Call(delegate(AInAppPurchase i)
			{
				i.impl.Confirm(receipt);
				AInAppPurchase.PurchaseFailed.Raise(i, ReceiptReceivedEventArgs.CreateRejected(failure, receipt, origin));
			});
		}

		private static void InitImpl(InAppPurchaseProperties properties)
		{
			Contract.RequiresNotNull(properties, "properties");
			GameObject gameObject = properties.GameObject;
			AInAppPurchase inst = new AInAppPurchase();
			singleton.Init(inst, delegate
			{
				string applicationPublicKey = properties.DependencyManager.AJavaTools.GetApplicationPublicKey();
				inst.impl = new AndroidInAppPurchase(gameObject, properties.StoreType, EW2Shipped.DebugBuild, applicationPublicKey, properties.DynamicPropertiesPath);
				if (inst.impl == null)
				{
					throw new NotImplementedException("No implementation found");
				}
				inst.properties = properties;
				inst.InitImpl();
				singleton.AutoDestroy(gameObject);
			});
		}

		public void Dispose()
		{
			if (impl != null)
			{
				impl.Dispose();
			}
			AInAppPurchase.ReceiptReceived = null;
			AInAppPurchase.PurchasePending = null;
			AInAppPurchase.PurchaseConfirmed = null;
			AInAppPurchase.PurchaseFailed = null;
			AInAppPurchase.PurchaseCancelled = null;
			AInAppPurchase.StoreItemsReceived = null;
			AInAppPurchase.ConnectionStatusChanged = null;
		}

		private void InitImpl()
		{
			impl.ConnectionStatusChanged += OnConnectionStatusChanged;
			impl.ReceiptReceived += OnReceiptReceived;
			impl.StoreItemsReceived += OnStoreItemsReceived;
			impl.PurchasePending += OnPurchasePending;
			impl.Init();
			if (properties.MobileAppTrackingRevenueTracking)
			{
				MobileAppTrackingRevenueTracker revenueTracking = new MobileAppTrackingRevenueTracker(properties.DependencyManager.MobileAppTracking);
				AInAppPurchase.PurchaseConfirmed = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseConfirmed, (EventHandler<ReceiptReceivedEventArgs>)delegate(object sender, ReceiptReceivedEventArgs e)
				{
					Receipt receipt = e.Receipt;
					if (e.ResponseOrigin == ResponseOrigin.PurchaseRequest || e.ResponseOrigin == ResponseOrigin.ServerNotification || receipt.Type == ItemType.InAppPurchaseUnmanaged)
					{
						revenueTracking.TrackRevenue(receipt);
					}
				});
			}
			object kontagent2;
			if (properties.KontagentStatistics)
			{
				IKontagent kontagent = properties.DependencyManager.Kontagent;
				kontagent2 = kontagent;
			}
			else
			{
				kontagent2 = null;
			}
			object flurry2;
			if (properties.FlurryStatistics)
			{
				IFlurry flurry = properties.DependencyManager.Flurry;
				flurry2 = flurry;
			}
			else
			{
				flurry2 = null;
			}
			statsLogging = new StatsLoggingHandler((IKontagent)kontagent2, (IFlurry)flurry2, properties.DependencyManager.AJavaTools.IsTabletDevice(), properties.DependencyManager.AJavaTools.GetApplicationPackageName());
			AInAppPurchase.PurchaseCancelled = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseCancelled, new EventHandler<ReceiptReceivedEventArgs>(statsLogging.OnPurchaseCancelled));
			AInAppPurchase.PurchaseFailed = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseFailed, new EventHandler<ReceiptReceivedEventArgs>(statsLogging.OnPurchaseFailed));
			AInAppPurchase.PurchaseConfirmed = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseConfirmed, new EventHandler<ReceiptReceivedEventArgs>(statsLogging.OnPurchaseConfirmed));
			if (properties.PlayHavenVirtualGoodPromotion)
			{
				PlayHavenVirtualGoodPromotionHandler playHavenVirtualGoodPromotionHandler = new PlayHavenVirtualGoodPromotionHandler(properties.DependencyManager.PlayHaven);
				AInAppPurchase.PurchaseCancelled = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseCancelled, new EventHandler<ReceiptReceivedEventArgs>(playHavenVirtualGoodPromotionHandler.OnPurchaseCancelled));
				AInAppPurchase.PurchaseFailed = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseFailed, new EventHandler<ReceiptReceivedEventArgs>(playHavenVirtualGoodPromotionHandler.OnPurchaseFailed));
				AInAppPurchase.PurchaseConfirmed = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseConfirmed, new EventHandler<ReceiptReceivedEventArgs>(playHavenVirtualGoodPromotionHandler.OnPurchaseConfirmed));
			}
			if (properties.TapjoySubscriptionPayPerAction)
			{
				TapjoySubscriptionPayPerActionHandler tapjoySubscriptionPayPerActionHandler = new TapjoySubscriptionPayPerActionHandler(properties.DependencyManager.Tapjoy, properties.DependencyManager.AJavaTools.GetTapjoyPpaSubscription());
				AInAppPurchase.PurchaseConfirmed = (EventHandler<ReceiptReceivedEventArgs>)Delegate.Combine(AInAppPurchase.PurchaseConfirmed, new EventHandler<ReceiptReceivedEventArgs>(tapjoySubscriptionPayPerActionHandler.OnPurchaseConfirmed));
			}
		}

		private void OnConnectionStatusChanged(object sender, ConnectionStatusChangedEventArgs e)
		{
			AInAppPurchase.ConnectionStatusChanged.Raise(this, e);
		}

		private void OnReceiptReceived(object sender, ReceiptReceivedEventArgs e)
		{
			Receipt receipt = e.Receipt;
			log.D("OnReceiptReceived (status={0}, message={1}, sku={2}, receipt={3}, token={4}, type={5})", e.Status, (e.Error == null) ? null : e.Error.Message, e.Sku, receipt != null, (receipt == null) ? null : receipt.Token, (receipt == null) ? null : receipt.Type.ToString());
			switch (e.Status)
			{
			case ResponseStatus.Failed:
				AInAppPurchase.PurchaseFailed.Raise(this, e);
				break;
			case ResponseStatus.Cancelled:
				AInAppPurchase.PurchaseCancelled.Raise(this, e);
				break;
			case ResponseStatus.Successful:
				if (receipt.Sku != "android.test.purchased")
				{
					lock (receipts)
					{
						if (receipt.Token == null || knownTokens.Contains(receipt.Token))
						{
							log.D("Item already handled - ignore");
							break;
						}
						receipts.Add(receipt);
						knownTokens.Add(receipt.Token);
					}
				}
				AInAppPurchase.ReceiptReceived.Raise(this, e);
				break;
			}
		}

		private void OnStoreItemsReceived(object sender, StoreItemsReceivedEventArgs e)
		{
			if (e.Status == ResponseStatus.Successful)
			{
				lock (items)
				{
					foreach (ItemDescription item in e.Items)
					{
						if (item.Type != ItemType.Unknown)
						{
							items[item.Sku] = item;
						}
					}
				}
			}
			AInAppPurchase.StoreItemsReceived.Raise(this, e);
		}

		private void OnPurchasePending(object sender, PurchasePendingEventArgs e)
		{
			lock (receipts)
			{
				if (!knownTokens.Contains(e.Token))
				{
					AInAppPurchase.PurchasePending.Raise(this, e);
				}
			}
		}

		[Obsolete("Use Init() (without arguments). Since 2.2.0")]
		public static void Init(GameObject gameObject)
		{
			InAppPurchaseProperties inAppPurchaseProperties = new InAppPurchaseProperties();
			inAppPurchaseProperties.GameObject = gameObject;
			InAppPurchaseProperties inAppPurchaseProperties2 = inAppPurchaseProperties;
			InitImpl(inAppPurchaseProperties2);
		}

		[Obsolete("Use GetReceiptBySku(). Since 2.3.0")]
		public static Receipt GetReceiptBySKU(string sku)
		{
			return GetReceiptBySku(sku);
		}
	}
}
