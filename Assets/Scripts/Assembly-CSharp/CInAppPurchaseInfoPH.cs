public class CInAppPurchaseInfoPH
{
	private static CInAppPurchaseInfoPH m_instance;

	public static CInAppPurchaseInfoPH GetInstance()
	{
		if (m_instance == null)
		{
			m_instance = new CInAppPurchaseInfoPH();
		}
		return m_instance;
	}

	public string CheckProductPH()
	{
		return string.Empty;
	}

	public int StateInfoWithProductIdentifierPH(string product)
	{
		return 0;
	}

	public void RemoveInfoWithProductIdentifierPH(string product)
	{
	}
}
