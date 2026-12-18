using UnityEngine;

public class AiManager : MonoBehaviour
{
	public int _maxTicketsCanHave;

	private int _currentTicketsCount;

	private static AiManager _instance;

	public int CurrentTicketsCount
	{
		set
		{
			_currentTicketsCount = value;
		}
	}

	public static AiManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(AiManager)) as AiManager;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		_currentTicketsCount = 0;
	}

	private void Update()
	{
	}

	public bool ApplyAttackTicket(AI aiModule)
	{
		if (aiModule._ignoreTicket)
		{
			return true;
		}
		if (_currentTicketsCount < _maxTicketsCanHave)
		{
			return true;
		}
		return false;
	}

	public bool AddAttackTicket(AI aiModule)
	{
		if (aiModule._ignoreTicket)
		{
			return true;
		}
		if (_currentTicketsCount < _maxTicketsCanHave)
		{
			_currentTicketsCount++;
			return true;
		}
		return false;
	}

	public bool RemoveAttackTicket(AI aiModule)
	{
		if (aiModule._ignoreTicket)
		{
			return true;
		}
		if (_currentTicketsCount > 0)
		{
			_currentTicketsCount--;
			return true;
		}
		return false;
	}
}
