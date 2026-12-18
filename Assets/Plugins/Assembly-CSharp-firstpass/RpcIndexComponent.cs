using UnityEngine;

public class RpcIndexComponent : MonoBehaviour
{
	public string[] RpcIndex;

	public void Awake()
	{
		EW2U4DontDestroy.Apply(this);
	}

	public byte GetShortcut(string method)
	{
		for (int i = 0; i < RpcIndex.Length; i++)
		{
			string text = RpcIndex[i];
			if (text.Equals(method))
			{
				return (byte)i;
			}
		}
		return byte.MaxValue;
	}
}
