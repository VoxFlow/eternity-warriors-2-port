using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Glu.Plugins.AInAppPurchase
{
	public class StoreItemsReceivedEventArgs : EventArgs
	{
		public ResponseStatus Status { get; private set; }

		public string Message { get; private set; }

		public IList<ItemDescription> Items { get; private set; }

		public IList<string> RequestedSkus { get; private set; }

		public StoreItemsReceivedEventArgs(IList<string> requestedSkus, IList<ItemDescription> items)
		{
			Status = ResponseStatus.Successful;
			RequestedSkus = MakeReadOnlyCopy(requestedSkus);
			Items = MakeReadOnlyCopy(items);
		}

		public StoreItemsReceivedEventArgs(ResponseStatus status, string message)
		{
			Status = status;
			Message = message;
		}

		private IList<T> MakeReadOnlyCopy<T>(IList<T> list)
		{
			List<T> list2 = new List<T>(list);
			return new ReadOnlyCollection<T>(list2);
		}
	}
}
