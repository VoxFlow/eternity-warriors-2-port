using System.Collections.Generic;
using Glu.Plugins.AAds;
using Glu.Plugins.ASocial;
using UnityEngine;

public class AndroidSessionMButton : MonoBehaviour
{
	private const float UNCLAIMED_TIME = 1f;

	private UIButton _ASessionMBtn;

	private UIButton _badge;

	private SpriteText _label;


	private static string[] _repeatableAchievements = new string[16]
	{
		"EWARRIORS2_ACHIEVE_ZOMBIE_HUNTER", "EWARRIORS2_ACHIEVE_ZOMBIE_BANE", "EWARRIORS2_ACHIEVE_BONE_BREAKER", "EWARRIORS2_ACHIEVE_SKULL_SMASHER", "EWARRIORS2_ACHIEVE_DEMON_SLAYER", "EWARRIORS2_ACHIEVE_EWW_SPIDERS", "EWARRIORS2_ACHIEVE_GOATS", "EWARRIORS2_ACHIEVE_GUARDENING", "EWARRIORS2_ACHIEVE_BULL_FIGHTER", "EWARRIORS2_ACHIEVE_SHADOW_HUNTER",
		"EWARRIORS2_ACHIEVE_DRAGONKILL_GREEN", "EWARRIORS2_ACHIEVE_DRAGONKILL_BLUE", "EWARRIORS2_ACHIEVE_DRAGONKILL_RED", "EWARRIORS2_ACHIEVE_DRAGONKILL_WHITE", "EWARRIORS2_ACHIEVE_DRAGONKILL_BLACK", "EWARRIORS2_ACHIEVE_SOCIAL_BUTTERFLY"
	};

	private Dictionary<string, int> _repeatableAchievementsCount = new Dictionary<string, int>();

	private int _savePlayerPrefs;

	private bool _hasTriggeredAchievements;

	private static AndroidSessionMButton _instance = null;

	private float _unclaimedTimer;

