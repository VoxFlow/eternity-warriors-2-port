using UnityEngine;

public class ShowPointPos : MonoBehaviour
{
	public enum SpawnType
	{
		TRUNK = 0,
		BRANCH = 1
	}

	private enum SpawnPointType
	{
		NORMAL_ENEMY = 0,
		SPECIAL_ENEMY = 1,
		BOSS = 2,
		PLAYER = 3
	}

	public SpawnType _type;

	private SpawnPointType _spawnType;

	private void OnDrawGizmos()
	{
		foreach (Transform item in base.transform)
		{
			Gizmos.color = new Color(1f, 1f, 1f, 1f);
			if (item.gameObject.name.Contains("enemy"))
			{
				_spawnType = SpawnPointType.NORMAL_ENEMY;
			}
			else if (item.gameObject.name.Contains("special"))
			{
				_spawnType = SpawnPointType.SPECIAL_ENEMY;
			}
			else if (item.gameObject.name.Contains("boss"))
			{
				_spawnType = SpawnPointType.BOSS;
			}
			else if (item.gameObject.name.Contains("player"))
			{
				_spawnType = SpawnPointType.PLAYER;
			}
			switch (_spawnType)
			{
			case SpawnPointType.NORMAL_ENEMY:
				Gizmos.color = new Color(1f, 1f, 1f, 1f);
				break;
			case SpawnPointType.SPECIAL_ENEMY:
				Gizmos.color = new Color(0f, 1f, 1f, 1f);
				break;
			case SpawnPointType.BOSS:
				Gizmos.color = new Color(1f, 0f, 0f, 1f);
				break;
			case SpawnPointType.PLAYER:
				Gizmos.color = new Color(0f, 1f, 0f, 1f);
				break;
			default:
				Gizmos.color = new Color(1f, 1f, 1f, 1f);
				break;
			}
			Vector3 size = new Vector3(1f, 1f, 1f);
			float radius = 0.3f;
			if (_type == SpawnType.BRANCH)
			{
				Gizmos.DrawSphere(item.position, radius);
			}
			else
			{
				Gizmos.DrawCube(item.position, size);
			}
		}
	}
}
