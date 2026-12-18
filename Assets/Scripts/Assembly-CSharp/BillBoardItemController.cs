using UnityEngine;

public class BillBoardItemController : MonoBehaviour
{
	private Transform _trans;

	private Material _mat;

	public GameObject _name;

	public SpriteText _gcText;

	public SpriteText _text;

	private float _target;

	private float _speed;

	private float _time = -1f;

	public int Id { get; set; }

	private void Awake()
	{
		_trans = base.transform;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (_time > 0f)
		{
			_time -= Time.deltaTime;
			Vector3 localPosition = new Vector3(_trans.localPosition.x, _trans.localPosition.y, _trans.localPosition.z);
			localPosition.y += _speed * Time.deltaTime;
			if (_time < 0f)
			{
				localPosition.y = _target;
			}
			_trans.localPosition = localPosition;
		}
	}

	public Material getMaterial()
	{
		return _mat;
	}

	public void move(float time, float offset)
	{
		_time = time;
		_speed = offset / _time;
		_target = offset + _trans.localPosition.y;
	}

	public void setup(string text, string gc, Material mat)
	{
		_mat = mat;
		if (gc == null)
		{
			_gcText.Hide(true);
			_text.Text = text;
		}
		else
		{
			_gcText.Text = text;
			_text.Hide(true);
			_name.GetComponent<Renderer>().material = mat;
			setGCName(gc, 0.8f);
		}
		_trans.localPosition = Vector3.zero;
	}

	public void setGCName(string nickName, float scale)
	{
		Texture2D textTexture = AppInterface.GetTextTexture(nickName);
		if (textTexture != null)
		{
			Texture texture = _name.GetComponent<Renderer>().sharedMaterial.GetTexture("_MainTex");
			if (texture != null)
			{
				Object.Destroy(texture);
				texture = null;
			}
			_name.GetComponent<Renderer>().sharedMaterial.SetTexture("_MainTex", textTexture);
			_name.GetComponent<SimpleSprite>().Setup((float)textTexture.width * scale, (float)textTexture.height * scale, Vector2.zero, new Vector2(textTexture.width, textTexture.height));
		}
	}
}
