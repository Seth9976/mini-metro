using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000136 RID: 310
public class AStarConnection : IComparable<AStarConnection>
{
	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06000D3C RID: 3388 RVA: 0x0004EF19 File Offset: 0x0004D119
	// (set) Token: 0x06000D3D RID: 3389 RVA: 0x0004EF21 File Offset: 0x0004D121
	public AStarConnection NextConnection { get; set; }

	// Token: 0x06000D3E RID: 3390 RVA: 0x0004EF2C File Offset: 0x0004D12C
	public int CompareTo(AStarConnection other)
	{
		int num = this.link.Line.Index - other.link.Line.Index;
		if (num != 0)
		{
			return num;
		}
		int num2 = this.end.Id - other.end.Id;
		if (num2 == 0)
		{
			return this.id - other.id;
		}
		return num2;
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x0004EF8A File Offset: 0x0004D18A
	public AStarConnection(Station start, Station end, Link link, Train train)
	{
		this.id = AStarConnection.nextId;
		AStarConnection.nextId++;
		this.start = start;
		this.end = end;
		this.link = link;
		this.train = train;
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x0004EFC8 File Offset: 0x0004D1C8
	public AStarCost GetCost(Peep peep, int numPeeps, Train currentTrain, AStarNode fromNode, out int stopsTillThisStation, out Dictionary<string, float> extraCosts)
	{
		this.train.UpdateConnectionEstimates();
		AStarCost cost = fromNode.Cost;
		extraCosts = null;
		Train train = fromNode.Train;
		if (this.train == train && fromNode.InboundConnection != null && fromNode.InboundConnection.NextConnection == this)
		{
			stopsTillThisStation = this.estimatedArrivalOrder;
			cost.time += this.estimatedDurationAtStartStation + this.estimatedDurationOnLink;
		}
		else
		{
			bool flag = false;
			if (fromNode.Depth == 0 && currentTrain != this.train && this.train.NextEmbarkingStation == this.start)
			{
				int numDisembarkingPassengersAtNextStation = this.train.NumDisembarkingPassengersAtNextStation;
				int num = this.train.NumReservations(peep);
				if (this.train.ScheduledFreePeepCapacity + numDisembarkingPassengersAtNextStation - num <= 0)
				{
					flag = true;
				}
			}
			stopsTillThisStation = this.estimatedArrivalOrder;
			float num2 = this.estimatedArrivalTime;
			float num3 = (float)Mathf.Min(stopsTillThisStation, 10) * 0.2f;
			while (flag || (num2 >= 0f && cost.time + num3 > num2))
			{
				flag = false;
				if (this.train.EstimatedCycleStationCount < 0 || this.link.State == LinkState.MOTHBALLED)
				{
					num2 = -1f;
				}
				else
				{
					num2 += this.train.EstimatedCycleTime;
					stopsTillThisStation += this.train.EstimatedCycleStationCount;
					num3 = (float)Mathf.Min(stopsTillThisStation, 10) * 0.2f;
				}
			}
			cost.time = num2;
			if (num2 > 0f)
			{
				cost.time += this.estimatedDurationAtStartStation + this.estimatedDurationOnLink;
				if (train != null && train != this.train)
				{
					cost.penalty += Constants.PATH_ROUTE_CHANGE_COST;
				}
			}
		}
		return cost;
	}

	// Token: 0x06000D41 RID: 3393 RVA: 0x0004F16F File Offset: 0x0004D36F
	public void SetEstimate(int arrivalOrder, float arrivalTime, float durationAtStartStation, float durationOnLink)
	{
		this.estimatedArrivalOrder = arrivalOrder;
		this.estimatedArrivalTime = arrivalTime;
		this.estimatedDurationAtStartStation = durationAtStartStation;
		this.estimatedDurationOnLink = durationOnLink;
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0004F18E File Offset: 0x0004D38E
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0004F196 File Offset: 0x0004D396
	public Station Start
	{
		get
		{
			return this.start;
		}
	}

	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0004F19E File Offset: 0x0004D39E
	public Station End
	{
		get
		{
			return this.end;
		}
	}

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0004F1A6 File Offset: 0x0004D3A6
	public Train Train
	{
		get
		{
			return this.train;
		}
	}

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0004F1AE File Offset: 0x0004D3AE
	public Link Link
	{
		get
		{
			return this.link;
		}
	}

	// Token: 0x17000394 RID: 916
	// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0004F1B6 File Offset: 0x0004D3B6
	public float EstimatedArrivalTime
	{
		get
		{
			return this.estimatedArrivalTime;
		}
	}

	// Token: 0x17000395 RID: 917
	// (get) Token: 0x06000D48 RID: 3400 RVA: 0x0004F1BE File Offset: 0x0004D3BE
	public float EstimatedDurationAtStartStation
	{
		get
		{
			return this.estimatedDurationAtStartStation;
		}
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0004F1C6 File Offset: 0x0004D3C6
	public float EstimatedDurationOnLink
	{
		get
		{
			return this.estimatedDurationOnLink;
		}
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x0004F1CE File Offset: 0x0004D3CE
	public override string ToString()
	{
		return string.Format("AStarConnection[Id = {2}, Link={0}, Train={1}]", this.link, this.train, this.id);
	}

	// Token: 0x040006FB RID: 1787
	private static int nextId;

	// Token: 0x040006FC RID: 1788
	private int id;

	// Token: 0x040006FD RID: 1789
	private Station start;

	// Token: 0x040006FE RID: 1790
	private Station end;

	// Token: 0x040006FF RID: 1791
	private Link link;

	// Token: 0x04000700 RID: 1792
	private Train train;

	// Token: 0x04000701 RID: 1793
	private int estimatedArrivalOrder;

	// Token: 0x04000702 RID: 1794
	private float estimatedArrivalTime;

	// Token: 0x04000703 RID: 1795
	private float estimatedDurationAtStartStation;

	// Token: 0x04000704 RID: 1796
	private float estimatedDurationOnLink;
}
