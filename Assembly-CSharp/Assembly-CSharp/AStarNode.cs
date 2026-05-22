using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000139 RID: 313
public class AStarNode : IComparable<AStarNode>
{
	// Token: 0x06000D53 RID: 3411 RVA: 0x000020F2 File Offset: 0x000002F2
	public AStarNode()
	{
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0004F360 File Offset: 0x0004D560
	public AStarNode(AStarNode node)
	{
		this.station = node.station;
		this.train = node.train;
		this.parent = node.parent;
		this.g = node.g;
		this.h = node.h;
		this.depth = node.depth;
		this.pickupDepth = node.pickupDepth;
		if (node.extraCosts != null)
		{
			this.extraCosts = new Dictionary<string, float>(node.extraCosts);
		}
		this.visitedStationIds = node.visitedStationIds;
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x0004F3EC File Offset: 0x0004D5EC
	public int CompareTo(AStarNode other)
	{
		if (Mathf.Approximately(this.f, other.f))
		{
			return this.Depth - other.Depth;
		}
		if (this.f >= other.f)
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0004F420 File Offset: 0x0004D620
	public void Initialise(AStarConnection connection, Station station, Train train, AStarNode parent, AStarCost g, int pickupDepth, Dictionary<string, float> extraCosts)
	{
		this.connection = connection;
		this.station = station;
		this.train = train;
		this.parent = parent;
		this.g = g;
		this.h = -1f;
		this.pickupDepth = pickupDepth;
		this.extraCosts = extraCosts;
		if (this.parent == null)
		{
			this.depth = 0;
			this.visitedStationIds.Clear();
		}
		else
		{
			this.depth = this.parent.Depth + 1;
			this.visitedStationIds = parent.visitedStationIds;
		}
		this.visitedStationIds.SetBit(station.Id, true);
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0004F4BC File Offset: 0x0004D6BC
	public List<AStarNode> Neighbours(Peep peep, int numPeeps, Train currentTrain)
	{
		AStarNode.neighbours.Clear();
		Line line = ((this.train == null) ? null : this.train.Line);
		Link link = null;
		if (this.connection != null)
		{
			link = this.connection.Link;
		}
		else if (this.train != null)
		{
			link = this.train.Link.Link;
		}
		Station station = null;
		Line line2 = null;
		AStarNode astarNode = null;
		int connectionCount = this.station.ConnectionCount;
		for (int i = 0; i < connectionCount; i++)
		{
			AStarConnection astarConnection = this.station.GetConnection(i);
			if (astarConnection.End != station || astarConnection.Train.Line != line2)
			{
				station = astarConnection.End;
				line2 = astarConnection.Train.Line;
				if (astarNode != null)
				{
					this.AddNeighbour(astarNode, peep.TypeIndex);
					astarNode = null;
				}
			}
			if (!this.visitedStationIds.IsBitSet(astarConnection.End.Id) && (line == null || astarConnection.Train == this.train || line2 != line || (link != null && link.State == LinkState.MOTHBALLED && astarConnection.Link.State != LinkState.MOTHBALLED)))
			{
				int num = -1;
				Dictionary<string, float> dictionary;
				AStarCost cost = astarConnection.GetCost(peep, numPeeps, currentTrain, this, out num, out dictionary);
				if (cost.time != -1f)
				{
					if (astarNode != null && astarNode.Cost.Total > cost.Total)
					{
						astarNode = null;
					}
					if (astarNode == null)
					{
						astarNode = AStar.Instance.CreateNode(astarConnection, station, astarConnection.Train, this, cost, num, dictionary);
					}
				}
			}
		}
		if (astarNode != null)
		{
			this.AddNeighbour(astarNode, peep.TypeIndex);
		}
		return AStarNode.neighbours;
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0004F663 File Offset: 0x0004D863
	private void AddNeighbour(AStarNode neighbourNode, StationTypeIndex peepTypeIndex)
	{
		neighbourNode.CalculateHeuristic(peepTypeIndex);
		AStarNode.neighbours.Add(neighbourNode);
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0004F678 File Offset: 0x0004D878
	public bool CalculateHeuristic(StationTypeIndex goalType)
	{
		float heuristic = this.station.GetHeuristic(goalType);
		if (heuristic == -1f)
		{
			return false;
		}
		this.h = heuristic;
		return true;
	}

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0004F6A4 File Offset: 0x0004D8A4
	public float f
	{
		get
		{
			if (this.h < 0f)
			{
				Debug.Log("Heuristic not calculated.");
			}
			return this.g.Total + this.h;
		}
	}

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0004F6CF File Offset: 0x0004D8CF
	public AStarCost Cost
	{
		get
		{
			return this.g;
		}
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0004F6D7 File Offset: 0x0004D8D7
	public float StartTime
	{
		get
		{
			return this.g.time;
		}
	}

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x06000D5D RID: 3421 RVA: 0x0004F6E4 File Offset: 0x0004D8E4
	public AStarNode Parent
	{
		get
		{
			return this.parent;
		}
	}

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06000D5E RID: 3422 RVA: 0x0004F6EC File Offset: 0x0004D8EC
	public int Depth
	{
		get
		{
			return this.depth;
		}
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0004F6F4 File Offset: 0x0004D8F4
	public Station Station
	{
		get
		{
			return this.station;
		}
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0004F6FC File Offset: 0x0004D8FC
	public Train Train
	{
		get
		{
			return this.train;
		}
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0004F704 File Offset: 0x0004D904
	public int PickupDepth
	{
		get
		{
			return this.pickupDepth;
		}
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0004F70C File Offset: 0x0004D90C
	public AStarConnection InboundConnection
	{
		get
		{
			return this.connection;
		}
	}

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0004F714 File Offset: 0x0004D914
	public string ExtraCosts
	{
		get
		{
			string text = "";
			if (this.extraCosts != null)
			{
				bool flag = true;
				foreach (KeyValuePair<string, float> keyValuePair in this.extraCosts)
				{
					if (flag)
					{
						text += " (";
						flag = false;
					}
					else
					{
						text += ", ";
					}
					text = text + keyValuePair.Key + ": " + keyValuePair.Value.ToString();
				}
				if (text.Length > 0)
				{
					text += ")";
				}
			}
			return text;
		}
	}

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0004F7CC File Offset: 0x0004D9CC
	public ulong CacheIndex
	{
		get
		{
			ulong num = (ulong)((long)this.station.Id);
			if (this.train != null)
			{
				num |= (ulong)((ulong)((long)this.train.Id) << 32);
			}
			return num;
		}
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0004F804 File Offset: 0x0004DA04
	public override string ToString()
	{
		string text = "";
		for (AStarNode astarNode = this; astarNode != null; astarNode = astarNode.parent)
		{
			if (text.Length > 0)
			{
				text = ", " + text;
			}
			text = string.Format("{0} on {1} ({2} = {3} + heuristic of {4}), pickup depth: {5}", new object[]
			{
				astarNode.station.Id,
				(astarNode.train == null) ? "-" : astarNode.train.Id.ToString(),
				astarNode.g.Total + astarNode.h,
				astarNode.g.Total,
				astarNode.h,
				astarNode.pickupDepth
			}) + text;
		}
		return text;
	}

	// Token: 0x0400070A RID: 1802
	private AStarConnection connection;

	// Token: 0x0400070B RID: 1803
	private Station station;

	// Token: 0x0400070C RID: 1804
	private Train train;

	// Token: 0x0400070D RID: 1805
	private AStarNode parent;

	// Token: 0x0400070E RID: 1806
	private AStarCost g;

	// Token: 0x0400070F RID: 1807
	private float h;

	// Token: 0x04000710 RID: 1808
	private int depth;

	// Token: 0x04000711 RID: 1809
	private int pickupDepth;

	// Token: 0x04000712 RID: 1810
	private BitField128 visitedStationIds;

	// Token: 0x04000713 RID: 1811
	private Dictionary<string, float> extraCosts;

	// Token: 0x04000714 RID: 1812
	private static List<AStarNode> neighbours = new List<AStarNode>(32);
}
