using UnityEngine;

public class DragonTitleItemController : MonoBehaviour
{
	public Transform _iconAnchor;

	public SpriteText _nameText;

	public PackedSprite _finishMark;

	public UIButton _actionButton;

	public SpriteText _awardText;

	public PackedSprite _dragonElementIcon;

	public PackedSprite _coinIcon;

	public SpriteText _countText;

	public SpriteText _dragonPointText;

	public Color _disableColor;

	public PackedSprite _bg;

	public PackedSprite[] elementIcons;

	private DragonTitleData _data;

	private void Start()
	{
		_awardText.Text = LanguageTextManager.GetString("IDS_REWARD");
	}

	private void Update()
	{
	}

	public void FillData(DragonTitleData data)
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
		_nameText.Text = LanguageTextManager.GetString(_data._name);
		Transform transform = _iconAnchor.Find("icon");
		if (null != transform)
		{
			Object.Destroy(transform.gameObject);
		}
		GameObject gameObject = Object.Instantiate(_data.PicPrefab) as GameObject;
		gameObject.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		SetupFinishedMarkAndButton();
	}

	private void SetupFinishedMarkAndButton()
	{
		int dragonPoint = GameManager.Instance.PlayerProfile.DragonPoint;
		PackedSprite[] array = elementIcons;
		foreach (PackedSprite packedSprite in array)
		{
			packedSprite.Hide(true);
		}
		bool flag = false;
		if (dragonPoint >= _data._pointsNeed)
		{
			_bg.SetColor(Color.white);
			_dragonPointText.Text = string.Empty;
			if (GameManager.Instance.IsTitleAwarded(_data._id))
			{
				_finishMark.Hide(false);
				_actionButton.Hide(true);
				_actionButton.controlIsEnabled = false;
				_awardText.Hide(true);
				_dragonElementIcon.Hide(true);
				_coinIcon.Hide(true);
				_countText.Hide(true);
			}
			else if (_data._pointsNeed > 0)
			{
				_finishMark.Hide(true);
				_actionButton.Hide(false);
				_actionButton.controlIsEnabled = true;
				_actionButton.scriptWithMethodToInvoke = this;
				_actionButton.methodToInvoke = "Reward";
				_awardText.Hide(false);
				if (_data._elementAwardCount > 0)
				{
					flag = true;
					_dragonElementIcon.Hide(true);
					_coinIcon.Hide(true);
					_countText.Hide(false);
					_countText.Text = "X" + _data._elementAwardCount;
				}
				else
				{
					_dragonElementIcon.Hide(true);
					_coinIcon.Hide(false);
					_countText.Hide(false);
					_countText.Text = "X" + _data._scAwardCount;
				}
			}
			else
			{
				_finishMark.Hide(false);
				_actionButton.Hide(true);
				_actionButton.controlIsEnabled = false;
				_awardText.Hide(true);
				_dragonElementIcon.Hide(true);
				_coinIcon.Hide(true);
				_countText.Hide(true);
			}
		}
		else
		{
			_bg.SetColor(_disableColor);
			_dragonPointText.Text = dragonPoint + "/" + _data._pointsNeed;
			_finishMark.Hide(true);
			_actionButton.Hide(false);
			_actionButton.controlIsEnabled = false;
			_awardText.Hide(false);
			if (_data._elementAwardCount > 0)
			{
				flag = true;
				_dragonElementIcon.Hide(true);
				_coinIcon.Hide(true);
				_countText.Hide(false);
				_countText.Text = "X" + _data._elementAwardCount;
			}
			else
			{
				_dragonElementIcon.Hide(true);
				_coinIcon.Hide(false);
				_countText.Hide(false);
				_countText.Text = "X" + _data._scAwardCount;
			}
		}
		if (flag)
		{
			elementIcons[_data.ElementAwardLevel - 1].Hide(false);
		}
	}

	public void UpdateItemCard()
	{
		SetupFinishedMarkAndButton();
	}

	public void Reward()
	{
		if (_data._scAwardCount > 0)
		{
			GameManager.Instance.PlayerProfile.AddSoftCurrency(_data._scAwardCount);
			PluginManager.Instance.trackGainSc("Renown_Point", _data._scAwardCount);
		}
		else if (_data._elementAwardCount > 0)
		{
			GameManager.Instance.PlayerProfile.PlayerInventory.ChangeElementCount(_data.ElementAwardLevel, _data._elementAwardCount);
		}
		GameManager.Instance.MarkTitleBeAwarded(_data._id);
		UpdateItemCard();
		int currentLevel = GameManager.Instance.PlayerProfile.CurrentLevel;
		FlurryManager.Instance.SendEvent_RenownGetReward(currentLevel, _data._id);
		GameManager.Instance.Save();
	}
}
