public class ItemInfo
{
	private bool _isEquiped;

	private int _id;

	public int Id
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

	public bool IsEquiped
	{
		get
		{
			return _isEquiped;
		}
		set
		{
			_isEquiped = value;
		}
	}

	public void Save(SaveObject saveObject, SaveDocument document)
	{
		saveObject["Id"] = _id;
		saveObject["IsEquiped"] = _isEquiped;
	}

	public void Load(SaveObject saveObject, SaveDocument document)
	{
		_id = (int)saveObject["Id"];
		_isEquiped = (bool)saveObject["IsEquiped"];
	}
}
