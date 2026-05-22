using System;

// Token: 0x02000145 RID: 325
public class PeepSpawn
{
	// Token: 0x06000DF2 RID: 3570 RVA: 0x0005221E File Offset: 0x0005041E
	public PeepSpawn(City city, StationType peepType, int hour)
	{
		this.peepType = peepType;
		this.audioScheduleTime = (float)hour * 0.8333333f;
		this.time = city.SyncTimeWithAudio(hour, AudioPulseType.Master, AudioEventType.PeepAppears, peepType, false);
		this.IsForced = false;
		this.IsComplaintForced = false;
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0005225C File Offset: 0x0005045C
	// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x00052264 File Offset: 0x00050464
	public StationType PeepType
	{
		get
		{
			return this.peepType;
		}
		set
		{
			this.peepType = value;
		}
	}

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0005226D File Offset: 0x0005046D
	public float Time
	{
		get
		{
			return this.time;
		}
	}

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00052275 File Offset: 0x00050475
	public float AudioScheduleTime
	{
		get
		{
			return this.audioScheduleTime;
		}
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x00052280 File Offset: 0x00050480
	public Peep GetPeep(City city)
	{
		if (this.peep != null)
		{
			return this.peep;
		}
		this.peep = new Peep(city.Theme, this.peepType, city.NextPeepId);
		this.peep.IsComplaintForced = this.IsComplaintForced;
		return this.peep;
	}

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x000522D0 File Offset: 0x000504D0
	// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x000522D8 File Offset: 0x000504D8
	public bool IsScheduled { get; set; }

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x06000DFA RID: 3578 RVA: 0x000522E1 File Offset: 0x000504E1
	// (set) Token: 0x06000DFB RID: 3579 RVA: 0x000522E9 File Offset: 0x000504E9
	public bool IsForced { get; set; }

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06000DFC RID: 3580 RVA: 0x000522F2 File Offset: 0x000504F2
	// (set) Token: 0x06000DFD RID: 3581 RVA: 0x000522FA File Offset: 0x000504FA
	public bool IsComplaintForced { get; set; }

	// Token: 0x04000772 RID: 1906
	private StationType peepType;

	// Token: 0x04000773 RID: 1907
	private float audioScheduleTime;

	// Token: 0x04000774 RID: 1908
	private float time;

	// Token: 0x04000775 RID: 1909
	private Peep peep;
}
