using UnityEngine;

public class FancyHat : Defender
{
	public GameObject _fancyHatEffect;

	private void DisableFancyHatEffect()
	{
		GameManager.Instance.DestoryObject(_fancyHatEffect);
		_fancyHatEffect = null;
	}
}
