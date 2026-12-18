using UnityEngine;

public class SkillUpgradeItemController : MonoBehaviour
{
	public enum SKILL_UPGRADE_ITEM_STATE
	{
		STATE_UPGRADED = 0,
		STATE_READY_TO_UPGRADE_LEVEL_LIMIT = 1,
		STATE_READY_TO_UPGRADE = 2,
		STATE_LOCKED = 3,
		STATE_NULL = 4
	}

	public SpriteBase _bgUnUpgraded;

	public SpriteBase _bgUpgraded;

	public SpriteBase _flashEffect;

	public SpriteBase _newIcon;

	public SpriteBase _upgradeHintIcon;

	public SpriteBase _levelLimitBg;

	public SpriteText _levelLimitText;

	public Color _levelEnoughColor;

	public Color _levelNotEnoughColor;

	public SpriteBase _lockIcon;

	public ParticleSystem _upgradeFlashEffect;

	public UIButton _touchButton;

	private bool _selected;

	private SkillUpgradeData _data;

	private SKILL_UPGRADE_ITEM_STATE _state = SKILL_UPGRADE_ITEM_STATE.STATE_NULL;

	public bool Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			_selected = value;
			if (_selected)
			{
				_flashEffect.Hide(false);
			}
			else
			{
				_flashEffect.Hide(true);
			}
		}
	}

	public SkillUpgradeData Data
	{
		get
		{
			return _data;
		}
	}

	public SKILL_UPGRADE_ITEM_STATE State
	{
		get
		{
			return _state;
		}
	}

	public void Hide(bool hide)
	{
	}

	public void FillData(SkillUpgradeData data)
	{
		_data = data;
		Setup();
	}

	private void Setup()
	{
		_state = GetState();
		SetState(_state);
		Selected = false;
		SetLevelText();
	}

	private void SetLevelText()
	{
		if (Data == null || _state == SKILL_UPGRADE_ITEM_STATE.STATE_UPGRADED)
		{
			_levelLimitText.Text = string.Empty;
			return;
		}
		_levelLimitText.Text = Data._levelLock.ToString();
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		if (currentLevel >= Data._levelLock)
		{
			_levelLimitText.Color = _levelEnoughColor;
		}
		else
		{
			_levelLimitText.Color = _levelNotEnoughColor;
		}
	}

	public SKILL_UPGRADE_ITEM_STATE GetState()
	{
		if (_data == null)
		{
			return SKILL_UPGRADE_ITEM_STATE.STATE_NULL;
		}
		int skillUpgradLevel = GameManager.Instance.PlayerProfile.GetSkillUpgradLevel(_data._attributeId);
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		if (skillUpgradLevel >= _data._index)
		{
			return SKILL_UPGRADE_ITEM_STATE.STATE_UPGRADED;
		}
		if (skillUpgradLevel + 1 == _data._index && currentLevel < _data._levelLock)
		{
			return SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT;
		}
		if (skillUpgradLevel + 1 == _data._index && currentLevel >= _data._levelLock)
		{
			return SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE;
		}
		return SKILL_UPGRADE_ITEM_STATE.STATE_LOCKED;
	}

	private void Start()
	{
		_touchButton.scriptWithMethodToInvoke = this;
		_touchButton.methodToInvoke = "ItemTapped";
	}

	private void Update()
	{
	}

	public void SetState(SKILL_UPGRADE_ITEM_STATE state)
	{
		switch (state)
		{
		case SKILL_UPGRADE_ITEM_STATE.STATE_UPGRADED:
			_levelLimitBg.Hide(true);
			_bgUnUpgraded.Hide(true);
			_bgUpgraded.Hide(false);
			_newIcon.Hide(true);
			_upgradeHintIcon.Hide(true);
			_lockIcon.Hide(true);
			break;
		case SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE_LEVEL_LIMIT:
			_levelLimitBg.Hide(false);
			_bgUnUpgraded.Hide(false);
			_bgUpgraded.Hide(true);
			_newIcon.Hide(true);
			_upgradeHintIcon.Hide(false);
			_lockIcon.Hide(true);
			break;
		case SKILL_UPGRADE_ITEM_STATE.STATE_READY_TO_UPGRADE:
			_levelLimitBg.Hide(false);
			_bgUnUpgraded.Hide(false);
			_bgUpgraded.Hide(true);
			_newIcon.Hide(false);
			_upgradeHintIcon.Hide(false);
			_lockIcon.Hide(true);
			break;
		case SKILL_UPGRADE_ITEM_STATE.STATE_LOCKED:
			_levelLimitBg.Hide(false);
			_bgUnUpgraded.Hide(false);
			_bgUpgraded.Hide(true);
			_newIcon.Hide(true);
			_upgradeHintIcon.Hide(true);
			_lockIcon.Hide(false);
			break;
		case SKILL_UPGRADE_ITEM_STATE.STATE_NULL:
			_levelLimitBg.Hide(true);
			_bgUnUpgraded.Hide(true);
			_bgUpgraded.Hide(true);
			_newIcon.Hide(true);
			_upgradeHintIcon.Hide(true);
			_lockIcon.Hide(true);
			break;
		}
	}

	public void ItemTapped()
	{
		if (_state != SKILL_UPGRADE_ITEM_STATE.STATE_NULL)
		{
			SkillUpgradeController.Instance.OnItemSelected(this);
			SoundManager.Instance.PlaySoundEffect("ui_inventory_click");
		}
	}

	public void PlayUpgradeEffect()
	{
		Glu.EngineCompat.EW2U4Shuriken.Play(_upgradeFlashEffect); // PORT (CD-063): Unity 4.2.1 Shuriken rules
	}

	public void SetUpgraded()
	{
		SetState(SKILL_UPGRADE_ITEM_STATE.STATE_UPGRADED);
		_levelLimitText.Text = string.Empty;
	}

	public void PlayUnlockAnimation()
	{
		_lockIcon.PlayAnim(0);
	}

	public void StopUnlockAnimation()
	{
		_lockIcon.StopAnim();
	}
}
