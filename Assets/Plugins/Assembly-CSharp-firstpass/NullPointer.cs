using System.Runtime.InteropServices;
using UnityEngine;

public class NullPointer
{
	[DllImport("nullptr")]
	private static extern void nullptr_init(string monopath);

	public static void Init()
	{
		nullptr_init(Application.dataPath + "/lib/libmono.so");
	}
}
