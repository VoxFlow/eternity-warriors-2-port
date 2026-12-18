using UnityEngine;

public class LevelTable : ScriptableObject
{
	public Level[] _table;

	public Level[] Table
	{
		get
		{
			return _table;
		}
	}
}
