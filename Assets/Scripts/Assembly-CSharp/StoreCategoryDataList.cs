using UnityEngine;

public class StoreCategoryDataList : ScriptableObject
{
	public StoreCategoryData[] _categories;

	public StoreCategoryData[] Categories
	{
		get
		{
			return _categories;
		}
	}

	public string GetCategoryName(string categoryId)
	{
		StoreCategoryData[] categories = _categories;
		foreach (StoreCategoryData storeCategoryData in categories)
		{
			if (storeCategoryData.CategoryId == categoryId)
			{
				return storeCategoryData.CategoryName;
			}
		}
		return string.Empty;
	}
}
