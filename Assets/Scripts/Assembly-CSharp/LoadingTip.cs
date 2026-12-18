using UnityEngine;

public class LoadingTip : MonoBehaviour
{
	public SpriteText _tipTitle;

	public SpriteText _tipText;

	public void SetTip(string title, string text)
	{
		_tipTitle.Text = title;
		_tipText.Text = text;
	}
}
