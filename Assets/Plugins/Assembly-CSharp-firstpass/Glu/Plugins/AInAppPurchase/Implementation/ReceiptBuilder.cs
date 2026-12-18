using Glu.Plugins.AInAppPurchase.Utils;

namespace Glu.Plugins.AInAppPurchase.Implementation
{
	public class ReceiptBuilder
	{
		private string _sku;

		private string _token;

		private int _amount;

		public string Sku
		{
			get
			{
				return _sku;
			}
			set
			{
				Contract.RequiresNotNull(value, "value");
				_sku = value;
			}
		}

		public string Token
		{
			get
			{
				return _token;
			}
			set
			{
				Contract.RequiresNotNull(value, "value");
				_token = value;
			}
		}

		public string DeveloperPayload { get; set; }

		public string Data { get; set; }

		public string Signature { get; set; }

		public ResponseOrigin ResponseOrigin { get; set; }

		public ItemType Type { get; set; }

		public ReceiptStatus Status { get; set; }

		public int Amount
		{
			get
			{
				return _amount;
			}
			set
			{
				Contract.Requires(value >= 0, "Amount must be >= 0");
				_amount = value;
			}
		}

		public ReceiptBuilder()
		{
			Amount = 1;
		}

		public Receipt Build()
		{
			Validate();
			Receipt receipt = new Receipt();
			receipt.Sku = Sku;
			receipt.Token = Token;
			receipt.DeveloperPayload = DeveloperPayload;
			receipt.Data = Data;
			receipt.Signature = Signature;
			receipt.Type = Type;
			receipt.Status = Status;
			receipt.Amount = Amount;
			Receipt receipt2 = receipt;
			receipt2.SetResponseOrigin(ResponseOrigin);
			return receipt2;
		}

		private void Validate()
		{
			Contract.Invariant(ResponseOrigin != ResponseOrigin.Unknown, "ResponseOrigin must be set to some valid value");
			Contract.Invariant(Sku != null, "Sku must be set");
			Contract.Invariant(Token != null, "Token must be set");
		}
	}
}
