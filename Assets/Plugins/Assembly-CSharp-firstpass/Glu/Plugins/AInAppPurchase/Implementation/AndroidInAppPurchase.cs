using System;
using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AMiscUtils;
using Glu.Plugins.AUnityInstaller;
using UnityEngine;

namespace Glu.Plugins.AInAppPurchase.Implementation
{
	public class AndroidInAppPurchase : AbstractInAppPurchase
	{
		private Glu.Plugins.AMiscUtils.Logger _log;

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		private AndroidJavaObject _javaObject;
#endif

		private GameObject _gameObject;

		private AIAP_AndroidInAppPurchaseComponent _component;

		private string _buildType;

		private bool _debug;

		private string _appKey;

		private string _dynamicPropertiesPath;

		public AndroidInAppPurchase(GameObject gameObject, string buildType, bool debug, string appKey, string dynamicPropertiesPath)
		{
			_log = new Glu.Plugins.AMiscUtils.Logger("AInAppPurchase.Android");
			_gameObject = gameObject;
			_buildType = buildType;
			_debug = debug;
			_appKey = appKey;
			_dynamicPropertiesPath = dynamicPropertiesPath;
		}

		private static string Get(IList<string> li, int index)
		{
			string text = li[index];
			return text.IsEmpty() ? null : text;
		}

		private static ResponseOrigin ParseResponseOrigin(string value)
		{
			return (ResponseOrigin)int.Parse(value);
		}

		protected override void RequestPurchaseCore(string sku, ItemType type, string developerPayload)
		{
			string text = developerPayload ?? string.Empty;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("requestPurchase", sku, (int)type, text);
#else
#endif
		}

		protected override void QueryOwnedItemsCore()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("queryOwnedItems");
#else
#endif
		}

		protected override void QueryStoreItemsCore(IList<string> skus)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject.CallSafe("queryStoreItems", false, skus.ToArray());
#else
#endif
		}

		protected override void ConfirmCore(Receipt receipt)
		{
			_log.D("Confirm(token={0}, sku={1}, type={2})", receipt.Token, receipt.Sku, receipt.Type);
			if (!receipt.Token.IsEmpty())
			{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				_javaObject.CallSafe("confirm", receipt.Token, receipt.Sku, (int)receipt.Type);
#else
#endif
			}
		}

		protected override bool IsSupportedCore(StoreCapability capability)
		{
			switch (capability)
			{
			case StoreCapability.Billing:
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				return _javaObject.CallSafe<bool>("isBillingSupported", new object[0]);
#else
				return true;
#endif
			case StoreCapability.Subscriptions:
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				return _javaObject.CallSafe<bool>("areSubscriptionsSupported", new object[0]);
#else
				return true;
#endif
			case StoreCapability.QueryStoreItems:
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				return _javaObject.CallSafe<bool>("isQueryStoreItemsSupported", new object[0]);
#else
				return true;
#endif
			case StoreCapability.UserCanChooseAmount:
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
				return _javaObject.CallSafe<bool>("isUserCanChooseAmountSupported", new object[0]);
#else
				return false;
#endif
			default:
				throw new ArgumentOutOfRangeException("Unknown capability {0}".Fmt(capability));
			}
		}

		protected override string GetUserIdCore()
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			return _javaObject.CallSafe<string>("getUserId", new object[0]);
#else
			return null;
#endif
		}

		protected override void InitCore()
		{
			_component = _gameObject.AddComponent<AIAP_AndroidInAppPurchaseComponent>();
			_component.SetImplementation(this);
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			_javaObject = JniUtils.Instantiate("com.glu.plugins.ainapppurchase.unity.UnityAInAppPurchase", _gameObject.name, _buildType, _debug, _appKey, _dynamicPropertiesPath);
			_javaObject.CallSafe("init");
			using (AndroidJavaObject androidJavaObject = _javaObject.CallSafe<AndroidJavaObject>("getActivityListener", new object[0]))
			{
				UnityLauncherActivity.AddListener("com.glu.plugins.ainapppurchase.AInAppPurchase", androidJavaObject.GetRawObject());
			}
#else
			Glu.Plugins.OffDevice.SdkDesktop.SendMessageNextFrame(_component, _gameObject.name, "OnInAppPurchaseFailed", "Unable to bind to billing service");
#endif
		}

		protected override void Dispose(bool disposing)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (_javaObject != null)
			{
				_javaObject.CallSafe("destroy");
				_javaObject.Dispose();
				_javaObject = null;
			}
