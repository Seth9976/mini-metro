using System;

// Token: 0x020000C4 RID: 196
public struct StationAudioData
{
	// Token: 0x06000638 RID: 1592 RVA: 0x0002AB72 File Offset: 0x00028D72
	public StationAudioData(Station station, int order = -1)
	{
		this.station = station;
		this.order = order;
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000639 RID: 1593 RVA: 0x0002AB82 File Offset: 0x00028D82
	public float Pan
	{
		get
		{
			Station station = this.station;
			if (station == null)
			{
				return 0.5f;
			}
			return station.Pan;
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x0600063A RID: 1594 RVA: 0x0002AB99 File Offset: 0x00028D99
	public Station Station
	{
		get
		{
			return this.station;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x0600063B RID: 1595 RVA: 0x0002ABA1 File Offset: 0x00028DA1
	public int Order
	{
		get
		{
			return this.order;
		}
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x0600063C RID: 1596 RVA: 0x0002ABA9 File Offset: 0x00028DA9
	public bool IsMothballed
	{
		get
		{
			return this.order < 0;
		}
	}

	// Token: 0x040003CB RID: 971
	private Station station;

	// Token: 0x040003CC RID: 972
	private int order;
}
