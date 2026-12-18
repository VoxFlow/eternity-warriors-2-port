using System;
using UnityEngine;

public class CollisionTile : MonoBehaviour
{
	[Serializable]
	public class QuadNode
	{
		public Rect rangeInXZ;

		public Vector3 normal;

		public float D;
	}

	[Serializable]
	public class terrainInfo
	{
		public QuadNode[] grounds;

		public QuadNode[] walls;
	}

	public terrainInfo[] tiles;

	public float tileSize;

	public Vector2 offset;

	public Vector2 tileCount;

	public static CollisionTile _currentTile;

	private void Awake()
	{
		_currentTile = this;
	}

	public bool FallDownToGround(ref Vector3 pos)
	{
		terrainInfo tileByPosition = GetTileByPosition(ref pos);
		bool result = false;
		float num = pos.y;
		Vector2 one = Vector2.one;
		one.x = pos.x;
		one.y = pos.z;
		QuadNode[] grounds = tileByPosition.grounds;
		foreach (QuadNode quadNode in grounds)
		{
			if (quadNode.rangeInXZ.Contains(one))
			{
				result = true;
				if (Vector3.Dot(pos, quadNode.normal) + quadNode.D > 0f)
				{
					num = Mathf.Max(num, (quadNode.normal.x * pos.x + quadNode.normal.z * pos.z + quadNode.D) / (-quadNode.normal.y));
				}
			}
		}
		pos.y = num;
		return result;
	}

	public bool UpdateTransform(ref Vector3 newPos, Vector3 lastPos)
	{
		Vector2 one = Vector2.one;
		one.x = newPos.x;
		one.y = newPos.z;
		terrainInfo tileByPosition = GetTileByPosition(ref newPos);
		for (int i = 0; i < tileByPosition.walls.Length; i++)
		{
			if (tileByPosition.walls[i].rangeInXZ.Contains(one))
			{
				newPos.x = lastPos.x;
				newPos.z = lastPos.z;
			}
		}
		bool result = false;
		QuadNode[] grounds = tileByPosition.grounds;
		foreach (QuadNode quadNode in grounds)
		{
			if (quadNode.rangeInXZ.Contains(one) && Vector3.Dot(newPos, quadNode.normal) + quadNode.D <= 0f)
			{
				result = true;
				newPos.y = (quadNode.normal.x * newPos.x + quadNode.normal.z * newPos.z + quadNode.D) / (-quadNode.normal.y);
			}
		}
		return result;
	}

	private terrainInfo GetTileByPosition(ref Vector3 pos)
	{
		int num = (int)Mathf.Max(0f, Mathf.Min((pos.x - offset.x) / tileSize, tileCount.x - 1f));
		int num2 = (int)Mathf.Max(0f, Mathf.Min((pos.z - offset.y) / tileSize, tileCount.y - 1f));
		return tiles[num2 * (int)tileCount.x + num];
	}

	private void OnDestroy()
	{
		if (_currentTile == this)
		{
			_currentTile = null;
		}
	}
}
