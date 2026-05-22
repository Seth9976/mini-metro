using System;
using UnityEngine;

// Token: 0x0200032B RID: 811
public class TimeScale
{
	// Token: 0x06002226 RID: 8742 RVA: 0x000DA74E File Offset: 0x000D894E
	public TimeScale(float scale)
	{
		this.scale = scale;
	}

	// Token: 0x17000893 RID: 2195
	// (get) Token: 0x06002227 RID: 8743 RVA: 0x000DA75D File Offset: 0x000D895D
	public float Scale
	{
		get
		{
			return this.scale;
		}
	}

	// Token: 0x06002228 RID: 8744 RVA: 0x000DA765 File Offset: 0x000D8965
	public float ScaleTime(float time)
	{
		return time * this.scale;
	}

	// Token: 0x06002229 RID: 8745 RVA: 0x000DA770 File Offset: 0x000D8970
	public static TimeScale FromScale(float scale)
	{
		if (Mathf.Approximately(scale, TimeScale.Single.Scale))
		{
			return TimeScale.Single;
		}
		if (Mathf.Approximately(scale, TimeScale.SingleSlow.Scale))
		{
			return TimeScale.SingleSlow;
		}
		if (Mathf.Approximately(scale, TimeScale.Double.Scale))
		{
			return TimeScale.Double;
		}
		return TimeScale.DoubleSlow;
	}

	// Token: 0x04001723 RID: 5923
	private float scale;

	// Token: 0x04001724 RID: 5924
	public static TimeScale Single = new TimeScale(1f);

	// Token: 0x04001725 RID: 5925
	public static TimeScale SingleSlow = new TimeScale(0.75f);

	// Token: 0x04001726 RID: 5926
	public static TimeScale Double = new TimeScale(2f);

	// Token: 0x04001727 RID: 5927
	public static TimeScale DoubleSlow = new TimeScale(1.5f);
}
