using System;
using UnityEngine;

// Token: 0x02000120 RID: 288
public class NoPlatformAvailable : LinkError
{
	// Token: 0x06000C13 RID: 3091 RVA: 0x0004839A File Offset: 0x0004659A
	public NoPlatformAvailable(Station station)
		: base(AssetType.None, 0f)
	{
		this.station = station;
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0004885E File Offset: 0x00046A5E
	public static Type Type
	{
		get
		{
			return typeof(NoPlatformAvailable);
		}
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06000C15 RID: 3093 RVA: 0x0004886C File Offset: 0x00046A6C
	public override Vector2 Position
	{
		get
		{
			float num = Mathf.Min(base.Link.Length * 0.4f, 100f);
			bool flag = false;
			if (base.Link.End.Station == this.station)
			{
				flag = true;
			}
			else if (base.Link.Start.Station != this.station && base.Link.End.Station == null)
			{
				flag = true;
			}
			if (flag)
			{
				num = base.Link.Length - num;
			}
			return base.Link.GetTrackPosition(num).Position;
		}
	}

	// Token: 0x04000688 RID: 1672
	private const float MaxErrorDistanceFromStation = 100f;

	// Token: 0x04000689 RID: 1673
	private const float ErrorDistanceFromStation = 0.4f;
}
