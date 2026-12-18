using System.Collections.Generic;
using UnityEngine;

public class BillBoardController : MonoBehaviour, TimerCallBack
{
	private const int MAX = 2;

	public GameObject _textPrefab;

	public Material[] _gcMaterials;

	public float _moveTime = 0.5f;

	public float _offset = 1f;

	public float _lastTime = 2f;

	public Transform _anchor;

	private static BillBoardController _instance;

	public Dictionary<Material, bool> _gcNameMaterial;

	private Dictionary<int, BillBoardItemController> _texts = new Dictionary<int, BillBoardItemController>();

	private int _currentID;

	private List<BillBoardItemController> _items = new List<BillBoardItemController>();

	public static BillBoardController Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_gcNameMaterial = new Dictionary<Material, bool>();
		Material[] gcMaterials = _gcMaterials;
		foreach (Material key in gcMaterials)
		{
			_gcNameMaterial.Add(key, false);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		_instance = null;
		if (TimerManager.Instance != null)
		{
			TimerManager.Instance.removeAllOfOne(this);
		}
	}

	public void addText(string text, string gcName)
	{
		GameObject gameObject = Object.Instantiate(_textPrefab) as GameObject;
		BillBoardItemController component = gameObject.GetComponent<BillBoardItemController>();
		_texts.Add(_currentID, component);
		component.Id = _currentID;
		Glu.EngineCompat.EW2U4Parent.Set(gameObject.transform, _anchor); // PORT (CD-039): Unity 4.2.1 sibling order
		TimerManager.Instance.register(_lastTime, this, _currentID, false);
		if (_items.Count == 2)
		{
			BillBoardItemController ic = _items[0];
			_items.RemoveAt(0);
			deleteItem(ic);
		}
		foreach (Material key in _gcNameMaterial.Keys)
		{
			if (!_gcNameMaterial[key])
			{
				component.setup(text, gcName, key);
				_gcNameMaterial[key] = false;
				break;
			}
		}
		_items.Add(component);
		foreach (BillBoardItemController item in _items)
		{
			item.move(_moveTime, _offset);
		}
		_currentID++;
	}

	private void deleteItem(BillBoardItemController ic)
	{
		_gcNameMaterial[ic.getMaterial()] = false;
		Object.Destroy(ic.gameObject);
		_texts.Remove(ic.Id);
		_items.Remove(ic);
	}

	public void onTimeUp(int id, float passTime)
	{
		if (_texts.ContainsKey(id))
		{
			deleteItem(_texts[id]);
		}
		if (id == -1)
		{
			addText("asdsgdlskgj", null);
		}
	}
}
