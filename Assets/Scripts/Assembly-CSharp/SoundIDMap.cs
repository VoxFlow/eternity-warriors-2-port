using UnityEngine;

public class SoundIDMap : ScriptableObject
{
	public AudioClip[] SfxList;

	public AudioClip[] BackgroundList;

	private void OnEnable()
	{
	}

	public AudioClip GetAudioClip(SoundNameID id)
	{
		if (id >= SoundNameID.damage_strong_1 && (int)id < SfxList.Length)
		{
			return SfxList[(int)id];
		}
		return null;
	}
}
