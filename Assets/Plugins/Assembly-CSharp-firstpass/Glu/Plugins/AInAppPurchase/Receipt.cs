using System;
using Glu.Plugins.AInAppPurchase.Utils;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AInAppPurchase
{
	public class Receipt
	{
		private ResponseOrigin _responseOrigin;

		[Obsolete("Use Sku. Since 2.3.0")]
		public string SKU
		{
			get
			{
				return Sku;
			}
		}

		public string Sku { get; internal set; }

		public string Token { get; internal set; }

		public string DeveloperPayload { get; internal set; }

		public string Data { get; internal set; }

		public string Signature { get; internal set; }

		[Obsolete("Use ReceiptReceivedEventArgs.ResponseOrigin. Since 2.3.0")]
		public bool IsQueried
		{
			get
			{
				return _responseOrigin == ResponseOrigin.OwnedItemsQuery;
			}
		}

		public ItemType Type { get; internal set; }

		public int Amount { get; internal set; }

		public ReceiptStatus Status { get; internal set; }

		internal Receipt()
		{
		}

		public void Confirm()
		{
			Contract.Requires<InvalidOperationException>(Status == ReceiptStatus.Unknown, "Can't confirm purchase in status {0} (sku={1}, token={2})".Fmt(Status, Sku, Token));
			Status = ReceiptStatus.Confirmed;
			AInAppPurchase.Confirm(this, _responseOrigin);
		}

		public void Reject(string message)
		{
			Reject(new Exception(message));
		}

		public void Reject(Exception failure)
		{
			Contract.Requires<InvalidOperationException>(Status == ReceiptStatus.Unknown, "Can't reject purchase in status {0} (sku={1}, token={2})".Fmt(Status, Sku, Token));
			Status = ReceiptStatus.Rejected;
			AInAppPurchase.Reject(failure, this, _responseOrigin);
		}

		internal void SetResponseOrigin(ResponseOrigin origin)
		{
			_responseOrigin = origin;
		}
	}
}
