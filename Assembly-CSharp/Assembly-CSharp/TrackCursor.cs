using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200012A RID: 298
public class TrackCursor
{
	// Token: 0x06000CA2 RID: 3234 RVA: 0x0004AB42 File Offset: 0x00048D42
	public TrackCursor(TrackPosition origin, LineDirection direction)
	{
		this.cursor = origin;
		this.direction = direction;
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x0004AB58 File Offset: 0x00048D58
	public TrackCursor(TrackCursor copy)
	{
		this.cursor = copy.cursor;
		this.direction = copy.direction;
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0004AB78 File Offset: 0x00048D78
	public TrackPosition Move(float distance, DirectedTrack lastKnownTrack, bool continuousOnly = false)
	{
		List<DirectedTrack> list = null;
		if (lastKnownTrack.Link != null && lastKnownTrack.Link.State == LinkState.MOTHBALLED)
		{
			list = this.CreateChain(lastKnownTrack);
		}
		float num = this.cursor.TrackDistance + ((this.direction == LineDirection.FORWARDS) ? (-distance) : distance);
		while (num < 0f || num > this.cursor.Track.Length)
		{
			if (num < 0f)
			{
				LineDirection lineDirection = this.direction;
				Track track;
				if (this.direction == LineDirection.FORWARDS && list != null && list.Count > 0)
				{
					DirectedTrack directedTrack = list[list.Count - 1];
					if (continuousOnly && (directedTrack.Direction != this.direction || directedTrack.Track.NextContinuousTrack != this.cursor.Track))
					{
						track = null;
					}
					else
					{
						track = directedTrack.Track;
						lineDirection = directedTrack.Direction;
						list.RemoveAt(list.Count - 1);
					}
				}
				else
				{
					lineDirection = this.direction;
					if (continuousOnly)
					{
						track = this.cursor.Track.PreviousContinuousTrack;
					}
					else
					{
						track = this.cursor.Track.PreviousTrack;
						if (track == null)
						{
							track = this.cursor.Track;
							lineDirection = ((this.direction == LineDirection.FORWARDS) ? LineDirection.BACKWARDS : LineDirection.FORWARDS);
						}
					}
					if (track != null && list != null && this.direction == LineDirection.BACKWARDS)
					{
						list.Add(new DirectedTrack(this.cursor.Track, this.Direction));
					}
				}
				if (track == null)
				{
					break;
				}
				this.cursor.Track = track;
				if (this.direction == lineDirection)
				{
					num += this.cursor.Track.Length;
				}
				else
				{
					num = -num;
					this.direction = lineDirection;
				}
			}
			else
			{
				LineDirection lineDirection2 = this.direction;
				Track track2;
				if (this.direction == LineDirection.BACKWARDS && list != null && list.Count > 0)
				{
					DirectedTrack directedTrack2 = list[list.Count - 1];
					if (continuousOnly && (directedTrack2.Direction != this.direction || directedTrack2.Track.PreviousContinuousTrack != this.cursor.Track))
					{
						track2 = null;
					}
					else
					{
						track2 = directedTrack2.Track;
						lineDirection2 = directedTrack2.Direction;
						list.RemoveAt(list.Count - 1);
					}
				}
				else
				{
					lineDirection2 = this.direction;
					if (continuousOnly)
					{
						track2 = this.cursor.Track.NextContinuousTrack;
					}
					else
					{
						track2 = this.cursor.Track.NextTrack;
						if (track2 == null)
						{
							track2 = this.cursor.Track;
							lineDirection2 = ((this.direction == LineDirection.FORWARDS) ? LineDirection.BACKWARDS : LineDirection.FORWARDS);
						}
					}
					if (track2 != null && list != null && this.direction == LineDirection.FORWARDS)
					{
						list.Add(new DirectedTrack(this.cursor.Track, this.Direction));
					}
				}
				if (track2 == null)
				{
					break;
				}
				num -= this.cursor.Track.Length;
				this.cursor.Track = track2;
				if (this.direction != lineDirection2)
				{
					num = this.cursor.Track.Length - num;
					this.direction = lineDirection2;
				}
			}
		}
		this.cursor.TrackDistance = num;
		if (list != null)
		{
			list.Clear();
		}
		return this.cursor;
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x0004AE8C File Offset: 0x0004908C
	public TrackPosition MoveAlongChord(float length, DirectedTrack lastKnownTrack)
	{
		Circle circle = new Circle(this.cursor.Position, length);
		Track track = this.cursor.Track;
		List<DirectedTrack> list = null;
		if (lastKnownTrack.Link != null && lastKnownTrack.Link.State == LinkState.MOTHBALLED)
		{
			list = this.CreateChain(lastKnownTrack);
		}
		Geometry.CircleLineIntersection circleLineIntersection;
		int i;
		for (;;)
		{
			circleLineIntersection = Geometry.TryCircleLineSegmentIntersection(circle, track.Line);
			if (circleLineIntersection.count > 0)
			{
				for (i = 0; i < circleLineIntersection.count; i++)
				{
					if (track != this.cursor.Track)
					{
						goto IL_00C2;
					}
					float num = Vector2.Dot(track.Line.Direction, circleLineIntersection.GetIntersection(i) - this.cursor.Position);
					if ((this.direction != LineDirection.BACKWARDS || num >= 0f) && (this.direction != LineDirection.FORWARDS || num <= 0f))
					{
						goto IL_00C2;
					}
				}
			}
			Track track2;
			if (list != null && list.Count > 0)
			{
				track2 = list[list.Count - 1].Track;
				LineDirection lineDirection = list[list.Count - 1].Direction;
				Track track3 = ((this.direction == LineDirection.FORWARDS) ? track2.NextContinuousTrack : track2.PreviousContinuousTrack);
				if (lineDirection != this.direction || track3 != track)
				{
					track2 = null;
				}
				else
				{
					list.RemoveAt(list.Count - 1);
				}
			}
			else
			{
				track2 = ((this.direction == LineDirection.FORWARDS) ? track.PreviousContinuousTrack : track.NextContinuousTrack);
			}
			if (track2 == null)
			{
				goto IL_0199;
			}
			track = track2;
		}
		IL_00C2:
		this.cursor = new TrackPosition(track, circleLineIntersection.GetIntersection(i));
		if (list != null)
		{
			list.Clear();
		}
		return this.cursor;
		IL_0199:
		if (this.direction == LineDirection.BACKWARDS)
		{
			LineSegment lineSegment = new LineSegment(track.Line.End, track.Line.End + track.Line.Direction * length * 2f);
			Geometry.CircleLineIntersection circleLineIntersection2 = Geometry.TryCircleLineSegmentIntersection(circle, lineSegment);
			if (circleLineIntersection2.count > 0)
			{
				this.cursor = new TrackPosition(track, circleLineIntersection2.GetIntersection(0));
			}
			else
			{
				global::Metro.Debug.Assert(false);
				this.cursor = new TrackPosition(track, 1f);
			}
		}
		else
		{
			LineSegment lineSegment2 = new LineSegment(track.Line.Start - track.Line.Direction * length * 2f, track.Line.Start);
			Geometry.CircleLineIntersection circleLineIntersection3 = Geometry.TryCircleLineSegmentIntersection(circle, lineSegment2);
			if (circleLineIntersection3.count > 0)
			{
				this.cursor = new TrackPosition(track, circleLineIntersection3.GetIntersection(0));
			}
			else
			{
				global::Metro.Debug.Assert(false);
				this.cursor = new TrackPosition(track, 0f);
			}
		}
		if (list != null)
		{
			list.Clear();
		}
		return this.cursor;
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0004B169 File Offset: 0x00049369
	public TrackPosition Position
	{
		get
		{
			return this.cursor;
		}
	}

	// Token: 0x17000364 RID: 868
	// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0004B171 File Offset: 0x00049371
	public LineDirection Direction
	{
		get
		{
			return this.direction;
		}
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x0004B17C File Offset: 0x0004937C
	private List<DirectedTrack> CreateChain(DirectedTrack chainEnd)
	{
		TrackCursor.chain.Clear();
		while (chainEnd.Track != this.cursor.Track || chainEnd.Direction != this.direction)
		{
			if (TrackCursor.chain.Contains(chainEnd))
			{
				TrackCursor.chain.Clear();
				break;
			}
			TrackCursor.chain.Add(chainEnd);
			DirectedTrack nextTrack = chainEnd.NextTrack;
			if (nextTrack.Track == null)
			{
				nextTrack = new DirectedTrack(chainEnd.Track, (chainEnd.Direction == LineDirection.FORWARDS) ? LineDirection.BACKWARDS : LineDirection.FORWARDS);
			}
			chainEnd = nextTrack;
		}
		return TrackCursor.chain;
	}

	// Token: 0x040006C0 RID: 1728
	private TrackPosition cursor;

	// Token: 0x040006C1 RID: 1729
	private LineDirection direction;

	// Token: 0x040006C2 RID: 1730
	private static List<DirectedTrack> chain = new List<DirectedTrack>();
}
