using System;

// Token: 0x0200013C RID: 316
public struct AStarSearchResult
{
	// Token: 0x170003AC RID: 940
	// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0004FD90 File Offset: 0x0004DF90
	// (set) Token: 0x06000D75 RID: 3445 RVA: 0x0004FD98 File Offset: 0x0004DF98
	public int StationsUntilDestinationCount { readonly get; private set; }

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x06000D76 RID: 3446 RVA: 0x0004FDA1 File Offset: 0x0004DFA1
	// (set) Token: 0x06000D77 RID: 3447 RVA: 0x0004FDA9 File Offset: 0x0004DFA9
	public int StationsUntilDisembarkCount { readonly get; private set; }

	// Token: 0x06000D78 RID: 3448 RVA: 0x0004FDB4 File Offset: 0x0004DFB4
	public AStarSearchResult(AStarSearch search)
	{
		this.goal = null;
		this.transferNode = null;
		this.secondNode = null;
		this.lastConnectivityFrame = -1;
		if (search != null)
		{
			this.didReachGoal = search.DidReachGoal;
			City city = null;
			if (search.Goal != null)
			{
				this.goal = new AStarNode(search.Goal);
				city = this.goal.Station.City;
			}
			if (search.NextTransferNode != null)
			{
				this.transferNode = new AStarNode(search.NextTransferNode);
				if (city == null)
				{
					city = this.transferNode.Station.City;
				}
			}
			if (search.SecondNode != null)
			{
				this.secondNode = new AStarNode(search.SecondNode);
				if (city == null)
				{
					city = this.secondNode.Station.City;
				}
			}
			if (city != null)
			{
				this.lastConnectivityFrame = city.LastConnectivityUpdateFrame;
			}
			this.StationsUntilDestinationCount = 0;
			this.StationsUntilDisembarkCount = -1;
			if (search.NumNodesInClosedList > 0)
			{
				AStarNode astarNode = search.GetNodeInClosedList(search.NumNodesInClosedList - 1);
				Train train = astarNode.Train;
				int num = 0;
				while (astarNode != null)
				{
					if (astarNode.Train != null && astarNode.Train.Stop != astarNode.Station)
					{
						this.StationsUntilDestinationCount++;
						if (astarNode.Train == train)
						{
							num++;
						}
						else
						{
							train = astarNode.Train;
							num = 1;
						}
					}
					astarNode = astarNode.Parent;
				}
				this.StationsUntilDisembarkCount = num;
				return;
			}
		}
		else
		{
			this.didReachGoal = false;
			this.StationsUntilDestinationCount = -1;
			this.StationsUntilDisembarkCount = -1;
		}
	}

	// Token: 0x04000726 RID: 1830
	public bool didReachGoal;

	// Token: 0x04000727 RID: 1831
	public AStarNode goal;

	// Token: 0x04000728 RID: 1832
	public AStarNode transferNode;

	// Token: 0x04000729 RID: 1833
	public AStarNode secondNode;

	// Token: 0x0400072A RID: 1834
	public int lastConnectivityFrame;
}
