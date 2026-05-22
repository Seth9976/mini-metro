using System;

// Token: 0x020000C5 RID: 197
public struct PeepAudioData
{
	// Token: 0x0600063D RID: 1597 RVA: 0x0002ABB4 File Offset: 0x00028DB4
	public PeepAudioData(Peep peep, Railcar parentRailcar = null)
	{
		this.peep = peep;
		this.railcar = parentRailcar;
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x0600063E RID: 1598 RVA: 0x0002ABC4 File Offset: 0x00028DC4
	public Peep Peep
	{
		get
		{
			return this.peep;
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x0600063F RID: 1599 RVA: 0x0002ABCC File Offset: 0x00028DCC
	public int PeepId
	{
		get
		{
			if (this.peep != null)
			{
				return this.peep.Id;
			}
			return -1;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x06000640 RID: 1600 RVA: 0x0002ABE3 File Offset: 0x00028DE3
	public StationType PeepType
	{
		get
		{
			if (this.peep != null)
			{
				return this.peep.Type;
			}
			return StationType.NONE;
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x06000641 RID: 1601 RVA: 0x0002ABFA File Offset: 0x00028DFA
	public int PeepOrder
	{
		get
		{
			if (this.peep == null || this.railcar == null)
			{
				return -1;
			}
			return this.railcar.GetPeepOrder(this.peep);
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000642 RID: 1602 RVA: 0x0002AC1F File Offset: 0x00028E1F
	public int PeepIndex
	{
		get
		{
			if (this.peep == null || this.railcar == null)
			{
				return -1;
			}
			return this.railcar.GetPeepIndex(this.peep);
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000643 RID: 1603 RVA: 0x0002AC44 File Offset: 0x00028E44
	public int VisitedStationsCount
	{
		get
		{
			if (this.peep == null)
			{
				return -1;
			}
			return this.peep.VisitedStationsCount - 1;
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000644 RID: 1604 RVA: 0x0002AC60 File Offset: 0x00028E60
	public int StationsUntilDisembarkCount
	{
		get
		{
			if (this.peep == null)
			{
				return -1;
			}
			return this.peep.CurrentPath.StationsUntilDisembarkCount;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000645 RID: 1605 RVA: 0x0002AC8A File Offset: 0x00028E8A
	public Railcar Railcar
	{
		get
		{
			return this.railcar;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000646 RID: 1606 RVA: 0x0002AC92 File Offset: 0x00028E92
	public int RailcarId
	{
		get
		{
			if (this.railcar != null)
			{
				return this.railcar.Id;
			}
			return -1;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000647 RID: 1607 RVA: 0x0002ACAC File Offset: 0x00028EAC
	public int RailcarIndex
	{
		get
		{
			if (this.railcar == null)
			{
				return -1;
			}
			for (int i = 0; i < this.railcar.Train.RailcarCount; i++)
			{
				if (this.railcar.Train.GetRailcar(i) == this.railcar)
				{
					return i;
				}
			}
			return -1;
		}
	}

	// Token: 0x040003CD RID: 973
	private Peep peep;

	// Token: 0x040003CE RID: 974
	private Railcar railcar;
}
