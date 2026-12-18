using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	internal class MobileAppTrackingRevenueTracker
	{
		private Logger log;

		private IMobileAppTracking mat;

		private Regex priceRe;

		public MobileAppTrackingRevenueTracker(IMobileAppTracking mat)
		{
			log = new Logger(GetType().FullName);
			this.mat = mat;
			priceRe = new Regex("(?<int>\\d+)((\\.|,)(?<exp>\\d+))?");
		}

		public void TrackRevenue(Receipt receipt)
		{
			log.D("TrackRevenue(sku={0})", receipt.Sku);
			IList<ItemDescription> items = AInAppPurchase.GetItems();
			ItemDescription itemDescription = items.FirstOrDefault((ItemDescription i) => i.Sku == receipt.Sku);
			if (itemDescription != null)
			{
				TrackRevenue(receipt, itemDescription);
			}
			else if (AInAppPurchase.IsSupported(StoreCapability.QueryStoreItems))
			{
				TrackRevenueGetPriceFromServer(receipt);
			}
		}

		private void TrackRevenueGetPriceFromServer(Receipt receipt)
		{
			EventHandler<StoreItemsReceivedEventArgs> handler = null;
			handler = delegate(object sender, StoreItemsReceivedEventArgs e)
			{
				if (e.Status != ResponseStatus.Successful)
				{
					log.W("TrackRevenueCallback (status={0}) -> price={1}", e.Status, 0f);
					AInAppPurchase.StoreItemsReceived -= handler;
				}
				else
				{
					IList<ItemDescription> items = e.Items;
					if (items == null || items.Count != 1 || items[0].Sku != receipt.Sku)
					{
						log.D("TrackRevenueCallback: SKU {0} is not found, skipping", receipt.Sku);
					}
					else
					{
						AInAppPurchase.StoreItemsReceived -= handler;
						TrackRevenue(receipt, items[0]);
					}
				}
			};
			AInAppPurchase.StoreItemsReceived += handler;
			AInAppPurchase.QueryStoreItems(new string[1] { receipt.Sku });
		}

		private void TrackRevenue(Receipt receipt, ItemDescription item)
		{
			string price = item.Price;
			double res;
			if (TryParsePrice(price, out res))
			{
				if (receipt.Data.IsEmpty() || receipt.Signature.IsEmpty())
				{
					mat.TrackRevenue("iap_purchased", res, null);
				}
				else
				{
					mat.TrackPurchase("iap_purchased", res, null, receipt.Data, receipt.Signature);
				}
			}
		}

		private bool TryParsePrice(string price, out double res)
		{
			Match match = priceRe.Match(price);
			if (!match.Success)
			{
				res = 0.0;
				return false;
			}
			string s = "{0}.{1}".Fmt(match.Groups["int"].Value, match.Groups["exp"].Value);
			return double.TryParse(s, out res);
		}
	}
}
