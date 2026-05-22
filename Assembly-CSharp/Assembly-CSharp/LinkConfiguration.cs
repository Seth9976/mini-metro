using System;

// Token: 0x0200011A RID: 282
public class LinkConfiguration : IComparable
{
	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000475EA File Offset: 0x000457EA
	// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x000475E2 File Offset: 0x000457E2
	public static LinkConfigurationSearchState SearchState { private get; set; }

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x000475F1 File Offset: 0x000457F1
	// (set) Token: 0x06000BD5 RID: 3029 RVA: 0x000475F9 File Offset: 0x000457F9
	public bool HasStartPlatformAvailable { get; set; }

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x00047602 File Offset: 0x00045802
	// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x0004760A File Offset: 0x0004580A
	public bool HasEndPlatformAvailable { get; set; }

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00047613 File Offset: 0x00045813
	public bool HasPlatformsAvailable
	{
		get
		{
			return this.HasStartPlatformAvailable && this.HasEndPlatformAvailable;
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00047625 File Offset: 0x00045825
	// (set) Token: 0x06000BDA RID: 3034 RVA: 0x0004762D File Offset: 0x0004582D
	public bool HasTunnel { get; set; }

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00047636 File Offset: 0x00045836
	// (set) Token: 0x06000BDC RID: 3036 RVA: 0x0004763E File Offset: 0x0004583E
	public int NumCrossings { get; set; }

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00047647 File Offset: 0x00045847
	// (set) Token: 0x06000BDE RID: 3038 RVA: 0x0004764F File Offset: 0x0004584F
	public float SquaredDistance { get; set; }

	// Token: 0x06000BDF RID: 3039 RVA: 0x00004B87 File Offset: 0x00002D87
	public void AddSortHistory(char token, LinkConfiguration other)
	{
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x00047658 File Offset: 0x00045858
	public LinkConfiguration(LinkStopConfiguration start, LinkStopConfiguration end)
	{
		this.configurations = new LinkStopConfiguration[2];
		this.configurations[0] = start;
		this.configurations[1] = end;
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00047686 File Offset: 0x00045886
	public LinkStopConfiguration Start
	{
		get
		{
			return this.configurations[0];
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x00047694 File Offset: 0x00045894
	public LinkStopConfiguration End
	{
		get
		{
			return this.configurations[1];
		}
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x000476A2 File Offset: 0x000458A2
	public LinkStopConfiguration GetStop(int index)
	{
		return this.configurations[index];
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x000476B0 File Offset: 0x000458B0
	public override string ToString()
	{
		return string.Format("[LinkConfiguration: Start: Direction={0}, Platform={1}, End: Direction={2}, Platform={3}, Tunnel: {4}, Crossings: {5}]", new object[]
		{
			this.Start.Direction,
			this.Start.Platform,
			this.End.Direction,
			this.End.Platform,
			this.HasTunnel,
			this.NumCrossings
		});
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00047744 File Offset: 0x00045944
	public int CentrePlatformCount
	{
		get
		{
			int num = 0;
			if (this.configurations[0].Platform == 0)
			{
				num++;
			}
			if (this.configurations[1].Platform == 0)
			{
				num++;
			}
			return num;
		}
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x00047784 File Offset: 0x00045984
	public int CompareTo(object obj)
	{
		LinkConfiguration linkConfiguration = obj as LinkConfiguration;
		if (linkConfiguration == null)
		{
			return 0;
		}
		if (this.HasPlatformsAvailable != linkConfiguration.HasPlatformsAvailable)
		{
			if (this.HasPlatformsAvailable)
			{
				this.AddSortHistory('a', linkConfiguration);
				return -1;
			}
			linkConfiguration.AddSortHistory('a', this);
			return 1;
		}
		else if (this.HasTunnel != linkConfiguration.HasTunnel)
		{
			if (this.HasTunnel)
			{
				linkConfiguration.AddSortHistory('b', this);
				return 1;
			}
			this.AddSortHistory('b', linkConfiguration);
			return -1;
		}
		else if (this.NumCrossings != linkConfiguration.NumCrossings)
		{
			if (this.NumCrossings < linkConfiguration.NumCrossings)
			{
				this.AddSortHistory('c', linkConfiguration);
				return -1;
			}
			linkConfiguration.AddSortHistory('c', this);
			return 1;
		}
		else
		{
			LinkStopConfiguration stop = this.GetStop(LinkConfiguration.SearchState.anchorStopIndex);
			LinkStopConfiguration stop2 = linkConfiguration.GetStop(LinkConfiguration.SearchState.anchorStopIndex);
			if (stop.Direction != stop2.Direction)
			{
				LinkConfigurationSearchState linkConfigurationSearchState = LinkConfiguration.SearchState;
				if (linkConfigurationSearchState.incomingConfiguration.Direction != CardinalDirection.NONE && LinkConfiguration.SearchState.link.Distance < 65f)
				{
					CardinalDirection direction = stop.Direction;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					int num = Direction.Difference(direction, Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction));
					CardinalDirection direction2 = stop2.Direction;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					int num2 = Direction.Difference(direction2, Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction));
					if (num != num2)
					{
						if (num < num2)
						{
							this.AddSortHistory('d', linkConfiguration);
							return -1;
						}
						linkConfiguration.AddSortHistory('d', this);
						return 1;
					}
				}
				if (LinkConfiguration.SearchState.link.Start.Station == null || LinkConfiguration.SearchState.link.End.Station == null)
				{
					if (stop.Platform == 0)
					{
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (linkConfigurationSearchState.incomingConfiguration.Direction == CardinalDirection.NONE)
						{
							goto IL_026F;
						}
						CardinalDirection direction3 = stop.Direction;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (direction3 != Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction))
						{
							goto IL_026F;
						}
					}
					CardinalDirection direction4 = stop.Direction;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					if (direction4 == linkConfigurationSearchState.anchorConfiguration.Direction)
					{
						int platform = stop.Platform;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (platform == linkConfigurationSearchState.anchorConfiguration.Platform)
						{
							goto IL_026F;
						}
					}
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					bool flag;
					if (linkConfigurationSearchState.incomingConfiguration.Direction != CardinalDirection.NONE)
					{
						CardinalDirection direction5 = stop.Direction;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (direction5 == Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction))
						{
							int platform2 = stop.Platform;
							linkConfigurationSearchState = LinkConfiguration.SearchState;
							flag = platform2 == linkConfigurationSearchState.incomingConfiguration.Platform * -1;
							goto IL_0270;
						}
					}
					flag = false;
					goto IL_0270;
					IL_026F:
					flag = true;
					IL_0270:
					bool flag2 = flag;
					if (stop2.Platform == 0)
					{
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (linkConfigurationSearchState.incomingConfiguration.Direction == CardinalDirection.NONE)
						{
							goto IL_034A;
						}
						CardinalDirection direction6 = stop2.Direction;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (direction6 != Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction))
						{
							goto IL_034A;
						}
					}
					CardinalDirection direction7 = stop2.Direction;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					if (direction7 == linkConfigurationSearchState.anchorConfiguration.Direction)
					{
						int platform3 = stop2.Platform;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (platform3 == linkConfigurationSearchState.anchorConfiguration.Platform)
						{
							goto IL_034A;
						}
					}
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					bool flag3;
					if (linkConfigurationSearchState.incomingConfiguration.Direction != CardinalDirection.NONE)
					{
						CardinalDirection direction8 = stop2.Direction;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (direction8 == Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction))
						{
							int platform4 = stop2.Platform;
							linkConfigurationSearchState = LinkConfiguration.SearchState;
							flag3 = platform4 == linkConfigurationSearchState.incomingConfiguration.Platform * -1;
							goto IL_034B;
						}
					}
					flag3 = false;
					goto IL_034B;
					IL_034A:
					flag3 = true;
					IL_034B:
					bool flag4 = flag3;
					if (flag2 != flag4)
					{
						if (flag2)
						{
							this.AddSortHistory('e', linkConfiguration);
							return -1;
						}
						linkConfiguration.AddSortHistory('e', this);
						return 1;
					}
				}
				CardinalDirection direction9 = stop.Direction;
				linkConfigurationSearchState = LinkConfiguration.SearchState;
				if (direction9 == linkConfigurationSearchState.anchorConfiguration.Direction)
				{
					this.AddSortHistory('f', linkConfiguration);
					return -1;
				}
				CardinalDirection direction10 = stop2.Direction;
				linkConfigurationSearchState = LinkConfiguration.SearchState;
				if (direction10 == linkConfigurationSearchState.anchorConfiguration.Direction)
				{
					linkConfiguration.AddSortHistory('f', this);
					return 1;
				}
				CardinalDirection direction11 = stop.Direction;
				linkConfigurationSearchState = LinkConfiguration.SearchState;
				int num3 = Direction.Difference(direction11, linkConfigurationSearchState.anchorConfiguration.Direction);
				CardinalDirection direction12 = stop2.Direction;
				linkConfigurationSearchState = LinkConfiguration.SearchState;
				int num4 = Direction.Difference(direction12, linkConfigurationSearchState.anchorConfiguration.Direction);
				if (num3 != num4)
				{
					if (num3 < num4)
					{
						this.AddSortHistory('g', linkConfiguration);
					}
					else
					{
						linkConfiguration.AddSortHistory('g', this);
					}
					return num3 - num4;
				}
			}
			else
			{
				LinkConfigurationSearchState linkConfigurationSearchState = LinkConfiguration.SearchState;
				if (linkConfigurationSearchState.incomingConfiguration.Direction != CardinalDirection.NONE)
				{
					CardinalDirection direction13 = stop.Direction;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					if (direction13 == Direction.Opposite(linkConfigurationSearchState.incomingConfiguration.Direction) && stop.Platform != stop2.Platform)
					{
						int platform5 = stop.Platform;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (platform5 == linkConfigurationSearchState.incomingConfiguration.Platform * -1)
						{
							this.AddSortHistory('h', linkConfiguration);
							return -1;
						}
						int platform6 = stop2.Platform;
						linkConfigurationSearchState = LinkConfiguration.SearchState;
						if (platform6 == linkConfigurationSearchState.incomingConfiguration.Platform * -1)
						{
							linkConfiguration.AddSortHistory('h', this);
							return 1;
						}
					}
				}
				CardinalDirection direction14 = stop.Direction;
				linkConfigurationSearchState = LinkConfiguration.SearchState;
				if (direction14 == linkConfigurationSearchState.anchorConfiguration.Direction && stop.Platform != stop2.Platform)
				{
					int platform7 = stop.Platform;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					if (platform7 == linkConfigurationSearchState.anchorConfiguration.Platform)
					{
						this.AddSortHistory('i', linkConfiguration);
						return -1;
					}
					int platform8 = stop2.Platform;
					linkConfigurationSearchState = LinkConfiguration.SearchState;
					if (platform8 == linkConfigurationSearchState.anchorConfiguration.Platform)
					{
						linkConfiguration.AddSortHistory('i', this);
						return 1;
					}
				}
			}
			if (linkConfiguration.CentrePlatformCount == this.CentrePlatformCount)
			{
				if (this.End.Direction == linkConfiguration.End.Direction && this.End.Platform != linkConfiguration.End.Platform)
				{
					bool flag5 = this.Start.Platform == this.End.Platform * -1;
					bool flag6 = linkConfiguration.Start.Platform == linkConfiguration.End.Platform * -1;
					if (flag5 && !flag6)
					{
						this.AddSortHistory('k', linkConfiguration);
						return -1;
					}
					if (flag6 && !flag5)
					{
						linkConfiguration.AddSortHistory('k', this);
						return 1;
					}
				}
				linkConfiguration.AddSortHistory('z', this);
				this.AddSortHistory('z', linkConfiguration);
				return 0;
			}
			if (this.CentrePlatformCount < linkConfiguration.CentrePlatformCount)
			{
				linkConfiguration.AddSortHistory('j', this);
				return 1;
			}
			this.AddSortHistory('j', linkConfiguration);
			return -1;
		}
	}

	// Token: 0x04000670 RID: 1648
	private const float ProximityToMatchIncomingDirection = 65f;

	// Token: 0x04000672 RID: 1650
	private LinkStopConfiguration[] configurations;
}
