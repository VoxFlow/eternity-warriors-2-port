using System;
using System.Collections;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif

public class SceneManager : MonoBehaviour
{
	public enum LoadingIndication
	{
		NONE = 0,
		QUICK_LOAD = 1,
		FULL_LOAD = 2,
		MENU_LOAD = 3
	}

	public enum LoadingMode
	{
		DONT_UNLOAD_CURRENT = 0,
		UNLOAD_CURRENT = 1
	}

	private const int tipGroup_Dodge = 0;

	private const int tipGroup_Buff = 1;

	private const int tipGroup_Text = 2;

	public static SceneManager _instance;

	private string _mainScene;

	private string[] _adictiveScene;

	private AsyncOperation[] _loadStatus;

	private LoadingIndication _loadingIndication;

	private LoadingMode _loadingMode;

	private bool _checkSceneLoaded;

	private bool _isLoadingScene;

	public bool _isMultiplayerLoaded;

	public Material _loadingMaterial;

	public string _loadingSceneName = "emptyScene";

	private GameObject _fullLoadingObject;

	private GameObject _quickLoadingObject;

	private SpriteText _quickLoadingText;

	private GameObject _quickLoadingPictureObject;

	private GameObject _pvpBuffIcon;

	private SpriteText _pvpText;

	private UIProgressBar _quickLoadingBar;

	private GameObject _loadingObjects;

	private GameObject _loadingObjects2;

	[Late]
	public GameObject _loadingPrefab;

	[HideInInspector]
	public string _loadingPrefabId;

	[Late]
	public GameObject _loadingPrefab2;

	[HideInInspector]
	public string _loadingPrefab2Id;

	private int tipGroupIndex;

	private int tipItemIndex;

	private string[] txtTipIds;

	private int _testTipIndex;

	private float TOTAL_TIME = 10f;

	private float _beginTime;

	private int pvpLoadCount;

	public string mainScene
	{
		get
		{
			return _mainScene;
		}
	}

	public AsyncOperation[] LoadStatus
	{
		get
		{
			return _loadStatus;
		}
	}

	public GameObject LoadingPrefab
	{
		get
		{
			if (_loadingPrefab != null)
			{
				return _loadingPrefab;
			}
			_loadingPrefab = AssetId.Resolve(_loadingPrefab, _loadingPrefabId);
			return _loadingPrefab;
		}
	}

	public GameObject LoadingPrefab2
	{
		get
		{
			if (_loadingPrefab2 != null)
			{
				return _loadingPrefab2;
			}
			_loadingPrefab2 = AssetId.Resolve(_loadingPrefab2, _loadingPrefab2Id);
			return _loadingPrefab2;
		}
	}