#else
#endif
			if (_component != null)
			{
				UnityEngine.Object.Destroy(_component);
				_component = null;
			}
		}

		internal void OnConnected(string message)
		{
			ConnectionStatusChangedEventArgs e = new ConnectionStatusChangedEventArgs(true, IsSupportedCore(StoreCapability.Billing), IsSupportedCore(StoreCapability.Subscriptions), GetUserIdCore());
			RaiseConnectionStatusChangedEvent(e);
		}

		internal void OnFailed(string message)
		{
			ConnectionStatusChangedEventArgs e = new ConnectionStatusChangedEventArgs(ResponseStatus.Failed, message);
			RaiseConnectionStatusChangedEvent(e);
		}

		internal void OnPurchaseSuccessful(string message)
		{
			IList<string> args = message.Split('|');
			ReceiptBuilder receiptBuilder = ParseReceipt(args);
			receiptBuilder.Status = ReceiptStatus.Unknown;
			ReceiptReceivedEventArgs e = ReceiptReceivedEventArgs.CreateUnknown(receiptBuilder.Build(), receiptBuilder.ResponseOrigin);
			RaiseReceiptReceivedEvent(e);
		}

		internal void OnPurchasePending(string message)
		{
			IList<string> li = message.Split('|');
			int num = 0;
			string token = Get(li, num++);
			string sku = Get(li, num++);
			string value = Get(li, num++);
			PurchasePendingEventArgs e = new PurchasePendingEventArgs(token, sku, ParseResponseOrigin(value));
			RaisePurchasePendingEvent(e);
		}

		internal void OnPurchaseRejected(string message)
		{
			IList<string> args = message.Split('|');
			ReceiptBuilder receiptBuilder = ParseReceipt(args);
			receiptBuilder.Status = ReceiptStatus.Rejected;
			Exception failure = new Exception("Rejected by plugin");
			ReceiptReceivedEventArgs e = ReceiptReceivedEventArgs.CreateRejected(failure, receiptBuilder.Build(), receiptBuilder.ResponseOrigin);
			RaiseReceiptReceivedEvent(e);
		}

		internal void OnPurchaseFailed(string message)
		{
			IList<string> li = message.Split('|');
			int num = 0;
			string message2 = Get(li, num++);
			string token = Get(li, num++);
			string sku = Get(li, num++);
			string value = Get(li, num++);
			ReceiptReceivedEventArgs e = ReceiptReceivedEventArgs.CreateFailed(new Exception(message2), token, sku, ParseResponseOrigin(value));
			RaiseReceiptReceivedEvent(e);
		}

		internal void OnPurchaseCancelled(string message)
		{
			RaiseReceiptReceivedEvent(ReceiptReceivedEventArgs.CreateCancelled(message));
		}

		internal void OnQueryOwnedItemsSuccessful(string message)
		{
			IList<string> args = message.Split('|');
			ReceiptBuilder receiptBuilder = ParseReceipt(args);
			receiptBuilder.Status = ReceiptStatus.Unknown;
			RaiseReceiptReceivedEvent(ReceiptReceivedEventArgs.CreateUnknown(receiptBuilder.Build(), receiptBuilder.ResponseOrigin));
		}

		internal void OnQueryStoreItemsSuccessful(string message)
		{
			IList<string> list = message.Split('|');
			List<ItemDescription> list2 = new List<ItemDescription>(list.Count);
			foreach (string item in list)
			{
				if (!item.IsEmpty())
				{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
					string text = _javaObject.CallSafe<string>("getPrice", new object[1] { item });
#else
					string text = null;
#endif
					if (!text.IsEmpty())
					{
						ItemDescriptionBuilder itemDescriptionBuilder = new ItemDescriptionBuilder();
						itemDescriptionBuilder.Sku = item;
						itemDescriptionBuilder.Price = text;
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
						itemDescriptionBuilder.Title = _javaObject.CallSafe<string>("getTitle", new object[1] { item });
						itemDescriptionBuilder.Description = _javaObject.CallSafe<string>("getDescription", new object[1] { item });
						itemDescriptionBuilder.Type = (ItemType)_javaObject.CallSafe<int>("getType", new object[1] { item });
#else
						itemDescriptionBuilder.Title = null;
						itemDescriptionBuilder.Description = null;
						itemDescriptionBuilder.Type = ItemType.Unknown;
#endif
						ItemDescriptionBuilder itemDescriptionBuilder2 = itemDescriptionBuilder;
						list2.Add(itemDescriptionBuilder2.Build());
					}
				}
			}
			StoreItemsReceivedEventArgs e = new StoreItemsReceivedEventArgs(list, list2);
			RaiseStoreItemsReceivedEvent(e);
		}

		internal void OnQueryStoreItemsFailed(string message)
		{
			StoreItemsReceivedEventArgs e = new StoreItemsReceivedEventArgs(ResponseStatus.Failed, message);
			RaiseStoreItemsReceivedEvent(e);
		}

		private ReceiptBuilder ParseReceipt(IList<string> args)
		{
			int num = 0;
			string token = Get(args, num++);
			string sku = Get(args, num++);
			string text = Get(args, num++);
			string data = Get(args, num++);
			string signature = Get(args, num++);
			string s = Get(args, num++);
			string s2 = Get(args, num++);
			string value = Get(args, num++);
			int num2 = int.Parse(s);
			ItemType type = (ItemType)num2;
			ReceiptBuilder receiptBuilder = new ReceiptBuilder();
			receiptBuilder.Token = token;
			receiptBuilder.Sku = sku;
			receiptBuilder.DeveloperPayload = ((!text.IsEmpty()) ? text : null);
			receiptBuilder.Data = data;
			receiptBuilder.Signature = signature;
			receiptBuilder.Type = type;
			receiptBuilder.Amount = int.Parse(s2);
			receiptBuilder.ResponseOrigin = ParseResponseOrigin(value);
			return receiptBuilder;
		}
	}
}
