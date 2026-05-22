using System;
using System.Collections.Generic;

// Token: 0x0200013B RID: 315
public class AStarSearch
{
	// Token: 0x06000D67 RID: 3431 RVA: 0x0004F8E7 File Offset: 0x0004DAE7
	public AStarSearch()
	{
		this.openList = new List<AStarNode>();
		this.closedList = new List<AStarNode>();
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x0004F91C File Offset: 0x0004DB1C
	private bool AlreadyHasAValidPath(Peep peep, Station start)
	{
		return peep.CurrentPath.didReachGoal && peep.CurrentPath.goal != null && (peep.CurrentPath.transferNode == null || peep.CurrentPath.transferNode.Station != start) && start != null && peep.CurrentPath.lastConnectivityFrame == start.City.LastConnectivityUpdateFrame && (peep.HasReservation || (peep.EmbarkingToTrain != null && peep.EmbarkingToTrain.ContainsPeep(peep)));
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0004F9A0 File Offset: 0x0004DBA0
	public AStarNode FindPath(Station start, Peep peep, int numPeeps, Train triggeringTrain, Train currentTrain)
	{
		this.isLoadedFromCache = false;
		if (this.AlreadyHasAValidPath(peep, start))
		{
			this.goal = peep.CurrentPath.goal;
			this.didReachGoal = true;
			this.nextTransferNode = peep.CurrentPath.transferNode;
			this.secondNode = peep.CurrentPath.secondNode;
			this.isLoadedFromCache = true;
			return this.goal;
		}
		this.openList.Clear();
		this.closedList.Clear();
		this.openListIndex.Clear();
		this.closedListIndex.Clear();
		this.didReachGoal = false;
		this.time = start.City.Clock.Time;
		this.triggeringTrain = triggeringTrain;
		this.reason = ((currentTrain == null) ? AStarReason.PICKING_UP : AStarReason.DROPPING_OFF);
		AStarConnection astarConnection = null;
		if (currentTrain != null && !currentTrain.Link.IsNull)
		{
			Station station = currentTrain.Link.Start.Station;
			if (station != null)
			{
				astarConnection = station.GetConnection(start, currentTrain);
			}
		}
		AStarNode astarNode = AStar.Instance.CreateNode(astarConnection, start, currentTrain, null, default(AStarCost), -1, null);
		if (!astarNode.CalculateHeuristic(peep.TypeIndex))
		{
			return null;
		}
		this.openList.Add(astarNode);
		while (this.openList.Count > 0)
		{
			AStarNode astarNode2 = this.openList[0];
			this.openList.RemoveAt(0);
			this.closedList.Add(astarNode2);
			ulong cacheIndex = astarNode2.CacheIndex;
			this.openListIndex.Remove(cacheIndex);
			this.closedListIndex[cacheIndex] = astarNode2;
			if (astarNode2.Station.Type == peep.Type)
			{
				this.goal = astarNode2;
				this.didReachGoal = true;
				AStarNode parent = this.goal;
				AStarNode astarNode3 = null;
				while (parent.Parent != null && parent.Parent.Parent != null)
				{
					if (parent.Train != parent.Parent.Train)
					{
						astarNode3 = parent;
					}
					parent = parent.Parent;
				}
				this.secondNode = parent;
				this.nextTransferNode = astarNode3;
				return astarNode2;
			}
			List<AStarNode> list = astarNode2.Neighbours(peep, numPeeps, currentTrain);
			for (int i = 0; i < list.Count; i++)
			{
				AStarNode astarNode4 = list[i];
				float f = astarNode4.f;
				bool flag = true;
				ulong cacheIndex2 = astarNode4.CacheIndex;
				AStarNode astarNode5 = null;
				if (this.openListIndex.TryGetValue(cacheIndex2, out astarNode5) && astarNode5.f <= f)
				{
					flag = false;
				}
				bool flag2 = false;
				if (flag)
				{
					AStarNode astarNode6 = null;
					if (this.closedListIndex.TryGetValue(cacheIndex2, out astarNode6))
					{
						if (astarNode6.f <= f)
						{
							flag = false;
						}
						else
						{
							flag2 = true;
						}
					}
				}
				if (flag)
				{
					if (astarNode5 != null)
					{
						int num = this.openList.BinarySearch(astarNode5);
						if (num >= 0)
						{
							this.openList.RemoveAt(num);
						}
					}
					if (flag2)
					{
						for (int j = 0; j < this.closedList.Count; j++)
						{
							if (this.closedList[j].Station == astarNode4.Station && this.closedList[j].Train == astarNode4.Train)
							{
								this.closedList.RemoveAt(j);
								this.closedListIndex.Remove(cacheIndex2);
								break;
							}
							j++;
						}
					}
					int num2 = this.openList.BinarySearch(astarNode4);
					if (num2 < 0)
					{
						num2 = ~num2;
					}
					this.openList.Insert(num2, astarNode4);
					this.openListIndex[cacheIndex2] = astarNode4;
				}
			}
		}
		return null;
	}

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0004FD29 File Offset: 0x0004DF29
	public AStarNode Goal
	{
		get
		{
			return this.goal;
		}
	}

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0004FD31 File Offset: 0x0004DF31
	public AStarNode SecondNode
	{
		get
		{
			return this.secondNode;
		}
	}

	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0004FD39 File Offset: 0x0004DF39
	public AStarNode NextTransferNode
	{
		get
		{
			return this.nextTransferNode;
		}
	}

	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0004FD41 File Offset: 0x0004DF41
	public bool DidReachGoal
	{
		get
		{
			return this.didReachGoal;
		}
	}

	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0004FD49 File Offset: 0x0004DF49
	public bool IsLoadedFromCache
	{
		get
		{
			return this.isLoadedFromCache;
		}
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x0004FD51 File Offset: 0x0004DF51
	public float GetTimeSincePathfind(City city)
	{
		return city.Clock.Time - this.time;
	}

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0004FD65 File Offset: 0x0004DF65
	public Train Train
	{
		get
		{
			return this.triggeringTrain;
		}
	}

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0004FD6D File Offset: 0x0004DF6D
	public AStarReason Reason
	{
		get
		{
			return this.reason;
		}
	}

	// Token: 0x170003AB RID: 939
	// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0004FD75 File Offset: 0x0004DF75
	public int NumNodesInClosedList
	{
		get
		{
			return this.closedList.Count;
		}
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x0004FD82 File Offset: 0x0004DF82
	public AStarNode GetNodeInClosedList(int index)
	{
		return this.closedList[index];
	}

	// Token: 0x04000718 RID: 1816
	private List<AStarNode> openList;

	// Token: 0x04000719 RID: 1817
	private List<AStarNode> closedList;

	// Token: 0x0400071A RID: 1818
	private Dictionary<ulong, AStarNode> openListIndex = new Dictionary<ulong, AStarNode>();

	// Token: 0x0400071B RID: 1819
	private Dictionary<ulong, AStarNode> closedListIndex = new Dictionary<ulong, AStarNode>();

	// Token: 0x0400071C RID: 1820
	private float time;

	// Token: 0x0400071D RID: 1821
	private Train triggeringTrain;

	// Token: 0x0400071E RID: 1822
	private AStarReason reason;

	// Token: 0x0400071F RID: 1823
	private AStarNode goal;

	// Token: 0x04000720 RID: 1824
	private bool didReachGoal;

	// Token: 0x04000721 RID: 1825
	private AStarNode secondNode;

	// Token: 0x04000722 RID: 1826
	private AStarNode nextTransferNode;

	// Token: 0x04000723 RID: 1827
	private bool isLoadedFromCache;
}