	private void SetTipIndex()
	{
		ResetTipIndex();
		if (TutorialManager.Instance.IsTutorialPvPFinished)
		{
			if (pvpLoadCount % 5 == 0)
			{
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					tipGroupIndex = 0;
					tipItemIndex = 0;
				}
				else
				{
					tipGroupIndex = 2;
					tipItemIndex = 0;
				}
			}
			else
			{
				tipGroupIndex = 1;
				tipItemIndex = 0;
			}
		}
		else
		{
			tipGroupIndex = 0;
			tipItemIndex = 0;
			TutorialManager.Instance.IsTutorialPvPFinished = true;
			GameManager.Instance.Save();
		}
	}

	private void ResetTipIndex()
	{
		tipGroupIndex = 0;
		tipItemIndex = 0;
	}

	private void Awake()
	{
		_instance = this;
		txtTipIds = new string[1];
		txtTipIds[0] = "IDS_LOADING_POWER_RATING";
	}

	private void DestroyLoadingObject()
	{
		_fullLoadingObject = null;
		_quickLoadingObject = null;
		_quickLoadingText = null;
		_pvpText = null;
		_pvpBuffIcon = null;
		_quickLoadingPictureObject = null;
		_quickLoadingBar = null;
		_loadingMaterial.mainTexture = null;
		if (AppManager.Instance != null && AppManager.Instance.BundlesEnabled)
		{
			_loadingPrefab = null;
			_loadingPrefab2 = null;
		}
		if (_loadingObjects != null)
		{
			UnityEngine.Object.Destroy(_loadingObjects);
			_loadingObjects = null;
		}
		if (_loadingObjects2 != null)
		{
			UnityEngine.Object.Destroy(_loadingObjects2);
			_loadingObjects2 = null;
			_loadingPrefab2 = null;
		}
		Resources.UnloadUnusedAssets();
	}

	public void RandomLoadingTip()
	{
		if (CheatManager._isTestLoadingTip)
		{
			_testTipIndex = 0;
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_pvpText.Text = LanguageTextManager.GetString(GameManager.Instance._buffDataBase._buffList[_testTipIndex]._des);
				_quickLoadingText.Text = string.Empty;
			}
			else
			{
				_quickLoadingText.Text = LanguageTextManager.GetString(GameManager.Instance.LateGameConst.LoadingTips[_testTipIndex]);
				_pvpText.Text = string.Empty;
			}
		}
		else if (NetworkManager.Instance.IsPVPEnabled)
		{
			if (tipGroupIndex == 0)
			{
				_pvpText.Text = string.Empty;
				_quickLoadingText.Text = LanguageTextManager.GetString("IDS_PVPLOADTUTORIAL");
			}
			else if (tipGroupIndex == 1)
			{
				PlayerBuffData playerBuffData = GameManager.Instance._buffDataBase.randomBuffForLoading();
				_quickLoadingText.Text = string.Empty;
				_pvpText.Text = LanguageTextManager.GetString(playerBuffData._des);
				GameObject gameObject = UnityEngine.Object.Instantiate(playerBuffData.PicPrefab) as GameObject;
				gameObject.layer = LayerMask.NameToLayer("Loading");
				Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _pvpBuffIcon.transform); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			else if (tipGroupIndex == 2)
			{
				_pvpText.Text = string.Empty;
				_quickLoadingText.Text = LanguageTextManager.GetString(txtTipIds[tipItemIndex]);
			}
		}
		else
		{
			int max = GameManager.Instance.LateGameConst.LoadingTips.Length;
			int num = UnityEngine.Random.Range(0, max);
			string key = GameManager.Instance.LateGameConst.LoadingTips[num];
			string text = LanguageTextManager.GetString(key);
			_quickLoadingText.Text = text;
			_pvpText.Text = string.Empty;
		}
	}

	public void CreateLoadingObject()
	{
		if (_loadingIndication == LoadingIndication.FULL_LOAD)
		{
			if (_loadingObjects2 == null)
			{
				_loadingObjects2 = UnityEngine.Object.Instantiate(LoadingPrefab2) as GameObject;
				_fullLoadingObject = _loadingObjects2.transform.Find("loadingFull").gameObject;
			}
		}
		else if (_loadingObjects == null)
		{
			_loadingObjects = UnityEngine.Object.Instantiate(LoadingPrefab) as GameObject;
			_quickLoadingObject = _loadingObjects.transform.Find("loadingQuick").gameObject;
			_quickLoadingText = _loadingObjects.transform.Find("loadingQuick/LoadingText").gameObject.GetComponent<SpriteText>();
			_pvpText = _loadingObjects.transform.Find("loadingQuick/pvpText").gameObject.GetComponent<SpriteText>();
			_quickLoadingPictureObject = _loadingObjects.transform.Find("loadingQuick/LoadingPicture").gameObject;
			_pvpBuffIcon = _loadingObjects.transform.Find("loadingQuick/buffIcon").gameObject;
			_quickLoadingBar = _loadingObjects.transform.Find("loadingQuick/ProgressBarBg/ProgressBar").gameObject.GetComponent<UIProgressBar>();
			_quickLoadingBar.Value = 0f;
			RandomLoadingTip();
		}
	}

	private void Start()
	{
	}

	public void GotoScene(LoadingIndication loadingIndication, LoadingMode loadingMode, string mainScene, params string[] adictiveScene)
	{
		SetTipIndex();
		Glu.EngineCompat.EW2LoadingMinTime.Begin(); // CD-046 (L-PLAT-21): the loading screen appears now
		_loadingIndication = loadingIndication;
		CreateLoadingObject();
		_loadingMode = loadingMode;
		_checkSceneLoaded = false;
		_isLoadingScene = false;
		_isMultiplayerLoaded = false;
		_mainScene = mainScene;
		_adictiveScene = (string[])adictiveScene.Clone();
		_loadStatus = new AsyncOperation[_adictiveScene.Length + 1];
		FadeStateChanged();
		GameObject gameObject = GameObject.FindGameObjectWithTag("LoadingCamera");
		if (gameObject != null)
		{
			Camera component = gameObject.GetComponent<Camera>();
			component.clearFlags = CameraClearFlags.Color;
			component.cullingMask = 262144;
		}
	}

	public void Update()
	{
		if (!_checkSceneLoaded)
		{
			return;
		}
		Glu.EngineCompat.EW2LoadingMinTime.Tick(); // CD-046 (L-PLAT-21)
		bool flag = true;
		float num = 0f;
		int num2 = 0;
		AsyncOperation[] loadStatus = _loadStatus;
		foreach (AsyncOperation asyncOperation in loadStatus)
		{
			flag &= asyncOperation.isDone;
			num += asyncOperation.progress;
			num2++;
		}
		if (_loadStatus.Length > 0)
		{
			num /= (float)_loadStatus.Length;
		}
		if (_loadingIndication != LoadingIndication.FULL_LOAD && _quickLoadingBar != null && num >= _quickLoadingBar.Value)
		{
			_quickLoadingBar.Value = num;
		}
		if (!flag)
		{
			return;
		}
		if (_loadingIndication != LoadingIndication.FULL_LOAD && _quickLoadingBar != null)
		{
			_quickLoadingBar.Value = 1f;
		}
		if (CheatManager._isTestLoadingTip && _quickLoadingBar != null)
		{
			_quickLoadingBar.Value = 0f;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.touchCount <= 0 || Input.GetTouch(0).phase != TouchPhase.Ended)
#else
			if (EW2Touch.touchCount <= 0 || EW2Touch.GetTouch(0).phase != TouchPhase.Ended)
#endif
			{
				return;
			}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.GetTouch(0).position.x > (float)(Screen.width / 2))
