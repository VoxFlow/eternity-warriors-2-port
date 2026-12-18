using UnityEngine;

public class HUD_PLAYER_INFO : MonoBehaviour
{
	public PackedSprite _hpBarCenter;

	public PackedSprite _hpBarUp;

	public PackedSprite _energyBarCenter;

	public PackedSprite _energyBarUp;

	public PackedSprite _headIcon;

	public PackedSprite _headIconDeath;

	public SpriteText _nickName;

	public SpriteText _level;

	public GameObject _nidText;

	public GCUI _gcName;

	private Vector2 _hpBarCenterSize;

	private Vector2 _hpBarUpSize;

	private Vector2 _energyBarCenterSize;

	private Vector2 _energyBarUpSize;

	private float _hpCurrent;

	private float _hpTarget;

	private float _energyCurrent;

	private float _energyTarget;

	private Vector2 tmpSize;

	private Transform thisTransform;

	private GameObject thisObj;

	private ActionController _observer;

	public ActionController Observer
	{
		get
		{
			return _observer;
		}
		set
		{
			_observer = value;
		}
	}

	private void Awake()
	{
		thisTransform = base.transform;
		thisObj = base.gameObject;
		if ((bool)_hpBarCenter)
		{
			_hpBarCenterSize.x = _hpBarCenter.width;
			_hpBarCenterSize.y = _hpBarCenter.height;
		}
		_hpBarUpSize.x = _hpBarUp.width;
		_hpBarUpSize.y = _hpBarUp.height;
		_energyBarCenterSize.x = _energyBarCenter.width;
		_energyBarCenterSize.y = _energyBarCenter.height;
		_energyBarUpSize.x = _energyBarUp.width;
		_energyBarUpSize.y = _energyBarUp.height;
		_nickName.Text = string.Empty;
		RenderEnabled(false);
		setDeadState(false);
	}

	public void setDeadState(bool isPlayerDead)
	{
		if (isPlayerDead)
		{
			if (!_headIconDeath.GetComponent<Renderer>().enabled)
			{
				_headIconDeath.GetComponent<Renderer>().enabled = true;
				_headIcon.GetComponent<Renderer>().enabled = false;
			}
		}
		else if (_headIconDeath.GetComponent<Renderer>().enabled)
		{
			_headIconDeath.GetComponent<Renderer>().enabled = false;
			_headIcon.GetComponent<Renderer>().enabled = true;
		}
	}

	public void SetNickNameText(string nickName, float scale)
	{
		SetNickNameText(nickName, scale, false);
	}

	public void SetNickNameText(string nickName, float scale, bool onlyGCID)
	{
		if (nickName == PlayerWarrior.obfuscateName(PGSNetworkManager.Instance.LocalParticipant.DisplayName) || (NetworkManager.Instance.IsPVPEnabled && !PGSNetworkManager.Instance.IsAutoMatchMode))
		{
			_nickName.Text = nickName;
			_nickName.SetCharacterSize(20f);
			_hpBarCenter.height = 15f;
		}
		else
		{
			_nickName.Text = NetworkManager.Instance.GetPlayerNameFull(nickName);
			_nickName.SetCharacterSize(20f);
			_hpBarCenter.height = 15f;
		}
	}

	public void SetLevelText(string level)
	{
		_level.Text = level;
	}

	public void setNidText(string nid)
	{
		_nickName.Text = nid;
	}

	public void changeHpValue(float toTarget)
	{
		_hpTarget = keepInRange(toTarget);
		if (toTarget < _hpCurrent)
		{
			ReCalHpUp();
		}
		if ((double)_hpTarget <= 0.05)
		{
			_hpCurrent = _hpTarget;
			ReCalHpUp();
			ReCalHpCenter();
		}
	}

	public void setHpValue(float toTarget)
	{
		_hpCurrent = (_hpTarget = keepInRange(toTarget));
		ReCalHpUp();
		ReCalHpCenter();
	}

	private void ReCalHpCenter()
	{
		if ((bool)_hpBarCenter)
		{
			tmpSize = _hpBarCenterSize;
			tmpSize.x *= _hpCurrent;
			_hpBarCenter.SetSize(tmpSize.x, tmpSize.y);
		}
	}

	private void ReCalHpUp()
	{
		tmpSize = _hpBarUpSize;
		tmpSize.x *= _hpTarget;
		_hpBarUp.SetSize(tmpSize.x, tmpSize.y);
	}

