using System.IO;

public class SaveBool : SaveValue, IBinarizable
{
	public bool Value { get; set; }

	public SaveBool()
	{
	}

	public SaveBool(bool val)
	{
		Value = val;
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write((byte)5);
		writer.Write(Value);
	}

	public void ReadBinary(BinaryReader reader)
	{
		Value = reader.ReadBoolean();
	}

	public static implicit operator SaveBool(bool val)
	{
		return new SaveBool(val);
	}

	public static implicit operator bool(SaveBool val)
	{
		return val.Value;
	}
}
