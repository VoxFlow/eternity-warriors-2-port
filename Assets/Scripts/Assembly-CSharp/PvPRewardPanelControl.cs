using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Keys = Glu.Plugins.OffDevice.EW2Keys; // P5 input CD-013 (p5_touch_rewrite.py): Glu's HUD keys
#endif

public class PvPRewardPanelControl : MonoBehaviour
{
	public SpriteText _hc;

	public SpriteText _sc;

	public SpriteBase _hcIcon;

	public SpriteBase _scIcon;

	public UIButton _okButton;

	public Transform _icon;

	public UIPanel _panel;

	public SpriteText _des;

	public SpriteText _freeTime;

	public SpriteBase _mboxIcon;

	public HandControl handCtrl;

	private bool waitAFrame;

	private static PvPRewardPanelControl _instance;

	public static PvPRewardPanelControl Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_okButton.scriptWithMethodToInvoke = this;
		_okButton.methodToInvoke = "hide";
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (waitAFrame)
		{
			HomeUIController.Instance.isShowingTournamentReward = false;
			waitAFrame = false;
		}
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (Input.GetKeyUp(KeyCode.Escape) && (bool)HomeUIController.Instance && HomeUIController.Instance.isShowingTournamentReward)
#else
		if (EW2Keys.GetKeyUp(KeyCode.Escape) && (bool)HomeUIController.Instance && HomeUIController.Instance.isShowingTournamentReward)
#endif
		{
			hide();
		}
	}

	public void show()
	{
		HomeUIController.Instance.isShowingTournamentReward = true;
		IGMPadCtrlManager.Instance.CurPadCtrl = handCtrl;
		_panel.BringIn();
	}

	public void hide()
	{
		waitAFrame = true;
		IGMPadCtrlManager.Instance.CurPadCtrl = PvPUIController.Instance.handCtrl;
		_panel.Dismiss();
	}

	public void setRank(int rank)
	{
		if (_des != null)
		{
			_des.Text = string.Empty;
		}
	}

	public void setHC(int hc)
	{
		if (hc == 0)
		{
			_hc.Text = string.Empty;
			_hcIcon.Hide(true);
		}
		else
		{
			_hcIcon.Hide(false);
			_hc.Text = string.Empty + hc;
		}
	}

	public void setSC(int sc)
	{
		if (sc == 0)
		{
			_scIcon.Hide(true);
			_sc.Text = string.Empty;
		}
		else
		{
			_scIcon.Hide(false);
			_sc.Text = string.Empty + sc;
		}
	}

	public void setIcon(string id)
	{
		Transform transform = _icon.Find("icon");
		if (transform != null)
		{
			Object.Destroy(transform.gameObject);
		}
		if (id != string.Empty)
		{
			ItemData itemData = GameManager.Instance.ItemDatabase[id];
			GameObject gameObject = Object.Instantiate(itemData.PicPrefab) as GameObject;
			gameObject.name = "icon";
			Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _icon); // PORT (CD-039): Unity 4.2.1 sibling order
			gameObject.transform.localPosition = Vector3.zero;
		}
	}

	public void setFreeTime(int time)
	{
		if (time <= 0)
		{
			_freeTime.Text = string.Empty;
			_mboxIcon.Hide(true);
		}
		else
		{
			_freeTime.Text = string.Format(LanguageTextManager.GetString("IDS_PVP_RANK_MBOX_FREE_POPUP"), time);
			_mboxIcon.Hide(false);
		}
	}
}