	public static AndroidSessionMButton Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(AndroidSessionMButton)) as AndroidSessionMButton;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		if (!SessionMFacade.Initialized)
		{
			SessionMFacade.Init();
		}
		for (int i = 0; i < _repeatableAchievements.Length; i++)
		{
			if (_repeatableAchievements[i] != string.Empty)
			{
				_repeatableAchievementsCount[_repeatableAchievements[i]] = PlayerPrefs.GetInt(_repeatableAchievements[i], 0);
			}
		}
	}

	private void Start()
	{
		_ASessionMBtn = GetComponent<UIButton>();
		_ASessionMBtn.scriptWithMethodToInvoke = this;
		_ASessionMBtn.methodToInvoke = "SessionMButtonTapped";
		base.gameObject.SetActive(false);
		Transform child = base.transform.GetChild(0);
		if ((bool)child && (bool)child.gameObject)
		{
			_badge = child.gameObject.GetComponent<UIButton>();
			if ((bool)_badge)
			{
				_badge.gameObject.SetActive(false);
				Transform child2 = child.GetChild(0);
				if ((bool)child2 && (bool)child2.gameObject)
				{
					_label = child2.gameObject.GetComponent<SpriteText>();
				}
			}
		}
		UpdateBadgeText();
	}

	public void CheckForUnclaimedAchievements()
	{
		if (!PGSNetworkManager.UsingPGS || !PlayGameServices.IsSignedIn || !MissionManager.Instance)
		{
			return;
		}
		foreach (MissionDataBase database in MissionManager.Instance.Databases)
		{
			foreach (MissionData value in database.Database.Values)
			{
				if (!GameManager.Instance.PlayerProfile.MissionIsFinished(value.Id) || string.IsNullOrEmpty(value.AchievementId) || !(value.AchievementId != "0"))
				{
					continue;
				}
				bool flag = true;
				string text = value.AchievementId.ToUpper();
				for (int i = 0; i < _repeatableAchievements.Length; i++)
				{
					if (_repeatableAchievements[i] == text)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					SessionMFacade.LogAction(text);
				}
			}
		}
	}

	public void UpdateAchievements()
	{
		uint sessionMAction = 0u;
		sessionMAction = TriggerAchievemnt(sessionMAction);
		sessionMAction = TriggerRepeatableAchievement(sessionMAction);
		CheckForUnclaimedAchievements();
		if (SessionMFacade.Initialized && SessionMFacade.Supported)
		{
			SessionMFacade.ShowAchievement();
		}
	}

	private uint TriggerAchievemnt(uint sessionMAction)
	{
		if (SessionMFacade.Initialized && SessionMFacade.Supported)
		{
			if (GameManager.Instance.PlayerProfile.CurrentLevel >= 10)
			{
				sessionMAction |= 1;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_FIGHTER");
			}
			if (GameManager.Instance.PlayerProfile.CurrentLevel >= 25)
			{
				sessionMAction |= 2;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_WARRIOR");
			}
			if (GameManager.Instance.PlayerProfile.CurrentLevel >= 50)
			{
				sessionMAction |= 4;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_BATTLE_MASTER");
			}
			if (GameManager.Instance.PlayerProfile.CurrentSoftCurrency > 10000)
			{
				sessionMAction |= 8;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_POCKET_CHANGE");
			}
			if (GameManager.Instance.PlayerProfile.CurrentSoftCurrency > 25000)
			{
				sessionMAction |= 0x10;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_GREEDY");
			}
			if (GameManager.Instance.PlayerProfile.UpgradeWeaponTimes >= 100)
			{
				sessionMAction |= 0x20;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_BLACKSMITH");
			}
			if (GameManager.Instance.PlayerProfile.UpgradeSkillTimes >= 36)
			{
				sessionMAction |= 0x40;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_SKILLED");
			}
			if (GameManager.Instance.PlayerProfile.MaxCombo >= 200)
			{
				sessionMAction |= 0x80;
				SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_COMBOTASTIC");
			}
			TakeCareOfAchievements(sessionMAction);
		}
		return sessionMAction;
	}

	private uint TakeCareOfAchievements(uint sessionMAction)
	{
		string empty = string.Empty;
		if (MissionManager.Instance != null)
		{
			foreach (MissionDataBase database in MissionManager.Instance.Databases)
			{
				foreach (MissionData value in database.Database.Values)
				{
					if (GameManager.Instance.PlayerProfile.MissionIsFinished(value.Id) && !string.IsNullOrEmpty(value.AchievementId) && value.AchievementId != "0")
					{
						switch (value.AchievementId.ToUpper())
						{
						case "EWARRIORS2_ACHIEVE_MOP_THE_FLOOR":
							sessionMAction |= 0x100;
							SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_MOP_THE_FLOOR");
							break;
						case "EWARRIORS2_ACHIEVE_TOP_OF_THE_SPIRE":
							sessionMAction |= 0x200;
							SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_TOP_OF_THE_SPIRE");
							break;
						case "EWARRIORS2_ACHIEVE_ICEBREAKER":
							sessionMAction |= 0x400;
							SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_ICEBREAKER");
							break;
						case "EWARRIORS2_ACHIEVE_KING_OF_SPIDERS":
							sessionMAction |= 0x800;
							SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_KING_OF_SPIDERS");
							break;
						case "EWARRIORS2_ACHIEVE_OUT_OF_THE_FIRE":
							sessionMAction |= 0x1000;
							SessionMFacade.LogAction("EWARRIORS2_ACHIEVE_OUT_OF_THE_FIRE");
							break;
						}
					}
				}
			}
		}
		return sessionMAction;
	}

	private bool LogActionRepeatableEnemyKill(Dictionary<string, int> enemy, string enemyKey, string achievementKey, int quota, int index)
	{
		if (enemy.ContainsKey(enemyKey) && _repeatableAchievementsCount.ContainsKey(achievementKey))
		{
			int num = enemy[enemyKey] - _repeatableAchievementsCount[achievementKey];
			if (num >= quota)
			{
				PlayerPrefs.SetInt(achievementKey, enemy[enemyKey]);
				_repeatableAchievementsCount[achievementKey] = PlayerPrefs.GetInt(achievementKey, 0);
				_savePlayerPrefs |= 1 << index;
				SessionMFacade.LogAction(achievementKey);
				return true;
			}
		}
		return false;
	}

	private uint TriggerRepeatableAchievement(uint sessionMAction)
	{
		if (SessionMFacade.Initialized && SessionMFacade.Supported)
		{
			Dictionary<string, int> killEnemy = GameManager.Instance.PlayerProfile.KillEnemy;
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_ZOMBIE", "EWARRIORS2_ACHIEVE_ZOMBIE_HUNTER", 100, 0))
			{
				sessionMAction |= 0x2000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_ZOMBIE", "EWARRIORS2_ACHIEVE_ZOMBIE_BANE", 1500, 1))
			{
				sessionMAction |= 0x4000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_SKELETON", "EWARRIORS2_ACHIEVE_BONE_BREAKER", 500, 2))
			{
				sessionMAction |= 0x8000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_SKELETON", "EWARRIORS2_ACHIEVE_SKULL_SMASHER", 1500, 3))
			{
				sessionMAction |= 0x10000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_DEMON_WARRIOR", "EWARRIORS2_ACHIEVE_DEMON_SLAYER", 50, 4))
			{
				sessionMAction |= 0x20000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_SPIDER", "EWARRIORS2_ACHIEVE_EWW_SPIDERS", 1500, 5))
			{
				sessionMAction |= 0x40000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_GOAT", "EWARRIORS2_ACHIEVE_GOATS", 1500, 6))
			{
				sessionMAction |= 0x80000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_GUARD", "EWARRIORS2_ACHIEVE_GUARDENING", 50, 7))
			{
				sessionMAction |= 0x100000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_MINOTAUR", "EWARRIORS2_ACHIEVE_BULL_FIGHTER", 50, 8))
			{
				sessionMAction |= 0x200000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_MONSTER_CLASS_SHADOW_WARRIOR", "EWARRIORS2_ACHIEVE_SHADOW_HUNTER", 50, 9))
			{
				sessionMAction |= 0x400000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_NAME_BOSS_D4_DRAGON_LV1", "EWARRIORS2_ACHIEVE_DRAGONKILL_GREEN", 1, 10))
			{
				sessionMAction |= 0x800000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_NAME_BOSS_D4_DRAGON_LV2", "EWARRIORS2_ACHIEVE_DRAGONKILL_BLUE", 1, 11))
			{
				sessionMAction |= 0x1000000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_NAME_BOSS_D4_DRAGON_LV3", "EWARRIORS2_ACHIEVE_DRAGONKILL_RED", 1, 12))
			{
				sessionMAction |= 0x2000000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_NAME_BOSS_D4_DRAGON_LV4", "EWARRIORS2_ACHIEVE_DRAGONKILL_WHITE", 1, 13))
			{
				sessionMAction |= 0x4000000;
			}
			if (LogActionRepeatableEnemyKill(killEnemy, "IDS_NAME_BOSS_D4_DRAGON_LV5", "EWARRIORS2_ACHIEVE_DRAGONKILL_BLACK", 1, 14))
			{
				sessionMAction |= 0x8000000;
			}
			string text = "EWARRIORS2_ACHIEVE_SOCIAL_BUTTERFLY";
			if (_repeatableAchievementsCount.ContainsKey(text))
			{
				int num = GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes - _repeatableAchievementsCount[text];
				Debug.Log("NKM - social butterfly: " + GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes + " playerpref count: " + _repeatableAchievementsCount[text] + " diff: " + num);
				if (num >= 10)
				{
					PlayerPrefs.SetInt(text, GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes);
					_repeatableAchievementsCount[text] = PlayerPrefs.GetInt(text, 0);
					SessionMFacade.LogAction(text);
					_savePlayerPrefs |= 32768;
					sessionMAction |= 0x10000000;
				}
			}
			if (_savePlayerPrefs != 0)
			{
				PlayerPrefs.Save();
			}
		}
		return sessionMAction;
	}

	private void Update()
	{
		_unclaimedTimer -= Time.deltaTime;
		if (_unclaimedTimer < 0f)
		{
			UpdateBadgeText();
			_unclaimedTimer += 1f;
		}
	}

	public void UpdateBadgeText()
	{
		if (SessionMFacade.Supported && SessionMFacade.Initialized)
		{
			if (SessionMFacade.GetUserInfo() == null || SessionMFacade.GetUserInfo().UnclaimedAchievementCount <= 0)
			{
				if ((bool)_badge && (bool)_badge.gameObject && _badge.gameObject.activeSelf)
				{
					_badge.gameObject.SetActive(false);
				}
				return;
			}
			if ((bool)_badge && (bool)_badge.gameObject && !_badge.gameObject.activeSelf)
			{
				_badge.gameObject.SetActive(true);
			}
			if ((bool)_label)
			{
				int unclaimedAchievementCount = SessionMFacade.GetUserInfo().UnclaimedAchievementCount;
				if (unclaimedAchievementCount <= 999)
				{
					_label.Text = unclaimedAchievementCount.ToString();
				}
			}
		}
		else
		{
			Debug.Log("SessionM, sessionMButton == null");
		}
	}

	private void SessionMButtonTapped()
	{
		if (SessionMFacade.Supported)
		{
			SessionMFacade.LaunchPortal();
		}
	}

	private void OnDestroy()
	{
	}
}
