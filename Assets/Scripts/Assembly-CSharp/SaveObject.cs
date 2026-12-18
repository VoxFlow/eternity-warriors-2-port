using System.Collections;
using System.Collections.Generic;
using System.IO;

public class SaveObject : SaveValue, IEnumerable, IEnumerable<KeyValuePair<string, SaveValue>>, IBinarizable
{
	private Dictionary<string, SaveValue> _items;

	public SaveValue this[string key]
	{
		get
		{
			SaveValue value;
			if (_items.TryGetValue(key, out value))
			{
				return value;
			}
			return null;
		}
		set
		{
			_items[key] = value;
		}
	}

	public SaveObject()
	{
		_items = new Dictionary<string, SaveValue>();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool Has(string key)
	{
		return _items.ContainsKey(key);
	}

	public IEnumerator<KeyValuePair<string, SaveValue>> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write((byte)1);
		writer.Write(_items.Count);
		foreach (KeyValuePair<string, SaveValue> item in _items)
		{
			IBinarizable binarizable = item.Value as IBinarizable;
			if (binarizable != null)
			{
				writer.Write(item.Key);
				binarizable.WriteBinary(writer);
			}
		}
	}

	public void ReadBinary(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string key = reader.ReadString();
			int type = reader.ReadByte();
			SaveValue saveValue = SaveValue.Instantiate(type);
			IBinarizable binarizable = saveValue as IBinarizable;
			if (binarizable != null)
			{
				binarizable.ReadBinary(reader);
				_items[key] = saveValue;
			}
		}
	}
}
