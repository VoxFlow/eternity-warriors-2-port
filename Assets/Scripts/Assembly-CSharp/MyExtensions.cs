using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MyExtensions
{
	public static IEnumerable<T> AsRandom<T>(this IList<T> list)
	{
		int[] indices = Enumerable.Range(0, list.Count).ToArray();
		for (int i = 0; i < list.Count; i++)
		{
			int position = Random.Range(i, list.Count);
			yield return list[indices[position]];
			indices[position] = indices[i];
		}
	}
}
