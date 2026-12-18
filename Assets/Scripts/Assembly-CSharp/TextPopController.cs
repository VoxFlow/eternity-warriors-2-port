using UnityEngine;

public class TextPopController : MonoBehaviour
{
	public string _content;

	public SpriteText _text;

	private UIPanelBase _panel;

	private void Start()
	{
		if (_content != null)
		{
			_text.Text = _content;
		}
		_panel = GetComponent<UIPanelBase>();
	}

	private void AfterPop(UIPanelBase panel, EZTransition transition)
	{
		panel.Dismiss();
	}

	public void BringIn()
	{
		if (null != _panel)
		{
			_panel.AddTempTransitionDelegate(AfterPop);
		}
		_panel.BringIn();
	}
}
