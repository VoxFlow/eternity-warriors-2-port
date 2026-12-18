using System;
using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AAds.Utils;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds.Implementation
{
	public sealed class AndroidKInvite : IDisposable, IKInvite
	{
		private readonly GameObject gameObject;

		private readonly string appKey;

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private AndroidJavaObject javaObject;
#endif

		private UnityEngine.Object component;

		public bool Supported
		{
			get
			{
				return true;
			}
		}

		public event EventHandler<RewardsReceivedEventArgs> RewardsReceived;

		public AndroidKInvite(GameObject gameObject, string appKey)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (appKey.IsEmpty())
			{
				throw new ArgumentException("appKey is empty");
			}
			this.gameObject = gameObject;
			this.appKey = appKey;
		}

		public void Init()
		{
			KInviteComponent kInviteComponent = gameObject.AddComponent<AAds_KInviteComponent>();
			kInviteComponent.Resumed += delegate
			{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				javaObject.CallSafe("startSession");
#else
#endif
			};
			kInviteComponent.Paused += delegate
			{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				javaObject.CallSafe("stopSession");
#else
#endif
			};
			kInviteComponent.RewardsReceived += OnRewardsReceived;
			component = kInviteComponent;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			javaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityKInvite", gameObject.name, appKey);
			javaObject.CallSafe("init");
#else
#endif
		}

		public void Dispose()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (javaObject != null)
			{
				javaObject.CallSafe("destroy");
				javaObject.Dispose();
				javaObject = null;
			}
#else
#endif
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
				component = null;
			}
		}

		public void Launch()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			javaObject.CallSafe("launch");
#else
#endif
		}

		public void QueryRewards()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			javaObject.CallSafe("queryRewards");
#else
#endif
		}

		public void Confirm(IReward reward)
		{
			if (reward == null)
			{
				throw new ArgumentNullException("reward");
			}
			if (!(reward is InviteReward))
			{
				throw new ArgumentException("Unknown reward type");
			}
			InviteReward inviteReward = (InviteReward)reward;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			javaObject.CallSafe("confirm", inviteReward.Id);
#else
#endif
		}

		private void OnRewardsReceived(string message)
		{
			if (message == null)
			{
				return;
			}
			IList<string> source = SerializationUtils.SplitPipeSeparatedString(message);
			IList<IReward> rewards = (from r in source
				select r.Trim() into r
				where !r.IsEmpty()
				select r).Select((Func<string, IReward>)delegate(string r)
			{
				IList<string> list = r.Split(';');
				if (list.Count < 2)
				{
					throw new ArgumentException("Invalid reward: {0}".Fmt(r));
				}
				return new InviteReward(this, list[0], "kinvite", int.Parse(list[1]), "hc");
			}).ToList();
			this.RewardsReceived.Raise(this, RewardsReceivedEventArgs.CreateSuccessful(rewards));
		}
	}
}
