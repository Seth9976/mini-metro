using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200012C RID: 300
public class TrackSection
{
	// Token: 0x06000CBA RID: 3258 RVA: 0x0004B52F File Offset: 0x0004972F
	public TrackSection()
	{
		this.startPosition = Vector2.zero;
		this.endPosition = Vector2.zero;
		this.isInfinite = true;
	}

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0004B55B File Offset: 0x0004975B
	// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0004B57C File Offset: 0x0004977C
	public Vector2 StartPosition
	{
		get
		{
			if (this.startTrackPosition.Track != null)
			{
				return this.startTrackPosition.Position;
			}
			return this.startPosition;
		}
		set
		{
			this.startPosition = value;
		}
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0004B585 File Offset: 0x00049785
	// (set) Token: 0x06000CBE RID: 3262 RVA: 0x0004B58D File Offset: 0x0004978D
	public TrackPosition StartTrackPosition
	{
		get
		{
			return this.startTrackPosition;
		}
		set
		{
			this.startTrackPosition = value;
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0004B596 File Offset: 0x00049796
	// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x0004B5B7 File Offset: 0x000497B7
	public Vector2 EndPosition
	{
		get
		{
			if (this.endTrackPosition.Track != null)
			{
				return this.endTrackPosition.Position;
			}
			return this.endPosition;
		}
		set
		{
			this.endPosition = value;
			this.isInfinite = false;
		}
	}

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0004B5C7 File Offset: 0x000497C7
	// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x0004B5CF File Offset: 0x000497CF
	public TrackPosition EndTrackPosition
	{
		get
		{
			return this.endTrackPosition;
		}
		set
		{
			this.endTrackPosition = value;
			this.isInfinite = false;
		}
	}

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0004B5E0 File Offset: 0x000497E0
	public float Length
	{
		get
		{
			if (this.IsInfinite)
			{
				return -1f;
			}
			if (this.startTrackPosition.Track == this.endTrackPosition.Track)
			{
				return (this.EndPosition - this.StartPosition).magnitude;
			}
			float num = this.startTrackPosition.Track.Length - this.startTrackPosition.TrackDistance;
			Track track = this.startTrackPosition.Track.NextTrack;
			while (track != null && track != this.endTrackPosition.Track)
			{
				num += track.Length;
				track = track.NextTrack;
			}
			return num + this.endTrackPosition.TrackDistance;
		}
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0004B690 File Offset: 0x00049890
	public Vector2 Center
	{
		get
		{
			if (this.IsInfinite)
			{
				return this.StartPosition;
			}
			if (this.startTrackPosition.Track == this.endTrackPosition.Track)
			{
				return (this.EndPosition + this.StartPosition) * 0.5f;
			}
			float num = this.Length * 0.5f;
			bool flag;
			return Track.GetTrackPositionForOffsetLimitedToLink(this.startTrackPosition, num, out flag).Position;
		}
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0004B704 File Offset: 0x00049904
	public bool ContainsPosition(TrackPosition position)
	{
		Track track = this.startTrackPosition.Track;
		while (track != position.Track && (this.endTrackPosition.Track == null || track != this.endTrackPosition.Track))
		{
			track = track.NextTrack;
			if (track == null)
			{
				break;
			}
		}
		return track == position.Track && (track != this.startTrackPosition.Track || position.TrackDistance >= this.startTrackPosition.TrackDistance) && (this.endTrackPosition.Track == null || track != this.endTrackPosition.Track || position.TrackDistance <= this.endTrackPosition.TrackDistance);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0004B7B0 File Offset: 0x000499B0
	public float GetDistanceToPoint(Vector2 point, bool reverse)
	{
		return (this.GetClosestPosition(point, reverse).Position - point).sqrMagnitude;
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0004B7DC File Offset: 0x000499DC
	public TrackSection GetSubsection(TrackPosition? start, TrackPosition? end)
	{
		if (start == null)
		{
			start = new TrackPosition?(this.StartTrackPosition);
		}
		if (end == null && !this.IsInfinite)
		{
			end = new TrackPosition?(this.EndTrackPosition);
		}
		if (start == end)
		{
			return null;
		}
		TrackSection trackSection = new TrackSection();
		trackSection.StartTrackPosition = start.Value;
		if (end != null)
		{
			trackSection.EndTrackPosition = end.Value;
		}
		return trackSection;
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0004B884 File Offset: 0x00049A84
	public TrackSection Truncate(Vector2 point, bool reverse)
	{
		TrackPosition closestPosition = this.GetClosestPosition(point, reverse);
		if (closestPosition == this.StartTrackPosition)
		{
			return this;
		}
		if (closestPosition == this.EndTrackPosition)
		{
			return null;
		}
		TrackSection trackSection = new TrackSection();
		trackSection.StartTrackPosition = closestPosition;
		trackSection.EndTrackPosition = this.EndTrackPosition;
		trackSection.IsCrossing = this.IsCrossing;
		trackSection.IsNearUnconnectedStation = this.IsNearUnconnectedStation;
		this.EndTrackPosition = closestPosition;
		return trackSection;
	}

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x0004B8F1 File Offset: 0x00049AF1
	public bool IsInfinite
	{
		get
		{
			return this.isInfinite;
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0004B8F9 File Offset: 0x00049AF9
	// (set) Token: 0x06000CCB RID: 3275 RVA: 0x0004B901 File Offset: 0x00049B01
	public bool IsValid
	{
		get
		{
			return this.isValid;
		}
		set
		{
			this.isValid = value;
		}
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0004B90A File Offset: 0x00049B0A
	// (set) Token: 0x06000CCD RID: 3277 RVA: 0x0004B912 File Offset: 0x00049B12
	public bool IsCrossing
	{
		get
		{
			return this.isCrossing;
		}
		set
		{
			this.isCrossing = value;
		}
	}

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0004B91B File Offset: 0x00049B1B
	// (set) Token: 0x06000CCF RID: 3279 RVA: 0x0004B923 File Offset: 0x00049B23
	public bool IsNearUnconnectedStation
	{
		get
		{
			return this.isNearUnconnectedStation;
		}
		set
		{
			this.isNearUnconnectedStation = value;
		}
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x0004B92C File Offset: 0x00049B2C
	public static List<TrackSection> Merge(List<TrackSection> x, List<TrackSection> y, bool reverse)
	{
		List<TrackSection> list = new List<TrackSection>();
		while (x.Count > 0 || y.Count > 0)
		{
			if (x.Count == 0)
			{
				list.AddRange(y);
				return list;
			}
			if (y.Count == 0)
			{
				list.AddRange(x);
				return list;
			}
			bool flag;
			if (!reverse)
			{
				flag = x[0].StartTrackPosition.LinkDistance < y[0].StartTrackPosition.LinkDistance;
			}
			else
			{
				flag = x[0].StartTrackPosition.LinkDistance > y[0].StartTrackPosition.LinkDistance;
			}
			TrackSection trackSection;
			List<TrackSection> list2;
			if (flag)
			{
				trackSection = x[0];
				x.RemoveAt(0);
				list2 = y;
			}
			else
			{
				trackSection = y[0];
				y.RemoveAt(0);
				list2 = x;
			}
			while (trackSection != null)
			{
				TrackSection trackSection2 = null;
				if (list2.Count > 0)
				{
					bool flag2 = true;
					if (!trackSection.IsInfinite)
					{
						if (!reverse)
						{
							flag2 = list2[0].StartTrackPosition.LinkDistance < trackSection.EndTrackPosition.LinkDistance;
						}
						else
						{
							flag2 = list2[0].StartTrackPosition.LinkDistance > trackSection.EndTrackPosition.LinkDistance;
						}
					}
					if (flag2)
					{
						trackSection2 = list2[0];
					}
				}
				if (trackSection2 == null)
				{
					break;
				}
				bool flag3 = false;
				if (trackSection.IsInfinite)
				{
					flag3 = true;
				}
				else if (!trackSection2.IsInfinite)
				{
					if (!reverse)
					{
						flag3 = trackSection.EndTrackPosition.LinkDistance >= trackSection2.EndTrackPosition.LinkDistance;
					}
					else
					{
						flag3 = trackSection.EndTrackPosition.LinkDistance <= trackSection2.EndTrackPosition.LinkDistance;
					}
				}
				if (flag3)
				{
					list2.RemoveAt(0);
					if (!trackSection.isCrossing && trackSection2.isCrossing && trackSection2.isCrossing)
					{
						TrackSection subsection = trackSection.GetSubsection(null, new TrackPosition?(trackSection2.StartTrackPosition));
						if (subsection != null)
						{
							list.Add(subsection);
						}
						trackSection2.isNearUnconnectedStation |= trackSection.isNearUnconnectedStation;
						list.Add(trackSection2);
						trackSection = trackSection.GetSubsection(new TrackPosition?(trackSection2.EndTrackPosition), null);
					}
				}
				else if (trackSection.isCrossing == trackSection2.isCrossing && trackSection.isNearUnconnectedStation == trackSection2.isNearUnconnectedStation)
				{
					trackSection2.StartTrackPosition = trackSection.StartTrackPosition;
					trackSection = null;
				}
				else if (trackSection.isCrossing)
				{
					list.Add(trackSection);
					trackSection2.StartTrackPosition = trackSection.EndTrackPosition;
					trackSection = null;
				}
				else
				{
					trackSection.EndTrackPosition = trackSection2.StartTrackPosition;
					list.Add(trackSection);
					trackSection = null;
				}
			}
			if (trackSection != null)
			{
				list.Add(trackSection);
			}
		}
		return list;
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x0004BC0C File Offset: 0x00049E0C
	private TrackPosition GetClosestPosition(Vector2 point, bool reverse)
	{
		TrackPosition trackPosition = new TrackPosition(null, 0f);
		float num = 0f;
		Track track = this.startTrackPosition.Track;
		for (;;)
		{
			float num2 = Geometry.GetClosestPointOnLineSegment(track.Line, point) * track.Line.Length;
			if (track == this.startTrackPosition.Track && ((reverse && num2 > this.startTrackPosition.TrackDistance) || (!reverse && num2 < this.startTrackPosition.TrackDistance)))
			{
				num2 = this.startTrackPosition.TrackDistance;
			}
			if (track == this.endTrackPosition.Track && ((reverse && num2 < this.endTrackPosition.TrackDistance) || (!reverse && num2 > this.endTrackPosition.TrackDistance)))
			{
				num2 = this.endTrackPosition.TrackDistance;
			}
			float sqrMagnitude = (track.Line.GetPosition(num2) - point).sqrMagnitude;
			if (trackPosition.Track == null || sqrMagnitude < num)
			{
				trackPosition.Track = track;
				trackPosition.TrackDistance = num2;
				num = sqrMagnitude;
			}
			if (track == this.endTrackPosition.Track)
			{
				break;
			}
			track = (reverse ? track.PreviousTrack : track.NextTrack);
		}
		return trackPosition;
	}

	// Token: 0x040006C5 RID: 1733
	private Vector2 startPosition;

	// Token: 0x040006C6 RID: 1734
	private TrackPosition startTrackPosition;

	// Token: 0x040006C7 RID: 1735
	private Vector2 endPosition;

	// Token: 0x040006C8 RID: 1736
	private TrackPosition endTrackPosition;

	// Token: 0x040006C9 RID: 1737
	private bool isInfinite;

	// Token: 0x040006CA RID: 1738
	private bool isValid = true;

	// Token: 0x040006CB RID: 1739
	private bool isCrossing;

	// Token: 0x040006CC RID: 1740
	private bool isNearUnconnectedStation;
}
