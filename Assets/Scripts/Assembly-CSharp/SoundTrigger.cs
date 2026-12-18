using UnityEngine;

[AddComponentMenu("Trigger/SoundTrigger")]
public class SoundTrigger : MonoBehaviour
{
	private bool enable;

	public string _clipName = "battle";

	private void Awake()
	{
		enable = true;
	}

	public void OnTriggerEnter(Collider other)
	{
		if (enable && other.gameObject.tag.Equals("Player"))
		{
			enable = false;
			if (SoundManager.Instance != null)
			{
				SoundManager.Instance.PlayBGM(_clipName, 2f);
			}
		}
	}
}
