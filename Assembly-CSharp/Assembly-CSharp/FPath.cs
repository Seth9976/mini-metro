using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000196 RID: 406
public class FPath
{
	// Token: 0x060011ED RID: 4589 RVA: 0x00067134 File Offset: 0x00065334
	public FPath(int numPoints, bool looping = false)
	{
		this._points = new List<Vector2>(numPoints);
		for (int i = 0; i < numPoints; i++)
		{
			this._points.Add(new Vector2(0f, 0f));
		}
		this._looping = looping;
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x00067180 File Offset: 0x00065380
	public FPath(bool looping = false)
	{
		this._points = new List<Vector2>();
		this._looping = looping;
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0006719A File Offset: 0x0006539A
	public void AddPoint(Vector2 point)
	{
		this._points.Add(point);
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x000671A8 File Offset: 0x000653A8
	public void AddPoints(IEnumerable<Vector2> points)
	{
		this._points.AddRange(points);
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x000671B6 File Offset: 0x000653B6
	public void AddArc(Vector2 centre, float radius, float startAngle, float length, bool skipLastPoint = false, float resolutionScale = 1f)
	{
		this._points.AddRange(FPath.GenerateArc(centre, radius, startAngle, length, skipLastPoint, resolutionScale));
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x000671D4 File Offset: 0x000653D4
	public void AddCircle(Vector2 centre, float radius, float resolutionScale = 1f)
	{
		int num = Mathf.CeilToInt((float)Constants.CIRCLE_RESOLUTION * resolutionScale);
		for (int i = 0; i < num; i++)
		{
			float num2 = (float)i / (float)num;
			this.AddPoint(new Vector2(centre.x - Mathf.Cos(num2 * 3.1415927f * 2f) * radius, centre.y + Mathf.Sin(num2 * 3.1415927f * 2f) * radius));
		}
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x00067244 File Offset: 0x00065444
	public bool AddCorner(LineSegment line0, LineSegment line1, float radius)
	{
		if (line0.End != line1.Start)
		{
			return false;
		}
		CardinalDirection cardinalDirection = Direction.FromVector(line0.Direction);
		CardinalDirection cardinalDirection2 = Direction.FromVector(line1.Direction);
		if (cardinalDirection == cardinalDirection2 || cardinalDirection == Direction.Opposite(cardinalDirection2))
		{
			this.AddPoint(line0.End);
			return true;
		}
		float num = Mathf.Min(line0.Length, line1.Length) * 0.4f;
		radius = Mathf.Min(radius, num);
		int num2 = ((Vector2.Dot(line0.Direction.GetTangent(), line1.Direction) > 0f) ? 1 : (-1));
		Vector2 vector = line0.Direction.GetTangent().normalized + line1.Direction.GetTangent().normalized;
		vector.Normalize();
		Vector2 vector2 = line0.End + vector * radius * (float)num2;
		radius = Mathf.Abs(Vector2.Dot(line0.Direction.GetTangent(), vector2 - line0.End));
		float num3 = Direction.ToRadians(Direction.Rotate(cardinalDirection, -2 * num2));
		float num4 = Direction.ToRadians(Direction.Rotate(cardinalDirection2, -2 * num2));
		float radianDelta = RXMath.GetRadianDelta(num3, num4);
		int num5 = Constants.CIRCLE_RESOLUTION / 8 * Direction.Difference(cardinalDirection, cardinalDirection2);
		for (int i = 0; i <= num5; i++)
		{
			float num6 = (float)i / (float)num5;
			float num7 = num3 + radianDelta * num6;
			this.AddPoint(new Vector2(vector2.x + Mathf.Cos(num7) * radius, vector2.y + Mathf.Sin(num7) * radius));
		}
		return true;
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x000673F0 File Offset: 0x000655F0
	public void SetPoint(int index, Vector2 point)
	{
		this._points[index] = point;
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x000673FF File Offset: 0x000655FF
	public Vector2 GetPoint(int index)
	{
		if (this.isLooping)
		{
			return this._points[(index + this.count) % this.count];
		}
		return this._points[index];
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x00067430 File Offset: 0x00065630
	public FGeo Stroke(FBrush brush, FStrokePosition position, bool indexGeo, float previouslyStrokedLength = 0f, Rect? clipRect = null, FStrokeAlphaFringeGeneration alphaFringeGeneration = FStrokeAlphaFringeGeneration.All)
	{
		global::Metro.Debug.Assert(this.count > 1);
		FGeo fgeo = brush.Stroke(this, position, (clipRect != null) ? FStrokeAlphaFringeGeneration.None : alphaFringeGeneration, indexGeo, previouslyStrokedLength);
		if (clipRect != null)
		{
			fgeo.Clip(clipRect.Value);
			if (alphaFringeGeneration != FStrokeAlphaFringeGeneration.None)
			{
				fgeo.AddAlphaFringe();
			}
		}
		return fgeo;
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x00067488 File Offset: 0x00065688
	public FGeo Fill(FFillType type = FFillType.TriangleFanMidpoint, Rect? clipRect = null, bool generateAlphaFringe = true)
	{
		global::Metro.Debug.Assert(this.count >= 3);
		FGeo fgeo = new FGeo(FFacetType.Triangle, true, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
		if (type == FFillType.Concave)
		{
			List<int> list = new List<int>();
			if (!Geometry.TriangulateConcavePath(this._points, list))
			{
				return null;
			}
			for (int i = 0; i < list.Count; i++)
			{
				fgeo.AddVertex(this._points[list[i]], true);
			}
		}
		else if (type == FFillType.TriangleFanMidpoint)
		{
			Vector2 vector = new Vector2(float.MinValue, float.MinValue);
			Vector2 vector2 = new Vector2(float.MaxValue, float.MaxValue);
			for (int j = 0; j < this.count; j++)
			{
				vector.x = Mathf.Max(vector.x, this._points[j].x);
				vector.y = Mathf.Max(vector.y, this._points[j].y);
				vector2.x = Mathf.Min(vector2.x, this._points[j].x);
				vector2.y = Mathf.Min(vector2.y, this._points[j].y);
			}
			Vector2 vector3 = (vector + vector2) * 0.5f;
			for (int k = 0; k < this.count; k++)
			{
				fgeo.AddVertex(vector3, true);
				fgeo.AddVertex(this.GetPoint(k), true);
				fgeo.AddVertex(this.GetPoint((k == this.count - 1) ? 0 : (k + 1)), true);
			}
		}
		else if (type == FFillType.HalfColumn)
		{
			int num = this._points.Count / 2;
			int num2 = num;
			if (!this._looping)
			{
				num2--;
			}
			for (int l = 0; l < num2; l++)
			{
				fgeo.AddVertex(this.GetPoint(l), true);
				fgeo.AddVertex(this.GetPoint(l + num), true);
				fgeo.AddVertex(this.GetPoint((l + 1) % num), true);
				fgeo.AddVertex(this.GetPoint((l + 1) % num), true);
				fgeo.AddVertex(this.GetPoint(l + num), true);
				fgeo.AddVertex(this.GetPoint((l + 1) % num + num), true);
			}
		}
		else
		{
			for (int m = 0; m < this.count - 2; m++)
			{
				fgeo.AddVertex(this.GetPoint(0), true);
				fgeo.AddVertex(this.GetPoint(m + 1), true);
				fgeo.AddVertex(this.GetPoint(m + 2), true);
			}
		}
		if (clipRect != null)
		{
			fgeo.Clip(clipRect.Value);
			if (generateAlphaFringe)
			{
				fgeo.AddAlphaFringe();
			}
		}
		else if (generateAlphaFringe)
		{
			fgeo.AddAlphaFringe(this, false);
		}
		return fgeo;
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x0006776C File Offset: 0x0006596C
	public List<Triangle> Triangulate()
	{
		global::Metro.Debug.Assert(this.count >= 3);
		List<int> list = new List<int>();
		if (!Geometry.TriangulateConcavePath(this._points, list))
		{
			return null;
		}
		List<Triangle> list2 = new List<Triangle>(list.Count / 3);
		for (int i = 0; i < list.Count; i += 3)
		{
			list2.Add(new Triangle(this._points[list[i]], this._points[list[i + 1]], this._points[list[i + 2]]));
		}
		return list2;
	}

	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00067805 File Offset: 0x00065A05
	// (set) Token: 0x060011FA RID: 4602 RVA: 0x0006780D File Offset: 0x00065A0D
	public bool isLooping
	{
		get
		{
			return this._looping;
		}
		set
		{
			this._looping = value;
		}
	}

	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x060011FB RID: 4603 RVA: 0x00067816 File Offset: 0x00065A16
	public int count
	{
		get
		{
			return this._points.Count;
		}
	}

	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x060011FC RID: 4604 RVA: 0x00067824 File Offset: 0x00065A24
	public float length
	{
		get
		{
			float num = 0f;
			for (int i = 1; i < this.count; i++)
			{
				num += (this._points[i] - this._points[i - 1]).magnitude;
			}
			return num;
		}
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00067874 File Offset: 0x00065A74
	public FPath.EdgeList GetEdges(float maxLength = -1f, float cutAt = -1f)
	{
		FPath.edges.edgeCount = 0;
		if (maxLength == -1f || this.isLooping)
		{
			int num = (this.isLooping ? this.count : (this.count - 1));
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				Vector2 point = this.GetPoint(num2);
				Vector2 point2 = this.GetPoint((i == this.count - 1) ? 0 : (i + 1));
				if (!Mathf.Approximately((point - point2).sqrMagnitude, 0f))
				{
					FPath.edges.AddEdge(new LineSegment(point, point2));
					num2 = i + 1;
				}
			}
		}
		else
		{
			float num3 = 0f;
			for (int j = 1; j < this._points.Count; j++)
			{
				Vector2 vector = this._points[j - 1];
				Vector2 vector2 = this._points[j];
				Vector2 vector3 = vector2 - vector;
				float num4 = vector3.magnitude;
				vector3 /= num4;
				if (cutAt < maxLength && num3 < cutAt && num3 + num4 > cutAt)
				{
					float num5 = cutAt - num3;
					if (num5 > 0.1f)
					{
						Vector2 vector4 = vector + vector3 * num5;
						FPath.edges.AddEdge(new LineSegment(vector, vector4));
						vector = vector4;
						num4 -= num5;
						num3 = cutAt;
					}
				}
				if (num3 + num4 >= maxLength)
				{
					num4 = maxLength - num3;
					if (num4 < 0.1f)
					{
						break;
					}
					vector2 = vector + vector3 * num4;
					num3 = maxLength;
				}
				else
				{
					num3 += num4;
				}
				FPath.edges.AddEdge(new LineSegment(vector, vector2));
				if (num3 >= maxLength)
				{
					break;
				}
			}
		}
		return FPath.edges;
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00067A2C File Offset: 0x00065C2C
	public void Reverse()
	{
		int num = this._points.Count - 1;
		for (int i = 0; i < this._points.Count / 2; i++)
		{
			Vector2 vector = this._points[i];
			this._points[i] = this._points[num];
			this._points[num] = vector;
			num--;
		}
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00067A98 File Offset: 0x00065C98
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this._points.Count);
		writer.Write(this._looping);
		for (int i = 0; i < this._points.Count; i++)
		{
			writer.Write(this._points[i].x);
			writer.Write(this._points[i].y);
		}
		return true;
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00067B08 File Offset: 0x00065D08
	public static List<Vector2> GenerateArc(Vector2 centre, float radius, float startAngle, float length, bool skipLastPoint = false, float resolutionScale = 1f)
	{
		List<Vector2> list = new List<Vector2>();
		length = Mathf.Clamp(length, -6.2831855f, 6.2831855f);
		float num = 6.2831855f / ((float)Constants.CIRCLE_RESOLUTION * resolutionScale);
		if (length < 0f)
		{
			num *= -1f;
		}
		list.Add(new Vector2(centre.x + Mathf.Cos(startAngle) * radius, centre.y + Mathf.Sin(startAngle) * radius));
		float num2 = startAngle + num;
		while ((length > 0f && num2 < startAngle + length) || (length < 0f && num2 > startAngle + length))
		{
			Vector2 vector = new Vector2(centre.x + Mathf.Cos(num2) * radius, centre.y + Mathf.Sin(num2) * radius);
			list.Add(vector);
			num2 += num;
		}
		if (!skipLastPoint)
		{
			list.Add(new Vector2(centre.x + Mathf.Cos(startAngle + length) * radius, centre.y + Mathf.Sin(startAngle + length) * radius));
		}
		return list;
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00067BFC File Offset: 0x00065DFC
	public static FPath FromStream(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		bool flag = reader.ReadBoolean();
		FPath fpath = new FPath(num, flag);
		for (int i = 0; i < num; i++)
		{
			fpath.SetPoint(i, new Vector2(reader.ReadSingle(), reader.ReadSingle()));
		}
		return fpath;
	}

	// Token: 0x04000A69 RID: 2665
	public List<Vector2> _points;

	// Token: 0x04000A6A RID: 2666
	private bool _looping;

	// Token: 0x04000A6B RID: 2667
	private static FPath.EdgeList edges = new FPath.EdgeList();

	// Token: 0x02000197 RID: 407
	public class EdgeList
	{
		// Token: 0x06001203 RID: 4611 RVA: 0x00067C50 File Offset: 0x00065E50
		public EdgeList()
		{
			this.edges = new LineSegment[1024];
			this.edgeCount = 0;
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00067C70 File Offset: 0x00065E70
		public void AddEdge(LineSegment edge)
		{
			if (this.edgeCount >= this.edges.Length)
			{
				Array.Resize<LineSegment>(ref this.edges, this.edges.Length * 2);
			}
			this.edges[this.edgeCount] = edge;
			this.edgeCount++;
		}

		// Token: 0x1700051D RID: 1309
		public LineSegment this[int index]
		{
			get
			{
				return this.edges[index];
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x00067CD0 File Offset: 0x00065ED0
		public int Length
		{
			get
			{
				return this.edgeCount;
			}
		}

		// Token: 0x04000A6C RID: 2668
		public LineSegment[] edges;

		// Token: 0x04000A6D RID: 2669
		public int edgeCount;
	}
}
