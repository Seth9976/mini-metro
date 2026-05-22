using System;

// Token: 0x02000146 RID: 326
public class PeepSpawnType
{
	// Token: 0x06000DFE RID: 3582 RVA: 0x00052303 File Offset: 0x00050503
	public PeepSpawnType(int hour, DayType day, StationType peepType, float numSpawns)
	{
		this.hour = hour;
		this.day = day;
		this.peepType = peepType;
		this.numSpawns = numSpawns;
	}

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00052328 File Offset: 0x00050528
	public int Hour
	{
		get
		{
			return this.hour;
		}
	}

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00052330 File Offset: 0x00050530
	public DayType Day
	{
		get
		{
			return this.day;
		}
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x06000E01 RID: 3585 RVA: 0x00052338 File Offset: 0x00050538
	public StationType Type
	{
		get
		{
			return this.peepType;
		}
	}

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00052340 File Offset: 0x00050540
	public float NumSpawns
	{
		get
		{
			return this.numSpawns;
		}
	}

	// Token: 0x04000779 RID: 1913
	private int hour;

	// Token: 0x0400077A RID: 1914
	private DayType day;

	// Token: 0x0400077B RID: 1915
	private StationType peepType;

	// Token: 0x0400077C RID: 1916
	private float numSpawns;
}
