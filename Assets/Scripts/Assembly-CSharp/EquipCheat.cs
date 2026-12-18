using UnityEngine;

public class EquipCheat : MonoBehaviour
{
	public UIButton _left;

	public UIButton _right;

	public UIButton _equip;

	private static EquipCheat _instance;

	public static EquipCheat Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(EquipCheat)) as EquipCheat;
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_left.scriptWithMethodToInvoke = this;
		_left.methodToInvoke = "LeftButtonTapped";
		_right.scriptWithMethodToInvoke = this;
		_right.methodToInvoke = "RightButtonTapped";
		_equip.scriptWithMethodToInvoke = this;
		_equip.methodToInvoke = "EquipButtonTapped";
	}

	private void Start()
	{
		if (AppManager._isStageBuild)
		{
			ActiveCheatUI(PlayerSimple.equipmentFormPrefab);
		}
		else
		{
			ActiveCheatUI(false);
		}
	}

	public void ActiveCheatUI(bool state)
	{
		if (!state || !(PlayerSimple.Instance == null))
		{
			_left.gameObject.SetActive(state);
			_right.gameObject.SetActive(state);
			_equip.gameObject.SetActive(state);
		}
	}

	private void LeftButtonTapped()
	{
		if (PlayerSimple.Instance != null)
		{
			PlayerSimple.Instance.Rotate(45f);
		}
	}

	private void RightButtonTapped()
	{
		if (PlayerSimple.Instance != null)
		{
			PlayerSimple.Instance.Rotate(-45f);
		}
	}

	private void EquipButtonTapped()
	{
		if (PlayerSimple.Instance != null)
		{
			PlayerSimple.Instance.UpdateEquips();
		}
	}
}
