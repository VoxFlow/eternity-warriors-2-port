using UnityEngine;

public class FilterItemController : MonoBehaviour
{
	public SpriteText _filterText;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetText(string text)
	{
		_filterText.Text = LanguageTextManager.GetString(text);
	}
}
