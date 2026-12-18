using Glu.Plugins.AInAppPurchase.Implementation;
using UnityEngine;

internal class AIAP_AndroidInAppPurchaseComponent : MonoBehaviour
{
	private AndroidInAppPurchase _impl;

	public void SetImplementation(AndroidInAppPurchase impl)
	{
		_impl = impl;
	}

	private void OnInAppPurchaseConnected(string message)
	{
		_impl.OnConnected(message);
	}

	private void OnInAppPurchaseFailed(string message)
	{
		_impl.OnFailed(message);
	}

	private void OnInAppPurchasePurchasePending(string message)
	{
		_impl.OnPurchasePending(message);
	}

	private void OnInAppPurchasePurchaseSuccessful(string message)
	{
		_impl.OnPurchaseSuccessful(message);
	}

	private void OnInAppPurchasePurchaseRejected(string message)
	{
		_impl.OnPurchaseRejected(message);
	}

	private void OnInAppPurchasePurchaseCancelled(string message)
	{
		_impl.OnPurchaseCancelled(message);
	}

	private void OnInAppPurchasePurchaseFailed(string message)
	{
		_impl.OnPurchaseFailed(message);
	}

	private void OnInAppPurchaseQueryStoreItemsSuccessful(string message)
	{
		_impl.OnQueryStoreItemsSuccessful(message);
	}

	private void OnInAppPurchaseQueryStoreItemsFailed(string message)
	{
		_impl.OnQueryStoreItemsFailed(message);
	}

	private void OnInAppPurchaseQueryOwnedItemsSuccessful(string message)
	{
		_impl.OnQueryOwnedItemsSuccessful(message);
	}
}
