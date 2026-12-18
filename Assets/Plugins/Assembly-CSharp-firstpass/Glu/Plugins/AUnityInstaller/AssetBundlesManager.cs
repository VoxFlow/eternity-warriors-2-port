using UnityEngine;

namespace Glu.Plugins.AUnityInstaller
{
	public class AssetBundlesManager
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private static AndroidJavaClass unpacker;
#endif

		public static void Fixup(string uri, int version)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (unpacker == null)
			{
				unpacker = new AndroidJavaClass("com.glu.plugins.assetbundles.UnityUnpacker");
			}
			unpacker.CallStatic("fixup", uri, version);
#else
#endif
		}
	}
}
