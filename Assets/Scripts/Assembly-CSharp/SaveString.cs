using System.IO;

public class SaveString : SaveValue, IBinarizable
{
	public string Value { get; set; }

	public SaveString()
	{
		Value = string.Empty;
	}

	public SaveString(string val)
	{
		Value = val;
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write((byte)3);
		writer.Write((Value == null) ? string.Empty : Value);
	}

	public void ReadBinary(BinaryReader reader)
	{
		Value = reader.ReadString();
	}

	public static implicit operator SaveString(string val)
	{
		return new SaveString(val);
	}

	public static implicit operator string(SaveString val)
	{
		return val.Value;
	}
}
