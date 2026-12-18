using System;
using Glu.Plugins.AAds.Implementation;
using Glu.Plugins.AAds.Utils;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds
{
	public static class KInvite
	{
		private static SingletonHelper2<IKInvite> singleton = new SingletonHelper2<IKInvite>();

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
				return singleton.CallIfInitialized(false, (IKInvite i) => i.Supported);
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
				singleton.CallIfInitialized(delegate(IKInvite i)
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
			IKInvite iKInvite = null;
			if (flag2)
			{
				string property = AJavaTools.Properties.GetProperty((!EW2Shipped.DebugBuild) ? "KINVITE_KEY_LIVE" : "KINVITE_KEY_STAGE", string.Empty);
				if (!property.IsEmpty())
				{
					iKInvite = new AndroidKInvite(AJavaTools.GetPluginsGameObject(), property);
				}
				else
				{
					flag = true;
				}
			}
			if (iKInvite == null)
			{
				if (!flag)
				{
					throw new NotSupportedException("Platform is not supported");
				}
				iKInvite = new DummyKInvite();
			}
			Init(iKInvite);
		}

		public static void Init(IKInvite impl)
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

		public static void QueryRewards()
		{
			singleton.Call(delegate(IKInvite i)
			{
				i.QueryRewards();
			});
		}

		public static void Launch()
		{
			singleton.Call(delegate(IKInvite i)
			{
				i.Launch();
			});
		}

		private static void WorkaroundAddQueryRewardsCompleted(EventHandler<RewardsReceivedEventArgs> handler)
		{
			singleton.Initializing += delegate(IKInvite i)
			{
				i.RewardsReceived += handler;
			};
		}
	}
}
