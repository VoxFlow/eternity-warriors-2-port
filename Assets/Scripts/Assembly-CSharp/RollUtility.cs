using UnityEngine;

public class RollUtility
{
	public static RollData GetRollResult(RollData[] dataList)
	{
		if (dataList == null || dataList.Length == 0)
		{
			return null;
		}
		RollData result = null;
		int num = 0;
		foreach (RollData rollData in dataList)
		{
			num += rollData._weight;
		}
		int num2 = Random.Range(1, num);
		int num3 = 0;
		foreach (RollData rollData2 in dataList)
		{
			num3 += rollData2._weight;
			if (num3 >= num2)
			{
				result = rollData2;
				break;
			}
		}
		return result;
	}

	public static int GetRollResult(int[] rollList)
	{
		if (rollList.Length == 1)
		{
			return 0;
		}
		int num = 0;
		foreach (int num2 in rollList)
		{
			num += num2;
		}
		int num3 = Random.Range(1, num);
		int num4 = 0;
		int num5 = rollList.Length;
		int num6 = 0;
		for (num6 = 0; num6 < num5; num6++)
		{
			num4 += rollList[num6];
			if (num4 >= num3)
			{
				break;
			}
		}
		return num6;
	}

	public static bool IsHit(float hitRate)
	{
		bool result = false;
		int num = (int)(hitRate * 10000f);
		int num2 = Random.Range(1, 10000);
		if (num2 <= num)
		{
			result = true;
		}
		return result;
	}
}
