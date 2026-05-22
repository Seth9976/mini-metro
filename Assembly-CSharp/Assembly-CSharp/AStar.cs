using System;
using System.Collections.Generic;

// Token: 0x02000135 RID: 309
public class AStar
{
	// Token: 0x06000D37 RID: 3383 RVA: 0x0004EE04 File Offset: 0x0004D004
	public AStar()
	{
		this.nodes = new List<AStarNode>(AStar.NODE_POOL_SIZE);
		for (int i = 0; i < this.nodes.Count; i++)
		{
			this.nodes.Add(new AStarNode());
		}
		this.search = new AStarSearch();
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x0004EE58 File Offset: 0x0004D058
	public AStarSearch FindPath(Station start, Peep peep, int numPeeps, Train triggeringTrain, Train currentTrain)
	{
		this.nextFreeNodeIndex = 0;
		this.search.FindPath(start, peep, numPeeps, triggeringTrain, currentTrain);
		return this.search;
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x0004EE7C File Offset: 0x0004D07C
	public AStarNode CreateNode(AStarConnection connection, Station station, Train train = null, AStarNode parent = null, AStarCost g = default(AStarCost), int pickupDepth = -1, Dictionary<string, float> extraCosts = null)
	{
		while (this.nextFreeNodeIndex >= this.nodes.Count)
		{
			for (int i = 0; i < AStar.NODE_POOL_GROWTH; i++)
			{
				this.nodes.Add(new AStarNode());
			}
		}
		AStarNode astarNode = this.nodes[this.nextFreeNodeIndex];
		this.nextFreeNodeIndex++;
		astarNode.Initialise(connection, station, train, parent, g, pickupDepth, extraCosts);
		return astarNode;
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x06000D3A RID: 3386 RVA: 0x0004EEEE File Offset: 0x0004D0EE
	public static AStar Instance
	{
		get
		{
			if (AStar.instance == null)
			{
				AStar.instance = new AStar();
			}
			return AStar.instance;
		}
	}

	// Token: 0x040006F5 RID: 1781
	private List<AStarNode> nodes;

	// Token: 0x040006F6 RID: 1782
	private int nextFreeNodeIndex;

	// Token: 0x040006F7 RID: 1783
	private AStarSearch search;

	// Token: 0x040006F8 RID: 1784
	private static AStar instance;

	// Token: 0x040006F9 RID: 1785
	private static int NODE_POOL_SIZE = 1000;

	// Token: 0x040006FA RID: 1786
	private static int NODE_POOL_GROWTH = 100;
}
