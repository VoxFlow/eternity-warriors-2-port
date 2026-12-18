using System;
using Glu.Plugins.AInAppPurchase.Utils;

namespace Glu.Plugins.AInAppPurchase
{
	public class ReceiptReceivedEventArgs : EventArgs
	{
		public ResponseStatus Status { get; private set; }

		public string Message
		{
			get
			{
				return (Error == null) ? null : Error.Message;
			}
		}

		public Exception Error { get; private set; }

		[Obsolete("Use Sku. Since 2.3.0")]
		public string SKU
		{
			get
			{
				return Sku;
			}
		}

		public string Sku { get; private set; }

		[Obsolete("Use ResponseOrigin. Since 2.3.0")]
		public bool IsQueried
		{
			get
			{
				return ResponseOrigin == ResponseOrigin.OwnedItemsQuery;
			}
		}

		public Receipt Receipt { get; private set; }

		public ResponseOrigin ResponseOrigin { get; private set; }

		private ReceiptReceivedEventArgs()
		{
		}

		private ReceiptReceivedEventArgs(Receipt receipt, ResponseOrigin origin)
		{
			Receipt = receipt;
			Status = ResponseStatus.Successful;
			ResponseOrigin = origin;
			Sku = receipt.Sku;
		}

		public static ReceiptReceivedEventArgs CreateUnknown(Receipt receipt, ResponseOrigin origin)
		{
			Contract.RequiresNotNull(receipt, "receipt");
			Contract.Requires(receipt.Status == ReceiptStatus.Unknown, "receipt status is " + receipt.Status);
			Contract.Requires(origin != ResponseOrigin.Unknown);
			return new ReceiptReceivedEventArgs(receipt, origin);
		}

		public static ReceiptReceivedEventArgs CreateConfirmed(Receipt receipt, ResponseOrigin origin)
		{
			Contract.RequiresNotNull(receipt, "receipt");
			Contract.Requires(receipt.Status == ReceiptStatus.Confirmed, "receipt status is " + receipt.Status);
			Contract.Requires(origin != ResponseOrigin.Unknown);
			return new ReceiptReceivedEventArgs(receipt, origin);
		}

		public static ReceiptReceivedEventArgs CreateRejected(Exception failure, Receipt receipt, ResponseOrigin origin)
		{
			Contract.RequiresNotNull(failure, "failure");
			Contract.RequiresNotNull(receipt, "receipt");
			Contract.Requires(receipt.Status == ReceiptStatus.Rejected, "receipt status is " + receipt.Status);
			Contract.Requires(origin != ResponseOrigin.Unknown);
			ReceiptReceivedEventArgs e = new ReceiptReceivedEventArgs();
			e.Sku = receipt.Sku;
			e.ResponseOrigin = origin;
			e.Error = failure;
			e.Receipt = receipt;
			e.Status = ResponseStatus.Failed;
			return e;
		}

		public static ReceiptReceivedEventArgs CreateFailed(Exception failure, string token, string sku, ResponseOrigin origin)
		{
			Contract.RequiresNotNull(failure, "failure");
			Contract.Requires(origin != ResponseOrigin.Unknown);
			ReceiptReceivedEventArgs e = new ReceiptReceivedEventArgs();
			e.Sku = sku;
			e.ResponseOrigin = origin;
			e.Status = ResponseStatus.Failed;
			e.Error = failure;
			return e;
		}

		public static ReceiptReceivedEventArgs CreateCancelled(string sku)
		{
			ReceiptReceivedEventArgs e = new ReceiptReceivedEventArgs();
			e.Sku = sku;
			e.Status = ResponseStatus.Cancelled;
			e.ResponseOrigin = ResponseOrigin.PurchaseRequest;
			return e;
		}
	}
}
