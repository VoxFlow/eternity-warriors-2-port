using UnityEngine;

public class HomeStatesBarController : MonoBehaviour
{
	private int _scCount;

	private int _elementCount;

	public SpriteText _textScCount;

	public SpriteText _textElementCount;

	public SpriteText _playerLevel;

	public UIButton _buyScButton;

	public UIButton _buyHcButton;

	public UIButton _buyScButton_ap;

	public UIButton _buyHcButton_ap;

	private bool _isLockRefresh;

	private static HomeStatesBarController _instance;

	public static HomeStatesBarController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(HomeStatesBarController)) as HomeStatesBarController;
			}
			return _instance;
		}
	}

	public bool IsLockRefresh
	{
		get
		{
			return _isLockRefresh;
		}
		set
		{
			_scCount = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
			_elementCount = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
			RefreshElement();
			RefreshSc();
			_isLockRefresh = value;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void DisableBuyButton()
	{
		_buyScButton.controlIsEnabled = false;
		_buyHcButton.controlIsEnabled = false;
		if (_buyScButton_ap != null)
		{
			_buyScButton_ap.controlIsEnabled = false;
		}
		if (_buyHcButton_ap != null)
		{
			_buyHcButton_ap.controlIsEnabled = false;
		}
	}

	public void EnableBuyButton()
	{
		_buyScButton.controlIsEnabled = true;
		_buyHcButton.controlIsEnabled = true;
		if (_buyScButton_ap != null)
		{
			_buyScButton_ap.controlIsEnabled = true;
		}
		if (_buyHcButton_ap != null)
		{
			_buyHcButton_ap.controlIsEnabled = true;
		}
	}

	private void Start()
	{
		if (TutorialManager.Instance.IsTutorialUI || TutorialManager.Instance.IsTutorialSkill || NetworkManager.Instance.IsMultiplayerEnabled)
		{
			DisableBuyButton();
		}
		else
		{
			EnableBuyButton();
		}
		if (null != GameManager.Instance)
		{
			_scCount = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
			_elementCount = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
		}
		Refresh();
		SetupButtons();
	}

	private void Update()
	{
		if (null != GameManager.Instance)
		{
			if (!_isLockRefresh && _scCount != GameManager.Instance.PlayerProfile.CurrentSoftCurrency)
			{
				_scCount = GameManager.Instance.PlayerProfile.CurrentSoftCurrency;
				RefreshSc();
			}
			if (!_isLockRefresh && _elementCount != GameManager.Instance.PlayerProfile.CurrentHardCurrency)
			{
				_elementCount = GameManager.Instance.PlayerProfile.CurrentHardCurrency;
				RefreshElement();
			}
		}
	}

	private void SetupButtons()
	{
		if (null != _buyHcButton)
		{
			_buyHcButton.scriptWithMethodToInvoke = this;
			_buyHcButton.methodToInvoke = "BuyHc";
		}
		if (null != _buyScButton)
		{
			_buyScButton.scriptWithMethodToInvoke = this;
			_buyScButton.methodToInvoke = "BuySc";
		}
		if (null != _buyHcButton_ap)
		{
			_buyHcButton_ap.scriptWithMethodToInvoke = this;
			_buyHcButton_ap.methodToInvoke = "BuyHc";
		}
		if (null != _buyScButton_ap)
		{
			_buyScButton_ap.scriptWithMethodToInvoke = this;
			_buyScButton_ap.methodToInvoke = "BuySc";
		}
	}

	private void BuyHc()
	{
		if (!PluginManager.Instance.IsTapJoyOpen())
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (EquipmentUpgradeController.Instance != null)
			{
				EquipmentUpgradeController.Instance.FinishTutorialUpgradeFail();
			}
			if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				CombatController.Instance.Pause();
				IAPManager.Instance.ShowIapPurchaseConfirmHc();
			}
			else
			{
				HomeUIController.Instance.DoGoToStore();
				StoreUIController.Instance.GoToHc();
			}
		}
	}

	private void BuySc()
	{
		if (!PluginManager.Instance.IsTapJoyOpen())
		{
			SoundManager.Instance.PlaySoundEffect("ui_button_normal01");
			if (EquipmentUpgradeController.Instance != null)
			{
				EquipmentUpgradeController.Instance.FinishTutorialUpgradeFail();
			}
			if (GameManager.Instance.CurrentState == GameManager.State.COMBAT)
			{
				CombatController.Instance.Pause();
				IAPManager.Instance.ShowIapPurchaseConfirmSc();
			}
			else
			{
				HomeUIController.Instance.DoGoToStore();
				StoreUIController.Instance.GoToSc();
			}
		}
	}

	private void Refresh()
	{
		if (!_isLockRefresh)
		{
			RefreshSc();
			RefreshElement();
			RefreshLevel();
		}
	}

	private void RefreshLevel()
	{
		if (null != _playerLevel)
		{
			string format = LanguageTextManager.GetString("IDS_LEVEL");
			_playerLevel.Text = string.Format(format, GameManager.Instance.PlayerProfile.CurrentLevel);
		}
	}

	public void RefreshSc()
	{
		_textScCount.Text = StringUtils.GetSplitNumberString(_scCount);
	}

	private void RefreshElement()
	{
		_textElementCount.Text = StringUtils.GetSplitNumberString(_elementCount);
	}

	public void Show(bool show)
	{
		base.gameObject.SetActive(show);
	}
}
