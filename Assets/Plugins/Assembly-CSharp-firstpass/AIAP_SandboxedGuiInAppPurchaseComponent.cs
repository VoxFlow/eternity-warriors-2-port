using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AInAppPurchase;
using Glu.Plugins.AInAppPurchase.Implementation;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

public class AIAP_SandboxedGuiInAppPurchaseComponent : MonoBehaviour
{
	[SerializeField]
	private float networkDelay;

	[SerializeField]
	private bool isBillingSupported;

	[SerializeField]
	private bool isSubscriptionSupported;

	[SerializeField]
	private string userId;

	[SerializeField]
	private List<string> managedItems;

	[SerializeField]
	private List<string> unmanagedItems;

	[SerializeField]
	private List<string> subscriptions;

	private IList<ReceiptBuilder> purchaseRequests;

	[SerializeField]
	private int token;

	public bool IsBillingSupported
	{
		get
		{
			return isBillingSupported;
		}
		set
		{
			isBillingSupported = value;
		}
	}

	public bool IsSubscriptionSupported
	{
		get
		{
			return isSubscriptionSupported;
		}
		set
		{
			isBillingSupported = value;
		}
	}

	public string UserId
	{
		get
		{
			return userId;
		}
		set
		{
			userId = value;
		}
	}

	public float NetworkDelay
	{
		get
		{
			return networkDelay;
		}
		set
		{
			networkDelay = value;
		}
	}

	public event EventHandler<ConnectionStatusChangedEventArgs> ConnectionStatusChanged;

	public event EventHandler<ReceiptReceivedEventArgs> ReceiptReceived;

	public event EventHandler<StoreItemsReceivedEventArgs> StoreItemsReceived;

	public event EventHandler<PurchasePendingEventArgs> PurchasePending;

	public void Init()
	{
		ConnectionStatusChangedEventArgs response = new ConnectionStatusChangedEventArgs(true, IsBillingSupported, IsSubscriptionSupported, UserId);
		SendResponse(delegate
		{
			this.ConnectionStatusChanged.Raise(this, response);
		});
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(this);
	}

	public void RequestPurchase(string sku, ItemType type, string developerPayload)
	{
		ReceiptBuilder receiptBuilder = new ReceiptBuilder();
		receiptBuilder.ResponseOrigin = ResponseOrigin.PurchaseRequest;
		receiptBuilder.Sku = sku;
		receiptBuilder.Type = type;
		receiptBuilder.DeveloperPayload = developerPayload;
		ReceiptBuilder receiptBuilder2 = receiptBuilder;
		if (type == ItemType.InAppPurchase)
		{
			if (sku.EndsWith(".managed"))
			{
				receiptBuilder2.Type = ItemType.InAppPurchaseManaged;
			}
			else
			{
				receiptBuilder2.Type = ItemType.InAppPurchaseUnmanaged;
			}
		}
		receiptBuilder2.Token = token.ToString();
		token++;
		purchaseRequests.Add(receiptBuilder2);
	}

	public void QueryOwnedItems()
	{
		ReceiptBuilder rb = new ReceiptBuilder
		{
			ResponseOrigin = ResponseOrigin.OwnedItemsQuery
		};
		List<Receipt> receipts = new List<Receipt>();
		receipts.AddRange(managedItems.Select(delegate(string sku)
		{
			rb.Sku = sku;
			rb.Type = ItemType.InAppPurchaseManaged;
			CreatePurchasedItem(rb);
			return rb.Build();
		}));
		receipts.AddRange(unmanagedItems.Select(delegate(string sku)
		{
			rb.Sku = sku;
			rb.Type = ItemType.InAppPurchaseUnmanaged;
			CreatePurchasedItem(rb);
			return rb.Build();
		}));
		unmanagedItems.Clear();
		receipts.AddRange(subscriptions.Select(delegate(string sku)
		{
			rb.Sku = sku;
			rb.Type = ItemType.Subscription;
			CreatePurchasedItem(rb);
			return rb.Build();
		}));
		SendResponse(delegate
		{
			foreach (Receipt item in receipts)
			{
				ReceiptReceivedEventArgs eventArgs = ReceiptReceivedEventArgs.CreateUnknown(item, ResponseOrigin.OwnedItemsQuery);
				this.ReceiptReceived.Raise(this, eventArgs);
			}
		});
	}

	public void QueryStoreItems(IList<string> skus)
	{
		List<ItemDescription> list = new List<ItemDescription>();
		ItemDescriptionBuilder itemDescriptionBuilder = new ItemDescriptionBuilder();
		itemDescriptionBuilder.Type = ItemType.InAppPurchase;
		itemDescriptionBuilder.Price = "$1.99";
		int num = 0;
		foreach (string sku in skus)
		{
			itemDescriptionBuilder.Sku = sku;
			itemDescriptionBuilder.Title = "Fake Item {0}".Fmt(num);
			itemDescriptionBuilder.Description = "This is just a fake item {0}".Fmt(num);
			list.Add(itemDescriptionBuilder.Build());
			num++;
		}
		StoreItemsReceivedEventArgs response = new StoreItemsReceivedEventArgs(skus, list);
		SendResponse(delegate
		{
			this.StoreItemsReceived(this, response);
		});
	}

