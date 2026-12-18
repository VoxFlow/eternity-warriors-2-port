using UnityEngine;

public class AniClip : MonoBehaviour
{
	public AniInfo[] _aniInfo;

	private void Awake()
	{
		Animation component = GetComponent<Animation>();
		if (component != null)
		{
			for (int i = 0; i < _aniInfo.Length; i++)
			{
				component[_aniInfo[i].Name].speed = _aniInfo[i]._maxSpeed;
				_aniInfo[i]._beInitiative = true;
			}
		}
	}

	public void RefreshAniInfo(Animation aniSrc)
	{
		for (int i = 0; i < _aniInfo.Length; i++)
		{
			aniSrc[_aniInfo[i].Name].speed = _aniInfo[i]._maxSpeed;
			_aniInfo[i]._beInitiative = true;
		}
	}
}
