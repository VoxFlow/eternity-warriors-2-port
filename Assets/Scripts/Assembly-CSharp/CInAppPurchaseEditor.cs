using System.Collections.Generic;
using System.Threading;

public class CInAppPurchaseEditor : ICInAppPurchase
{
	private bool isProductListInitialized;

	private List<CInAppPurchaseProduct> validProductList;

	private Timer timer;

	private TRANSACTION_STATE transactionState;

	private List<string> productToBuy = new List<string>();

	public override void Init(string[] products, string marketPublicKey)
	{
		isProductListInitialized = false;
		validProductList = new List<CInAppPurchaseProduct>();
		foreach (string arg in products)
		{
			string format = "<UnityIAP_Key=Product><UnityIAP_Key=ProductIdentifier>{0}</UnityIAP_Key><UnityIAP_Key=Price>{1}</UnityIAP_Key><UnityIAP_Key=CurrencySymbol>{2}</UnityIAP_Key></UnityIAP_Key>";
			validProductList.Add(new CInAppPurchaseProduct(string.Format(format, arg, "4.99", '$')));
		}
	}

	public override CInAppPurchaseProduct[] GetAvailableProducts()
	{
		if (isProductListInitialized)
		{
			return validProductList.ToArray();
		}
		timer = new Timer(validateProductList, null, 5000, 0);
		return null;
	}

	public override void BuyProduct(string product)
	{
		transactionState = TRANSACTION_STATE.ACTIVE;
		timer = new Timer(buyProductCallback, product, 5000, 0);
	}

	public override bool IsTurnedOn()
	{
		return true;
	}

	public override bool IsAvailable()
	{
		return true;
	}

	public override string RetrieveProduct()
	{
		string result = null;
		if (productToBuy.Count > 0)
		{
			result = productToBuy[0];
			productToBuy.RemoveAt(0);
		}
		return result;
	}

	public override TRANSACTION_STATE GetPurchaseTransactionStatus()
	{
		return transactionState;
	}

	private void validateProductList(object obj)
	{
		isProductListInitialized = true;
		timer = null;
	}

	private void buyProductCallback(object obj)
	{
		int num = -1;
		for (int i = 0; i < validProductList.Count; i++)
		{
			if (string.Compare(validProductList[i].GetProductIdentifier(), obj as string, false) == 0)
			{
				num = i;
				break;
			}
		}
		switch (num)
		{
		case -1:
		case 1:
			transactionState = TRANSACTION_STATE.FAILED;
			break;
		case 2:
			transactionState = TRANSACTION_STATE.CANCELLED;
			break;
		default:
			transactionState = TRANSACTION_STATE.SUCCESS;
			productToBuy.Add(obj as string);
			break;
		}
		timer = null;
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
		transactionState = TRANSACTION_STATE.NONE;
	}
}
