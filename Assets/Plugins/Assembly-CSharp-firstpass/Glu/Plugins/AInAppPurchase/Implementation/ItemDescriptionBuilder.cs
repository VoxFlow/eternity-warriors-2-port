namespace Glu.Plugins.AInAppPurchase.Implementation
{
	public class ItemDescriptionBuilder
	{
		public string Sku { get; set; }

		public string Price { get; set; }

		public string Title { get; set; }

		public string Description { get; set; }

		public ItemType Type { get; set; }

		public ItemDescription Build()
		{
			Validate();
			ItemDescription itemDescription = new ItemDescription();
			itemDescription.Sku = Sku;
			itemDescription.Price = Price;
			itemDescription.Title = Title;
			itemDescription.Description = Description;
			itemDescription.Type = Type;
			return itemDescription;
		}

		private void Validate()
		{
		}
	}
}
