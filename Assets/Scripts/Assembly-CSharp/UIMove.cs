using UnityEngine;

public class UIMove : MonoBehaviour
{
	public delegate void OnFinishAnim(UIMoveType moveType);

	[HideInInspector]
	public float _t;

	public UIMoveType[] _types;

	private Vector3 _oriPos;

	private Vector3 _startPos;

	private Vector3 _oriScale;

	private Vector3 _startScale;

	private bool _isPlaying;

	private Transform _trans;

	private float _timer;

	private UIMoveType _currentMove;

	private Animation _animation;

	private int _toggleIndex = -1;

	private bool _toggleReverse;

	private OnFinishAnim _finishCallBack;

	public OnFinishAnim FinishCallBack
	{
		set
		{
			_finishCallBack = value;
		}
	}

	public bool IsPlaying
	{
		get
		{
			return _isPlaying;
		}
	}

	private void Awake()
	{
		_trans = base.transform;
		_animation = base.GetComponent<Animation>();
		_oriPos = new Vector3(_trans.localPosition.x, _trans.localPosition.y, _trans.localPosition.z);
		_oriScale = new Vector3(_trans.localScale.x, _trans.localScale.y, _trans.localScale.z);
		_startPos = new Vector3(_oriPos.x, _oriPos.y, _oriPos.z);
		_startScale = new Vector3(_oriScale.x, _oriScale.y, _oriScale.z);
		UIMoveType[] types = _types;
		foreach (UIMoveType uIMoveType in types)
		{
			uIMoveType.setDeltaVector(_trans);
			uIMoveType.setInter();
		}
	}

	private void Start()
	{
	}

	public Transform getTrans()
	{
		return _trans;
	}

	private void Update()
	{
		if (!_isPlaying)
		{
			return;
		}
		if (_currentMove._type != UIMoveType.MoveType.animation)
		{
			if (_currentMove._isReverse)
			{
				_timer -= Time.deltaTime;
			}
			else
			{
				_timer += Time.deltaTime;
			}
			_t = _currentMove._inter(_timer);
			if (_currentMove._isReverse)
			{
				if (_timer <= 0f)
				{
					_isPlaying = false;
				}
			}
			else if (_timer >= _currentMove._duration)
			{
				_isPlaying = false;
			}
		}
		else
		{
			_isPlaying = _animation.IsPlaying(_currentMove._animationName);
		}
		if (_currentMove._isChangePos)
		{
			_trans.localPosition = new Vector3(_startPos.x + _t * _currentMove._deltaVector.x, _startPos.y + _t * _currentMove._deltaVector.y, _startPos.z + _t * _currentMove._deltaVector.z);
		}
		if (_currentMove._isChangeScale)
		{
			_trans.localScale = new Vector3(_startScale.x + _t * _currentMove._deltaScale.x, _startScale.y + _t * _currentMove._deltaScale.y, _startScale.z + _t * _currentMove._deltaScale.z);
		}
		if (!_isPlaying)
		{
			_startPos = new Vector3(_trans.localPosition.x, _trans.localPosition.y, _trans.localPosition.z);
			if (_finishCallBack != null)
			{
				_finishCallBack(_currentMove);
			}
		}
	}

	public UIMoveType getMoveType(int index)
	{
		return _types[index];
	}

	public int getIndexOfMove(UIMoveType move)
	{
		int num = 0;
		UIMoveType[] types = _types;
		foreach (UIMoveType uIMoveType in types)
		{
			if (uIMoveType == move)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public void play(int index, bool isReverse)
	{
		play(index, isReverse, true);
	}

	public void play(int index, bool isReverse, bool isToggle)
	{
		if (isToggle)
		{
			if (_toggleIndex == index && _toggleReverse == isReverse)
			{
				if (_finishCallBack != null)
				{
					_finishCallBack(_types[index]);
				}
				return;
			}
			_toggleIndex = index;
			_toggleReverse = isReverse;
		}
		_types[index].play(isReverse, _animation);
		_currentMove = _types[index];
		_isPlaying = true;
		_timer = ((!isReverse) ? 0f : _currentMove._duration);
	}

	public void reset()
	{
		_isPlaying = false;
		if (_animation != null)
		{
			_animation.Stop();
		}
		_trans.localPosition = new Vector3(_oriPos.x, _oriPos.y, _oriPos.z);
		_startPos = new Vector3(_oriPos.x, _oriPos.y, _oriPos.z);
		_trans.localScale = new Vector3(_oriScale.x, _oriScale.y, _oriScale.z);
		_startScale = new Vector3(_oriScale.x, _oriScale.y, _oriScale.z);
	}

	public void gotoMove(int index)
	{
		_startPos += _types[index]._deltaVector;
		_trans.localPosition = new Vector3(_startPos.x, _startPos.y, _startPos.z);
	}
}
