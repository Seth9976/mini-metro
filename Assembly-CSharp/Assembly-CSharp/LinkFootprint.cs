using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000123 RID: 291
public class LinkFootprint
{
	// Token: 0x06000C26 RID: 3110 RVA: 0x00048F90 File Offset: 0x00047190
	public LinkFootprint(Link link)
	{
		this.link = link;
		for (int i = 0; i < 4; i++)
		{
			this.lines[i] = default(LineSegment);
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00048FD4 File Offset: 0x000471D4
	public Vector2 Start
	{
		get
		{
			return this.lines[0].Start;
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00048FE7 File Offset: 0x000471E7
	public Station StartStation
	{
		get
		{
			return this.startStation;
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00048FEF File Offset: 0x000471EF
	public CardinalDirection StartDirection
	{
		get
		{
			return this.startDirection;
		}
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x06000C2A RID: 3114 RVA: 0x00048FF7 File Offset: 0x000471F7
	public Vector2 End
	{
		get
		{
			return this.lines[this.lineCount - 1].End;
		}
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00049011 File Offset: 0x00047211
	public Station EndStation
	{
		get
		{
			return this.endStation;
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00049019 File Offset: 0x00047219
	public CardinalDirection EndDirection
	{
		get
		{
			return this.endDirection;
		}
	}

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00049021 File Offset: 0x00047221
	public Vector2 Corner
	{
		get
		{
			return this.corner;
		}
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x0004902C File Offset: 0x0004722C
	public int GetIntersections(LinkFootprint footprint, List<Vector2> intersections)
	{
		int num = 0;
		for (int i = 0; i < this.lineCount; i++)
		{
			for (int j = 0; j < footprint.lineCount; j++)
			{
				Vector2 vector;
				if (Geometry.TryLineSegmentIntersection(this.lines[i], footprint.lines[j], out vector, false))
				{
					float num2 = float.MaxValue;
					if (this.link == null || !this.link.Start.HasPendingConnection)
					{
						num2 = Mathf.Min(num2, (this.Start - vector).sqrMagnitude);
					}
					if (this.link == null || !this.link.End.HasPendingConnection)
					{
						num2 = Mathf.Min(num2, (this.End - vector).sqrMagnitude);
					}
					if (footprint.link == null || !footprint.link.Start.HasPendingConnection)
					{
						num2 = Mathf.Min(num2, (footprint.Start - vector).sqrMagnitude);
					}
					if (footprint.link == null || !footprint.link.End.HasPendingConnection)
					{
						num2 = Mathf.Min(num2, (footprint.End - vector).sqrMagnitude);
					}
					if (num2 > 1E-05f)
					{
						bool flag = false;
						for (int k = 0; k < intersections.Count; k++)
						{
							if (Mathf.Approximately(vector.x, intersections[k].x) && Mathf.Approximately(vector.y, intersections[k].y))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							num++;
							if (intersections != null)
							{
								intersections.Add(vector);
							}
						}
					}
				}
			}
		}
		return num;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x000491E4 File Offset: 0x000473E4
	public float DistanceToPoint(Vector2 globalPoint)
	{
		float num = -1f;
		for (int i = 0; i < this.lineCount; i++)
		{
			float distance = Geometry.GetDistance(this.lines[i], globalPoint);
			if (num == -1f || distance < num)
			{
				num = distance;
			}
		}
		return num;
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x0004922C File Offset: 0x0004742C
	public bool IsPointBeforeCorner(Vector2 globalPoint)
	{
		int num = 0;
		int num2 = this.lineCount;
		if (this.startPlatformLine)
		{
			num2--;
			num = 1;
		}
		if (this.endPlatformLine)
		{
			num2--;
		}
		return num2 < 2 || Geometry.GetDistance(this.lines[num], globalPoint) < Geometry.GetDistance(this.lines[num + 1], globalPoint);
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x0004928C File Offset: 0x0004748C
	public void Update(Link link)
	{
		Vector2 platformPosition = link.Start.PlatformPosition;
		Vector2 platformPosition2 = link.End.PlatformPosition;
		this.lineCount = 0;
		if (link.Start.Platform != 0)
		{
			this.lines[0].Start = link.Start.Position;
			this.lines[0].End = platformPosition;
			this.lineCount++;
			this.startPlatformLine = true;
		}
		else
		{
			this.startPlatformLine = false;
		}
		Vector2 vector;
		if (link.Start.Direction == Direction.Opposite(link.End.Direction))
		{
			this.lines[this.lineCount].Start = platformPosition;
			this.lines[this.lineCount].End = platformPosition2;
			this.corner = platformPosition2;
			this.lineCount++;
		}
		else if (!Geometry.TryLineIntersection(link.Start.PlatformPosition, link.Start.Direction, link.End.PlatformPosition, link.End.Direction, out vector) | (Mathf.Min((platformPosition - vector).sqrMagnitude, (platformPosition2 - vector).sqrMagnitude) <= 0f))
		{
			this.lines[this.lineCount].Start = platformPosition;
			this.lines[this.lineCount].End = platformPosition2;
			this.corner = platformPosition2;
			this.lineCount++;
		}
		else
		{
			this.lines[this.lineCount].Start = platformPosition;
			this.lines[this.lineCount].End = vector;
			this.lineCount++;
			this.lines[this.lineCount].Start = vector;
			this.lines[this.lineCount].End = platformPosition2;
			this.lineCount++;
			this.corner = vector;
		}
		if (link.End.Platform != 0)
		{
			this.lines[this.lineCount].Start = platformPosition2;
			this.lines[this.lineCount].End = link.End.Position;
			this.lineCount++;
			this.endPlatformLine = true;
		}
		else
		{
			this.endPlatformLine = false;
		}
		this.startStation = link.Start.Station;
		this.startDirection = link.Start.Direction;
		this.endStation = link.End.Station;
		this.endDirection = link.End.Direction;
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x00049547 File Offset: 0x00047747
	public void Update(Station start, Station end)
	{
		this.Update(start, end.Position);
		this.endStation = end;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x0004955D File Offset: 0x0004775D
	public void Update(Station start, Vector2 end)
	{
		this.lines[0].Start = start.Position;
		this.lines[0].End = end;
		this.lineCount = 1;
		this.startStation = start;
		this.endStation = null;
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x0004959D File Offset: 0x0004779D
	public LineSegment GetLine(int lineIndex)
	{
		return this.lines[lineIndex];
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06000C35 RID: 3125 RVA: 0x000495AB File Offset: 0x000477AB
	public int LineCount
	{
		get
		{
			return this.lineCount;
		}
	}

	// Token: 0x0400068F RID: 1679
	private Link link;

	// Token: 0x04000690 RID: 1680
	private LineSegment[] lines = new LineSegment[4];

	// Token: 0x04000691 RID: 1681
	private Vector2 corner;

	// Token: 0x04000692 RID: 1682
	private int lineCount;

	// Token: 0x04000693 RID: 1683
	private bool startPlatformLine;

	// Token: 0x04000694 RID: 1684
	private bool endPlatformLine;

	// Token: 0x04000695 RID: 1685
	private Station startStation;

	// Token: 0x04000696 RID: 1686
	private Station endStation;

	// Token: 0x04000697 RID: 1687
	private CardinalDirection startDirection;

	// Token: 0x04000698 RID: 1688
	private CardinalDirection endDirection;
}
