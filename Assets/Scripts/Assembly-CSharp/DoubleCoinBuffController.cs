using UnityEngine;

public class DoubleCoinBuffController : MonoBehaviour
{
	public SpriteBase _doubleCoinBuffBG;

	public SpriteText _doubleCoinBuffText;

	public SpriteText _doubleCoinBuffCountDownText;

	public SpriteBase _doubleXPBuffBG;

	public SpriteText _doubleXPBuffText;

	public SpriteText _doubleXPBuffCountDownText;

	private PromotionUI _xpUI;

	private PromotionUI _coinUI;

	private void Awake()
	{
		_xpUI = new PromotionUI(0, 0f, false, null);
		_xpUI.addFlag(_doubleXPBuffBG);
		_xpUI.addText(_doubleXPBuffText);
		_xpUI._timer = _doubleXPBuffCountDownText;
		_coinUI = new PromotionUI(0, 0f, false, null);
		_coinUI.addFlag(_doubleCoinBuffBG);
		_coinUI.addText(_doubleCoinBuffText);
		_coinUI._timer = _doubleCoinBuffCountDownText;
	}

	private void Start()
	{
		string text = " x" + (int)((double)(PromotionManager.Instance.CoinPromotion._ratio * 100f) + 0.1) + "%";
		_doubleCoinBuffText.Text = LanguageTextManager.GetString("IDS_NAME_COINS_PROMOTION") + text;
		text = " x" + (int)((double)(PromotionManager.Instance.XPPromotion._ratio * 100f) + 0.1) + "%";
		_doubleXPBuffText.Text = LanguageTextManager.GetString("IDS_EXP") + text;
		PromotionManager.Instance.XPPromotion.addUI(_xpUI);
		PromotionManager.Instance.CoinPromotion.addUI(_coinUI);
	}

	private void OnDestroy()
	{
		PromotionManager.Instance.XPPromotion.removeUI(_xpUI);
		PromotionManager.Instance.CoinPromotion.removeUI(_coinUI);
	}

	private void Update()
	{
	}
}
