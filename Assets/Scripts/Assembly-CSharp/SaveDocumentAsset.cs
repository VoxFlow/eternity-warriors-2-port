using UnityEngine;

public class SaveDocumentAsset : ScriptableObject
{
	[HideInInspector]
	public byte[] _data;

	public SaveDocument Document
	{
		get
		{
			return SaveDocument.FromRawBytes(_data);
		}
		set
		{
			_data = value.ToRawBytes();
		}
	}
}
