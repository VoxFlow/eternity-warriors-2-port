using UnityEngine;

namespace Glu.Plugins.AInAppPurchase.Dependencies
{
	public interface IAJavaTools
	{
		GameObject GetPluginsGameObject();

		bool IsTabletDevice();

		string GetBuildType();

		string GetTapjoyPpaSubscription();

		string GetApplicationPackageName();

		string GetApplicationPublicKey();

		string GetApplicationFilesPath();

		string GetApplicationVersionCode();
	}
}
