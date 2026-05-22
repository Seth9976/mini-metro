using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000133 RID: 307
public class ObstacleHullNode
{
	// Token: 0x06000D02 RID: 3330 RVA: 0x0004D8E8 File Offset: 0x0004BAE8
	public ObstacleHullNode(Rect rect)
	{
		this.rect = rect;
		this.lineIndices = null;
		this.nodes = null;
		this.edges[0] = new LineSegment(new Vector2(rect.xMin, rect.yMin), new Vector2(rect.xMin, rect.yMax));
		this.edges[1] = new LineSegment(new Vector2(rect.xMax, rect.yMin), new Vector2(rect.xMax, rect.yMax));
		this.edges[2] = new LineSegment(new Vector2(rect.xMin, rect.yMin), new Vector2(rect.xMax, rect.yMin));
		this.edges[3] = new LineSegment(new Vector2(rect.xMin, rect.yMax), new Vector2(rect.xMax, rect.yMax));
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x0004D9F8 File Offset: 0x0004BBF8
	public bool IsPointInObstacle(Vector2 point)
	{
		if (!this.IsPointInRect(point))
		{
			return false;
		}
		if (this.triangles != null)
		{
			for (int i = 0; i < this.triangles.Count; i += 3)
			{
				if (Geometry.IsPointInTriangle(point, this.triangles[i], this.triangles[i + 1], this.triangles[i + 2]))
				{
					return true;
				}
			}
		}
		return this.nodes != null && (this.nodes[0].IsPointInObstacle(point) || this.nodes[1].IsPointInObstacle(point));
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x0004DA8C File Offset: 0x0004BC8C
	public bool DoesCross(LineSegment line, ObstacleHull hull)
	{
		if (this.lineIndices == null && this.nodes == null)
		{
			return false;
		}
		if (!this.IsLineInRect(line))
		{
			return false;
		}
		if (this.lineIndices != null)
		{
			for (int i = 0; i < this.lineIndices.Count; i++)
			{
				if (hull.DoesLineIntersect(line, this.lineIndices[i]))
				{
					return true;
				}
			}
		}
		else if (this.nodes != null)
		{
			return this.nodes[0].DoesCross(line, hull) || this.nodes[1].DoesCross(line, hull);
		}
		return false;
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x0004DB1C File Offset: 0x0004BD1C
	public float GetFirstCrossing(LineSegment line, bool reverse, ObstacleHull hull)
	{
		float num = -1f;
		if (this.lineIndices == null && this.nodes == null)
		{
			return -1f;
		}
		if (!this.IsLineInRect(line))
		{
			return -1f;
		}
		if (this.lineIndices != null)
		{
			for (int i = 0; i < this.lineIndices.Count; i++)
			{
				float lineIntersection = hull.GetLineIntersection(line, this.lineIndices[i]);
				if (lineIntersection != -1f && (num == -1f || (!reverse && lineIntersection < num) || (reverse && lineIntersection > num)))
				{
					num = lineIntersection;
				}
			}
		}
		else if (this.nodes != null)
		{
			for (int j = 0; j < 2; j++)
			{
				float firstCrossing = this.nodes[j].GetFirstCrossing(line, reverse, hull);
				if (firstCrossing != -1f && (num == -1f || (!reverse && firstCrossing < num) || (reverse && firstCrossing > num)))
				{
					num = firstCrossing;
				}
			}
		}
		return num;
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x0004DBF4 File Offset: 0x0004BDF4
	public void GetCrossing(LineSegment line, ObstacleHull hull, out float firstCrossing, out float lastCrossing)
	{
		firstCrossing = -1f;
		lastCrossing = -1f;
		if (this.lineIndices == null && this.nodes == null)
		{
			return;
		}
		if (!this.IsLineInRect(line))
		{
			return;
		}
		if (this.lineIndices != null)
		{
			for (int i = 0; i < this.lineIndices.Count; i++)
			{
				float lineIntersection = hull.GetLineIntersection(line, this.lineIndices[i]);
				if (lineIntersection != -1f)
				{
					if (firstCrossing == -1f || firstCrossing > lineIntersection)
					{
						firstCrossing = lineIntersection;
					}
					if (lastCrossing == -1f || lastCrossing < lineIntersection)
					{
						lastCrossing = lineIntersection;
					}
				}
			}
			return;
		}
		if (this.nodes != null)
		{
			for (int j = 0; j < 2; j++)
			{
				float num;
				float num2;
				this.nodes[j].GetCrossing(line, hull, out num, out num2);
				if (firstCrossing == -1f || firstCrossing > num)
				{
					firstCrossing = num;
				}
				if (lastCrossing == -1f || lastCrossing < num2)
				{
					lastCrossing = num2;
				}
			}
		}
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x0004DCDC File Offset: 0x0004BEDC
	public List<float> GetCrossings(LineSegment line, ObstacleHull hull)
	{
		if (this.lineIndices == null && this.nodes == null)
		{
			return null;
		}
		if (!this.IsLineInRect(line))
		{
			return null;
		}
		List<float> list = null;
		if (this.lineIndices != null)
		{
			for (int i = 0; i < this.lineIndices.Count; i++)
			{
				float lineIntersection = hull.GetLineIntersection(line, this.lineIndices[i]);
				if (lineIntersection != -1f)
				{
					if (list == null)
					{
						list = new List<float>();
					}
					this.AddIntersectionCoordinate(list, lineIntersection);
				}
			}
		}
		else if (this.nodes != null)
		{
			for (int j = 0; j < 2; j++)
			{
				List<float> crossings = this.nodes[j].GetCrossings(line, hull);
				if (crossings != null)
				{
					if (list == null)
					{
						list = crossings;
					}
					else
					{
						for (int k = 0; k < crossings.Count; k++)
						{
							this.AddIntersectionCoordinate(list, crossings[k]);
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000D08 RID: 3336 RVA: 0x0004DDAD File Offset: 0x0004BFAD
	private bool IsPointInRect(Vector2 point)
	{
		return this.rect.Contains(point);
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x0004DDBC File Offset: 0x0004BFBC
	private bool IsLineInRect(LineSegment line)
	{
		Vector2 vector;
		return this.edges[0].IsNull || (this.rect.Contains(line.Start) || this.rect.Contains(line.End)) || (Geometry.TryLineSegmentIntersection(line, this.edges[0], out vector, false) || Geometry.TryLineSegmentIntersection(line, this.edges[1], out vector, false) || Geometry.TryLineSegmentIntersection(line, this.edges[2], out vector, false) || Geometry.TryLineSegmentIntersection(line, this.edges[3], out vector, false));
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x0004DE68 File Offset: 0x0004C068
	private void AddIntersectionCoordinate(List<float> intersections, float newIntersection)
	{
		int i;
		for (i = 0; i < intersections.Count; i++)
		{
			if (intersections[i] == newIntersection)
			{
				return;
			}
			if (intersections[i] > newIntersection)
			{
				break;
			}
		}
		intersections.Insert(i, newIntersection);
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x0004DEA8 File Offset: 0x0004C0A8
	public void Balance(List<Vector2> triangles, LineSegment[] hullEdges)
	{
		global::Metro.Debug.Assert(triangles.Count % 3 == 0);
		this.triangles = triangles;
		this.lineIndices = new List<int>();
		for (int i = 0; i < triangles.Count / 3; i++)
		{
			for (int j = 0; j < hullEdges.Length; j++)
			{
				if ((hullEdges[j].Start == triangles[i * 3] || hullEdges[j].Start == triangles[i * 3 + 1] || hullEdges[j].Start == triangles[i * 3 + 2]) && (hullEdges[j].End == triangles[i * 3] || hullEdges[j].End == triangles[i * 3 + 1] || hullEdges[j].End == triangles[i * 3 + 2]) && !this.lineIndices.Contains(j))
				{
					this.lineIndices.Add(j);
				}
			}
		}
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x0004DFD0 File Offset: 0x0004C1D0
	public static ObstacleHullNode Merge(ObstacleHullNode nodeLeft, ObstacleHullNode nodeRight)
	{
		float num = Mathf.Min(nodeLeft.rect.xMin, nodeRight.rect.xMin);
		float num2 = Mathf.Min(nodeLeft.rect.xMax, nodeRight.rect.xMax);
		float num3 = Mathf.Min(nodeLeft.rect.yMin, nodeRight.rect.yMin);
		float num4 = Mathf.Min(nodeLeft.rect.yMax, nodeRight.rect.yMax);
		ObstacleHullNode obstacleHullNode = new ObstacleHullNode(new Rect(num, num3, num2 - num, num4 - num3));
		obstacleHullNode.nodes = new ObstacleHullNode[] { nodeLeft, nodeRight };
		List<Vector2> list = new List<Vector2>();
		list.AddRange(nodeLeft.triangles);
		list.AddRange(nodeRight.triangles);
		obstacleHullNode.triangles = list;
		return obstacleHullNode;
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x0004E0A4 File Offset: 0x0004C2A4
	public static ObstacleHullNode FromStream(BinaryReader reader)
	{
		ObstacleHullNode obstacleHullNode = new ObstacleHullNode(new Rect(0f, 0f, 0f, 0f)
		{
			min = new Vector2(reader.ReadSingle(), reader.ReadSingle()),
			max = new Vector2(reader.ReadSingle(), reader.ReadSingle())
		});
		int num = reader.ReadInt32();
		if (num > 0)
		{
			obstacleHullNode.lineIndices = new List<int>(num);
			for (int i = 0; i < num; i++)
			{
				obstacleHullNode.lineIndices.Add(reader.ReadInt32());
			}
		}
		int num2 = reader.ReadInt32();
		if (num2 > 0)
		{
			obstacleHullNode.triangles = new List<Vector2>(num2 * 3);
			for (int j = 0; j < num2 * 3; j++)
			{
				obstacleHullNode.triangles.Add(new Vector2(reader.ReadSingle(), reader.ReadSingle()));
			}
		}
		if (reader.ReadInt32() == 2)
		{
			obstacleHullNode.nodes = new ObstacleHullNode[2];
			obstacleHullNode.nodes[0] = ObstacleHullNode.FromStream(reader);
			obstacleHullNode.nodes[1] = ObstacleHullNode.FromStream(reader);
		}
		return obstacleHullNode;
	}

	// Token: 0x040006DF RID: 1759
	private ObstacleHullNode[] nodes;

	// Token: 0x040006E0 RID: 1760
	private List<int> lineIndices;

	// Token: 0x040006E1 RID: 1761
	private Rect rect;

	// Token: 0x040006E2 RID: 1762
	private LineSegment[] edges = new LineSegment[4];

	// Token: 0x040006E3 RID: 1763
	private List<Vector2> triangles;
}
