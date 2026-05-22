using System;
using UnityEngine;

// Token: 0x02000129 RID: 297
public class Track
{
	// Token: 0x06000C8B RID: 3211 RVA: 0x0004A739 File Offset: 0x00048939
	public Track(Link link, Vector2 start, Vector2 end, bool isWeld = false)
	{
		this.link = link;
		this.line = new LineSegment(start, end);
		this.IsWeld = isWeld;
		this.id = Track.nextId;
		Track.nextId++;
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x0004A774 File Offset: 0x00048974
	public void Remove()
	{
		this.previousTrack = null;
		this.nextTrack = null;
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x0004A784 File Offset: 0x00048984
	public TrackPosition GetPosition(float distance)
	{
		Track track = this.GetTrack(ref distance);
		if (track != null)
		{
			return new TrackPosition(track, distance);
		}
		if (distance > 0f)
		{
			Track lastTrack = this.link.LastLink.LastTrack;
			return new TrackPosition(lastTrack, distance + lastTrack.Line.Length);
		}
		return new TrackPosition(this.link.FirstLink.FirstTrack, distance);
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0004A7EC File Offset: 0x000489EC
	public static TrackPosition GetTrackPositionForOffsetLimitedToLink(TrackPosition fromPosition, float positionDelta, out bool exceededLink)
	{
		positionDelta += fromPosition.TrackDistance;
		Track track = fromPosition.Track.GetTrack(ref positionDelta);
		if (track != null && track.Link == fromPosition.Track.Link)
		{
			exceededLink = false;
			return new TrackPosition(track, positionDelta);
		}
		exceededLink = true;
		if (positionDelta > 0f)
		{
			return new TrackPosition(fromPosition.Link.LastTrack, fromPosition.Link.LastTrack.Length);
		}
		return new TrackPosition(fromPosition.Link.FirstTrack, 0f);
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0004A879 File Offset: 0x00048A79
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0004A884 File Offset: 0x00048A84
	// (set) Token: 0x06000C91 RID: 3217 RVA: 0x0004A914 File Offset: 0x00048B14
	public Track PreviousTrack
	{
		get
		{
			if (this.previousTrack != null || this != this.link.FirstTrack)
			{
				return this.previousTrack;
			}
			Link previousLink = this.link.PreviousLink;
			if (previousLink == null)
			{
				return null;
			}
			if (!this.link.Start.Connection.IsReciprocal)
			{
				for (Track lastTrack = previousLink.LastTrack; lastTrack != null; lastTrack = lastTrack.previousTrack)
				{
					if (lastTrack.Line.End == this.Line.Start)
					{
						return lastTrack;
					}
				}
			}
			return previousLink.LastTrack;
		}
		set
		{
			this.previousTrack = value;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0004A920 File Offset: 0x00048B20
	public Track PreviousContinuousTrack
	{
		get
		{
			if (this.previousTrack == null && this == this.link.FirstTrack)
			{
				LinkConnection connection = this.link.Start.Connection;
				if (connection != null && connection.IsContinuous)
				{
					return this.PreviousTrack;
				}
			}
			return this.previousTrack;
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0004A96C File Offset: 0x00048B6C
	// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0004A9FC File Offset: 0x00048BFC
	public Track NextTrack
	{
		get
		{
			if (this.nextTrack != null || this != this.link.LastTrack)
			{
				return this.nextTrack;
			}
			Link nextLink = this.link.NextLink;
			if (nextLink == null)
			{
				return null;
			}
			if (!this.link.End.Connection.IsReciprocal)
			{
				for (Track firstTrack = nextLink.FirstTrack; firstTrack != null; firstTrack = firstTrack.nextTrack)
				{
					if (firstTrack.Line.Start == this.Line.End)
					{
						return firstTrack;
					}
				}
			}
			return nextLink.FirstTrack;
		}
		set
		{
			this.nextTrack = value;
		}
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0004AA08 File Offset: 0x00048C08
	public Track NextContinuousTrack
	{
		get
		{
			if (this.nextTrack == null && this == this.link.LastTrack)
			{
				LinkConnection connection = this.link.End.Connection;
				if (connection != null && connection.IsContinuous)
				{
					return this.NextTrack;
				}
			}
			return this.nextTrack;
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0004AA54 File Offset: 0x00048C54
	// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0004AA5C File Offset: 0x00048C5C
	public LinkStop Start
	{
		get
		{
			return this.start;
		}
		set
		{
			this.start = value;
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0004AA65 File Offset: 0x00048C65
	// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0004AA6D File Offset: 0x00048C6D
	public LinkStop End
	{
		get
		{
			return this.end;
		}
		set
		{
			this.end = value;
		}
	}

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0004AA76 File Offset: 0x00048C76
	public LineSegment Line
	{
		get
		{
			return this.line;
		}
	}

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0004AA7E File Offset: 0x00048C7E
	public float Length
	{
		get
		{
			return this.line.Length;
		}
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0004AA8B File Offset: 0x00048C8B
	public Link Link
	{
		get
		{
			return this.link;
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0004AA93 File Offset: 0x00048C93
	// (set) Token: 0x06000C9E RID: 3230 RVA: 0x0004AA9B File Offset: 0x00048C9B
	public bool IsWeld { get; set; }

	// Token: 0x06000C9F RID: 3231 RVA: 0x0004AAA4 File Offset: 0x00048CA4
	public override string ToString()
	{
		return string.Format("[Track: Start={0}, End={1}]", this.line.Start, this.line.End);
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x0004AAD0 File Offset: 0x00048CD0
	private Track GetTrack(ref float distance)
	{
		Track track = this;
		if (distance < 0f)
		{
			while (distance < 0f)
			{
				track = track.PreviousTrack;
				if (track == null)
				{
					return null;
				}
				distance += track.Length;
			}
		}
		else if (distance > track.Length)
		{
			while (distance > track.Length)
			{
				distance -= track.Length;
				track = track.NextTrack;
				if (track == null)
				{
					return null;
				}
			}
		}
		return track;
	}

	// Token: 0x040006B7 RID: 1719
	private Link link;

	// Token: 0x040006B8 RID: 1720
	private LineSegment line;

	// Token: 0x040006B9 RID: 1721
	private Track previousTrack;

	// Token: 0x040006BA RID: 1722
	private Track nextTrack;

	// Token: 0x040006BB RID: 1723
	private LinkStop start;

	// Token: 0x040006BC RID: 1724
	private LinkStop end;

	// Token: 0x040006BD RID: 1725
	private int id;

	// Token: 0x040006BE RID: 1726
	private static int nextId = 1;
}
