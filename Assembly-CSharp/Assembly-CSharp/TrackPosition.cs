using System;
using UnityEngine;

// Token: 0x0200012B RID: 299
public struct TrackPosition
{
	// Token: 0x17000365 RID: 869
	// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0004B21C File Offset: 0x0004941C
	public Vector2 Position
	{
		get
		{
			return this.Track.Line.GetPosition(this.TrackDistance);
		}
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0004B242 File Offset: 0x00049442
	public Line Line
	{
		get
		{
			return this.Link.Line;
		}
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0004B24F File Offset: 0x0004944F
	public Link Link
	{
		get
		{
			return this.Track.Link;
		}
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0004B25C File Offset: 0x0004945C
	public float LinkDistance
	{
		get
		{
			float num = this.TrackDistance;
			for (Track track = this.Track.Link.FirstTrack; track != this.Track; track = track.NextTrack)
			{
				num += track.Length;
			}
			return num;
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0004B29D File Offset: 0x0004949D
	// (set) Token: 0x06000CAF RID: 3247 RVA: 0x0004B2A5 File Offset: 0x000494A5
	public Track Track { readonly get; set; }

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0004B2AE File Offset: 0x000494AE
	// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x0004B2B6 File Offset: 0x000494B6
	public float TrackDistance { readonly get; set; }

	// Token: 0x06000CB2 RID: 3250 RVA: 0x0004B2C0 File Offset: 0x000494C0
	public LinkStop GetPreviousStop(out float distance)
	{
		distance = this.TrackDistance;
		Track track = this.Track;
		if (track == null)
		{
			distance = -1f;
			return null;
		}
		LinkStop linkStop;
		for (linkStop = track.Start; linkStop == null; linkStop = track.Start)
		{
			track = track.PreviousTrack;
			if (track == null)
			{
				distance = -1f;
				return null;
			}
			distance += track.Length;
		}
		if (distance < 0f)
		{
			distance = -1f;
			return null;
		}
		return linkStop;
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x0004B32C File Offset: 0x0004952C
	public LinkStop GetNextStop(out float distance)
	{
		Track track = this.Track;
		if (track == null)
		{
			distance = -1f;
			return null;
		}
		distance = track.Length - this.TrackDistance;
		LinkStop linkStop;
		for (linkStop = track.End; linkStop == null; linkStop = track.End)
		{
			track = track.NextTrack;
			if (track == null)
			{
				distance = -1f;
				return null;
			}
			distance += track.Length;
		}
		if (distance < 0f)
		{
			distance = -1f;
			return null;
		}
		return linkStop;
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x0004B39F File Offset: 0x0004959F
	public TrackPosition(Track track, float trackDistance)
	{
		this = default(TrackPosition);
		this.Track = track;
		this.TrackDistance = trackDistance;
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x0004B3B8 File Offset: 0x000495B8
	public TrackPosition(Track track, Vector2 position)
	{
		this = default(TrackPosition);
		this.Track = track;
		if (Mathf.Abs(track.Line.Direction.x) > Mathf.Abs(track.Line.Direction.y) && !Mathf.Approximately(track.Line.Direction.x, 0f))
		{
			this.TrackDistance = (position.x - track.Line.Start.x) / track.Line.Direction.x;
			return;
		}
		if (!Mathf.Approximately(track.Line.Direction.y, 0f))
		{
			this.TrackDistance = (position.y - track.Line.Start.y) / track.Line.Direction.y;
			return;
		}
		this.TrackDistance = 0f;
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x0004B4B8 File Offset: 0x000496B8
	public override bool Equals(object obj)
	{
		return obj is TrackPosition && this == (TrackPosition)obj;
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x0004B4D8 File Offset: 0x000496D8
	public override int GetHashCode()
	{
		return this.Track.GetHashCode() ^ this.TrackDistance.GetHashCode();
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x0004B4FF File Offset: 0x000496FF
	public static bool operator ==(TrackPosition x, TrackPosition y)
	{
		return x.Track == y.Track && x.TrackDistance == y.TrackDistance;
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x0004B523 File Offset: 0x00049723
	public static bool operator !=(TrackPosition x, TrackPosition y)
	{
		return !(x == y);
	}
}