#else
			if (EW2Touch.GetTouch(0).position.x > (float)(Screen.width / 2))
#endif
			{
				_testTipIndex++;
				if (NetworkManager.Instance.IsPVPEnabled)
				{
					if (_testTipIndex >= GameManager.Instance._buffDataBase._buffList.Length)
					{
						_testTipIndex = 0;
					}
				}
				else if (_testTipIndex >= GameManager.Instance.LateGameConst.LoadingTips.Length)
				{
					_testTipIndex = 0;
				}
			}
			else
			{
				_testTipIndex--;
				if (_testTipIndex < 0)
				{
					if (NetworkManager.Instance.IsPVPEnabled)
					{
						_testTipIndex = GameManager.Instance._buffDataBase._buffList.Length - 1;
					}
					else
					{
						_testTipIndex = GameManager.Instance.LateGameConst.LoadingTips.Length - 1;
					}
				}
			}
			if (NetworkManager.Instance.IsPVPEnabled)
			{
				_pvpText.Text = LanguageTextManager.GetString(GameManager.Instance._buffDataBase._buffList[_testTipIndex]._des);
			}
			else
			{
				_quickLoadingText.Text = LanguageTextManager.GetString(GameManager.Instance.LateGameConst.LoadingTips[_testTipIndex]);
			}
			return;
		}
		if (PGSNetworkManager.UsingPGS)
		{
			if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				if (!_isMultiplayerLoaded)
				{
					return;
				}
				HideAll();
			}
			else
			{
				HideAll();
			}
			_checkSceneLoaded = false;
			_isLoadingScene = false;
			return;
		}
		if (GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay && NetworkManager.Instance.IsMultiplayerEnabled)
		{
			if (!_isMultiplayerLoaded)
			{
				return;
			}
			HideAll();
		}
		else
		{
			HideAll();
		}
		_checkSceneLoaded = false;
		_isLoadingScene = false;
	}

	public bool IsLoadingScene()
	{
		return _isLoadingScene;
	}

	private void EW2_OnLevelWasLoaded(int level) // CD-035: sent by EW2U4LevelLoaded in Unity 4.2.1 order
	{
		if (IsLoadingScene())
		{
			StartCoroutine("LoadNextScene");
		}
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	private IEnumerator LoadNextScene()
	{
		_isLoadingScene = false;
		LoadScene();
		yield return null;
	}

	private IEnumerator CheatLoadingBar()
	{
		_beginTime = Time.realtimeSinceStartup;
		_quickLoadingBar.Value = 0f;
		while (_quickLoadingBar.Value < 1f && _quickLoadingBar != null)
		{
			yield return new EW2U4WaitForSeconds(0.1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
			if (_quickLoadingBar == null)
			{
				break;
			}
			float percent = (Time.realtimeSinceStartup - _beginTime) / TOTAL_TIME;
			if (percent > 1f)
			{
				percent = 1f;
			}
			if (percent > _quickLoadingBar.Value)
			{
				_quickLoadingBar.Value = percent;
			}
		}
	}

	private void FadeStateChanged()
	{
		if (_loadingIndication == LoadingIndication.FULL_LOAD || _quickLoadingBar != null)
		{
		}
		Texture2D mainTexture = null;
		switch (_loadingIndication)
		{
		case LoadingIndication.MENU_LOAD:
			mainTexture = Resources.Load("levelLoading") as Texture2D;
			_loadingMaterial.mainTexture = mainTexture;
			_quickLoadingObject.SetActive(true);
			_quickLoadingBar.Value = 0f;
			_quickLoadingPictureObject.SetActive(false);
			break;
		case LoadingIndication.QUICK_LOAD:
			_quickLoadingObject.SetActive(true);
			_quickLoadingBar.Value = 0f;
			if (GameManager.Instance.IsDragonLevel())
			{
				mainTexture = Resources.Load("dragonLoading") as Texture2D;
				_loadingMaterial.mainTexture = mainTexture;
				_quickLoadingPictureObject.SetActive(true);
			}
			else if (NetworkManager.Instance.IsPVPEnabled)
			{
				if (tipGroupIndex == 0)
				{
					mainTexture = Resources.Load("pvpTutorialLoading") as Texture2D;
				}
				else if (tipGroupIndex == 1)
				{
					mainTexture = Resources.Load("pvpLoading") as Texture2D;
				}
				else if (tipGroupIndex == 2)
				{
					mainTexture = Resources.Load("pvpLoading") as Texture2D;
				}
				pvpLoadCount++;
				_loadingMaterial.mainTexture = mainTexture;
				_quickLoadingPictureObject.SetActive(true);
			}
			else if (GameManager.Instance.IsArenaLevel())
			{
				mainTexture = Resources.Load("arenaLoading") as Texture2D;
				_loadingMaterial.mainTexture = mainTexture;
				_quickLoadingPictureObject.SetActive(true);
			}
			else
			{
				mainTexture = Resources.Load("levelLoading") as Texture2D;
				_loadingMaterial.mainTexture = mainTexture;
				_quickLoadingPictureObject.SetActive(true);
			}
			break;
		case LoadingIndication.FULL_LOAD:
			_fullLoadingObject.SetActive(true);
			break;
		}
		switch (_loadingMode)
		{
		case LoadingMode.DONT_UNLOAD_CURRENT:
			LoadScene();
			break;
		case LoadingMode.UNLOAD_CURRENT:
			_isLoadingScene = true;
			UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_loadingSceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
			break;
		}
	}

	private void LoadScene()
	{
		int num = 0;
		AsyncOperation asyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_mainScene, UnityEngine.SceneManagement.LoadSceneMode.Single);
		Glu.EngineCompat.EW2LoadingMinTime.Hold(asyncOperation); // CD-046 (L-PLAT-21): the level starts after the phone-like minimum
		if (asyncOperation != null)
		{
			_loadStatus[num++] = asyncOperation;
			string[] adictiveScene = _adictiveScene;
			foreach (string levelName in adictiveScene)
			{
				_loadStatus[num++] = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName, UnityEngine.SceneManagement.LoadSceneMode.Additive);
			}
		}
		_checkSceneLoaded = true;
	}

	private IEnumerator HandleLoadingCamera(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		GameObject loadingCamera = GameObject.FindGameObjectWithTag("LoadingCamera");
		if (loadingCamera != null)
		{
			Camera camera = loadingCamera.GetComponent<Camera>();
			camera.clearFlags = CameraClearFlags.Nothing;
			camera.cullingMask = 0;
		}
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		DestroyLoadingObject();
	}

	public void HideAll()
	{
		DoHide();
	}

	public void DoHide()
	{
		StartCoroutine(HandleLoadingCamera(0.1f));
	}
}
