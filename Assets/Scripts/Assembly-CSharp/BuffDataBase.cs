using UnityEngine;

public class BuffDataBase : ScriptableObject
{
	public PlayerBuffData[] _buffList;

	public PlayerBuffData randomBuffForLoading()
	{
		int num = 0;
		PlayerBuffData[] buffList = _buffList;
		foreach (PlayerBuffData playerBuffData in buffList)
		{
			num += playerBuffData._weight;
		}
		int num2 = Random.Range(0, num);
		PlayerBuffData[] buffList2 = _buffList;
		foreach (PlayerBuffData playerBuffData2 in buffList2)
		{
			if (num2 >= playerBuffData2._weight)
			{
				num2 -= playerBuffData2._weight;
				continue;
			}
			return playerBuffData2;
		}
		return _buffList[0];
	}
}
