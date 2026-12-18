using System.Collections.Generic;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	internal class StatsLoggingHandler
	{
		private IKontagent kontagent;

		private IFlurry flurry;

		private string deviceType;

		private string packageName;

		public StatsLoggingHandler(IKontagent kontagent, IFlurry flurry, bool isTablet, string packageName)
		{
			this.kontagent = kontagent;
			this.flurry = flurry;
			deviceType = ((!isTablet) ? "phone" : "tablet");
			this.packageName = packageName;
		}

		public void LogPurchaseRequested(string sku)
		{
			LogPurchaseEvent("IAP_PURCHASE_REQUESTED", sku, null);
		}

		public void OnPurchaseConfirmed(object sender, ReceiptReceivedEventArgs e)
		{
			Receipt receipt = e.Receipt;
			if (e.ResponseOrigin == ResponseOrigin.OwnedItemsQuery && receipt.Type == ItemType.InAppPurchaseUnmanaged)
			{
				LogPurchaseEvent("IAP_RECOVERED", receipt.Sku, null);
			}
			if (e.ResponseOrigin != ResponseOrigin.OwnedItemsQuery)
			{
				bool flag = receipt.Type == ItemType.Subscription;
				LogPurchaseEvent("IAP_PURCHASED", e.Sku, null);
				if (flag)
				{
					LogSubscriptionPurchasedEvent(e.Sku);
				}
			}
		}

		public void OnPurchaseCancelled(object sender, ReceiptReceivedEventArgs e)
		{
			LogPurchaseEvent("IAP_CANCELLED", e.Sku, null);
		}

		public void OnPurchaseFailed(object sender, ReceiptReceivedEventArgs e)
		{
			IList<string> extra = null;
			if (e.Receipt != null && e.Receipt.Status == ReceiptStatus.Rejected)
			{
				extra = new string[2] { "rejected", "true" };
			}
			LogPurchaseEvent("IAP_FAILED", e.Sku, extra);
		}

		private void LogPurchaseEvent(string eventName, string sku, IList<string> extra)
		{
			string item = sku ?? "<null>";
			List<string> list = new List<string>();
			list.Add("device");
			list.Add(deviceType);
			if (extra != null)
			{
				list.AddRange(extra);
			}
			LogKontagentEventImpl(eventName, sku, list);
			list.Add("product");
			list.Add(item);
			LogFlurryEventImpl(eventName, list);
		}

		private void LogSubscriptionPurchasedEvent(string sku)
		{
			LogFlurryEventImpl("SUBSCRIPTION_PURCHASED", new string[2]
			{
				"info",
				sku ?? "<null>"
			});
			LogKontagentEventImpl("SUBSCRIPTION_PURCHASED", sku, null);
		}

		private void LogFlurryEventImpl(string eventName, IList<string> extra)
		{
			if (flurry != null)
			{
				List<string> list = new List<string>();
				if (extra != null)
				{
					list.AddRange(extra);
				}
				flurry.LogEvent("A_{0}".Fmt(eventName), list);
			}
		}

		private void LogKontagentEventImpl(string eventName, string sku, IList<string> extra)
		{
			if (kontagent != null)
			{
				List<string> list = new List<string>();
				list.Add("st1");
				list.Add("AInAppPurchase");
				list.Add("st2");
				list.Add(eventName);
				if (extra != null)
				{
					list.AddRange(extra);
				}
				string text = KontagentEventNameConverter(sku);
				kontagent.LogEvent(text ?? "<null>", list);
			}
		}

		private string KontagentEventNameConverter(string sku)
		{
			if (sku == null)
			{
				return null;
			}
			string text = sku;
			string[] array = packageName.Split('.');
			for (int num = array.Length; num > 0; num--)
			{
				string text2 = string.Join(".", array, 0, num) + ".";
				if (text.StartsWith(text2))
				{
					text = text.Substring(text2.Length);
					break;
				}
			}
			if (text.Length > 32)
			{
				int startIndex = text.Length - 32;
				text = text.Substring(startIndex);
			}
			return text;
		}
	}
}
