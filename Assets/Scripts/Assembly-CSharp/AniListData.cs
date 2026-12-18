using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class AniListData : ScriptableObject
{
	public EW_Ani_Record[] _Ani_Record;

	private Hashtable _AniIdxTable;

	public Hashtable AniIdxTable
	{
		get
		{
			return _AniIdxTable;
		}
	}

	public void CreateHashtable()
	{
		if (_AniIdxTable != null)
		{
			return;
		}
		_AniIdxTable = new Hashtable();
		for (int i = 0; i < _Ani_Record.Length; i++)
		{
			for (int j = 0; j < _Ani_Record[i].AniName.Length; j++)
			{
				int hashCode = _Ani_Record[i].AniName[j].GetHashCode();
				string value = _Ani_Record[i].AniName[j];
				_AniIdxTable.Add(hashCode, value);
			}
		}
	}
}
