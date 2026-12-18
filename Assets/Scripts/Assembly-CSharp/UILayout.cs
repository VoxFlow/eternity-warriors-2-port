using System.Collections.Generic;
using UnityEngine;

public class UILayout : MonoBehaviour
{
	public Insets _insets;

	public Transform[] _objs;

	public int[] _ids;

	public int _row = 1;

	public int _column = 1;

	public float _width;

	public float _height;

	private List<Transform> _objList;

	private List<int> _idList;

	public List<Transform> ObjList
	{
		get
		{
			return _objList;
		}
	}

	public List<int> IdList
	{
		get
		{
			return _idList;
		}
	}

	private void Awake()
	{
		_objList = new List<Transform>();
		_idList = new List<int>();
		for (int i = 0; i < _objs.Length; i++)
		{
			_objList.Add(_objs[i]);
			if (i >= _ids.Length)
			{
				_idList.Add(i);
			}
			else
			{
				_idList.Add(_ids[i]);
			}
		}
		setLayout();
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void addObj(Transform tran, int id)
	{
		_objList.Add(tran);
		_idList.Add(id);
		setLayout();
	}

	public void removeObjByID(int id)
	{
		for (int i = 0; i < _idList.Count; i++)
		{
			if (_idList[i] == id)
			{
				_idList.RemoveAt(i);
				GameObject obj = _objList[i].gameObject;
				_objList.RemoveAt(i);
				Object.Destroy(obj);
				setLayout();
				break;
			}
		}
	}

	public GameObject getObjeByID(int id)
	{
		for (int i = 0; i < _idList.Count; i++)
		{
			if (_idList[i] == id)
			{
				return _objList[i].gameObject;
			}
		}
		return null;
	}

	public void setLayout()
	{
		float num = _width - _insets._left - _insets._right;
		float num2 = (float)(_height - _insets._top - _insets._bottom); // L-SYS-75: the shipped IL stored this to a float local (rounded); Reports/FLOAT_LOCALS
		float num3 = (-_width) / 2f + _insets._left;
		float num4 = _height / 2f + _insets._top;
		float num5 = num / (float)(_column + 1);
		float num6 = num2 / (float)(_row + 1);
		num3 += num5;
		num4 += num6;
		int num7 = 0;
		for (int i = 0; i < _row; i++)
		{
			for (int j = 0; j < _column; j++)
			{
				if (num7 >= _objList.Count)
				{
					return;
				}
				_objList[num7].localPosition = new Vector3(num3, num4, 0f);
				num3 += num5;
				num7++;
			}
			num4 += num6;
		}
	}
}
