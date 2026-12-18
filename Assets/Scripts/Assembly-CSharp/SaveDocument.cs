using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public class SaveDocument
{
	public const int UndefinedVersion = 0;

	private static bool _onlyReadProperties;

	private static object _lock = new object();

	private static readonly byte[] BinaryTag = new byte[4] { 71, 76, 85, 50 };

	private static readonly string EncryptionKey_110 = "EternityWorriors2isagoodgameIloveIt";

	public SaveObject Root { get; set; }

	public int Version { get; set; }

	public SaveObject Properties { get; set; }

	public SaveDocument()
	{
		Version = 0;
		Properties = new SaveObject();
		Root = new SaveObject();
	}

	public SaveDocument(int version)
	{
		Version = version;
		Properties = new SaveObject();
		Root = new SaveObject();
	}

	public SaveDocument(int version, SaveObject root)
	{
		Version = version;
		Properties = new SaveObject();
		Root = root;
	}

	public SaveDocument(SaveObject root)
	{
		Version = 0;
		Properties = new SaveObject();
		Root = root;
	}

	public static byte[] GetEncrytionKey()
	{
		return Encoding.Default.GetBytes(EncryptionKey_110);
	}

	private void WriteBinary(BinaryWriter writer)
	{
		writer.Write(Version);
		Properties.WriteBinary(writer);
		Root.WriteBinary(writer);
	}

	private void ReadBinary(BinaryReader reader)
	{
		Version = reader.ReadInt32();
		reader.ReadByte();
		Properties.ReadBinary(reader);
		if (!_onlyReadProperties)
		{
			reader.ReadByte();
			Root.ReadBinary(reader);
		}
	}

	public bool SaveToBinary(string savePath)
	{
		return SaveToBinary(savePath, null);
	}

	public bool Save(string savePath)
	{
		return SaveToBinary(savePath + ".bin", GetEncrytionKey());
	}

	public bool SaveToBinary(string savePath, byte[] encryptionKey)
	{
		try
		{
			lock (_lock)
			{
				using (FileStream fileStream = File.Create(savePath))
				{
					fileStream.Write(BinaryTag, 0, 4);
					byte[] array = new byte[4];
					fileStream.Write(array, 0, array.Length);
					fileStream.WriteByte((byte)((encryptionKey != null) ? 1u : 0u));
					using (SaveStream saveStream = new SaveStream(fileStream, encryptionKey))
					{
						using (BinaryWriter writer = new BinaryWriter(saveStream))
						{
							WriteBinary(writer);
						}
						uint num = ((encryptionKey != null) ? BitConverter.ToUInt32(encryptionKey, 0) : 0u);
						array = BitConverter.GetBytes(saveStream.Crc ^ num);
					}
					fileStream.Seek(4L, SeekOrigin.Begin);
					fileStream.Write(array, 0, array.Length);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error writing savegame: " + ex.Message);
			return false;
		}
		return true;
	}

	public static SaveDocument LoadFromBinary(string savePath)
	{
		return LoadFromBinary(savePath, null);
	}

	public static SaveDocument Load(string savePath)
	{
		return LoadFromBinary(savePath + ".bin", GetEncrytionKey());
	}

	public static SaveDocument LoadFromBinary(string savePath, byte[] encryptionKey)
	{
		return LoadFromBinary(savePath, encryptionKey, false);
	}

	public static SaveDocument LoadFromBinary(string savePath, bool onlyReadProperties)
	{
		return LoadFromBinary(savePath, null, onlyReadProperties);
	}

	public static void Delete(string savePath)
	{
		DeleteBinary(savePath + ".bin");
	}

	public static void DeleteBinary(string savePath)
	{
		if (File.Exists(savePath))
		{
			File.Delete(savePath);
		}
	}

	public static void DeleteXml(string savePath)
	{
		if (File.Exists(savePath))
		{
			File.Delete(savePath);
		}
	}

	public static SaveDocument LoadFromBinary(string savePath, byte[] encryptionKey, bool onlyReadProperties)
	{
		if (!File.Exists(savePath))
		{
			return null;
		}
		SaveDocument saveDocument = new SaveDocument();
		try
		{
			lock (_lock)
			{
				using (FileStream fileStream = File.OpenRead(savePath))
				{
					byte[] array = new byte[4];
					fileStream.Read(array, 0, 4);
					if (!array.SequenceEqual(BinaryTag))
					{
						return null;
					}
					byte[] array2 = new byte[4];
					fileStream.Read(array2, 0, 4);
					bool flag = fileStream.ReadByte() == 1;
					if (flag && encryptionKey == null)
					{
						return null;
					}
					if (!flag)
					{
						encryptionKey = null;
					}
					uint num = ((encryptionKey != null) ? BitConverter.ToUInt32(encryptionKey, 0) : 0u);
					uint num2 = BitConverter.ToUInt32(array2, 0) ^ num;
					if (num2 != SaveStream.GetCrc(fileStream))
					{
						FlurryManager._isSaveBroken = true;
					}
					using (SaveStream input = new SaveStream(fileStream, encryptionKey))
					{
						using (BinaryReader reader = new BinaryReader(input))
						{
							_onlyReadProperties = onlyReadProperties;
							saveDocument.ReadBinary(reader);
							return saveDocument;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error reading savegame: " + ex.Message);
			return null;
		}
	}

	public byte[] ToRawBytes()
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (BinaryWriter writer = new BinaryWriter(memoryStream))
			{
				WriteBinary(writer);
			}
			return memoryStream.GetBuffer();
		}
	}

	public static SaveDocument FromRawBytes(byte[] data)
	{
		using (MemoryStream input = new MemoryStream(data))
		{
			using (BinaryReader reader = new BinaryReader(input))
			{
				_onlyReadProperties = false;
				SaveDocument saveDocument = new SaveDocument();
				saveDocument.ReadBinary(reader);
				return saveDocument;
			}
		}
	}
}
