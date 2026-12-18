using UnityEngine;

public class PvPDataList : ScriptableObject
{
	public PvPData[] _levels;

	public MatchCondition[] _matchConditionPractice;

	public MatchCondition[] _matchConditionTournament;

	public int _powerRecoverTime;

	public int _maxPower;

	public int _powerRecoverCost;

	public int _dailyTimes;

	public int _dailyReward;

	public int[] _pvpTimes;

	public int[] _pvpTimeRewards;

	public PvPRewardData[] _rewardData;

	public PvPWinningStreakData[] _pvpWinningSteakData;
}
