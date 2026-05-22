using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000143 RID: 323
public class PeepContainer : FContainer
{
	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00051332 File Offset: 0x0004F532
	public int ColumnCount
	{
		get
		{
			return this.columns;
		}
	}

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0005133A File Offset: 0x0004F53A
	// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00051342 File Offset: 0x0004F542
	public int VisibleRowCount { get; set; }

	// Token: 0x06000DCE RID: 3534 RVA: 0x0005134C File Offset: 0x0004F54C
	public PeepContainer(int capacity, int columns, Vector2 spacing, bool positionPeepsRandomly, int sortOrder = 0, bool renderPeeps = true)
	{
		this.renderPeeps = renderPeeps;
		this.capacity = capacity;
		this.columns = columns;
		this.spacing = spacing;
		this.positionPeepsRandomly = capacity > 0 && positionPeepsRandomly;
		this.sortOrder = sortOrder;
		this.VisibleRowCount = -1;
		if (this.capacity > 0)
		{
			this.peeps.Capacity = this.capacity;
			if (this.positionPeepsRandomly)
			{
				for (int i = 0; i < this.capacity; i++)
				{
					this.peeps.Add(null);
				}
			}
		}
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x00051414 File Offset: 0x0004F614
	public void Release()
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null)
			{
				this.peeps[i].Release();
			}
		}
		if (this.peepLayer != null)
		{
			this.peepLayer.Deinitialise();
			this.peepLayer = null;
		}
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x00051470 File Offset: 0x0004F670
	public void Update(TimeInterval time, float zoomScale)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null)
			{
				this.peeps[i].Update(time, zoomScale);
			}
		}
		if (this.peepScale != zoomScale)
		{
			this.peepScale = zoomScale;
			this.RepositionPeeps();
		}
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x000514CC File Offset: 0x0004F6CC
	public void AddPeep(Peep peep, int index = -1)
	{
		if (this.positionPeepsRandomly)
		{
			int num = this.capacity - this.Count;
			if (num <= 0)
			{
				this.peeps.Add(peep);
			}
			else if (index != -1)
			{
				if (index >= this.peeps.Count || this.peeps[index] != null)
				{
					index = -1;
					for (int i = 0; i < this.peeps.Count; i++)
					{
						if (this.peeps[i] == null)
						{
							index = i;
							break;
						}
					}
					if (index == -1)
					{
						global::Metro.Debug.Log("PeepContainer: Unable to find free slot for peep. {0} peeps, capacity {1}.", new object[]
						{
							this.peeps.Count,
							this.capacity
						});
						return;
					}
				}
				this.peeps[index] = peep;
			}
			else
			{
				int num2 = peep.Id % num;
				for (int j = 0; j < this.peeps.Count; j++)
				{
					if (this.peeps[j] == null)
					{
						if (num2 == 0)
						{
							this.peeps[j] = peep;
							break;
						}
						num2--;
					}
				}
			}
		}
		else
		{
			this.peeps.Add(peep);
		}
		peep.PeepContainer = this;
		this.AddChild(peep);
		this.RepositionPeeps();
		if (this.isOvercrowded)
		{
			peep.IsImpatient = true;
		}
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x00051610 File Offset: 0x0004F810
	public void RemovePeep(Peep peep)
	{
		peep.PeepContainer = null;
		if (this.positionPeepsRandomly)
		{
			int num = this.peeps.IndexOf(peep);
			if (num > -1)
			{
				this.peeps[num] = null;
				if (this.peeps.Count > this.capacity)
				{
					for (int i = this.peeps.Count - 1; i >= this.capacity; i--)
					{
						if (this.peeps[i] != null)
						{
							break;
						}
						this.peeps.RemoveAt(i);
					}
				}
			}
		}
		else
		{
			this.peeps.Remove(peep);
		}
		base.RemoveChild(peep);
		this.RepositionPeeps();
		peep.PeepContainer = null;
		peep.Reset();
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x000516C0 File Offset: 0x0004F8C0
	public override void HandleAddedToStage()
	{
		if (this.renderPeeps)
		{
			if (this.peepLayer == null)
			{
				this.peepLayer = new FBatchedGeoLayer();
				this.peepLayer.SortOrder = this.sortOrder;
			}
			this.peepLayer.Initialise((this.capacity > 0) ? this.capacity : 19, 11.5f, base.stage);
			this.peepLayer.partitionId = this.partitionId;
			for (int i = 0; i < this.peeps.Count; i++)
			{
				if (this.peeps[i] != null)
				{
					this.peeps[i].EnsureSpriteLayerMatchesContainer();
				}
			}
		}
		this.RepositionPeeps();
		base.HandleAddedToStage();
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x00051777 File Offset: 0x0004F977
	public override void HandleRemovedFromStage()
	{
		base.HandleRemovedFromStage();
		if (this.peepLayer != null)
		{
			this.peepLayer.Deinitialise();
		}
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x00051794 File Offset: 0x0004F994
	public int GetPeepOrder(Peep peep)
	{
		int num = 0;
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null)
			{
				if (this.peeps[i] == peep)
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x000517E0 File Offset: 0x0004F9E0
	public int GetPeepIndex(Peep peep)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] == peep)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x00051818 File Offset: 0x0004FA18
	public void RemovePeepsOfType(StationType type)
	{
		if (this.positionPeepsRandomly)
		{
			for (int i = 0; i < this.peeps.Count; i++)
			{
				if (this.peeps[i] != null)
				{
					Peep peep = this.peeps[i];
					if (peep.Type == type)
					{
						this.peeps[i] = null;
						base.RemoveChild(peep);
					}
				}
			}
			return;
		}
		bool flag = false;
		int j = 0;
		while (j < this.peeps.Count)
		{
			if (this.peeps[j].Type == type)
			{
				Peep peep2 = this.peeps[j];
				this.peeps.RemoveAt(j);
				base.RemoveChild(peep2);
				flag = true;
			}
			else
			{
				j++;
			}
		}
		if (flag)
		{
			this.RepositionPeeps();
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x000518D8 File Offset: 0x0004FAD8
	public Peep RandomPeep
	{
		get
		{
			int count = this.Count;
			if (count == 0)
			{
				return null;
			}
			int num = global::UnityEngine.Random.Range(0, count);
			for (int i = 0; i < this.peeps.Count; i++)
			{
				if (this.peeps[i] != null)
				{
					if (num == 0)
					{
						return this.peeps[i];
					}
					num--;
				}
			}
			return null;
		}
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x00051934 File Offset: 0x0004FB34
	public Peep GetPeep(int index)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null)
			{
				if (index == 0)
				{
					return this.peeps[i];
				}
				index--;
			}
		}
		return null;
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0005197C File Offset: 0x0004FB7C
	public bool ContainsPeepOfType(StationType peepType)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null && this.peeps[i].Type == peepType)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x000519C4 File Offset: 0x0004FBC4
	public bool ContainsPeep(Peep peep)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] == peep)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x170003CC RID: 972
	// (get) Token: 0x06000DDC RID: 3548 RVA: 0x000519FC File Offset: 0x0004FBFC
	public List<Peep> Peeps
	{
		get
		{
			List<Peep> list = new List<Peep>();
			for (int i = 0; i < this.peeps.Count; i++)
			{
				if (this.peeps[i] != null)
				{
					list.Add(this.peeps[i]);
				}
			}
			return list;
		}
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x00051A48 File Offset: 0x0004FC48
	public int PeepTypeCount(StationType peepType)
	{
		int num = 0;
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null && this.peeps[i].Type == peepType)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x170003CD RID: 973
	// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00051A94 File Offset: 0x0004FC94
	public HashSet<StationType> PeepTypes
	{
		get
		{
			HashSet<StationType> hashSet = new HashSet<StationType>();
			for (int i = 0; i < this.peeps.Count; i++)
			{
				if (this.peeps[i] != null)
				{
					hashSet.Add(this.peeps[i].Type);
				}
			}
			return hashSet;
		}
	}

	// Token: 0x170003CE RID: 974
	// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00051AE4 File Offset: 0x0004FCE4
	// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00051AEC File Offset: 0x0004FCEC
	public Vector2 PeepSpacing
	{
		get
		{
			return this.spacing;
		}
		set
		{
			this.spacing = value;
			this.RepositionPeeps();
		}
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x00051AFC File Offset: 0x0004FCFC
	public void VisitStation(Station station)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null)
			{
				this.peeps[i].VisitStation(station);
			}
		}
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x00051B40 File Offset: 0x0004FD40
	public void RecordDistance(float distance)
	{
		for (int i = 0; i < this.peeps.Count; i++)
		{
			if (this.peeps[i] != null)
			{
				this.peeps[i].RecordDistance(distance);
			}
		}
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x00051B83 File Offset: 0x0004FD83
	public List<Peep> GetPeepsGoingToStationOnTrain(Station currentStation, Station nextStation, Train train, Train currentTrain, int maxPeepCount)
	{
		return this.PathfindFromStationToStationOnTrain(currentStation, nextStation, train, currentTrain, PeepContainer.PathfindListContents.PeepsGoingToStation, maxPeepCount);
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x00051B93 File Offset: 0x0004FD93
	public List<Peep> GetPeepsNotGoingToStationOnTrain(Station currentStation, Station nextStation, Train train, int maxPeepCount)
	{
		return this.PathfindFromStationToStationOnTrain(currentStation, nextStation, train, train, PeepContainer.PathfindListContents.PeepsNotGoingToStation, maxPeepCount);
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x00051BA4 File Offset: 0x0004FDA4
	private List<Peep> PathfindFromStationToStationOnTrain(Station currentStation, Station nextStation, Train train, Train currentTrain, PeepContainer.PathfindListContents contents, int maxPeepCount)
	{
		PeepContainer.peepsGoingToStation.Clear();
		PeepContainer.peepsNotGoingToStation.Clear();
		List<Peep> list = ((contents == PeepContainer.PathfindListContents.PeepsGoingToStation) ? PeepContainer.peepsGoingToStation : PeepContainer.peepsNotGoingToStation);
		PeepContainer.peepsToPathfind.Clear();
		currentStation.City.UpdateConnectivity();
		for (int i = 0; i < this.peeps.Count; i++)
		{
			Peep peep = this.peeps[i];
			if (peep != null && !peep.IsEmbarking && !peep.IsDisembarking)
			{
				if (peep.HasReservationOnTrain(train) ^ (contents == PeepContainer.PathfindListContents.PeepsGoingToStation))
				{
					PeepContainer.peepsToPathfind.Insert(0, peep);
				}
				else
				{
					PeepContainer.peepsToPathfind.Add(peep);
				}
			}
		}
		int num = 0;
		while (num < PeepContainer.peepsToPathfind.Count && (maxPeepCount == -1 || list.Count < maxPeepCount))
		{
			Peep peep2 = PeepContainer.peepsToPathfind[num];
			StationType type = peep2.Type;
			bool flag = false;
			Train train2 = null;
			bool flag2 = false;
			AStarSearch astarSearch = AStar.Instance.FindPath(currentStation, peep2, this.PeepTypeCount(type), train, currentTrain);
			if (astarSearch.Goal != null && astarSearch.DidReachGoal)
			{
				AStarNode secondNode = astarSearch.SecondNode;
				flag2 = secondNode.Station == nextStation && secondNode.Train == train;
				train2 = secondNode.Train;
				flag = train2 != null && train2.NextEmbarkingStation == currentStation && secondNode.PickupDepth <= 1;
				PeepContainer.peepsToPathfind[num].SetPath(astarSearch);
			}
			else
			{
				astarSearch = null;
			}
			int num2 = 0;
			if (flag)
			{
				num2 = train2.ScheduledFreePeepCapacity + train2.NumDisembarkingPassengersAtNextStation - train2.NumReservations(null);
			}
			int j = num;
			while (j < PeepContainer.peepsToPathfind.Count)
			{
				Peep peep3 = PeepContainer.peepsToPathfind[j];
				if (peep3.Type == type)
				{
					if (flag)
					{
						bool flag3 = train2.ContainsPeep(peep3) || peep3.EmbarkingToTrain == train2;
						bool flag4 = peep3.HasReservationOnTrain(train2);
						if (flag3 || flag4 || num2 > 0)
						{
							if (flag2)
							{
								PeepContainer.peepsGoingToStation.Add(peep3);
								peep3.SetPath(astarSearch);
							}
							else
							{
								PeepContainer.peepsNotGoingToStation.Add(peep3);
							}
							if (!flag3 && !flag4)
							{
								peep3.MakeReservation(train2);
								peep3.SetPath(astarSearch);
								num2--;
							}
							PeepContainer.peepsToPathfind.RemoveAt(j);
						}
						else if (peep3 == peep2)
						{
							PeepContainer.peepsNotGoingToStation.Add(peep3);
							PeepContainer.peepsToPathfind.RemoveAt(j);
						}
						else
						{
							j++;
						}
					}
					else if (peep3 != peep2 && peep3.HasReservationOnTrain(train))
					{
						j++;
					}
					else
					{
						if (flag2)
						{
							PeepContainer.peepsGoingToStation.Add(peep3);
							peep3.SetPath(astarSearch);
						}
						else
						{
							PeepContainer.peepsNotGoingToStation.Add(peep3);
							if (peep3.HasReservationOnTrain(train))
							{
								peep3.CancelReservation();
							}
						}
						PeepContainer.peepsToPathfind.RemoveAt(j);
					}
				}
				else
				{
					j++;
				}
			}
		}
		return list;
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x00051E94 File Offset: 0x00050094
	public void RepositionPeeps()
	{
		Vector2 vector = this.spacing;
		if (base.scale != 1f)
		{
			vector *= 1f / base.scale;
		}
		if (!this.positionPeepsRandomly)
		{
			vector *= this.peepScale;
		}
		if (this.positionPeepsRandomly)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < this.peeps.Count; i++)
			{
				Peep peep = this.peeps[i];
				if (peep != null)
				{
					peep.Position = new Vector2(vector.x * (float)num2, vector.y * (float)(-(float)num));
				}
				num2++;
				if (num2 >= this.columns)
				{
					num++;
					num2 = 0;
				}
			}
			return;
		}
		int num3 = 0;
		int num4 = 0;
		bool flag = true;
		float num5 = 0f;
		Peep peep2 = null;
		for (int j = 0; j < this.peeps.Count; j++)
		{
			Peep peep3 = this.peeps[j];
			float num6 = vector.y * (float)(-(float)num3);
			bool flag2 = num4 == ((num3 == 0) ? this.columns : (this.columns - 1));
			if (flag2 && num3 + 1 == this.VisibleRowCount)
			{
				flag2 = false;
			}
			if (flag2)
			{
				peep2 = null;
				num6 -= vector.y * 0.5f;
			}
			if (peep2 != null)
			{
				num5 += StationTypes.GetKerning(peep2.Type, peep3.Type) * 15f * (float)(flag ? 1 : (-1));
			}
			peep3.Position = new Vector2(num5, num6);
			peep2 = peep3;
			if ((flag && !flag2) || (!flag && flag2))
			{
				num5 += vector.x;
			}
			else
			{
				num5 -= vector.x;
			}
			num4++;
			if (num4 >= this.columns + ((num3 == 0) ? 1 : 0))
			{
				num3++;
				num4 = 0;
				flag = !flag;
				peep2 = null;
			}
		}
	}

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00052070 File Offset: 0x00050270
	public int Count
	{
		get
		{
			if (this.positionPeepsRandomly)
			{
				int num = 0;
				for (int i = 0; i < this.peeps.Count; i++)
				{
					if (this.peeps[i] != null)
					{
						num++;
					}
				}
				return num;
			}
			return this.peeps.Count;
		}
	}

	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x000520BC File Offset: 0x000502BC
	// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x000520C4 File Offset: 0x000502C4
	public int Capacity
	{
		get
		{
			return this.capacity;
		}
		set
		{
			int num = this.capacity;
			this.capacity = value;
			if (this.positionPeepsRandomly)
			{
				this.peeps.Capacity = this.capacity;
				for (int i = num; i < this.capacity; i++)
				{
					this.peeps.Add(null);
				}
			}
		}
	}

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00052118 File Offset: 0x00050318
	public int FreeCapacity
	{
		get
		{
			if (this.capacity < 0)
			{
				return -1;
			}
			int count = this.Count;
			if (this.capacity > count)
			{
				return this.capacity - count;
			}
			return 0;
		}
	}

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0005214A File Offset: 0x0005034A
	// (set) Token: 0x06000DEC RID: 3564 RVA: 0x00052154 File Offset: 0x00050354
	public bool IsOvercrowded
	{
		get
		{
			return this.isOvercrowded;
		}
		set
		{
			if (this.isOvercrowded != value)
			{
				this.isOvercrowded = value;
				for (int i = 0; i < this.peeps.Count; i++)
				{
					if (this.peeps[i] != null)
					{
						this.peeps[i].IsImpatient = this.isOvercrowded;
					}
				}
			}
		}
	}

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x06000DED RID: 3565 RVA: 0x000521AC File Offset: 0x000503AC
	public FBatchedGeoLayer Layer
	{
		get
		{
			return this.peepLayer;
		}
	}

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x06000DEE RID: 3566 RVA: 0x000521B4 File Offset: 0x000503B4
	// (set) Token: 0x06000DEF RID: 3567 RVA: 0x000521BC File Offset: 0x000503BC
	public int PartitionId
	{
		get
		{
			return this.partitionId;
		}
		set
		{
			if (this.partitionId == value)
			{
				return;
			}
			this.partitionId = value;
			if (this.peepLayer != null)
			{
				this.peepLayer.partitionId = this.partitionId;
			}
		}
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x000521E8 File Offset: 0x000503E8
	protected override void HandleMatrixUpdated()
	{
		if (this.peepLayer != null)
		{
			this.peepLayer.UpdateTransform(this);
		}
	}

	// Token: 0x04000760 RID: 1888
	private List<Peep> peeps = new List<Peep>();

	// Token: 0x04000761 RID: 1889
	private int capacity = -1;

	// Token: 0x04000762 RID: 1890
	private int columns = 5;

	// Token: 0x04000763 RID: 1891
	private Vector2 spacing = new Vector2(25f, 25f);

	// Token: 0x04000764 RID: 1892
	private bool positionPeepsRandomly;

	// Token: 0x04000765 RID: 1893
	private bool isOvercrowded;

	// Token: 0x04000766 RID: 1894
	private float peepScale = 1f;

	// Token: 0x04000767 RID: 1895
	private int partitionId;

	// Token: 0x04000768 RID: 1896
	private int sortOrder;

	// Token: 0x04000769 RID: 1897
	private bool renderPeeps;

	// Token: 0x0400076A RID: 1898
	private FBatchedGeoLayer peepLayer;

	// Token: 0x0400076B RID: 1899
	private static List<Peep> peepsGoingToStation = new List<Peep>();

	// Token: 0x0400076C RID: 1900
	private static List<Peep> peepsNotGoingToStation = new List<Peep>();

	// Token: 0x0400076D RID: 1901
	private static List<Peep> peepsToPathfind = new List<Peep>();

	// Token: 0x02000144 RID: 324
	private enum PathfindListContents
	{
		// Token: 0x04000770 RID: 1904
		PeepsGoingToStation,
		// Token: 0x04000771 RID: 1905
		PeepsNotGoingToStation
	}
}
