using UnityEngine;

public class DragonPopupController : MonoBehaviour
{
	public UIButton _leftButton;

	public UIButton _rightButton;

	public SpriteText _congratulationText;

	public SpriteText _UnlockedText;

	public SpriteText _titleNameText;

	public SpriteText _checkText;

	public HandControl _handControl;

	private HandControl _storeControl;

	public Transform _iconAnchor;

	public UIPanel _panel;

	private static DragonPopupController _instance;

	public static DragonPopupController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Show(ButtonConfig leftButtonConfig, ButtonConfig rightButtonConfig)
	{
		SummaryUIController.Instance.isShowingNewTitleUnlocked = true;
		_storeControl = IGMPadCtrlManager.Instance.CurPadCtrl;
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = _handControl;
		_congratulationText.Text = LanguageTextManager.GetString("IDS_RENOWN_UNLOCK_TITLE");
		_checkText.Text = LanguageTextManager.GetString("IDS_RENOWN_UNLOCK_DESCRIPTION");
		_leftButton.scriptWithMethodToInvoke = leftButtonConfig.script;
		_leftButton.methodToInvoke = leftButtonConfig._method;
		_leftButton.Text = leftButtonConfig._text;
		_rightButton.scriptWithMethodToInvoke = rightButtonConfig.script;
		_rightButton.methodToInvoke = rightButtonConfig._method;
		_rightButton.Text = rightButtonConfig._text;
		DragonTitleData currentTitleData = GameManager.Instance.GetCurrentTitleData();
		_titleNameText.Text = LanguageTextManager.GetString(currentTitleData._name);
		Transform transform = _iconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
		}
		GameObject gameObject = Object.Instantiate(currentTitleData.PicPrefab) as GameObject;
		gameObject.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		_panel.BringIn();
	}

	public void Close()
	{
		SummaryUIController.Instance.isShowingNewTitleUnlocked = false;
		if ((bool)CombatController.Instance)
		{
			CombatController.Instance._buttonInput.igmNowShowing = ButtonInput.IGM.POPUP;
		}
		IGMPadCtrlManager.Instance.CurPadCtrl = _storeControl;
		_panel.Dismiss();
	}
}
