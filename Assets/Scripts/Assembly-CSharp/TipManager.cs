using UnityEngine;

public class TipManager : MonoBehaviour
{
	public string[] _loadingTips;

	public string GenerateLoadingTip()
	{
		int num = Random.Range(0, _loadingTips.Length);
		return _loadingTips[num];
	}
}
