using System;
using Metro;
using UnityEngine;

// Token: 0x0200011B RID: 283
public class LinkConnection
{
	// Token: 0x06000BE7 RID: 3047 RVA: 0x00047DBF File Offset: 0x00045FBF
	public LinkConnection(LinkStop stop0, LinkStop stop1)
	{
		this.stops[0] = stop0;
		this.stops[1] = stop1;
		this.forceDiscontinuous = false;
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x00047DF8 File Offset: 0x00045FF8
	public void Release()
	{
		for (int i = 0; i < 2; i++)
		{
			this.stops[i].RemoveConnection(this);
			this.stops[i] = null;
		}
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x00047E28 File Offset: 0x00046028
	public LineSegment GetWeld(LinkStop stop)
	{
		int stopIndex = this.GetStopIndex(stop);
		if (stopIndex == -1)
		{
			return LineSegment.Null;
		}
		return this.welds[stopIndex];
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x00047E54 File Offset: 0x00046054
	public void SetWeld(LinkStop stop, LineSegment weld)
	{
		int stopIndex = this.GetStopIndex(stop);
		if (stopIndex == -1)
		{
			return;
		}
		this.welds[stopIndex] = weld;
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x00047E7C File Offset: 0x0004607C
	public Spline GetWeldSpline(LinkStop start)
	{
		if (this.welds[0].IsNull || this.welds[1].IsNull)
		{
			return null;
		}
		int stopIndex = this.GetStopIndex(start);
		if (stopIndex == -1)
		{
			return null;
		}
		Spline spline = new Spline(Spline.Type.Casteljau, false);
		if (!this.IsContinuous && !this.IsReciprocal)
		{
			int num = ((this.stops[0].Connection == this) ? 0 : 1);
			LinkStop linkStop = this.stops[1 - num];
			LinkConnection connection = linkStop.Connection;
			if (connection != null)
			{
				global::Metro.Debug.Assert(connection.IsContinuous || connection.IsReciprocal);
			}
			Spline spline2 = ((connection != null) ? connection.GetWeldSpline(linkStop) : null);
			if (spline2 != null)
			{
				Vector2 pointAt = spline2.GetPointAt(0.5f);
				float magnitude = (this.welds[num].Start - this.welds[num].End).magnitude;
				Vector2 vector = this.welds[num].Start - pointAt;
				vector.Normalize();
				if (stopIndex == num)
				{
					spline.AddControlPoint(this.welds[num].Start);
					spline.AddControlPoint(this.welds[num].End);
					spline.AddControlPoint(pointAt + vector * magnitude);
					spline.AddControlPoint(pointAt);
				}
				else
				{
					spline.AddControlPoint(pointAt);
					spline.AddControlPoint(pointAt + vector * magnitude);
					spline.AddControlPoint(this.welds[num].End);
					spline.AddControlPoint(this.welds[num].Start);
				}
				return spline;
			}
		}
		spline.AddControlPoint(this.welds[stopIndex].Start);
		spline.AddControlPoint(this.welds[stopIndex].End);
		spline.AddControlPoint(this.welds[1 - stopIndex].End);
		spline.AddControlPoint(this.welds[1 - stopIndex].Start);
		return spline;
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x0004809C File Offset: 0x0004629C
	public LinkStop GetOtherStop(LinkStop stop)
	{
		int stopIndex = this.GetStopIndex(stop);
		if (stopIndex == -1)
		{
			return null;
		}
		return this.stops[1 - stopIndex];
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06000BED RID: 3053 RVA: 0x000480C4 File Offset: 0x000462C4
	public float WeldRadius
	{
		get
		{
			if ((this.stops[0].Link.State & LinkState.LIVE) == (LinkState)0 || (this.stops[1].Link.State & LinkState.LIVE) == (LinkState)0)
			{
				return 0f;
			}
			float num = -1f;
			if (this.stops[0].PlatformPosition == this.stops[1].PlatformPosition && Direction.Difference(this.stops[0].Direction, this.stops[1].Direction) > 2)
			{
				num = 0f;
			}
			if (!this.IsContinuous)
			{
				num = 0f;
			}
			if (num == -1f)
			{
				num = 30f;
			}
			if (!this.IsReciprocal)
			{
				int num2 = ((this.stops[0].Connection != this) ? 0 : 1);
				if (this.stops[num2].Connection != null)
				{
					num = Mathf.Max(num, this.stops[num2].Connection.WeldRadius);
				}
			}
			return num;
		}
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06000BEE RID: 3054 RVA: 0x000481B6 File Offset: 0x000463B6
	// (set) Token: 0x06000BEF RID: 3055 RVA: 0x000481E4 File Offset: 0x000463E4
	public bool IsContinuous
	{
		get
		{
			return !this.forceDiscontinuous && Direction.Difference(this.stops[0].Direction, this.stops[1].Direction) > 1;
		}
		set
		{
			this.forceDiscontinuous = !value;
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x000481F0 File Offset: 0x000463F0
	public bool IsReciprocal
	{
		get
		{
			return this.stops[0].Connection == this && this.stops[1].Connection == this;
		}
	}

	// Token: 0x06000BF1 RID: 3057 RVA: 0x00048214 File Offset: 0x00046414
	public static bool Connect(Link x, Link y)
	{
		LinkStop linkStop;
		LinkStop linkStop2;
		if (x.Start.Station == y.End.Station)
		{
			linkStop = x.Start;
			linkStop2 = y.End;
		}
		else
		{
			if (x.End.Station != y.Start.Station)
			{
				return false;
			}
			linkStop = x.End;
			linkStop2 = y.Start;
		}
		LinkConnection linkConnection = new LinkConnection(linkStop, linkStop2);
		if (linkStop.Link.State == LinkState.ACTIVE && (linkStop2.Link.State == LinkState.PENDING || linkStop2.Link.State == LinkState.DANGLING))
		{
			linkStop2.Connection = linkConnection;
			linkStop.AddInboundConnection(linkConnection);
		}
		else if (linkStop2.Link.State == LinkState.ACTIVE && (linkStop.Link.State == LinkState.PENDING || linkStop.Link.State == LinkState.DANGLING))
		{
			linkStop.Connection = linkConnection;
			linkStop2.AddInboundConnection(linkConnection);
		}
		else
		{
			linkStop.Connection = linkConnection;
			linkStop2.Connection = linkConnection;
		}
		return true;
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x00048300 File Offset: 0x00046500
	public override string ToString()
	{
		return string.Format("[LinkConnection Stops=[{0}, {1}]]", (this.stops[0] == null || this.stops[0].Link == null) ? (-1) : this.stops[0].Link.Id, (this.stops[1] == null || this.stops[1].Link == null) ? (-1) : this.stops[1].Link.Id);
	}

	// Token: 0x06000BF3 RID: 3059 RVA: 0x0004837D File Offset: 0x0004657D
	private int GetStopIndex(LinkStop stop)
	{
		if (stop == this.stops[0])
		{
			return 0;
		}
		if (stop == this.stops[1])
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x04000678 RID: 1656
	private LinkStop[] stops = new LinkStop[2];

	// Token: 0x04000679 RID: 1657
	private bool forceDiscontinuous;

	// Token: 0x0400067A RID: 1658
	private LineSegment[] welds = new LineSegment[2];
}
