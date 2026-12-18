using UnityEngine;

public class ComboCounter : MonoBehaviour
{
	private float _ew2PopWindow = Glu.EngineCompat.EW2FrameRate.Start; // CD-033 v4: the pop steps once per shipped 30 fps frame, the first step at once

	public int _maxComboCount;

	public float _counterLife;

	public float _UIShowLife;

	public float _startScale;

	public float _finaleScale;

	public float[] _criticalDamageIncreasCTable;

	public float[] _criticalDamageIncreasVTable;

	public float[] _criticalChanceIncreasVTable;

	public float[] _powerpointIncreasVTable;

	public Transform _anchorSingle;

	public Transform _anchorMulti;

	public Transform _thisTransform;

	private static ComboCounter _instance;

	private Vector3 _localStartScale = Vector3.one;

	private int _currentCount;

	private float _currCounterLife;

	private float _currUIShowLife;

	private int _currShowLvl;

	private Transform _comboPanelTransform;

	private Transform _comboBackgroundTransform;

	private bool _showCombo;

	public SpriteText _comboPanel;

	public PackedSprite _comboBackground;

	private Vector3 _loaclScaleOffset = new Vector3(0.1f, 0.1f, 0f);

	public static ComboCounter Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(ComboCounter)) as ComboCounter;
			}
			return _instance;
		}
	}

	public int CurrentCriLevel
	{
		get
		{
			int i;
			for (i = 0; i < _criticalDamageIncreasCTable.Length && (float)CurrentCount > _criticalDamageIncreasCTable[i]; i++)
			{
				if (_criticalDamageIncreasCTable == null)
				{
					break;
				}
			}
			if (i >= _criticalDamageIncreasCTable.Length)
			{
				i = _criticalDamageIncreasCTable.Length - 1;
			}
			return i;
		}
	}

	public float CurrentCriDamIncrease
	{
		get
		{
			float result = 0f;
			for (int i = 0; i < _criticalDamageIncreasCTable.Length && (float)CurrentCount > _criticalDamageIncreasCTable[i]; i++)
			{
				if (_criticalDamageIncreasCTable == null)
				{
					break;
				}
				result = _criticalDamageIncreasVTable[i];
			}
			return result;
		}
	}

	public float CurrentCriChaIncrease
	{
		get
		{
			float result = 0f;
			for (int i = 0; i < _criticalDamageIncreasCTable.Length && (float)CurrentCount > _criticalDamageIncreasCTable[i]; i++)
			{
				if (_criticalDamageIncreasCTable == null)
				{
					break;
				}
				result = _criticalChanceIncreasVTable[i];
			}
			return result;
		}
	}

	public float CurrentPowerPointIncrease
	{
		get
		{
			return _powerpointIncreasVTable[CurrentCriLevel];
		}
	}

	public int CurrentCount
	{
		get
		{
			return _currentCount;
		}
		set
		{
			_currentCount = Mathf.Clamp(value, 0, _maxComboCount);
			if (_currentCount <= 0)
			{
				_currCounterLife = -1f;
				_currUIShowLife = -1f;
				_showCombo = false;
				ShowCombo(false);
				return;
			}
			if (_currentCount > GameManager.Instance.MaxComboHit)
			{
				GameManager.Instance.MaxComboHit = _currentCount;
			}
			_currCounterLife = _counterLife;
			_currUIShowLife = _UIShowLife;
			_showCombo = true;
		}
	}

	private void Awake()
	{
		_thisTransform = base.transform;
		_localStartScale = new Vector3(_startScale, _startScale, 1f);
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void LateUpdate()
	{
		if (_currCounterLife > 0f)
		{
			if (_showCombo)
			{
				ShowCombo(true);
			}
			_currCounterLife -= Time.deltaTime;
			if (_currCounterLife <= 0f)
			{
				CurrentCount = 0;
			}
		}
		if (_currUIShowLife > 0f)
		{
			_currUIShowLife -= Time.deltaTime;
			if (_currUIShowLife <= 0f)
			{
				ShowCombo(false);
			}
		}
		if (_currUIShowLife > 0f)
		{
			Vector3 vector = ((GameManager.Instance.SelectedGameMode == GameManager.GameMode.Multiplay) ? _anchorMulti.localPosition : _anchorSingle.localPosition);
			if (_startScale < _finaleScale)
			{
				if (_comboPanelTransform.localScale.x < _finaleScale && Glu.EngineCompat.EW2FrameRate.ShippedFrameDueFrom(ref _ew2PopWindow))
				{
					_comboPanelTransform.localScale += _loaclScaleOffset;
					_comboBackgroundTransform.localScale += _loaclScaleOffset;
					Vector3 localPosition = vector;
					localPosition.x += (-_comboPanel.TotalWidth) / 2f * _comboPanelTransform.localScale.x;
					localPosition.y += _comboPanel.BaseHeight * _comboPanelTransform.localScale.y;
					localPosition.z -= 1f;
					_comboPanelTransform.localPosition = localPosition;
					localPosition = vector;
					localPosition.y += (-_comboPanel.BaseHeight) * _comboPanelTransform.localScale.y;
					_comboBackgroundTransform.localPosition = localPosition;
				}
			}
			else if (_comboPanelTransform.localScale.x > _finaleScale && Glu.EngineCompat.EW2FrameRate.ShippedFrameDueFrom(ref _ew2PopWindow))
			{
				_comboPanelTransform.localScale -= _loaclScaleOffset;
				_comboBackgroundTransform.localScale -= _loaclScaleOffset;
				Vector3 localPosition2 = vector;
				localPosition2.x += (-_comboPanel.TotalWidth) / 2f * _comboPanelTransform.localScale.x;
				localPosition2.y += _comboPanel.BaseHeight * _comboPanelTransform.localScale.y;
				localPosition2.z -= 1f;
				_comboPanelTransform.localPosition = localPosition2;
				localPosition2 = vector;
				localPosition2.y += (-_comboPanel.BaseHeight) * _comboPanelTransform.localScale.y;
				_comboBackgroundTransform.localPosition = localPosition2;
			}
		}
		// CD-033 v4: no step pending (hidden, or the pop has reached its final scale): the next pop's first step is due at once
		if (_currUIShowLife <= 0f || (_startScale < _finaleScale ? _comboPanelTransform.localScale.x >= _finaleScale : _comboPanelTransform.localScale.x <= _finaleScale)) _ew2PopWindow = Glu.EngineCompat.EW2FrameRate.Start;
		_showCombo = false;
	}

	private void ShowCombo(bool show)
	{
		if (show)
		{
			_comboPanel.Hide(false);
			_comboBackground.Hide(false);
			_comboBackground.PlayAnim(CurrentCriLevel);
			_comboPanelTransform.localScale = _localStartScale;
			_comboBackgroundTransform.localScale = _localStartScale;
			_ew2PopWindow = Glu.EngineCompat.EW2FrameRate.Start; // CD-033 v4.1 (review n1): a pop restarted mid-window steps at once, as the original
			_comboPanel.Text = CurrentCount.ToString();
		}
		else
		{
			_comboPanel.Hide(true);
			_comboBackground.Hide(true);
		}
	}

	private void Start()
	{
		CurrentCount = 0;
		_comboPanelTransform = _comboPanel.transform;
		_comboBackgroundTransform = _comboBackground.transform;
	}
}