	public void changeEnergyValue(float toTarget)
	{
		_energyTarget = keepInRange(toTarget);
		if (toTarget < _energyCurrent)
		{
			ReCalEnergyUp();
		}
	}

	public float GetEnergyPercent()
	{
		return _energyCurrent;
	}

	public void setEnergyValue(float toTarget)
	{
		_energyCurrent = (_energyTarget = keepInRange(toTarget));
		ReCalEnergyUp();
		ReCalEnergyCenter();
	}

	private void ReCalEnergyCenter()
	{
		tmpSize = _energyBarCenterSize;
		tmpSize.x *= _energyCurrent;
		_energyBarCenter.SetSize(tmpSize.x, tmpSize.y);
	}

	private void ReCalEnergyUp()
	{
		tmpSize = _energyBarUpSize;
		tmpSize.x *= _energyTarget;
		_energyBarUp.SetSize(tmpSize.x, tmpSize.y);
	}

	public void LateUpdate()
	{
		if ((double)Mathf.Abs(_hpCurrent - _hpTarget) > 0.001)
		{
			_hpCurrent = Mathf.Lerp(_hpCurrent, _hpTarget, Time.deltaTime * 2f);
			if ((bool)_hpBarCenter)
			{
				tmpSize = _hpBarCenterSize;
				tmpSize.x *= _hpCurrent;
				_hpBarCenter.SetSize(tmpSize.x, tmpSize.y);
			}
			if (_hpTarget >= _hpCurrent)
			{
				tmpSize = _hpBarUpSize;
				tmpSize.x *= _hpCurrent;
				_hpBarUp.SetSize(tmpSize.x, tmpSize.y);
			}
		}
		if ((double)Mathf.Abs(_energyCurrent - _energyTarget) > 0.001)
		{
			_energyCurrent = Mathf.Lerp(_energyCurrent, _energyTarget, Time.deltaTime * 2f);
			tmpSize = _energyBarCenterSize;
			tmpSize.x *= _energyCurrent;
			_energyBarCenter.SetSize(tmpSize.x, tmpSize.y);
			if (_energyTarget >= _energyCurrent)
			{
				tmpSize = _energyBarUpSize;
				tmpSize.x *= _energyCurrent;
				_energyBarUp.SetSize(tmpSize.x, tmpSize.y);
			}
		}
	}

	private float keepInRange(float toTarget)
	{
		if (toTarget <= 0f)
		{
			toTarget = 0f;
		}
		if (toTarget > 1f)
		{
			toTarget = 1f;
		}
		return toTarget;
	}

	public void RenderEnabled(bool isEnabled)
	{
		if (!_nickName)
		{
			return;
		}
		thisObj.SetActive(isEnabled);
		Transform transform = thisTransform.Find("energyBar");
		if ((bool)transform && (bool)transform.gameObject)
		{
			transform.gameObject.SetActive(false);
		}
		if (PGSNetworkManager.UsingPGS)
		{
			if (!PGSNetworkManager.Instance.IsMultiplayerMode)
			{
				if (_nickName != null)
				{
					_nickName.GetComponent<Renderer>().enabled = false;
				}
				if (_gcName != null)
				{
					_gcName.show(false);
				}
				if ((bool)_nidText)
				{
					_nidText.SetActive(false);
				}
			}
			else
			{
				if (_nickName != null)
				{
					_nickName.GetComponent<Renderer>().enabled = true;
				}
				if (_gcName != null)
				{
					_gcName.show(false);
				}
			}
		}
		else if (NetworkManager.Instance != null && !NetworkManager.Instance.IsMultiplayerEnabled)
		{
			if (_nickName != null)
			{
				_nickName.GetComponent<Renderer>().enabled = false;
			}
			if (_gcName != null)
			{
				_gcName.show(false);
			}
			if ((bool)_nidText)
			{
				_nidText.SetActive(false);
			}
		}
		else if (NetworkManager.Instance != null)
		{
			if (NetworkManager.Instance._multiConnMode == NetworkManager.MULTI_CONNECTION_MODE.GC_INVITE_PHOTON_MODE)
			{
				if (_nickName != null)
				{
					_nickName.GetComponent<Renderer>().enabled = false;
				}
				if (_gcName != null)
				{
					_gcName.show(true);
				}
			}
			else if (!NetworkManager.Instance.IsPVPEnabled)
			{
			}
		}
		else
		{
			if (_nickName != null)
			{
				_nickName.GetComponent<Renderer>().enabled = true;
			}
			if (_gcName != null)
			{
				_gcName.show(false);
			}
		}
	}
}
