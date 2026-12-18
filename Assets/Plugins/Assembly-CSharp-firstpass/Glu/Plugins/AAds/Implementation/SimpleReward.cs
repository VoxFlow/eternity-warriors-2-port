namespace Glu.Plugins.AAds.Implementation
{
	public class SimpleReward : IReward
	{
		public string Source { get; private set; }

		public int Amount { get; private set; }

		public string Type { get; private set; }

		public SimpleReward(string source, int amount, string type)
		{
			Source = source;
			Amount = amount;
			Type = type;
		}

		public void Confirm()
		{
		}

		public override string ToString()
		{
			return string.Format("{0}{{Source={1}, Amount={2}, Type={3}}}", GetType().Name, Source, Amount, Type);
		}
	}
}
