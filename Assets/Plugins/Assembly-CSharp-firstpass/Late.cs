using UnityEngine;

public class Late<T> where T : Object
{
	[Late("_id")]
	public T _target;

	public string _id;

	public T Target
	{
		get
		{
			return AssetId.Resolve(_target, _id);
		}
	}

	public static implicit operator T(Late<T> val)
	{
		return val.Target;
	}
}
