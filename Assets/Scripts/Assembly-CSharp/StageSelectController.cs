using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif

public class StageSelectController : MonoBehaviour
{
	private const int MAX_TOUCHES = 5;

	public TowerSelectButtonController[] _towerSelectButtonControllers;

	public SpriteText[] _towerNames;

	public SpriteText _tipText;

	public SpriteText _doubleCoinBuffTipText;

	private static StageSelectController _instance;

	public Animation _backToMainAnimation;

	public AnimationClip _backToMainAnimClip;

	public float _backToMainAnimSpeed;

	public SpriteText _totalPlayerOnlineCount;

	public HandControl handCtrl;

	private bool _show;

	private bool _moveBegin;

	public static StageSelectController Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(StageSelectController)) as StageSelectController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		Show(false);
		_tipText.Text = LanguageTextManager.GetString("IDS_SELECT_TOWER");
		_doubleCoinBuffTipText.Text = LanguageTextManager.GetString("IDS_BONUS_DOUBLE_COINS_CHOOSE_TOWER");
		Transform[] componentsInChildren = this.GetComponentsInChildrenU4<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if ((bool)componentsInChildren[i].gameObject && componentsInChildren[i].gameObject.name == "TotalPlayersOnlineText")
			{
				componentsInChildren[i].gameObject.SetActive(false);
				break;
			}
		}
	}

	private void Update()
	{
		if (_show && GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
		{
			_totalPlayerOnlineCount.Text = string.Format(LanguageTextManager.GetString("IDS_PLAYERS_ONLINE"), NetworkManager.Instance.PlayerCountOnline);
		}
	}

	public void HandleMouse()
	{
		if (Input.GetButton("Fire1"))
		{
			Vector2 pos = default(Vector2);
			pos.x = Input.mousePosition.x;
			pos.y = Input.mousePosition.y;
			if (!_moveBegin)
			{
				TouchStarted(pos);
			}
			else
			{
				TouchHandle(pos);
			}
		}
		else if (_moveBegin)
		{
			TouchFinish();
		}
	}

	private void HandleMultiTouch()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.touchCount <= 0)
#else
		if (EW2Touch.touchCount <= 0)
#endif
		{
			return;
		}
		int num = 0;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		for (int i = 0; i < Input.touchCount && i < 5; i++)
#else
		for (int i = 0; i < EW2Touch.touchCount && i < 5; i++)
#endif
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			Touch touch = Input.touches[i];
#else
			Touch touch = EW2Touch.touches[i];
#endif
			num = touch.fingerId;
			if (num < 5)
			{
				if (touch.phase == TouchPhase.Began)
				{
					TouchStarted(touch.position);
				}
				else if (touch.phase == TouchPhase.Moved)
				{
					TouchHandle(touch.position);
				}
				else if (touch.phase == TouchPhase.Stationary)
				{
					TouchFinish();
				}
			}
		}
	}

	public void TouchStarted(Vector2 pos)
	{
		_moveBegin = true;
	}

	public void TouchHandle(Vector2 pos)
	{
	}

	public void TouchFinish()
	{
		_moveBegin = false;
	}

	public void BackToHome()
	{
		HomeUIController.Instance.isShowingStageSelect = false;
		HomeUIController.Instance.isShowingTowerSelect = false;
		TouchFinish();
		Show(false);
		_backToMainAnimation.clip = _backToMainAnimClip;
		AnimationState animationState = _backToMainAnimation[_backToMainAnimClip.name];
		animationState.time = animationState.length;
		animationState.speed = _backToMainAnimSpeed;
		_backToMainAnimation.Play();
		SoundManager.Instance.PlaySoundEffect("ui_button_back");
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.SinglePlay)
		{
			HomeUIController.Instance.GoToHome();
		}
		else if (NetworkManager.Instance._multiConnMode != NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
		{
			IntentionManager.Instance.NetState = IntentionManager.NetworkState.none;
			PluginManager.Instance.trackLevelSelectBack();
			HomeUIController.Instance.GoToHome();
		}
		else
		{
			HomeUIController.Instance.GoToGCLobby();
		}
	}

	public void Show(bool show)
	{
		_show = show;
		if (_show)
		{
			GameManager.Instance.SelectedTowerId = null;
			TowerSelectButtonController[] towerSelectButtonControllers = _towerSelectButtonControllers;
			foreach (TowerSelectButtonController towerSelectButtonController in towerSelectButtonControllers)
			{
				towerSelectButtonController.Show(true);
			}
			SpriteText[] towerNames = _towerNames;
			foreach (SpriteText spriteText in towerNames)
			{
				spriteText.Hide(false);
			}
			if (GameManager.Instance.IsCoinBuffOn)
			{
				_doubleCoinBuffTipText.Hide(false);
			}
			else
			{
				_doubleCoinBuffTipText.Hide(true);
			}
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.PURE_PHOTON_MODE)
			{
				_totalPlayerOnlineCount.Hide(false);
			}
		}
		else
		{
			_totalPlayerOnlineCount.Hide(true);
			TowerSelectButtonController[] towerSelectButtonControllers2 = _towerSelectButtonControllers;
			foreach (TowerSelectButtonController towerSelectButtonController2 in towerSelectButtonControllers2)
			{
				towerSelectButtonController2.Show(false);
			}
			SpriteText[] towerNames2 = _towerNames;
			foreach (SpriteText spriteText2 in towerNames2)
			{
				spriteText2.Hide(true);
			}
		}
	}

	public void RefreshTowerLockStats()
	{
		TowerSelectButtonController[] towerSelectButtonControllers = _towerSelectButtonControllers;
		foreach (TowerSelectButtonController towerSelectButtonController in towerSelectButtonControllers)
		{
			towerSelectButtonController.RefreshLockStats();
		}
	}
}
