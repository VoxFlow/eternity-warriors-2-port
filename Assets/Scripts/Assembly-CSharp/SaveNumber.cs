using System.IO;

public class SaveNumber : SaveValue, IBinarizable
{
	public double Value { get; set; }

	public SaveNumber()
	{
	}

	public SaveNumber(double val)
	{
		Value = val;
	}

	public SaveNumber(int val)
	{
		Value = val;
	}

	public SaveNumber(float val)
	{
		Value = val;
	}

	public SaveNumber(long val)
	{
		Value = val;
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write((byte)4);
		writer.Write(Value);
	}

	public void ReadBinary(BinaryReader reader)
	{
		Value = reader.ReadDouble();
	}

	public static implicit operator SaveNumber(double val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator double(SaveNumber val)
	{
		return val.Value;
	}

	public static implicit operator SaveNumber(int val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator int(SaveNumber val)
	{
		return (int)val.Value;
	}

	public static implicit operator SaveNumber(float val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator float(SaveNumber val)
	{
		return (float)val.Value;
	}

	public static implicit operator SaveNumber(long val)
	{
		return new SaveNumber(val);
	}

	public static explicit operator long(SaveNumber val)
	{
		return (long)val.Value;
	}
}
