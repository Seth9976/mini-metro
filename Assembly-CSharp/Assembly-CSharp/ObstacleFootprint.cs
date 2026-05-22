using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000131 RID: 305
public class ObstacleFootprint
{
	// Token: 0x06000CEE RID: 3310 RVA: 0x0004C640 File Offset: 0x0004A840
	public ObstacleFootprint(FPath path)
	{
		this.edgeCount = path.count;
		this.edges = new LineSegment[this.edgeCount];
		for (int i = 0; i < this.edgeCount; i++)
		{
			Vector2 point = path.GetPoint((i == this.edgeCount - 1) ? 0 : (i + 1));
			this.edges[i] = new LineSegment(path.GetPoint(i), point);
		}
	}

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x06000CEF RID: 3311 RVA: 0x0004C6B2 File Offset: 0x0004A8B2
	public int EdgeCount
	{
		get
		{
			return this.edgeCount;
		}
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x0004C6BA File Offset: 0x0004A8BA
	public LineSegment GetEdge(int index)
	{
		return this.edges[index];
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x0004C6C8 File Offset: 0x0004A8C8
	public Vector2 GetCorner(int index)
	{
		if (index == this.EdgeCount)
		{
			return this.edges[0].Start;
		}
		return this.edges[index].Start;
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool Contains(Vector2 point)
	{
		return false;
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x0004C6F8 File Offset: 0x0004A8F8
	public List<TrackSection> GetCrossings(LinkFootprint linkFootprint, bool reverse)
	{
		List<Vector2> list = null;
		int num = ((!reverse) ? 0 : (linkFootprint.LineCount - 1));
		for (int i = 0; i < linkFootprint.LineCount; i++)
		{
			LineSegment line = linkFootprint.GetLine(num);
			List<float> lineSegmentIntersections = this.GetLineSegmentIntersections(line, reverse);
			if (lineSegmentIntersections != null)
			{
				if (list == null)
				{
					list = new List<Vector2>();
				}
				for (int j = 0; j < lineSegmentIntersections.Count; j++)
				{
					Vector2 position = line.GetPosition(lineSegmentIntersections[j] * line.Length);
					if (list.Count <= 0 || (list[list.Count - 1] - position).sqrMagnitude >= 1f)
					{
						list.Add(position);
					}
				}
			}
			num = ((!reverse) ? (num + 1) : (num - 1));
		}
		if (list != null)
		{
			List<TrackSection> list2 = null;
			for (int k = 0; k < list.Count; k += 2)
			{
				TrackSection trackSection = new TrackSection();
				trackSection.StartPosition = list[k];
				if (k + 1 < list.Count)
				{
					trackSection.EndPosition = list[k + 1];
				}
				if (trackSection.IsInfinite || trackSection.Length >= 40f)
				{
					if (list2 == null)
					{
						list2 = new List<TrackSection>();
					}
					list2.Add(trackSection);
				}
			}
			return list2;
		}
		return null;
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x0004C83C File Offset: 0x0004AA3C
	public List<TrackPosition> GetCrossings(Track firstTrack, Track lastTrack, bool reverse)
	{
		List<TrackPosition> list = null;
		Track track = ((!reverse) ? firstTrack : lastTrack);
		while (track != null)
		{
			List<float> lineSegmentIntersections = this.GetLineSegmentIntersections(track.Line, reverse);
			if (lineSegmentIntersections != null)
			{
				if (list == null)
				{
					list = new List<TrackPosition>();
				}
				for (int i = 0; i < lineSegmentIntersections.Count; i++)
				{
					TrackPosition position = track.GetPosition(lineSegmentIntersections[i] * track.Length);
					list.Add(position);
				}
			}
			if (!reverse)
			{
				if (track == lastTrack)
				{
					break;
				}
				track = track.NextTrack;
			}
			else
			{
				if (track == firstTrack)
				{
					break;
				}
				track = track.PreviousTrack;
			}
		}
		return list;
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x0004C8C0 File Offset: 0x0004AAC0
	private List<float> GetLineSegmentIntersections(LineSegment lineSegment, bool reverse)
	{
		List<float> list = null;
		for (int i = 0; i < this.EdgeCount; i++)
		{
			LineSegment edge = this.GetEdge(i);
			Vector2 vector;
			if (Geometry.TryLineSegmentIntersection(lineSegment, edge, out vector, false))
			{
				if (list == null)
				{
					list = new List<float>();
				}
				float num = lineSegment.GetParametricCoordinate(vector);
				int j;
				for (j = 0; j < list.Count; j++)
				{
					if (list[j] == num)
					{
						num = -1f;
						break;
					}
					if ((!reverse && list[j] > num) || (reverse && list[j] < num))
					{
						break;
					}
				}
				if (num != -1f)
				{
					list.Insert(j, num);
				}
			}
		}
		return list;
	}

	// Token: 0x040006DA RID: 1754
	private LineSegment[] edges;

	// Token: 0x040006DB RID: 1755
	private int edgeCount;
}
