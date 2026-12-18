namespace Glu.Plugins.AAds.Implementation
{
	public class InviteReward : IReward
	{
		private IKInvite impl;

		public string Id { get; private set; }

		public string Source { get; private set; }

		public int Amount { get; private set; }

		public string Type { get; private set; }

		public InviteReward(IKInvite impl, string id, string source, int amount, string type)
		{
			this.impl = impl;
			Id = id;
			Amount = amount;
		}

		public void Confirm()
		{
			impl.Confirm(this);
		}

		public override string ToString()
		{
			return string.Format("{0}{{Id={1}, Source={2}, Amount={3}, Type={4}}}", GetType().Name, Id, Source, Amount, Type);
		}
	}
}
