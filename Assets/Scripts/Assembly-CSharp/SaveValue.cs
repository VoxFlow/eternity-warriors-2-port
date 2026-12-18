public abstract class SaveValue
{
	public static SaveValue Instantiate(int type)
	{
		switch ((SaveValueType)type)
		{
		case SaveValueType.Object:
			return new SaveObject();
		case SaveValueType.Array:
			return new SaveArray();
		case SaveValueType.String:
			return new SaveString();
		case SaveValueType.Number:
			return new SaveNumber();
		case SaveValueType.Bool:
			return new SaveBool();
		default:
			return null;
		}
	}

	public static implicit operator SaveValue(string val)
	{
		return new SaveString(val);
	}

	public static explicit operator string(SaveValue val)
	{
		SaveString saveString = val as SaveString;
		if (saveString == null)
		{
			return string.Empty;
		}
		return saveString.Value;
	}

	public static implicit operator SaveValue(float val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator float(SaveValue val)
	{
		SaveNumber saveNumber = val as SaveNumber;
		if (saveNumber == null)
		{
			return 0f;
		}
		return (float)saveNumber;
	}

	public static implicit operator SaveValue(int val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator int(SaveValue val)
	{
		SaveNumber saveNumber = val as SaveNumber;
		if (saveNumber == null)
		{
			return 0;
		}
		return (int)saveNumber;
	}

	public static implicit operator SaveValue(long val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator long(SaveValue val)
	{
		SaveNumber saveNumber = val as SaveNumber;
		if (saveNumber == null)
		{
			return 0L;
		}
		return (long)saveNumber;
	}

	public static implicit operator SaveValue(bool val)
	{
		return new SaveBool(val);
	}

	public static explicit operator bool(SaveValue val)
	{
		SaveBool saveBool = val as SaveBool;
		if (saveBool == null)
		{
			return false;
		}
		return saveBool;
	}
}
