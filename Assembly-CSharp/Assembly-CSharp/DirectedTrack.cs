using System;

// Token: 0x02000115 RID: 277
public struct DirectedTrack
{
	// Token: 0x06000B69 RID: 2921 RVA: 0x0004400C File Offset: 0x0004220C
	public DirectedTrack(Track track, LineDirection direction = LineDirection.FORWARDS)
	{
		this.track = track;
		this.direction = direction;
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0004401C File Offset: 0x0004221C
	public static DirectedTrack Null
	{
		get
		{
			return new DirectedTrack(null, LineDirection.FORWARDS);
		}
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x00044025 File Offset: 0x00042225
	public override bool Equals(object obj)
	{
		if (!(obj is DirectedTrack))
		{
			return false;
		}
		if (obj == null)
		{
			return this.track == null;
		}
		return this.Equals((DirectedTrack)obj);
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x0004404A File Offset: 0x0004224A
	public bool Equals(DirectedTrack track)
	{
		if (this.track == null)
		{
			return track.track == null;
		}
		return this.track == track.track && this.direction == track.direction;
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x0004407C File Offset: 0x0004227C
	public override int GetHashCode()
	{
		return this.track.Id * ((this.direction == LineDirection.FORWARDS) ? 1 : (-1));
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00044096 File Offset: 0x00042296
	public void Reverse()
	{
		if (this.direction == LineDirection.FORWARDS)
		{
			this.direction = LineDirection.BACKWARDS;
			return;
		}
		this.direction = LineDirection.FORWARDS;
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x000440B0 File Offset: 0x000422B0
	public TrackPosition GetPosition(float distance)
	{
		if (this.direction == LineDirection.FORWARDS)
		{
			return this.track.GetPosition(distance);
		}
		return this.track.GetPosition(this.track.Line.Length - distance);
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06000B70 RID: 2928 RVA: 0x000440F2 File Offset: 0x000422F2
	public DirectedTrack PreviousTrack
	{
		get
		{
			return this.CreateDirectedTrack((this.direction == LineDirection.FORWARDS) ? this.track.PreviousTrack : this.track.NextTrack);
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0004411A File Offset: 0x0004231A
	public DirectedTrack NextTrack
	{
		get
		{
			return this.CreateDirectedTrack((this.direction == LineDirection.FORWARDS) ? this.track.NextTrack : this.track.PreviousTrack);
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00044142 File Offset: 0x00042342
	public float Length
	{
		get
		{
			if (this.track == null)
			{
				return 0f;
			}
			return this.track.Length;
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0004415D File Offset: 0x0004235D
	public Link Link
	{
		get
		{
			if (this.track == null)
			{
				return null;
			}
			return this.track.Link;
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00044174 File Offset: 0x00042374
	// (set) Token: 0x06000B75 RID: 2933 RVA: 0x0004417C File Offset: 0x0004237C
	public Track Track
	{
		get
		{
			return this.track;
		}
		set
		{
			this.track = value;
		}
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00044185 File Offset: 0x00042385
	// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0004418D File Offset: 0x0004238D
	public LineDirection Direction
	{
		get
		{
			return this.direction;
		}
		set
		{
			this.direction = value;
		}
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x00044196 File Offset: 0x00042396
	public override string ToString()
	{
		return string.Format("[DirectedTrack: Track={0}, Direction={1}]", this.track, this.direction);
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x000441B3 File Offset: 0x000423B3
	private DirectedTrack CreateDirectedTrack(Track track)
	{
		if (track == null)
		{
			return new DirectedTrack(null, LineDirection.FORWARDS);
		}
		return new DirectedTrack(track, this.direction);
	}

	// Token: 0x04000649 RID: 1609
	private Track track;

	// Token: 0x0400064A RID: 1610
	private LineDirection direction;
}
