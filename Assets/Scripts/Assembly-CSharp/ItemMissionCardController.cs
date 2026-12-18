using Glu.Plugins.ASocial;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class ItemMissionCardController : MonoBehaviour
{
	public GameObject _starPrefab;

	public GameObject _empatStarPrefab;

	public PackedSprite _bg;

	public PackedSprite _finishedMark;

	public PackedSprite _newIcon;

	public Transform _iconAnchor;

	public Transform[] _starAnchors;

	public UIProgressBar _progressBar;

	public SpriteBase _dailyBg;

	public SpriteBase _hc;

	public SpriteBase _sc;

	public SpriteText _desText;

	public SpriteText _countText;

	public SpriteText _rewardText;

	public SpriteText _buttonText;

	public SpriteBase _countDownBg;

	public SpriteText _countDownText;

	private SpriteText _btnNameText;

	public UIButton _btnGetReward;

	public Color _panelUnfinishedColor = Color.white;

	public Color _panelFinishedColor = Color.white;

	public Color _desUnfinishedColor = Color.white;

	public Color _desFinishedColor = Color.white;

	public float _intervalPixel = 5f;

	private MissionData _data;

	private GameObject _itemIcon;

	private int _lastCountDown;

	private void Awake()
	{
		if (_btnGetReward != null)
		{
			_btnGetReward.scriptWithMethodToInvoke = this;
			_btnGetReward.methodToInvoke = "GetReward";
		}
		_btnNameText = base.transform.Find("button/labelText").gameObject.GetComponent<SpriteText>();
	}

	private void Start()
	{
		_buttonText.Text = LanguageTextManager.GetString("IDS_REWARD");
	}

	public void FillData(MissionData data)
	{
		_data = data;
		SetupItemCard();
		UpdateItemCard();
	}

	public void FreeData()
	{
	}

	private void SetupItemCard()
	{
		if (_data == null)
		{
			return;
		}
		if (_data.ThumbIconPrefab != null)
		{
			if (_itemIcon != null)
			{
				Object.Destroy(_itemIcon);
			}
			_itemIcon = Object.Instantiate(_data.ThumbIconPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(_itemIcon.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			_itemIcon.transform.localPosition = Vector3.zero;
		}
		Transform[] starAnchors = _starAnchors;
		foreach (Transform transform in starAnchors)
		{
			foreach (Transform item in transform)
			{
				Object.Destroy(item.gameObject);
			}
		}
		_hc.Hide(true);
		_sc.Hide(true);
		if (_data._rewardType == 0)
		{
			_sc.Hide(false);
		}
		else if (_data._rewardType == 1)
		{
			_hc.Hide(false);
		}
		if (_data.isDailyMission())
		{
			_bg.Hide(true);
			_dailyBg.Hide(false);
			_countDownBg.Hide(false);
			_countDownText.Hide(false);
			_lastCountDown = MainMenuController.Instance.getCountDownSecond();
			_countDownText.Text = MainMenuController.Instance.getCountDownStr();
		}
		else
		{
			_bg.Hide(false);
			_dailyBg.Hide(true);
			_countDownBg.Hide(true);
			_countDownText.Hide(true);
		}
		int num = _data.StarLevel;
		if (GameManager.Instance.PlayerProfile.MissionIsFinished(_data.Id))
		{
			num = _data.FinishStarLevel;
		}
		if (!_data.isDailyMission())
		{
			for (int j = 0; j < _starAnchors.Length && j < 5; j++)
			{
				GameObject gameObject = null;
				gameObject = ((j >= num) ? (Object.Instantiate(_empatStarPrefab) as GameObject) : (Object.Instantiate(_starPrefab) as GameObject));
				Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _starAnchors[j]); // PORT (CD-039): Unity 4.2.1 sibling order
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		float num2 = getMissionValue(_data);
		string text;
		if (num2 < 0f)
		{
			_progressBar.Hide(true);
			text = string.Empty;
		}
		else
		{
			_progressBar.Hide(false);
			if (_data.isDailyMission())
			{
				num2 = MissionManager.Instance.getDailyMissionTargetNumber(_data);
			}
			if (num2 > _data.TargetNumber)
			{
				num2 = _data.TargetNumber;
			}
			text = num2 + "/" + _data.TargetNumber;
			_progressBar.Value = num2 / _data.TargetNumber;
		}
		_desText.Text = GetDescriptionText(_data);
		_countText.Text = text;
		_rewardText.Text = StringUtils.GetSplitNumberString(_data.Reward);
	}

	private void Update()
	{
		if (_lastCountDown != MainMenuController.Instance.getCountDownSecond() && MissionUIController.Instance.IsUpdateTimer)
		{
			if (_lastCountDown == 0)
			{
				MissionUIController.Instance.IsUpdateTimer = false;
			}
			_lastCountDown = MainMenuController.Instance.getCountDownSecond();
			_countDownText.Text = MainMenuController.Instance.getCountDownStr();
		}
	}

	public void UpdateItemCard()
	{
		if (_data == null || !(GameManager.Instance != null))
		{
			return;
		}
		if (GameManager.Instance.PlayerProfile.MissionIsNew(_data.Id))
		{
			_newIcon.Hide(false);
		}
		else
		{
			_newIcon.Hide(true);
		}
		if (GameManager.Instance.PlayerProfile.MissionIsFinished(_data.Id))
		{
			if (GameManager.Instance.PlayerProfile.MissionHasGetReward(_data.Id))
			{
				_finishedMark.Hide(false);
				_bg.SetColor(_panelFinishedColor);
				_desText.SetColor(_desFinishedColor);
				_btnGetReward.Hide(true);
				_btnGetReward.controlIsEnabled = false;
				_rewardText.Hide(true);
				_btnNameText.Hide(true);
				_progressBar.Hide(true);
				_sc.Hide(true);
				_hc.Hide(true);
			}
			else
			{
				_finishedMark.Hide(true);
				_bg.SetColor(_panelFinishedColor);
				_desText.SetColor(_desFinishedColor);
				_btnGetReward.Hide(false);
				_btnGetReward.controlIsEnabled = true;
				_rewardText.Hide(false);
				_btnNameText.Hide(false);
				_progressBar.Hide(false);
			}
			_countDownBg.Hide(true);
			_countDownText.Hide(true);
		}
		else
		{
			_finishedMark.Hide(true);
			_bg.SetColor(_panelUnfinishedColor);
			_desText.SetColor(_desUnfinishedColor);
			_btnGetReward.Hide(false);
			_btnGetReward.controlIsEnabled = false;
			_rewardText.Hide(false);
			_btnNameText.Hide(false);
			if (_data.isDailyMission())
			{
				_countDownBg.Hide(false);
				_countDownText.Hide(false);
			}
		}
		_countText.Text = GetCountText(_data);
	}

	private void GetReward()
	{
		if (GameManager.Instance.PlayerProfile.MissionIsFinished(_data.Id) && !GameManager.Instance.PlayerProfile.MissionHasGetReward(_data.Id))
		{
			if (_data._rewardType == 0)
			{
				GameManager.Instance.PlayerProfile.AddSoftCurrency(_data.Reward);
			}
			else if (_data._rewardType == 1)
			{
				GWalletHelper.AddCurrency(_data.Reward, "CREDIT_IN_GAME_AWARD", "Daily Quest Reward");
			}
			GameManager.Instance.PlayerProfile.SetMissionGetRewardFlag(_data.Id, true);
			UpdateItemCard();
			FlurryManager.Instance.SendEvent_QuestGetReward(GameManager.Instance.PlayerProfile.CurrentLevel, _data.Id);
			PluginManager.Instance.trackGainSc("Task", _data.Reward);
			GameManager.Instance.Save();
			SoundManager.Instance.PlaySoundEffect("ui_inventory_sell");
			if (MissionUIController.Instance != null && !_data.isDailyMission())
			{
				FillData(MissionUIController.Instance.updateCardAfterGetReward(_data));
			}
			BeginReportAchievements();
		}
	}

	private void BeginReportAchievements()
	{
		if (PGSNetworkManager.UsingPGS)
		{
			ReportAchievements();
		}
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		else if (Social.Active != null)
#pragma warning restore 0618
		{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
			if (!Social.localUser.authenticated)
#pragma warning restore 0618
			{
#pragma warning disable 0618   // CD-052 Social: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
				Social.localUser.Authenticate(ProcessAuthentication);
#pragma warning restore 0618
			}
			else
			{
				ReportAchievements();
			}
		}
	}

	private void ProcessAuthentication(bool success)
	{
		if (success)
		{
			ReportAchievements();
		}
		else
		{
			Debug.Log("SocialPlatform Authentication failed");
		}
	}

	private void ReportAchievements()
	{
		if (!(MissionManager.Instance != null))
		{
			return;
		}
		foreach (MissionDataBase database in MissionManager.Instance.Databases)
		{
			foreach (MissionData value in database.Database.Values)
			{
				if (!GameManager.Instance.PlayerProfile.MissionIsFinished(value.Id) || !GameManager.Instance.PlayerProfile.MissionHasGetReward(value.Id) || string.IsNullOrEmpty(value.AchievementId) || !(value.AchievementId != "0"))
				{
					continue;
				}
				if (PGSNetworkManager.UsingPGS)
				{
					PlayGameServices.UpdateProgress(value.AchievementId.ToUpper(), 100f);
					continue;
				}
#pragma warning disable 0618   // CD-052 Social, IAchievement: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
				IAchievement achievement = Social.CreateAchievement();
#pragma warning restore 0618
				achievement.id = value.AchievementId;
				achievement.percentCompleted = 100.0;
				achievement.ReportProgress(delegate(bool result)
				{
					if (result)
					{
						Debug.Log("Successfully reported progress");
					}
					else
					{
						Debug.Log("Failed to report progress");
					}
				});
			}
		}
	}

	private string GetDescriptionText(MissionData data)
	{
		string result = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		if (GameManager.Instance == null)
		{
			return result;
		}
		switch (data.Type)
		{
		case MissionType.KillEnemy:
			empty = LanguageTextManager.GetString(data.SubMissionType);
			empty2 = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty, empty2);
			result = result.Replace("\n", string.Empty);
			break;
		case MissionType.FinishTower:
			empty = GameManager.Instance.GetTowerName(data.SubMissionType);
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.CollectCoins:
			empty = StringUtils.GetSplitNumberString((int)data.TargetNumber);
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.Levelup:
			empty = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.UpgradeWeapon:
			empty = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.MultiPlay:
			empty = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.SkillUpgrade:
			empty = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.FloorClear:
			empty = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.Combo:
			empty = data.TargetNumber.ToString();
			empty3 = LanguageTextManager.GetString(data.Description);
			result = string.Format(empty3, empty);
			break;
		case MissionType.FloorClear_BossRush:
			empty3 = LanguageTextManager.GetString(data.Description);
			empty = data.TargetNumber.ToString();
			result = string.Format(empty3, empty);
			break;
		case MissionType.FloorClear_Hard:
			empty3 = LanguageTextManager.GetString(data.Description);
			empty = data.TargetNumber.ToString();
			result = string.Format(empty3, empty);
			break;
		}
		return result;
	}

	private float getMissionValue(MissionData data)
	{
		switch (data.Type)
		{
		case MissionType.KillEnemy:
			if (GameManager.Instance.PlayerProfile.KillEnemy.ContainsKey(data.SubMissionType))
			{
				return GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType];
			}
			return 0f;
		case MissionType.FinishTower:
			if (GameManager.Instance.PlayerProfile.LevelPlayerTimes.ContainsKey(data.SubMissionType))
			{
				return data.TargetNumber;
			}
			return 0f;
		case MissionType.CollectCoins:
			return GameManager.Instance.PlayerProfile.TotalSc;
		case MissionType.Levelup:
			return GameManager.Instance.PlayerProfile.CurrentLevel;
		case MissionType.UpgradeWeapon:
			return GameManager.Instance.PlayerProfile.UpgradeWeaponTimes;
		case MissionType.MultiPlay:
			return GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes;
		case MissionType.SkillUpgrade:
			return GameManager.Instance.PlayerProfile.UpgradeSkillTimes;
		case MissionType.FloorClear:
		{
			int num2 = 0;
			foreach (string key in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
			{
				num2 += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
			}
			return num2;
		}
		case MissionType.Combo:
			return GameManager.Instance.PlayerProfile.MaxCombo;
		case MissionType.FloorClear_BossRush:
			return 1f;
		case MissionType.FloorClear_Hard:
		{
			int num = 0;
			foreach (string key2 in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
			{
				if (LevelManager.isHardLevel(key2))
				{
					num += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key2];
				}
			}
			return num;
		}
		default:
			return -1f;
		}
	}

	private string GetCountText(MissionData data)
	{
		string result = string.Empty;
		if (GameManager.Instance == null)
		{
			return result;
		}
		if (GameManager.Instance.PlayerProfile.MissionIsFinished(_data.Id) && GameManager.Instance.PlayerProfile.MissionHasGetReward(_data.Id))
		{
			return result;
		}
		if (data.isDailyMission())
		{
			float num = MissionManager.Instance.getDailyMissionTargetNumber(data);
			if (num > data.TargetNumber)
			{
				num = data.TargetNumber;
			}
			return num + "/" + data.TargetNumber;
		}
		switch (data.Type)
		{
		case MissionType.KillEnemy:
			result = ((!GameManager.Instance.PlayerProfile.KillEnemy.ContainsKey(data.SubMissionType)) ? ("0/" + data.TargetNumber) : ((!((float)GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType] >= data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.KillEnemy[data.SubMissionType] + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber)));
			break;
		case MissionType.FinishTower:
			result = ((!GameManager.Instance.PlayerProfile.LevelPlayerTimes.ContainsKey(data.SubMissionType)) ? ("0/" + data.TargetNumber) : (GameManager.Instance.PlayerProfile.LevelPlayerTimes[data.SubMissionType] + "/" + data.TargetNumber));
			break;
		case MissionType.CollectCoins:
			result = ((!((float)GameManager.Instance.PlayerProfile.TotalSc >= data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.TotalSc + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		case MissionType.Levelup:
			result = ((!((float)GameManager.Instance.PlayerProfile.CurrentLevel >= data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.CurrentLevel + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		case MissionType.UpgradeWeapon:
			result = ((!((float)GameManager.Instance.PlayerProfile.UpgradeWeaponTimes >= data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.UpgradeWeaponTimes + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		case MissionType.MultiPlay:
			result = ((!((float)GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes >= data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.PlayMultiPlayerTimes + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		case MissionType.SkillUpgrade:
			result = ((!((float)GameManager.Instance.PlayerProfile.UpgradeSkillTimes >= data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.UpgradeSkillTimes + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		case MissionType.FloorClear:
		{
			int num3 = 0;
			foreach (string key in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
			{
				num3 += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key];
			}
			result = ((!((float)num3 >= _data.TargetNumber)) ? (num3 + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		}
		case MissionType.FloorClear_Hard:
		{
			int num2 = 0;
			foreach (string key2 in GameManager.Instance.PlayerProfile.LevelPlayerTimes.Keys)
			{
				if (LevelManager.isHardLevel(key2))
				{
					num2 += GameManager.Instance.PlayerProfile.LevelPlayerTimes[key2];
				}
			}
			result = ((!((float)num2 >= _data.TargetNumber)) ? (num2 + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		}
		case MissionType.Combo:
			result = ((!((float)GameManager.Instance.PlayerProfile.MaxCombo >= _data.TargetNumber)) ? (GameManager.Instance.PlayerProfile.MaxCombo + "/" + data.TargetNumber) : (data.TargetNumber + "/" + data.TargetNumber));
			break;
		}
		return result;
	}
}
