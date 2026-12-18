using System;

namespace Glu.Plugins.AInAppPurchase
{
	[Flags]
	public enum ItemType
	{
		Unknown = 0,
		InAppPurchase = 1,
		InAppPurchaseManaged = 3,
		InAppPurchaseUnmanaged = 5,
		Subscription = 8
	}
}
