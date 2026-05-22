using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000228 RID: 552
public static class Geometry
{
	// Token: 0x06001869 RID: 6249 RVA: 0x000A5E7C File Offset: 0x000A407C
	public static bool IsPointInTriangle(Vector2 point, Vector2 p0, Vector2 p1, Vector2 p2)
	{
		float num = 0.5f * (-p1.y * p2.x + p0.y * (-p1.x + p2.x) + p0.x * (p1.y - p2.y) + p1.x * p2.y);
		int num2 = ((num < 0f) ? (-1) : 1);
		float num3 = (p0.y * p2.x - p0.x * p2.y + (p2.y - p0.y) * point.x + (p0.x - p2.x) * point.y) * (float)num2;
		float num4 = (p0.x * p1.y - p0.y * p1.x + (p0.y - p1.y) * point.x + (p1.x - p0.x) * point.y) * (float)num2;
		return num3 > 0f && num4 > 0f && num3 + num4 < 2f * num * (float)num2;
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x000A5F98 File Offset: 0x000A4198
	public static bool TryLineIntersection(Vector2 line0Point, CardinalDirection line0Direction, Vector2 line1Point, CardinalDirection line1Direction, out Vector2 intersection)
	{
		if (line0Direction == line1Direction || line0Direction == Direction.Opposite(line1Direction))
		{
			intersection = Vector2.zero;
			return false;
		}
		Vector2[] array = new Vector2[] { line0Point, line1Point };
		Vector2[] array2 = new Vector2[]
		{
			Direction.ToVector(line0Direction),
			Direction.ToVector(line1Direction)
		};
		int i = 0;
		while (i < 2)
		{
			if (array2[i].x * array2[i].y == 0f)
			{
				if (i == 0 && array2[1].x * array2[1].y == 0f)
				{
					if (array2[0].x == 0f)
					{
						intersection = new Vector2(array2[1].x, array2[0].y);
						return true;
					}
					intersection = new Vector2(array2[0].x, array2[1].y);
					return true;
				}
				else
				{
					if (array2[i].x == 0f)
					{
						float num = (array[i].x - array[1 - i].x) / array2[1 - i].x;
						intersection = new Vector2(array[i].x, array[1 - i].y + num * array2[1 - i].y);
						return true;
					}
					float num2 = (array[i].y - array[1 - i].y) / array2[1 - i].y;
					intersection = new Vector2(array[1 - i].x + num2 * array2[1 - i].x, array[i].y);
					return true;
				}
			}
			else
			{
				i++;
			}
		}
		intersection = Vector2.zero;
		return false;
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x000A619C File Offset: 0x000A439C
	public static bool TryLineSegmentIntersection(LineSegment line0, LineSegment line1, out Vector2 intersection, bool extendToForceIntersection = false)
	{
		intersection = Vector2.zero;
		Vector2 vector = line0.Direction * line0.Length;
		Vector2 vector2 = line1.Direction * line1.Length;
		float num = vector.Cross(vector2);
		float num2 = (line1.Start - line0.Start).Cross(vector2);
		float num3 = (line1.Start - line0.Start).Cross(vector);
		if (num == 0f)
		{
			if (num3 != 0f)
			{
				return false;
			}
			float num4 = Vector2.Dot(vector, vector);
			float num5 = Vector2.Dot(vector, line1.Start - line0.Start) / num4;
			float num6 = Vector2.Dot(vector, line1.Start + vector2 - line0.Start) / num4;
			if ((num5 < 0f && num6 < 0f) || (num5 > 1f && num6 > 1f))
			{
				return false;
			}
			num5 = Mathf.Clamp01(num5);
			num6 = Mathf.Clamp01(num6);
			intersection = line0.Start + vector * (num5 + num6) * 0.5f;
			return true;
		}
		else
		{
			float num7 = num2 / num;
			float num8 = num3 / num;
			if (extendToForceIntersection || (Mathf.Approximately(num7, Mathf.Clamp01(num7)) && Mathf.Approximately(num8, Mathf.Clamp01(num8))))
			{
				intersection = line0.Start + num7 * line0.Direction * line0.Length;
				return true;
			}
			return false;
		}
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x000A633C File Offset: 0x000A453C
	public static Vector2 GetExtrudedLineSegmentIntersection(LineSegment line0, LineSegment line1, float extrusion)
	{
		if (line0.IsNull)
		{
			return line1.Start + line1.Normal * -extrusion;
		}
		if (line1.IsNull)
		{
			return line0.End + line0.Normal * -extrusion;
		}
		if (line0.Direction == line1.Direction)
		{
			return line0.End + line0.Normal * -extrusion;
		}
		global::Metro.Debug.Assert(!line0.IsNull && !line1.IsNull);
		global::Metro.Debug.Assert(line0.End == line1.Start);
		if (extrusion == 0f)
		{
			return line0.End;
		}
		Vector2 vector = line0.Normal * -extrusion;
		Vector2 vector2 = line1.Normal * -extrusion;
		LineSegment lineSegment = new LineSegment(line0.Start + vector, line0.End + vector);
		LineSegment lineSegment2 = new LineSegment(line1.Start + vector2, line1.End + vector2);
		Vector2 vector3;
		if (Geometry.TryLineSegmentIntersection(lineSegment, lineSegment2, out vector3, true))
		{
			return vector3;
		}
		Vector2 vector4 = ((line0.Normal + line1.Normal) * 0.5f).normalized * -extrusion;
		return line0.End + vector4;
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x000A64AC File Offset: 0x000A46AC
	public static Geometry.CircleLineIntersection TryCircleLineSegmentIntersection(Circle circle, LineSegment lineSegment)
	{
		Geometry.CircleLineIntersection circleLineIntersection = default(Geometry.CircleLineIntersection);
		float num = Vector2.Dot(circle.Origin - lineSegment.Start, lineSegment.Direction);
		Vector2 position = lineSegment.GetPosition(num);
		float magnitude = (circle.Origin - position).magnitude;
		if (Mathf.Approximately(magnitude, circle.Radius))
		{
			if (num >= 0f && num <= lineSegment.Length)
			{
				circleLineIntersection.count = 1;
				circleLineIntersection.first = position;
				return circleLineIntersection;
			}
		}
		else if (magnitude < circle.Radius)
		{
			float num2 = circle.Radius - magnitude;
			float num3 = Mathf.Sqrt(8f * circle.Radius * num2 - 4f * num2 * num2) * 0.5f;
			if (num - num3 >= 0f && num - num3 <= lineSegment.Length)
			{
				circleLineIntersection.count = 1;
				circleLineIntersection.first = lineSegment.GetPosition(num - num3);
			}
			if (num + num3 >= 0f && num + num3 <= lineSegment.Length)
			{
				Vector2 position2 = lineSegment.GetPosition(num + num3);
				if (circleLineIntersection.count == 0)
				{
					circleLineIntersection.count = 1;
					circleLineIntersection.first = position2;
				}
				else
				{
					circleLineIntersection.count = 2;
					circleLineIntersection.second = position2;
				}
			}
			return circleLineIntersection;
		}
		return circleLineIntersection;
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x000A6604 File Offset: 0x000A4804
	public static float GetClosestPointOnLineSegment(LineSegment lineSegment, Vector2 point)
	{
		float sqrMagnitude = (lineSegment.End - lineSegment.Start).sqrMagnitude;
		if (sqrMagnitude == 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(Vector2.Dot(point - lineSegment.Start, lineSegment.End - lineSegment.Start) / sqrMagnitude);
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x000A6667 File Offset: 0x000A4867
	public static float GetDistance(LineSegment lineSegment, Vector2 point)
	{
		return Mathf.Sqrt(Geometry.GetSquaredDistance(lineSegment, point));
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x000A6678 File Offset: 0x000A4878
	public static float GetDistance(LineSegment segmentA, LineSegment segmentB)
	{
		Vector2 vector;
		if (Geometry.TryLineSegmentIntersection(segmentA, segmentB, out vector, false))
		{
			return 0f;
		}
		return Mathf.Min(Mathf.Min(Mathf.Min(Geometry.GetDistance(segmentA, segmentB.Start), Geometry.GetDistance(segmentA, segmentB.End)), Geometry.GetDistance(segmentB, segmentA.Start)), Geometry.GetDistance(segmentB, segmentA.End));
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x000A66DC File Offset: 0x000A48DC
	public static float GetSquaredDistance(LineSegment lineSegment, Vector2 point)
	{
		float closestPointOnLineSegment = Geometry.GetClosestPointOnLineSegment(lineSegment, point);
		Vector2 vector = lineSegment.Start + closestPointOnLineSegment * (lineSegment.End - lineSegment.Start);
		return (point - vector).sqrMagnitude;
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x000A6728 File Offset: 0x000A4928
	public static void ClipTriangle(Vector2 v0, Vector2 v1, Vector2 v2, Rect clipRect, List<Vector2> clippedTriangles)
	{
		if ((v0.x < clipRect.xMin && v1.x < clipRect.xMin && v2.x < clipRect.xMin) || (v0.x > clipRect.xMax && v1.x > clipRect.xMax && v2.x > clipRect.xMax) || (v0.y < clipRect.yMin && v1.y < clipRect.yMin && v2.y < clipRect.yMin) || (v0.y > clipRect.yMax && v1.y > clipRect.yMax && v2.y > clipRect.yMax))
		{
			return;
		}
		List<Vector2> list = new List<Vector2>();
		List<Vector2> list2 = new List<Vector2>();
		List<Vector2> list3 = new List<Vector2>();
		for (int i = 0; i < 3; i++)
		{
			Vector2 vector = ((i == 0) ? v0 : ((i == 1) ? v1 : v2));
			Vector2 vector2 = ((i == 0) ? v1 : ((i == 1) ? v2 : v0));
			if (vector.x >= clipRect.xMin || vector2.x >= clipRect.xMin)
			{
				if (vector.x < clipRect.xMin || vector2.x < clipRect.xMin)
				{
					LineSegment lineSegment = new LineSegment(vector, vector2);
					Vector2 position = lineSegment.GetPosition((clipRect.xMin - vector.x) / (vector2.x - vector.x) * lineSegment.Length);
					if (vector.x < clipRect.xMin)
					{
						list.Add(position);
					}
					else
					{
						list.Add(vector);
						list.Add(position);
					}
				}
				else
				{
					list.Add(vector);
				}
			}
		}
		for (int j = 0; j < list.Count - 2; j++)
		{
			list2.Add(list[0]);
			list2.Add(list[1 + j]);
			list2.Add(list[2 + j]);
		}
		list.Clear();
		for (int k = 0; k < list2.Count; k += 3)
		{
			for (int l = 0; l < 3; l++)
			{
				Vector2 vector3 = ((l == 0) ? list2[k] : ((l == 1) ? list2[k + 1] : list2[k + 2]));
				Vector2 vector4 = ((l == 0) ? list2[k + 1] : ((l == 1) ? list2[k + 2] : list2[k]));
				if (vector3.x <= clipRect.xMax || vector4.x <= clipRect.xMax)
				{
					if (vector3.x > clipRect.xMax || vector4.x > clipRect.xMax)
					{
						LineSegment lineSegment2 = new LineSegment(vector3, vector4);
						Vector2 position2 = lineSegment2.GetPosition((clipRect.xMax - vector3.x) / (vector4.x - vector3.x) * lineSegment2.Length);
						if (vector3.x > clipRect.xMax)
						{
							list.Add(position2);
						}
						else
						{
							list.Add(vector3);
							list.Add(position2);
						}
					}
					else
					{
						list.Add(vector3);
					}
				}
			}
			for (int m = 0; m < list.Count - 2; m++)
			{
				list3.Add(list[0]);
				list3.Add(list[1 + m]);
				list3.Add(list[2 + m]);
			}
			list.Clear();
		}
		list2.Clear();
		list2.AddRange(list3);
		list3.Clear();
		for (int n = 0; n < list2.Count; n += 3)
		{
			for (int num = 0; num < 3; num++)
			{
				Vector2 vector5 = ((num == 0) ? list2[n] : ((num == 1) ? list2[n + 1] : list2[n + 2]));
				Vector2 vector6 = ((num == 0) ? list2[n + 1] : ((num == 1) ? list2[n + 2] : list2[n]));
				if (vector5.y >= clipRect.yMin || vector6.y >= clipRect.yMin)
				{
					if (vector5.y < clipRect.yMin || vector6.y < clipRect.yMin)
					{
						LineSegment lineSegment3 = new LineSegment(vector5, vector6);
						Vector2 position3 = lineSegment3.GetPosition((clipRect.yMin - vector5.y) / (vector6.y - vector5.y) * lineSegment3.Length);
						if (vector5.y < clipRect.yMin)
						{
							list.Add(position3);
						}
						else
						{
							list.Add(vector5);
							list.Add(position3);
						}
					}
					else
					{
						list.Add(vector5);
					}
				}
			}
			for (int num2 = 0; num2 < list.Count - 2; num2++)
			{
				list3.Add(list[0]);
				list3.Add(list[1 + num2]);
				list3.Add(list[2 + num2]);
			}
			list.Clear();
		}
		list2.Clear();
		list2.AddRange(list3);
		list3.Clear();
		for (int num3 = 0; num3 < list2.Count; num3 += 3)
		{
			for (int num4 = 0; num4 < 3; num4++)
			{
				Vector2 vector7 = ((num4 == 0) ? list2[num3] : ((num4 == 1) ? list2[num3 + 1] : list2[num3 + 2]));
				Vector2 vector8 = ((num4 == 0) ? list2[num3 + 1] : ((num4 == 1) ? list2[num3 + 2] : list2[num3]));
				if (vector7.y <= clipRect.yMax || vector8.y <= clipRect.yMax)
				{
					if (vector7.y > clipRect.yMax || vector8.y > clipRect.yMax)
					{
						LineSegment lineSegment4 = new LineSegment(vector7, vector8);
						Vector2 position4 = lineSegment4.GetPosition((clipRect.yMax - vector7.y) / (vector8.y - vector7.y) * lineSegment4.Length);
						if (vector7.y > clipRect.yMax)
						{
							list.Add(position4);
						}
						else
						{
							list.Add(vector7);
							list.Add(position4);
						}
					}
					else
					{
						list.Add(vector7);
					}
				}
			}
			for (int num5 = 0; num5 < list.Count - 2; num5++)
			{
				list3.Add(list[0]);
				list3.Add(list[1 + num5]);
				list3.Add(list[2 + num5]);
			}
			list.Clear();
		}
		clippedTriangles.AddRange(list3);
		for (int num6 = 0; num6 < clippedTriangles.Count; num6++)
		{
			for (int num7 = num6 + 1; num7 < clippedTriangles.Count; num7++)
			{
				if ((clippedTriangles[num6] - clippedTriangles[num7]).magnitude < 0.001f)
				{
					clippedTriangles[num7] = clippedTriangles[num6];
				}
			}
		}
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x000A6E4C File Offset: 0x000A504C
	public static Vector2 Bisector(Vector2 direction)
	{
		return new Vector2(direction.y, -direction.x);
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x000A6E60 File Offset: 0x000A5060
	public static bool TriangulateConcavePath(List<Vector2> path, List<int> triangleIndices)
	{
		bool flag = true;
		for (int i = 0; i < 2; i++)
		{
			if (Geometry.TryEarClippingTriangulation(path, triangleIndices, flag))
			{
				return true;
			}
			if (i == 0)
			{
				triangleIndices.Clear();
				flag = !flag;
			}
		}
		return true;
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x000A6E98 File Offset: 0x000A5098
	private static bool TryEarClippingTriangulation(List<Vector2> path, List<int> triangleIndices, bool pathIsClockwise)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < path.Count; i++)
		{
			list.Add(i);
		}
		while (list.Count > 3)
		{
			int count = list.Count;
			int j = 0;
			while (j < list.Count)
			{
				int num = list[j];
				int num2 = list[(j == 0) ? (list.Count - 1) : (j - 1)];
				int num3 = list[(j == list.Count - 1) ? 0 : (j + 1)];
				Vector2 vector = path[num] - path[num2];
				Vector2 vector2 = path[num3] - path[num];
				if (pathIsClockwise)
				{
					if (Vector2.Dot(vector.GetTangent(), vector2) >= 0f)
					{
						goto IL_00CE;
					}
				}
				else if (Vector2.Dot(vector.GetTangent(), vector2) <= 0f)
				{
					goto IL_00CE;
				}
				IL_01D9:
				j++;
				continue;
				IL_00CE:
				Vector2 vector3 = path[num2] - path[num3];
				bool flag = true;
				for (int k = 0; k < list.Count; k++)
				{
					int num4 = list[k];
					if (num4 != num2 && num4 != num && num4 != num3)
					{
						float num5 = Mathf.Sign(Vector2.Dot(vector.GetTangent(), path[num4] - path[num2]));
						float num6 = Mathf.Sign(Vector2.Dot(vector2.GetTangent(), path[num4] - path[num]));
						float num7 = Mathf.Sign(Vector2.Dot(vector3.GetTangent(), path[num4] - path[num3]));
						flag = num5 != num6 || num6 != num7;
						if (!flag)
						{
							break;
						}
					}
				}
				if (flag)
				{
					triangleIndices.Add(num2);
					triangleIndices.Add(num);
					triangleIndices.Add(num3);
					list.RemoveAt(j);
					break;
				}
				goto IL_01D9;
			}
			if (count == list.Count)
			{
				return false;
			}
		}
		triangleIndices.Add(list[0]);
		triangleIndices.Add(list[1]);
		triangleIndices.Add(list[2]);
		return true;
	}

	// Token: 0x02000229 RID: 553
	public struct CircleLineIntersection
	{
		// Token: 0x06001876 RID: 6262 RVA: 0x000A70CD File Offset: 0x000A52CD
		public Vector2 GetIntersection(int index)
		{
			if (index == 0)
			{
				return this.first;
			}
			return this.second;
		}

		// Token: 0x04000E9E RID: 3742
		public Vector2 first;

		// Token: 0x04000E9F RID: 3743
		public Vector2 second;

		// Token: 0x04000EA0 RID: 3744
		public int count;
	}
}
