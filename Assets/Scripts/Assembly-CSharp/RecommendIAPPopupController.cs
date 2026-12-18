using UnityEngine;

public class RecommendIAPPopupController : MonoBehaviour
{
	private static RecommendIAPPopupController _instance;

	public UIPanel _panel;

	public UIButton _closeButton;

	public SpriteText _leftItemName;

	public Transform _leftItemIconAnchor;

	public SpriteText _leftItemCount;

	public SpriteText _leftFreeItemCount;

	public UIButton _leftButton;

	public SpriteText _leftPriceText;

	public SpriteText _rightItemName;

	public Transform _rightItemIconAnchor;

	public SpriteText _rightItemCount;

	public SpriteText _rightFreeItemCount;

	public UIButton _rightButton;

	public SpriteText _rightPriceText;

	public HandControl _handControl;

	private HandControl _saveControl;

	public SpriteText _tipMessage;

	public static RecommendIAPPopupController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(RecommendIAPPopupController)) as RecommendIAPPopupController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_instance = this;
	}

	public void Setup(RecommendIAPItem itemLeft, RecommendIAPItem itemRight, string tipMessage)
	{
		_leftItemName.Text = itemLeft._displayName;
		_leftItemCount.Text = itemLeft._itemCount;
		_leftFreeItemCount.Text = itemLeft._freeItemCount;
		_leftButton.scriptWithMethodToInvoke = itemLeft._buttonConfig.script;
		_leftButton.methodToInvoke = itemLeft._buttonConfig._method;
		_leftButton.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
		_leftPriceText.Text = itemLeft._buttonConfig._text;
		Transform transform = _leftItemIconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
		}
		itemLeft._itemIcon.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(itemLeft._itemIcon.transform, _leftItemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		itemLeft._itemIcon.transform.localPosition = new Vector3(0f, 0f, -1f);
		_rightItemName.Text = itemRight._displayName;
		_rightItemCount.Text = itemRight._itemCount;
		_rightFreeItemCount.Text = itemRight._freeItemCount;
		_rightButton.scriptWithMethodToInvoke = itemRight._buttonConfig.script;
		_rightButton.methodToInvoke = itemRight._buttonConfig._method;
		_rightButton.Text = LanguageTextManager.GetString("IDS_BUTTON_BUY");
		_rightPriceText.Text = itemRight._buttonConfig._text;
		Transform transform2 = _rightItemIconAnchor.Find("icon");
		if (null != transform2)
		{
			Object.Destroy(transform2.gameObject);
		}
		itemRight._itemIcon.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(itemRight._itemIcon.transform, _rightItemIconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		itemRight._itemIcon.transform.localPosition = new Vector3(0f, 0f, -1f);
		_tipMessage.Text = tipMessage;
		IntentionManager.Instance.startIapFlow(true);
	}

	private void Start()
	{
		_closeButton.scriptWithMethodToInvoke = this;
		_closeButton.methodToInvoke = "closeButtonTaped";
	}

	private void Update()
	{
	}

	public void Show()
	{
		_saveControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
		_panel.BringIn();
	}

	private void closeButtonTaped()
	{
		IntentionManager.Instance.endIapFlow();
		Hide();
	}

	public void Hide()
	{
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance.isShowingRecommendedIAPPopUp = false;
		}
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = _saveControl;
		_panel.Dismiss();
	}
}
