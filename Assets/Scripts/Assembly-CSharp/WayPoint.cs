using UnityEngine;

public class WayPoint : MonoBehaviour
{
	private static WayPointInfo[] wpi;

	public static Vector3 resultDirection;

	public static int resultWpIdx;

	public void Start()
	{
		Transform[] componentsInChildren = this.GetComponentsInChildrenU4<Transform>();
		wpi = new WayPointInfo[componentsInChildren.Length - 1];
		for (int i = 0; i < wpi.Length; i++)
		{
			wpi[i].currentPos = componentsInChildren[i + 1].localPosition;
			wpi[i].pre = Mathf.Max(i - 1, 0);
			wpi[i].next = Mathf.Min(i + 1, wpi.Length - 1);
		}
	}

	public void Update()
	{
	}

	public static Vector3 GetForwardDirection(Vector3 src, Vector3 targ)
	{
		if (wpi != null)
		{
			targ.y = wpi[0].currentPos.y;
			src.y = wpi[0].currentPos.y;
			resultDirection = targ - src;
			if (resultDirection.sqrMagnitude <= 225f)
			{
				return resultDirection;
			}
			if (Physics.Linecast(src, targ))
			{
				int nearestWayPoint = GetNearestWayPoint(src);
				int nearestWayPoint2 = GetNearestWayPoint(targ);
				if (nearestWayPoint < 0 || nearestWayPoint2 < 0)
				{
					resultDirection = targ - src;
				}
				else if (nearestWayPoint < nearestWayPoint2)
				{
					RaycastHit hitInfo;
					if (Physics.Linecast(src, wpi[wpi[nearestWayPoint].next].currentPos, out hitInfo))
					{
						resultDirection = wpi[nearestWayPoint].currentPos - src;
					}
					else
					{
						resultDirection = wpi[wpi[nearestWayPoint].next].currentPos - src;
					}
				}
				else if (nearestWayPoint > nearestWayPoint2)
				{
					if (Physics.Linecast(src, wpi[wpi[nearestWayPoint].pre].currentPos))
					{
						resultDirection = wpi[nearestWayPoint].currentPos - src;
					}
					else
					{
						resultDirection = wpi[wpi[nearestWayPoint].pre].currentPos - src;
					}
				}
				else
				{
					resultDirection = wpi[nearestWayPoint].currentPos - src;
				}
			}
			else
			{
				resultDirection = targ - src;
			}
		}
		else
		{
			resultDirection = targ - src;
		}
		return resultDirection;
	}

	private static int GetNearestWayPoint(Vector3 src)
	{
		int num = 65535;
		int num2 = 25;
		int num3 = 625;
		resultWpIdx = -1;
		for (int i = 0; i < wpi.Length; i++)
		{
			if (!(Mathf.Abs(src.x - wpi[i].currentPos.x) > (float)num2) && !(Mathf.Abs(src.y - wpi[i].currentPos.y) > (float)num2))
			{
				float sqrMagnitude = (src - wpi[i].currentPos).sqrMagnitude;
				if (!(sqrMagnitude > (float)num3) && !(sqrMagnitude > (float)num) && !Physics.Linecast(src, wpi[i].currentPos))
				{
					num = (int)sqrMagnitude;
					resultWpIdx = i;
				}
			}
		}
		if (resultWpIdx == -1)
		{
		}
		return resultWpIdx;
	}
}
