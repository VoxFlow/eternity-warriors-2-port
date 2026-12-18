using UnityEngine;

public class MBoxFlyCardController : MonoBehaviour
{
	public SpriteText _amount;

	public Transform _icon;

	public UIButton _button;

	public SpriteBase _detialIcon;

	private Transform _target;

	private Transform _tran;

	private float _time = -1f;

	private Vector3 _speed;

	private StoreData _data;

	public StoreData Data
	{
		get
		{
			return _data;
		}
		set
		{
			_data = value;
		}
	}

	public Transform Target
	{
		set
		{
			_target = value;
		}
	}

	private void Awake()
	{
		_tran = base.transform;
		_button.scriptWithMethodToInvoke = this;
		_button.methodToInvoke = "onClick";
	}

	private void Start()
	{
	}

	private void onClick()
	{
		if (_data != null && _time < 0f)
		{
			MBoxUIController.Instance.onClickTipItem(_data);
		}
	}

	private void Update()
	{
		if (_time > 0f)
		{
			_time -= Time.deltaTime;
			Vector3 localPosition = _speed * Time.deltaTime;
			localPosition += _tran.localPosition;
			_tran.localPosition = localPosition;
		}
	}

	public void setIcon(GameObject icon, GameObject mask, Color maskColor)
	{
		Transform transform = _icon.Find("icon");
		if (null != transform)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform.gameObject);
		}
		Transform transform2 = _icon.Find("mask");
		if (null != transform2)
		{
			Glu.EngineCompat.EW2U4Parent.Set(transform2, null); // PORT (CD-039 v2): Unity 4.2.1 re-parent
			Object.Destroy(transform2.gameObject);
		}
		if (mask != null)
		{
			mask.name = "mask";
			Glu.EngineCompat.EW2U4Parent.Set(mask.transform, _icon); // PORT (CD-039): Unity 4.2.1 sibling order
			mask.transform.localPosition = new Vector3(0f, 0f, -1.1f);
			mask.transform.localScale = new Vector3(1f, 1f, 1f);
			mask.GetComponent<PackedSprite>().Color = maskColor;
		}
		icon.name = "icon";
		Glu.EngineCompat.EW2U4Parent.Set(icon.transform, _icon); // PORT (CD-039): Unity 4.2.1 sibling order
		icon.transform.localPosition = new Vector3(0f, 0f, -1f);
		icon.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void setAmount(int amount, bool isIap)
	{
		if (amount > 1)
		{
			if (isIap)
			{
				_amount.Text = string.Empty + amount;
			}
			else
			{
				_amount.Text = "x" + amount;
			}
		}
		else
		{
			_amount.Text = string.Empty;
		}
	}

	public void fly(float time)
	{
		_time = time;
		Vector3 vector = _target.localPosition - _tran.localPosition;
		_speed = new Vector3(vector.x / _time, vector.y / _time, vector.z / _time);
	}

	public void setDetialShow(bool isShow)
	{
		_detialIcon.Hide(!isShow);
	}
}
