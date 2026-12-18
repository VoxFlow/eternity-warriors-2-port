using UnityEngine;

public class StoreFilterHandler : MonoBehaviour
{
	public SpriteText _filterName;

	public UIButton _filterButton;

	public void SetInfo(StoreCategoryData data)
	{
		string text = LanguageTextManager.GetString(data.CategoryName);
		_filterName.Text = text;
	}
}
