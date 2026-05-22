using System;
using System.IO;
using UnityEngine;

// Token: 0x0200022D RID: 557
public class Triangle
{
	// Token: 0x06001894 RID: 6292 RVA: 0x000A7848 File Offset: 0x000A5A48
	public Triangle(Vector2 a, Vector2 b, Vector2 c)
	{
		this.points[0] = a;
		this.points[1] = b;
		this.points[2] = c;
		for (int i = 0; i < 3; i++)
		{
			this.edges[i] = new LineSegment(this.points[i], this.points[(i == 2) ? 0 : (i + 1)]);
			this.edgeTangents[i] = this.edges[i].Direction.GetTangent();
		}
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000A7906 File Offset: 0x000A5B06
	public Vector2 GetPoint(int index)
	{
		return this.points[index];
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x000A7914 File Offset: 0x000A5B14
	public bool Contains(Vector2 point)
	{
		float num = Mathf.Sign(Vector2.Dot(this.edgeTangents[0], point - this.points[0]));
		float num2 = Mathf.Sign(Vector2.Dot(this.edgeTangents[1], point - this.points[1]));
		float num3 = Mathf.Sign(Vector2.Dot(this.edgeTangents[2], point - this.points[2]));
		return num == num2 && num == num3;
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x000A79A8 File Offset: 0x000A5BA8
	public float SquaredDistanceToPoint(Vector2 point)
	{
		if (this.Contains(point))
		{
			return 0f;
		}
		return Mathf.Min(Mathf.Min(Geometry.GetSquaredDistance(this.edges[0], point), Geometry.GetSquaredDistance(this.edges[1], point)), Geometry.GetSquaredDistance(this.edges[2], point));
	}

	// Token: 0x170006A9 RID: 1705
	// (get) Token: 0x06001898 RID: 6296 RVA: 0x000A7A04 File Offset: 0x000A5C04
	public float Area
	{
		get
		{
			if (this.area == 0f)
			{
				float magnitude = (this.points[1] - this.points[0]).magnitude;
				float magnitude2 = (this.points[2] - this.points[1]).magnitude;
				float magnitude3 = (this.points[0] - this.points[2]).magnitude;
				float num = (magnitude + magnitude2 + magnitude3) * 0.5f;
				this.area = Mathf.Sqrt(num * (num - magnitude) * (num - magnitude2) * (num - magnitude3));
			}
			return this.area;
		}
	}

	// Token: 0x170006AA RID: 1706
	// (get) Token: 0x06001899 RID: 6297 RVA: 0x000A7AC0 File Offset: 0x000A5CC0
	public Vector2 RandomPoint
	{
		get
		{
			float num = global::UnityEngine.Random.value;
			float num2 = global::UnityEngine.Random.value;
			if (num + num2 > 1f)
			{
				float num3 = num;
				num = 1f - num2;
				num2 = 1f - num3;
			}
			Vector2 vector = this.points[1] - this.points[0];
			Vector2 vector2 = this.points[2] - this.points[0];
			return this.points[0] + vector * num + vector2 * num2;
		}
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x000A7B58 File Offset: 0x000A5D58
	public bool ToStream(BinaryWriter writer)
	{
		for (int i = 0; i < 3; i++)
		{
			writer.Write(this.points[i].x);
			writer.Write(this.points[i].y);
		}
		return true;
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x000A7BA0 File Offset: 0x000A5DA0
	public static Triangle FromStream(BinaryReader reader)
	{
		Vector2 vector = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		Vector2 vector2 = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		Vector2 vector3 = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		return new Triangle(vector, vector2, vector3);
	}

	// Token: 0x04000EAE RID: 3758
	private Vector2[] points = new Vector2[3];

	// Token: 0x04000EAF RID: 3759
	private LineSegment[] edges = new LineSegment[3];

	// Token: 0x04000EB0 RID: 3760
	private Vector2[] edgeTangents = new Vector2[3];

	// Token: 0x04000EB1 RID: 3761
	private float area;
}
