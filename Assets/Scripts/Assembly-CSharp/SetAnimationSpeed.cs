using UnityEngine;

public class SetAnimationSpeed : MonoBehaviour
{
	public Animation _src;

	public float _aniSpeed;

	private void Awake()
	{
		if (!(_src != null))
		{
			return;
		}
		foreach (AnimationState item in _src)
		{
			item.speed = _aniSpeed;
		}
	}
}
