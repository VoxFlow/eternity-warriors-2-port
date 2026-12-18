using UnityEngine;

public class HcScPopupController : MonoBehaviour
{
	public SpriteText _text;

	public UIPanelBase _panel;

	private void Start()
	{
	}

	public void setMessage(string message)
	{
		_text.Text = message;
		if (_panel != null)
		{
			_panel.AddTempTransitionDelegate(DestroyAfterPop);
			_panel.BringIn();
		}
	}

	private void DestroyAfterPop(UIPanelBase panel, EZTransition transition)
	{
		if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
		{
			GameObjectPool.Instance.Release(base.gameObject);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
