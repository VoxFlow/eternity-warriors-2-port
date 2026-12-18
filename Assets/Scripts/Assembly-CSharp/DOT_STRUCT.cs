public class DOT_STRUCT
{
	public delegate void DotFunction(EW_HIT_DOT_TYPE_SET dotType, float param1);

	public delegate void DotEndFunction(EW_HIT_DOT_TYPE_SET dotType, int idx);

	public delegate void DotStartFunction(EW_HIT_DOT_TYPE_SET dotType, int idx, bool needPlayEffect);

	public DotFunction _dotFunction;

	public DotEndFunction _endFunction;

	private bool _isDone;

	private float _lifeTime;

	private float _valuePerTimes;

	private float _valueTotal;

	private int _id;

	private bool _isAssigned;

	public int _particleID;

	private EW_HIT_DOT_TYPE_SET _dotType;

	private DotManager _pManager;

	public int ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public int ParticleID
	{
		get
		{
			return _particleID;
		}
		set
		{
			_particleID = value;
		}
	}

	public EW_HIT_DOT_TYPE_SET DotType
	{
		get
		{
			return _dotType;
		}
		set
		{
			_dotType = value;
		}
	}

	public bool IsDone
	{
		get
		{
			return _isDone;
		}
		set
		{
			_isDone = value;
			if (_isDone)
			{
				_particleID = -1;
				DotType = EW_HIT_DOT_TYPE_SET.UNVALID;
			}
		}
	}

	public bool IsAssigned
	{
		get
		{
			return _isAssigned;
		}
		set
		{
			_isAssigned = value;
		}
	}

	public float LifeTime
	{
		get
		{
			return _lifeTime;
		}
		set
		{
			_lifeTime = value;
		}
	}

	public float ValuePerTimes
	{
		get
		{
			return _valuePerTimes;
		}
		set
		{
			_valuePerTimes = value;
		}
	}

	public float ValueTotal
	{
		get
		{
			return _valueTotal;
		}
		set
		{
			_valueTotal = value;
		}
	}
}
