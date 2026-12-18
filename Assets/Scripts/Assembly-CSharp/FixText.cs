using UnityEngine;

public class FixText : MonoBehaviour
{
	public SpriteText[] _texts;

	public string[] _ids;

	private void Awake()
	{
		int num = 0;
		SpriteText[] texts = _texts;
		foreach (SpriteText spriteText in texts)
		{
			spriteText.Text = LanguageTextManager.GetString(_ids[num++]);
		}
	}

	private void Start()
	{
		_ids = null;
		_texts = null;
		Object.Destroy(this);
	}

	private void Update()
	{
	}
}
