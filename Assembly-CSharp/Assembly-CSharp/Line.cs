using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200010D RID: 269
public class Line : ITouchable
{
	// Token: 0x170002BF RID: 703
	// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0003FCF1 File Offset: 0x0003DEF1
	// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x0003FCF9 File Offset: 0x0003DEF9
	public float TerminatorLengthScale { get; set; }

	// Token: 0x06000AC6 RID: 2758 RVA: 0x0003FD04 File Offset: 0x0003DF04
	public Line(City city, int index, Station start, bool isAnimated)
	{
		this.city = city;
		this.index = index;
		this.isAnimated = isAnimated;
		this.TerminatorLengthScale = 1f;
		this.AddLink(start, LineDirection.FORWARDS);
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0003FD6C File Offset: 0x0003DF6C
	public Line(City city, LineArchive archive)
	{
		this.city = city;
		this.index = archive.Index;
		this.TerminatorLengthScale = 1f;
		bool flag = true;
		for (int i = 0; i < archive.LinkCount; i++)
		{
			Link link = new Link(this, archive.GetLink(i));
			this.links.Add(link);
			flag = flag && link.State == LinkState.MOTHBALLED;
		}
		this.isMothballed = flag;
		for (int j = 0; j < archive.LinkCount; j++)
		{
			for (int k = 0; k < 2; k++)
			{
				LinkStopArchive stop = archive.GetLink(j).GetStop(k);
				if (stop.ConnectedLinkId != -1)
				{
					LinkStop stop2 = this.links[j].GetStop(k);
					if (stop2.Connection == null)
					{
						int l = 0;
						while (l < archive.LinkCount)
						{
							if (stop.ConnectedLinkId == archive.GetLink(l).Id)
							{
								LinkStop stop3 = this.links[l].GetStop(1 - k);
								LinkConnection linkConnection = new LinkConnection(stop2, stop3);
								stop2.Connection = linkConnection;
								if (archive.GetLink(l).GetStop(1 - k).ConnectedLinkId == archive.GetLink(j).Id)
								{
									stop3.Connection = linkConnection;
									break;
								}
								stop3.AddInboundConnection(linkConnection);
								break;
							}
							else
							{
								l++;
							}
						}
					}
				}
			}
		}
		if (archive.LoopingLinkId != -1 && archive.LoopingLinkStopIndex != -1)
		{
			for (int m = 0; m < this.links.Count; m++)
			{
				if (this.links[m].Id == archive.LoopingLinkId)
				{
					this.loopingLinkStop = this.links[m].GetStop(archive.LoopingLinkStopIndex);
					break;
				}
			}
		}
		if (!this.IsMothballed)
		{
			this.GenerateTerminators();
		}
		this.UpdateTrack();
		for (int n = 0; n < archive.TrainCount; n++)
		{
			this.AddTrain(archive.GetTrain(n));
		}
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0003FFAC File Offset: 0x0003E1AC
	public void AddTrain(TrainArchive archive)
	{
		Train train = new Train(this, archive);
		train.Index = this.NextTrainIndex;
		this.trains.Add(train);
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0003FFDC File Offset: 0x0003E1DC
	public FGeo CollateGeo()
	{
		FGeo fgeo = null;
		for (int i = 0; i < this.links.Count; i++)
		{
			FGeo collatedGeo = this.links[i].CollatedGeo;
			if (collatedGeo != null)
			{
				if (fgeo == null)
				{
					fgeo = collatedGeo;
				}
				else
				{
					fgeo.AddGeo(collatedGeo);
				}
			}
		}
		return fgeo;
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x00040028 File Offset: 0x0003E228
	public void UpdateTrainLogic(TimeInterval time)
	{
		this.UpdateTrack();
		if (this.trains.Count > 0)
		{
			for (int i = 0; i < this.trains.Count; i++)
			{
				this.trains[i].UpdateLogic(time);
			}
		}
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x00040074 File Offset: 0x0003E274
	public void ResumeAudio()
	{
		this.ScheduleAudioEvent(LineChangeType.StationAdded, null);
		for (int i = 0; i < this.trains.Count; i++)
		{
			this.trains[i].ResumeAudio();
		}
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x000400B4 File Offset: 0x0003E2B4
	public bool Update(TimeInterval time)
	{
		int count = this.Count;
		if (this.trains.Count > 0)
		{
			bool flag = true;
			int i = 0;
			while (i < this.trains.Count)
			{
				if (this.trains[i].UpdatePosition(time))
				{
					flag = false;
					i++;
				}
				else
				{
					this.RemoveTrain(this.trains[i], true);
				}
			}
			if (flag && this.IsMothballed)
			{
				this.PurgeMothballedLinks();
				this.ScheduleAudioEvent(LineChangeType.Released, null);
				return false;
			}
		}
		this.PurgeMothballedLinks();
		if (this.forcedAudioEventType != LineChangeType.None || count != this.Count)
		{
			this.ScheduleAudioEvent((this.forcedAudioEventType != LineChangeType.None) ? this.forcedAudioEventType : LineChangeType.LinkReleased, this.audioEventStation);
			this.forcedAudioEventType = LineChangeType.None;
			this.audioEventStation = null;
		}
		return true;
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0004017F File Offset: 0x0003E37F
	// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00040188 File Offset: 0x0003E388
	public LinkType Type
	{
		get
		{
			return this.type;
		}
		set
		{
			if (this.type == value)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i].State == LinkState.DANGLING)
				{
					num++;
				}
				else if (this.links[i].State != LinkState.MOTHBALLED)
				{
					global::Metro.Debug.Log("Line: Unable to change line type to {0}, line has concrete link.", new object[] { value });
					return;
				}
			}
			this.type = value;
			for (int j = 0; j < this.links.Count; j++)
			{
				if (this.links[j].State == LinkState.DANGLING)
				{
					this.links[j].Type = this.type;
				}
			}
		}
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x00040248 File Offset: 0x0003E448
	public Link AddLink(Station start, LineDirection direction)
	{
		Link link = new Link(this, this.City.NextLinkId);
		if (direction == LineDirection.FORWARDS)
		{
			link.Start.Station = start;
		}
		else
		{
			link.End.Station = start;
		}
		this.links.Add(link);
		return link;
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00040294 File Offset: 0x0003E494
	public Link AppendLink(Link connectingLink, LineDirection direction, bool connectLink = true)
	{
		global::Metro.Debug.Assert((connectingLink.State & LinkState.CONCRETE) > (LinkState)0);
		Link link = new Link(this, this.City.NextLinkId);
		if (direction == LineDirection.FORWARDS)
		{
			link.Start.Station = connectingLink.End.Station;
			if (connectLink)
			{
				LinkConnection linkConnection = new LinkConnection(connectingLink.End, link.Start);
				link.Start.Connection = linkConnection;
				global::Metro.Debug.Assert(connectingLink.NextLink == null);
				if (connectingLink.State == LinkState.PENDING)
				{
					connectingLink.End.Connection = linkConnection;
				}
				else
				{
					connectingLink.End.AddInboundConnection(linkConnection);
				}
			}
		}
		else
		{
			link.End.Station = connectingLink.Start.Station;
			if (connectLink)
			{
				if (connectingLink.Start.Connection != null)
				{
					global::Metro.Debug.Assert(false);
				}
				LinkConnection linkConnection2 = new LinkConnection(connectingLink.Start, link.End);
				link.End.Connection = linkConnection2;
				global::Metro.Debug.Assert(connectingLink.PreviousLink == null);
				if (connectingLink.State == LinkState.PENDING)
				{
					connectingLink.Start.Connection = linkConnection2;
				}
				else
				{
					connectingLink.Start.AddInboundConnection(linkConnection2);
				}
			}
		}
		this.links.Add(link);
		return link;
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x000403C0 File Offset: 0x0003E5C0
	public Link InsertLink(Link beforeLink, LineDirection direction)
	{
		global::Metro.Debug.Assert((beforeLink.State & LinkState.CONCRETE) > (LinkState)0);
		Link link = new Link(this, this.City.NextLinkId);
		if (direction == LineDirection.FORWARDS)
		{
			link.Start.Station = beforeLink.Start.Station;
		}
		else
		{
			link.End.Station = beforeLink.End.Station;
		}
		this.links.Add(link);
		return link;
	}

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00040430 File Offset: 0x0003E630
	public bool HasMiddleEdit
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i].State == LinkState.DANGLING)
				{
					num++;
					if (num > 1)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x00040474 File Offset: 0x0003E674
	public void RollbackMiddleEdit()
	{
		int i = 0;
		while (i < this.links.Count)
		{
			if (this.links[i].State == LinkState.PENDING)
			{
				this.links[i].Remove(true);
			}
			else
			{
				i++;
			}
		}
		for (int j = 0; j < this.links.Count; j++)
		{
			this.links[j].IsPendingMothball = false;
		}
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x000404E8 File Offset: 0x0003E6E8
	public void MothballMiddleEdit()
	{
		List<Link> list = new List<Link>();
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].IsPendingMothball)
			{
				list.Add(this.links[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].State = LinkState.MOTHBALLED;
			list[j].IsPendingMothball = false;
		}
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x00040564 File Offset: 0x0003E764
	public bool ConnectMiddleEdit(Link prefixLink, Link suffixLink)
	{
		Link link = null;
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].State == LinkState.PENDING)
			{
				link = this.links[i];
				break;
			}
		}
		if (link == null)
		{
			return false;
		}
		if (this.IsLooping && this.LoopLinkStop.Link.IsPendingMothball)
		{
			Terminator terminator = this.GetTerminator(0);
			if (terminator != null)
			{
				this.RemoveTerminator(terminator, true);
				this.loopingLinkStop = link.Start;
			}
		}
		this.MothballMiddleEdit();
		if (prefixLink != null)
		{
			Link link2 = link;
			while (link2.PreviousLink != null)
			{
				link2 = link2.PreviousLink;
			}
			if (prefixLink != null)
			{
				LinkConnection linkConnection = new LinkConnection(prefixLink.End, link2.Start);
				prefixLink.End.Connection = linkConnection;
				link2.Start.Connection = linkConnection;
			}
		}
		if (suffixLink != null)
		{
			Link link3 = link;
			while (link3.NextLink != null)
			{
				link3 = link3.NextLink;
			}
			if (suffixLink != null)
			{
				LinkConnection linkConnection2 = new LinkConnection(link3.End, suffixLink.Start);
				link3.End.Connection = linkConnection2;
				suffixLink.Start.Connection = linkConnection2;
			}
		}
		return true;
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x00040684 File Offset: 0x0003E884
	public void CommitMiddleEdit(Link prefixLink, Link suffixLink)
	{
		if (!this.ConnectMiddleEdit(prefixLink, suffixLink))
		{
			this.RollbackMiddleEdit();
			return;
		}
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].State == LinkState.PENDING)
			{
				this.links[i].State = LinkState.ACTIVE;
			}
		}
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x000406E0 File Offset: 0x0003E8E0
	public Link GetLinkById(int id)
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].Id == id)
			{
				return this.links[i];
			}
		}
		return null;
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x00040725 File Offset: 0x0003E925
	public Terminator GetTerminator(int index)
	{
		global::Metro.Debug.Assert(index >= 0 && index < 2);
		return this.terminators[index];
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x00040740 File Offset: 0x0003E940
	public void Start(LineDirection direction, Link endLoopLink = null, bool startTrain = true, bool randomizeTrainPosition = false, bool tween = false)
	{
		foreach (Link link in this.links)
		{
			if (link.Start.Station == null || link.End.Station == null)
			{
				return;
			}
		}
		global::Metro.Debug.Assert(this.IsSane);
		bool flag = true;
		foreach (Link link2 in this.links)
		{
			if (link2.State == LinkState.PENDING)
			{
				link2.State = LinkState.ACTIVE;
			}
			else
			{
				flag = false;
			}
		}
		Link firstActiveLink = this.FirstActiveLink;
		Link lastActiveLink = this.LastActiveLink;
		if (endLoopLink != null)
		{
			Link link3 = null;
			int num = 0;
			if (endLoopLink == firstActiveLink)
			{
				link3 = lastActiveLink;
				num = 1;
			}
			else if (endLoopLink == lastActiveLink)
			{
				link3 = firstActiveLink;
				num = 0;
			}
			else
			{
				global::Metro.Debug.Assert(false);
			}
			if (link3 != null)
			{
				LinkStop stop = link3.GetStop(num);
				LinkStop stop2 = endLoopLink.GetStop(1 - num);
				global::Metro.Debug.Assert(stop.Connection == null);
				global::Metro.Debug.Assert(stop2.Connection == null);
				LinkConnection linkConnection = new LinkConnection(stop, stop2);
				stop.Connection = linkConnection;
				stop2.Connection = linkConnection;
				this.loopingLinkStop = stop2;
				this.city.Game.TipSystem.HandleLineEditEnded(this);
			}
		}
		if (firstActiveLink != null && lastActiveLink != null)
		{
			this.GenerateTerminators();
			this.UpdateTrack();
			if (startTrain && this.trains.Count == 0)
			{
				AssetType assetType = AssetType.Locomotive;
				Game game = this.City.Game;
				if (game != null)
				{
					assetType = game.AssetDatabase.SpecificAvailableLocomotiveAsset(this.City.Definition.AllowedTrains[this.Index]);
				}
				if (assetType != AssetType.None && game != null && (game.LineBuilder.LinkModify == LineBuilder.LinkModifyType.NEW_LINE || game.Mode == GameMode.FAQ))
				{
					if (game != null)
					{
						game.AssetDatabase.ConsumeAsset(assetType, false);
					}
					Train train = new Train(this.City.NextTrainId, this.City.Definition.TrainDefinition.GetLocomotiveDefinition(assetType, true));
					train.Index = 0;
					this.trains.Add(train);
					Link link4;
					if (!randomizeTrainPosition)
					{
						link4 = ((direction == LineDirection.FORWARDS) ? firstActiveLink : lastActiveLink);
					}
					else
					{
						direction = (RXRandom.Bool() ? LineDirection.FORWARDS : LineDirection.BACKWARDS);
						link4 = this[RXRandom.Int(this.Count)];
					}
					TrackPosition trackPosition = ((direction == LineDirection.FORWARDS) ? new TrackPosition(link4.FirstTrack, 0f) : new TrackPosition(link4.LastTrack, link4.LastTrack.Length));
					train.Start(trackPosition, direction, tween, 0f, null);
				}
				else if (flag)
				{
					this.isWaitingForLocomotive = true;
					if (this.city.Game != null)
					{
						for (int i = 0; i < this.City.LineCount; i++)
						{
							Line line = this.City.GetLine(i);
							if (line.IsMothballed && line.TrainCount > 0)
							{
							}
						}
					}
				}
				if (flag)
				{
					this.city.HandleLineOpened(this);
				}
			}
		}
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x00040A7C File Offset: 0x0003EC7C
	public void BreakLoop()
	{
		this.loopingLinkStop = null;
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x00040A88 File Offset: 0x0003EC88
	public void Mothball()
	{
		this.IsSelected = false;
		if (this.isMothballed)
		{
			return;
		}
		Game game = this.City.Game;
		if (this.trains.Count == 0)
		{
			this.Remove();
			if (game != null)
			{
				game.AchievementHelper.HideMessage(0.45f, true);
				game.OnLineEditComplete();
			}
			return;
		}
		this.isMothballed = true;
		if (this.Index != -1)
		{
			this.city.HandleLineMothballed(this);
		}
		if (game != null && this.Index != -1)
		{
			game.AssetDatabase.ReleaseAsset(AssetType.Line);
		}
		for (int i = 0; i < this.links.Count; i++)
		{
			this.links[i].State = LinkState.MOTHBALLED;
		}
		for (int j = 0; j < 2; j++)
		{
			if (this.terminators[j] != null)
			{
				this.terminators[j].State = LinkState.MOTHBALLED;
				this.RemoveTerminator(this.terminators[j], true);
			}
		}
		for (int k = 0; k < this.trains.Count; k++)
		{
			this.trains[k].UpdateColor(0.45f);
			this.trains[k].CancelAllReservations();
		}
		this.ScheduleAudioEvent(LineChangeType.Mothballed, null);
		if (game != null)
		{
			game.AchievementHelper.HideMessage(0.45f, true);
			game.OnLineEditComplete();
		}
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x00040BD4 File Offset: 0x0003EDD4
	public void UpdateCrossings()
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			if ((this.links[i].State & LinkState.CONCRETE) != (LinkState)0)
			{
				this.links[i].UpdateCrossings();
			}
		}
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x00040C20 File Offset: 0x0003EE20
	public bool ApplyAsset(AssetType type, TrackPosition? position = null, LineDirection direction = LineDirection.FORWARDS, Railcar existingAsset = null, bool scheduleAudioEvent = true, bool duringSetup = false, bool tween = false)
	{
		Game game = this.City.Game;
		AssetDatabase assetDatabase = ((game == null) ? null : game.AssetDatabase);
		if (this.City.Definition.IsUgc && !duringSetup)
		{
			if (!this.City.Definition.AllowedTrains[this.Index].Contains(type))
			{
				return false;
			}
			if (type == AssetType.Crossing || type == AssetType.Interchange)
			{
				if (this.City.Definition.CanEditLines != null && !this.City.Definition.CanEditLines[this.Index])
				{
					this.city.Game.TipSystem.HandleAttemptMovePermanentLine();
					return false;
				}
			}
			else if (this.City.Definition.CanEditTrains != null && !this.City.Definition.CanEditTrains[this.Index])
			{
				this.city.Game.TipSystem.HandleAttemptEditPermanentLineTrains();
				return false;
			}
		}
		if (type == AssetType.Locomotive || type == AssetType.Shinkansen || type == AssetType.Tram)
		{
			if (this.ActiveTrainCount >= this.MaxLocomotivesPerLine() && (existingAsset == null || existingAsset.Train.Line != this))
			{
				return false;
			}
			if (game != null && existingAsset == null && assetDatabase.GetAvailableAssets(type) <= 0)
			{
				return false;
			}
			Train train = this.AddTrain(type, tween, 0f, position, direction, (existingAsset != null) ? existingAsset.Train : null);
			if (train != null)
			{
				if (game != null && existingAsset == null)
				{
					game.AssetDatabase.ConsumeAsset(type, false);
				}
				for (int i = 0; i < train.RailcarCount; i++)
				{
					if (scheduleAudioEvent)
					{
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarPlaced, train.GetRailcar(i), null, false));
						if (train.GetRailcar(i).State == RailcarState.ACTIVE)
						{
							AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarStarts, train.GetRailcar(i), null, false));
						}
					}
				}
				return true;
			}
		}
		else if (type == AssetType.Carriage)
		{
			int num = 64;
			if (num != -1 && this.CarriageCount >= num && (existingAsset != null || existingAsset.Train.Line != this))
			{
				return false;
			}
			if (game != null && existingAsset == null && assetDatabase.GetAvailableAssets(AssetType.Carriage) <= 0)
			{
				return false;
			}
			bool flag = true;
			Railcar railcar = this.AddCarriage(tween, null, 0f, position, existingAsset);
			if (railcar == null)
			{
				flag = false;
			}
			if (flag)
			{
				if (game != null && existingAsset == null)
				{
					assetDatabase.ConsumeAsset(AssetType.Carriage, false);
				}
				if (scheduleAudioEvent)
				{
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarPlaced, railcar, null, false));
					if (railcar.State == RailcarState.ACTIVE)
					{
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarStarts, railcar, null, false));
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x00040ED8 File Offset: 0x0003F0D8
	public bool ConsumeAssets(bool snap)
	{
		bool flag = true;
		Game game = this.City.Game;
		if (!this.isMothballed && game != null)
		{
			flag = game.AssetDatabase.ConsumeAsset(AssetType.Line, snap) && flag;
		}
		for (int i = 0; i < this.trains.Count; i++)
		{
			flag = this.trains[i].ConsumeAssets(snap) && flag;
		}
		for (int j = 0; j < this.links.Count; j++)
		{
			flag = this.links[j].ConsumeAssets(snap) && flag;
		}
		return flag;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x00040F68 File Offset: 0x0003F168
	public int GetAssetCount(AssetType assetType)
	{
		Vector2? vector;
		return this.GetAssetCount(assetType, 0, out vector, null);
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x00040F80 File Offset: 0x0003F180
	public int GetAssetCount(AssetType assetType, int accumulatedGlobalCount, out Vector2? restrictionMessageAnchorPosition, AchievementRestrictionDefinition restrictionToTestAgainst = null)
	{
		restrictionMessageAnchorPosition = null;
		if (this.IsMothballed)
		{
			return 0;
		}
		if (assetType == AssetType.Locomotive)
		{
			bool flag = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Locomotive;
			bool flag2 = flag && restrictionToTestAgainst.Scope == RestrictionScope.Line;
			int num = 0;
			for (int i = 0; i < this.trains.Count; i++)
			{
				if (this.trains[i].Locomotive.State != RailcarState.MOTHBALLED)
				{
					num++;
					if (flag)
					{
						int num2 = restrictionToTestAgainst.Maximum;
						if (!flag2)
						{
							num2 -= accumulatedGlobalCount;
						}
						if (num > num2)
						{
							restrictionMessageAnchorPosition = new Vector2?(this.trains[i].Locomotive.GetPosition());
						}
					}
				}
			}
			return num;
		}
		if (assetType == AssetType.Carriage)
		{
			bool flag3 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Carriage;
			bool flag4 = flag3 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
			if (flag3)
			{
				int num3 = restrictionToTestAgainst.Maximum;
				if (!flag4)
				{
					num3 -= accumulatedGlobalCount;
				}
				if (this.CarriageCount > num3)
				{
					for (int j = 0; j < this.trains.Count; j++)
					{
						if (this.trains[j].RailcarCount > num3)
						{
							restrictionMessageAnchorPosition = new Vector2?(this.trains[j].GetRailcar(num3).GetPosition());
							break;
						}
					}
				}
			}
			return this.CarriageCount;
		}
		if (assetType == AssetType.Crossing)
		{
			bool flag5 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Crossing;
			bool flag6 = flag5 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
			int num4 = 0;
			for (int k = 0; k < this.links.Count; k++)
			{
				Link link = this.links[k];
				if (link.HasCrossing && link.State != LinkState.MOTHBALLED)
				{
					num4++;
					if (flag5)
					{
						int num5 = restrictionToTestAgainst.Maximum;
						if (!flag6)
						{
							num5 -= accumulatedGlobalCount;
						}
						if (num4 > num5)
						{
							Vector2 vector;
							link.GetCrossingPosition(out vector);
							restrictionMessageAnchorPosition = new Vector2?(vector);
						}
					}
				}
			}
			return num4;
		}
		return 0;
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0004118C File Offset: 0x0003F38C
	public bool ContainsStation(Station station)
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			Link link = this.links[i];
			if (link.State != LinkState.MOTHBALLED && !link.IsPendingMothball && (link.Start.Station == station || link.End.Station == station))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x000411EC File Offset: 0x0003F3EC
	public bool ContainsStationOfType(StationType stationType)
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			Link link = this.links[i];
			if (link.State != LinkState.MOTHBALLED)
			{
				if (link.Start.Station != null && link.Start.Station.Type == stationType)
				{
					return true;
				}
				if (link.End.Station != null && link.End.Station.Type == stationType)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0004126A File Offset: 0x0003F46A
	public void Remove()
	{
		this.city.RemoveLine(this);
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x00041278 File Offset: 0x0003F478
	public void Release()
	{
		this.ScheduleAudioEvent(LineChangeType.Released, null);
		Game game = this.City.Game;
		if (game != null && this.Index != -1 && !this.isMothballed)
		{
			game.AssetDatabase.ReleaseAsset(AssetType.Line);
		}
		if (this.Index != -1)
		{
			this.city.HandleLineClosed(this);
		}
		for (int i = 0; i < 2; i++)
		{
			if (this.terminators[i] != null)
			{
				this.terminators[i].Remove(false);
				this.terminators[i] = null;
			}
		}
		while (this.links.Count > 0)
		{
			this.RemoveLink(this.links[0], false);
		}
		if (this.trains.Count > 0)
		{
			while (this.trains.Count > 0)
			{
				this.RemoveTrain(this.trains[0], false);
			}
		}
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x00041353 File Offset: 0x0003F553
	public void RemoveLink(Link link, bool tween = true)
	{
		global::Metro.Debug.Assert(this.links.Contains(link));
		this.links.Remove(link);
		link.Release(tween);
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x0004137C File Offset: 0x0003F57C
	public void RemoveTrain(Train train, bool tween = true)
	{
		global::Metro.Debug.Assert(this.trains.Contains(train));
		if (this.City.Game != null)
		{
			AssetDatabase assetDatabase = this.City.Game.AssetDatabase;
			if (train.Locomotive.State == RailcarState.ACTIVE)
			{
				if (assetDatabase != null)
				{
					assetDatabase.ReleaseAsset(train.Definition.Type);
					for (int i = 1; i < train.RailcarCount; i++)
					{
						if (train.GetRailcar(i).State != RailcarState.PENDING)
						{
							assetDatabase.ReleaseAsset(AssetType.Carriage);
						}
					}
				}
				for (int j = 0; j < this.City.LineCount; j++)
				{
					Line line = this.City.GetLine(j);
					if (line.IsWaitingForLocomotive)
					{
						line.ApplyAsset(train.Definition.Type, null, LineDirection.FORWARDS, null, true, false, true);
						break;
					}
				}
			}
			else if (train.Locomotive.State == RailcarState.PENDING)
			{
				for (int k = 1; k < train.RailcarCount; k++)
				{
					Railcar railcar = train.GetRailcar(k);
					if (railcar.State == RailcarState.PENDING && railcar.LinkedRailcar == null)
					{
						assetDatabase.ReleaseAsset(AssetType.Carriage);
					}
				}
			}
		}
		this.trains.Remove(train);
		train.Release(tween);
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x000414B4 File Offset: 0x0003F6B4
	public void RemoveTerminator(Terminator terminator, bool tween = true)
	{
		if (terminator == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (this.terminators[i] == terminator)
			{
				this.terminators[i].Release(tween);
				this.terminators[i] = null;
				return;
			}
		}
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x000414F4 File Offset: 0x0003F6F4
	public bool RemoveTerminator(Station station, bool tween = true)
	{
		for (int i = 0; i < 2; i++)
		{
			if (this.terminators[i] != null && (this.terminators[i].Start.Station == station || this.terminators[i].End.Station == station))
			{
				this.RemoveTerminator(this.terminators[i], tween);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x00041554 File Offset: 0x0003F754
	public void RefreshTerminators()
	{
		for (int i = 0; i < 2; i++)
		{
			if (this.terminators[i] != null)
			{
				this.terminators[i].Refresh();
			}
		}
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x00041584 File Offset: 0x0003F784
	public bool TryLinkIntersection(LinkFootprint linkFootprint, bool reverse, out Vector2 intersection)
	{
		intersection = Vector2.zero;
		float num = -1f;
		for (int i = 0; i < this.links.Count; i++)
		{
			Link link = this.links[i];
			if ((link.State == LinkState.ACTIVE || link.State == LinkState.PENDING) && !link.IsPendingMothball && (linkFootprint.StartStation == null || (linkFootprint.StartStation != link.Start.Station && linkFootprint.StartStation != link.End.Station)) && (linkFootprint.EndStation == null || (linkFootprint.EndStation != link.Start.Station && linkFootprint.EndStation != link.End.Station)))
			{
				List<Vector2> list = new List<Vector2>();
				linkFootprint.GetIntersections(link.Footprint, list);
				for (int j = 0; j < list.Count; j++)
				{
					float sqrMagnitude = (list[j] - (reverse ? linkFootprint.End : linkFootprint.Start)).sqrMagnitude;
					if (num < 0f || sqrMagnitude < num)
					{
						intersection = list[j];
						num = sqrMagnitude;
					}
				}
			}
		}
		return num != -1f;
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x000416CC File Offset: 0x0003F8CC
	public int GetLinkIntersections(LinkFootprint linkFootprint, bool reverse, List<Vector2> intersections)
	{
		int num = 0;
		for (int i = 0; i < this.links.Count; i++)
		{
			Link link = this.links[i];
			Line.sharedStations.Clear();
			if ((link.State == LinkState.ACTIVE || link.State == LinkState.PENDING) && !link.IsPendingMothball)
			{
				if (linkFootprint.StartStation != null)
				{
					if (linkFootprint.StartStation == link.Start.Station)
					{
						if (linkFootprint.StartDirection == link.Start.Direction)
						{
							goto IL_01D8;
						}
						Line.sharedStations.Add(linkFootprint.StartStation);
					}
					if (linkFootprint.StartStation == link.End.Station)
					{
						if (linkFootprint.StartDirection == link.End.Direction)
						{
							goto IL_01D8;
						}
						Line.sharedStations.Add(linkFootprint.StartStation);
					}
				}
				if (linkFootprint.EndStation != null)
				{
					if (linkFootprint.EndStation == link.Start.Station)
					{
						if (linkFootprint.EndDirection == link.Start.Direction)
						{
							goto IL_01D8;
						}
						Line.sharedStations.Add(linkFootprint.EndStation);
					}
					if (linkFootprint.EndStation == link.End.Station)
					{
						if (linkFootprint.EndDirection == link.End.Direction)
						{
							goto IL_01D8;
						}
						Line.sharedStations.Add(linkFootprint.EndStation);
					}
				}
				int count = intersections.Count;
				int num2 = linkFootprint.GetIntersections(link.Footprint, intersections);
				if (Line.sharedStations.Count > 0)
				{
					int j = count;
					while (j < count + num2)
					{
						bool flag = false;
						int num3 = 0;
						while (num3 < Line.sharedStations.Count && !flag)
						{
							if ((intersections[j] - Line.sharedStations[num3].Position).magnitude <= Line.LineWidth * 3f)
							{
								intersections.RemoveAt(j);
								num2--;
								flag = true;
							}
							num3++;
						}
						if (!flag)
						{
							j++;
						}
					}
				}
				num += num2;
			}
			IL_01D8:;
		}
		return num;
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x000418C8 File Offset: 0x0003FAC8
	public TrackPosition GetPositionAtPoint(Vector2 position)
	{
		TrackPosition trackPosition = new TrackPosition(null, 0f);
		float num = -1f;
		for (int i = 0; i < this.links.Count; i++)
		{
			Link link = this.links[i];
			if (link.State != LinkState.DANGLING && link.State != LinkState.MOTHBALLED)
			{
				TrackPosition closestTrackPosition = link.GetClosestTrackPosition(position);
				float sqrMagnitude = (closestTrackPosition.Position - position).sqrMagnitude;
				if (num == -1f || sqrMagnitude < num)
				{
					trackPosition = closestTrackPosition;
					num = sqrMagnitude;
				}
			}
		}
		return trackPosition;
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x00041954 File Offset: 0x0003FB54
	public Train GetClosestTrain(TrackPosition trackPosition, Train excludeTrain = null)
	{
		if (trackPosition.Line != this)
		{
			return null;
		}
		Train train = null;
		float num = 0f;
		for (int i = 0; i < this.trains.Count; i++)
		{
			Train train2 = this.trains[i];
			if (train2 != excludeTrain)
			{
				bool flag = false;
				for (int j = 0; j < train2.RailcarCount; j++)
				{
					if (train2.GetRailcar(j).State == RailcarState.MOTHBALLED)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					float distance = this.trains[i].GetDistance(trackPosition);
					if (train == null || distance < num)
					{
						train = this.trains[i];
						num = distance;
					}
				}
			}
		}
		return train;
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x000419FC File Offset: 0x0003FBFC
	public bool GetCrossingPosition(out Vector2 crossingPosition)
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].State == LinkState.ACTIVE && this.links[i].GetCrossingPosition(out crossingPosition))
			{
				return true;
			}
		}
		crossingPosition = Vector2.zero;
		return false;
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x00041A58 File Offset: 0x0003FC58
	public bool IsPositionOnCrossing(TrackPosition position)
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].IsPositionOnCrossing(position))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x00041A94 File Offset: 0x0003FC94
	public float DistanceToPoint(Vector2 globalPoint)
	{
		float num = -1f;
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].State != LinkState.DANGLING && this.links[i].State != LinkState.MOTHBALLED)
			{
				float num2 = this.links[i].Footprint.DistanceToPoint(globalPoint);
				if (num == -1f || num2 < num)
				{
					num = num2;
				}
			}
		}
		if (num == -1f)
		{
			return -1f;
		}
		num -= Line.LineWidth * 0.5f;
		return Mathf.Max(num, 0f);
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x00041B34 File Offset: 0x0003FD34
	public bool IsTrainAtStation(Station station)
	{
		for (int i = 0; i < this.trains.Count; i++)
		{
			if (this.trains[i].Stop == station)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x00041B70 File Offset: 0x0003FD70
	public void DirtyTracks()
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			this.links[i].DirtyTracks();
		}
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x00041BA4 File Offset: 0x0003FDA4
	public void HandleThemeChanged()
	{
		this.UpdateColor(true);
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x00041BB0 File Offset: 0x0003FDB0
	private void UpdateColor(bool tween = true)
	{
		float num = (tween ? global::Constants.THEME_TWEEN_DURATION : 0f);
		for (int i = 0; i < this.links.Count; i++)
		{
			this.links[i].UpdateColor(num);
		}
		for (int j = 0; j < 2; j++)
		{
			if (this.terminators[j] != null)
			{
				this.terminators[j].UpdateColor(num);
			}
		}
		for (int k = 0; k < this.trains.Count; k++)
		{
			this.trains[k].HandleThemeChanged();
		}
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x00041C40 File Offset: 0x0003FE40
	public void HandleTouchBegan(Game game, Vector2 globalPosition)
	{
		if (this.City.Definition.IsUgc && this.City.Definition.CanEditLines != null && !this.City.Definition.CanEditLines[this.Index])
		{
			this.city.Game.TipSystem.HandleAttemptMovePermanentLine();
			return;
		}
		Link link = null;
		float num = 0f;
		Vector2 vector = this.City.CityLayer.GlobalToLocal(globalPosition);
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].State == LinkState.ACTIVE)
			{
				float num2 = this.links[i].Footprint.DistanceToPoint(vector);
				if (link == null || num2 < num)
				{
					link = this.links[i];
					num = num2;
				}
			}
		}
		num -= Line.LineWidth * 0.5f;
		float num3 = (Main.IsTouch ? 25f : 10f);
		if (link == null || num > num3)
		{
			return;
		}
		if (!game.IsEditModeActive)
		{
			game.LineBuilder.HandleLinkTouchBegan(link, vector);
			return;
		}
		game.StationEditor.HandleLinkTouchBegan(link);
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchMoved(Game game, Vector2 position)
	{
	}

	// Token: 0x06000AF7 RID: 2807 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchEnded(Game game, Vector2 position)
	{
	}

	// Token: 0x06000AF8 RID: 2808 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTap(Game game)
	{
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleDoubleTap(Game game)
	{
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool OnlyTouchOnMove
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000AFB RID: 2811 RVA: 0x00041D6C File Offset: 0x0003FF6C
	public void HandleTouchOver(Game game, Vector2 position)
	{
		game.AssetBuilder.HandleLineTouchOver(this);
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x00041D7A File Offset: 0x0003FF7A
	public void HandleTouchOut(Game game, Vector2 position)
	{
		game.AssetBuilder.HandleLineTouchOut(this);
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00041D88 File Offset: 0x0003FF88
	public City City
	{
		get
		{
			return this.city;
		}
	}

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00041D90 File Offset: 0x0003FF90
	// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00041D98 File Offset: 0x0003FF98
	public int Index
	{
		get
		{
			return this.index;
		}
		set
		{
			this.index = value;
		}
	}

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00041DA1 File Offset: 0x0003FFA1
	// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00041DB9 File Offset: 0x0003FFB9
	public int ColorIndex
	{
		get
		{
			if (this.colorIndex == -1)
			{
				return this.index;
			}
			return this.colorIndex;
		}
		set
		{
			this.SetColorIndex(value, true);
		}
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x00041DC3 File Offset: 0x0003FFC3
	public void SetColorIndex(int newColorIndex, bool tween)
	{
		if (this.colorIndex != newColorIndex)
		{
			this.colorIndex = newColorIndex;
			this.UpdateColor(tween);
		}
	}

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06000B03 RID: 2819 RVA: 0x00041DDC File Offset: 0x0003FFDC
	public Theme Theme
	{
		get
		{
			return this.city.Theme;
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00041DE9 File Offset: 0x0003FFE9
	public Color32 Color
	{
		get
		{
			if (this.ColorIndex == -1)
			{
				return global::UI.Constants.ERROR_GREY.GetColor(this.Theme);
			}
			if (this.IsMothballed)
			{
				return this.MothballedColor;
			}
			return this.Theme.GetLineColor(this.ColorIndex, false);
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00041E26 File Offset: 0x00040026
	public Color32 MothballedColor
	{
		get
		{
			return this.Theme.GetMothballedLineColor(this.ColorIndex);
		}
	}

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00041E39 File Offset: 0x00040039
	public Color32 PeepColor
	{
		get
		{
			return this.Theme.GetPeepColor(this.ColorIndex, false);
		}
	}

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00041E54 File Offset: 0x00040054
	public int PeepCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.trains.Count; i++)
			{
				num += this.trains[i].PeepCount;
			}
			return num;
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00041E8E File Offset: 0x0004008E
	public int Count
	{
		get
		{
			return this.links.Count;
		}
	}

	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00041E9C File Offset: 0x0004009C
	public int LiveLinkCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.links.Count; i++)
			{
				Link link = this.links[i];
				if (link.State == LinkState.ACTIVE || link.State == LinkState.PENDING)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x170002CD RID: 717
	public Link this[int index]
	{
		get
		{
			return this.links[index];
		}
	}

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00041EF4 File Offset: 0x000400F4
	public Link FirstLink
	{
		get
		{
			if (this.loopingLinkStop != null)
			{
				return this.loopingLinkStop.Link;
			}
			Link link = null;
			for (int i = 0; i < this.links.Count; i++)
			{
				Link link2 = this.links[i];
				if (link2.State != LinkState.MOTHBALLED && !link2.IsPendingMothball && !(link2 is Terminator))
				{
					link = link2;
					break;
				}
			}
			if (link == null)
			{
				return null;
			}
			Station station = link.Start.Station;
			List<Station> list = new List<Station>();
			while (station != null && !list.Contains(station))
			{
				list.Add(station);
				for (int j = 0; j < station.LinkStops.Count; j++)
				{
					Link link3 = station.LinkStops[j].Link;
					if (link3.Line == this && link3 != link && link3.State != LinkState.MOTHBALLED && !link3.IsPendingMothball && !(link3 is Terminator))
					{
						link = link3;
						station = link3.GetStop(station).OtherStop.Station;
						break;
					}
				}
				if (link.State == LinkState.DANGLING && station == null)
				{
					for (int k = 0; k < this.links.Count; k++)
					{
						Link link4 = this.links[k];
						if (link4.State == LinkState.DANGLING && link4 != link && link4.Start.Station != null)
						{
							link = link4;
							station = link.Start.Station;
							break;
						}
					}
				}
			}
			return link;
		}
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00042064 File Offset: 0x00040264
	public Link FirstActiveLink
	{
		get
		{
			if (this.loopingLinkStop != null)
			{
				return this.loopingLinkStop.Link;
			}
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i].State == LinkState.ACTIVE)
				{
					return this.links[i].FirstLink;
				}
			}
			return null;
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06000B0D RID: 2829 RVA: 0x000420C4 File Offset: 0x000402C4
	public Link LastActiveLink
	{
		get
		{
			if (this.loopingLinkStop != null)
			{
				return this.loopingLinkStop.Link.PreviousLink;
			}
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i].State == LinkState.ACTIVE)
				{
					return this.links[i].LastLink;
				}
			}
			return null;
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00042128 File Offset: 0x00040328
	public float Length
	{
		get
		{
			float num = 0f;
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i].State == LinkState.ACTIVE)
				{
					num += this.links[i].Length;
				}
			}
			return num;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06000B0F RID: 2831 RVA: 0x0004217C File Offset: 0x0004037C
	public float PendingLength
	{
		get
		{
			float num = 0f;
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i].State == LinkState.ACTIVE || this.links[i].State == LinkState.PENDING || this.links[i].State == LinkState.DANGLING)
				{
					num += this.links[i].Length;
				}
			}
			return num;
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06000B10 RID: 2832 RVA: 0x000421F6 File Offset: 0x000403F6
	public Station LoopStation
	{
		get
		{
			if (this.loopingLinkStop != null)
			{
				return this.loopingLinkStop.Station;
			}
			return null;
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0004220D File Offset: 0x0004040D
	public LinkStop LoopLinkStop
	{
		get
		{
			return this.loopingLinkStop;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00042215 File Offset: 0x00040415
	// (set) Token: 0x06000B13 RID: 2835 RVA: 0x0004221D File Offset: 0x0004041D
	public bool IsAnimated
	{
		get
		{
			return this.isAnimated;
		}
		set
		{
			this.isAnimated = value;
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00042226 File Offset: 0x00040426
	// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00042230 File Offset: 0x00040430
	public bool IsSelected
	{
		get
		{
			return this.isSelected;
		}
		set
		{
			if (this.isSelected == value)
			{
				return;
			}
			this.isSelected = value;
			if (this.isSelected)
			{
				for (int i = 0; i < this.City.StationCount; i++)
				{
					Station station = this.City.GetStation(i);
					if (station.IsOnLine(this))
					{
						station.ShowHighlight(this, false);
					}
				}
				return;
			}
			Game game = this.City.Game;
			if (game != null && game.LineBuilder.Line == this)
			{
				return;
			}
			for (int j = 0; j < this.City.StationCount; j++)
			{
				this.City.GetStation(j).HideHighlight(this, false);
			}
		}
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06000B16 RID: 2838 RVA: 0x000422D2 File Offset: 0x000404D2
	public bool IsLooping
	{
		get
		{
			return this.loopingLinkStop != null;
		}
	}

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06000B17 RID: 2839 RVA: 0x000422E0 File Offset: 0x000404E0
	public bool IsBeingEdited
	{
		get
		{
			foreach (Link link in this.links)
			{
				if (link.State == LinkState.PENDING || link.State == LinkState.DANGLING)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00042348 File Offset: 0x00040548
	public bool IsSane
	{
		get
		{
			bool flag = false;
			Station station = null;
			for (int i = 0; i < this.Count; i++)
			{
				Link link = this[i];
				if (link.State != LinkState.MOTHBALLED)
				{
					if (link.State == LinkState.DANGLING)
					{
						if (flag)
						{
							return false;
						}
						flag = true;
						if (link.Start.Station == null)
						{
							if (link.End.Station == null || station != null)
							{
								return false;
							}
						}
						else
						{
							if (link.End.Station != null)
							{
								return false;
							}
							for (int j = i + 1; j < this.Count; j++)
							{
								if (this[j].State != LinkState.MOTHBALLED)
								{
									return false;
								}
							}
						}
					}
					else if (link.Start.Station == null || link.End.Station == null)
					{
						return false;
					}
					station = link.End.Station;
				}
			}
			return true;
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00042416 File Offset: 0x00040616
	public bool IsMothballed
	{
		get
		{
			return this.isMothballed;
		}
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06000B1A RID: 2842 RVA: 0x0004241E File Offset: 0x0004061E
	public bool IsWaitingForLocomotive
	{
		get
		{
			return this.isWaitingForLocomotive;
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00042426 File Offset: 0x00040626
	public int TrainCount
	{
		get
		{
			return this.trains.Count;
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00042434 File Offset: 0x00040634
	public int ActiveTrainCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.trains.Count; i++)
			{
				if (this.trains[i].Locomotive.State != RailcarState.MOTHBALLED)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x00042477 File Offset: 0x00040677
	public Train GetTrain(int index)
	{
		return this.trains[index];
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00042488 File Offset: 0x00040688
	public int CarriageCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.trains.Count; i++)
			{
				Train train = this.trains[i];
				for (int j = 1; j < train.RailcarCount; j++)
				{
					if (train.GetRailcar(j).State != RailcarState.MOTHBALLED)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x06000B1F RID: 2847 RVA: 0x000424E0 File Offset: 0x000406E0
	public float Gain
	{
		get
		{
			AudioEnvironment audioEnvironment = this.City.AudioEnvironment;
			if (audioEnvironment != null)
			{
				return audioEnvironment.GetLineGain(this.index);
			}
			return 1f;
		}
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x00042510 File Offset: 0x00040710
	public LineArchive CreateArchive(bool archiveAllLinks = true, bool archiveTrains = true)
	{
		int count = this.trains.Count;
		if (!archiveAllLinks && this.isMothballed)
		{
			return null;
		}
		LineArchive lineArchive = new LineArchive();
		lineArchive.Index = this.Index;
		this.ArchiveLoop(lineArchive);
		for (int i = 0; i < this.links.Count; i++)
		{
			Link link = this.links[i];
			this.ArchiveLink(archiveAllLinks, lineArchive, link);
		}
		if (archiveTrains)
		{
			for (int j = 0; j < this.trains.Count; j++)
			{
				Train train = this.trains[j];
				this.ArchiveTrain(lineArchive, train);
			}
		}
		return lineArchive;
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x000425AC File Offset: 0x000407AC
	private void ArchiveLoop(LineArchive archive)
	{
		if (this.loopingLinkStop != null && this.loopingLinkStop.Link != null)
		{
			archive.LoopingLinkId = this.loopingLinkStop.Link.Id;
			archive.LoopingLinkStopIndex = this.loopingLinkStop.Index;
		}
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x000425EC File Offset: 0x000407EC
	private void ArchiveLink(bool archiveAllLinks, LineArchive archive, Link link)
	{
		if (!archiveAllLinks && link.State != LinkState.ACTIVE)
		{
			return;
		}
		LinkArchive linkArchive = link.CreateArchive();
		if (linkArchive == null)
		{
			return;
		}
		archive.AddLink(linkArchive);
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x00042620 File Offset: 0x00040820
	private void ArchiveTrain(LineArchive archive, Train train)
	{
		if (train.Locomotive.State == RailcarState.PENDING)
		{
			return;
		}
		TrainArchive trainArchive = train.CreateArchive();
		if (trainArchive == null)
		{
			return;
		}
		archive.AddTrain(trainArchive);
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x00042650 File Offset: 0x00040850
	public override string ToString()
	{
		string text = "";
		foreach (Link link in this.links)
		{
			string text2 = text;
			Link link2 = link;
			text = text2 + ((link2 != null) ? link2.ToString() : null) + ", ";
		}
		if (text.Length > 0)
		{
			text = text.Substring(0, text.Length - 2);
		}
		return string.Format("[Line {0}: Links={1}]", this.Index, text);
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x000426EC File Offset: 0x000408EC
	private void UpdateTrack()
	{
		for (int i = 0; i < this.links.Count; i++)
		{
			this.links[i].Update();
		}
		for (int j = 0; j < this.terminators.Length; j++)
		{
			if (this.terminators[j] != null)
			{
				this.terminators[j].Update();
			}
		}
		for (int k = 0; k < this.links.Count; k++)
		{
			this.links[k].LateUpdate();
		}
		for (int l = 0; l < this.terminators.Length; l++)
		{
			if (this.terminators[l] != null)
			{
				this.terminators[l].LateUpdate();
			}
		}
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x0004279C File Offset: 0x0004099C
	public void PurgeMothballedLinks()
	{
		bool flag = false;
		for (int i = 0; i < this.links.Count; i++)
		{
			if (this.links[i].State == LinkState.MOTHBALLED)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		List<Link> list = null;
		for (int j = 0; j < this.trains.Count; j++)
		{
			List<DirectedLink> lineToActiveLink = this.GetLineToActiveLink(this.trains[j], true);
			if (lineToActiveLink != null)
			{
				int k = 2;
				while (k < lineToActiveLink.Count)
				{
					if (lineToActiveLink[k - 1].State == LinkState.MOTHBALLED && lineToActiveLink[k - 1].Link == lineToActiveLink[k].Link && lineToActiveLink[k - 1].PreviousLink.Link == lineToActiveLink[k - 2].Link)
					{
						lineToActiveLink.RemoveRange(k - 1, 2);
					}
					else
					{
						k++;
					}
				}
				if (list == null)
				{
					list = new List<Link>();
				}
				for (k = 0; k < lineToActiveLink.Count; k++)
				{
					if (!list.Contains(lineToActiveLink[k].Link))
					{
						list.Add(lineToActiveLink[k].Link);
					}
				}
			}
		}
		List<Link> list2 = null;
		for (int l = 0; l < this.links.Count; l++)
		{
			Link link = this.links[l];
			if (link.State == LinkState.MOTHBALLED && !link.AreRailcarsOnLink && (list == null || !list.Contains(link)))
			{
				if (list2 == null)
				{
					list2 = new List<Link>();
				}
				list2.Add(link);
			}
		}
		if (list2 != null)
		{
			for (int m = 0; m < list2.Count; m++)
			{
				list2[m].Remove(true);
			}
		}
		List<DirectedLink> list3 = null;
		bool flag2 = false;
		bool flag3 = true;
		while (flag3)
		{
			bool flag4 = false;
			for (int n = 0; n < this.trains.Count; n++)
			{
				List<DirectedLink> lineToActiveLink2 = this.GetLineToActiveLink(this.trains[n], false);
				if (lineToActiveLink2 != null && lineToActiveLink2.Count != 0)
				{
					DirectedLink directedLink = lineToActiveLink2[lineToActiveLink2.Count - 1];
					DirectedLink nextLink = directedLink.NextLink;
					if (nextLink.IsNull || nextLink.State != LinkState.ACTIVE)
					{
						bool flag5 = false;
						bool flag6 = false;
						List<LinkStop> linkStops = directedLink.End.Station.LinkStops;
						for (int num = 0; num < linkStops.Count; num++)
						{
							LinkStop linkStop = linkStops[num];
							if (linkStop.Link.Line == this && linkStop.Link.State == LinkState.ACTIVE && !(linkStop.Link is Terminator))
							{
								flag5 = true;
								if ((directedLink.Direction == LineDirection.FORWARDS && linkStop.Index == 0) || (directedLink.Direction == LineDirection.BACKWARDS && linkStop.Index == 1))
								{
									flag6 = true;
									break;
								}
							}
						}
						if (flag5)
						{
							if (!flag6)
							{
								flag4 = true;
							}
							if (list3 == null)
							{
								list3 = new List<DirectedLink>();
							}
							if (!list3.Contains(directedLink))
							{
								list3.Add(directedLink);
							}
						}
					}
				}
			}
			flag3 = false;
			if (flag4)
			{
				if (flag2)
				{
					global::Metro.Debug.LogWarning("Line.PurgeMothballedLinks attempted two mothballed link reversals. {0}", new object[] { this });
					global::Metro.Debug.Assert(false);
				}
				else
				{
					for (int num2 = 0; num2 < this.links.Count; num2++)
					{
						if (this.links[num2].State == LinkState.MOTHBALLED)
						{
							this.links[num2].Reverse();
						}
					}
					flag2 = true;
					flag3 = true;
					if (list3 != null)
					{
						list3.Clear();
					}
				}
			}
		}
		if (list3 != null)
		{
			this.City.DirtyConnectivity();
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				DirectedLink directedLink2 = list3[num3];
				List<LinkStop> linkStops2 = list3[num3].End.Station.LinkStops;
				for (int num4 = 0; num4 < linkStops2.Count; num4++)
				{
					LinkStop linkStop2 = linkStops2[num4];
					if (linkStop2.Link.Line == this && linkStop2.Link.State == LinkState.ACTIVE && !(linkStop2.Link is Terminator) && ((directedLink2.Direction == LineDirection.FORWARDS && linkStop2.Index == 0) || (directedLink2.Direction == LineDirection.BACKWARDS && linkStop2.Index == 1)))
					{
						LinkConnection linkConnection = new LinkConnection(directedLink2.End, linkStop2);
						if (directedLink2.End.Connection != null)
						{
							directedLink2.End.MothballConnection();
						}
						directedLink2.End.Connection = linkConnection;
						linkStop2.AddInboundConnection(linkConnection);
						break;
					}
				}
			}
		}
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x00042C64 File Offset: 0x00040E64
	public void ScheduleAudioEvents(float latency)
	{
		for (int i = 0; i < this.trains.Count; i++)
		{
			this.trains[i].ScheduleAudioEvents(latency);
		}
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x00042C9C File Offset: 0x00040E9C
	public void ScheduleAudioEvent(LineChangeType type, Station station = null)
	{
		if (!this.City.IsSchedulingAudioEvents)
		{
			return;
		}
		if (this.IsMothballed && this.City.GetLineByIndex(this.Index) != null)
		{
			return;
		}
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateLineEvent(AudioSystem.Instance.DspTime, type, this, station));
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x00042CEF File Offset: 0x00040EEF
	public void ForceAudioEventSchedule(LineChangeType type, Station station = null)
	{
		this.forcedAudioEventType = type;
		this.audioEventStation = station;
	}

	// Token: 0x170002E0 RID: 736
	// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00042D00 File Offset: 0x00040F00
	public bool IsGameVisible
	{
		set
		{
			for (int i = 0; i < this.terminators.Length; i++)
			{
				if (this.terminators[i] != null)
				{
					this.terminators[i].IsVisible = value;
				}
			}
		}
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x00042D38 File Offset: 0x00040F38
	private Train AddTrain(AssetType type, bool tween, float delay = 0f, TrackPosition? position = null, LineDirection direction = LineDirection.FORWARDS, Train existingTrain = null)
	{
		global::Metro.Debug.Assert(type == AssetType.Locomotive || type == AssetType.Shinkansen || type == AssetType.Tram);
		global::Metro.Debug.Assert(existingTrain == null || existingTrain.Definition.Type == type);
		this.isWaitingForLocomotive = false;
		TrackPosition value = new TrackPosition(null, 0f);
		LineDirection lineDirection = LineDirection.FORWARDS;
		if (position != null)
		{
			value = position.Value;
			lineDirection = direction;
		}
		if (value.Track == null)
		{
			Link link3 = null;
			LineDirection lineDirection2 = LineDirection.FORWARDS;
			if (this.IsLooping)
			{
				int num = 0;
				for (int i = 0; i < this.trains.Count; i++)
				{
					num += ((this.trains[i].Direction == LineDirection.FORWARDS) ? 1 : (-1));
				}
				if (num == 0)
				{
					if (this.trains.Count > 0)
					{
						lineDirection2 = ((this.trains[0].Direction == LineDirection.FORWARDS) ? LineDirection.BACKWARDS : LineDirection.FORWARDS);
					}
				}
				else if (num > 0)
				{
					lineDirection2 = LineDirection.BACKWARDS;
				}
			}
			float num2 = -1f;
			Train train = null;
			for (int j = 0; j < this.trains.Count; j++)
			{
				if (!this.trains[j].IsOnMothballedTrack && (!this.IsLooping || this.trains[j].Direction == lineDirection2))
				{
					float distanceToNextTrain = this.trains[j].DistanceToNextTrain;
					if (distanceToNextTrain > num2)
					{
						num2 = distanceToNextTrain;
						train = this.trains[j];
					}
				}
			}
			lineDirection = lineDirection2;
			if (train != null)
			{
				DirectedLink link2 = train.Link;
				float headway = num2 * 0.5f + train.Distance;
				List<DirectedLink> list = new List<DirectedLink>();
				link2.Traverse(list, delegate(DirectedLink link)
				{
					headway -= link.Length;
					if (headway <= 0f)
					{
						headway = link.Length + headway;
						return LinkTraversalResult.Success;
					}
					return LinkTraversalResult.Continue;
				});
				if (list.Count > 0)
				{
					DirectedLink directedLink = list[list.Count - 1];
					lineDirection = directedLink.Direction;
					if (headway < directedLink.Length * 0.5f)
					{
						link3 = directedLink.Link;
					}
					else
					{
						DirectedLink nextLink = directedLink.NextLink;
						if (!nextLink.IsNull)
						{
							link3 = nextLink.Link;
						}
						else
						{
							link3 = directedLink.Link;
							lineDirection = ((directedLink.Direction == LineDirection.FORWARDS) ? LineDirection.BACKWARDS : LineDirection.FORWARDS);
						}
					}
				}
			}
			if (value.Track == null)
			{
				if (this.IsLooping)
				{
					int k = 0;
					while (k < this.trains.Count)
					{
						Train train2 = this.trains[k];
						if (!train2.IsOnMothballedTrack && train2.Direction != lineDirection2)
						{
							if (train2.Distance < train2.Link.Length * 0.5f)
							{
								link3 = train2.Link.Link;
								break;
							}
							link3 = (train2.Link.PreviousLink.IsNull ? train2.Link.Link : train2.Link.PreviousLink.Link);
							break;
						}
						else
						{
							k++;
						}
					}
				}
				if (link3 == null)
				{
					link3 = this.FirstActiveLink;
				}
			}
			if (lineDirection == LineDirection.FORWARDS)
			{
				value.Track = link3.FirstTrack;
				value.TrackDistance = 0f;
			}
			else
			{
				value.Track = link3.LastTrack;
				value.TrackDistance = value.Track.Length;
			}
		}
		if (value.Track == null)
		{
			return null;
		}
		Train train3 = new Train(this.City.NextTrainId, this.City.Definition.TrainDefinition.GetLocomotiveDefinition(type, true));
		train3.Index = this.NextTrainIndex;
		this.trains.Add(train3);
		train3.Start(value, lineDirection, tween, delay, existingTrain);
		this.City.DirtyConnectivity();
		return train3;
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x000430F4 File Offset: 0x000412F4
	public Railcar AddCarriage(bool tween, Train ignoreTrain = null, float delay = 0f, TrackPosition? position = null, Railcar existingAsset = null)
	{
		Train train = null;
		if (existingAsset != null)
		{
			ignoreTrain = existingAsset.Train;
		}
		if (position != null)
		{
			train = this.GetClosestTrain(position.Value, ignoreTrain);
		}
		if (train == null)
		{
			List<Train> list = this.trains;
			for (int i = 0; i < list.Count; i++)
			{
				Train train2 = list[i];
				if (train2 != ignoreTrain && !train2.HasMothballedRailcar)
				{
					if (train == null)
					{
						train = train2;
					}
					else if (train.RailcarCount >= train2.RailcarCount && (train.RailcarCount != train2.RailcarCount || train.FreePeepCapacity >= train2.FreePeepCapacity))
					{
						train = train2;
					}
				}
			}
		}
		if (train != null)
		{
			return train.AddCarriage(tween, delay, existingAsset);
		}
		return null;
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x0004319C File Offset: 0x0004139C
	public void GenerateTerminators()
	{
		if (this.City.Definition.IsUgc && this.City.Definition.CanEditLines != null && !this.City.Definition.CanEditLines[this.Index])
		{
			return;
		}
		if (this.loopingLinkStop == null)
		{
			Link firstActiveLink = this.FirstActiveLink;
			Link lastActiveLink = this.LastActiveLink;
			for (int i = 0; i < 2; i++)
			{
				if (this.terminators[i] != null)
				{
					Link link = ((i == 0) ? firstActiveLink : lastActiveLink);
					if (((i == 0) ? this.terminators[i].NextLink : this.terminators[i].PreviousLink) != link)
					{
						this.RemoveTerminator(this.terminators[i], true);
					}
					else
					{
						Station station = null;
						CardinalDirection cardinalDirection = CardinalDirection.NONE;
						int num = 0;
						if (this.terminators[i].Start.Station != null)
						{
							station = this.terminators[i].Start.Station;
							cardinalDirection = this.terminators[i].Start.Direction;
							num = this.terminators[i].Start.Platform;
						}
						else if (this.terminators[i].End.Station != null)
						{
							station = this.terminators[i].End.Station;
							cardinalDirection = this.terminators[i].End.Direction;
							num = this.terminators[i].End.Platform;
						}
						if (station != null && station.IsLinePresent(cardinalDirection, num))
						{
							this.RemoveTerminator(this.terminators[i], true);
						}
					}
				}
			}
			for (int j = 0; j < 2; j++)
			{
				if (this.terminators[j] == null)
				{
					Link link2 = ((j == 0) ? firstActiveLink : lastActiveLink);
					this.terminators[j] = new Terminator(this, this.City.NextLinkId, this.TerminatorLengthScale);
					LinkStop stop = this.terminators[j].GetStop(1 - j);
					LinkStop stop2 = link2.GetStop(j);
					LinkConnection linkConnection = new LinkConnection(stop, stop2);
					linkConnection.IsContinuous = false;
					stop.Connection = linkConnection;
					stop2.AddInboundConnection(linkConnection);
					stop.Station = stop2.Station;
				}
			}
			return;
		}
		if (this.terminators[0] != null && this.terminators[0].GetStop(1 - this.loopingLinkStop.Index).ConnectedStop == this.loopingLinkStop)
		{
			CardinalDirection direction = this.terminators[0].GetStop(1 - this.loopingLinkStop.Index).Direction;
			if (this.loopingLinkStop.Direction != direction && this.loopingLinkStop.ConnectedStop.Direction != direction)
			{
				if (this.terminators[1] != null)
				{
					this.RemoveTerminator(this.terminators[1], true);
				}
				return;
			}
		}
		for (int k = 0; k < 2; k++)
		{
			if (this.terminators[k] != null)
			{
				this.RemoveTerminator(this.terminators[k], true);
			}
		}
		this.terminators[0] = new Terminator(this, this.City.NextLinkId, this.TerminatorLengthScale);
		LinkStop stop3 = this.terminators[0].GetStop(1 - this.loopingLinkStop.Index);
		LinkStop linkStop = this.loopingLinkStop;
		LinkConnection linkConnection2 = new LinkConnection(stop3, linkStop);
		linkConnection2.IsContinuous = false;
		stop3.Connection = linkConnection2;
		linkStop.AddInboundConnection(linkConnection2);
		stop3.Station = linkStop.Station;
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x000434F4 File Offset: 0x000416F4
	private List<DirectedLink> GetLineToActiveLink(Train train, bool tryReverse = false)
	{
		DirectedLink link2 = train.Link;
		if (link2.IsNull || link2.State != LinkState.MOTHBALLED)
		{
			return null;
		}
		List<DirectedLink>[] array = new List<DirectedLink>[2];
		bool[] isLineConnectionStraight = new bool[2];
		int i;
		DirectedLink.LinkPredicate <>9__0;
		int num;
		for (i = 0; i < 2; i = num)
		{
			array[i] = new List<DirectedLink>();
			List<DirectedLink> list = array[i];
			DirectedLink.LinkPredicate linkPredicate;
			if ((linkPredicate = <>9__0) == null)
			{
				linkPredicate = (<>9__0 = delegate(DirectedLink link)
				{
					bool flag = false;
					Station station = link.End.Station;
					if (station != null)
					{
						int num6 = 0;
						List<LinkStop> linkStops = station.LinkStops;
						for (int k = 0; k < linkStops.Count; k++)
						{
							LinkStop linkStop = linkStops[k];
							if (linkStop.Link.Line == this && !(linkStop.Link is Terminator))
							{
								if (linkStop.Link.State == LinkState.ACTIVE)
								{
									if (linkStop.Index != link.End.Index)
									{
										isLineConnectionStraight[i] = true;
										return LinkTraversalResult.Success;
									}
									flag = true;
								}
								if (linkStop.Link.State == LinkState.DANGLING || linkStop.Link.State == LinkState.PENDING)
								{
									num6++;
								}
							}
						}
						if (num6 == 1)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						return LinkTraversalResult.Continue;
					}
					return LinkTraversalResult.Fallback;
				});
			}
			if (!link2.Traverse(list, linkPredicate))
			{
				array[i] = null;
			}
			if (!tryReverse)
			{
				return array[0];
			}
			link2 = new DirectedLink(link2);
			link2.Reverse();
			num = i + 1;
		}
		if (isLineConnectionStraight[0] != isLineConnectionStraight[1])
		{
			int num2 = (isLineConnectionStraight[0] ? 0 : 1);
			return array[num2];
		}
		float num3 = 0f;
		int num4 = -1;
		for (int l = 0; l < 2; l++)
		{
			if (array[l] != null)
			{
				float num5 = train.Link.Length - train.Distance;
				for (int j = ((l == 0) ? 1 : 0); j > array[l].Count; j++)
				{
					num5 += array[l][j].Length;
				}
				if (num4 == -1 || num5 < num3)
				{
					num4 = l;
					num3 = num5;
				}
			}
		}
		if (num4 == -1)
		{
			return null;
		}
		return array[num4];
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x00043671 File Offset: 0x00041871
	public int MaxLocomotivesPerLine()
	{
		return this.City.GetMaxLocomotivesPerLine(this.Index);
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00043684 File Offset: 0x00041884
	private int NextTrainIndex
	{
		get
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			for (int i = 0; i < this.MaxLocomotivesPerLine(); i++)
			{
				list.Add(i);
				list2.Add(i);
			}
			for (int j = 0; j < this.trains.Count; j++)
			{
				for (int k = 0; k < list.Count; k++)
				{
					if (list[k] == this.trains[j].Index)
					{
						list.RemoveAt(k);
						break;
					}
				}
				if (this.trains[j].Locomotive.State != RailcarState.MOTHBALLED)
				{
					for (int l = 0; l < list2.Count; l++)
					{
						if (list2[l] == this.trains[j].Index)
						{
							list2.RemoveAt(l);
							break;
						}
					}
				}
			}
			if (list.Count > 0)
			{
				return list[0];
			}
			if (list2.Count > 0)
			{
				return list2[0];
			}
			return -1;
		}
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00043788 File Offset: 0x00041988
	public static float LineWidth
	{
		get
		{
			return 12f;
		}
	}

	// Token: 0x04000628 RID: 1576
	private City city;

	// Token: 0x04000629 RID: 1577
	private int index;

	// Token: 0x0400062A RID: 1578
	private int colorIndex = -1;

	// Token: 0x0400062B RID: 1579
	private LinkType type;

	// Token: 0x0400062C RID: 1580
	private List<Link> links = new List<Link>();

	// Token: 0x0400062D RID: 1581
	private LinkStop loopingLinkStop;

	// Token: 0x0400062F RID: 1583
	private Terminator[] terminators = new Terminator[2];

	// Token: 0x04000630 RID: 1584
	private bool isMothballed;

	// Token: 0x04000631 RID: 1585
	private bool isWaitingForLocomotive;

	// Token: 0x04000632 RID: 1586
	private List<Train> trains = new List<Train>();

	// Token: 0x04000633 RID: 1587
	private bool isSelected;

	// Token: 0x04000634 RID: 1588
	private bool isAnimated;

	// Token: 0x04000635 RID: 1589
	private LineChangeType forcedAudioEventType;

	// Token: 0x04000636 RID: 1590
	private Station audioEventStation;

	// Token: 0x04000637 RID: 1591
	private static List<Station> sharedStations = new List<Station>();
}
