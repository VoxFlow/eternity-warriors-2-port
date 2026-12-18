using System.IO;

public interface IBinarizable
{
	void WriteBinary(BinaryWriter writer);

	void ReadBinary(BinaryReader reader);
}
