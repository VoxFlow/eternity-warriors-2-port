using UnityEngine;

public class TopViewInfo : MonoBehaviour
{
	public Bounds bound;

	public Texture topView;

	public static TopViewInfo Inst;

	private void Awake()
	{
		Inst = this;
		base.enabled = false;
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
