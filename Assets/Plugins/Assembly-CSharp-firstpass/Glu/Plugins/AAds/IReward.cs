namespace Glu.Plugins.AAds
{
	public interface IReward
	{
		string Source { get; }

		int Amount { get; }

		string Type { get; }

		void Confirm();
	}
}
