using System.Collections;
using System.Collections.Generic;
using System.IO;

public class SaveArray : SaveValue, IEnumerable, IEnumerable<SaveValue>, IBinarizable
{
	private List<SaveValue> _items;

	public SaveValue this[int index]
	{
		get
		{
			return _items[index];
		}
	}

	public int Count
	{
		get
		{
			return _items.Count;
		}
	}

	public SaveArray()
	{
		_items = new List<SaveValue>();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(SaveValue val)
	{
		_items.Add(val);
	}

	public IEnumerator<SaveValue> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write((byte)2);
		writer.Write(_items.Count);
		foreach (SaveValue item in _items)
		{
			IBinarizable binarizable = item as IBinarizable;
			if (binarizable != null)
			{
				binarizable.WriteBinary(writer);
			}
		}
	}

	public void ReadBinary(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int type = reader.ReadByte();
			SaveValue saveValue = SaveValue.Instantiate(type);
			IBinarizable binarizable = saveValue as IBinarizable;
			if (binarizable != null)
			{
				binarizable.ReadBinary(reader);
				_items.Add(saveValue);
			}
		}
	}
}