	public void Confirm(Receipt receipt)
	{
	}

	private static void CreatePurchasedItem(ReceiptBuilder rb)
	{
		rb.Status = ReceiptStatus.Unknown;
		rb.Signature = "signature";
		rb.Data = "{{ \"orderId\": \"123456789.987654321\", \"packageName\": \"com.glu.test\", \"productId\": \"{0}\", \"purchaseTime\": 1352756432000, \"purchaseState\": 0, \"developerPayload\": \"{1}\", \"purchaseToken\": \"sandbox.12345-67890-ABCDE\" }}".Fmt(rb.Sku, rb.DeveloperPayload);
	}

	private void Awake()
	{
		managedItems = new List<string>();
		unmanagedItems = new List<string>();
		subscriptions = new List<string>();
		purchaseRequests = new List<ReceiptBuilder>();
		isBillingSupported = true;
		isSubscriptionSupported = true;
		userId = null;
		networkDelay = 2f;
	}

	private void OnGUI()
	{
		if (purchaseRequests.Count > 0)
		{
			string sku = purchaseRequests[0].Sku;
			string text = "{0} [{1}]".Fmt(sku, purchaseRequests.Count);
			GUI.Window(2427001, new Rect(Screen.width / 2 - 150, Screen.height / 2 - 25, 300f, 50f), IapSandbox, text);
		}
	}

	private void IapSandbox(int windowId)
	{
		if (purchaseRequests.Count == 0)
		{
			return;
		}
		ReceiptBuilder receiptBuilder = purchaseRequests[0];
		GUILayout.BeginHorizontal();
		if (managedItems.Contains(receiptBuilder.Sku) || subscriptions.Contains(receiptBuilder.Sku))
		{
			GUILayout.Label("Already owned");
		}
		else if (GUILayout.Button("Success"))
		{
			purchaseRequests.RemoveAt(0);
			CreatePurchasedItem(receiptBuilder);
			Receipt receipt = receiptBuilder.Build();
			AddItem(receipt);
			ReceiptReceivedEventArgs response = ReceiptReceivedEventArgs.CreateUnknown(receipt, ResponseOrigin.PurchaseRequest);
			SendResponse(delegate
			{
				this.ReceiptReceived.Raise(this, response);
			});
		}
		if (GUILayout.Button("Cancel"))
		{
			purchaseRequests.RemoveAt(0);
			ReceiptReceivedEventArgs response2 = ReceiptReceivedEventArgs.CreateCancelled(null);
			SendResponse(delegate
			{
				this.ReceiptReceived.Raise(this, response2);
			});
		}
		if (GUILayout.Button("Error"))
		{
			purchaseRequests.RemoveAt(0);
			string message = "You pressed \"{0}\" button".Fmt("Error");
			ReceiptReceivedEventArgs response3 = ReceiptReceivedEventArgs.CreateFailed(new Exception(message), null, null, ResponseOrigin.PurchaseRequest);
			SendResponse(delegate
			{
				this.ReceiptReceived.Raise(this, response3);
			});
		}
		if (GUILayout.Button("Reject"))
		{
			purchaseRequests.RemoveAt(0);
			receiptBuilder.Status = ReceiptStatus.Rejected;
			ReceiptReceivedEventArgs response4 = ReceiptReceivedEventArgs.CreateRejected(new Exception("Failed signature validation check"), receiptBuilder.Build(), ResponseOrigin.PurchaseRequest);
			SendResponse(delegate
			{
				this.ReceiptReceived.Raise(this, response4);
			});
		}
		if (GUILayout.Button("Pending"))
		{
			PurchasePendingEventArgs response5 = new PurchasePendingEventArgs(receiptBuilder.Token, receiptBuilder.Sku, ResponseOrigin.PurchaseRequest);
			SendResponse(delegate
			{
				this.PurchasePending.Raise(this, response5);
			});
		}
		GUILayout.EndHorizontal();
	}

	private void AddItem(Receipt receipt)
	{
		string sku = receipt.Sku;
		if (receipt.Type == ItemType.InAppPurchaseManaged)
		{
			if (!managedItems.Contains(sku))
			{
				managedItems.Add(sku);
			}
		}
		else if (receipt.Type == ItemType.Subscription && !subscriptions.Contains(sku))
		{
			subscriptions.Add(sku);
		}
	}

	private void SendResponse(Action f)
	{
		StartCoroutine(SendResponseCoroutine(f));
	}

	private IEnumerator SendResponseCoroutine(Action f)
	{
		yield return new EW2U4WaitForSeconds(networkDelay); // CD-041: Unity 4.2.1 WaitForSeconds frame
		f();
	}
}
