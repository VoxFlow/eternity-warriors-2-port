using System;
using UnityEngine;

public static class AssetId
{
	public delegate UnityEngine.Object Resolver(string id, Type type);

	public static Resolver CurrentResolver;

	public static UnityEngine.Object FromId(string id, Type type)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		return CurrentResolver(id, type);
	}

	public static T FromId<T>(string id) where T : UnityEngine.Object
	{
		return FromId(id, typeof(T)) as T;
	}

	public static T Resolve<T>(T target, string id) where T : UnityEngine.Object
	{
		if (CurrentResolver != null)
		{
			return (!(target != null)) ? FromId<T>(id) : target;
		}
		return target;
	}
}
