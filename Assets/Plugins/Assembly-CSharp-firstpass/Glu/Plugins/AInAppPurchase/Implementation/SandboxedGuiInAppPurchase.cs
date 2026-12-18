using System.Collections.Generic;
using UnityEngine;

namespace Glu.Plugins.AInAppPurchase.Implementation
{
	public class SandboxedGuiInAppPurchase : AbstractInAppPurchase
	{
		private AIAP_SandboxedGuiInAppPurchaseComponent _component;

		public SandboxedGuiInAppPurchase(AIAP_SandboxedGuiInAppPurchaseComponent component)
		{
			_component = component;
			_component.ConnectionStatusChanged += delegate(object sender, ConnectionStatusChangedEventArgs e)
			{
				RaiseConnectionStatusChangedEvent(e);
			};
			_component.ReceiptReceived += delegate(object sender, ReceiptReceivedEventArgs e)
			{
				RaiseReceiptReceivedEvent(e);
			};
			_component.StoreItemsReceived += delegate(object sender, StoreItemsReceivedEventArgs e)
			{
				RaiseStoreItemsReceivedEvent(e);
			};
			_component.PurchasePending += delegate(object sender, PurchasePendingEventArgs e)
			{
				RaisePurchasePendingEvent(e);
			};
		}

		protected override void InitCore()
		{
			_component.Init();
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (_component != null)
			{
				Object.Destroy(_component);
				_component = null;
			}
		}

		protected override void RequestPurchaseCore(string sku, ItemType type, string developerPayload)
		{
			_component.RequestPurchase(sku, type, developerPayload);
		}

		protected override void QueryOwnedItemsCore()
		{
			_component.QueryOwnedItems();
		}

		protected override void QueryStoreItemsCore(IList<string> skus)
		{
			_component.QueryStoreItems(skus);
		}

		protected override void ConfirmCore(Receipt receipt)
		{
			_component.Confirm(receipt);
		}

		protected override bool IsSupportedCore(StoreCapability capability)
		{
			switch (capability)
			{
			case StoreCapability.Billing:
				return _component.IsBillingSupported;
			case StoreCapability.Subscriptions:
				return _component.IsSubscriptionSupported;
			case StoreCapability.QueryStoreItems:
				return false;
			case StoreCapability.UserCanChooseAmount:
				return false;
			default:
				return false;
			}
		}

		protected override string GetUserIdCore()
		{
			return _component.UserId;
		}
	}
}
