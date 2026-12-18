using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
	public TutorialDataLevel _tutorialDataLevel;

	public TutorialDataGame _tutorialDataGame;

	public TutorialDataUI _tutorialDataUI;

	public TutorialTip _tutorialTip;

	private string _curTutoriaUIId = string.Empty;

	private bool _isTutorialUpgradeFail;

	private static bool _isTutorialUpgradeFailFinish = false;

	private bool _isTutorialBlock;

	private static bool _isTutorialBlockFinish = false;

	private static bool _isTutorialAPFinished = false;

	private static bool _isTutorialPvPFinished = false;

	private bool _isTutorialSkill;

	private static bool _isTutorialSkillFinish = false;

	private bool _isTutorialUI;

	private static bool _isTutorialUIFinish = false;

	private static bool _isTutorialLevelFinish = false;

	private bool _isTutorialLevel;

	private bool _enable = true;

	private GameObject _textObject;

	private SpriteText _spriteText;

	private GameObject _uiObject;

	private bool _start;

	private int _totalKill;

	private static TutorialManager _instance = null;

	private static Dictionary<string, TutorialGameSave> _tutorialGameSave = new Dictionary<string, TutorialGameSave>();

	private TutorialGame _currentTutorialGame;

	private int _playerDieTimes;

	public Action OnEventDestroyChest;

	public Action OnEventPickMoney;

	public Action OnEventPickWeapon;

	public Action<int> OnEventTrigger;

	public Action<int> OnEventPressButton;

	public string CurTutorialUIId
	{
		get
		{
			return _curTutoriaUIId;
		}
	}

	public bool IsTutorialUpgradeFail
	{
		get
		{
			return _isTutorialUpgradeFail;
		}
		set
		{
			_isTutorialUpgradeFail = value;
		}
	}

	public bool IsTutorialUpgradeFailFinish
	{
		get
		{
			return _isTutorialUpgradeFailFinish;
		}
		set
		{
			_isTutorialUpgradeFailFinish = value;
		}
	}

	public bool IsTutorialBlock
	{
		get
		{
			return _isTutorialBlock;
		}
		set
		{
			_isTutorialBlock = value;
		}
	}

	public bool IsTutorialBlockFinish
	{
		get
		{
			return _isTutorialBlockFinish;
		}
		set
		{
			_isTutorialBlockFinish = value;
		}
	}

	public bool IsTutorialAPFinished
	{
		get
		{
			return _isTutorialAPFinished;
		}
		set
		{
			_isTutorialAPFinished = value;
		}
	}

	public bool IsTutorialPvPFinished
	{
		get
		{
			return _isTutorialPvPFinished;
		}
		set
		{
			_isTutorialPvPFinished = value;
		}
	}

	public bool IsTutorialSkill
	{
		get
		{
			return _isTutorialSkill;
		}
		set
		{
			_isTutorialSkill = value;
		}
	}

	public bool IsTutorialSkillFinish
	{
		get
		{
			return _isTutorialSkillFinish;
		}
		set
		{
			_isTutorialSkillFinish = value;
		}
	}

	public bool IsTutorialUI
	{
		get
		{
			if (_isTutorialUIFinish)
			{
				_isTutorialUI = false;
			}
			return _isTutorialUI;
		}
		set
		{
			_isTutorialUI = value;
		}
	}

	public bool IsTutorialUIFInish
	{
		get
		{
			return _isTutorialUIFinish;
		}
		set
		{
			_isTutorialUIFinish = value;
		}
	}

	public bool IsTutorialLevelFinish
	{
		get
		{
			return _isTutorialLevelFinish;
		}
		set
		{
			_isTutorialLevelFinish = value;
		}
	}

	public bool IsTutorialLevel
	{
		get
		{
			return _isTutorialLevel;
		}
		set
		{
			_isTutorialLevel = value;
		}
	}

	public int TotalKill
	{
		get
		{
			return _totalKill;
		}
	}

	public static TutorialManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(TutorialManager)) as TutorialManager;
			}
			return _instance;
		}
	}

	public void Awake()
	{
		_instance = this;
		EW2U4DontDestroy.Apply(this);
	}

	public void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		ResetTutorialLevel();
	}

	private void ResetTutorialLevel()
	{
		_totalKill = 0;
		Tutorial[] tutorials = _tutorialDataLevel.Tutorials;
		foreach (Tutorial tutorial in tutorials)
		{
			if (tutorial._enable)
			{
				tutorial.Reset();
			}
		}
	}

	public void BeginTutorial()
	{
		if (!_enable)
		{
			return;
		}
		_start = true;
		if (_isTutorialLevel)
		{
			Tutorial[] tutorials = _tutorialDataLevel.Tutorials;
			foreach (Tutorial tutorial in tutorials)
			{
				if (tutorial._enable && !tutorial.Finish)
				{
					tutorial.BeginEnterCheck();
				}
			}
		}
		else
		{
			_currentTutorialGame = null;
			_playerDieTimes = 0;
		}
	}

	public void OnPlayerDie()
	{
		if (_isTutorialLevel || _currentTutorialGame != null || _playerDieTimes > 0)
		{
			return;
		}
		_playerDieTimes++;
		TutorialGame[] tutorials = _tutorialDataGame._tutorials;
		foreach (TutorialGame tutorialGame in tutorials)
		{
			if (!tutorialGame._enable || tutorialGame._type != TutorialGameType.revive)
			{
				continue;
			}
			TutorialGameSave tutorialGameSave = GetTutorialGameSave(tutorialGame._id);
			if (tutorialGameSave != null)
			{
				if (!tutorialGameSave._finish)
				{
					EnterTutorialGame(tutorialGame, tutorialGameSave);
				}
			}
			else
			{
				EnterTutorialGame(tutorialGame, tutorialGameSave);
			}
			break;
		}
	}

	public TutorialGameSave GetTutorialGameSave(string id)
	{
		if (_tutorialGameSave.ContainsKey(id))
		{
			return _tutorialGameSave[id];
		}
		return null;
	}

	public void EnterTutorialGame(TutorialGame tutorialGame, TutorialGameSave gameSave)
	{
		if (gameSave == null)
		{
			gameSave = new TutorialGameSave();
			gameSave._finish = false;
			gameSave._times = 1;
		}
		else
		{
			gameSave._times++;
		}
		if (gameSave._times >= tutorialGame._maxTimes)
		{
			gameSave._finish = true;
		}
		_tutorialGameSave[tutorialGame._id] = gameSave;
		_currentTutorialGame = tutorialGame;
		ShowTutorialGame(tutorialGame);
	}

	public void OnReviveButton(bool revive)
	{
		if (!_isTutorialLevel && _currentTutorialGame != null && _currentTutorialGame._type == TutorialGameType.revive)
		{
			StartCoroutine(HideTutorialGame(0f));
			if (revive)
			{
				_tutorialGameSave[_currentTutorialGame._id]._finish = true;
			}
		}
	}

	public void OnDestroyChest()
	{
		if (OnEventDestroyChest != null)
		{
			OnEventDestroyChest();
		}
	}

	public void OnPickupMoeny()
	{
		if (OnEventPickMoney != null)
		{
			OnEventPickMoney();
		}
	}

	public void OnPickupWeapon()
	{
		if (OnEventPickWeapon != null)
		{
			OnEventPickWeapon();
		}
	}

	public void OnTrigger(int id)
	{
		if (OnEventTrigger != null)
		{
			OnEventTrigger(id);
			if (id >= 3)
			{
				OnEventPickMoney = null;
			}
		}
	}

	public void OnKillEnemy()
	{
		_totalKill++;
	}

	public static void HandleTrigger(Collider me, Collider other, int triggerId, TRIGGER_STATE state)
	{
		_instance.OnTrigger(triggerId);
	}

	public void OnPressButton(int id)
	{
		if (!_isTutorialLevel && id == 3 && _currentTutorialGame != null && _currentTutorialGame._type == TutorialGameType.hp)
		{
			StartCoroutine(HideTutorialGame(0f));
			_tutorialGameSave[_currentTutorialGame._id]._finish = true;
		}
		if (OnEventPressButton != null)
		{
			OnEventPressButton(id);
		}
	}

	private void Update()
	{
		if (!_enable || !_start || !_isTutorialLevel || GameManager.Instance.CurrentState != GameManager.State.COMBAT)
		{
			return;
		}
		Tutorial[] tutorials = _tutorialDataLevel.Tutorials;
		foreach (Tutorial tutorial in tutorials)
		{
			if (tutorial._enable && !tutorial.Finish)
			{
				tutorial.Update();
			}
		}
	}

	public bool IsFinish(string id)
	{
		Tutorial[] tutorials = _tutorialDataLevel.Tutorials;
		foreach (Tutorial tutorial in tutorials)
		{
			if (tutorial._enable && tutorial._id.Equals(id))
			{
				return tutorial.Finish;
			}
		}
		return false;
	}

	public void EnterTutorialLevel(Tutorial tutorial)
	{
		DoActions(tutorial._enterActions);
	}

	public void ExitTutorialLevel(Tutorial tutorial)
	{
		PluginManager.Instance.trackTutorial(tutorial._id, false);
		DoActions(tutorial._exitActions);
	}

	public void DoActions(TutorialAction[] _actions)
	{
		foreach (TutorialAction tutorialAction in _actions)
		{
			if (tutorialAction._type == ActionType.hud)
			{
				SetHudState(tutorialAction._hud);
			}
			else if (tutorialAction._type == ActionType.show_text)
			{
				if (GamePadManager.Instance.GamePadEnabled && tutorialAction._strIdGamepad != "NA" && tutorialAction._strIdGamepad != string.Empty)
				{
					MessageController.Instance.AddMessage(LanguageTextManager.GetString(tutorialAction._strIdGamepad), tutorialAction._time);
				}
				else
				{
					MessageController.Instance.AddMessage(LanguageTextManager.GetString(tutorialAction._strId), tutorialAction._time);
				}
			}
			else if (tutorialAction._type == ActionType.show_ui)
			{
				ShowTutorialLevel(tutorialAction._uiPrefab, tutorialAction._time);
			}
			else if (tutorialAction._type == ActionType.destroy_text)
			{
				if (GamePadManager.Instance.GamePadEnabled && tutorialAction._strIdGamepad != "NA" && tutorialAction._strIdGamepad != string.Empty)
				{
					MessageController.Instance.RemoveMessage(LanguageTextManager.GetString(tutorialAction._strIdGamepad));
				}
				else
				{
					MessageController.Instance.RemoveMessage(LanguageTextManager.GetString(tutorialAction._strId));
				}
			}
			else if (tutorialAction._type == ActionType.destroy_ui)
			{
				StartCoroutine(HideTutorialLevel(tutorialAction._time));
			}
			else if (tutorialAction._type == ActionType.show_move)
			{
				CombatController.Instance._joyStick.TutorialShow();
			}
			else if (tutorialAction._type == ActionType.hide_move)
			{
				CombatController.Instance._joyStick.TutourialHide();
			}
			else if (tutorialAction._type == ActionType.show_skill1)
			{
				CombatController.Instance._buttonInput.PlayParticle(ButtonInput.BUTTONID.SKILL1);
			}
			else if (tutorialAction._type == ActionType.destroy_skill1)
			{
				CombatController.Instance._buttonInput.StopPartilce();
			}
			else if (tutorialAction._type == ActionType.show_attack)
			{
				CombatController.Instance._buttonInput.PlayParticle(ButtonInput.BUTTONID.ATTACK);
			}
			else if (tutorialAction._type == ActionType.destroy_attack)
			{
				CombatController.Instance._buttonInput.StopPartilce();
			}
		}
	}

	private void SetHudState(HudState hudState)
	{
		if (CombatController.Instance != null)
		{
			CombatController.Instance.SetHudState(hudState);
		}
	}

	private void ShowTutorialLevel(GameObject uiPrefab, float time)
	{
		if (uiPrefab != null)
		{
			_uiObject = UnityEngine.Object.Instantiate(uiPrefab) as GameObject;
			if (time > 0f)
			{
				StartCoroutine(HideTutorialLevel(time));
			}
		}
	}

	private IEnumerator HideTutorialLevel(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if ((bool)_uiObject)
		{
			UnityEngine.Object.Destroy(_uiObject);
		}
	}

	public void FinishTutorialLevel(float time)
	{
		StartCoroutine(HideTutorialLevel(time));
		OnEventDestroyChest = null;
		OnEventPickMoney = null;
		OnEventPickWeapon = null;
		OnEventTrigger = null;
		OnEventPressButton = null;
	}

	private void ShowTutorialGame(TutorialGame tutorialGame)
	{
		if (tutorialGame._strId != null && !tutorialGame._strId.Equals(string.Empty))
		{
			MessageController.Instance.AddMessage(LanguageTextManager.GetString(tutorialGame._strId), tutorialGame._time);
		}
		if (tutorialGame._uiPrefab != null)
		{
			_uiObject = UnityEngine.Object.Instantiate(tutorialGame._uiPrefab) as GameObject;
		}
		if (tutorialGame._time > 0f)
		{
			StartCoroutine(HideTutorialGame(tutorialGame._time));
		}
	}

	private IEnumerator HideTutorialGame(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if ((bool)_uiObject)
		{
			UnityEngine.Object.Destroy(_uiObject);
		}
		_currentTutorialGame = null;
	}

	public void EnterTutorialUI(string id)
	{
		if (!_enable || (_isTutorialUIFinish && _isTutorialSkillFinish && _isTutorialUpgradeFailFinish))
		{
			return;
		}
		TutorialUI[] tutorials = _tutorialDataUI.Tutorials;
		foreach (TutorialUI tutorialUI in tutorials)
		{
			if (tutorialUI._id.Equals(id))
			{
				EnterTurorialUIAction(tutorialUI);
			}
		}
	}

	public void ExitTutorialUI(string id)
	{
		if (!_enable || (_isTutorialUIFinish && _isTutorialSkillFinish && _isTutorialUpgradeFailFinish))
		{
			return;
		}
		switch (id)
		{
		default:
			PluginManager.Instance.trackTutorial(id, true);
			break;
		case "skill_10":
		case "skill_20":
		case "upgradeFail_10":
		case "upgradeFail_20":
			break;
		}
		TutorialUI[] tutorials = _tutorialDataUI.Tutorials;
		foreach (TutorialUI tutorialUI in tutorials)
		{
			if (tutorialUI._id.Equals(id))
			{
				ExitTurorialUIAction(tutorialUI);
			}
		}
	}

	private void EnterTurorialUIAction(TutorialUI tutorialUI)
	{
		_curTutoriaUIId = tutorialUI._id;
		StartCoroutine(ShowTutorialUI(tutorialUI, 0.1f));
	}

	private void ExitTurorialUIAction(TutorialUI tutorialUI)
	{
		StartCoroutine(HideTutorialUI(0f));
	}

	private IEnumerator ShowTutorialUI(TutorialUI tutorialUI, float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (_textObject != null)
		{
			UnityEngine.Object.Destroy(_textObject);
		}
		if (_uiObject != null)
		{
			UnityEngine.Object.Destroy(_uiObject);
		}
		if (tutorialUI._textPrefab != null)
		{
			_textObject = UnityEngine.Object.Instantiate(tutorialUI._textPrefab) as GameObject;
		}
		if (_textObject != null)
		{
			_spriteText = _textObject.GetComponentInChildrenU4<SpriteText>();
		}
		if (_spriteText != null)
		{
			if (GamePadManager.Instance.GamePadEnabled && tutorialUI._strIdGamepad != string.Empty)
			{
				_spriteText.Text = LanguageTextManager.GetString(tutorialUI._strIdGamepad);
			}
			else
			{
				_spriteText.Text = LanguageTextManager.GetString(tutorialUI._strId);
			}
		}
		if (tutorialUI._uiPrefab != null)
		{
			_uiObject = UnityEngine.Object.Instantiate(tutorialUI._uiPrefab) as GameObject;
		}
	}

	private IEnumerator HideTutorialUI(float time)
	{
		yield return new EW2U4WaitForSeconds(time); // CD-041: Unity 4.2.1 WaitForSeconds frame
		if (_textObject != null)
		{
			UnityEngine.Object.Destroy(_textObject);
		}
		if (_uiObject != null)
		{
			UnityEngine.Object.Destroy(_uiObject);
		}
	}

	public void FinishTutorialUI()
	{
		StartCoroutine(HideTutorialUI(0.2f));
	}

	public static void CheatFinishTutorial()
	{
		_isTutorialLevelFinish = true;
		_isTutorialUIFinish = true;
		_isTutorialSkillFinish = true;
		_isTutorialUpgradeFailFinish = true;
		_isTutorialBlockFinish = true;
		_isTutorialAPFinished = true;
		Instance.IsTutorialUI = false;
		Instance.IsTutorialBlock = false;
		Instance.IsTutorialLevel = false;
		Instance.IsTutorialSkill = false;
		Instance.IsTutorialUpgradeFail = false;
	}

	public static void FixVersion_13()
	{
		if (GameManager.Instance.Versions.Contains(GameManager.VER_1) || GameManager.Instance.Versions.Contains(GameManager.VER_3))
		{
			CheatFinishTutorial();
		}
	}

	public static void Save(SaveObject saveObject, SaveDocument document)
	{
		saveObject["TutorialLevelFinish"] = _isTutorialLevelFinish;
		saveObject["TutorialUIFinish"] = _isTutorialUIFinish;
		saveObject["TutorialSkillFinish"] = _isTutorialSkillFinish;
		saveObject["TutorialUpgradeFailFinish"] = _isTutorialUpgradeFailFinish;
		saveObject["TutorialBlockFinish"] = _isTutorialBlockFinish;
		saveObject["TutorialAPFinish"] = _isTutorialAPFinished;
		saveObject["TutorialPvPFinish"] = _isTutorialPvPFinished;
		SaveDictionary(saveObject, _tutorialGameSave, "TutorialGameSave");
	}

	public static void Load(SaveObject saveObject, SaveDocument document)
	{
		if (saveObject != null)
		{
			_isTutorialLevelFinish = (bool)saveObject["TutorialLevelFinish"];
			if (saveObject["TutorialUIFinish"] != null)
			{
				_isTutorialUIFinish = (bool)saveObject["TutorialUIFinish"];
			}
			if (saveObject["TutorialSkillFinish"] != null)
			{
				_isTutorialSkillFinish = (bool)saveObject["TutorialSkillFinish"];
			}
			if (saveObject["TutorialUpgradeFailFinish"] != null)
			{
				_isTutorialUpgradeFailFinish = (bool)saveObject["TutorialUpgradeFailFinish"];
			}
			if (saveObject["TutorialBlockFinish"] != null)
			{
				_isTutorialBlockFinish = (bool)saveObject["TutorialBlockFinish"];
			}
			if (saveObject["TutorialAPFinish"] != null)
			{
				_isTutorialAPFinished = (bool)saveObject["TutorialAPFinish"];
			}
			if (saveObject["TutorialPvPFinish"] != null)
			{
				_isTutorialPvPFinished = (bool)saveObject["TutorialPvPFinish"];
			}
			_tutorialGameSave.Clear();
			LoadDictionary(saveObject, _tutorialGameSave, "TutorialGameSave");
			FixVersion_13();
		}
	}

	private static void SaveDictionary(SaveObject saveObject, Dictionary<string, TutorialGameSave> dictionary, string name)
	{
		SaveArray saveArray = new SaveArray();
		foreach (string key in dictionary.Keys)
		{
			SaveObject saveObject2 = new SaveObject();
			saveObject2["Key"] = key;
			saveObject2["Finish"] = dictionary[key]._finish;
			saveObject2["Times"] = dictionary[key]._times;
			saveArray.Add(saveObject2);
		}
		saveObject[name] = saveArray;
	}

	private static void LoadDictionary(SaveObject saveObject, Dictionary<string, TutorialGameSave> dictionary, string name)
	{
		if (saveObject[name] == null)
		{
			return;
		}
		SaveArray saveArray = saveObject[name] as SaveArray;
		foreach (SaveObject item in saveArray)
		{
			string key = (string)item["Key"];
			bool finish = (bool)item["Finish"];
			int times = (int)item["Times"];
			TutorialGameSave tutorialGameSave = new TutorialGameSave();
			tutorialGameSave._finish = finish;
			tutorialGameSave._times = times;
			dictionary.Add(key, tutorialGameSave);
		}
	}
}
