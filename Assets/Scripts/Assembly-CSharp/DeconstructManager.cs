using UnityEngine;

public class DeconstructManager : MonoBehaviour
{
	public DeconstructDataBase _deconstructDataBase;

	private static DeconstructManager _instance;

	public static DeconstructManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(DeconstructManager)) as DeconstructManager;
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
	}

	private void Update()
	{
	}

	public int GetDeconstructElement(int itemLevel)
	{
		int rollResult = RollUtility.GetRollResult(_deconstructDataBase._dataTable[itemLevel - 1]._weight);
		return rollResult + 1;
	}
}
