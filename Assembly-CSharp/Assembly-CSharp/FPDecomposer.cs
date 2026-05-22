using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000041 RID: 65
public static class FPDecomposer
{
	// Token: 0x0600025A RID: 602 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
	public static List<Vector2[]> Decompose(List<Vector2> vertices)
	{
		List<Vector2[]> list = new List<Vector2[]>(FPDecomposer.MAX_POLYGON_VERTICES);
		Vector2 vector = default(Vector2);
		Vector2 vector2 = default(Vector2);
		int num = 0;
		int i = 0;
		for (int j = 0; j < vertices.Count; j++)
		{
			if (FPDecomposer.Reflex(j, vertices))
			{
				float num3;
				float num2 = (num3 = float.MaxValue);
				for (int k = 0; k < vertices.Count; k++)
				{
					if (FPDecomposer.Left(FPDecomposer.At(j - 1, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k, vertices)) && FPDecomposer.RightOn(FPDecomposer.At(j - 1, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k - 1, vertices)))
					{
						Vector2 vector3 = FPDecomposer.LineTools_LineIntersect(FPDecomposer.At(j - 1, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k, vertices), FPDecomposer.At(k - 1, vertices));
						if (FPDecomposer.Right(FPDecomposer.At(j + 1, vertices), FPDecomposer.At(j, vertices), vector3))
						{
							float num4 = FPDecomposer.SquareDist(FPDecomposer.At(j, vertices), vector3);
							if (num4 < num3)
							{
								num3 = num4;
								vector = vector3;
								num = k;
							}
						}
					}
					if (FPDecomposer.Left(FPDecomposer.At(j + 1, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k + 1, vertices)) && FPDecomposer.RightOn(FPDecomposer.At(j + 1, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k, vertices)))
					{
						Vector2 vector3 = FPDecomposer.LineTools_LineIntersect(FPDecomposer.At(j + 1, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k, vertices), FPDecomposer.At(k + 1, vertices));
						if (FPDecomposer.Left(FPDecomposer.At(j - 1, vertices), FPDecomposer.At(j, vertices), vector3))
						{
							float num4 = FPDecomposer.SquareDist(FPDecomposer.At(j, vertices), vector3);
							if (num4 < num2)
							{
								num2 = num4;
								i = k;
								vector2 = vector3;
							}
						}
					}
				}
				List<Vector2> list2;
				List<Vector2> list3;
				if (num == (i + 1) % vertices.Count)
				{
					Vector2 vector4 = (vector + vector2) / 2f;
					list2 = FPDecomposer.Copy(j, i, vertices);
					list2.Add(vector4);
					list3 = FPDecomposer.Copy(num, j, vertices);
					list3.Add(vector4);
				}
				else
				{
					double num5 = 0.0;
					double num6 = (double)num;
					while (i < num)
					{
						i += vertices.Count;
					}
					for (int l = num; l <= i; l++)
					{
						if (FPDecomposer.CanSee(j, l, vertices))
						{
							double num7 = (double)(1f / (FPDecomposer.SquareDist(FPDecomposer.At(j, vertices), FPDecomposer.At(l, vertices)) + 1f));
							if (FPDecomposer.Reflex(l, vertices))
							{
								if (FPDecomposer.RightOn(FPDecomposer.At(l - 1, vertices), FPDecomposer.At(l, vertices), FPDecomposer.At(j, vertices)) && FPDecomposer.LeftOn(FPDecomposer.At(l + 1, vertices), FPDecomposer.At(l, vertices), FPDecomposer.At(j, vertices)))
								{
									num7 += 3.0;
								}
								else
								{
									num7 += 2.0;
								}
							}
							else
							{
								num7 += 1.0;
							}
							if (num7 > num5)
							{
								num6 = (double)l;
								num5 = num7;
							}
						}
					}
					list2 = FPDecomposer.Copy(j, (int)num6, vertices);
					list3 = FPDecomposer.Copy((int)num6, j, vertices);
				}
				list.AddRange(FPDecomposer.Decompose(list2));
				list.AddRange(FPDecomposer.Decompose(list3));
				return list;
			}
		}
		if (vertices.Count > FPDecomposer.MAX_POLYGON_VERTICES)
		{
			List<Vector2> list2 = FPDecomposer.Copy(0, vertices.Count / 2, vertices);
			List<Vector2> list3 = FPDecomposer.Copy(vertices.Count / 2, 0, vertices);
			list.AddRange(FPDecomposer.Decompose(list2));
			list.AddRange(FPDecomposer.Decompose(list3));
		}
		else
		{
			list.Add(vertices.ToArray());
		}
		for (int m = 0; m < list.Count; m++)
		{
			list[m] = FPDecomposer.CollinearSimplify(list[m], 0f);
		}
		for (int n = list.Count - 1; n >= 0; n--)
		{
			if (list[n].Length == 0)
			{
				list.RemoveAt(n);
			}
		}
		return list;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
	private static Vector2 At(int i, List<Vector2> vertices)
	{
		int count = vertices.Count;
		return vertices[(i + count * 10000000) % count];
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
	private static List<Vector2> Copy(int i, int j, List<Vector2> vertices)
	{
		List<Vector2> list = new List<Vector2>(FPDecomposer.MAX_POLYGON_VERTICES);
		while (j < i)
		{
			j += vertices.Count;
		}
		while (i <= j)
		{
			list.Add(FPDecomposer.At(i, vertices));
			i++;
		}
		return list;
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0000C91C File Offset: 0x0000AB1C
	private static bool CanSee(int i, int j, List<Vector2> vertices)
	{
		if (FPDecomposer.Reflex(i, vertices))
		{
			if (FPDecomposer.LeftOn(FPDecomposer.At(i, vertices), FPDecomposer.At(i - 1, vertices), FPDecomposer.At(j, vertices)) && FPDecomposer.RightOn(FPDecomposer.At(i, vertices), FPDecomposer.At(i + 1, vertices), FPDecomposer.At(j, vertices)))
			{
				return false;
			}
		}
		else if (FPDecomposer.RightOn(FPDecomposer.At(i, vertices), FPDecomposer.At(i + 1, vertices), FPDecomposer.At(j, vertices)) || FPDecomposer.LeftOn(FPDecomposer.At(i, vertices), FPDecomposer.At(i - 1, vertices), FPDecomposer.At(j, vertices)))
		{
			return false;
		}
		if (FPDecomposer.Reflex(j, vertices))
		{
			if (FPDecomposer.LeftOn(FPDecomposer.At(j, vertices), FPDecomposer.At(j - 1, vertices), FPDecomposer.At(i, vertices)) && FPDecomposer.RightOn(FPDecomposer.At(j, vertices), FPDecomposer.At(j + 1, vertices), FPDecomposer.At(i, vertices)))
			{
				return false;
			}
		}
		else if (FPDecomposer.RightOn(FPDecomposer.At(j, vertices), FPDecomposer.At(j + 1, vertices), FPDecomposer.At(i, vertices)) || FPDecomposer.LeftOn(FPDecomposer.At(j, vertices), FPDecomposer.At(j - 1, vertices), FPDecomposer.At(i, vertices)))
		{
			return false;
		}
		for (int k = 0; k < vertices.Count; k++)
		{
			Vector2 vector;
			if ((k + 1) % vertices.Count != i && k != i && (k + 1) % vertices.Count != j && k != j && FPDecomposer.LineTools_LineIntersect(FPDecomposer.At(i, vertices), FPDecomposer.At(j, vertices), FPDecomposer.At(k, vertices), FPDecomposer.At(k + 1, vertices), out vector))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000CA90 File Offset: 0x0000AC90
	private static bool Reflex(int i, List<Vector2> vertices)
	{
		return FPDecomposer.Right(i, vertices);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000CA99 File Offset: 0x0000AC99
	private static bool Right(int i, List<Vector2> vertices)
	{
		return FPDecomposer.Right(FPDecomposer.At(i - 1, vertices), FPDecomposer.At(i, vertices), FPDecomposer.At(i + 1, vertices));
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000CAB9 File Offset: 0x0000ACB9
	private static bool Left(Vector2 a, Vector2 b, Vector2 c)
	{
		return FPDecomposer.MathUtils_Area(ref a, ref b, ref c) > 0f;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000CACD File Offset: 0x0000ACCD
	private static bool LeftOn(Vector2 a, Vector2 b, Vector2 c)
	{
		return FPDecomposer.MathUtils_Area(ref a, ref b, ref c) >= 0f;
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000CAE4 File Offset: 0x0000ACE4
	private static bool Right(Vector2 a, Vector2 b, Vector2 c)
	{
		return FPDecomposer.MathUtils_Area(ref a, ref b, ref c) < 0f;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
	private static bool RightOn(Vector2 a, Vector2 b, Vector2 c)
	{
		return FPDecomposer.MathUtils_Area(ref a, ref b, ref c) <= 0f;
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0000CB10 File Offset: 0x0000AD10
	private static float SquareDist(Vector2 a, Vector2 b)
	{
		float num = b.x - a.x;
		float num2 = b.y - a.y;
		return num * num + num2 * num2;
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000CB40 File Offset: 0x0000AD40
	public static Vector2 LineTools_LineIntersect(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
	{
		Vector2 zero = Vector2.zero;
		float num = p2.y - p1.y;
		float num2 = p1.x - p2.x;
		float num3 = num * p1.x + num2 * p1.y;
		float num4 = q2.y - q1.y;
		float num5 = q1.x - q2.x;
		float num6 = num4 * q1.x + num5 * q1.y;
		float num7 = num * num5 - num4 * num2;
		if (!FPDecomposer.MathUtils_FloatEquals(num7, 0f))
		{
			zero.x = (num5 * num3 - num2 * num6) / num7;
			zero.y = (num * num6 - num4 * num3) / num7;
		}
		return zero;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
	public static bool LineTools_LineIntersect(ref Vector2 point1, ref Vector2 point2, ref Vector2 point3, ref Vector2 point4, bool firstIsSegment, bool secondIsSegment, out Vector2 point)
	{
		point = default(Vector2);
		float num = point4.y - point3.y;
		float num2 = point2.x - point1.x;
		float num3 = point4.x - point3.x;
		float num4 = point2.y - point1.y;
		float num5 = num * num2 - num3 * num4;
		if (num5 < -Mathf.Epsilon || num5 > Mathf.Epsilon)
		{
			float num6 = point1.y - point3.y;
			float num7 = point1.x - point3.x;
			float num8 = 1f / num5;
			float num9 = num3 * num6 - num * num7;
			num9 *= num8;
			if (!firstIsSegment || (num9 >= 0f && num9 <= 1f))
			{
				float num10 = num2 * num6 - num4 * num7;
				num10 *= num8;
				if ((!secondIsSegment || (num10 >= 0f && num10 <= 1f)) && (num9 != 0f || num10 != 0f))
				{
					point.x = point1.x + num9 * num2;
					point.y = point1.y + num9 * num4;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000CD11 File Offset: 0x0000AF11
	public static bool LineTools_LineIntersect(Vector2 point1, Vector2 point2, Vector2 point3, Vector2 point4, bool firstIsSegment, bool secondIsSegment, out Vector2 intersectionPoint)
	{
		return FPDecomposer.LineTools_LineIntersect(ref point1, ref point2, ref point3, ref point4, firstIsSegment, secondIsSegment, out intersectionPoint);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x0000CD26 File Offset: 0x0000AF26
	public static bool LineTools_LineIntersect(Vector2 point1, Vector2 point2, Vector2 point3, Vector2 point4, out Vector2 intersectionPoint)
	{
		return FPDecomposer.LineTools_LineIntersect(ref point1, ref point2, ref point3, ref point4, true, true, out intersectionPoint);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000CD39 File Offset: 0x0000AF39
	public static bool LineTools_LineIntersect(ref Vector2 point1, ref Vector2 point2, ref Vector2 point3, ref Vector2 point4, out Vector2 intersectionPoint)
	{
		return FPDecomposer.LineTools_LineIntersect(ref point1, ref point2, ref point3, ref point4, true, true, out intersectionPoint);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000CD48 File Offset: 0x0000AF48
	public static Vector2[] CollinearSimplify(Vector2[] vertices, float collinearityTolerance)
	{
		int num = vertices.Length;
		if (num < 3)
		{
			return vertices;
		}
		List<Vector2> list = new List<Vector2>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = i - 1;
			if (num2 == -1)
			{
				num2 = num - 1;
			}
			int num3 = i + 1;
			if (num3 == num)
			{
				num3 = 0;
			}
			Vector2 vector = vertices[num2];
			Vector2 vector2 = vertices[i];
			Vector2 vector3 = vertices[num3];
			if (!FPDecomposer.MathUtils_Collinear(ref vector, ref vector2, ref vector3, collinearityTolerance))
			{
				list.Add(vector2);
			}
		}
		return list.ToArray();
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000CDC3 File Offset: 0x0000AFC3
	public static float MathUtils_Area(Vector2 a, Vector2 b, Vector2 c)
	{
		return FPDecomposer.MathUtils_Area(ref a, ref b, ref c);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
	public static float MathUtils_Area(ref Vector2 a, ref Vector2 b, ref Vector2 c)
	{
		return a.x * (b.y - c.y) + b.x * (c.y - a.y) + c.x * (a.y - b.y);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000CE10 File Offset: 0x0000B010
	public static bool MathUtils_Collinear(ref Vector2 a, ref Vector2 b, ref Vector2 c)
	{
		return FPDecomposer.MathUtils_Collinear(ref a, ref b, ref c, 0f);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000CE1F File Offset: 0x0000B01F
	public static bool MathUtils_Collinear(ref Vector2 a, ref Vector2 b, ref Vector2 c, float tolerance)
	{
		return FPDecomposer.MathUtils_FloatInRange(FPDecomposer.MathUtils_Area(ref a, ref b, ref c), -tolerance, tolerance);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000CE31 File Offset: 0x0000B031
	public static bool MathUtils_FloatInRange(float value, float min, float max)
	{
		return value >= min && value <= max;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000CE40 File Offset: 0x0000B040
	public static bool MathUtils_FloatEquals(float value1, float value2)
	{
		return Mathf.Abs(value1 - value2) <= Mathf.Epsilon;
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000CE54 File Offset: 0x0000B054
	public static bool MathUtils_FloatEquals(float value1, float value2, float delta)
	{
		return FPDecomposer.MathUtils_FloatInRange(value1, value2 - delta, value2 + delta);
	}

	// Token: 0x0400017C RID: 380
	public static int MAX_POLYGON_VERTICES = 50;
}
