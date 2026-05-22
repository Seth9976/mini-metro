using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200015F RID: 351
public class Train
{
	// Token: 0x06000FDD RID: 4061 RVA: 0x0005AC20 File Offset: 0x00058E20
	public Train(int id, LocomotiveDefinition definition)
	{
		this.id = id;
		this.index = -1;
		this.definition = definition;
		this.distance = 0f;
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x0005ACAC File Offset: 0x00058EAC
	public Train(Line line, TrainArchive archive)
	{
		this.id = archive.Id;
		this.index = -1;
		this.definition = line.City.Definition.TrainDefinition.GetLocomotiveDefinition(archive.AssetType, true);
		Link linkById = line.GetLinkById(archive.LinkId);
		if (linkById != null)
		{
			this.link = new DirectedLink(linkById, archive.LinkDirection);
			this.distance = Train.ClampLinkDistance(archive.LinkDistance, this.link.Link);
		}
		else
		{
			this.link = new DirectedLink(line.FirstActiveLink, LineDirection.FORWARDS);
			this.distance = 0f;
		}
		this.link.Link.AddTrain(this);
		this.position = this.link.GetTrackPosition(this.distance).Position;
		for (int i = 0; i < archive.RailcarCount; i++)
		{
			Railcar railcar;
			if (i == 0)
			{
				this.locomotive = new Locomotive(this, archive.GetRailcar(0));
				railcar = this.locomotive;
			}
			else
			{
				railcar = new Railcar(this, archive.GetRailcar(i));
			}
			this.AddRailcar(railcar, false, 0f);
		}
		if (this.locomotive != null)
		{
			this.locomotive.Speed = archive.Speed;
		}
		this.pendingDeletion = archive.PendingDeletion;
		if (this.pendingDeletion)
		{
			this.MothballTrain();
		}
		this.UpdateColor(0.45f);
		if (this.locomotive.Speed > 0f)
		{
			this.atStop = false;
			return;
		}
		if (this.distance <= 0f)
		{
			this.atStop = true;
			this.nextStop = this.link.Start;
			this.embarkationStatus = Train.EmbarkationStatus.DISEMBARKING;
			return;
		}
		if (this.distance >= this.link.Length)
		{
			this.atStop = true;
			this.nextStop = this.link.End;
			this.embarkationStatus = Train.EmbarkationStatus.DISEMBARKING;
			return;
		}
		this.atStop = false;
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x0005AEE4 File Offset: 0x000590E4
	public void Start(TrackPosition trackPosition, LineDirection direction, bool tween, float delay = 0f, Train existingTrain = null)
	{
		if (this.locomotive != null)
		{
			return;
		}
		this.link = new DirectedLink(trackPosition.Link, direction);
		this.link.Link.AddTrain(this);
		if (trackPosition.LinkDistance == 0f && trackPosition.Link.Start.Station.IsGhost)
		{
			trackPosition.Track = trackPosition.Link.LastTrack;
			trackPosition.TrackDistance = trackPosition.Track.Length;
		}
		else if (Mathf.Approximately(trackPosition.LinkDistance, trackPosition.Link.Length) && trackPosition.Link.End.Station.IsGhost)
		{
			trackPosition.Track = trackPosition.Link.FirstTrack;
			trackPosition.TrackDistance = 0f;
		}
		this.distance = Train.ClampLinkDistance((direction == LineDirection.FORWARDS) ? trackPosition.LinkDistance : (this.link.Length - trackPosition.LinkDistance), this.link.Link);
		this.position = trackPosition.Position;
		this.atStop = true;
		this.embarkationStatus = Train.EmbarkationStatus.EMBARKING;
		this.lastPeepPulseScheduled = this.LastPeepPulse;
		this.nextStop = this.link.Start;
		this.locomotive = new Locomotive(this, this.City.NextRailcarId);
		this.AddRailcar(this.locomotive, tween, delay);
		if (existingTrain != null)
		{
			existingTrain.Locomotive.LinkedRailcar = this.locomotive;
			this.locomotive.State = RailcarState.PENDING;
			this.locomotive.LinkedRailcar = existingTrain.Locomotive;
			for (int i = 1; i < existingTrain.RailcarCount; i++)
			{
				Railcar railcar = existingTrain.GetRailcar(i);
				if (railcar.LinkedRailcar == null)
				{
					this.AddCarriage(tween, delay + 0.2f * (float)i, railcar).State = RailcarState.PENDING;
				}
			}
		}
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x0005B0C0 File Offset: 0x000592C0
	public void Release(bool tween = true)
	{
		for (int i = 0; i < this.railcars.Count; i++)
		{
			this.railcars[i].Release(tween, 0f);
		}
		this.railcars.Clear();
		this.locomotive = null;
		this.CancelAllReservations();
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x0005B114 File Offset: 0x00059314
	public bool ConsumeAssets(bool snap)
	{
		Game game = this.Line.City.Game;
		if (game == null)
		{
			return true;
		}
		AssetDatabase assetDatabase = game.AssetDatabase;
		bool flag = assetDatabase.ConsumeAsset(this.locomotive.AssetType, snap);
		for (int i = 1; i < this.railcars.Count; i++)
		{
			flag = assetDatabase.ConsumeAsset(AssetType.Carriage, snap) && flag;
		}
		return flag;
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x0005B174 File Offset: 0x00059374
	public void UpdateLogic(TimeInterval time)
	{
		if (this.locomotive == null)
		{
			return;
		}
		if (this.recalibrateDistance)
		{
			this.RecalibrateDistance();
			this.recalibrateDistance = false;
		}
		if (this.locomotive.State == RailcarState.PENDING)
		{
			return;
		}
		TrackPosition trackPosition = this.link.GetTrackPosition(this.distance);
		if (!this.atStop)
		{
			this.nextStopOnLink = ((this.link.Direction == LineDirection.FORWARDS) ? trackPosition.GetNextStop(out this.distanceToNextStopOnLink) : trackPosition.GetPreviousStop(out this.distanceToNextStopOnLink));
			if (this.nextStopOnLink != null && this.nextStopOnLink != this.lastCheckedStop && this.locomotive.StoppingDistance >= this.distanceToNextStopOnLink)
			{
				bool flag = false;
				this.areDoorsOpening = false;
				Station station = ((this.nextStopOnLink == null) ? null : this.nextStopOnLink.Station);
				Station nextStation = this.NextStation;
				if (this.Line.IsMothballed || this.nextStopOnLink.Connection == null || !this.nextStopOnLink.Connection.IsContinuous || this.HasMothballedRailcar)
				{
					flag = true;
				}
				else if (station != null && nextStation != null && !station.IsGhost)
				{
					flag = this.WillAnyPeepsTransferAtStation(station, nextStation);
					this.areDoorsOpening = flag;
				}
				if (flag && !this.areDoorsOpening)
				{
					this.areDoorsOpening = this.WillAnyPeepsTransferAtStation(station, nextStation);
				}
				if (flag)
				{
					this.nextStop = this.nextStopOnLink;
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.TrainStopping, this.locomotive, this.nextStop.Station, this.areDoorsOpening));
				}
				this.lastCheckedStop = this.nextStopOnLink;
			}
			if (this.nextStop == null)
			{
				this.distanceToNextStopOnLink = -1f;
			}
		}
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x0005B322 File Offset: 0x00059522
	public void ResumeAudio()
	{
		if (!this.atStop)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.TrainDeparts, this.locomotive, null, false));
		}
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x0005B350 File Offset: 0x00059550
	public bool UpdatePosition(TimeInterval time)
	{
		if (this.locomotive == null)
		{
			return true;
		}
		TrackPosition trackPosition = this.link.GetTrackPosition(this.distance);
		if (this.locomotive.State != RailcarState.PENDING)
		{
			if (!this.atStop)
			{
				float num = this.Definition.Speed;
				float num2 = this.Definition.Speed * 0.4f;
				if (!this.Line.IsPositionOnCrossing(trackPosition))
				{
					float brakingDistance = this.locomotive.GetBrakingDistance(num2);
					if (brakingDistance > 0f)
					{
						TrackPosition trackPosition2 = this.Link.GetTrackPosition(this.distance + brakingDistance);
						if (this.Line.IsPositionOnCrossing(trackPosition2))
						{
							num = num2;
						}
					}
				}
				else
				{
					num = num2;
				}
				this.locomotive.UpdateSpeed(time, num, this.distanceToNextStopOnLink);
				this.distance += this.locomotive.Speed * time.ScaledDelta;
				if (this.nextStop != null)
				{
					trackPosition = this.link.GetTrackPosition(this.distance);
					this.nextStopOnLink = ((this.link.Direction == LineDirection.FORWARDS) ? trackPosition.GetNextStop(out this.distanceToNextStopOnLink) : trackPosition.GetPreviousStop(out this.distanceToNextStopOnLink));
					if (this.nextStopOnLink != this.nextStop)
					{
						this.locomotive.Stop();
						this.atStop = true;
						for (int i = 0; i < this.railcars.Count; i++)
						{
							this.railcars[i].RecordDistance(this.link.Length);
						}
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.TrainArrives, this.locomotive, this.nextStop.Station, this.areDoorsOpening));
						this.embarkationStatus = Train.EmbarkationStatus.DISEMBARKING;
						this.stopTime = this.City.Clock.Time;
						this.hadReservations = false;
						this.lastPeepPulseScheduled = this.LastPeepPulse;
						if (this.distance > this.link.Length)
						{
							this.distance = this.link.Length;
						}
					}
				}
				if (!this.atStop)
				{
					while (this.distance > this.link.Length)
					{
						this.distance -= this.link.Length;
						DirectedLink nextLink = this.link.NextLink;
						if (nextLink.IsNull || nextLink.End.Station == null)
						{
							this.link.Reverse();
						}
						else
						{
							DirectedTrack nextTrack = this.link.LastTrack.NextTrack;
							DirectedTrack directedTrack = nextLink.FirstTrack;
							while (directedTrack.Track != nextTrack.Track)
							{
								this.distance += directedTrack.Length;
								directedTrack = directedTrack.NextTrack;
							}
							this.link.Link.RemoveTrain(this);
							nextLink.Link.AddTrain(this);
							this.link = nextLink;
						}
						if (this.lastVisitedStation != this.link.Start.Station)
						{
							this.lastVisitedStation = this.link.Start.Station;
							for (int j = 0; j < this.railcars.Count; j++)
							{
								this.railcars[j].VisitStation(this.lastVisitedStation);
							}
						}
						if (this.link.State == LinkState.MOTHBALLED)
						{
							this.Line.City.DirtyConnectivity();
						}
					}
				}
			}
			if (this.atStop)
			{
				Station currentStation = this.CurrentStation;
				int k;
				for (k = 0; k < this.railcars.Count; k++)
				{
					Railcar railcar = this.railcars[k];
					int l = 0;
					while (l < railcar.PeepCount)
					{
						Peep peep = railcar.GetPeep(l);
						if (peep.IsDisembarking && peep.DisembarkTime <= this.City.Clock.Time)
						{
							railcar.RemovePeep(peep);
							currentStation.AddPeep(peep);
							peep.ScheduleDisembark(null, -1f);
						}
						else
						{
							l++;
						}
					}
				}
				if (currentStation != null)
				{
					int m = 0;
					while (m < currentStation.PeepCount)
					{
						Peep peep2 = currentStation.GetPeep(m);
						if (peep2.IsEmbarking && peep2.EmbarkingToTrain == this && peep2.EmbarkTime <= this.City.Clock.Time)
						{
							if (currentStation.AreEmbarksAllowed)
							{
								currentStation.EmbarkPeep(peep2);
							}
							peep2.CancelReservation();
							peep2.ScheduleEmbark(null, -1f);
						}
						else
						{
							m++;
						}
					}
				}
				k = 0;
				while (k < this.railcars.Count)
				{
					Railcar railcar2 = this.railcars[k];
					if (railcar2.IsReleaseScheduled && railcar2.ReleaseTime <= this.City.Clock.Time)
					{
						this.railcars[k].Release(true, 0f);
						this.railcars.RemoveAt(k);
					}
					else
					{
						k++;
					}
				}
				if (this.embarkationStatus == Train.EmbarkationStatus.NONE)
				{
					if (this.releaseTime >= 0f && this.releaseTime <= this.City.Clock.Time)
					{
						return false;
					}
					if (this.departTime >= 0f && this.departTime <= this.City.Clock.Time)
					{
						this.departTime = -1f;
						this.atStop = false;
						this.nextStop = null;
						if (this.reservations.Count > 0)
						{
							this.CancelAllReservations();
						}
						for (int n = 0; n < this.NumPeeps(); n++)
						{
							Peep peep3 = this.GetPeep(n);
							if (peep3.IsDisembarking)
							{
								peep3.ScheduleDisembark(null, -1f);
							}
						}
						for (int num3 = 0; num3 < currentStation.PeepCount; num3++)
						{
							Peep peep4 = currentStation.GetPeep(num3);
							if (peep4.IsEmbarking && peep4.EmbarkingToTrain == this)
							{
								peep4.ScheduleEmbark(null, -1f);
							}
						}
						for (int num4 = 0; num4 < this.RailcarCount; num4++)
						{
							this.GetRailcar(num4).ClearSchedule();
						}
					}
				}
			}
		}
		else if (this.Line.IsMothballed)
		{
			return false;
		}
		this.UpdateCarriagePositions();
		trackPosition = this.link.GetTrackPosition(this.distance);
		this.position = trackPosition.Position;
		this.isOnWeld = trackPosition.Track.IsWeld;
		for (int num5 = 0; num5 < this.railcars.Count; num5++)
		{
			this.railcars[num5].Update(time);
		}
		return true;
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x0005B9EC File Offset: 0x00059BEC
	public void ScheduleAudioEvents(float latency)
	{
		if (this.locomotive.State == RailcarState.PENDING)
		{
			return;
		}
		if (this.embarkationStatus == Train.EmbarkationStatus.NONE)
		{
			return;
		}
		int latentPeepPulse = this.City.GetLatentPeepPulse(latency);
		if (latentPeepPulse == this.lastPeepPulseScheduled)
		{
			return;
		}
		this.lastPeepPulseScheduled = latentPeepPulse;
		Station currentStation = this.CurrentStation;
		Station nextStation = this.NextStation;
		if (currentStation == null || nextStation == null)
		{
			return;
		}
		bool flag = true;
		bool flag2 = currentStation.IsInterchange || this.City.Definition.IsEmbarkingQuick;
		bool doCarriagesEmbarkInParallel = this.City.DoCarriagesEmbarkInParallel;
		if (this.embarkationStatus == Train.EmbarkationStatus.DISEMBARKING)
		{
			bool flag3 = true;
			bool flag4 = true;
			for (int i = 0; i < this.railcars.Count; i++)
			{
				Railcar railcar = this.railcars[i];
				List<Peep> list;
				if (this.Line.IsMothballed || railcar.State == RailcarState.MOTHBALLED)
				{
					list = railcar.Peeps;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j].IsDisembarking)
						{
							list.RemoveAt(j);
						}
					}
				}
				else
				{
					list = railcar.GetPeepsNotGoingToStationOnTrain(currentStation, nextStation, this, flag2 ? (-1) : 1);
				}
				do
				{
					Peep peep = null;
					if (list.Count > 0)
					{
						for (int k = 0; k < list.Count; k++)
						{
							if (list[k].HasReservation)
							{
								peep = list[k];
								list.RemoveAt(k);
								break;
							}
						}
						if (peep == null)
						{
							peep = list.Pop<Peep>();
						}
					}
					if (peep == null)
					{
						break;
					}
					bool flag5 = peep.Type != currentStation.Type;
					float num = this.City.SyncTimeWithAudio(latentPeepPulse, AudioPulseType.Peep, AudioEventType.PeepArrives, peep.Type, flag5);
					peep.ScheduleDisembark(railcar, num);
					flag = false;
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreatePassengerEvent(AudioSystem.Instance.DspTime, AudioEventType.PeepArrives, this.City, peep, currentStation, railcar, this.Line, flag5));
					flag3 = flag2 || doCarriagesEmbarkInParallel;
					flag4 = flag2;
				}
				while (flag2);
				if (!flag3)
				{
					break;
				}
			}
			if (flag4)
			{
				this.embarkationStatus = Train.EmbarkationStatus.EMBARKING;
			}
		}
		if (this.embarkationStatus == Train.EmbarkationStatus.EMBARKING && flag)
		{
			if (this.railcars.Count > 1)
			{
				Railcar railcar2 = this.GetRailcar(this.railcars.Count - 1);
				if (railcar2.State == RailcarState.MOTHBALLED && railcar2.LinkedRailcar != null && !railcar2.IsReleaseScheduled)
				{
					if (railcar2.ScheduledPeepCount == 0)
					{
						float num2 = this.City.SyncTimeWithAudio(latentPeepPulse, AudioPulseType.Peep, AudioEventType.RailcarDisappears, StationType.NONE, false);
						railcar2.ScheduleRelease(num2);
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarDisappears, railcar2, null, false));
						return;
					}
					this.embarkationStatus = Train.EmbarkationStatus.DISEMBARKING;
					return;
				}
			}
			if (this.Line.IsMothballed || (this.locomotive.State == RailcarState.MOTHBALLED && (this.locomotive.LinkedRailcar != null || this.pendingDeletion)))
			{
				if (this.PeepCount == 0)
				{
					this.embarkationStatus = Train.EmbarkationStatus.NONE;
					this.releaseTime = this.City.SyncTimeWithAudio(latentPeepPulse, AudioPulseType.Peep, AudioEventType.RailcarDisappears, StationType.NONE, false);
					if (!this.Line.IsMothballed && this.locomotive != null)
					{
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarDisappears, this.locomotive, null, false));
						return;
					}
				}
				else
				{
					this.embarkationStatus = Train.EmbarkationStatus.DISEMBARKING;
				}
				return;
			}
		}
		if (this.locomotive.State != RailcarState.ACTIVE)
		{
			return;
		}
		if (this.embarkationStatus == Train.EmbarkationStatus.EMBARKING && (flag || flag2) && currentStation.AreEmbarksAllowed)
		{
			int num3 = 1;
			if (flag2)
			{
				num3 = -1;
			}
			else if (doCarriagesEmbarkInParallel)
			{
				num3 = this.railcars.Count;
			}
			List<Peep> list2 = currentStation.GetPeepsGoingToStationOnTrain(currentStation, nextStation, this, num3);
			if (list2.Count == 0 && this.reservations.Count > 0)
			{
				while (this.reservations.Count > 0)
				{
					this.reservations[this.reservations.Count - 1].CancelReservation();
				}
				this.hadReservations = true;
				list2 = currentStation.GetPeepsGoingToStationOnTrain(currentStation, nextStation, this, num3);
			}
			if (list2.Count > 0)
			{
				while (list2.Count > 0)
				{
					int count = list2.Count;
					Train.orderedRailcars.Clear();
					for (int l = 0; l < this.railcars.Count; l++)
					{
						Train.orderedRailcars.Add(this.railcars[l]);
					}
					Train.orderedRailcars.Sort(new Comparison<Railcar>(this.RailcarSortDelegate));
					for (int m = 0; m < Train.orderedRailcars.Count; m++)
					{
						Railcar railcar3 = Train.orderedRailcars[m];
						if (railcar3.ScheduledFreePeepCapacity > 0 && railcar3.State == RailcarState.ACTIVE)
						{
							flag = false;
							Peep peep2 = list2[0];
							list2.RemoveAt(0);
							float num4 = this.City.SyncTimeWithAudio(latentPeepPulse, AudioPulseType.Peep, AudioEventType.PeepEmbarks, peep2.Type, false);
							peep2.ScheduleEmbark(railcar3, num4);
							AudioSystem.Instance.ScheduleEvent(AudioEvent.CreatePassengerEvent(AudioSystem.Instance.DspTime, AudioEventType.PeepEmbarks, this.City, peep2, currentStation, railcar3, this.Line, peep2.VisitedStationsCount > 1));
							if ((!flag2 && !doCarriagesEmbarkInParallel) || list2.Count == 0)
							{
								break;
							}
						}
					}
					if (list2.Count == count || !flag2)
					{
						break;
					}
				}
			}
		}
		if (flag)
		{
			DirectedLink nextLink = this.link.NextLink;
			if (nextLink.IsNull)
			{
				nextLink = new DirectedLink(this.link);
				nextLink.Reverse();
			}
			if ((this.distance == 0f || this.distance == this.link.Length) && nextLink.State == LinkState.ACTIVE && this.Line.TrainCount > 1)
			{
				float num5 = this.Line.Length / (float)this.Line.TrainCount;
				if (this.DistanceToNextTrain < num5 * 0.8f)
				{
					flag = false;
				}
			}
			if (this.hadReservations && this.FreePeepCapacity > 0 && this.City.Clock.Time - this.stopTime < 1.25f)
			{
				flag = false;
			}
		}
		if (flag)
		{
			this.departTime = this.City.SyncTimeWithAudio(latentPeepPulse, AudioPulseType.Peep, AudioEventType.TrainDeparts, currentStation.Type, false);
			float num6 = 0f;
			for (int n = 0; n < this.NumPeeps(); n++)
			{
				Peep peep3 = this.GetPeep(n);
				if (peep3.IsDisembarking)
				{
					num6 = Math.Max(num6, peep3.DisembarkTime);
				}
			}
			for (int num7 = 0; num7 < currentStation.PeepCount; num7++)
			{
				Peep peep4 = currentStation.GetPeep(num7);
				if (peep4.IsEmbarking && peep4.EmbarkingToTrain == this)
				{
					num6 = Math.Max(num6, peep4.EmbarkTime);
				}
			}
			if (this.departTime > num6)
			{
				this.embarkationStatus = Train.EmbarkationStatus.NONE;
				this.lastVisitedStation = currentStation;
				for (int num8 = 0; num8 < this.railcars.Count; num8++)
				{
					this.railcars[num8].VisitStation(this.lastVisitedStation);
				}
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.TrainDeparts, this.locomotive, currentStation, false));
			}
		}
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x0005C130 File Offset: 0x0005A330
	private int RailcarSortDelegate(Railcar x, Railcar y)
	{
		int num = y.ScheduledFreePeepCapacity - x.ScheduledFreePeepCapacity;
		if (num == 0)
		{
			return this.railcars.IndexOf(x) - this.railcars.IndexOf(y);
		}
		return num;
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x0005C16C File Offset: 0x0005A36C
	public Railcar AddCarriage(bool tween, float tweenInDelay = 0f, Railcar existingAsset = null)
	{
		Railcar railcar = new Railcar(this, this.City.NextRailcarId);
		this.AddRailcar(railcar, tween, tweenInDelay);
		if (existingAsset != null)
		{
			railcar.State = RailcarState.PENDING;
			railcar.LinkedRailcar = existingAsset;
			existingAsset.LinkedRailcar = railcar;
		}
		return railcar;
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x0005C1B0 File Offset: 0x0005A3B0
	public void AddRailcar(Railcar railcar, bool tween, float tweenInDelay = 0f)
	{
		if (this.Locomotive.State == RailcarState.PENDING)
		{
			railcar.State = RailcarState.PENDING;
		}
		else
		{
			railcar.Color = this.Color;
		}
		this.railcars.Add(railcar);
		if (tween && tweenInDelay >= 0f)
		{
			railcar.ScaleIn(0.65f, tweenInDelay);
		}
		this.UpdateCarriagePositions();
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x0005C20C File Offset: 0x0005A40C
	public float GetDistance(TrackPosition position)
	{
		float num = -1f;
		for (int i = 0; i < this.railcars.Count; i++)
		{
			float sqrMagnitude = (position.Position - this.railcars[i].GetPosition()).sqrMagnitude;
			if (num == -1f || num > sqrMagnitude)
			{
				num = sqrMagnitude;
			}
		}
		return num;
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x0005C26A File Offset: 0x0005A46A
	public void HandleThemeChanged()
	{
		this.UpdateColor(Constants.THEME_TWEEN_DURATION);
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x0005C277 File Offset: 0x0005A477
	public void HandleLinkReversed()
	{
		this.link.Reverse();
		this.distance = Train.ClampLinkDistance(this.link.Length - this.distance, this.link.Link);
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x0005C2AC File Offset: 0x0005A4AC
	public void HandleLinkTracksChanged()
	{
		this.recalibrateDistance = true;
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x0005C2B8 File Offset: 0x0005A4B8
	public void UpdateConnectionEstimates()
	{
		if (Time.frameCount != this.lastConnectionEstimationFrame)
		{
			AStarConnection connection = this.link.Start.Station.GetConnection(this.link.Link, this);
			float num = 0f;
			AStarConnection astarConnection;
			if (this.distance == 0f && this.embarkationStatus == Train.EmbarkationStatus.EMBARKING)
			{
				astarConnection = connection;
			}
			else
			{
				num = this.TimeToCoverDistance(this.link.Length - this.distance);
				if (connection != null)
				{
					astarConnection = connection.NextConnection;
				}
				else
				{
					astarConnection = this.link.End.Station.GetConnection(this.link.NextLink.Link, this);
				}
			}
			int num2 = 0;
			AStarConnection astarConnection2 = null;
			int num3 = 0;
			float num4 = 0f;
			while (astarConnection != null && astarConnection2 != astarConnection)
			{
				if (astarConnection2 == null && astarConnection.Link.State == LinkState.ACTIVE)
				{
					astarConnection2 = astarConnection;
				}
				float num5 = this.EstimatedTimeAtStation(astarConnection.Start, num2);
				float num6 = astarConnection.Link.Length / this.Definition.Speed;
				astarConnection.SetEstimate(num2, num, num5, num6);
				num += num5;
				num += num6;
				astarConnection = astarConnection.NextConnection;
				num2++;
				if (astarConnection2 != null)
				{
					num3++;
					num4 += num6;
				}
			}
			this.lastConnectionEstimationFrame = Time.frameCount;
			if (num4 > 0f)
			{
				this.estimatedCycleTime = num4 + (float)num3 * Constants.PATH_STATION_LOADING_COST;
				this.estimatedCycleStationCount = num3;
				return;
			}
			this.estimatedCycleTime = -1f;
			this.estimatedCycleStationCount = -1;
		}
	}

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0005C432 File Offset: 0x0005A632
	public float EstimatedCycleTime
	{
		get
		{
			return this.estimatedCycleTime;
		}
	}

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0005C43A File Offset: 0x0005A63A
	public int EstimatedCycleStationCount
	{
		get
		{
			return this.estimatedCycleStationCount;
		}
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x0005C444 File Offset: 0x0005A644
	public float EstimatedTimeAtStation(Station station, int stationCount)
	{
		float num = Constants.PATH_STATION_LOADING_COST;
		if (stationCount <= 2)
		{
			int num2 = station.PeepCount + this.PeepCount;
			if (num2 == 0)
			{
				num = 0f;
			}
			else if (num2 == 1)
			{
				num *= 0.25f;
			}
			else if (num2 <= 3)
			{
				num *= 0.5f;
			}
		}
		return num;
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x0005C490 File Offset: 0x0005A690
	private float TimeToCoverDistance(float distance)
	{
		float num = 0f;
		float speed = this.Locomotive.Speed;
		float acceleration = this.Definition.Acceleration;
		float num2 = this.Definition.Speed;
		distance = Mathf.Max(0f, distance);
		if (speed < num2)
		{
			float num3 = (num2 - speed) / acceleration;
			float num4 = speed * num3 + 0.5f * acceleration * num3 * num3;
			if (num4 > distance)
			{
				num2 = Mathf.Sqrt(speed * speed + 2f * acceleration * distance);
				return (num2 - speed) / acceleration;
			}
			num += num3;
			distance -= num4;
		}
		return num + distance / num2;
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x0005C524 File Offset: 0x0005A724
	public int NumPeeps()
	{
		int num = 0;
		for (int i = 0; i < this.railcars.Count; i++)
		{
			num += this.railcars[i].PeepCount;
		}
		return num;
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0005C560 File Offset: 0x0005A760
	public int NumPeepsOfType(StationType type)
	{
		int num = 0;
		for (int i = 0; i < this.railcars.Count; i++)
		{
			num += this.railcars[i].NumPeepsOfType(type);
		}
		return num;
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x0005C59C File Offset: 0x0005A79C
	public bool ContainsPeep(Peep peep)
	{
		for (int i = 0; i < this.railcars.Count; i++)
		{
			if (this.railcars[i].ContainsPeep(peep))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x1700047F RID: 1151
	// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0005C5D6 File Offset: 0x0005A7D6
	public LocomotiveDefinition Definition
	{
		get
		{
			return this.definition;
		}
	}

	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x0005C5DE File Offset: 0x0005A7DE
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0005C5E6 File Offset: 0x0005A7E6
	// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0005C5EE File Offset: 0x0005A7EE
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

	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0005C5F7 File Offset: 0x0005A7F7
	// (set) Token: 0x06000FFA RID: 4090 RVA: 0x0005C5FF File Offset: 0x0005A7FF
	public float Distance
	{
		get
		{
			return this.distance;
		}
		set
		{
			if (this.distance != value)
			{
				this.distance = value;
				this.UpdateCarriagePositions();
			}
		}
	}

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0005C617 File Offset: 0x0005A817
	public DirectedLink Link
	{
		get
		{
			return this.link;
		}
	}

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x06000FFC RID: 4092 RVA: 0x0005C620 File Offset: 0x0005A820
	public Link RearLink
	{
		get
		{
			for (int i = this.railcars.Count - 1; i > 0; i--)
			{
				if (this.railcars[i].RearLink != null)
				{
					return this.railcars[i].RearLink;
				}
			}
			return this.link.Link;
		}
	}

	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0005C675 File Offset: 0x0005A875
	public LineDirection Direction
	{
		get
		{
			return this.link.Direction;
		}
	}

	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0005C682 File Offset: 0x0005A882
	public Line Line
	{
		get
		{
			return this.link.Line;
		}
	}

	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0005C68F File Offset: 0x0005A88F
	public City City
	{
		get
		{
			return this.Line.City;
		}
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x0005C69C File Offset: 0x0005A89C
	public void UpdateColor(float duration = 0.45f)
	{
		for (int i = 0; i < this.railcars.Count; i++)
		{
			Railcar railcar = this.railcars[i];
			railcar.TweenToColor(this.Color, duration);
			List<Peep> peeps = railcar.Peeps;
			for (int j = 0; j < peeps.Count; j++)
			{
				peeps[j].Color = this.PeepColor;
			}
		}
	}

	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x06001001 RID: 4097 RVA: 0x0005C702 File Offset: 0x0005A902
	public Color32 Color
	{
		get
		{
			if (this.pendingDeletion)
			{
				return this.link.Line.MothballedColor;
			}
			return this.link.Line.Color;
		}
	}

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x06001002 RID: 4098 RVA: 0x0005C72D File Offset: 0x0005A92D
	public Color32 PeepColor
	{
		get
		{
			return this.link.Link.PeepColor;
		}
	}

	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x06001003 RID: 4099 RVA: 0x0005C740 File Offset: 0x0005A940
	public int PeepCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.railcars.Count; i++)
			{
				num += this.railcars[i].PeepCount;
			}
			return num;
		}
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x0005C77C File Offset: 0x0005A97C
	public Peep GetPeep(int peepIndex)
	{
		for (int i = 0; i < this.railcars.Count; i++)
		{
			if (peepIndex < this.railcars[i].PeepCount)
			{
				return this.railcars[i].GetPeep(peepIndex);
			}
			peepIndex -= this.railcars[i].PeepCount;
		}
		return null;
	}

	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x06001005 RID: 4101 RVA: 0x0005C7DC File Offset: 0x0005A9DC
	public Vector2 FrontPosition
	{
		get
		{
			Vector2 vector = new Vector2(0f, 25f);
			float num = this.railcars[0].rotation * 0.017453292f * -1f;
			float num2 = vector.x * Mathf.Cos(num) - vector.y * Mathf.Sin(num);
			float num3 = vector.x * Mathf.Sin(num) + vector.y * Mathf.Cos(num);
			return this.position + new Vector2(num2, num3);
		}
	}

	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x06001006 RID: 4102 RVA: 0x0005C862 File Offset: 0x0005AA62
	public Locomotive Locomotive
	{
		get
		{
			return this.locomotive;
		}
	}

	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x06001007 RID: 4103 RVA: 0x0005C86A File Offset: 0x0005AA6A
	public int RailcarCount
	{
		get
		{
			return this.railcars.Count;
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0005C877 File Offset: 0x0005AA77
	public Railcar GetRailcar(int index)
	{
		return this.railcars[index];
	}

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x06001009 RID: 4105 RVA: 0x0005C888 File Offset: 0x0005AA88
	public bool HasMothballedRailcar
	{
		get
		{
			for (int i = 0; i < this.railcars.Count; i++)
			{
				if (this.railcars[i].State == RailcarState.MOTHBALLED)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x0600100A RID: 4106 RVA: 0x0005C8C4 File Offset: 0x0005AAC4
	public int FreePeepCapacity
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.railcars.Count; i++)
			{
				num += this.railcars[i].FreePeepCapacity;
			}
			return num;
		}
	}

	// Token: 0x17000490 RID: 1168
	// (get) Token: 0x0600100B RID: 4107 RVA: 0x0005C900 File Offset: 0x0005AB00
	public int ScheduledFreePeepCapacity
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.railcars.Count; i++)
			{
				num += this.railcars[i].ScheduledFreePeepCapacity;
			}
			return num;
		}
	}

	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x0600100C RID: 4108 RVA: 0x0005C93C File Offset: 0x0005AB3C
	public int NumDisembarkingPassengersAtNextStation
	{
		get
		{
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			if (this.atStop)
			{
				num3 = 0;
			}
			for (int i = 0; i < this.NumPeeps(); i++)
			{
				AStarSearchResult currentPath = this.GetPeep(i).CurrentPath;
				if (currentPath.StationsUntilDisembarkCount >= num2 && currentPath.StationsUntilDisembarkCount <= num3)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x0005C991 File Offset: 0x0005AB91
	public void MothballTrain()
	{
		this.GetRailcar(0).State = RailcarState.MOTHBALLED;
		this.pendingDeletion = true;
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x0005C9A7 File Offset: 0x0005ABA7
	public void MakeReservation(Peep peep)
	{
		this.reservations.Add(peep);
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x0005C9B5 File Offset: 0x0005ABB5
	public void CancelReservation(Peep peep)
	{
		this.reservations.Remove(peep);
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x0005C9C4 File Offset: 0x0005ABC4
	public void CancelAllReservations()
	{
		while (this.reservations.Count > 0)
		{
			if (this.reservations[0].HasReservationOnTrain(this))
			{
				this.reservations[0].CancelReservation();
			}
			else
			{
				this.reservations.RemoveAt(0);
			}
		}
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x0005CA14 File Offset: 0x0005AC14
	public int NumReservations(Peep peep = null)
	{
		int num = this.reservations.Count;
		if (num > 0 && peep != null && this.reservations.IndexOf(peep) >= 0)
		{
			num--;
		}
		return num;
	}

	// Token: 0x17000492 RID: 1170
	// (get) Token: 0x06001012 RID: 4114 RVA: 0x0005CA48 File Offset: 0x0005AC48
	public Station Stop
	{
		get
		{
			if (!this.atStop)
			{
				return null;
			}
			if (this.nextStop != null)
			{
				return this.nextStop.Station;
			}
			return null;
		}
	}

	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x06001013 RID: 4115 RVA: 0x0005CA69 File Offset: 0x0005AC69
	public bool IsOnMothballedTrack
	{
		get
		{
			return !this.link.IsNull && this.link.State == LinkState.MOTHBALLED;
		}
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x0005CA88 File Offset: 0x0005AC88
	public override string ToString()
	{
		string text = "";
		for (int i = 0; i < this.railcars.Count; i++)
		{
			if (i > 0)
			{
				text += ", ";
			}
			text += this.railcars[i].Id.ToString();
		}
		return string.Format("[Train: Id={0}, Locomotive={1}, Railcars=({2})]", this.Id, (this.Locomotive == null) ? (-1) : this.Locomotive.Id, text);
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x0005CB14 File Offset: 0x0005AD14
	private LinkTraversalResult DistanceTraversalDelegate(DirectedLink link)
	{
		this.distanceTraversalDistanceToTrain += link.Length - this.distanceTraversalLinkOffset;
		for (int i = 0; i < this.Line.TrainCount; i++)
		{
			Train train = this.Line.GetTrain(i);
			if (train != this && train.locomotive.State == RailcarState.ACTIVE && train.Link.Equals(link) && (!this.Link.Equals(link) || this.distanceTraversalLinkOffset < train.Distance))
			{
				this.distanceTraversalDistanceToTrain -= link.Length - train.Distance;
				this.distanceTraversalFoundTrain = true;
				return LinkTraversalResult.Success;
			}
		}
		this.distanceTraversalLinkOffset = 0f;
		return LinkTraversalResult.Continue;
	}

	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x06001016 RID: 4118 RVA: 0x0005CBD4 File Offset: 0x0005ADD4
	public float DistanceToNextTrain
	{
		get
		{
			this.distanceTraversalFoundTrain = false;
			this.distanceTraversalDistanceToTrain = 0f;
			this.distanceTraversalLinkOffset = this.distance;
			this.Link.Traverse(null, new DirectedLink.LinkPredicate(this.DistanceTraversalDelegate));
			if (!this.distanceTraversalFoundTrain)
			{
				this.distanceTraversalDistanceToTrain += this.distance;
			}
			return this.distanceTraversalDistanceToTrain;
		}
	}

	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x06001017 RID: 4119 RVA: 0x0005CC3C File Offset: 0x0005AE3C
	// (set) Token: 0x06001018 RID: 4120 RVA: 0x0005CC44 File Offset: 0x0005AE44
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
			if (this.selectionScaleTween != null)
			{
				this.selectionScaleTween.destroy();
			}
			this.selectionScaleTween = Go.to(this, 0.45f, new GoTweenConfig().floatProp("SelectionScale", this.isSelected ? Train.SELECTED_SCALE : 1f, false).setEaseType(this.isSelected ? GoEaseType.ElasticOut : GoEaseType.BackIn));
		}
	}

	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x06001019 RID: 4121 RVA: 0x0005CCBD File Offset: 0x0005AEBD
	// (set) Token: 0x0600101A RID: 4122 RVA: 0x0005CCC5 File Offset: 0x0005AEC5
	public float SelectionScale
	{
		get
		{
			return this.selectionScale;
		}
		set
		{
			this.selectionScale = value;
		}
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x0005CCD0 File Offset: 0x0005AED0
	public TrainArchive CreateArchive()
	{
		TrainArchive trainArchive = new TrainArchive();
		trainArchive.Id = this.Id;
		trainArchive.LinkId = this.link.Link.Id;
		trainArchive.LinkDirection = this.link.Direction;
		trainArchive.LinkDistance = this.distance;
		trainArchive.AssetType = this.Locomotive.AssetType;
		trainArchive.Speed = this.locomotive.Speed;
		trainArchive.PendingDeletion = this.pendingDeletion;
		for (int i = 0; i < this.railcars.Count; i++)
		{
			Railcar railcar = this.railcars[i];
			if (railcar.State != RailcarState.PENDING)
			{
				trainArchive.AddRailcar(railcar.CreateArchive());
			}
		}
		return trainArchive;
	}

	// Token: 0x17000497 RID: 1175
	// (get) Token: 0x0600101C RID: 4124 RVA: 0x0005CD89 File Offset: 0x0005AF89
	private int LastPeepPulse
	{
		get
		{
			return this.City.GetLatentPeepPulse(0f);
		}
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x0005CD9C File Offset: 0x0005AF9C
	private void RecalibrateDistance()
	{
		TrackPosition trackPosition = this.link.Link.GetClosestTrackPosition(this.position);
		if (this.isOnWeld)
		{
			float num = (this.position - trackPosition.Position).sqrMagnitude;
			LinkStop start = this.link.Start;
			for (int i = 0; i < start.InboundConnectionCount; i++)
			{
				TrackPosition closestTrackPosition = start.GetInboundConnection(i).GetOtherStop(start).Link.GetClosestTrackPosition(this.position);
				if (closestTrackPosition.Track != null)
				{
					float sqrMagnitude = (this.position - closestTrackPosition.Position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						trackPosition = closestTrackPosition;
					}
				}
			}
		}
		if (this.link.Link != trackPosition.Link)
		{
			this.link.Link.RemoveTrain(this);
			trackPosition.Link.AddTrain(this);
			this.link.Link = trackPosition.Link;
		}
		if (this.link.Direction == LineDirection.FORWARDS)
		{
			this.distance = Train.ClampLinkDistance(trackPosition.LinkDistance, this.link.Link);
			return;
		}
		this.distance = Train.ClampLinkDistance(this.link.Length - trackPosition.LinkDistance, this.link.Link);
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x0005CEF0 File Offset: 0x0005B0F0
	private void UpdateCarriagePositions()
	{
		DirectedTrack directedTrack = new DirectedTrack(null, LineDirection.FORWARDS);
		Link link;
		for (int i = this.railcars.Count - 1; i >= 0; i--)
		{
			Railcar railcar = this.railcars[i];
			if ((railcar.RearLink ?? railcar.FrontLink) != null)
			{
				link = railcar.RearLink ?? railcar.FrontLink;
				directedTrack = new DirectedTrack((railcar.Direction == LineDirection.FORWARDS) ? link.FirstTrack : link.LastTrack, railcar.Direction);
				break;
			}
		}
		float num = 1f;
		this.cursor = this.link.PrepareTrackCursor(this.link.GetTrackPosition(this.distance), LineDirection.FORWARDS);
		Link link2;
		if ((link2 = this.locomotive.RearLink) == null)
		{
			link2 = this.locomotive.FrontLink ?? this.link.Link;
		}
		link = link2;
		directedTrack = new DirectedTrack((this.locomotive.Direction == LineDirection.FORWARDS) ? link.FirstTrack : link.LastTrack, this.locomotive.Direction);
		this.cursor.Move(-this.locomotive.FrontBogiePosition * num, directedTrack, true);
		for (int j = 0; j < this.railcars.Count; j++)
		{
			Railcar railcar2 = this.railcars[j];
			if (railcar2 != this.locomotive)
			{
				Link link3;
				if ((link3 = railcar2.RearLink) == null)
				{
					link3 = railcar2.FrontLink ?? this.link.Link;
				}
				link = link3;
				directedTrack = new DirectedTrack((railcar2.Direction == LineDirection.FORWARDS) ? link.FirstTrack : link.LastTrack, railcar2.Direction);
				this.cursor.Move(32.5f * num, directedTrack, false);
			}
			railcar2.SetPosition(this.cursor);
		}
	}

	// Token: 0x17000498 RID: 1176
	// (get) Token: 0x0600101F RID: 4127 RVA: 0x0005D0B9 File Offset: 0x0005B2B9
	private Station CurrentStation
	{
		get
		{
			if (this.nextStop == null)
			{
				return null;
			}
			return this.nextStop.Station;
		}
	}

	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x06001020 RID: 4128 RVA: 0x0005D0D0 File Offset: 0x0005B2D0
	private LinkStop NextStop
	{
		get
		{
			if (this.atStop && this.distance == 0f)
			{
				return this.link.End;
			}
			DirectedLink nextLink = this.link.NextLink;
			if (nextLink.IsNull || nextLink.End.Station == null)
			{
				return this.link.Start;
			}
			return nextLink.End;
		}
	}

	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x06001021 RID: 4129 RVA: 0x0005D134 File Offset: 0x0005B334
	private Station NextStation
	{
		get
		{
			LinkStop linkStop = this.NextStop;
			if (linkStop == null)
			{
				return null;
			}
			return linkStop.Station;
		}
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x0005D153 File Offset: 0x0005B353
	private static float ClampLinkDistance(float linkDistance, Link link)
	{
		return Mathf.Clamp(linkDistance, 0f, link.Length);
	}

	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x06001023 RID: 4131 RVA: 0x0005D166 File Offset: 0x0005B366
	public Station NextEmbarkingStation
	{
		get
		{
			if (this.atStop)
			{
				return this.CurrentStation;
			}
			return this.link.End.Station;
		}
	}

	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x06001024 RID: 4132 RVA: 0x0005D188 File Offset: 0x0005B388
	public string PeepDebug
	{
		get
		{
			string text = "";
			for (int i = 0; i < this.railcars.Count; i++)
			{
				text = text + this.railcars[i].PeepDebug + "; ";
			}
			if (this.reservations.Count > 0)
			{
				text += " reservations: +(";
				for (int j = 0; j < this.reservations.Count; j++)
				{
					if (j != 0)
					{
						text += ", ";
					}
					text += this.reservations[j].Id.ToString();
				}
				text += ")";
			}
			return text;
		}
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x0005D23C File Offset: 0x0005B43C
	private bool WillAnyPeepsTransferAtStation(Station upcomingStation, Station subsequentStation)
	{
		if (this.Line.IsMothballed)
		{
			return this.PeepCount > 0;
		}
		if (this.reservations.Count > 0)
		{
			return true;
		}
		for (int i = 0; i < this.railcars.Count; i++)
		{
			if (this.railcars[i].NumPeepsOfType(upcomingStation.Type) > 0)
			{
				return true;
			}
		}
		for (int j = 0; j < this.railcars.Count; j++)
		{
			if (this.railcars[j].GetPeepsNotGoingToStationOnTrain(upcomingStation, subsequentStation, this, 1).Count > 0)
			{
				return true;
			}
		}
		return this.FreePeepCapacity > 0 && upcomingStation.GetPeepsGoingToStationOnTrain(upcomingStation, subsequentStation, this, 1).Count > 0;
	}

	// Token: 0x0400087A RID: 2170
	private LocomotiveDefinition definition;

	// Token: 0x0400087B RID: 2171
	private Locomotive locomotive;

	// Token: 0x0400087C RID: 2172
	private List<Railcar> railcars = new List<Railcar>();

	// Token: 0x0400087D RID: 2173
	private TrackCursor cursor;

	// Token: 0x0400087E RID: 2174
	private bool pendingDeletion;

	// Token: 0x0400087F RID: 2175
	private DirectedLink link;

	// Token: 0x04000880 RID: 2176
	private float distance;

	// Token: 0x04000881 RID: 2177
	private LinkStop nextStop;

	// Token: 0x04000882 RID: 2178
	private LinkStop lastCheckedStop;

	// Token: 0x04000883 RID: 2179
	private bool atStop;

	// Token: 0x04000884 RID: 2180
	private float stopTime;

	// Token: 0x04000885 RID: 2181
	private bool hadReservations;

	// Token: 0x04000886 RID: 2182
	private Train.EmbarkationStatus embarkationStatus;

	// Token: 0x04000887 RID: 2183
	private float departTime = -1f;

	// Token: 0x04000888 RID: 2184
	private float releaseTime = -1f;

	// Token: 0x04000889 RID: 2185
	private int lastPeepPulseScheduled = -1;

	// Token: 0x0400088A RID: 2186
	private List<Peep> reservations = new List<Peep>();

	// Token: 0x0400088B RID: 2187
	private bool isOnWeld;

	// Token: 0x0400088C RID: 2188
	private Vector2 position;

	// Token: 0x0400088D RID: 2189
	private bool recalibrateDistance;

	// Token: 0x0400088E RID: 2190
	private float distanceToNextStopOnLink;

	// Token: 0x0400088F RID: 2191
	private LinkStop nextStopOnLink;

	// Token: 0x04000890 RID: 2192
	private Station lastVisitedStation;

	// Token: 0x04000891 RID: 2193
	private bool isSelected;

	// Token: 0x04000892 RID: 2194
	private float selectionScale = 1f;

	// Token: 0x04000893 RID: 2195
	private static float SELECTED_SCALE = 1.1f;

	// Token: 0x04000894 RID: 2196
	private AbstractGoTween selectionScaleTween;

	// Token: 0x04000895 RID: 2197
	private int id;

	// Token: 0x04000896 RID: 2198
	private int index;

	// Token: 0x04000897 RID: 2199
	private bool areDoorsOpening;

	// Token: 0x04000898 RID: 2200
	private int lastConnectionEstimationFrame = -1;

	// Token: 0x04000899 RID: 2201
	private float estimatedCycleTime = -1f;

	// Token: 0x0400089A RID: 2202
	private int estimatedCycleStationCount = -1;

	// Token: 0x0400089B RID: 2203
	private static List<Railcar> orderedRailcars = new List<Railcar>(32);

	// Token: 0x0400089C RID: 2204
	private bool distanceTraversalFoundTrain;

	// Token: 0x0400089D RID: 2205
	private float distanceTraversalDistanceToTrain;

	// Token: 0x0400089E RID: 2206
	private float distanceTraversalLinkOffset;

	// Token: 0x02000160 RID: 352
	private enum EmbarkationStatus
	{
		// Token: 0x040008A0 RID: 2208
		NONE,
		// Token: 0x040008A1 RID: 2209
		DISEMBARKING,
		// Token: 0x040008A2 RID: 2210
		EMBARKING
	}
}
