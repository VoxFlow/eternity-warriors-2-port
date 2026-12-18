using System;
using Glu.Plugins.AAds.Implementation;
using Glu.Plugins.AAds.Utils;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds
{
	public class SponsorPay
	{
		private static SingletonHelper2<ISponsorPay> singleton = new SingletonHelper2<ISponsorPay>();

		public static bool Initialized
		{
			get
			{
				return singleton.Initialized;
			}
		}

		public static bool Supported
		{
			get
			{
				return singleton.CallIfInitialized(false, (ISponsorPay i) => i.Supported);
			}
		}

		public static event EventHandler<RewardsReceivedEventArgs> RewardsReceived
		{
			add
			{
				WorkaroundAddQueryRewardsCompleted(value);
			}
			remove
			{
				singleton.CallIfInitialized(delegate(ISponsorPay i)
				{
					i.RewardsReceived -= value;
				});
			}
		}

		public static void Init()
		{
			singleton.AssertNotInitialized();
			bool flag = false;
			bool flag2 = false;
			flag2 = true;
			ISponsorPay sponsorPay = null;
			if (flag2)
			{
				string text = ((!EW2Shipped.DebugBuild) ? "LIVE" : "STAGE");
				string key = "SPONSOR_PAY_APPID_" + text;
				string key2 = "SPONSOR_PAY_SECURITY_TOKEN_" + text;
				string property = AJavaTools.Properties.GetProperty(key);
				string property2 = AJavaTools.Properties.GetProperty(key2);
				if (!property.IsEmpty() && !property2.IsEmpty())
				{
					sponsorPay = new AndroidSponsorPay(AJavaTools.GetPluginsGameObject(), property, property2, "Glu Credits");
				}
				else
				{
					flag = true;
				}
			}
			if (sponsorPay == null)
			{
				if (!flag)
				{
					throw new NotSupportedException("Platform is not supported");
				}
				sponsorPay = new DummySponsorPay();
			}
			Init(sponsorPay);
		}

		public static void Init(ISponsorPay impl)
		{
			if (impl == null)
			{
				throw new ArgumentNullException("impl");
			}
			singleton.Init(impl, delegate
			{
				impl.Init();
				singleton.AutoDestroy(AJavaTools.GetPluginsGameObject());
			});
		}

		public static void Destroy()
		{
			singleton.Destroy();
		}

		public static void LaunchOfferWall()
		{
			singleton.Call(delegate(ISponsorPay i)
			{
				i.LaunchOfferWall();
			});
		}

		public static void QueryRewards()
		{
			singleton.Call(delegate(ISponsorPay i)
			{
				i.QueryRewards();
			});
		}

		public static void ActionComplete(string actionId)
		{
			singleton.Call(delegate(ISponsorPay i)
			{
				i.ActionComplete(actionId);
			});
		}

		private static void WorkaroundAddQueryRewardsCompleted(EventHandler<RewardsReceivedEventArgs> handler)
		{
			singleton.Initializing += delegate(ISponsorPay i)
			{
				i.RewardsReceived += handler;
			};
		}
	}
}
