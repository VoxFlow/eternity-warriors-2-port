using System;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AInAppPurchase
{
	public class ItemDescription
	{
		[Obsolete("Use SKU. Since 2.3.0")]
		public string SKU
		{
			get
			{
				return Sku;
			}
		}

		public string Sku { get; internal set; }

		public string Price { get; internal set; }

		public string Title { get; internal set; }

		public string Description { get; internal set; }

		public ItemType Type { get; internal set; }

		internal ItemDescription()
		{
		}

		public override string ToString()
		{
			return "ItemDescription{{Sku={0}, Price={1}, Title={2}, Description={3}, Type={4}}}".Fmt(Sku, Price, Title, Description, Type);
		}
	}
}
