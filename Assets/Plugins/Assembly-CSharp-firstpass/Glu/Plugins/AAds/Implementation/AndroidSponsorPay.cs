using System;
using Glu.Plugins.AMiscUtils;
using UnityEngine;

namespace Glu.Plugins.AAds.Implementation
{
	public sealed class AndroidSponsorPay : IDisposable, ISponsorPay
	{
		private readonly GameObject _gameObject;

		private readonly string _appId;

		private readonly string _securityToken;

		private readonly string _currencyName;

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private AndroidJavaObject _javaObject;
#endif

		private MonoBehaviour _component;

		public bool Supported
		{
			get
			{
				return true;
			}
		}

		public event EventHandler<RewardsReceivedEventArgs> RewardsReceived;

		public AndroidSponsorPay(GameObject gameObject, string appId, string securityToken, string currencyName)
		{
			_gameObject = gameObject;
			_appId = appId;
			_securityToken = securityToken;
			_currencyName = currencyName;
		}

		public void Init()
		{
			SponsorPayComponent sponsorPayComponent = (SponsorPayComponent)(_component = _gameObject.AddComponent<AAds_SponsorPayComponent>());
			sponsorPayComponent.Resumed += StartSession;
			sponsorPayComponent.RewardsReceived += OnRewardsReceived;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			using (AndroidJavaClass cls = JniUtils.FindClass("com.glu.plugins.aads.AAdsFactory"))
			{
				using (AndroidJavaObject androidJavaObject = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnityPlatformEnvironment"))
				{
					using (AndroidJavaObject androidJavaObject2 = JniUtils.Instantiate("com.glu.plugins.aads.unity.UnitySponsorPayCallbacks", _gameObject.name))
					{
						_javaObject = cls.CallStaticSafe<AndroidJavaObject>("newSponsorPay", new object[6]
						{
							androidJavaObject,
							androidJavaObject2,
							_appId,
							string.Empty,
							_securityToken,
							_currencyName
						});
					}
				}
			}
			_javaObject.CallSafe("init");
#else
#endif
			StartSession();
		}

		public void Dispose()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (_javaObject != null)
			{
				AndroidJavaObject javaObject = _javaObject;
				_javaObject = null;
				javaObject.CallSafe("destroy");
				javaObject.Dispose();
			}
#else
#endif
			if (_component != null)
			{
				UnityEngine.Object.Destroy(_component);
				_component = null;
			}
			this.RewardsReceived = null;
		}

		public void LaunchOfferWall()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("launchOfferWall");
#else
#endif
		}

		public void QueryRewards()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("queryRewards");
#else
#endif
		}

		public void ActionComplete(string actionId)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("reportActionCompletion", actionId);
#else
#endif
		}

		private void StartSession()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("startSession");
#else
#endif
		}

		private void OnRewardsReceived(string message)
		{
			int result;
			if (int.TryParse(message, out result))
			{
				SimpleReward reward = new SimpleReward("sponsorpay", result, "hc");
				this.RewardsReceived.Raise(this, RewardsReceivedEventArgs.CreateSuccessful(reward));
			}
			else
			{
				Debug.LogError("Unable to parse string to int, points str = " + message);
			}
		}
	}
}
