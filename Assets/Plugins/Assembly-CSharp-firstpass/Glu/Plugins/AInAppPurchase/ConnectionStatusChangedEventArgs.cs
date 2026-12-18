using System;

namespace Glu.Plugins.AInAppPurchase
{
	public class ConnectionStatusChangedEventArgs : EventArgs
	{
		private bool _billingSupported;

		private bool _subscriptionSupported;

		private string _userId;

		public ResponseStatus Status { get; private set; }

		public string Message { get; private set; }

		[Obsolete("Will always be true. Since 2.3.0")]
		public bool IsConnecting
		{
			get
			{
				return true;
			}
		}

		[Obsolete("Use AInAppPurchase.IsSupported(). Since 2.3.0")]
		public bool IsBillingSupported
		{
			get
			{
				return _billingSupported;
			}
		}

		[Obsolete("Use AInAppPurchase.IsSupported(). Since 2.3.0")]
		public bool IsSubscriptionSupported
		{
			get
			{
				return _subscriptionSupported;
			}
		}

		[Obsolete("Use AInAppPurchase.UserId. Since 2.3.0")]
		public string UserID
		{
			get
			{
				return _userId;
			}
		}

		public ConnectionStatusChangedEventArgs(bool connecting, bool billingSupported, bool subscriptionSupported, string userId)
		{
			Status = ResponseStatus.Successful;
			_billingSupported = billingSupported;
			_subscriptionSupported = subscriptionSupported;
			_userId = userId;
		}

		public ConnectionStatusChangedEventArgs(ResponseStatus status, string message)
		{
			Status = status;
			Message = message;
		}
	}
}
