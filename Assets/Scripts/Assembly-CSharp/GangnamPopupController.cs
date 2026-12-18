using UnityEngine;

public class GangnamPopupController : MonoBehaviour
{
	public UIPanel _panel;

	public UIButton _okButton;

	public SpriteText _descText;

	private static GangnamPopupController _instance;

	public static GangnamPopupController Instance
	{
		get
		{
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

	private void Start()
	{
		_okButton.scriptWithMethodToInvoke = this;
		_okButton.methodToInvoke = "OnOkButtonTapped";
		_okButton.Text = LanguageTextManager.GetString("IDS_BUTTON_OK");
		_descText.Text = LanguageTextManager.GetString("IDS_JIANGNAN_STYLE_DESCRIPTION");
	}

	private void Update()
	{
	}

	public void Show()
	{
		HomeUIController.Instance.GangnumIsShown = true;
		AAds.Custom.HideAll();
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Hide();
		}
		_panel.BringIn();
		GameManager.Instance.PlayerProfile.HavePopupGuangnum = true;
	}

	public void Hide()
	{
		_panel.Dismiss();
	}

	public void OnOkButtonTapped()
	{
		HomeUIController.Instance.GangnumIsShown = false;
		if (GWalletHelper.IsDeviceSupported())
		{
		}
		if (AJavaTools.Properties.GetBuildType() == "amazon")
		{
			AAds.Amazon.Show((int)((double)Screen.width / 1.7), 0, 81);
		}
		Hide();
		HomeUIController.Instance.DoGoToStore();
		StoreUIController.Instance.GoToGangnamItem();
	}
}
