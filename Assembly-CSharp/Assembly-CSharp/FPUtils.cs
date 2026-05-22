using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000045 RID: 69
public static class FPUtils
{
	// Token: 0x0600027F RID: 639 RVA: 0x0000D2D0 File Offset: 0x0000B4D0
	public static bool CheckIfConvex(Vector2[] sourceVertices)
	{
		int num = sourceVertices.Length;
		int num2 = 0;
		if (num < 3)
		{
			return true;
		}
		for (int i = 0; i < num; i++)
		{
			int num3 = (i + 1) % num;
			int num4 = (i + 2) % num;
			double num5 = (double)((sourceVertices[num3].x - sourceVertices[i].x) * (sourceVertices[num4].y - sourceVertices[num3].y));
			num5 -= (double)((sourceVertices[num3].y - sourceVertices[i].y) * (sourceVertices[num4].x - sourceVertices[num3].x));
			if (num5 < 0.0)
			{
				num2 |= 1;
			}
			else if (num5 > 0.0)
			{
				num2 |= 2;
			}
			if (num2 == 3)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000280 RID: 640 RVA: 0x0000D3AC File Offset: 0x0000B5AC
	public static int[] Triangulate(Vector2[] points)
	{
		List<int> list = new List<int>();
		int num = points.Length;
		if (num < 3)
		{
			return list.ToArray();
		}
		int[] array = new int[num];
		if (FPUtils.Triangulator_Area(points) > 0f)
		{
			for (int i = 0; i < num; i++)
			{
				array[i] = i;
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				array[j] = num - 1 - j;
			}
		}
		int k = num;
		int num2 = 2 * k;
		int num3 = 0;
		int num4 = k - 1;
		while (k > 2)
		{
			if (num2-- <= 0)
			{
				return list.ToArray();
			}
			int num5 = num4;
			if (k <= num5)
			{
				num5 = 0;
			}
			num4 = num5 + 1;
			if (k <= num4)
			{
				num4 = 0;
			}
			int num6 = num4 + 1;
			if (k <= num6)
			{
				num6 = 0;
			}
			if (FPUtils.Triangulator_Snip(points, num5, num4, num6, k, array))
			{
				int num7 = array[num5];
				int num8 = array[num4];
				int num9 = array[num6];
				list.Add(num7);
				list.Add(num8);
				list.Add(num9);
				num3++;
				int num10 = num4;
				for (int l = num4 + 1; l < k; l++)
				{
					array[num10] = array[l];
					num10++;
				}
				k--;
				num2 = 2 * k;
			}
		}
		list.Reverse();
		return list.ToArray();
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0000D4E4 File Offset: 0x0000B6E4
	private static float Triangulator_Area(Vector2[] points)
	{
		int num = points.Length;
		float num2 = 0f;
		int num3 = num - 1;
		int i = 0;
		while (i < num)
		{
			Vector2 vector = points[num3];
			Vector2 vector2 = points[i];
			num2 += vector.x * vector2.y - vector2.x * vector.y;
			num3 = i++;
		}
		return num2 * 0.5f;
	}

	// Token: 0x06000282 RID: 642 RVA: 0x0000D548 File Offset: 0x0000B748
	private static bool Triangulator_Snip(Vector2[] points, int u, int v, int w, int n, int[] V)
	{
		Vector2 vector = points[V[u]];
		Vector2 vector2 = points[V[v]];
		Vector2 vector3 = points[V[w]];
		if (Mathf.Epsilon > (vector2.x - vector.x) * (vector3.y - vector.y) - (vector2.y - vector.y) * (vector3.x - vector.x))
		{
			return false;
		}
		for (int i = 0; i < n; i++)
		{
			if (i != u && i != v && i != w)
			{
				Vector2 vector4 = points[V[i]];
				if (FPUtils.Triangulator_InsideTriangle(vector, vector2, vector3, vector4))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0000D5EC File Offset: 0x0000B7EC
	private static bool Triangulator_InsideTriangle(Vector2 A, Vector2 B, Vector2 C, Vector2 P)
	{
		float num = C.x - B.x;
		float num2 = C.y - B.y;
		float num3 = A.x - C.x;
		float num4 = A.y - C.y;
		float num5 = B.x - A.x;
		float num6 = B.y - A.y;
		float num7 = P.x - A.x;
		float num8 = P.y - A.y;
		float num9 = P.x - B.x;
		float num10 = P.y - B.y;
		float num11 = P.x - C.x;
		float num12 = P.y - C.y;
		float num13 = num * num10 - num2 * num9;
		float num14 = num5 * num8 - num6 * num7;
		float num15 = num3 * num12 - num4 * num11;
		return num13 >= 0f && num15 >= 0f && num14 >= 0f;
	}

	// Token: 0x06000284 RID: 644 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
	public static Vector2 ToVector2InPoints(this Vector3 vec)
	{
		return new Vector2(vec.x * FPhysics.METERS_TO_POINTS, vec.y * FPhysics.METERS_TO_POINTS);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x0000D703 File Offset: 0x0000B903
	public static Vector3 ToVector3InMeters(this Vector2 vec)
	{
		return new Vector3(vec.x * FPhysics.POINTS_TO_METERS, vec.y * FPhysics.POINTS_TO_METERS, 0f);
	}
}
