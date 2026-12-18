using System.Collections.Generic;
using UnityEngine;

public class DeconstructUIController : MonoBehaviour
{
	public SpriteText _costText;

	public GameObject _fakeWeaponIcon;

	public Transform _fakeImageAnchor;

	public UIButton _deconstructButton;

	protected string _currentItemId;

	public int _cost;

	public HomeUIController _homeUIController;

	private void Start()
	{
		UIPanelBase component = base.gameObject.GetComponent<UIPanelBase>();
		EZTransition transition = component.GetTransition(UIPanelManager.SHOW_MODE.BringInForward);
		transition.AddTransitionEndDelegate(RunAfterBringIn);
		EZTransition transition2 = component.GetTransition(UIPanelManager.SHOW_MODE.DismissForward);
		transition2.AddTransitionEndDelegate(RunAfterDismiss);
	}

	private void Update()
	{
	}

	protected void RunAfterBringIn(EZTransition trans)
	{
		Refresh();
	}

	protected void RunAfterDismiss(EZTransition trans)
	{
		Transform transform = _fakeImageAnchor.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
	}

	public void Deconstruct()
	{
		LootBag.DeconstructEquipment(_currentItemId);
		LootBag.AddMoney(-_cost);
		Refresh();
		string message = "You Get 1 Element!";
		PopupManager.Instance.ShowGeneralPopup(message, "Back", this, "BackToSmith");
	}

	public void BackToSmith()
	{
		if ((bool)_homeUIController)
		{
			PopupManager.Instance.Close();
			_homeUIController.GoToBlackSmith();
		}
	}

	public void Refresh()
	{
		if (LootBag._equipmentList.Count > 0)
		{
			using (Dictionary<string, int>.KeyCollection.Enumerator enumerator = LootBag._equipmentList.Keys.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					_currentItemId = current;
				}
			}
			if (LootBag._equipmentList[_currentItemId] > 0)
			{
				_deconstructButton.controlIsEnabled = true;
				if (null != _fakeWeaponIcon)
				{
					GameObject gameObject = Object.Instantiate(_fakeWeaponIcon) as GameObject;
					gameObject.name = "icon";
					Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _fakeImageAnchor); // PORT (CD-039): Unity 4.2.1 sibling order
					gameObject.transform.localPosition = new Vector3(0f, 0f, -3f);
				}
				_costText.Text = _cost.ToString();
			}
			else
			{
				Transform transform = _fakeImageAnchor.Find("icon");
				if (null != transform)
				{
					Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
					Object.Destroy(transform.gameObject);
				}
				_costText.Text = string.Empty;
				_deconstructButton.controlIsEnabled = false;
			}
		}
		else
		{
			Transform transform2 = _fakeImageAnchor.Find("icon");
			if (null != transform2)
			{
				Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
				Object.Destroy(transform2.gameObject);
			}
			_costText.Text = string.Empty;
			_deconstructButton.controlIsEnabled = false;
		}
	}
}
