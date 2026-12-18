using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AInAppPurchase.Dependencies;
using Glu.Plugins.AInAppPurchase.Utils;
using UnityEngine;

namespace Glu.Plugins.AInAppPurchase
{
	public class InAppPurchaseProperties
	{
		private class PlayHavenProxy : IPlayHaven
		{
			public string ResolutionSuccess
			{
				get
				{
					return "buy";
				}
			}

			public string ResolutionCancel
			{
				get
				{
					return "cancel";
				}
			}

			public string ResolutionError
			{
				get
				{
					return "error";
				}
			}

			public void ReportResolution(string sku, int count, string code)
			{
				global::AAds.PlayHaven.ReportResolution(sku, count, code);
			}
		}

		private class TapjoyProxy : ITapjoy
		{
			public void ActionComplete(string actionId)
			{
				global::AAds.Tapjoy.ActionComplete(actionId);
			}
		}

		private class FlurryProxy : IFlurry
		{
			public void LogEvent(string eventId, IList<string> args)
			{
				string[] parameters = ((args == null) ? new string[0] : args.ToArray());
				AStats.Flurry.LogEvent(eventId, parameters);
			}
		}

		private class KontagentProxy : IKontagent
		{
			public void LogEvent(string eventId, IList<string> args)
			{
				string[] parameters = ((args == null) ? new string[0] : args.ToArray());
				AStats.Kontagent.LogEvent(eventId, parameters);
			}
		}

		private class MobileAppTrackingProxy : IMobileAppTracking
		{
			public void TrackRevenue(string eventId, double price, string currency)
			{
				AStats.MobileAppTracking.RevenueTracking(eventId, price, currency);
			}

			public void TrackPurchase(string eventId, double price, string currency, string data, string signature)
			{
				AStats.MobileAppTracking.RevenueTracking(eventId, price, currency, data, signature);
			}
		}

		private class AJavaToolsProxy : IAJavaTools
		{
			public GameObject GetPluginsGameObject()
			{
				return AJavaTools.GetPluginsGameObject();
			}

			public bool IsTabletDevice()
			{
				return AJavaTools.DeviceInfo.IsTablet();
			}

			public string GetBuildType()
			{
				return AJavaTools.Properties.GetBuildType();
			}

			public string GetTapjoyPpaSubscription()
			{
				return AJavaTools.Properties.GetTapjoyPPASubscription();
			}

			public string GetApplicationPackageName()
			{
				return AJavaTools.GameInfo.GetPackageName();
			}

			public string GetApplicationPublicKey()
			{
				return AJavaTools.Properties.GetAppPublicKey();
			}

			public string GetApplicationFilesPath()
			{
				return AJavaTools.GameInfo.GetFilesPath();
			}

			public string GetApplicationVersionCode()
			{
				return AJavaTools.GameInfo.GetVersionName();
			}
		}

		private string _storeType;

		private string _dynamicPropertiesPath;

		private GameObject _gameObject;

		public bool MobileAppTrackingRevenueTracking { get; set; }

		public bool FlurryStatistics { get; set; }

		public bool KontagentStatistics { get; set; }

		public bool PlayHavenVirtualGoodPromotion { get; set; }

		public bool TapjoySubscriptionPayPerAction { get; set; }

		public string StoreType
		{
			get
			{
				return _storeType;
			}
			set
			{
				Contract.RequiresNotNull(value, "value");
				_storeType = value;
			}
		}

		public GameObject GameObject
		{
			get
			{
				return _gameObject;
			}
			set
			{
				Contract.RequiresNotNull(value, "value");
				_gameObject = value;
			}
		}

		public string DynamicPropertiesPath
		{
			get
			{
				return _dynamicPropertiesPath;
			}
			set
			{
				Contract.RequiresNotNull(value, "value");
				_dynamicPropertiesPath = value;
			}
		}

		public DependencyManager DependencyManager { get; set; }

		public InAppPurchaseProperties()
		{
			DependencyManager = new DependencyManager
			{
				AJavaTools = new AJavaToolsProxy(),
				Flurry = new FlurryProxy(),
				Kontagent = new KontagentProxy(),
				MobileAppTracking = new MobileAppTrackingProxy(),
				PlayHaven = new PlayHavenProxy(),
				Tapjoy = new TapjoyProxy()
			};
			MobileAppTrackingRevenueTracking = true;
			FlurryStatistics = true;
			KontagentStatistics = true;
			PlayHavenVirtualGoodPromotion = true;
			TapjoySubscriptionPayPerAction = true;
			StoreType = DependencyManager.AJavaTools.GetBuildType();
			DynamicPropertiesPath = string.Format("{0}/properties-{1}.dat", DependencyManager.AJavaTools.GetApplicationFilesPath(), DependencyManager.AJavaTools.GetApplicationVersionCode());
			GameObject = DependencyManager.AJavaTools.GetPluginsGameObject();
		}
	}
}
