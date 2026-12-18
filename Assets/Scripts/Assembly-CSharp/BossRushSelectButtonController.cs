using UnityEngine;

public class BossRushSelectButtonController : MonoBehaviour
{
	public UIButton _button;

	public SpriteText _iconText;

	public SpriteText _rewardText;

	public SpriteText _remainText;

	public SpriteText _numberText;

	public SpriteBase _icon;

	public SpriteText _rankText;

	public SpriteText _rewardNumberText;

	public SpriteBase _title;

	public SpriteBase _cornerL;

	public SpriteBase _cornerR;

	public SpriteBase _lineL;

	public SpriteBase _lineR;

	public SpriteBase _disableIcon;

	public SpriteBase _hcIcon;

	public SpriteBase _scIcon;

	public SpriteText _recommendLevel;

	private PromotionUI _promotionUI;

	private static Color _oldColor;

	private static Color DisableColor = new Color(1f, 0f, 0f);

	private int _index;

	private BossRushButtonState _state;

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
			_iconText.Text = _index + 1 + string.Empty;
			_button.Data = _index;
		}
	}

	public UIButton Button
	{
		get
		{
			return _button;
		}
	}

	private void Awake()
	{
		_oldColor = _numberText.Color;
		_promotionUI = new PromotionUI(0, 0f, false, _rewardNumberText);
	}

	private void Start()
	{
		_remainText.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_REMAIN");
		_rewardText.Text = LanguageTextManager.GetString("IDS_NAME_BOSS_RUSH_REWARD");
	}

	private void Update()
	{
	}

	public void hide(bool isHide)
	{
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
		promotionData.removeUI(_promotionUI);
		_button.Hide(isHide);
		_button.controlIsEnabled = !isHide;
		_iconText.Hide(isHide);
		_rewardText.Hide(isHide);
		_remainText.Hide(isHide);
		_numberText.Hide(isHide);
		_icon.Hide(isHide);
		_rankText.Hide(isHide);
		_rewardNumberText.Hide(isHide);
		_hcIcon.Hide(isHide);
		_scIcon.Hide(isHide);
		_title.Hide(isHide);
		_cornerL.Hide(isHide);
		_cornerR.Hide(isHide);
		_lineL.Hide(isHide);
		_lineR.Hide(isHide);
		_disableIcon.Hide(isHide);
		_recommendLevel.Hide(isHide);
	}

	public Vector3 getFlashEffectPosition()
	{
		Vector3 position = _button.transform.position;
		return new Vector3(position.x, position.y, position.z - 5f);
	}

	public void setNumber(int number)
	{
		_numberText.Text = number + string.Empty;
	}

	public void setReward(int number, bool isHc)
	{
		_hcIcon.Hide(!isHc);
		_scIcon.Hide(isHc);
		_promotionUI._originalInt = number;
		PromotionData promotionData = PromotionManager.Instance.getPromotionData("Multiple_boss_rush_reward");
		promotionData.addUI(_promotionUI);
	}

	public void setRank(string rank)
	{
		_rankText.Text = rank;
	}

	public void setRecommendLevel(int level)
	{
		if (level == 0)
		{
			_recommendLevel.Text = string.Empty;
		}
		else
		{
			_recommendLevel.Text = string.Format(LanguageTextManager.GetString("IDS_RECOMMENDED_LEVEL_IN_DUNGEON"), level);
		}
	}

	public void setState(BossRushButtonState state)
	{
		_state = state;
		switch (state)
		{
		case BossRushButtonState.E_BRBS_LOCK:
			_icon.Hide(true);
			_button.controlIsEnabled = false;
			_rankText.Hide(true);
			_iconText.Hide(true);
			_disableIcon.Hide(true);
			_numberText.Color = _oldColor;
			break;
		case BossRushButtonState.E_BRBS_CURRENT:
			_icon.Hide(true);
			_button.controlIsEnabled = true;
			_rankText.Hide(true);
			_iconText.Hide(false);
			_disableIcon.Hide(true);
			_numberText.Color = _oldColor;
			break;
		case BossRushButtonState.E_BRBS_FINISH:
			_icon.Hide(false);
			_button.controlIsEnabled = true;
			_rankText.Hide(false);
			_iconText.Hide(false);
			_disableIcon.Hide(true);
			_numberText.Color = _oldColor;
			break;
		case BossRushButtonState.E_BRBS_DISABLE:
			_icon.Hide(true);
			_button.controlIsEnabled = false;
			_rankText.Hide(false);
			_iconText.Hide(false);
			_disableIcon.Hide(false);
			if (BossRushManager.Instance.getRemainTimes(_index) > 0)
			{
				_numberText.Color = _oldColor;
			}
			else
			{
				_numberText.Color = DisableColor;
			}
			break;
		}
	}

	public bool canClick()
	{
		if (BossRushManager.Instance.getRemainTimes(_index) <= 0 || _state == BossRushButtonState.E_BRBS_LOCK || _state == BossRushButtonState.E_BRBS_DISABLE)
		{
			return false;
		}
		return true;
	}
}
