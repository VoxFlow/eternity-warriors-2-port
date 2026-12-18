using UnityEngine;

public class Logger : MonoBehaviour
{
	private static bool CombatControllerFlag;

	private static bool EnemyManagerFlag;

	private static bool EnemyDataManagerFlag;

	private static bool LevelManagerFlag;

	private static bool MapManagerFlag;

	private static bool AllInputFlag;

	private static bool GameManagerFlag;

	private static bool NetworkFlag;

	private static bool FlurryFlag;

	private static bool TapjoyFlag;

	private static bool MobileAppTrackingFlag;

	private static bool StoreDataFlg;

	private static bool GiftDataFlg;

	private static bool PushDataFlg;

	private static bool IAPPurchasedDataFlg;

	private static bool NormalFlag = true;

	private static bool AirPlayFlag;

	private static bool AdColonyFlag;

	private static bool PvPBattleFlag;

	private static bool PvPLobbyFlag;

	private static bool HandCtrlFlag;

	public static void logError(LOG_TYPE type, object message)
	{
		log(type, message, true);
	}

	public static void log(LOG_TYPE type, object message)
	{
		log(type, message, false);
	}

	public static void log(LOG_TYPE type, object message, bool isError)
	{
		if (isError)
		{
			Debug.LogError(string.Concat("<", type, ">: ", message));
		}
		else if ((type != LOG_TYPE.CombatController || CombatControllerFlag) && (type != LOG_TYPE.EnemyManager || EnemyManagerFlag) && (type != LOG_TYPE.EnemyDataManager || EnemyDataManagerFlag) && (type != LOG_TYPE.LevelManager || LevelManagerFlag) && (type != LOG_TYPE.MapManager || MapManagerFlag) && (type != LOG_TYPE.AllInput || AllInputFlag) && (type != LOG_TYPE.GameManager || GameManagerFlag) && (type != LOG_TYPE.NetworkDebug || NetworkFlag) && (type != LOG_TYPE.Flurry || FlurryFlag) && (type != LOG_TYPE.Tapjoy || TapjoyFlag) && (type != LOG_TYPE.Normal || NormalFlag) && (type != LOG_TYPE.MobileAppTracking || MobileAppTrackingFlag) && (type != LOG_TYPE.StoreData || StoreDataFlg) && (type != LOG_TYPE.GiftData || GiftDataFlg) && (type != LOG_TYPE.PushData || PushDataFlg) && (type != LOG_TYPE.IAPPurchasedData || IAPPurchasedDataFlg) && (type != LOG_TYPE.AirPlay || AirPlayFlag) && (type != LOG_TYPE.AdColony || AdColonyFlag) && (type != LOG_TYPE.PvPBattle || PvPBattleFlag) && (type != LOG_TYPE.PvPLobby || PvPLobbyFlag) && (type != LOG_TYPE.HandCtrl || HandCtrlFlag))
		{
			Debug.Log(string.Concat("<", type, ">: ", message));
		}
	}
}
