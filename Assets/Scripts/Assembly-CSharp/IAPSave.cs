public class IAPSave
{
	public string _id;

	public string _moneyType;

	public float _moneyNumber;

	public int _hc;

	public int _sc;

	public int _level;

	public string _maxUnlockLevel;

	public int _year;

	public int _month;

	public int _day;

	public void Load(SaveObject saveObject, SaveDocument document)
	{
		saveObject["ID"] = _id;
		saveObject["type"] = _moneyType;
		saveObject["number"] = _moneyNumber;
		saveObject["hc"] = _hc;
		saveObject["sc"] = _sc;
		saveObject["level"] = _level;
		saveObject["maxUnlock"] = _maxUnlockLevel;
		saveObject["year"] = _year;
		saveObject["month"] = _month;
		saveObject["day"] = _day;
	}

	public void Save(SaveObject saveObject, SaveDocument document)
	{
		_id = (string)saveObject["ID"];
		_moneyType = (string)saveObject["type"];
		_moneyNumber = (float)saveObject["number"];
		_hc = (int)saveObject["hc"];
		_sc = (int)saveObject["sc"];
		_level = (int)saveObject["level"];
		_maxUnlockLevel = (string)saveObject["maxUnlock"];
		_year = (int)saveObject["year"];
		_month = (int)saveObject["month"];
		_day = (int)saveObject["day"];
	}
}
