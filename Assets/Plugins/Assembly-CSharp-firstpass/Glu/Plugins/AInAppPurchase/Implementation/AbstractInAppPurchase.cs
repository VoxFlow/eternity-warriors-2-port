using System;
using System.Collections.Generic;
using Glu.Plugins.AInAppPurchase.Utils;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AInAppPurchase.Implementation
{
	public abstract class AbstractInAppPurchase : IDisposable, IInAppPurchase
	{
		private enum State
		{
			New = 0,
			Initialized = 1,
			Disposed = 2
		}

		private State _state;

		private Action _onConnected;

		private IList<string> _requestedSkus;

		public bool Initialized
		{
			get
			{
				return _state == State.Initialized;
			}
		}

		public bool Connected { get; private set; }

		public string UserId { get; private set; }

		private bool Disposed
		{
			get
			{
				return _state == State.Disposed;
			}
		}

		public event EventHandler<ConnectionStatusChangedEventArgs> ConnectionStatusChanged;

		public event EventHandler<ReceiptReceivedEventArgs> ReceiptReceived;

		public event EventHandler<StoreItemsReceivedEventArgs> StoreItemsReceived;

		public event EventHandler<PurchasePendingEventArgs> PurchasePending;

		protected AbstractInAppPurchase()
		{
			_requestedSkus = new List<string>();
		}

		public void Init()
		{
			Contract.Requires<InvalidOperationException>(_state == State.New, "Can initialize once");
			try
			{
				InitCore();
				_state = State.Initialized;
			}
			catch (Exception)
			{
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			if (!Disposed)
			{
				Dispose(true);
			}
			GC.SuppressFinalize(this);
		}

		public void RequestPurchase(string sku, ItemType type, string developerPayload)
		{
			AssertInitialized();
			Contract.RequiresNotNull(sku, "sku");
			Contract.Requires(type == ItemType.InAppPurchase || type == ItemType.Subscription, "itemType must be either {0} or {1}, got {2}".Fmt(ItemType.InAppPurchase, ItemType.Subscription, type));
			CallWhenConnected(delegate
			{
				lock (_requestedSkus)
				{
					_requestedSkus.Add(sku);
				}
				try
				{
					RequestPurchaseCore(sku, type, developerPayload);
				}
				catch (Exception)
				{
					lock (_requestedSkus)
					{
						_requestedSkus.Remove(sku);
					}
					throw;
				}
			});
		}

		public void QueryOwnedItems()
		{
			AssertInitialized();
			CallWhenConnected(delegate
			{
				QueryOwnedItemsCore();
			});
		}

		public void QueryStoreItems(IList<string> skus)
		{
			AssertInitialized();
			if (skus == null)
			{
				throw new ArgumentNullException("skus");
			}
			foreach (string sku in skus)
			{
				if (sku == null)
				{
					throw new ArgumentException("One of skus is null", "skus");
				}
			}
			CallWhenConnected(delegate
			{
				QueryStoreItemsCore(new List<string>(skus));
			});
		}

		public void Confirm(Receipt receipt)
		{
			AssertInitialized();
			if (receipt == null)
			{
				throw new ArgumentNullException("receipt");
			}
			CallWhenConnected(delegate
			{
				ConfirmCore(receipt);
			});
		}

		public virtual bool IsSupported(StoreCapability capability)
		{
			AssertInitialized();
			return IsSupportedCore(capability);
		}

		protected virtual void Dispose(bool disposing)
		{
			_state = State.Disposed;
			Connected = false;
			_onConnected = null;
			this.ConnectionStatusChanged = null;
			this.ReceiptReceived = null;
			this.StoreItemsReceived = null;
			this.PurchasePending = null;
		}

		protected abstract void InitCore();

		protected abstract void RequestPurchaseCore(string sku, ItemType type, string developerPayload);

		protected abstract void QueryOwnedItemsCore();

		protected abstract void QueryStoreItemsCore(IList<string> skus);

		protected abstract void ConfirmCore(Receipt receipt);

		protected abstract bool IsSupportedCore(StoreCapability capability);

		protected abstract string GetUserIdCore();

		protected void AssertInitialized()
		{
			Contract.Requires<InvalidOperationException>(_state == State.Initialized, "Not initialized");
		}

		protected virtual void RaiseConnectionStatusChangedEvent(ConnectionStatusChangedEventArgs e)
		{
			Action action = null;
			if (!Connected && e.Status == ResponseStatus.Successful)
			{
				Connected = true;
				UserId = GetUserIdCore();
				action = _onConnected;
				_onConnected = null;
			}
			CallWhenEventHandlersEnabled(delegate
			{
				this.ConnectionStatusChanged.Raise(this, e);
			});
			if (action != null)
			{
				action();
			}
		}

		protected virtual void RaiseReceiptReceivedEvent(ReceiptReceivedEventArgs e)
		{
			CallWhenEventHandlersEnabled(delegate
			{
				ReceiptReceivedEventArgs eventArgs = RestoreSku(e);
				this.ReceiptReceived.Raise(this, eventArgs);
			});
		}

		protected virtual void RaiseStoreItemsReceivedEvent(StoreItemsReceivedEventArgs e)
		{
			CallWhenEventHandlersEnabled(delegate
			{
				this.StoreItemsReceived.Raise(this, e);
			});
		}

		protected virtual void RaisePurchasePendingEvent(PurchasePendingEventArgs e)
		{
			CallWhenEventHandlersEnabled(delegate
			{
				this.PurchasePending.Raise(this, e);
			});
		}

		private void CallWhenConnected(Action action)
		{
			if (Connected)
			{
				action();
			}
			else if (_state != State.Disposed)
			{
				_onConnected = (Action)Delegate.Combine(_onConnected, action);
			}
		}

		private void CallWhenEventHandlersEnabled(Action action)
		{
			if (_state == State.Initialized)
			{
				action();
			}
		}

		private ReceiptReceivedEventArgs RestoreSku(ReceiptReceivedEventArgs e)
		{
			if (e.ResponseOrigin != ResponseOrigin.PurchaseRequest)
			{
				return e;
			}
			string text = e.Sku;
			lock (_requestedSkus)
			{
				if (_requestedSkus.Count == 0)
				{
					return e;
				}
				if (text != null)
				{
					if (!_requestedSkus.Remove(text))
					{
						_requestedSkus.Clear();
					}
					return e;
				}
				text = _requestedSkus[0];
				_requestedSkus.RemoveAt(0);
			}
			switch (e.Status)
			{
			case ResponseStatus.Cancelled:
				return ReceiptReceivedEventArgs.CreateCancelled(text);
			case ResponseStatus.Failed:
				if (e.Receipt != null && e.Receipt.Status == ReceiptStatus.Rejected)
				{
					return ReceiptReceivedEventArgs.CreateRejected(e.Error, e.Receipt, e.ResponseOrigin);
				}
				return ReceiptReceivedEventArgs.CreateFailed(e.Error, null, text, e.ResponseOrigin);
			case ResponseStatus.Successful:
				return ReceiptReceivedEventArgs.CreateUnknown(e.Receipt, e.ResponseOrigin);
			default:
				throw new ArgumentException("Unexpected state {0}".Fmt(e.Status), "e");
			}
		}
	}
}
