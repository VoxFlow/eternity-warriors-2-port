using UnityEngine;

public class IapOneTimeRecommendPopupController : MonoBehaviour
{
	public UIPanel _panel;

	public UIButton _leftButton;

	public UIButton _rightButton;

	public SpriteText _packNameText;

	public SpriteText _packContentText;

	public SpriteText _descText;

	public SpriteText _timeCountDownText;

	public Transform _iconAnchor;

	private static IapOneTimeRecommendPopupController _instance;

	public static IapOneTimeRecommendPopupController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(IapOneTimeRecommendPopupController)) as IapOneTimeRecommendPopupController;
			}
			return _instance;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Setup(ButtonConfig leftConfig, ButtonConfig rightConfig, StoreData recommendIapStoreData)
	{
		_leftButton.scriptWithMethodToInvoke = leftConfig.script;
		_leftButton.methodToInvoke = leftConfig._method;
		_leftButton.Text = leftConfig._text;
		_rightButton.scriptWithMethodToInvoke = rightConfig.script;
		_rightButton.methodToInvoke = rightConfig._method;
		_rightButton.Text = rightConfig._text;
		_packNameText.Text = LanguageTextManager.GetString(recommendIapStoreData._displayName);
		string format = string.Empty;
		if (recommendIapStoreData.IapCost._hcCount > 0)
		{
			format = LanguageTextManager.GetString("IDS_NAME_GEMS");
		}
		else if (recommendIapStoreData.IapCost._scCount > 0)
		{
			format = LanguageTextManager.GetString("IDS_NAME_COINS");
		}
		int number = recommendIapStoreData.IapCost._hcCount + recommendIapStoreData.IapCost._scCount;
		string splitNumberString = StringUtils.GetSplitNumberString(number);
		_packContentText.Text = string.Format(format, splitNumberString);
		_timeCountDownText.Text = LanguageTextManager.GetString("IDS_LIMIT") + TimeUtils.GetTimeStringForIapCountDown(recommendIapStoreData._justOneTimeRecommendIapDuration);
		_descText.Text = LanguageTextManager.GetString("IDS_RECOMMEND_IAP_POPUP_TIME_LIMIT");
		Transform transform = _iconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
		}
		GameObject gameObject = Object.Instantiate(recommendIapStoreData.StoreIcon) as GameObject;
		gameObject.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
	}

	public void Show()
	{
		_panel.BringIn();
	}

	public void Close()
	{
		_panel.Dismiss();
	}
}
