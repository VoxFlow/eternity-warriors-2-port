public abstract class ICInAppPurchase
{
	public enum TRANSACTION_STATE
	{
		NONE = 0,
		ACTIVE = 1,
		SUCCESS = 2,
		FAILED = 3,
		CANCELLED = 4,
		INTERRUPTED = 5
	}

	public enum VERIFY_RECEIPT_STATE
	{
		NONE = 0,
		ACTIVE = 1,
		SUCCESS = 2,
		FAILED = 3
	}

	protected const string DEBUG_TAG = "[Glu IAP]";

	private static ICInAppPurchase m_instance;

	public static ICInAppPurchase GetInstance()
	{
		if (m_instance == null)
		{
			m_instance = new CInAppPurchaseAndroid();
		}
		return m_instance;
	}

	public void Init(string[] products)
	{
		Init(products, null);
	}

	public abstract void Init(string[] products, string marketPublicKey);

	public abstract bool IsTurnedOn();

	public abstract bool IsAvailable();

	public abstract CInAppPurchaseProduct[] GetAvailableProducts();

	public abstract void BuyProduct(string product);

	public abstract string RetrieveProduct();

	public abstract TRANSACTION_STATE GetPurchaseTransactionStatus();

	public abstract void LoadProductsData();

	public abstract void FinishCurTransaction();

	public abstract void VerifyReceiptCurTransaction();

	public abstract void UseSandboxVerifyReceiptUrl(bool bVal);

	public abstract void ResetStatus();
}
