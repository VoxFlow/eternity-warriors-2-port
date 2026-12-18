using Glu.Plugins.AAds;
using UnityEngine;

public class AndroidGiftingButton : MonoBehaviour
{
	private Transform parentTransform;

	private UIButton AAdsGiftBtn;

	private static bool bInit;

	private void Awake()
	{
		if (!Gifting.Initialized)
		{
			Gifting.Init();
		}
		Gifting.RewardsReceived += HandleGiftingRewardsReceived;
	}

	private void Start()
	{
		AAdsGiftBtn = GetComponent<UIButton>();
		AAdsGiftBtn.scriptWithMethodToInvoke = this;
		AAdsGiftBtn.methodToInvoke = "GiftingButtonTapped";
		base.gameObject.SetActive(false);
	}

	private void GiftingButtonTapped()
	{
		Gifting.Launch();
	}

	private void OnDestroy()
	{
		Gifting.RewardsReceived -= HandleGiftingRewardsReceived;
	}

	private void HandleGiftingRewardsReceived(object sender, RewardsReceivedEventArgs e)
	{
		if (!e.Successful)
		{
			return;
		}
		foreach (IReward reward in e.Rewards)
		{
			Debug.Log("Amount rewarded: " + reward.Amount);
			Debug.Log("Amount type: " + reward.Type);
			if (reward.Type == "HC")
			{
				GWalletHelper.AddCurrency(reward.Amount, "CREDIT_GIFTING_AWARD", "Gifting award");
			}
			else if (!(reward.Type == "SC"))
			{
			}
		}
	}
}
