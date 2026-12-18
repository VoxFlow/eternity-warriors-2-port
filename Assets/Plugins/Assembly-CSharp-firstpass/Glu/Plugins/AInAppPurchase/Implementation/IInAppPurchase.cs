using System;
using System.Collections.Generic;

namespace Glu.Plugins.AInAppPurchase.Implementation
{
	public interface IInAppPurchase : IDisposable
	{
		bool Connected { get; }

		string UserId { get; }

		event EventHandler<ConnectionStatusChangedEventArgs> ConnectionStatusChanged;

		event EventHandler<ReceiptReceivedEventArgs> ReceiptReceived;

		event EventHandler<StoreItemsReceivedEventArgs> StoreItemsReceived;

		event EventHandler<PurchasePendingEventArgs> PurchasePending;

		void Init();

		void RequestPurchase(string sku, ItemType type, string developerPayload);

		void QueryOwnedItems();

		void QueryStoreItems(IList<string> skus);

		void Confirm(Receipt receipt);

		bool IsSupported(StoreCapability capability);
	}
}
