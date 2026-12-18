using System;
using UnityEngine;

public class CInAppPurchaseAndroid : ICInAppPurchase
{
	private IntPtr m_gluGoogleIAP;

	private IntPtr m_buyProductMethod;

	private IntPtr m_isIAPSupportedMethod;

	private IntPtr m_getTransactionStatusMethod;

	private IntPtr m_retrieveProductMethod;

	private IntPtr m_onIAPDestroyMethod;

	private CInAppPurchaseProduct[] m_validProducts;

	public CInAppPurchaseAndroid()
	{
		m_gluGoogleIAP = IntPtr.Zero;
		m_buyProductMethod = IntPtr.Zero;
		m_isIAPSupportedMethod = IntPtr.Zero;
		m_onIAPDestroyMethod = IntPtr.Zero;
	}

	~CInAppPurchaseAndroid()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (m_gluGoogleIAP != IntPtr.Zero)
		{
			AndroidJNI.CallVoidMethod(m_gluGoogleIAP, m_onIAPDestroyMethod, new jvalue[0]);
			AndroidJNI.DeleteGlobalRef(m_gluGoogleIAP);
		}
#else
#endif
	}

	public override void Init(string[] products, string marketPublicKey)
	{
	}

	public override CInAppPurchaseProduct[] GetAvailableProducts()
	{
		return m_validProducts;
	}

	public override void BuyProduct(string product)
	{
		if (m_validProducts != null)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			IntPtr intPtr = AndroidJNI.NewStringUTF(product);
			jvalue[] array = new jvalue[1];
			array[0].l = intPtr;
			AndroidJNI.CallVoidMethod(m_gluGoogleIAP, m_buyProductMethod, array);
			AndroidJNI.DeleteLocalRef(intPtr);
#else
#endif
		}
		else
		{
			Debug.LogError("[Glu IAP]BuyProduct() error: CInAppPurchase wasn't initialised. Call for CInAppPurchase.Init function first");
		}
	}

	public override bool IsTurnedOn()
	{
		return true;
	}

	public override bool IsAvailable()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (m_validProducts != null)
		{
			return AndroidJNI.CallBooleanMethod(m_gluGoogleIAP, m_isIAPSupportedMethod, new jvalue[0]);
		}
#else
#endif
		Debug.LogError("[Glu IAP]IsAvailable() error: CInAppPurchase wasn't initialised. Call for CInAppPurchase.Init function first");
		return false;
	}

	public override string RetrieveProduct()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (m_validProducts != null)
		{
			return AndroidJNI.CallStringMethod(m_gluGoogleIAP, m_retrieveProductMethod, new jvalue[0]);
		}
#else
#endif
		Debug.LogError("[Glu IAP]GetPurchaseTransactionStatus() error: CInAppPurchase wasn't initialised. Call for CInAppPurchase.Init function first");
		return null;
	}

	public override TRANSACTION_STATE GetPurchaseTransactionStatus()
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (m_validProducts != null)
		{
			return (TRANSACTION_STATE)AndroidJNI.CallIntMethod(m_gluGoogleIAP, m_getTransactionStatusMethod, new jvalue[0]);
		}
#else
#endif
		Debug.LogError("[Glu IAP]GetPurchaseTransactionStatus() error: CInAppPurchase wasn't initialised. Call for CInAppPurchase.Init function first");
		return TRANSACTION_STATE.NONE;
	}

	public override void LoadProductsData()
	{
	}

	public override void FinishCurTransaction()
	{
	}

	public override void VerifyReceiptCurTransaction()
	{
	}

	public override void UseSandboxVerifyReceiptUrl(bool bVal)
	{
	}

	public override void ResetStatus()
	{
	}

#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
	private string getJNIObjectClassName(IntPtr obj)
	{
		IntPtr intPtr = AndroidJNI.FindClass("java/lang/Class");
		IntPtr intPtr2 = AndroidJNI.FindClass("java/lang/Object");
		IntPtr methodID = AndroidJNI.GetMethodID(intPtr, "getName", "()Ljava/lang/String;");
		IntPtr methodID2 = AndroidJNI.GetMethodID(intPtr2, "getClass", "()Ljava/lang/Class;");
		IntPtr obj2 = AndroidJNI.CallObjectMethod(obj, methodID2, new jvalue[0]);
		string result = AndroidJNI.CallStringMethod(obj2, methodID, new jvalue[0]);
		AndroidJNI.DeleteLocalRef(obj2);
		AndroidJNI.DeleteLocalRef(intPtr2);
		AndroidJNI.DeleteLocalRef(intPtr);
		return result;
	}
#endif
}
