using UnityEngine;

public class EW_CONST : MonoBehaviour
{
	public const bool LOGIC_KING = false;

	public const bool DEBUG_LOG_NETWORK = false;

	public const int MAX_DOT_FORSELF = 4;

	public const int MAX_DOT_ON_WEAPON = 8;

	public const int MAX_DOT_COUNT = 200;

	public const int MAX_DOT_TIME = 1;

	public const int MAX_DOT_SET_COUNT = 7;

	public const int PLANE_DAMPING = 5;

	public const float AIR_DAMPING = 1f;

	public const int MAX_WEAPON_HAVE = 4;

	public const int MAX_WEAPON_EQUIPT_SET = 2;

	public const int MAX_PLAYERS_COUNT = 2;

	public const int MAX_DEATHMACH_PLAYERS_COUNT = 4;

	public const int THREAT_TARGET_MAX = 5;

	public const int MAX_PARTICLE_PLAYER = 100;

	public const int RIGHT_HAND_STRING = 8;

	public const int LEFT_HAND_STRING = 7;

	public const float HITPOINT_ZERO = 0.01f;

	public const float DESTROT_TIME = 2f;

	public const int CONSOLE_RECORD_COUNT_MAX = 1000;

	public const float DANGEROUS_HP = 0.2f;

	public const int RND_POOL_LENGTH = 1000;

	public const int RND_POOL_LENGTH_2 = 100;

	public const string BurstlyPublisherID = "bFWNVNTB9ES8f3y8VLAwIA";

	public const string BurstlyZoneID = "0051102079105264488";

	public const string MobileAppTracking_ConversionKey = "74f8907d67c558da6a6968b1d639c805";

	public const string MobileAppTracking_AdvertiserID = "2376";

	public const string MD5_SCRAMBLING_CODE = "1eabe752c84051bf1dc6c777dce9845b";

	public const string Kontagent_ApiKey_Stage = "0bf3dd213b2c4007ae867b85348a0d53";

	public const string Kontagent_ApiKey_Live = "69f17aa33ff440f7910ef40e1998a877";

	private static int _base_damage_code = "Main".GetHashCode();

	public static int LAYER_PLAYER = 8;

	public static int LAYER_ENEMY = 9;

	public static int LAYER_PLAYER_WEAPON = 10;

	public static int LAYER_ENEMY_WEAPON = 11;

	public static int LAYER_PLANE = 12;

	public static int LAYER_LOOT = 13;

	public static int LAYER_NONE = 14;

	public static int LAYER_DIE = 15;

	public static int LAYER_LOW = 20;

	public static int LAYER_HIGH = 21;

	public static int LAYER_WEB = 25;

	public static int LAYER_PLAYER_2 = 26;

	public static int LAYER_PLAYER_WEAPON_2 = 27;

	public static int LAYER_XRAY = 30;

	public static uint LAYER_PLANE_MASK = (uint)(-1 & (1 << LAYER_PLANE));

	public static float[] DAMAGE_SCALE = new float[5] { 1f, 1f, 1f, 1f, 1f };

	private static EW_HIT_DAMAGE_TYPE[] _ew_hit_damage_set = new EW_HIT_DAMAGE_TYPE[5]
	{
		EW_HIT_DAMAGE_TYPE.PHYSICAL,
		EW_HIT_DAMAGE_TYPE.FIRE,
		EW_HIT_DAMAGE_TYPE.ICE,
		EW_HIT_DAMAGE_TYPE.THUNDER,
		EW_HIT_DAMAGE_TYPE.POISON
	};

	private static EW_HIT_DEFENCE_TYPE[] _ew_hit_defence_set = new EW_HIT_DEFENCE_TYPE[5]
	{
		EW_HIT_DEFENCE_TYPE.PHYSICAL,
		EW_HIT_DEFENCE_TYPE.FIRE,
		EW_HIT_DEFENCE_TYPE.ICE,
		EW_HIT_DEFENCE_TYPE.THUNDER,
		EW_HIT_DEFENCE_TYPE.POSION
	};

	private static EW_HIT_DOT_TYPE_SET[] _ew_hit_dot_set = new EW_HIT_DOT_TYPE_SET[7]
	{
		EW_HIT_DOT_TYPE_SET.UNVALID,
		EW_HIT_DOT_TYPE_SET.FREEZE,
		EW_HIT_DOT_TYPE_SET.FIRE,
		EW_HIT_DOT_TYPE_SET.BLOOD,
		EW_HIT_DOT_TYPE_SET.STUN,
		EW_HIT_DOT_TYPE_SET.POISON,
		EW_HIT_DOT_TYPE_SET.PARALYSIS
	};

