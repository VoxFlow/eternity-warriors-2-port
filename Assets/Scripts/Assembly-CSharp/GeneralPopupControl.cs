using UnityEngine;

public class GeneralPopupControl : MonoBehaviour
{
	public SpriteText _message;

	public SpriteText _upperMessage;

	public SpriteText _lowerMessage;

	public SpriteText _itemCountText;

	public Transform _itemIconAnchor;

	public UIButton _actionButton;

	public UIButton _leftButton;

	public UIButton _rightButton;

	public UIButton _closeButton;

	public HandControl _handControl;

	public ButtonLink _mid;

	public ButtonLink _confirm;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ConfigPopUp(string message, string buttonText, MonoBehaviour script, string method)
	{
		_message.Text = message;
		_actionButton.Text = buttonText;
		_actionButton.scriptWithMethodToInvoke = script;
		_actionButton.methodToInvoke = method;
		_actionButton.Hide(false);
		_actionButton.controlIsEnabled = true;
		_upperMessage.Text = string.Empty;
		_lowerMessage.Text = string.Empty;
		_itemCountText.Text = string.Empty;
		Transform transform = _itemIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		_handControl.DefaultBtn = _mid;
		_leftButton.Hide(true);
		_leftButton.controlIsEnabled = false;
		_rightButton.Hide(true);
		_rightButton.controlIsEnabled = false;
		_closeButton.Hide(true);
		_rightButton.controlIsEnabled = false;
		_handControl.SetIcon();
	}

	public void ConfigPopUp(string message, ButtonConfig midButtonConfig, ButtonConfig closeButtonConfig)
	{
		_message.Text = message;
		if (_handControl == null)
		{
			Debug.Log(base.gameObject.name);
		}
		_handControl.DefaultBtn = _mid;
		if (midButtonConfig != null)
		{
			_actionButton.Text = midButtonConfig._text;
			_actionButton.scriptWithMethodToInvoke = midButtonConfig.script;
			_actionButton.methodToInvoke = midButtonConfig._method;
			_actionButton.Hide(false);
			_actionButton.controlIsEnabled = true;
		}
		else
		{
			_actionButton.Text = string.Empty;
			_actionButton.Hide(true);
			_actionButton.controlIsEnabled = false;
		}
		_upperMessage.Text = string.Empty;
		_lowerMessage.Text = string.Empty;
		_itemCountText.Text = string.Empty;
		Transform transform = _itemIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		_leftButton.Hide(true);
		_leftButton.controlIsEnabled = false;
		_rightButton.Hide(true);
		_rightButton.controlIsEnabled = false;
		if (closeButtonConfig != null)
		{
			_closeButton.Hide(false);
			_closeButton.controlIsEnabled = true;
			_closeButton.scriptWithMethodToInvoke = closeButtonConfig.script;
			_closeButton.methodToInvoke = closeButtonConfig._method;
		}
		else
		{
			_closeButton.Hide(true);
			_closeButton.controlIsEnabled = false;
		}
		_handControl.SetIcon();
	}

	public void ConfigPopUp(string message)
	{
		_message.Text = message;
		_actionButton.Text = string.Empty;
		_actionButton.Hide(true);
		_actionButton.controlIsEnabled = false;
		_upperMessage.Text = string.Empty;
		_lowerMessage.Text = string.Empty;
		_itemCountText.Text = string.Empty;
		Transform transform = _itemIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		_leftButton.Hide(true);
		_leftButton.controlIsEnabled = false;
		_rightButton.Hide(true);
		_rightButton.controlIsEnabled = false;
		_closeButton.Hide(true);
		_rightButton.controlIsEnabled = false;
		_handControl.SetIcon();
	}

	public void ConfigPopUp(string upperMessage, string midMessage, string lowMessage, string itemCount, GameObject itemIcon, ButtonConfig buttonLeft, ButtonConfig buttonMid, ButtonConfig buttonRight, ButtonConfig closeButton)
	{
		_upperMessage.Text = upperMessage;
		_message.Text = midMessage;
		_lowerMessage.Text = lowMessage;
		_itemCountText.Text = itemCount;
		Transform transform = _itemIconAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		if (null != itemIcon)
		{
			Transform transform2 = itemIcon.transform;
			transform2.name = "icon";
			Glu.EngineCompat.EW2U4Parent.Set(transform2, _itemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			transform2.localPosition = new Vector3(0f, 0f, -1f);
		}
		if (buttonLeft != null)
		{
			SetupButton(_leftButton, buttonLeft);
			_leftButton.controlIsEnabled = true;
			_leftButton.Hide(false);
			Debug.Log(_handControl.ToString() + "  " + _confirm.ToString());
			_handControl.DefaultBtn = _confirm;
		}
		else
		{
			_leftButton.Text = string.Empty;
			_leftButton.controlIsEnabled = false;
			_leftButton.Hide(true);
			_handControl.DefaultBtn = _mid;
		}
		if (buttonMid != null)
		{
			SetupButton(_actionButton, buttonMid);
			_actionButton.controlIsEnabled = true;
			_actionButton.Hide(false);
		}
		else
		{
			_actionButton.Text = string.Empty;
			_actionButton.controlIsEnabled = false;
			_actionButton.Hide(true);
		}
		if (buttonRight != null)
		{
			SetupButton(_rightButton, buttonRight);
			_rightButton.controlIsEnabled = true;
			_rightButton.Hide(false);
		}
		else
		{
			_rightButton.Text = string.Empty;
			_rightButton.controlIsEnabled = false;
			_rightButton.Hide(true);
		}
		if (closeButton != null)
		{
			SetupButton(_closeButton, closeButton);
			_closeButton.controlIsEnabled = true;
			_closeButton.Hide(false);
		}
		else
		{
			_closeButton.Text = string.Empty;
			_closeButton.controlIsEnabled = false;
			_closeButton.Hide(true);
		}
		_handControl.SetIcon();
	}

	private void SetupButton(UIButton button, ButtonConfig config)
	{
		button.Text = config._text;
		button.scriptWithMethodToInvoke = config.script;
		button.methodToInvoke = config._method;
	}

	public void SetMidText(string text)
	{
		_message.Text = text;
	}
}
