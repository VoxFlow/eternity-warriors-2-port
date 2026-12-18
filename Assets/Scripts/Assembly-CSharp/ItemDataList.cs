using UnityEngine;

public class ItemDataList : ScriptableObject
{
	public ItemData[] _items;

	public Color _categoryColor = Color.white;

	public ItemData[] Items
	{
		get
		{
			return _items;
		}
	}

	public Color CategoryColor
	{
		get
		{
			return _categoryColor;
		}
	}
}
