using UnityEngine;

public class PvPRankRewardItem : MonoBehaviour
{
	public SpriteText _rank;

	public SpriteText _hc;

	public SpriteText _sc;

	public SpriteText _freeTime;

	public SpriteBase _hcIcon;

	public SpriteBase _scIcon;

	public SpriteBase _mboxIcon;

	private PvPRewardData _data;

	private StoreData _lowStoreData;

	private StoreData _hightStoreData;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void setRewardData(int index)
	{
		_data = PvPManager.Instance.getPvPRewardData(index);
		_lowStoreData = StoreDataManager.Instance.GetStoreData("rank_pack_hc_sc_" + _data._rankLow);
		_hightStoreData = StoreDataManager.Instance.GetStoreData("rank_pack_hc_sc_" + _data._rankHight);
		setup();
	}

	private void setup()
	{
		if (_lowStoreData == null || _hightStoreData == null)
		{
			return;
		}
		_hcIcon.Hide(false);
		_scIcon.Hide(false);
		if ((float)_data._rankLow == _data._rankHight)
		{
			_rank.Text = "# " + _data._rankLow;
		}
		else
		{
			_rank.Text = "# " + _data._rankLow + " - " + _data._rankHight;
		}
		if (_lowStoreData.IapCost._hcCount == _hightStoreData.IapCost._hcCount)
		{
			if (_lowStoreData.IapCost._hcCount == 0)
			{
				_hc.Text = string.Empty;
				_hcIcon.Hide(true);
			}
			else
			{
				_hc.Text = _lowStoreData.IapCost._hcCount.ToString();
			}
		}
		else
		{
			_hc.Text = _lowStoreData.IapCost._hcCount + " - " + _hightStoreData.IapCost._hcCount;
		}
		if (_lowStoreData.IapCost._scCount == _hightStoreData.IapCost._scCount)
		{
			if (_lowStoreData.IapCost._scCount == 0)
			{
				_sc.Text = string.Empty;
				_scIcon.Hide(true);
			}
			else
			{
				_sc.Text = _lowStoreData.IapCost._scCount.ToString();
			}
		}
		else
		{
			_sc.Text = _lowStoreData.IapCost._scCount + " - " + _hightStoreData.IapCost._scCount;
		}
		if (_data._freeMboxTime == 0)
		{
			_freeTime.Text = string.Empty;
			_mboxIcon.Hide(true);
		}
		else
		{
			_freeTime.Text = string.Format(LanguageTextManager.GetString("IDS_PVP_RANK_MBOX_FREE"), _data._freeMboxTime);
			_mboxIcon.Hide(false);
		}
	}
}