	private static EW_HIT_DOT_TYPE_SET_VALUE[] _ew_hit_dot_value_set = new EW_HIT_DOT_TYPE_SET_VALUE[7]
	{
		EW_HIT_DOT_TYPE_SET_VALUE.UNVALID,
		EW_HIT_DOT_TYPE_SET_VALUE.FREEZE,
		EW_HIT_DOT_TYPE_SET_VALUE.FIRE,
		EW_HIT_DOT_TYPE_SET_VALUE.BLOOD,
		EW_HIT_DOT_TYPE_SET_VALUE.STUN,
		EW_HIT_DOT_TYPE_SET_VALUE.POISON,
		EW_HIT_DOT_TYPE_SET_VALUE.PARALYSIS
	};

	public static string[] ModelNode = new string[19]
	{
		"node_head", "node_left_shoulder", "node_right_shoulder", "node_left_bigarm", "node_right_bigarm", "node_left_forearm", "node_right_forearm", "node_left_weapon", "node_right_weapon", "node_left_weapon",
		"node_right_weapon", "node_breast", "node_belt", "node_left_thigh", "node_right_thigh", "node_left_kneecap", "node_right_kneecap", "node_left_foot", "node_right_foot"
	};

	public static int ATTACK_ID = 0;

	public static string PHOTON_CONNECT_VERSION_STAGE = "v_4.3.1_stage";

	public static string PHOTON_CONNECT_VERSION_LIVE = "v_4.3.1_live_" + Application.platform;

	public static int[] PGS_CONNECT_VERSION = new int[2] { 2600, 2950 };

	public static int PGS_PVP_SCALE_FACTOR = 100;

	public static string PVP_SERVER_STAGE_VERSION = "4.3.1";

	public static string PHOTON_SERVER_US = "glu-us.exitgamescloud.com";

	public static string PHOTON_SERVER_EU = "glu-eu.exitgamescloud.com";

	public static string PHOTON_SERVER_ASIA = "glu-asia.exitgamescloud.com";

	public static string SKILL_UPGRADE_TYPE_DASH = "dash";

	public static string SKILL_UPGRADE_TYPE_DEFENSE = "defense";

	public static string SKILL_UPGRADE_TYPE_CHARGE = "charge";

	public static string SKILL_UPGRADE_ROUTE_DAMAGE = "damage";

	public static string SKILL_UPGRADE_ROUTE_RAGE = "rage";

	public static string SKILL_UPGRADE_ROUTE_SPECIAL = "special";

	public static string PRODUCT_ID = "ew2";

	public static int BASE_DAMAGE_CODE
	{
		get
		{
			return _base_damage_code;
		}
	}

	public static EW_HIT_DAMAGE_TYPE[] EW_HIT_DAMAGE_SET
	{
		get
		{
			return _ew_hit_damage_set;
		}
	}

	public static EW_HIT_DEFENCE_TYPE[] EW_HIT_DEFENCE_SET
	{
		get
		{
			return _ew_hit_defence_set;
		}
	}

	public static EW_HIT_DOT_TYPE_SET[] EW_HIT_DOT_SET
	{
		get
		{
			return _ew_hit_dot_set;
		}
	}

	public static EW_HIT_DOT_TYPE_SET_VALUE[] EW_HIT_DOT_VALUE_SET
	{
		get
		{
			return _ew_hit_dot_value_set;
		}
	}

	public static int PGS_PVP_MAX_POWERSCORE
	{
		get
		{
			return 20000;
		}
	}

	public static int PGS_PVP_POWERSCORE_START_IDX_FOR_PRACTICE
	{
		get
		{
			return PGS_CONNECT_VERSION[PGS_CONNECT_VERSION.Length - 1] + 10 + GameManager.Instance.LevelManager.GetSortedLevelList().Count;
		}
	}

	public static int PGS_PVP_POWERSCORE_START_IDX_FOR_TOURNEMENT
	{
		get
		{
			return PGS_PVP_POWERSCORE_START_IDX_FOR_PRACTICE + PGS_PVP_SCALE_FACTOR + 2;
		}
	}

	public static int PGS_PVP_SCORE_START_IDX_FOR_TOURNEMENT
	{
		get
		{
			return PGS_PVP_POWERSCORE_START_IDX_FOR_TOURNEMENT + PGS_PVP_SCALE_FACTOR + 2;
		}
	}
}
