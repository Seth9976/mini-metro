using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200014D RID: 333
public class Station : ITouchable, IMessageAnchor
{
	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x06000E77 RID: 3703 RVA: 0x000532E7 File Offset: 0x000514E7
	// (set) Token: 0x06000E78 RID: 3704 RVA: 0x000532EF File Offset: 0x000514EF
	public bool AreEmbarksAllowed { get; set; }

	// Token: 0x06000E79 RID: 3705 RVA: 0x000532F8 File Offset: 0x000514F8
	public Station(City city, StationType type, int id = -1, int hour = 0, bool tween = true, bool isGhost = true)
	{
		this.id = id;
		this.isGhost = isGhost;
		this.city = city;
		this.type = type;
		this.typeIndex = StationTypes.GetIndexForStationType(this.type);
		this.isInterchange = false;
		this.activeHour = hour;
		if (this.activeHour == 0)
		{
			this.activeTime = 0f;
		}
		else
		{
			this.activeTime = city.SyncTimeWithAudio(this.activeHour, AudioPulseType.Master, AudioEventType.StationSpawn, type, false);
		}
		this.isActive = this.activeTime <= city.Clock.Time;
		this.GenerateGeo(this.Theme);
		this.isShowingPreview = false;
		int num = this.PeepCapacity;
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			num = num * 3 / 4;
		}
		this.peeps = new PeepContainer(-1, Math.Min(num, 6), new Vector2(18f, 20f), false, 0, city.HasPeeps);
		this.peeps.PartitionId = Main.Instance.Scene.PeepPartitionId;
		this.UpdatePeepContainer();
		this.currentDay = -1;
		if (Main.IsMobile)
		{
			this.pulse = new StationPulse();
		}
		this.TweenScale = 1f;
		if (this.IsActive)
		{
			this.city.CityLayer.DynamicStationLayer.AddChild(this.peeps);
			this.city.CityLayer.StationLayer.AddChild(this.geoContainer);
			if (tween)
			{
				this.TweenIn();
			}
		}
		this.isVisible = true;
		this.isDisabled = false;
		this.scheduledType = StationType.NONE;
		this.scheduledTypeChangeTime = -1f;
		this.originalType = type;
		if (city.IsPreview)
		{
			this.SetContainerPartitionId(this.stationGeo, Main.Instance.Scene.PreviewStationPartitionId);
		}
		this.AreEmbarksAllowed = true;
		this.UpdateScale();
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x00053570 File Offset: 0x00051770
	public Station(City city, StationArchive archive)
		: this(city, archive.OriginalType, archive.Id, archive.ActiveHour, false, false)
	{
		this.Position = archive.Position;
		this.isInterchange = archive.IsInterchange;
		if (this.isInterchange)
		{
			this.InterchangeScale = 1.5f;
		}
		if (archive.FerryDirections != null)
		{
			this.ferryDirections = new List<CardinalDirection>(archive.FerryDirections);
		}
		if (!this.IsActive && this.City.Game.StationSpawnPreviewTime > 0f && this.City.Clock.Time >= this.activeTime - this.City.Game.StationSpawnPreviewTime)
		{
			this.city.CityLayer.StationLayer.AddChild(this.previewGeoContainer);
			this.stationPreviewGeo.scale = (1f - (this.activeTime - this.City.Clock.Time) / this.City.Game.StationSpawnPreviewTime) * 0.3f;
		}
		if (archive.IsOvercrowding)
		{
			this.StartExpiryTimer(true, archive.OvercrowdTimer);
		}
		this.ArePeepSpawnsBoosted = archive.ArePeepSpawnsBoosted;
		this.AreSpawnsSuppressed = archive.AreSpawnsSuppressed;
		this.scheduledType = archive.ScheduledType;
		this.scheduledTypeChangeTime = archive.ScheduledTypeChangeTime;
		if (this.scheduledType != StationType.NONE && this.scheduledTypeChangeTime < this.city.Clock.Time)
		{
			this.SetType(this.scheduledType, false);
			this.hasScheduledMutateAudioEvent = true;
		}
		this.pendingDeletion = archive.PendingDeletion;
		if (this.pendingDeletion)
		{
			this.stationGeo.Sprite.color = global::UI.Constants.DIM_GREY;
		}
		for (int i = 0; i < archive.PeepCount; i++)
		{
			PeepArchive peep = archive.GetPeep(i);
			if (peep.Type != this.Type)
			{
				this.AddPeep(new Peep(this.Theme, peep));
			}
		}
		this.AreEmbarksAllowed = true;
		this.UpdatePeepContainer();
		this.UpdateScale();
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x00053778 File Offset: 0x00051978
	private void UpdatePeepContainer()
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			int num = this.PeepCapacity / this.peeps.ColumnCount;
			this.peeps.VisibleRowCount = num + 1;
		}
	}

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x06000E7C RID: 3708 RVA: 0x000537B5 File Offset: 0x000519B5
	public FGeo FillGeo
	{
		get
		{
			return this.GetTransformedGeo(this.stationGeo.InternalSprite);
		}
	}

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000537C8 File Offset: 0x000519C8
	public FGeo OutlineGeo
	{
		get
		{
			return this.GetTransformedGeo(this.stationGeo.OutlineSprite);
		}
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x000537DB File Offset: 0x000519DB
	private FGeo GetTransformedGeo(FInstancedGeoSprite sprite)
	{
		return sprite.Geo.Duplicate(this.Position, 1f, Color.white, 0f);
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x00053802 File Offset: 0x00051A02
	private void TweenIn()
	{
		this.TweenScale = 0f;
		Go.to(this, 0.65f, new GoTweenConfig().floatProp("TweenScale", 1f, false).setEaseType(GoEaseType.ElasticOut));
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x00053837 File Offset: 0x00051A37
	private void TweenOut()
	{
		Go.to(this, 0.65f, new GoTweenConfig().floatProp("TweenScale", 0f, false).setEaseType(GoEaseType.BackIn)).setOnCompleteHandler(delegate(AbstractGoTween c)
		{
			this.Release();
		});
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x00053874 File Offset: 0x00051A74
	public void Release()
	{
		this.geoContainer.RemoveFromContainer();
		this.previewGeoContainer.RemoveFromContainer();
		if (this.pulse != null)
		{
			this.pulse.Release();
		}
		this.peeps.Release();
		if (this.highlight != null)
		{
			this.highlight.Release(false);
			this.highlight = null;
		}
		if (this.warning != null)
		{
			this.warning.Release();
			this.warning = null;
		}
		this.StopExpiryTimer();
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x000538F0 File Offset: 0x00051AF0
	public void ScheduleAudioEvents(float latency, bool scheduleImpatientPeepEvents, bool scheduleWarningEvents)
	{
		if (!this.isActive && !this.hasScheduledSpawnAudioEvent && this.city.Clock.Time + latency >= this.activeTime)
		{
			if (this.city.CanStationActivate(this))
			{
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime + (double)Mathf.Max(0f, this.activeTime - this.city.Clock.Time), AudioEventType.StationSpawn, this, StationType.NONE));
				this.hasScheduledSpawnAudioEvent = true;
			}
			else
			{
				this.activeHour++;
				this.activeTime = this.city.SyncTimeWithAudio(this.activeHour, AudioPulseType.Master, AudioEventType.StationSpawn, this.type, false);
			}
		}
		if (this.scheduledType != StationType.NONE && !this.hasScheduledMutateAudioEvent && this.city.Clock.Time + latency >= this.scheduledTypeChangeTime)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime + (double)Mathf.Max(0f, this.scheduledTypeChangeTime - this.city.Clock.Time), AudioEventType.StationMutate, this, this.scheduledType));
			this.hasScheduledMutateAudioEvent = true;
		}
		int num = 0;
		bool flag = this.City.Game != null && !this.City.Game.IsAutoPassengerSpawningEnabled;
		float num2 = this.city.Clock.Time + latency;
		int i = 0;
		while (i < this.peepSpawns.Count)
		{
			PeepSpawn peepSpawn = this.peepSpawns[i];
			if (peepSpawn.IsScheduled)
			{
				num++;
				i++;
			}
			else if (peepSpawn.AudioScheduleTime > num2)
			{
				i++;
			}
			else
			{
				bool flag2 = false;
				if (!peepSpawn.IsForced)
				{
					flag2 = flag;
					flag2 |= !this.City.AnyStationsOfType(peepSpawn.PeepType);
				}
				flag2 |= this.PeepCount + num >= 18;
				if (this.City.AreSpawnsRestricted)
				{
					int num3 = (this.City.IsStationCapacityLimited ? 2 : this.PeepCapacity);
					int maxStationOverflow = this.City.MaxStationOverflow;
					if (num3 > 0 && maxStationOverflow >= 0)
					{
						int num4 = this.PeepCount + num + 1 - num3;
						if (num4 > 0)
						{
							if (num4 > maxStationOverflow)
							{
								flag2 = true;
							}
							else
							{
								float num5 = (float)num4 / (float)(maxStationOverflow + 1);
								if (global::UnityEngine.Random.value < num5)
								{
									flag2 = true;
								}
							}
						}
					}
				}
				if (!flag2 && this.stifledSpawns > 0)
				{
					this.stifledSpawns--;
					flag2 = true;
				}
				if (flag2)
				{
					this.peepSpawns.RemoveAt(i);
				}
				else
				{
					Peep peep = peepSpawn.GetPeep(this.City);
					Line line = null;
					this.City.UpdateConnectivity();
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreatePassengerEvent(AudioSystem.Instance.DspTime, AudioEventType.PeepAppears, this.City, peep, this, null, line, false));
					peepSpawn.IsScheduled = true;
					num++;
					i++;
				}
			}
		}
		int num6 = Mathf.FloorToInt(this.city.Clock.GetAbsoluteHour(latency));
		if (this.lastScheduledHour != num6)
		{
			this.lastScheduledHour = num6;
			if (scheduleImpatientPeepEvents && this.PeepCapacity != -1)
			{
				bool arePeepsVerbose = this.City.ArePeepsVerbose;
				for (int j = 0; j < this.peeps.Count; j++)
				{
					Peep peep2 = this.peeps.GetPeep(j);
					if (peep2.IsComplaintForced || (j >= this.PeepCapacity && (arePeepsVerbose || peep2.ComplaintCount == 0)))
					{
						peep2.Complain();
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreatePassengerEvent(AudioSystem.Instance.DspTime, AudioEventType.PeepImpatient, this.City, peep2, this, null, null, false));
					}
				}
			}
			if (scheduleWarningEvents && this.warning != null && this.warning.IsActive && this.warning.CanPulse)
			{
				this.warningPulses++;
				if (this.warningPulses >= this.warningPeriod)
				{
					this.warningPulses = 0;
					if (this.warning.ReservePulse())
					{
						this.nextWarningTime = this.City.SyncTimeWithAudio(num6, AudioPulseType.Master, AudioEventType.StationWarning, this.Type, false);
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.StationWarning, this, StationType.NONE));
					}
				}
			}
		}
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x00053D51 File Offset: 0x00051F51
	public void ResumeAudio()
	{
		if (this.expiryTimer != null)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.StationCountdown, this, StationType.NONE));
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00053D78 File Offset: 0x00051F78
	public float Pan
	{
		get
		{
			return this.City.GetPan(this.Position);
		}
	}

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00053D8B File Offset: 0x00051F8B
	public float Gain
	{
		get
		{
			return this.City.GetGain(this.Position, -1f, -1f);
		}
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x00053DA8 File Offset: 0x00051FA8
	public void DoExplosion()
	{
		FGeoSprite fgeoSprite = new FGeoSprite(GeoFactory.Instance.UnitCircleLarge, Main.Instance.Scene.StationWarningPartitionId, 0, null, -1, null);
		fgeoSprite.SetPosition(this.Position);
		fgeoSprite.scale = 45f / this.City.Zoom;
		fgeoSprite.color = global::UI.Constants.BLACK;
		fgeoSprite.alpha = 200;
		Go.to(fgeoSprite, 2f, new GoTweenConfig().floatProp("scale", fgeoSprite.scale * 4f, false).intProp("alpha", 0, false).removeWhenComplete()
			.setEaseType(GoEaseType.ExpoOut));
		this.City.CityLayer.StationLayer.AddChild(fgeoSprite);
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x00053E6C File Offset: 0x0005206C
	public void ScheduleAlert()
	{
		if (this.IsActive)
		{
			this.DoAlert(0f);
			return;
		}
		this.isAlertScheduled = true;
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x00053E8C File Offset: 0x0005208C
	public void DoAlert(float delay = 0f)
	{
		PulseWidget pulseWidget = new PulseWidget(GeoFactory.Instance.GetStationPreviewSprite(this.Theme.SelectionColor, StationType.CIRCLE, Main.Instance.Scene.StationWarningPartitionId, 0), false, delay);
		pulseWidget.SetPosition(this.Position);
		this.City.CityLayer.StationWarningLayer.AddChild(pulseWidget);
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x00053EEC File Offset: 0x000520EC
	public void UpdatePeepComplaintAnims(TimeInterval time, PeepComplaintAnimPhase peepComplaintAnimPhase)
	{
		bool flag = this.city.Game != null && this.city.Game.IsPaused;
		for (int i = 0; i < this.peeps.Count; i++)
		{
			Peep peep = this.peeps.GetPeep(i);
			if ((this.PeepCapacity != -1 && i >= this.PeepCapacity) || peep.IsComplaintForced)
			{
				this.peeps.GetPeep(i).UpdateComplaintAnim(time, peepComplaintAnimPhase, flag);
			}
		}
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x00053F6C File Offset: 0x0005216C
	public void Update(TimeInterval time)
	{
		if (!this.IsActive && this.City.Clock.Time >= this.activeTime)
		{
			this.IsActive = this.City.ActivateStation(this);
			if (this.IsActive && this.isAlertScheduled)
			{
				this.DoAlert(0f);
			}
		}
		Game game = this.city.Game;
		if (game != null)
		{
			if (!this.IsActive && !this.isShowingPreview && game.StationSpawnPreviewTime > 0f && this.City.Clock.Time >= this.activeTime - game.StationSpawnPreviewTime)
			{
				this.isShowingPreview = true;
				this.city.CityLayer.StationLayer.AddChild(this.previewGeoContainer);
				this.stationPreviewGeo.scale = (1f - (this.activeTime - this.City.Clock.Time) / game.StationSpawnPreviewTime) * 0.3f;
				this.previewTween = Go.to(this.stationPreviewGeo, game.StationSpawnPreviewTime, new GoTweenConfig().floatProp("scale", 0.3f, false));
			}
			if (this.previewTween != null)
			{
				this.previewTween.timeScale = (game.IsPaused ? 0f : time.Scale.Scale);
			}
		}
		if (!this.IsActive)
		{
			return;
		}
		if (this.scheduledType != StationType.NONE && this.scheduledType != this.Type && this.City.Clock.Time >= this.scheduledTypeChangeTime)
		{
			this.Type = this.scheduledType;
		}
		if (this.nextWarningTime >= 0f && this.City.Clock.Time >= this.nextWarningTime)
		{
			this.nextWarningTime = -1f;
			if (this.warning != null)
			{
				this.warning.Pulse();
			}
		}
		if (game != null)
		{
			bool flag = this.PeepCapacity != -1 && this.peeps.Count > this.PeepCapacity;
			if (flag && this.city.Game.DoStationsOvercrowd)
			{
				if (!this.wasOverCapacity)
				{
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.StationCountdown, this, StationType.NONE));
					this.wasOverCapacity = true;
				}
				if (this.expiryTimer == null)
				{
					this.StartExpiryTimer(false, -1f);
					this.hasHadBreachTriggered = false;
					if (this.city.Game != null)
					{
						this.city.Game.HandleStationOverflowStart(this);
					}
				}
				else if (!this.IsTrainAtStation && !this.expiryTimer.Expired)
				{
					this.expiryTimer.Time -= time.ScaledDelta;
					if (this.expiryTimer.Expired && this.city.Game != null)
					{
						this.city.Game.HandleStationOverflowEnd(this);
					}
				}
			}
			else
			{
				this.wasOverCapacity = false;
				if (this.expiryTimer != null)
				{
					this.expiryTimer.Time = Mathf.Max(0f, this.expiryTimer.Time) + time.ScaledDelta;
					if (this.expiryTimer.Completion <= 0f)
					{
						this.StopExpiryTimer();
					}
				}
			}
			if (flag)
			{
				if (!this.peeps.IsOvercrowded && game.IsAudioSynced)
				{
					this.peeps.IsOvercrowded = true;
				}
			}
			else
			{
				this.peeps.IsOvercrowded = false;
			}
			if (this.pendingDeletion && this.linkStops.Count == 0)
			{
				this.TweenOut();
				this.City.RemoveStation(this);
			}
		}
		if (this.peeps.Count > 0 && this.linkStops.Count == 0)
		{
			if (this.warning == null || !this.warning.IsActive)
			{
				this.warningTimer -= time.ScaledDelta;
				if (this.warningTimer <= 0f)
				{
					this.warningTimer = 0f;
					this.unconnectedWarning = true;
				}
			}
		}
		else
		{
			this.warningTimer = 8f;
			this.unconnectedWarning = false;
		}
		this.UpdateWarning(time);
		if (this.City.DoPeepsExpire)
		{
			float time2 = this.City.Clock.Time;
			int num = 0;
			int num2 = -1;
			for (Peep peep = this.peeps.GetPeep(num); peep != null; peep = this.peeps.GetPeep(num))
			{
				if (peep.StationAbandonTime <= time2 && !peep.IsEmbarking)
				{
					if (num2 == -1)
					{
						num2 = num;
					}
					this.peeps.RemovePeep(peep);
					this.AdjustServiceForPeepAbandoningStation(peep);
				}
				else
				{
					num++;
				}
			}
			if (num2 != -1)
			{
				this.RecalculatePeepAlphas(num2);
			}
		}
		if (!this.isGhost)
		{
			this.AdjustServiceForDecay(time);
			this.UpdatePeepSpawns();
		}
		this.peeps.Update(time, this.City.PeepZoomScale);
		this.UpdateScale();
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x0005443C File Offset: 0x0005263C
	public bool AddPeep(Peep peep)
	{
		if (this.Type == peep.Type)
		{
			this.city.RecordTrip(peep.DistanceTravelled, peep.TotalWaitTime(this.City.Clock.Time), peep.NumTransfers);
			return true;
		}
		peep.VisitStation(this);
		peep.ArriveAtStation(this.City.Clock.Time);
		if (this.City.Game == null && this.PeepCount >= this.PeepCapacity)
		{
			return false;
		}
		this.peeps.AddPeep(peep, -1);
		peep.Color = this.Theme.PeepColor;
		peep.Alpha = this.CalculatePeepAlpha(this.peeps.GetPeepIndex(peep));
		this.peeps.PartitionId = Main.Instance.Scene.PeepPartitionId;
		return false;
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x00054516 File Offset: 0x00052716
	public void AddPeepSpawn(PeepSpawn peepSpawn)
	{
		this.peepSpawns.Add(peepSpawn);
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x00054524 File Offset: 0x00052724
	public Peep GetPeep(int index)
	{
		return this.peeps.GetPeep(index);
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x00054534 File Offset: 0x00052734
	public void RemovePeep(Peep peep)
	{
		int peepIndex = this.peeps.GetPeepIndex(peep);
		this.peeps.RemovePeep(peep);
		peep.Alpha = 255;
		peep.LeaveStation(this.City.Clock.Time);
		this.RecalculatePeepAlphas(peepIndex);
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x00054582 File Offset: 0x00052782
	public void EmbarkPeep(Peep peep)
	{
		this.RemovePeep(peep);
		if (peep.EmbarkingToRailcar != null)
		{
			peep.EmbarkingToRailcar.AddPeep(peep, -1);
		}
		this.AdjustServiceForPeepPickup(peep);
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x000545A8 File Offset: 0x000527A8
	private void RecalculatePeepAlphas(int startingIndex = 0)
	{
		for (int i = startingIndex; i < this.PeepCount; i++)
		{
			this.peeps.GetPeep(i).Alpha = this.CalculatePeepAlpha(i);
		}
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x000545DE File Offset: 0x000527DE
	public bool ContainsPeepOfType(StationType peepType)
	{
		return this.peeps.ContainsPeepOfType(peepType);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x000545EC File Offset: 0x000527EC
	public bool ContainsPeep(Peep peep)
	{
		return this.peeps.ContainsPeep(peep);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x000545FA File Offset: 0x000527FA
	public List<Peep> GetPeepsGoingToStationOnTrain(Station currentStation, Station nextStation, Train train, int maxPeepCount)
	{
		return this.peeps.GetPeepsGoingToStationOnTrain(currentStation, nextStation, train, null, maxPeepCount);
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0005460D File Offset: 0x0005280D
	public List<Peep> GetPeepsNotGoingToStationOnTrain(Station currentStation, Station nextStation, Train train, int maxPeepCount)
	{
		return this.peeps.GetPeepsNotGoingToStationOnTrain(currentStation, nextStation, train, maxPeepCount);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00054620 File Offset: 0x00052820
	public void TriggerBreach(Line line = null)
	{
		if (this.PeepCapacity < 0)
		{
			return;
		}
		this.hasHadBreachTriggered = true;
		int num = this.PeepCapacity - this.PeepCount + 1;
		int num2 = 0;
		float num3 = this.City.Clock.Time + 3f;
		foreach (PeepSpawn peepSpawn in this.peepSpawns)
		{
			if (num3 > peepSpawn.Time)
			{
				num2++;
			}
		}
		StationSchedule stationSchedule = StationDatabase.Instance.GetStationSchedule(this.Type);
		int num4 = num - num2;
		for (int i = 0; i < num4; i++)
		{
			StationType stationType = stationSchedule.WeightedRandomPeepType(this.City);
			if (stationType != StationType.NONE)
			{
				int num5 = (int)(this.City.Clock.Hour + 1f + 2f * (float)((i + 1) / num4));
				int num6 = this.City.Clock.Day;
				if (num5 >= 24)
				{
					num5 -= 24;
					num6++;
				}
				this.peepSpawns.Add(new PeepSpawn(this.City, stationType, num6 * 24 + num5));
			}
		}
		if (line == null)
		{
			List<Line> lines = this.Lines;
			if (lines.Count > 0)
			{
				line = lines[RXRandom.Int(lines.Count)];
			}
		}
		if (line != null)
		{
			Link link = null;
			for (int j = 0; j < this.linkStops.Count; j++)
			{
				if (this.linkStops[j].Link.State != LinkState.MOTHBALLED && this.linkStops[j].Link.Line == line && this.linkStops[j].Index == 1)
				{
					link = this.linkStops[j].Link;
					break;
				}
			}
			if (link != null)
			{
				Link link2 = link.NextLink;
				Link link3 = link;
				int num7 = num4 + this.stifledSpawns;
				this.stifledSpawns = 0;
				int num8 = RXRandom.Int(2);
				while (num7 > 0 && (link2 != null || link3 != null) && num8 < 20)
				{
					if (link2 != null && (num8 % 2 == 0 || link3 == null))
					{
						Station station = link2.End.Station;
						if (station != null && station != this && !station.HasHadBreachTriggered && (station.PeepCapacity < 0 || station.PeepCount <= station.PeepCapacity))
						{
							station.StifleSpawn();
							num7--;
						}
						link2 = link2.NextLink;
					}
					else
					{
						Station station2 = link3.Start.Station;
						if (station2 != null && station2 != this && !station2.HasHadBreachTriggered && (station2.PeepCapacity < 0 || station2.PeepCount <= station2.PeepCapacity))
						{
							station2.StifleSpawn();
							num7--;
						}
						link3 = link3.PreviousLink;
					}
					if (link2 == link3)
					{
						break;
					}
					num8++;
				}
			}
		}
	}

	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00054914 File Offset: 0x00052B14
	public bool HasHadBreachTriggered
	{
		get
		{
			return this.hasHadBreachTriggered;
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0005491C File Offset: 0x00052B1C
	public void StifleSpawn()
	{
		this.stifledSpawns++;
	}

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x06000E98 RID: 3736 RVA: 0x0005492C File Offset: 0x00052B2C
	// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00054934 File Offset: 0x00052B34
	public bool AreSpawnsSuppressed
	{
		get
		{
			return this.areSpawnsSuppressed;
		}
		set
		{
			this.areSpawnsSuppressed = value;
			if (this.areSpawnsSuppressed)
			{
				int num = (this.City.IsStationCapacityLimited ? 2 : 0);
				while (this.peeps.Count > num)
				{
					this.peeps.RemovePeep(this.peeps.GetPeep(0));
				}
			}
		}
	}

	// Token: 0x1700040D RID: 1037
	// (set) Token: 0x06000E9A RID: 3738 RVA: 0x00054989 File Offset: 0x00052B89
	public bool IsGameVisible
	{
		set
		{
			this.peeps.isVisible = value;
		}
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x00054997 File Offset: 0x00052B97
	private void StartExpiryTimer(bool setTime = false, float time = -1f)
	{
		if (this.expiryTimer != null)
		{
			return;
		}
		this.expiryTimer = new StationTimer(this, 45f, 2f, setTime ? time : 45f);
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x000549C3 File Offset: 0x00052BC3
	public void StopExpiryTimer()
	{
		if (this.expiryTimer == null)
		{
			return;
		}
		this.expiryTimer.Release();
		this.expiryTimer = null;
		this.peeps.IsOvercrowded = false;
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x000549EC File Offset: 0x00052BEC
	public void ExtendExpiryTime(float minExpiryTime)
	{
		if (this.expiryTimer == null)
		{
			return;
		}
		this.expiryTimer.ExtendTimer(minExpiryTime);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x00054A03 File Offset: 0x00052C03
	public bool AddLink(LinkStop stop)
	{
		this.linkStops.Add(stop);
		return true;
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00054A12 File Offset: 0x00052C12
	public void RemoveLink(LinkStop stop)
	{
		this.linkStops.Remove(stop);
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x00054A21 File Offset: 0x00052C21
	public void PulseIn(Line line)
	{
		if (this.pulse != null)
		{
			this.pulse.PulseIn(this, line);
		}
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00054A38 File Offset: 0x00052C38
	public void ShowHighlight(Line line, bool doPulse = false)
	{
		if (line.Index == -1)
		{
			return;
		}
		if (this.highlight != null)
		{
			if (this.highlight.LineIndex == line.Index)
			{
				return;
			}
			this.highlight.Release(true);
		}
		this.highlight = new StationHighlight(this, line.Index);
		if (doPulse && this.pulse != null)
		{
			this.pulse.PulseIn(this, line);
		}
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x00054AA4 File Offset: 0x00052CA4
	public void HideHighlight(Line line = null, bool doPulse = false)
	{
		if (this.highlight == null)
		{
			return;
		}
		if (line != null && this.highlight.LineIndex != line.Index)
		{
			return;
		}
		this.highlight.Release(true);
		this.highlight = null;
		if (doPulse && this.pulse != null)
		{
			this.pulse.PulseOut(this, line);
		}
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x00054AFC File Offset: 0x00052CFC
	public List<TrackSection> GetAmbiguousSections(Track firstTrack, Track lastTrack, bool reverse)
	{
		Track track = ((!reverse) ? firstTrack : lastTrack);
		while (track != null)
		{
			float closestPointOnLineSegment = Geometry.GetClosestPointOnLineSegment(track.Line, this.Position);
			if ((this.Position - track.Line.GetPosition(closestPointOnLineSegment * track.Line.Length)).sqrMagnitude < 729f)
			{
				break;
			}
			if (!reverse)
			{
				if (track == lastTrack)
				{
					return null;
				}
				track = track.NextTrack;
			}
			else
			{
				if (track == firstTrack)
				{
					return null;
				}
				track = track.PreviousTrack;
			}
		}
		Circle circle = new Circle(this.Position, 72f);
		List<TrackSection> list = new List<TrackSection>();
		TrackSection trackSection = null;
		TrackPosition trackPosition = ((!reverse) ? firstTrack.GetPosition(0f) : lastTrack.GetPosition(lastTrack.Length));
		if ((trackPosition.Position - this.position).sqrMagnitude < 5184f)
		{
			trackSection = new TrackSection();
			trackSection.IsNearUnconnectedStation = !this.pendingDeletion && !this.isGhost;
			trackSection.StartTrackPosition = trackPosition;
		}
		track = ((!reverse) ? firstTrack : lastTrack);
		while (track != null)
		{
			Geometry.CircleLineIntersection circleLineIntersection = Geometry.TryCircleLineSegmentIntersection(circle, track.Line);
			if (circleLineIntersection.count != 0)
			{
				if (circleLineIntersection.count == 1)
				{
					TrackPosition trackPosition2 = new TrackPosition(track, circleLineIntersection.GetIntersection(0));
					if (trackSection == null)
					{
						trackSection = new TrackSection();
						trackSection.IsNearUnconnectedStation = !this.pendingDeletion && !this.isGhost;
						trackSection.StartTrackPosition = trackPosition2;
					}
					else
					{
						trackSection.EndTrackPosition = trackPosition2;
						list.Add(trackSection);
						trackSection = null;
					}
				}
				else if (circleLineIntersection.count == 2)
				{
					TrackPosition trackPosition3 = new TrackPosition(track, circleLineIntersection.GetIntersection(0));
					TrackPosition trackPosition4 = new TrackPosition(track, circleLineIntersection.GetIntersection(1));
					if ((!reverse && trackPosition3.TrackDistance > trackPosition4.TrackDistance) || (reverse && trackPosition3.TrackDistance < trackPosition4.TrackDistance))
					{
						TrackPosition trackPosition5 = trackPosition3;
						trackPosition3 = trackPosition4;
						trackPosition4 = trackPosition5;
					}
					if (trackSection == null)
					{
						list.Add(new TrackSection
						{
							IsNearUnconnectedStation = (!this.pendingDeletion && !this.isGhost),
							StartTrackPosition = trackPosition3,
							EndTrackPosition = trackPosition4
						});
						trackSection = null;
					}
					else
					{
						trackSection.EndTrackPosition = trackPosition3;
						list.Add(trackSection);
						trackSection = new TrackSection();
						trackSection.IsNearUnconnectedStation = !this.pendingDeletion && !this.isGhost;
						trackSection.StartTrackPosition = trackPosition4;
					}
				}
			}
			if (!reverse)
			{
				if (track == lastTrack)
				{
					break;
				}
				track = track.NextTrack;
			}
			else
			{
				if (track == firstTrack)
				{
					break;
				}
				track = track.PreviousTrack;
			}
		}
		if (trackSection != null)
		{
			trackSection.EndTrackPosition = (reverse ? firstTrack.GetPosition(0f) : lastTrack.GetPosition(lastTrack.Length));
			list.Add(trackSection);
		}
		return list;
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x00054DAC File Offset: 0x00052FAC
	public bool ApplyAsset(AssetType type, bool quiet = false)
	{
		Game game = this.City.Game;
		if (type != AssetType.Interchange)
		{
			return false;
		}
		if (game != null && !game.AssetDatabase.ConsumeAsset(type, quiet))
		{
			return false;
		}
		this.isInterchange = true;
		if (this.interchangeScaleTween != null)
		{
			this.interchangeScaleTween.destroy();
		}
		this.interchangeScaleTween = Go.to(this, 0.45f, new GoTweenConfig().floatProp("InterchangeScale", 1.5f, false).setEaseType(GoEaseType.BackIn));
		if (!quiet)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.InterchangePlaced, this, StationType.NONE));
		}
		this.UpdatePeepContainer();
		this.RecalculatePeepAlphas(0);
		this.peeps.RepositionPeeps();
		return true;
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x00054E68 File Offset: 0x00053068
	public bool ConsumeAssets(bool snap)
	{
		Game game = this.City.Game;
		if (game == null)
		{
			return true;
		}
		AssetDatabase assetDatabase = game.AssetDatabase;
		bool flag = true;
		if (this.isInterchange)
		{
			flag = assetDatabase.ConsumeAsset(AssetType.Interchange, snap) && flag;
		}
		return flag;
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x00054EA4 File Offset: 0x000530A4
	public void OnInterchangeTouchOver()
	{
		if (!this.IsInterchange && !this.pendingDeletion)
		{
			if (this.interchangeScaleTween != null)
			{
				this.interchangeScaleTween.destroy();
			}
			this.interchangeScaleTween = Go.to(this, 0.65f, new GoTweenConfig().floatProp("InterchangeScale", 1.65f, false).setEaseType(GoEaseType.ElasticOut));
		}
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x00054F04 File Offset: 0x00053104
	public void OnInterchangeTouchOut()
	{
		if (!this.IsInterchange)
		{
			if (this.interchangeScaleTween != null)
			{
				this.interchangeScaleTween.destroy();
			}
			this.interchangeScaleTween = Go.to(this, 0.45f, new GoTweenConfig().floatProp("InterchangeScale", 1f, false).setEaseType(GoEaseType.BackIn));
		}
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x00054F5C File Offset: 0x0005315C
	public void ForceActive(bool immediately = false)
	{
		if (this.IsActive)
		{
			return;
		}
		if (immediately)
		{
			this.IsActive = true;
		}
		else
		{
			this.activeHour = (int)Mathf.Ceil(this.City.Clock.GetAbsoluteHour(0f)) + RXRandom.Int(4);
			this.activeTime = (float)this.activeHour * 0.8333333f;
		}
		if (this.scheduledTypeChangeTime != -1f)
		{
			this.scheduledTypeChangeTime = this.activeTime + 1f;
		}
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x00054FD8 File Offset: 0x000531D8
	public void RemoveStation()
	{
		if (this.IsActive)
		{
			Game game = this.City.Game;
			List<Link> list = new List<Link>();
			for (int i = 0; i < this.linkStops.Count; i++)
			{
				LinkStop linkStop = this.linkStops[i];
				if (linkStop.Link.State == LinkState.ACTIVE)
				{
					bool flag = false;
					using (List<Link>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Line == linkStop.Link.Line)
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						list.Add(linkStop.Link);
					}
				}
			}
			foreach (Link link in list)
			{
				Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(link);
				LineBuilder lineBuilder = game.LineBuilder;
				lineBuilder.HandleLinkTouchBegan(link, game.City.CityLayer.LocalToGlobal(linkMidpoint));
				lineBuilder.HandleStationTouchOver(this);
				lineBuilder.HandleStationTouchOut(this);
				if (!lineBuilder.HandleTouchEnded())
				{
					link.Line.Mothball();
				}
			}
			this.stationGeo.Sprite.color = global::UI.Constants.DIM_GREY;
			this.AreSpawnsSuppressed = true;
			this.pendingDeletion = true;
			return;
		}
		this.stationPreviewGeo.RemoveFromContainer();
		this.City.RemoveStation(this);
	}

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x06000EAA RID: 3754 RVA: 0x00055158 File Offset: 0x00053358
	// (set) Token: 0x06000EAB RID: 3755 RVA: 0x00055160 File Offset: 0x00053360
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
		private set
		{
			if (this.isActive == value || !value)
			{
				return;
			}
			this.isActive = true;
			this.city.CityLayer.DynamicStationLayer.AddChild(this.peeps);
			this.city.CityLayer.StationLayer.AddChild(this.geoContainer);
			this.isShowingPreview = false;
			this.previewGeoContainer.RemoveFromContainer();
			this.geoContainer.alpha = 255;
			this.peeps.alpha = 255;
			this.TweenIn();
			this.DoAlert(0f);
		}
	}

	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x06000EAC RID: 3756 RVA: 0x000551FA File Offset: 0x000533FA
	public int ActiveHour
	{
		get
		{
			return this.activeHour;
		}
	}

	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00055202 File Offset: 0x00053402
	public float ActiveTime
	{
		get
		{
			return this.activeTime;
		}
	}

	// Token: 0x17000411 RID: 1041
	// (get) Token: 0x06000EAE RID: 3758 RVA: 0x0005520C File Offset: 0x0005340C
	public Vector2 PeepContainerPosition
	{
		get
		{
			float num = (this.InterchangeScale - 1f + (this.City.StationZoomScale - 1f)) * 36f;
			Vector2 rotatedVector = new Vector2(32f + num * 0.5f, 10f + num * 1.2f);
			if (this.peeps.rotation != 0f)
			{
				rotatedVector = rotatedVector.GetRotatedVector(-this.peeps.rotation);
			}
			return this.position + rotatedVector;
		}
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00055290 File Offset: 0x00053490
	public bool IsOnLine(Line line)
	{
		for (int i = 0; i < this.linkStops.Count; i++)
		{
			if (this.linkStops[i].Link.Line == line && this.linkStops[i].Link.State != LinkState.MOTHBALLED)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x000552E8 File Offset: 0x000534E8
	public bool IsLinkDouble(LinkStop stop)
	{
		foreach (LinkStop linkStop in this.linkStops)
		{
			if (linkStop != stop && linkStop.OtherStop.Station == stop.OtherStop.Station && linkStop.Direction == stop.Direction && linkStop.OtherStop.Direction == stop.OtherStop.Direction && stop.OtherStop.IsPlatformInitialized && linkStop.OtherStop.IsPlatformInitialized && linkStop.OtherStop.Platform - stop.OtherStop.Platform == stop.Platform - linkStop.Platform)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x000553C8 File Offset: 0x000535C8
	public bool HasAnotherLinkInSameDirection(Link link, CardinalDirection direction)
	{
		foreach (LinkStop linkStop in this.linkStops)
		{
			if (linkStop.Link != link && linkStop.Direction == direction && linkStop.Link.State != LinkState.MOTHBALLED && !(linkStop.Link is Terminator))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x00055448 File Offset: 0x00053648
	public bool HasConflictingStops(CardinalDirection direction)
	{
		for (int i = 0; i < this.linkStops.Count; i++)
		{
			LinkStop linkStop = this.linkStops[i];
			if (linkStop.Direction == direction && linkStop.Link.State != LinkState.MOTHBALLED && !linkStop.Link.IsPendingMothball)
			{
				for (int j = i + 1; j < this.linkStops.Count; j++)
				{
					LinkStop linkStop2 = this.linkStops[j];
					if (linkStop2.Direction == direction && linkStop2.Link.State != LinkState.MOTHBALLED && !linkStop.Link.IsPendingMothball && ((!(linkStop.Link is Terminator) && !(linkStop2.Link is Terminator)) || linkStop.Link.Line != linkStop2.Link.Line) && linkStop.Platform == linkStop2.Platform)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0005553C File Offset: 0x0005373C
	public bool IsLinePresent(CardinalDirection direction, int platform)
	{
		foreach (LinkStop linkStop in this.linkStops)
		{
			if (linkStop.Direction == direction && !(linkStop.Link is Terminator) && linkStop.Platform == platform)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x000555B0 File Offset: 0x000537B0
	public bool IsTerminatorPresent(CardinalDirection direction)
	{
		foreach (LinkStop linkStop in this.linkStops)
		{
			if (linkStop.Direction == direction && linkStop.Link is Terminator)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x0005561C File Offset: 0x0005381C
	public bool IsPlatformAvailable(LinkStop stop, CardinalDirection direction, int platform)
	{
		for (int i = 0; i < this.linkStops.Count; i++)
		{
			if (this.linkStops[i].Direction == direction && this.linkStops[i].Platform == platform && this.linkStops[i].Link.IsValid && this.linkStops[i].Link.State != LinkState.MOTHBALLED && !this.linkStops[i].Link.IsPendingMothball && this.linkStops[i] != stop && this.linkStops[i].IsPlatformInitialized && !(this.linkStops[i].Link is Terminator))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x000556FC File Offset: 0x000538FC
	public List<int> GetAvailablePlatforms(LinkStop stop, CardinalDirection direction)
	{
		List<int> list = new List<int>(3);
		list.Add(0);
		if (stop.Link.Line.Index == -1)
		{
			return list;
		}
		for (int i = 1; i < 3; i++)
		{
			list.Add((i + 1) / 2 * ((i % 2 == 0) ? (-1) : 1));
		}
		foreach (LinkStop linkStop in this.linkStops)
		{
			if (linkStop.Direction == direction && linkStop.Link.IsValid && linkStop.Link.State != LinkState.MOTHBALLED && linkStop != stop && linkStop.IsPlatformInitialized && linkStop.Link.IsValid && (!(linkStop.Link is Terminator) || linkStop.Link.Line != stop.Link.Line))
			{
				list.Remove(linkStop.Platform);
				if (linkStop.Link.IsPendingMothball)
				{
					list.Insert(0, linkStop.Platform);
				}
			}
		}
		LinkStop linkStop2;
		if (stop.Link.Start == stop)
		{
			linkStop2 = ((stop.Link.PreviousLink != null) ? stop.Link.PreviousLink.End : null);
		}
		else
		{
			linkStop2 = ((stop.Link.NextLink != null) ? stop.Link.NextLink.Start : null);
		}
		if (linkStop2 != null && direction == Direction.Opposite(linkStop2.Direction))
		{
			int num = -linkStop2.Platform;
			if (list.Contains(num))
			{
				list.Remove(num);
				list.Insert(0, num);
			}
		}
		if (stop.OtherStop.Station != null)
		{
			foreach (LinkStop linkStop3 in this.linkStops)
			{
				if (linkStop3 != stop && linkStop3.Link.State != LinkState.MOTHBALLED && !linkStop3.Link.IsPendingMothball && linkStop3.OtherStop.Station == stop.OtherStop.Station && linkStop3.Direction == stop.Direction && linkStop3.OtherStop.Direction == stop.OtherStop.Direction && stop.OtherStop.IsPlatformInitialized && linkStop3.OtherStop.IsPlatformInitialized)
				{
					int num2 = linkStop3.OtherStop.Platform - stop.OtherStop.Platform;
					if (Mathf.Abs(num2) <= 1)
					{
						int num3 = linkStop3.Platform - num2;
						if (list.Contains(num3))
						{
							list.Remove(num3);
							list.Add(num3);
							break;
						}
					}
				}
			}
		}
		if (stop.IsPlatformInitialized && list.Contains(stop.Platform))
		{
			list.Remove(stop.Platform);
			list.Insert(0, stop.Platform);
		}
		return list;
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x00055A14 File Offset: 0x00053C14
	public float DistanceToPoint(Vector2 globalPoint)
	{
		return Mathf.Max(0f, (globalPoint - this.Position).magnitude - 25f);
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x00055A48 File Offset: 0x00053C48
	public void HandleThemeChanged()
	{
		this.UpdateColor();
		if (this.warning != null)
		{
			this.warning.HandleThemeChanged(this.City.Theme);
		}
		if (this.expiryTimer != null)
		{
			this.expiryTimer.HandleThemeChanged();
		}
		if (this.stationPreviewGeo != null)
		{
			this.stationPreviewGeo.color = this.City.Theme.StationPreviewColor;
		}
	}

	// Token: 0x17000412 RID: 1042
	// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x00055AB4 File Offset: 0x00053CB4
	public float BackgroundFade
	{
		set
		{
			this.backgroundFade = value;
			this.UpdateColor();
		}
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x00055AC4 File Offset: 0x00053CC4
	private void UpdateColor()
	{
		if (this.stationGeo == null)
		{
			return;
		}
		CircadianColor backgroundColor = ThemeDatabase.Instance["Menu"].BackgroundColor;
		FInstancedGeoSprite sprite = this.stationGeo.Sprite;
		if (sprite != null)
		{
			sprite.secondaryColor = Color32.Lerp(this.Theme.StationColor.InternalColor, backgroundColor, this.backgroundFade);
			if (this.IsDisabled)
			{
				sprite.color = Color32.Lerp(global::UI.Constants.DIM_GREY, this.City.Theme.BackgroundColor, this.backgroundFade);
			}
			else
			{
				sprite.color = Color32.Lerp(this.Theme.StationColor.OutlineColor, backgroundColor, this.backgroundFade);
			}
		}
		for (int i = 0; i < this.previewGeoContainer.GetChildCount(); i++)
		{
			FGeoSprite fgeoSprite = this.previewGeoContainer.GetChildAt(i) as FGeoSprite;
			if (fgeoSprite != null)
			{
				fgeoSprite.color = Color32.Lerp(this.Theme.StationColor.OutlineColor, backgroundColor, this.backgroundFade);
			}
		}
		for (int j = 0; j < this.peeps.Count; j++)
		{
			this.peeps.GetPeep(j).Color = this.Theme.PeepColor;
		}
		if (this.expiryTimer != null)
		{
			this.expiryTimer.HandleThemeChanged();
		}
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x00055C39 File Offset: 0x00053E39
	public void HandleTouchBegan(Game game, Vector2 position)
	{
		if (!game.IsEditModeActive)
		{
			game.LineBuilder.HandleStationTouchBegan(this, position);
			return;
		}
		game.StationEditor.HandleStationTouchBegan(this, position);
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchMoved(Game game, Vector2 position)
	{
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchEnded(Game game, Vector2 position)
	{
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x00055C5E File Offset: 0x00053E5E
	public void HandleTouchOver(Game game, Vector2 position)
	{
		game.LineBuilder.HandleStationTouchOver(this);
		game.AssetBuilder.HandleStationTouchOver(this);
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x00055C78 File Offset: 0x00053E78
	public void HandleTouchOut(Game game, Vector2 position)
	{
		game.LineBuilder.HandleStationTouchOut(this);
		game.AssetBuilder.HandleStationTouchOut(this);
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x00055C92 File Offset: 0x00053E92
	public void HandleSingleTap(Game game)
	{
		if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
		{
			if (DevStationView.Instance.Station == this)
			{
				DevStationView.Instance.Station = null;
				return;
			}
			DevStationView.Instance.Station = this;
		}
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleDoubleTap(Game game)
	{
	}

	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool OnlyTouchOnMove
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00055CD0 File Offset: 0x00053ED0
	public void ClearConnections()
	{
		this.outboundConnections.Clear();
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00055CE0 File Offset: 0x00053EE0
	public AStarConnection AddConnection(Station end, Link link, Train train)
	{
		AStarConnection astarConnection = new AStarConnection(this, end, link, train);
		int num = this.outboundConnections.BinarySearch(astarConnection);
		if (num < 0)
		{
			num = ~num;
		}
		this.outboundConnections.Insert(num, astarConnection);
		return astarConnection;
	}

	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00055D19 File Offset: 0x00053F19
	public int ConnectionCount
	{
		get
		{
			return this.outboundConnections.Count;
		}
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00055D26 File Offset: 0x00053F26
	public AStarConnection GetConnection(int index)
	{
		return this.outboundConnections[index];
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x00055D34 File Offset: 0x00053F34
	public AStarConnection GetConnection(Station toStation, Train onTrain)
	{
		AStarConnection astarConnection = null;
		for (int i = 0; i < this.outboundConnections.Count; i++)
		{
			AStarConnection astarConnection2 = this.outboundConnections[i];
			if (astarConnection2.Link.Line.Index > onTrain.Line.Index)
			{
				break;
			}
			if (astarConnection2.End == toStation && astarConnection2.Train == onTrain && (astarConnection == null || astarConnection.Id > astarConnection2.Id))
			{
				astarConnection = astarConnection2;
			}
		}
		return astarConnection;
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x00055DAC File Offset: 0x00053FAC
	public AStarConnection GetConnection(Link onLink, Train onTrain)
	{
		AStarConnection astarConnection = null;
		for (int i = 0; i < this.outboundConnections.Count; i++)
		{
			AStarConnection astarConnection2 = this.outboundConnections[i];
			if (astarConnection2.Link.Line.Index > onTrain.Line.Index)
			{
				break;
			}
			if (astarConnection2.Link == onLink && astarConnection2.Train == onTrain && (astarConnection == null || astarConnection.Id > astarConnection2.Id))
			{
				astarConnection = astarConnection2;
			}
		}
		return astarConnection;
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x00055E24 File Offset: 0x00054024
	public void DebugLogConnections()
	{
		for (int i = 0; i < this.outboundConnections.Count; i++)
		{
		}
	}

	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00055E47 File Offset: 0x00054047
	public List<LinkStop> LinkStops
	{
		get
		{
			return this.linkStops;
		}
	}

	// Token: 0x17000416 RID: 1046
	// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00055E4F File Offset: 0x0005404F
	public bool IsInsideObstacle
	{
		get
		{
			return this.isInsideObstacle && this.city.Definition.IsUgc;
		}
	}

	// Token: 0x17000417 RID: 1047
	// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00055E6B File Offset: 0x0005406B
	// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00055E74 File Offset: 0x00054074
	public Vector2 Position
	{
		get
		{
			return this.position;
		}
		set
		{
			this.position = value;
			this.geoContainer.SetPosition(this.position);
			this.previewGeoContainer.SetPosition(this.position);
			this.peeps.SetPosition(this.PeepContainerPosition);
			float num = Mathf.Sqrt((this.City.CityCentre - this.position).magnitude);
			num = Mathf.Clamp(num, global::Constants.StationMinCentrality, global::Constants.StationMaxCentrality);
			this.centrality = global::Constants.StationMinCentralityScale + (global::Constants.StationMaxCentralityScale - global::Constants.StationMinCentralityScale) * ((num - global::Constants.StationMinCentrality) / (global::Constants.StationMaxCentrality - global::Constants.StationMinCentrality));
			if (this.city.Definition.IsUgc)
			{
				if (this.city.IsPointInObstacle(this.position))
				{
					this.isInsideObstacle = true;
				}
				else
				{
					this.isInsideObstacle = false;
				}
			}
			if (this.ferryDirections == null && this.city.Definition.HasFerries)
			{
				for (int i = 0; i < 8; i++)
				{
					CardinalDirection cardinalDirection = (CardinalDirection)i;
					Vector2 vector = this.position + Direction.ToVector(cardinalDirection) * 12f;
					if (this.city.IsPointInObstacle(vector))
					{
						bool flag = false;
						float num2 = -1f;
						for (int j = 0; j < 2; j++)
						{
							Vector2 vector2 = this.position + Direction.ToVector(Direction.Rotate(cardinalDirection, (j == 0) ? (-1) : 1)) * 12f;
							if (this.city.GetFirstCrossing(new LineSegment(vector, vector2), out num2))
							{
								flag |= num2 < 0.5f;
							}
						}
						if (!flag)
						{
							if (this.ferryDirections == null)
							{
								this.ferryDirections = new List<CardinalDirection>();
							}
							this.ferryDirections.Add(cardinalDirection);
						}
					}
				}
			}
		}
	}

	// Token: 0x17000418 RID: 1048
	// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00056049 File Offset: 0x00054249
	// (set) Token: 0x06000ECE RID: 3790 RVA: 0x00056040 File Offset: 0x00054240
	public string Tag
	{
		get
		{
			return this.tag;
		}
		set
		{
			this.tag = value;
		}
	}

	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00056051 File Offset: 0x00054251
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00056059 File Offset: 0x00054259
	public City City
	{
		get
		{
			return this.city;
		}
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x00056061 File Offset: 0x00054261
	public void OnMessageShow()
	{
		this.stationGeo.IsTipTarget = true;
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x0005606F File Offset: 0x0005426F
	public void OnMessageHide()
	{
		this.stationGeo.IsTipTarget = false;
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00056080 File Offset: 0x00054280
	public void ScheduleTypeChange(StationType type, int hour)
	{
		float num = this.city.SyncTimeWithAudio(hour, AudioPulseType.Master, AudioEventType.StationMutate, type, false);
		if (num <= this.City.Clock.Time)
		{
			this.Type = type;
			this.scheduledType = type;
			this.scheduledTypeChangeTime = -1f;
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.StationMutate, this, this.scheduledType));
			this.hasScheduledMutateAudioEvent = true;
			return;
		}
		this.scheduledType = type;
		this.scheduledTypeChangeTime = num;
	}

	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0005610B File Offset: 0x0005430B
	public StationType ScheduledType
	{
		get
		{
			return this.scheduledType;
		}
	}

	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00056113 File Offset: 0x00054313
	public float ScheduledTypeChangeTime
	{
		get
		{
			return this.scheduledTypeChangeTime;
		}
	}

	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x0005611B File Offset: 0x0005431B
	public bool CanBeConnected
	{
		get
		{
			return !this.pendingDeletion && this.IsActive;
		}
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x00056130 File Offset: 0x00054330
	public void SetType(StationType newType, bool tween = true)
	{
		if (this.type == newType)
		{
			return;
		}
		this.peeps.RemovePeepsOfType(newType);
		FStationSprite stationSprite = GeoFactory.Instance.GetStationSprite(this.Theme, newType, this.City.Layer, this.City.IsPreview);
		this.type = newType;
		this.typeIndex = StationTypes.GetIndexForStationType(this.type);
		if (tween && this.IsActive)
		{
			this.stationGeo.ScaleOut(0.45f, 0f);
			float num = 0.35999998f;
			this.stationGeo = stationSprite;
			this.TweenIn();
			this.geoContainer.AddChild(this.stationGeo);
			this.DoAlert(num);
		}
		else
		{
			this.stationGeo.RemoveFromContainer();
			this.stationGeo = stationSprite;
			this.geoContainer.AddChild(this.stationGeo);
		}
		this.peepSpawns.Clear();
		if (this.currentDay == this.City.Clock.Day)
		{
			this.currentDay = this.City.Clock.Day - 1;
		}
		this.City.DirtyConnectivity();
	}

	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00056249 File Offset: 0x00054449
	// (set) Token: 0x06000EDA RID: 3802 RVA: 0x00056251 File Offset: 0x00054451
	public StationType Type
	{
		get
		{
			return this.type;
		}
		set
		{
			this.SetType(value, true);
		}
	}

	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0005625B File Offset: 0x0005445B
	public StationTypeIndex TypeIndex
	{
		get
		{
			return this.typeIndex;
		}
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00056263 File Offset: 0x00054463
	public StationType OriginalType
	{
		get
		{
			return this.originalType;
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x06000EDD RID: 3805 RVA: 0x0005626B File Offset: 0x0005446B
	public float Centrality
	{
		get
		{
			return this.centrality;
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00056274 File Offset: 0x00054474
	private float PeepSpawnScale
	{
		get
		{
			float num = this.City.PeepSpawnScale * this.centrality;
			if (this.City.DoesServiceAffectPeepSpawns)
			{
				num *= this.service + (this.ArePeepSpawnsBoosted ? global::Constants.SandboxBoostedPeepSpawnMultiplier : 0f);
			}
			return num;
		}
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x06000EDF RID: 3807 RVA: 0x000562C0 File Offset: 0x000544C0
	// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x000562C8 File Offset: 0x000544C8
	public bool ArePeepSpawnsBoosted { get; set; }

	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x000562D1 File Offset: 0x000544D1
	public Theme Theme
	{
		get
		{
			return this.City.Theme;
		}
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x000562DE File Offset: 0x000544DE
	public float Scale
	{
		get
		{
			return Mathf.Max(this.geoContainer.scale, this.stationGeo.scale);
		}
	}

	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00056324 File Offset: 0x00054524
	// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x000562FB File Offset: 0x000544FB
	public float InterchangeScale
	{
		get
		{
			return this.interchangeScale;
		}
		set
		{
			if (this.interchangeScale != value)
			{
				this.interchangeScale = value;
				this.UpdateScale();
				this.peeps.SetPosition(this.PeepContainerPosition);
			}
		}
	}

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00056344 File Offset: 0x00054544
	// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x0005632C File Offset: 0x0005452C
	public float WarningScale
	{
		get
		{
			return this.warningScale;
		}
		set
		{
			if (this.warningScale != value)
			{
				this.warningScale = value;
				this.UpdateScale();
			}
		}
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0005634C File Offset: 0x0005454C
	public void UpdateScale()
	{
		this.geoContainer.scale = this.InterchangeScale * this.WarningScale * this.City.StationZoomScale * this.TweenScale;
		this.peeps.SetPosition(this.PeepContainerPosition);
		if (this.highlight != null)
		{
			this.highlight.UpdateScale((1f + (this.InterchangeScale - 1f) * 0.71f) * this.WarningScale * this.City.StationZoomScale * this.TweenScale);
		}
	}

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x000563DA File Offset: 0x000545DA
	// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x000563E2 File Offset: 0x000545E2
	public float TweenScale
	{
		get
		{
			return this.tweenScale;
		}
		set
		{
			this.tweenScale = value;
			this.UpdateScale();
		}
	}

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x06000EEA RID: 3818 RVA: 0x000563F1 File Offset: 0x000545F1
	public int PeepCount
	{
		get
		{
			return this.peeps.Count;
		}
	}

	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x06000EEB RID: 3819 RVA: 0x000563FE File Offset: 0x000545FE
	public int PeepCapacity
	{
		get
		{
			if (this.isInvincible)
			{
				return 99999;
			}
			if (this.IsInterchange)
			{
				return this.City.Definition.InterchangeCapacity;
			}
			return this.City.Definition.StationCapacity;
		}
	}

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00056437 File Offset: 0x00054637
	public int NumPeepsOverCapacity
	{
		get
		{
			return Math.Max(0, this.PeepCount - this.PeepCapacity);
		}
	}

	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x06000EED RID: 3821 RVA: 0x0005644C File Offset: 0x0005464C
	public float ExpiryTimerCompletion
	{
		get
		{
			if (this.expiryTimer != null)
			{
				return this.expiryTimer.Completion;
			}
			return 0f;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00056467 File Offset: 0x00054667
	public bool HasOvercrowded
	{
		get
		{
			return this.expiryTimer != null && this.expiryTimer.Expired;
		}
	}

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0005647E File Offset: 0x0005467E
	public HashSet<StationType> PeepTypes
	{
		get
		{
			return this.peeps.PeepTypes;
		}
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0005648C File Offset: 0x0005468C
	public bool IsConnectedToLine(Line line)
	{
		for (int i = 0; i < this.linkStops.Count; i++)
		{
			if (this.linkStops[i].Link.State != LinkState.MOTHBALLED && this.linkStops[i].Link.Line == line)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x000564E4 File Offset: 0x000546E4
	public int LineCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.linkStops.Count; i++)
			{
				if (this.linkStops[i].Link.State != LinkState.MOTHBALLED)
				{
					Line line = this.linkStops[i].Link.Line;
					bool flag = true;
					for (int j = 0; j < i; j++)
					{
						if (this.linkStops[j].Link.State != LinkState.MOTHBALLED && this.linkStops[j].Link.Line == line)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00056594 File Offset: 0x00054794
	public List<Line> Lines
	{
		get
		{
			List<Line> list = new List<Line>();
			for (int i = 0; i < this.linkStops.Count; i++)
			{
				if (this.linkStops[i].Link.State != LinkState.MOTHBALLED)
				{
					Line line = this.linkStops[i].Link.Line;
					bool flag = true;
					for (int j = 0; j < i; j++)
					{
						if (this.linkStops[j].Link.State != LinkState.MOTHBALLED && this.linkStops[j].Link.Line == line)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(line);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00056648 File Offset: 0x00054848
	public bool IsPort
	{
		get
		{
			return this.ferryDirections != null;
		}
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00056653 File Offset: 0x00054853
	public bool IsInterchange
	{
		get
		{
			return this.isInterchange;
		}
	}

	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x0005665C File Offset: 0x0005485C
	public bool IsTrainAtStation
	{
		get
		{
			for (int i = 0; i < this.linkStops.Count; i++)
			{
				if (this.linkStops[i].Link.Line.IsTrainAtStation(this))
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x000566A0 File Offset: 0x000548A0
	public float GetHeuristic(StationTypeIndex goalType)
	{
		if (this.cachedHeuristicValues.Count > goalType - StationTypeIndex.CIRCLE)
		{
			return this.cachedHeuristicValues[goalType - StationTypeIndex.CIRCLE];
		}
		return this.CalculateHeuristic(goalType);
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x000566C8 File Offset: 0x000548C8
	private float CalculateHeuristic(StationTypeIndex goalType)
	{
		if (this.TypeIndex == goalType)
		{
			return 0f;
		}
		float num = -1f;
		List<Station> stationsOfType = this.City.GetStationsOfType(goalType);
		if (stationsOfType.Count == 0)
		{
			return -1f;
		}
		for (int i = 0; i < stationsOfType.Count; i++)
		{
			Station station = stationsOfType[i];
			float sqrMagnitude = (this.Position - station.Position).sqrMagnitude;
			if (num == -1f || sqrMagnitude < num)
			{
				num = sqrMagnitude;
			}
		}
		float num2 = -1f;
		for (int j = 0; j < this.linkStops.Count; j++)
		{
			Line line = this.linkStops[j].Link.Line;
			for (int k = 0; k < line.TrainCount; k++)
			{
				Train train = line.GetTrain(k);
				if (num2 == -1f || train.Definition.Speed > num2)
				{
					num2 = train.Definition.Speed;
				}
			}
		}
		if (num2 == -1f)
		{
			return num;
		}
		return (float)Math.Sqrt((double)num) / num2;
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x000567E0 File Offset: 0x000549E0
	public void UpdateHeuristicCache()
	{
		if (this.cachedHeuristicValues.Count < StationTypes.validStationTypeIndices.Length)
		{
			for (int i = this.cachedHeuristicValues.Count; i <= StationTypes.validStationTypeIndices.Length; i++)
			{
				this.cachedHeuristicValues.Add(0f);
			}
		}
		for (int j = 0; j < StationTypes.validStationTypeIndices.Length; j++)
		{
			StationTypeIndex stationTypeIndex = StationTypes.validStationTypeIndices[j];
			this.cachedHeuristicValues[j] = this.CalculateHeuristic(stationTypeIndex);
		}
	}

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x0005685C File Offset: 0x00054A5C
	public List<Station> Neighbours
	{
		get
		{
			Station.neighbours.Clear();
			for (int i = 0; i < this.outboundConnections.Count; i++)
			{
				Station end = this.outboundConnections[i].End;
				if (!Station.neighbours.Contains(end))
				{
					Station.neighbours.Add(end);
				}
			}
			return Station.neighbours;
		}
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x000568B8 File Offset: 0x00054AB8
	public StationArchive CreateArchive()
	{
		StationArchive stationArchive = new StationArchive();
		stationArchive.Id = this.Id;
		stationArchive.OriginalType = this.originalType;
		stationArchive.ScheduledType = this.scheduledType;
		stationArchive.ScheduledTypeChangeTime = this.scheduledTypeChangeTime;
		stationArchive.Position = this.Position;
		stationArchive.PendingDeletion = this.pendingDeletion;
		stationArchive.ArePeepSpawnsBoosted = this.ArePeepSpawnsBoosted;
		stationArchive.AreSpawnsSuppressed = this.AreSpawnsSuppressed;
		if (this.expiryTimer != null)
		{
			stationArchive.IsOvercrowding = true;
			stationArchive.OvercrowdTimer = this.expiryTimer.Time;
		}
		stationArchive.ActiveHour = this.ActiveHour;
		stationArchive.IsInterchange = this.IsInterchange;
		for (int i = 0; i < this.PeepCount; i++)
		{
			stationArchive.AddPeep(this.GetPeep(i).CreateArchive(-1));
		}
		if (this.ferryDirections != null)
		{
			for (int j = 0; j < this.ferryDirections.Count; j++)
			{
				stationArchive.AddFerryDirection(this.ferryDirections[j]);
			}
		}
		if (this.City.Game != null && this.City.Game.Mode == GameMode.SANDBOX)
		{
			stationArchive.ActiveHour = -1;
		}
		return stationArchive;
	}

	// Token: 0x17000435 RID: 1077
	// (get) Token: 0x06000EFB RID: 3835 RVA: 0x000569DF File Offset: 0x00054BDF
	// (set) Token: 0x06000EFC RID: 3836 RVA: 0x000569E8 File Offset: 0x00054BE8
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (this.isVisible == value)
			{
				return;
			}
			this.isVisible = value;
			if (this.isVisible)
			{
				this.city.CityLayer.DynamicStationLayer.AddChild(this.peeps);
				this.city.CityLayer.StationLayer.AddChild(this.geoContainer);
				return;
			}
			this.peeps.RemoveFromContainer();
			this.geoContainer.RemoveFromContainer();
			this.previewGeoContainer.RemoveFromContainer();
		}
	}

	// Token: 0x17000436 RID: 1078
	// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00056A66 File Offset: 0x00054C66
	public bool IsGhost
	{
		get
		{
			return this.isGhost;
		}
	}

	// Token: 0x17000437 RID: 1079
	// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00056A6E File Offset: 0x00054C6E
	// (set) Token: 0x06000EFF RID: 3839 RVA: 0x00056A76 File Offset: 0x00054C76
	public bool IsDisabled
	{
		get
		{
			return this.isDisabled;
		}
		set
		{
			if (this.isDisabled == value)
			{
				return;
			}
			this.isDisabled = value;
			this.HandleThemeChanged();
		}
	}

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00056A8F File Offset: 0x00054C8F
	// (set) Token: 0x06000F01 RID: 3841 RVA: 0x00056A9C File Offset: 0x00054C9C
	public float rotation
	{
		get
		{
			return this.geoContainer.rotation;
		}
		set
		{
			this.geoContainer.rotation = value;
			this.previewGeoContainer.rotation = value;
			this.peeps.rotation = value;
			this.peeps.SetPosition(this.PeepContainerPosition);
		}
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x00056AD4 File Offset: 0x00054CD4
	public void AddRandomPeep(bool instantly = false)
	{
		StationType stationType = StationDatabase.Instance.GetStationSchedule(this.Type).WeightedRandomPeepType(this.City);
		if (stationType == StationType.NONE)
		{
			List<StationType> list = new List<StationType>();
			for (int i = 0; i < this.City.StationCount; i++)
			{
				StationType stationType2 = this.City.GetStation(i).Type;
				if (stationType2 != this.Type)
				{
					list.Add(stationType2);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			stationType = list[RXRandom.Int(list.Count)];
		}
		if (stationType == this.Type)
		{
			stationType = this.Type + 1;
		}
		if (instantly)
		{
			this.AddPeep(new Peep(this.city.Theme, stationType, this.city.NextPeepId));
			return;
		}
		int num = Mathf.CeilToInt(this.City.Clock.GetAbsoluteHour(0f)) + 1;
		float num2 = (float)num * 0.8333333f;
		int num3 = 0;
		while (num3 < this.peepSpawns.Count && this.peepSpawns[num3].AudioScheduleTime < num2)
		{
			num3++;
		}
		this.peepSpawns.Insert(num3, new PeepSpawn(this.City, stationType, num));
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x00056C08 File Offset: 0x00054E08
	public override string ToString()
	{
		return string.Format("[Station: Type={0}, Position={1}]", this.Type, this.Position);
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x00056C2C File Offset: 0x00054E2C
	private void GenerateGeo(Theme theme)
	{
		this.geoContainer.RemoveAllChildren();
		if (this.isGhost)
		{
			return;
		}
		this.stationGeo = GeoFactory.Instance.GetStationSprite(theme, this.Type, this.City.Layer, this.City.IsPreview);
		this.geoContainer.AddChild(this.stationGeo);
		this.stationPreviewGeo = GeoFactory.Instance.GetStationPreviewSprite(theme.StationPreviewColor, StationType.CIRCLE, Main.Instance.Scene.StationPartitionId, 0);
		this.previewGeoContainer.AddChild(this.stationPreviewGeo);
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x00056CC8 File Offset: 0x00054EC8
	private void SetContainerPartitionId(FContainer container, int partitionId)
	{
		for (int i = 0; i < container.GetChildCount(); i++)
		{
			FFacetNode ffacetNode = container.GetChildAt(i) as FFacetNode;
			if (ffacetNode != null)
			{
				ffacetNode.partitionId = partitionId;
			}
		}
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x00056D00 File Offset: 0x00054F00
	private void UpdateWarning(TimeInterval time)
	{
		bool flag = this.PeepCapacity > 0 && this.peeps.Count > this.PeepCapacity;
		bool flag2 = this.unconnectedWarning || flag;
		if (this.City.Game != null)
		{
			flag2 = flag2 && this.City.Game.DoStationsOvercrowd;
		}
		if (flag2)
		{
			this.warningPeriod = (flag ? 1 : 6);
			if (this.warning == null)
			{
				this.warning = new StationWarning(this);
			}
			Rect visibleRect = this.city.VisibleRect;
			float num = Vector2.Distance(visibleRect.center, this.position);
			if (num != 0f)
			{
				num *= 0.75f;
			}
			if (visibleRect.Contains(this.position))
			{
				this.warning.IsOffScreen = false;
			}
			else
			{
				this.warning.IsOffScreen = true;
				this.warning.SetDistanceScale(num);
			}
			this.warning.IsActive = true;
			this.WarningScale = this.warning.StationScale;
			return;
		}
		if (this.warning != null)
		{
			this.warning.IsActive = false;
			this.WarningScale = this.warning.StationScale;
		}
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x00056E28 File Offset: 0x00055028
	public int GetPendingPeepCount(StationType peepType)
	{
		int num = 0;
		for (int i = 0; i < this.peepSpawns.Count; i++)
		{
			if ((this.peepSpawns[i].PeepType & peepType) != StationType.NONE)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x00056E68 File Offset: 0x00055068
	private void UpdatePeepSpawns()
	{
		if (this.AreSpawnsSuppressed)
		{
			return;
		}
		int day = this.City.Clock.Day;
		if (day > this.currentDay)
		{
			this.currentDay = day;
			List<PeepSpawn> list = StationDatabase.Instance.GetStationSchedule(this.Type).CreateSpawns(this.City, this.PeepSpawnScale);
			this.peepSpawns.AddRange(list);
		}
		float time = this.City.Clock.Time;
		int i = 0;
		while (i < this.peepSpawns.Count)
		{
			if (this.peepSpawns[i].IsScheduled && time >= this.peepSpawns[i].Time)
			{
				Peep peep = this.peepSpawns[i].GetPeep(this.City);
				peep.Pop();
				this.AddPeep(peep);
				this.city.RecordPeepSpawn();
				this.peepSpawns.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x00056F60 File Offset: 0x00055160
	private int CalculatePeepAlpha(int peepIndex)
	{
		if (this.PeepCapacity <= 0 || peepIndex < this.PeepCapacity)
		{
			return 255;
		}
		int num = this.PeepCapacity - 1;
		int num2 = this.PeepCapacity + this.City.Definition.StationCapacity * 2 + 1;
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			num2 = this.peeps.VisibleRowCount * this.peeps.ColumnCount + 1;
		}
		if (peepIndex >= num2)
		{
			return 0;
		}
		return (int)((1f - (float)(peepIndex - num) / (float)(num2 - num)) * 255f);
	}

	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00056FEF File Offset: 0x000551EF
	public float Service
	{
		get
		{
			return this.service;
		}
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x00056FF8 File Offset: 0x000551F8
	private void AdjustServiceForPeepPickup(Peep peep)
	{
		if (this.city.Game == null || this.city.Game.DoesPeepPickupAffectService)
		{
			if (peep.VisitedStationsCount <= 1)
			{
				this.AdjustService(global::Constants.PeepFirstPickupServiceDelta);
				return;
			}
			this.AdjustService(global::Constants.PeepSubsequentPickupServiceDelta);
		}
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x00057044 File Offset: 0x00055244
	private void AdjustServiceForPeepAbandoningStation(Peep peep)
	{
		this.AdjustService(global::Constants.PeepAbandonStationServiceDelta);
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x00057054 File Offset: 0x00055254
	private void AdjustServiceForDecay(TimeInterval time)
	{
		if (!Station.calculatedDecayConstant)
		{
			Station.decayConstant = -Station.DecayFunction(0.9f);
			Station.calculatedDecayConstant = true;
		}
		float num = Mathf.Max(0f, Station.DecayFunction((float)this.PeepCount) * time.ScaledDelta);
		this.AdjustService(-num);
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x000570A4 File Offset: 0x000552A4
	private void AdjustService(float delta)
	{
		if (delta >= 0f)
		{
			this.service += delta;
		}
		else
		{
			float num = Mathf.Clamp(this.service - global::Constants.MinService, 0f, 1f);
			this.service += delta * (num * num);
		}
		this.service = Mathf.Clamp(this.service, global::Constants.MinService, this.city.MaxService);
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x00057118 File Offset: 0x00055318
	private static float DecayFunction(float x)
	{
		return Mathf.Sqrt(x) * 0.03f + Station.decayConstant;
	}

	// Token: 0x040007CA RID: 1994
	private City city;

	// Token: 0x040007CB RID: 1995
	private StationType type;

	// Token: 0x040007CC RID: 1996
	private StationTypeIndex typeIndex;

	// Token: 0x040007CD RID: 1997
	private bool isInterchange;

	// Token: 0x040007CE RID: 1998
	private StationType scheduledType;

	// Token: 0x040007CF RID: 1999
	private float scheduledTypeChangeTime;

	// Token: 0x040007D0 RID: 2000
	private bool hasScheduledMutateAudioEvent;

	// Token: 0x040007D1 RID: 2001
	private StationType originalType;

	// Token: 0x040007D2 RID: 2002
	private int activeHour;

	// Token: 0x040007D3 RID: 2003
	private float activeTime = -1f;

	// Token: 0x040007D4 RID: 2004
	private bool isActive;

	// Token: 0x040007D5 RID: 2005
	private bool hasScheduledSpawnAudioEvent;

	// Token: 0x040007D6 RID: 2006
	private bool isAlertScheduled;

	// Token: 0x040007D7 RID: 2007
	private bool isShowingPreview;

	// Token: 0x040007D8 RID: 2008
	private AbstractGoTween previewTween;

	// Token: 0x040007D9 RID: 2009
	private Vector2 position;

	// Token: 0x040007DA RID: 2010
	private float interchangeScale = 1f;

	// Token: 0x040007DB RID: 2011
	private float warningScale = 1f;

	// Token: 0x040007DC RID: 2012
	private float tweenScale = 1f;

	// Token: 0x040007DD RID: 2013
	private AbstractGoTween interchangeScaleTween;

	// Token: 0x040007DE RID: 2014
	private List<LinkStop> linkStops = new List<LinkStop>();

	// Token: 0x040007DF RID: 2015
	private List<CardinalDirection> ferryDirections;

	// Token: 0x040007E0 RID: 2016
	private FContainer geoContainer = new FContainer();

	// Token: 0x040007E1 RID: 2017
	private FStationSprite stationGeo;

	// Token: 0x040007E2 RID: 2018
	private FContainer previewGeoContainer = new FContainer();

	// Token: 0x040007E3 RID: 2019
	private FInstancedGeoSprite stationPreviewGeo;

	// Token: 0x040007E4 RID: 2020
	private bool isVisible;

	// Token: 0x040007E5 RID: 2021
	private bool isDisabled;

	// Token: 0x040007E6 RID: 2022
	private bool isGhost;

	// Token: 0x040007E7 RID: 2023
	private bool isInsideObstacle;

	// Token: 0x040007E8 RID: 2024
	private float backgroundFade;

	// Token: 0x040007E9 RID: 2025
	private PeepContainer peeps;

	// Token: 0x040007EA RID: 2026
	private float centrality = 1f;

	// Token: 0x040007EB RID: 2027
	private float service = 1f;

	// Token: 0x040007EC RID: 2028
	private List<PeepSpawn> peepSpawns = new List<PeepSpawn>();

	// Token: 0x040007ED RID: 2029
	private int stifledSpawns;

	// Token: 0x040007EE RID: 2030
	private bool areSpawnsSuppressed;

	// Token: 0x040007EF RID: 2031
	private int currentDay;

	// Token: 0x040007F0 RID: 2032
	private bool hasHadBreachTriggered;

	// Token: 0x040007F1 RID: 2033
	private bool wasOverCapacity;

	// Token: 0x040007F3 RID: 2035
	private StationTimer expiryTimer;

	// Token: 0x040007F4 RID: 2036
	private StationWarning warning;

	// Token: 0x040007F5 RID: 2037
	private int warningPulses;

	// Token: 0x040007F6 RID: 2038
	private int warningPeriod = 1;

	// Token: 0x040007F7 RID: 2039
	private float warningTimer = 8f;

	// Token: 0x040007F8 RID: 2040
	private bool unconnectedWarning;

	// Token: 0x040007F9 RID: 2041
	private int lastScheduledHour;

	// Token: 0x040007FA RID: 2042
	private float nextWarningTime = -1f;

	// Token: 0x040007FB RID: 2043
	private bool pendingDeletion;

	// Token: 0x040007FC RID: 2044
	private StationPulse pulse;

	// Token: 0x040007FD RID: 2045
	private List<AStarConnection> outboundConnections = new List<AStarConnection>();

	// Token: 0x040007FE RID: 2046
	private StationHighlight highlight;

	// Token: 0x040007FF RID: 2047
	private string tag;

	// Token: 0x04000800 RID: 2048
	private int id;

	// Token: 0x04000801 RID: 2049
	private static List<Station> neighbours = new List<Station>(32);

	// Token: 0x04000802 RID: 2050
	public bool isInvincible;

	// Token: 0x04000804 RID: 2052
	private List<float> cachedHeuristicValues = new List<float>();

	// Token: 0x04000805 RID: 2053
	private const float decayBaseline = 0.9f;

	// Token: 0x04000806 RID: 2054
	private static float decayConstant = 0f;

	// Token: 0x04000807 RID: 2055
	private static bool calculatedDecayConstant = false;
}
