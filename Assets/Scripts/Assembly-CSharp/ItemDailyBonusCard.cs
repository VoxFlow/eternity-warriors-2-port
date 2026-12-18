using UnityEngine;

public class ItemDailyBonusCard : MonoBehaviour
{
	public SpriteText _amount;

	public SpriteText _dayText;

	public PackedSprite _highLight;

	public PackedSprite _comboMark;

	public Transform _iconAnchor;

	public string _textColorTagOne;

	public string _textColorTagTwo;

	private DailyBonusData _data;

	private int _day;

	private bool _isToDay;

	private bool _isDailyBonusCombo;

	private bool _isLastDay;

	private GameObject _itemIcon;

	public void FillData(DailyBonusData data, int day, bool isToDay, bool isDailyBonusCombo, bool isLastDay)
	{
		_data = data;
		_day = day;
		_isToDay = isToDay;
		_isDailyBonusCombo = isDailyBonusCombo;
		_isLastDay = isLastDay;
		SetupItem();
	}

	public void FreeData()
	{
	}

	private void Update()
	{
		if (_isToDay)
		{
			_highLight.SetColor(_highLight.color);
		}
	}

	private void SetupItem()
	{
		_amount.Text = "x" + _data._amount;
		if (_isToDay)
		{
			_dayText.Text = _textColorTagTwo + LanguageTextManager.GetString("IDS_TODAY");
		}
		else if (_isLastDay)
		{
			string arg = _textColorTagTwo + (_day - 1) + _textColorTagOne;
			_dayText.Text = _textColorTagOne + string.Format(LanguageTextManager.GetString("IDS_DAILY_DAY_MORE"), arg);
		}
		else
		{
			string arg2 = _textColorTagTwo + _day + _textColorTagOne;
			_dayText.Text = _textColorTagOne + string.Format(LanguageTextManager.GetString("IDS_DAILY_DAY"), arg2);
		}
		if (_isDailyBonusCombo)
		{
			_comboMark.Hide(false);
		}
		else
		{
			_comboMark.Hide(true);
		}
		if (_itemIcon != null)
		{
			Object.Destroy(_itemIcon);
		}
		if (_data._thumPrefab != null)
		{
			GameObject gameObject = Object.Instantiate(_data._thumPrefab) as GameObject;
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _iconAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			_itemIcon = gameObject;
		}
		RefreshHighlight();
	}

	public void RefreshHighlight()
	{
		_highLight.Hide(!_isToDay);
		if (_isToDay)
		{
			_highLight.gameObject.GetComponent<Animation>().Play();
		}
		else
		{
			_highLight.gameObject.GetComponent<Animation>().Stop();
		}
	}
}
