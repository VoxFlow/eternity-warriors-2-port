using System;

[Serializable]
public class ItemPack
{
	public string _itemID;

	public int _count;

	public string ItemID
	{
		get
		{
			return _itemID;
		}
	}

	public int Count
	{
		get
		{
			return _count;
		}
	}
}
