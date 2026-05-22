using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x020000F9 RID: 249
public class City
{
	// Token: 0x060008AD RID: 2221 RVA: 0x00033887 File Offset: 0x00031A87
	private void InitializeStationSlots()
	{
		this.stations = new Station[128];
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0003389C File Offset: 0x00031A9C
	public City(CityDefinition definition, Randomator randomator, int layer = 0, bool isPreview = false, bool hasPeeps = true)
	{
		if (randomator == null)
		{
			this.randomator = new Randomator();
		}
		else
		{
			this.randomator = randomator;
		}
		this._hasPeeps = hasPeeps;
		this.InitializeStationSlots();
		this.nextStationId = 1;
		this.nextPeepId = 1;
		this.nextLinkId = 1;
		this.nextTrainId = 1;
		this.nextRailcarId = 1;
		this.isPreview = isPreview;
		this.definition = definition;
		this.layer = layer;
		this.cityLayer = new CityLayer();
		this.planner = new CityPlanner(this);
		this.linkErrorSystem = new LinkErrorSystem(this);
		this.GenerateRandomOrigin();
		this.Zoom = 1f;
		for (int i = 0; i < this.definition.ObstacleCount; i++)
		{
			ObstacleDefinition obstacle = this.definition.GetObstacle(i);
			if (!isPreview || !obstacle.IsTransitional)
			{
				Obstacle obstacle2 = new Obstacle(this, obstacle);
				this.obstacles.Add(obstacle2);
				if (obstacle2.IsTransitional)
				{
					obstacle2.IsVisible = false;
				}
			}
		}
		if (definition.Theme.Grid != null)
		{
			this.cityGrid = new CityGrid(this);
			this.CityLayer.ObstacleLayer.AddChild(this.cityGrid);
		}
		if (isPreview)
		{
			this.CityLayer.SetPosition(-definition.PreviewWindow.center * Main.Instance.AspectScale);
			for (int j = 0; j < definition.PreviewStations.Count; j++)
			{
				StationDefinition stationDefinition = definition.PreviewStations[j];
				if (stationDefinition.Position != null)
				{
					this.AddStation(stationDefinition.Type, 0, stationDefinition.Position.Value, false, -1, false).Tag = stationDefinition.Tag;
				}
			}
			for (int k = 0; k < definition.PreviewLines.Count; k++)
			{
				LineDefinition lineDefinition = definition.PreviewLines[k];
				if (lineDefinition.Links.Count >= 2)
				{
					Station stationByTag = this.GetStationByTag(lineDefinition.Links[0].Tag);
					Line line = this.AddLine(stationByTag, lineDefinition.LineIndex, true, null);
					Link link = line[0];
					LinkStopConfiguration linkStopConfiguration = lineDefinition.Links[0].GetConfig(0);
					for (int l = 1; l < lineDefinition.Links.Count; l++)
					{
						link.End.Station = this.GetStationByTag(lineDefinition.Links[l].Tag);
						link.Start.Configuration = linkStopConfiguration;
						link.End.Configuration = lineDefinition.Links[l].GetConfig(0);
						if (l < lineDefinition.Links.Count - 1)
						{
							link = line.AppendLink(link, LineDirection.FORWARDS, true);
							linkStopConfiguration = lineDefinition.Links[l].GetConfig(1);
						}
					}
					line.Start(LineDirection.FORWARDS, null, false, false, false);
				}
			}
		}
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00033BFC File Offset: 0x00031DFC
	public City(Game game, CityArchive archive)
	{
		this.randomator = new Randomator();
		this.InitializeStationSlots();
		this._hasPeeps = true;
		this.isUnarchiving = true;
		this.nextStationId = 1;
		this.nextPeepId = 1;
		this.nextLinkId = 1;
		this.nextTrainId = 1;
		this.nextRailcarId = 1;
		this.game = game;
		this.definition = archive.Definition;
		this.layer = 0;
		this.cityLayer = new CityLayer();
		this.planner = new CityPlanner(this, archive.Planner);
		this.linkErrorSystem = new LinkErrorSystem(this);
		for (int i = 0; i < this.definition.ObstacleCount; i++)
		{
			this.obstacles.Add(new Obstacle(this, this.definition.GetObstacle(i)));
		}
		this.clock.Time = archive.Time;
		this.Origin = archive.Origin;
		for (int j = 0; j < archive.StationCount; j++)
		{
			StationArchive station = archive.GetStation(j);
			if (station.Id >= this.stations.Length)
			{
				global::Metro.Debug.Log("Station Id {0} is greater than max station count {1}", new object[] { station.Id, 128 });
				global::Metro.Debug.Assert(false);
				int nextAvailableStationSlot = this.GetNextAvailableStationSlot();
				station.Id = nextAvailableStationSlot;
			}
			Station station2 = new Station(this, station);
			if (station.Id < this.stations.Length)
			{
				this.stations[station.Id] = station2;
			}
			else
			{
				global::Metro.Debug.Log("This should never happen becuase we should have fixed up bad archive id's above!  Id is set to {0} and max is {1}!", new object[]
				{
					station.Id,
					this.stations.Length
				});
				global::Metro.Debug.Assert(false);
			}
			this.planner.AddDMZ(station2.Position, station2.Type);
			this.nextStationId = Mathf.Max(this.nextStationId, station2.Id + 1);
			for (int k = 0; k < station2.PeepCount; k++)
			{
				Peep peep = station2.GetPeep(k);
				this.nextPeepId = Mathf.Max(this.nextPeepId, peep.Id + 1);
			}
		}
		for (int l = 0; l < archive.LineCount; l++)
		{
			LineArchive line = archive.GetLine(l);
			for (int m = 0; m < line.LinkCount; m++)
			{
				this.nextLinkId = Mathf.Max(this.nextLinkId, line.GetLink(m).Id + 1);
			}
		}
		for (int n = 0; n < archive.LineCount; n++)
		{
			LineArchive line2 = archive.GetLine(n);
			Line line3 = new Line(this, line2);
			this.lines.Add(line3);
			for (int num = 0; num < line3.TrainCount; num++)
			{
				Train train = line3.GetTrain(num);
				this.nextTrainId = Mathf.Max(this.nextTrainId, train.Id + 1);
				for (int num2 = 0; num2 < train.RailcarCount; num2++)
				{
					Railcar railcar = train.GetRailcar(num2);
					this.nextRailcarId = Mathf.Max(this.nextRailcarId, railcar.Id + 1);
					for (int num3 = 0; num3 < railcar.PeepCount; num3++)
					{
						Peep peep2 = railcar.GetPeep(num3);
						this.nextPeepId = Mathf.Max(this.nextPeepId, peep2.Id + 1);
					}
				}
			}
		}
		this.tripCount = archive.TripCount;
		this.DirtyConnectivity();
		if (this.definition.Theme.Grid != null)
		{
			this.cityGrid = new CityGrid(this);
			this.CityLayer.ObstacleLayer.AddChild(this.cityGrid);
		}
		this.isUnarchiving = false;
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0003400B File Offset: 0x0003220B
	public FGeo CollateLineGeo(int lineIndex)
	{
		if (lineIndex < 0 || lineIndex >= this.lines.Count)
		{
			return null;
		}
		return this.lines[lineIndex].CollateGeo();
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00034034 File Offset: 0x00032234
	public FGeo CollateStationFillGeo()
	{
		FGeo fgeo = null;
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null)
			{
				FGeo fillGeo = this.stations[i].FillGeo;
				if (fillGeo != null)
				{
					if (fgeo == null)
					{
						fgeo = fillGeo;
					}
					else
					{
						fgeo.AddGeo(fillGeo);
					}
				}
			}
		}
		return fgeo;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x00034080 File Offset: 0x00032280
	public FGeo CollateStationOutlineGeo()
	{
		FGeo fgeo = null;
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null)
			{
				FGeo outlineGeo = this.stations[i].OutlineGeo;
				if (outlineGeo != null)
				{
					if (fgeo == null)
					{
						fgeo = outlineGeo;
					}
					else
					{
						fgeo.AddGeo(outlineGeo);
					}
				}
			}
		}
		return fgeo;
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x000340CC File Offset: 0x000322CC
	public void RegisterAssets(GameArchive archive = null)
	{
		if (this.game != null)
		{
			this.definition.RegisterUpgrades(this.game.AssetDatabase);
			if (archive != null)
			{
				for (int i = 0; i < archive.TotalAssets.Count; i++)
				{
					int num = archive.TotalAssets[i];
					if (num > 0)
					{
						AssetType assetType = (AssetType)i;
						while (this.game.AssetDatabase.GetTotalAssets(assetType) < num)
						{
							this.game.AssetDatabase.AddAsset(assetType, false);
						}
					}
				}
			}
			this.ConsumeAssets(true);
		}
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x00034154 File Offset: 0x00032354
	public void ResumeAudio()
	{
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null)
			{
				this.stations[i].ResumeAudio();
			}
		}
		for (int j = 0; j < this.lines.Count; j++)
		{
			this.lines[j].ResumeAudio();
		}
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x000341B4 File Offset: 0x000323B4
	public void Start(bool tween = true)
	{
		if (this.game == null || this.game.IsAutoStationSpawningEnabled)
		{
			for (int i = 0; i < this.definition.StationCount; i++)
			{
				StationDefinition station = this.definition.GetStation(i);
				Vector2? position = station.Position;
				Station station2;
				if (position != null)
				{
					station2 = this.AddStation(station.Type, 0, position.Value, tween, -1, station.IsGhost);
					station2.rotation = station.Rotation;
				}
				else
				{
					station2 = this.planner.CreateStation(0, station.Type, true, false, tween, false);
					if (station2 == null)
					{
						station2 = this.planner.CreateStation(0, station.Type, false, false, tween, true);
					}
				}
				if (station2 != null)
				{
					station2.Tag = station.Tag;
					station2.isInvincible = station.IsInvincible;
					if (station.IsInterchange && this.game != null)
					{
						this.game.AssetDatabase.AddAsset(AssetType.Interchange, false);
						station2.ApplyAsset(AssetType.Interchange, true);
					}
				}
			}
			this.CalculateCityCentre();
			if (this.definition.IsUgc && this.definition.PermanentLineDefinitions != null)
			{
				for (int j = 0; j < this.definition.LineCount; j++)
				{
					if (j < this.definition.PermanentLineDefinitions.Count && this.definition.PermanentLineDefinitions[j] != null && this.definition.PermanentLineDefinitions[j].Links.Count >= 2)
					{
						LineDefinition lineDefinition = this.definition.PermanentLineDefinitions[j];
						Station stationByTag = this.GetStationByTag(lineDefinition.Links[0].Tag);
						if (stationByTag != null && lineDefinition.LineIndex <= this.definition.LineCount)
						{
							Line line = this.AddLine(stationByTag, lineDefinition.LineIndex, true, null);
							Link link = line[0];
							LinkStopConfiguration linkStopConfiguration = lineDefinition.Links[0].GetConfig(0);
							for (int k = 1; k < lineDefinition.Links.Count; k++)
							{
								link.End.Station = this.GetStationByTag(lineDefinition.Links[k].Tag);
								link.Start.Configuration = linkStopConfiguration;
								link.End.Configuration = lineDefinition.Links[k].GetConfig(0);
								if (k < lineDefinition.Links.Count - 1)
								{
									link = line.AppendLink(link, LineDirection.FORWARDS, true);
									linkStopConfiguration = lineDefinition.Links[k].GetConfig(1);
								}
							}
							if (lineDefinition.IsLoop)
							{
								line.Start(LineDirection.FORWARDS, line[0], false, false, false);
							}
							else
							{
								line.Start(LineDirection.FORWARDS, null, false, false, false);
							}
							if (this.definition.PermanentLineAssets[j] != null)
							{
								for (int l = 0; l < this.definition.PermanentLineAssets[j].Count; l++)
								{
									line.ApplyAsset(this.definition.PermanentLineAssets[j][l], null, LineDirection.FORWARDS, null, false, true, false);
								}
							}
						}
					}
				}
			}
			if (this.game != null && this.game.IsAutoStationSpawningEnabled)
			{
				this.planner.ScheduleStationSpawns(this.game, -1);
			}
		}
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x0003452C File Offset: 0x0003272C
	public void StartAudio(Menu menu = null, bool isGainDynamic = false)
	{
		AudioLoadout audioLoadout = this.definition.AudioLoadout;
		if (audioLoadout != null)
		{
			this.audioEnvironment = new AudioEnvironment(audioLoadout, this, menu);
			this.audioEnvironment.IsGainDynamic = isGainDynamic;
		}
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x00034562 File Offset: 0x00032762
	public void FadeOutAudio()
	{
		if (this.audioEnvironment != null)
		{
			this.audioEnvironment.FadeOut();
		}
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x00034577 File Offset: 0x00032777
	public void OnPulse(float pulseTime, int pulseStep)
	{
		this.lastPulseTime = pulseTime;
		this.lastPulseStep = pulseStep;
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00034587 File Offset: 0x00032787
	public AudioEnvironment AudioEnvironment
	{
		get
		{
			return this.audioEnvironment;
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x060008BA RID: 2234 RVA: 0x0003458F File Offset: 0x0003278F
	public bool IsAudioMuted
	{
		get
		{
			return this.game != null && this.game.IsAudioMuted;
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x060008BB RID: 2235 RVA: 0x000345A6 File Offset: 0x000327A6
	public bool IsPreview
	{
		get
		{
			return this.isPreview;
		}
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x000345B0 File Offset: 0x000327B0
	public void CalculateCityCentre()
	{
		Vector2 vector = new Vector2(0f, 0f);
		int num = 0;
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null)
			{
				vector += this.stations[i].Position;
				num++;
			}
		}
		this.CityCentre = vector / (float)num;
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x00034614 File Offset: 0x00032814
	public void Release()
	{
		if (this.planner != null)
		{
			this.planner.Release();
			this.planner = null;
		}
		for (int i = 0; i < this.lines.Count; i++)
		{
			this.lines[i].Release();
		}
		this.lines.Clear();
		for (int j = 0; j < this.stations.Length; j++)
		{
			if (this.stations[j] != null)
			{
				this.stations[j].Release();
				this.stations[j] = null;
			}
		}
		for (int k = 0; k < this.obstacles.Count; k++)
		{
			this.obstacles[k].Release();
		}
		this.obstacles.Clear();
		if (this.cityGrid != null)
		{
			this.cityGrid.Release();
			this.cityGrid = null;
		}
		if (this.cityLayer != null)
		{
			this.cityLayer.Release();
			this.cityLayer = null;
		}
		if (this.audioEnvironment != null)
		{
			this.audioEnvironment.Deactivate();
			this.audioEnvironment = null;
		}
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x00034720 File Offset: 0x00032920
	public void Restart()
	{
		this.nextStationId = 1;
		this.nextPeepId = 1;
		this.nextLinkId = 1;
		this.nextTrainId = 1;
		this.nextRailcarId = 1;
		this.hasScheduledStartAudioEvent = false;
		if (this.audioEnvironment != null)
		{
			this.audioEnvironment.Reset();
		}
		this.lastHour = 0;
		for (int i = 0; i < this.lines.Count; i++)
		{
			this.lines[i].Release();
		}
		this.lines.Clear();
		for (int j = 0; j < this.stations.Length; j++)
		{
			if (this.stations[j] != null)
			{
				this.stations[j].Release();
				this.stations[j] = null;
			}
		}
		this.clock.Reset();
		this.planner.Reset();
		this.linkErrorSystem.Reset();
		this.tripCount = 0;
		this.ResetStatistics();
		this.Offset = Vector2.zero;
		this.GenerateRandomOrigin();
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x00034818 File Offset: 0x00032A18
	public void Update(TimeInterval time)
	{
		if (this.game == null || !this.game.IsOver)
		{
			this.clock.Update(time);
		}
		if (this.audioEnvironment != null)
		{
			this.audioEnvironment.Update(time);
		}
		this.linkErrorSystem.Update(this, time);
		for (int i = 0; i < this.lines.Count; i++)
		{
			this.lines[i].UpdateTrainLogic(time);
		}
		int j = 0;
		while (j < this.lines.Count)
		{
			if (!this.lines[j].Update(time))
			{
				this.lines[j].Remove();
			}
			else
			{
				j++;
			}
		}
		for (int k = 0; k < this.stations.Length; k++)
		{
			Station station = this.stations[k];
			if (station != null)
			{
				station.Update(time);
			}
		}
		if (this.game != null && this.game.SpawnNewStations)
		{
			this.planner.Update(time);
		}
		int num = (int)this.clock.Hour;
		if (this.lastHour != num)
		{
			this.lastHour = num;
			this.MeasureHourlyStatistics();
		}
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x0003493C File Offset: 0x00032B3C
	public void RescheduleStationSpawns(int fromHour = -1)
	{
		int num = -1;
		for (int i = this.stations.Length - 1; i >= 0; i--)
		{
			if (this.stations[i] != null && !this.stations[i].IsActive)
			{
				int activeHour = this.stations[i].ActiveHour;
				if (num == -1 || num > activeHour)
				{
					num = activeHour;
				}
				this.planner.RemoveDMZ(this.stations[i].Position);
				this.stations[i].Release();
				this.stations[i] = null;
			}
		}
		this.planner.RescheduleStationSpawns(this.game, (fromHour == -1) ? num : fromHour);
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x000349D8 File Offset: 0x00032BD8
	public void ScheduleAudioEvents(float latency)
	{
		this.Clock.ScheduleAudioEvents(latency);
		if (!this.hasScheduledStartAudioEvent)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.CityStart, this.Clock, 0.5f, 1f, null, -1f));
			this.hasScheduledStartAudioEvent = true;
		}
		for (int i = 0; i < this.stations.Length; i++)
		{
			Station station = this.stations[i];
			if (station != null)
			{
				station.ScheduleAudioEvents(latency, this.pulseCount == 0 && (this.game == null || !this.game.IsPaused), this.game != null && !this.game.IsAudioMuted && this.game.DoStationsDoWarnings);
			}
		}
		for (int j = 0; j < this.lines.Count; j++)
		{
			this.lines[j].ScheduleAudioEvents(latency);
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00034AD3 File Offset: 0x00032CD3
	// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00034ACA File Offset: 0x00032CCA
	public bool IsSchedulingAudioEvents
	{
		get
		{
			return this.isSchedulingAudioEvents && (this.Game == null || this.Game.IsSchedulingAudioEvents);
		}
		set
		{
			this.isSchedulingAudioEvents = value;
		}
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x00034AF4 File Offset: 0x00032CF4
	public void Pulse(TimeInterval time)
	{
		this.LinkErrorSystem.Pulse();
		if (this.game == null || !this.game.IsPaused)
		{
			PeepComplaintAnimPhase peepComplaintAnimPhase = PeepComplaintAnimPhase.None;
			if (this.pulseCount == 0)
			{
				peepComplaintAnimPhase = PeepComplaintAnimPhase.Shout;
			}
			else if (this.pulseCount == 1)
			{
				peepComplaintAnimPhase = PeepComplaintAnimPhase.Jump;
			}
			if (peepComplaintAnimPhase != PeepComplaintAnimPhase.None)
			{
				for (int i = 0; i < this.stations.Length; i++)
				{
					if (this.stations[i] != null)
					{
						this.stations[i].UpdatePeepComplaintAnims(time, peepComplaintAnimPhase);
					}
				}
			}
			this.pulseCount = (this.pulseCount + 1) % 4;
		}
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x00034B79 File Offset: 0x00032D79
	public void MoveTo(Vector2 position, bool canonical = true)
	{
		this.CityLayer.SetPosition(-position * this.CityLayer.scale);
		if (canonical)
		{
			this.canonicalPosition = this.CityLayer.GetPosition();
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00034BB0 File Offset: 0x00032DB0
	public bool AreSpawnsRestricted
	{
		get
		{
			return !this.isUnarchiving && (this.Game == null || this.Game.AreSpawnsRestricted);
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00034BD1 File Offset: 0x00032DD1
	public bool IsStationCapacityLimited
	{
		get
		{
			return this.Game != null && this.Game.IsStationCapacityLimited;
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00034BE8 File Offset: 0x00032DE8
	public int MaxStationOverflow
	{
		get
		{
			if (this.Game == null)
			{
				return 0;
			}
			return this.Game.MaxStationOverflow;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00034BFF File Offset: 0x00032DFF
	public bool DoCarriagesEmbarkInParallel
	{
		get
		{
			return this.Game != null && this.Game.DoCarriagesEmbarkInParallel;
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x060008CA RID: 2250 RVA: 0x00034C16 File Offset: 0x00032E16
	public bool ArePeepsVerbose
	{
		get
		{
			return this.Game != null && this.Game.ArePeepsVerbose;
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x060008CB RID: 2251 RVA: 0x00034C2D File Offset: 0x00032E2D
	public bool DoPeepsExpire
	{
		get
		{
			return this.Game != null && this.Game.DoPeepsExpire;
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x060008CC RID: 2252 RVA: 0x00034C44 File Offset: 0x00032E44
	public bool DoesServiceAffectPeepSpawns
	{
		get
		{
			return this.Game != null && this.Game.DoesServiceAffectPeepSpawns;
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x060008CD RID: 2253 RVA: 0x00034C5B File Offset: 0x00032E5B
	public float MaxService
	{
		get
		{
			if (this.Game == null || this.Game.Mode != GameMode.SANDBOX)
			{
				return Constants.MaxService;
			}
			return Constants.MaxServiceSandbox;
		}
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x060008CE RID: 2254 RVA: 0x00034C80 File Offset: 0x00032E80
	public float PeepSpawnScale
	{
		get
		{
			float num = 1f;
			if (this.game != null)
			{
				num = this.planner.PeepSpawnScale;
			}
			return num * this.Definition.PassengerSpawnScale;
		}
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x060008CF RID: 2255 RVA: 0x00034CB6 File Offset: 0x00032EB6
	public int NextPeepId
	{
		get
		{
			int num = this.nextPeepId;
			this.nextPeepId++;
			return num;
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00034CCC File Offset: 0x00032ECC
	public int NextLinkId
	{
		get
		{
			int num = this.nextLinkId;
			this.nextLinkId++;
			return num;
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00034CE2 File Offset: 0x00032EE2
	public int NextTrainId
	{
		get
		{
			int num = this.nextTrainId;
			this.nextTrainId++;
			return num;
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00034CF8 File Offset: 0x00032EF8
	public int NextRailcarId
	{
		get
		{
			int num = this.nextRailcarId;
			this.nextRailcarId++;
			return num;
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00034D0E File Offset: 0x00032F0E
	// (set) Token: 0x060008D4 RID: 2260 RVA: 0x00034D16 File Offset: 0x00032F16
	public Vector2 Offset
	{
		get
		{
			return this.offset;
		}
		set
		{
			this.offset = value;
			this.Zoom = this.Zoom;
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00034D2B File Offset: 0x00032F2B
	// (set) Token: 0x060008D6 RID: 2262 RVA: 0x00034D34 File Offset: 0x00032F34
	public float Zoom
	{
		get
		{
			return this.zoom;
		}
		set
		{
			this.zoom = value;
			this.CityLayer.SetScale(this.zoom);
			Vector2 vector = this.GetOffsetAtZoom(this.zoom * Main.Instance.AspectScale) * this.zoom * Main.Instance.AspectScale;
			vector += this.offset;
			this.CityLayer.SetPosition(-vector);
			this.canonicalPosition = -vector;
			this.UpdateZoomScales(this.zoom);
		}
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x00034DC4 File Offset: 0x00032FC4
	public void UpdateZoomScales(float cityZoom)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			if (cityZoom < 1f)
			{
				this.StationZoomScale = Mathf.Min((1f / cityZoom - 1f) * 0.5f + 1f, 1.5f);
			}
			else
			{
				this.StationZoomScale = 1f;
			}
			this.PeepZoomScale = 1f + (this.StationZoomScale - 1f) * 0.7f;
			return;
		}
		this.StationZoomScale = 1f;
		this.PeepZoomScale = 1f;
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x00034E54 File Offset: 0x00033054
	public Vector2 GetOffsetAtZoom(float offsetZoom)
	{
		float num = (2048f - this.cityLayer.NativeWidth / offsetZoom) * 0.5f * this.origin.x;
		float num2 = (1536f - this.cityLayer.NativeHeight / offsetZoom) * 0.5f * this.origin.y;
		return new Vector2(num, num2);
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00034EB2 File Offset: 0x000330B2
	// (set) Token: 0x060008DA RID: 2266 RVA: 0x00034EBC File Offset: 0x000330BC
	public float StationZoomScale
	{
		get
		{
			return this.stationZoomScale;
		}
		private set
		{
			if (this.stationZoomScale == value)
			{
				return;
			}
			this.stationZoomScale = value;
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] != null)
				{
					this.stations[i].UpdateScale();
				}
			}
		}
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x060008DB RID: 2267 RVA: 0x00034F04 File Offset: 0x00033104
	// (set) Token: 0x060008DC RID: 2268 RVA: 0x00034F0C File Offset: 0x0003310C
	public float PeepZoomScale { get; private set; }

	// Token: 0x170001F8 RID: 504
	// (set) Token: 0x060008DD RID: 2269 RVA: 0x00034F15 File Offset: 0x00033115
	public float Fade
	{
		set
		{
			this.CityLayer.BackgroundLayer.alpha = (int)(value * 255f);
		}
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x060008DE RID: 2270 RVA: 0x00034F2F File Offset: 0x0003312F
	// (set) Token: 0x060008DF RID: 2271 RVA: 0x00034F37 File Offset: 0x00033137
	public Vector2 Origin
	{
		get
		{
			return this.origin;
		}
		set
		{
			this.origin = value;
			this.Zoom = this.zoom;
		}
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00034F55 File Offset: 0x00033155
	// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00034F4C File Offset: 0x0003314C
	public Vector2 CityCentre { get; set; }

	// Token: 0x060008E2 RID: 2274 RVA: 0x00034F5D File Offset: 0x0003315D
	public void Scroll(Vector2 position)
	{
		this.CityLayer.SetPosition(this.CityLayer.GetPosition() + position);
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00034F7C File Offset: 0x0003317C
	public int GetNextFreeLineIndex(int lineIndex = -1, List<int> allocatedLines = null)
	{
		bool flag = true;
		if (this.Game != null && this.Game.AssetDatabase.GetAvailableAssets(AssetType.Line) <= 0)
		{
			flag = false;
		}
		if (flag)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < this.MaxLineCount; i++)
			{
				list.Add(i);
			}
			for (int j = 0; j < this.lines.Count; j++)
			{
				Line line = this.lines[j];
				if (!line.IsMothballed)
				{
					list.Remove(line.Index);
				}
			}
			if (list.Count > 0 && (lineIndex == -1 || !list.Contains(lineIndex)))
			{
				if (allocatedLines != null)
				{
					for (int k = 0; k < list.Count; k++)
					{
						if (allocatedLines.Contains(list[k]))
						{
							lineIndex = list[k];
							break;
						}
					}
				}
				else
				{
					lineIndex = list[0];
				}
			}
		}
		return lineIndex;
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00035060 File Offset: 0x00033260
	public Line AddLine(Station startStation, int lineIndex = -1, bool isLineAnimated = true, List<int> allocatedLines = null)
	{
		lineIndex = this.GetNextFreeLineIndex(lineIndex, allocatedLines);
		if (lineIndex != -1 && this.Game != null && (!this.Game.AssetDatabase.ConsumeAsset(AssetType.Line, false) || (allocatedLines != null && !allocatedLines.Contains(lineIndex))))
		{
			lineIndex = -1;
		}
		Line line = new Line(this, lineIndex, startStation, isLineAnimated);
		this.lines.Add(line);
		return line;
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x000350C0 File Offset: 0x000332C0
	public Line AddLine(LineArchive lineArchive)
	{
		Line line = new Line(this, lineArchive);
		this.lines.Add(line);
		return line;
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x000350E2 File Offset: 0x000332E2
	public void RemoveLine(Line line)
	{
		this.lines.Remove(line);
		line.Release();
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x000350F8 File Offset: 0x000332F8
	public void RemoveStation(Station station)
	{
		if (station.Id >= 0 && station.Id < this.stations.Length)
		{
			this.stations[station.Id] = null;
		}
		else
		{
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] == station)
				{
					this.stations[i] = null;
					break;
				}
			}
		}
		if (!station.IsActive)
		{
			station.Release();
		}
		foreach (Line line in this.lines)
		{
			line.DirtyTracks();
		}
		this.game.EditModeGrid.GenerateStationCircles(this, true);
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x000351BC File Offset: 0x000333BC
	public void RefreshLoopTerminators()
	{
		for (int i = 0; i < this.lines.Count; i++)
		{
			Line line = this.lines[i];
			if (line.IsLooping)
			{
				line.RefreshTerminators();
			}
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x060008E9 RID: 2281 RVA: 0x000351FA File Offset: 0x000333FA
	public int LineCount
	{
		get
		{
			return this.lines.Count;
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x060008EA RID: 2282 RVA: 0x00035207 File Offset: 0x00033407
	public int DefaultMaxLocomotivesPerLine
	{
		get
		{
			if (this.Game == null)
			{
				return 4;
			}
			return this.Game.MaxLocomotivesPerRoute;
		}
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0003521E File Offset: 0x0003341E
	public int GetMaxLocomotivesPerLine(int lineIndex)
	{
		if (this.Definition.IsUgc && this.Definition.MaxLocomotivesPerLine != null)
		{
			return this.Definition.MaxLocomotivesPerLine[lineIndex];
		}
		return this.DefaultMaxLocomotivesPerLine;
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x060008EC RID: 2284 RVA: 0x00035252 File Offset: 0x00033452
	public int MaxLineCount
	{
		get
		{
			return this.definition.LineCount;
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x0003525F File Offset: 0x0003345F
	public Line GetLine(int index)
	{
		return this.lines[index];
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x00035270 File Offset: 0x00033470
	public Line GetLineByIndex(int index)
	{
		for (int i = 0; i < this.lines.Count; i++)
		{
			if (!this.lines[i].IsMothballed && this.lines[i].Index == index)
			{
				return this.lines[i];
			}
		}
		return null;
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x060008EF RID: 2287 RVA: 0x000352C8 File Offset: 0x000334C8
	public Line SelectedLine
	{
		get
		{
			for (int i = 0; i < this.lines.Count; i++)
			{
				if (this.lines[i].IsSelected)
				{
					return this.lines[i];
				}
			}
			return null;
		}
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0003530C File Offset: 0x0003350C
	public bool GetCrossingPosition(out Vector2 crossingPosition)
	{
		for (int i = 0; i < this.lines.Count; i++)
		{
			if (this.lines[i].GetCrossingPosition(out crossingPosition))
			{
				return true;
			}
		}
		crossingPosition = Vector2.zero;
		return false;
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x00035354 File Offset: 0x00033554
	public void RecordTrip(float distanceTravelled, float waitingTime, int numTransfers)
	{
		if (this.game != null)
		{
			this.game.IncreaseScore();
		}
		this.tripCount++;
		this.newTripCount++;
		this.totalDistanceTravelled += distanceTravelled;
		this.totalWaitingTime += waitingTime;
		this.totalNumTransfers += numTransfers;
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x000353BA File Offset: 0x000335BA
	public void RecordPeepSpawn()
	{
		this.newPeepCount++;
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x000353CC File Offset: 0x000335CC
	private int GetNextAvailableStationSlot()
	{
		if (this.stations.Length > this.nextStationId && this.stations[this.nextStationId] == null)
		{
			return this.nextStationId;
		}
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] == null)
			{
				return i;
			}
		}
		global::Metro.Debug.Log("We don't have any more empty station slots!  We've exceeded the maximum number of stations!");
		global::Metro.Debug.Assert(false);
		return 0;
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x00035430 File Offset: 0x00033630
	public Station AddStation(StationType type, int hour, Vector2 position, bool tween = true, int id = -1, bool isGhost = false)
	{
		if (id == -1)
		{
			id = this.GetNextAvailableStationSlot();
		}
		this.nextStationId = Mathf.Max(this.nextStationId, id) + 1;
		Station station = new Station(this, type, id, hour, tween, isGhost);
		station.Position = position;
		if (this.stations.Length <= id || id < 0)
		{
			global::Metro.Debug.Log("We've tried to add a station to an invalid slot {0} with max slots {1}!", new object[]
			{
				id,
				this.stations.Length
			});
			global::Metro.Debug.Assert(false);
			id = this.GetNextAvailableStationSlot();
		}
		this.stations[id] = station;
		this.newStationCount++;
		this.planner.AddDMZ(station.Position, station.Type);
		if (station.IsActive)
		{
			this.ActivateStation(station);
			for (int i = 0; i < this.lines.Count; i++)
			{
				this.lines[i].DirtyTracks();
			}
		}
		return station;
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00035528 File Offset: 0x00033728
	public bool HasSpaceForNewStation
	{
		get
		{
			if (this.stations.Length > this.nextStationId && this.stations[this.nextStationId] == null)
			{
				return true;
			}
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] == null)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00035578 File Offset: 0x00033778
	public int StationCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] != null && this.stations[i].IsActive)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x000355B8 File Offset: 0x000337B8
	public Station GetStation(int index)
	{
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null && this.stations[i].IsActive)
			{
				if (index == 0)
				{
					return this.stations[i];
				}
				index--;
			}
		}
		return null;
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x00035604 File Offset: 0x00033804
	public Station GetStationById(int id)
	{
		if (id >= 0 && id < this.stations.Length && this.stations[id] != null && this.stations[id].Id == id)
		{
			return this.stations[id];
		}
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null && this.stations[i].Id == id)
			{
				return this.stations[i];
			}
		}
		return null;
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0003567C File Offset: 0x0003387C
	public Station GetStationByTag(string tag)
	{
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null && this.stations[i].Tag != null && this.stations[i].Tag == tag)
			{
				return this.stations[i];
			}
		}
		return null;
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x000356D4 File Offset: 0x000338D4
	public List<Station> GetStationsOfType(StationType type)
	{
		City.stationsOfType.Clear();
		for (int i = 0; i < this.stations.Length; i++)
		{
			Station station = this.stations[i];
			if (station != null && station.IsActive && station.Type == type)
			{
				City.stationsOfType.Add(station);
			}
		}
		return City.stationsOfType;
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x0003572C File Offset: 0x0003392C
	public List<Station> GetStationsOfType(StationTypeIndex typeIndex)
	{
		City.stationsOfType.Clear();
		for (int i = 0; i < this.stations.Length; i++)
		{
			Station station = this.stations[i];
			if (station != null && station.IsActive && station.TypeIndex == typeIndex)
			{
				City.stationsOfType.Add(station);
			}
		}
		return City.stationsOfType;
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x00035784 File Offset: 0x00033984
	public bool AnyStationsOfType(StationType type)
	{
		for (int i = 0; i < this.stations.Length; i++)
		{
			Station station = this.stations[i];
			if (station != null && station.IsActive && station.Type == type)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x000357C4 File Offset: 0x000339C4
	public List<StationType> GetListOfAllStationTypes(bool includeOriginalStationTypes = false)
	{
		List<StationType> list = new List<StationType>();
		for (int i = 0; i < this.stations.Length; i++)
		{
			Station station = this.stations[i];
			if (station != null && station.IsActive)
			{
				list.Add(station.Type);
				if (includeOriginalStationTypes && station.OriginalType != station.Type)
				{
					list.Add(station.OriginalType);
				}
			}
		}
		return list;
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x060008FE RID: 2302 RVA: 0x00035828 File Offset: 0x00033A28
	public Station OvercrowdedStation
	{
		get
		{
			for (int i = 0; i < this.stations.Length; i++)
			{
				Station station = this.stations[i];
				if (station != null && station.HasOvercrowded)
				{
					return station;
				}
			}
			return null;
		}
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x00035860 File Offset: 0x00033A60
	public void ActivateAllStations()
	{
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null)
			{
				this.stations[i].ForceActive(false);
			}
		}
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x00035898 File Offset: 0x00033A98
	public void RemoveInactiveStations()
	{
		for (int i = 0; i < this.stations.Length; i++)
		{
			Station station = this.stations[i];
			if (station != null && !station.IsActive)
			{
				this.RemoveStation(station);
				i--;
			}
		}
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x000358D7 File Offset: 0x00033AD7
	public void DirtyConnectivity()
	{
		this.isConnectivityDirty = true;
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x000358E0 File Offset: 0x00033AE0
	public void UpdateConnectivity()
	{
		if (this.isConnectivityDirty)
		{
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] != null)
				{
					this.stations[i].ClearConnections();
				}
			}
			List<DirectedLink> list = new List<DirectedLink>();
			for (int j = 0; j < this.lines.Count; j++)
			{
				Line line = this.lines[j];
				if (!line.IsMothballed)
				{
					for (int k = 0; k < line.TrainCount; k++)
					{
						Train train = line.GetTrain(k);
						if (!train.Link.IsNull && train.Locomotive != null && train.Locomotive.State != RailcarState.MOTHBALLED)
						{
							train.Link.TraverseAll(list);
							AStarConnection astarConnection = null;
							AStarConnection astarConnection2 = null;
							for (int l = 0; l < list.Count; l++)
							{
								DirectedLink directedLink = list[l];
								if ((l != 0 || directedLink.State != LinkState.MOTHBALLED) && directedLink.Start.Station != null && directedLink.End.Station != null)
								{
									AStarConnection astarConnection3 = directedLink.Start.Station.AddConnection(directedLink.End.Station, directedLink.Link, train);
									if (astarConnection2 != null)
									{
										astarConnection2.NextConnection = astarConnection3;
									}
									astarConnection2 = astarConnection3;
									if (astarConnection == null && directedLink.State == LinkState.ACTIVE)
									{
										astarConnection = astarConnection3;
									}
								}
							}
							if (astarConnection2 != null)
							{
								astarConnection2.NextConnection = astarConnection;
							}
							list.Clear();
						}
					}
				}
			}
			for (int m = 0; m < this.stations.Length; m++)
			{
				if (this.stations[m] != null)
				{
					this.stations[m].UpdateHeuristicCache();
				}
			}
			this.lastConnectivityUpdateFrame = Time.frameCount;
			this.isConnectivityDirty = false;
		}
	}

	// Token: 0x06000903 RID: 2307 RVA: 0x00035ABC File Offset: 0x00033CBC
	public ITouchable GetTouchableAt(Vector2 position, int touchableTypes, bool isPlacingAsset, ITouchable focus = null, bool favourSelectedLine = true, LineBuilder lineBuilder = null)
	{
		ITouchable touchable = null;
		float num = -1f;
		ITouchable touchable2 = null;
		float num2 = -1f;
		position = this.CityLayer.GlobalToLocal(position);
		Line line = (favourSelectedLine ? this.SelectedLine : null);
		float num3 = (Main.IsTouch ? 10f : 0f);
		float num4 = (Main.IsTouch ? 30f : 20f);
		float num5 = (Main.IsTouch ? 10f : 10f);
		float num6 = (Main.IsTouch ? 25f : 10f);
		float num7 = 20f;
		float num8 = 0f;
		if (Main.IsTouch)
		{
			if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
			{
				num8 = 10f;
			}
			if (isPlacingAsset)
			{
				num8 += 30f;
			}
		}
		num3 += num8;
		num4 += num8;
		num5 += num8;
		num6 += num8;
		num7 += num8;
		if (this.Game.IsDebuggingPathfind)
		{
			for (int i = 0; i < this.stations.Length; i++)
			{
				Station station = this.stations[i];
				if (station != null)
				{
					for (int j = 0; j < station.PeepCount; j++)
					{
						Peep peep = station.GetPeep(j);
						float num9 = peep.DistanceToPoint(position, this);
						if (num9 <= 0f)
						{
							return peep;
						}
						if (num9 <= 0f && (num < 0f || num > num9))
						{
							touchable = peep;
							num = num9;
						}
					}
				}
			}
			for (int k = 0; k < this.lines.Count; k++)
			{
				Line line2 = this.lines[k];
				for (int l = 0; l < line2.TrainCount; l++)
				{
					Train train = line2.GetTrain(l);
					for (int m = 0; m < train.RailcarCount; m++)
					{
						foreach (Peep peep2 in train.GetRailcar(m).Peeps)
						{
							float num10 = peep2.DistanceToPoint(position, this);
							if (num10 <= 0f)
							{
								return peep2;
							}
							if (num10 <= 0f && (num < 0f || num > num10))
							{
								touchable = peep2;
								num = num10;
							}
						}
					}
				}
			}
		}
		else
		{
			if ((touchableTypes & 1) != 0)
			{
				for (int n = 0; n < this.stations.Length; n++)
				{
					Station station2 = this.stations[n];
					if (station2 != null && station2.IsActive)
					{
						float num11 = station2.DistanceToPoint(position);
						if (num11 <= 0f || (focus == station2 && num11 < num7))
						{
							return station2;
						}
						if (num11 <= num3 && (num < 0f || num > num11))
						{
							touchable = station2;
							num = num11;
						}
					}
				}
			}
			if ((touchableTypes & 4) != 0)
			{
				for (int num12 = 0; num12 < this.lines.Count; num12++)
				{
					Line line3 = this.lines[num12];
					if (line == null || line3 == line)
					{
						for (int num13 = 0; num13 < 2; num13++)
						{
							Terminator terminator = line3.GetTerminator(num13);
							if (terminator != null)
							{
								float num14 = terminator.DistanceToPoint(position);
								if (num14 >= 0f && num14 <= num4)
								{
									if (favourSelectedLine && line3.IsSelected)
									{
										if (num2 < 0f || num2 > num14)
										{
											touchable2 = terminator;
											num2 = num14;
										}
									}
									else if (num < 0f || num > num14)
									{
										touchable = terminator;
										num = num14;
									}
								}
							}
						}
					}
				}
			}
			if ((touchableTypes & 8) != 0)
			{
				for (int num15 = 0; num15 < this.lines.Count; num15++)
				{
					Line line4 = this.lines[num15];
					if (line == null || line4 == line)
					{
						for (int num16 = 0; num16 < line4.TrainCount; num16++)
						{
							Train train2 = line4.GetTrain(num16);
							for (int num17 = 0; num17 < train2.RailcarCount; num17++)
							{
								Railcar railcar = train2.GetRailcar(num17);
								float num18 = railcar.DistanceToPoint(position);
								if (Main.IsTouch)
								{
									num18 = Math.Max(0f, num18 - 20f);
								}
								if (num18 >= 0f && num18 <= num5)
								{
									if (favourSelectedLine && line4.IsSelected)
									{
										if (num2 < 0f || num2 > num18)
										{
											touchable2 = railcar;
											num2 = num18;
										}
									}
									else if (num < 0f || num > num18)
									{
										touchable = railcar;
										num = num18;
									}
								}
							}
						}
					}
				}
			}
			if ((touchableTypes & 2) != 0)
			{
				for (int num19 = 0; num19 < this.lines.Count; num19++)
				{
					Line line5 = this.lines[num19];
					if ((line == null || line5 == line) && (lineBuilder == null || lineBuilder.IsAllocatedLine(line5.Index)))
					{
						float num20 = line5.DistanceToPoint(position);
						if (num20 >= 0f && num20 <= num6)
						{
							if (favourSelectedLine && line5.IsSelected)
							{
								if (num2 < 0f || num2 > num20)
								{
									touchable2 = line5;
									num2 = num20;
								}
							}
							else if (num < 0f || num > num20)
							{
								touchable = line5;
								num = num20;
							}
						}
					}
				}
			}
		}
		if (touchable2 == null)
		{
			return touchable;
		}
		return touchable2;
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x00035FE8 File Offset: 0x000341E8
	public bool IsPointInObstacle(Vector2 point)
	{
		ObstacleHull obstacleHull = this.definition.ObstacleHull;
		return obstacleHull != null && obstacleHull.IsPointInObstacle(point);
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x00036010 File Offset: 0x00034210
	public bool IsPointWithinDistanceToStation(Vector2 point, float distance)
	{
		foreach (Station station in this.stations)
		{
			if (station != null && station.CanBeConnected && Vector2.Distance(point, station.Position) < distance)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x00036054 File Offset: 0x00034254
	public bool TryLinkIntersection(LinkFootprint linkFootprint, bool reverse, out Vector2 intersection)
	{
		intersection = Vector2.zero;
		float num = -1f;
		for (int i = 0; i < this.lines.Count; i++)
		{
			Vector2 vector;
			if (this.lines[i].TryLinkIntersection(linkFootprint, reverse, out vector))
			{
				float sqrMagnitude = (vector - (reverse ? linkFootprint.End : linkFootprint.Start)).sqrMagnitude;
				if (num < 0f || sqrMagnitude < num)
				{
					num = sqrMagnitude;
					intersection = vector;
				}
			}
		}
		return num != -1f;
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x000360E0 File Offset: 0x000342E0
	public List<Vector2> GetLinkIntersections(LinkFootprint linkFootprint, bool reverse)
	{
		this.linkIntersections.Clear();
		for (int i = 0; i < this.lines.Count; i++)
		{
			this.lines[i].GetLinkIntersections(linkFootprint, reverse, this.linkIntersections);
		}
		return this.linkIntersections;
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x00036130 File Offset: 0x00034330
	public bool HasCrossingSection(LinkFootprint footprint)
	{
		ObstacleHull obstacleHull = this.definition.ObstacleHull;
		if (obstacleHull == null)
		{
			return false;
		}
		if (this.definition.IsUgc && this.definition.RequireTunnelsInsideObstacles)
		{
			if (footprint.StartStation != null && footprint.StartStation.IsInsideObstacle)
			{
				return true;
			}
			if (footprint.EndStation != null && footprint.EndStation.IsInsideObstacle)
			{
				return true;
			}
		}
		return obstacleHull.DoesCross(footprint);
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x000361A0 File Offset: 0x000343A0
	public bool GetFirstCrossing(LineSegment line, out float position)
	{
		ObstacleHull obstacleHull = this.definition.ObstacleHull;
		if (obstacleHull == null)
		{
			position = -1f;
			return false;
		}
		return obstacleHull.GetFirstCrossing(line, out position);
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x000361D0 File Offset: 0x000343D0
	public bool GetFirstCrossing(LinkFootprint footprint, bool reverse, out Vector2 start)
	{
		ObstacleHull obstacleHull = this.definition.ObstacleHull;
		start = Vector2.zero;
		if (obstacleHull == null)
		{
			return false;
		}
		if (this.definition.IsUgc && this.definition.RequireTunnelsInsideObstacles)
		{
			if ((footprint.StartStation != null && footprint.StartStation.IsInsideObstacle) || (footprint.EndStation != null && footprint.EndStation.IsInsideObstacle))
			{
				LineSegment lineSegment = footprint.GetLine(0);
				for (int i = 1; i < footprint.LineCount; i++)
				{
					if (footprint.GetLine(i).Length > lineSegment.Length)
					{
						lineSegment = footprint.GetLine(i);
					}
				}
				start = new Vector2((lineSegment.Start.x + lineSegment.End.x) / 2f, (lineSegment.Start.y + lineSegment.End.y) / 2f);
				Station station = ((footprint.StartStation != null) ? footprint.StartStation : footprint.EndStation);
				if (station != null)
				{
					Vector2 position = station.Position;
					if (Vector2.Distance(start, station.Position) < 75f)
					{
						Vector2 vector = (start - station.Position).normalized * 75f;
						start = station.Position + vector;
					}
				}
			}
			if (footprint.StartStation != null && footprint.StartStation.IsInsideObstacle && footprint.EndStation != null && footprint.EndStation.IsInsideObstacle)
			{
				return true;
			}
		}
		Vector2 zero = Vector2.zero;
		bool firstCrossing = obstacleHull.GetFirstCrossing(footprint, reverse, out zero);
		if (!zero.Equals(Vector2.zero))
		{
			start = zero;
		}
		return firstCrossing;
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x00036398 File Offset: 0x00034598
	public TrackSection GetCrossingSection(Track firstTrack, Track lastTrack, bool reverse)
	{
		ObstacleHull obstacleHull = this.definition.ObstacleHull;
		if (obstacleHull == null)
		{
			return null;
		}
		List<TrackPosition> crossings = obstacleHull.GetCrossings(firstTrack, lastTrack);
		if (crossings == null)
		{
			return null;
		}
		TrackSection trackSection = new TrackSection();
		trackSection.IsCrossing = true;
		trackSection.StartTrackPosition = crossings[(!reverse) ? 0 : (crossings.Count - 1)];
		if (crossings.Count > 1 && crossings.Count % 2 != 1)
		{
			trackSection.EndTrackPosition = crossings[(!reverse) ? (crossings.Count - 1) : 0];
			if (trackSection.Length < 40f)
			{
				float num = (40f - trackSection.Length) * 0.5f;
				if (reverse)
				{
					num = -num;
				}
				bool flag;
				trackSection.StartTrackPosition = Track.GetTrackPositionForOffsetLimitedToLink(trackSection.StartTrackPosition, -num, out flag);
				trackSection.EndTrackPosition = Track.GetTrackPositionForOffsetLimitedToLink(trackSection.EndTrackPosition, num, out flag);
				if (flag)
				{
					trackSection = new TrackSection
					{
						IsCrossing = true,
						StartTrackPosition = trackSection.StartTrackPosition
					};
				}
			}
		}
		return trackSection;
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x00036490 File Offset: 0x00034690
	public List<TrackSection> GetAmbiguousSections(Track firstTrack, Track lastTrack, bool reverse)
	{
		List<TrackSection> list = null;
		Link link = firstTrack.Link;
		for (int i = 0; i < this.StationCount; i++)
		{
			Station station = this.GetStation(i);
			if (station.IsVisible && !station.IsOnLine(link.Line) && link.Start.Station != station && link.End.Station != station)
			{
				List<TrackSection> ambiguousSections = station.GetAmbiguousSections(firstTrack, lastTrack, reverse);
				if (ambiguousSections != null)
				{
					if (list == null)
					{
						list = ambiguousSections;
					}
					else
					{
						list = TrackSection.Merge(list, ambiguousSections, reverse);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x00036514 File Offset: 0x00034714
	public Station GetFirstAmbiguousStation(Line line)
	{
		Link link = line.FirstLink;
		while (link != null)
		{
			for (int i = 0; i < this.StationCount; i++)
			{
				Station station = this.GetStation(i);
				if (station.IsVisible && !station.IsOnLine(line) && link.Start.Station != station && link.End.Station != station)
				{
					List<TrackSection> ambiguousSections = station.GetAmbiguousSections(link.FirstTrack, link.LastTrack, false);
					if (ambiguousSections != null && ambiguousSections.Count > 0)
					{
						return station;
					}
				}
			}
			link = link.NextLink;
			if (link == line.FirstLink)
			{
				break;
			}
		}
		return null;
	}

	// Token: 0x17000202 RID: 514
	// (set) Token: 0x0600090E RID: 2318 RVA: 0x000365A8 File Offset: 0x000347A8
	public int ObstacleAlpha
	{
		set
		{
			for (int i = 0; i < this.obstacles.Count; i++)
			{
				this.obstacles[i].Alpha = value;
			}
		}
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x000365DD File Offset: 0x000347DD
	public bool UnlockUpgrade(int queue, AssetType assetType)
	{
		if (this.Game != null)
		{
			this.Game.AssetDatabase.AddAsset(assetType, false);
		}
		return true;
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x000365FC File Offset: 0x000347FC
	public bool ConsumeAssets(bool snap)
	{
		bool flag = true;
		for (int i = 0; i < this.lines.Count; i++)
		{
			flag = this.lines[i].ConsumeAssets(snap) && flag;
		}
		for (int j = 0; j < this.stations.Length; j++)
		{
			if (this.stations[j] != null)
			{
				flag = this.stations[j].ConsumeAssets(snap) && flag;
			}
		}
		return flag;
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x00036668 File Offset: 0x00034868
	public int GetLatentPeepPulse(float latency)
	{
		float num = this.Clock.Time + latency;
		float num2 = 0.8333333f;
		int peepPulseStepCount = this.PeepPulseStepCount;
		int peepPulseRhythm = this.PeepPulseRhythm;
		int num3 = this.lastPulseStep * peepPulseStepCount;
		int num4 = num3 % peepPulseRhythm;
		float num5 = this.lastPulseTime - (float)num4 / (float)peepPulseStepCount * num2;
		int num6 = num3 - num4;
		int num7 = Mathf.FloorToInt((num - num5) / (this.PeepPulsePeriod * num2));
		return num6 + num7 * peepPulseRhythm;
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000912 RID: 2322 RVA: 0x000366D1 File Offset: 0x000348D1
	public float PeepPulsePeriod
	{
		get
		{
			if (this.audioEnvironment != null)
			{
				return this.audioEnvironment.PeepPulsePeriod;
			}
			return 0.5f;
		}
	}

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06000913 RID: 2323 RVA: 0x000366EC File Offset: 0x000348EC
	public int PeepPulseStepCount
	{
		get
		{
			if (this.audioEnvironment != null)
			{
				return this.audioEnvironment.PeepPulseStepCount;
			}
			return 2;
		}
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06000914 RID: 2324 RVA: 0x00036703 File Offset: 0x00034903
	public int PeepPulseRhythm
	{
		get
		{
			if (this.audioEnvironment != null)
			{
				return this.audioEnvironment.PeepPulseRhythm;
			}
			return 1;
		}
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0003671C File Offset: 0x0003491C
	public float SyncTimeWithAudio(int pulseIndex, AudioPulseType pulse, AudioEventType eventType, StationType stationType, bool isTransfer = false)
	{
		float num = 0.8333333f;
		if (pulse == AudioPulseType.Peep)
		{
			float num2 = this.lastPulseTime + (float)(pulseIndex - this.lastPulseStep * this.PeepPulseStepCount) / (float)this.PeepPulseStepCount * num;
			if (this.audioEnvironment != null)
			{
				num2 += this.audioEnvironment.GetNoteTiming(pulseIndex, eventType, stationType, isTransfer) * num;
			}
			return num2;
		}
		float num3 = num;
		if (pulse == AudioPulseType.Peep)
		{
			num3 *= this.PeepPulsePeriod;
		}
		float num4 = (float)pulseIndex * num3;
		if (this.audioEnvironment != null)
		{
			num4 += this.audioEnvironment.GetNoteTiming(pulseIndex, eventType, stationType, isTransfer) * num3;
		}
		if ((eventType & (AudioEventType.StationSpawn | AudioEventType.StationMutate)) != AudioEventType.None)
		{
			num4 -= 0.0314f;
		}
		return num4;
	}

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06000916 RID: 2326 RVA: 0x000367BA File Offset: 0x000349BA
	public CityDefinition Definition
	{
		get
		{
			return this.definition;
		}
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x000367C4 File Offset: 0x000349C4
	public float GetGain(Vector2 position, float listenerRadius = -1f, float rolloffRadius = -1f)
	{
		if (this.audioEnvironment == null || !this.audioEnvironment.IsGainDynamic)
		{
			return 1f;
		}
		if (listenerRadius < 0f)
		{
			listenerRadius = 0f;
		}
		if (rolloffRadius < 0f)
		{
			rolloffRadius = 750f;
		}
		Vector2 rotatedVector = (-this.CityLayer.GetPosition() / this.CityLayer.scale).GetRotatedVector(this.CityLayer.rotation);
		listenerRadius /= this.CityLayer.scale;
		float sqrMagnitude = (rotatedVector - position).sqrMagnitude;
		if (sqrMagnitude < listenerRadius * listenerRadius)
		{
			return 1f;
		}
		return 1f - Mathf.Clamp((Mathf.Sqrt(sqrMagnitude) - listenerRadius) / (rolloffRadius / this.CityLayer.scale), 0f, 1f);
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0003688F File Offset: 0x00034A8F
	public float GetPan(Vector2 position)
	{
		return Mathf.Clamp((this.CityLayer.LocalToGlobal(position).x + Futile.screen.halfWidth) / Futile.screen.width, 0f, 1f);
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x000368CC File Offset: 0x00034ACC
	public Rect GetCentrePlayableArea(float time)
	{
		Rect layerRectAtTime = this.GetLayerRectAtTime(time);
		float width = layerRectAtTime.width;
		float height = layerRectAtTime.height;
		layerRectAtTime.xMin += width * 0.25f;
		layerRectAtTime.xMax -= width * 0.25f;
		layerRectAtTime.yMin += height * 0.25f;
		layerRectAtTime.yMax -= height * 0.25f;
		return layerRectAtTime;
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x00036948 File Offset: 0x00034B48
	public Rect GetPlayableArea(float time)
	{
		float num = this.CityLayer.scale;
		float zoomAtTime = this.zoom;
		if (this.Game != null)
		{
			if (time < 0f)
			{
				time = this.Clock.Time;
			}
			zoomAtTime = this.Game.GetZoomAtTime(time);
			num = zoomAtTime * Main.Instance.AspectScale;
		}
		Rect layerRectAtTime = this.GetLayerRectAtTime(time);
		if (Main.IsMobile)
		{
			Rect playableAreaAtZoom = this.GetPlayableAreaAtZoom(this.Game.GetZoomAtTime(time));
			Rect playableAreaAtZoom2 = this.GetPlayableAreaAtZoom(this.Definition.EndZoom);
			float num2 = Mathf.Max(playableAreaAtZoom.xMin, playableAreaAtZoom2.xMin);
			float num3 = Mathf.Min(playableAreaAtZoom.xMax, playableAreaAtZoom2.xMax);
			float num4 = Mathf.Max(playableAreaAtZoom.yMin, playableAreaAtZoom2.yMin);
			float num5 = Mathf.Min(playableAreaAtZoom.yMax, playableAreaAtZoom2.yMax);
			return Rect.MinMaxRect(num2, num4, num3, num5);
		}
		float num6 = 65f;
		float num7 = layerRectAtTime.width - num6 * 2f;
		float num8 = layerRectAtTime.height;
		if (this.Game != null && !this.Game.IsPlayableAreaLimited)
		{
			num7 = Futile.screen.width / num - num6 * 2f;
			num8 = Futile.screen.height / num;
		}
		float num9 = (55f + num6) / zoomAtTime;
		float num10 = 90f;
		return new Rect(layerRectAtTime.center.x - num7 * 0.5f, layerRectAtTime.center.y - num8 * 0.5f + num9, num7 - num10, num8 - (num6 + num9));
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x00036AE4 File Offset: 0x00034CE4
	private Rect GetPlayableAreaAtZoom(float zoom)
	{
		float num = zoom;
		Rect layerRectAtZoom = this.GetLayerRectAtZoom(num);
		float num2 = layerRectAtZoom.width;
		float num3 = layerRectAtZoom.height;
		float num4 = 0f;
		float num5 = 0f;
		float num6;
		if (this.Game != null && this.Game.IsPlayableAreaLimited)
		{
			num6 = Constants.SAFE_AREA_BOTTOM_MARGIN;
		}
		else
		{
			num *= Main.Instance.AspectScale;
			num2 = Futile.screen.width / num;
			num3 = Futile.screen.height / num;
			num6 = Platform.Instance.GetSafeAreaOffset(CardinalDirection.SOUTH).y;
			num4 = Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x;
			num5 = Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x;
		}
		float num7 = Constants.UI_SIZE_LEFT;
		float num8 = Constants.UI_SIZE_RIGHT;
		if (this.Game != null && this.game.Mode == GameMode.SANDBOX)
		{
			num7 = Constants.UI_SIZE_LEFT_SANDBOX;
			num8 = Constants.UI_SIZE_RIGHT_SANDBOX;
		}
		float num9 = 81f;
		float num10 = (num4 + num7) / num + 81f;
		float num11 = num6 / num + 81f;
		float num12 = (-num5 + num8) / num + 81f;
		float num13 = layerRectAtZoom.center.x - num2 * 0.5f + num10;
		float num14 = layerRectAtZoom.center.y - num3 * 0.5f + num11;
		return new Rect(num13, num14, num2 - (num10 + num12), num3 - (num9 + num11));
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x00036C60 File Offset: 0x00034E60
	public Rect GetSafeVisibleArea(float zoom)
	{
		Rect layerRectAtZoom = this.GetLayerRectAtZoom(zoom);
		float num = Futile.screen.width / (zoom * Main.Instance.AspectScale);
		float num2 = Futile.screen.height / (zoom * Main.Instance.AspectScale);
		return new Rect(layerRectAtZoom.center.x - num * 0.5f, layerRectAtZoom.center.y - num2 * 0.5f, num, num2);
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x00036CD4 File Offset: 0x00034ED4
	public Rect GetPauseArea(float time)
	{
		float num = this.CityLayer.scale;
		float zoomAtTime = this.zoom;
		if (this.Game != null)
		{
			if (time < 0f)
			{
				time = this.Clock.Time;
			}
			zoomAtTime = this.Game.GetZoomAtTime(time);
			num = zoomAtTime * Main.Instance.AspectScale;
		}
		Rect layerRectAtTime = this.GetLayerRectAtTime(time);
		float num2 = layerRectAtTime.width;
		float num3 = layerRectAtTime.height;
		float num4;
		float num5;
		if (Main.IsMobile)
		{
			num4 = 80f / zoomAtTime;
			num5 = 80f / zoomAtTime;
		}
		else
		{
			num4 = 110f / zoomAtTime;
			num5 = 110f / zoomAtTime;
		}
		if (this.Game != null && !this.Game.IsPlayableAreaLimited)
		{
			num2 = Futile.screen.width / num;
			num3 = Futile.screen.height / num;
			num4 += Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x / num;
		}
		return new Rect(layerRectAtTime.center.x - num2 * 0.5f, layerRectAtTime.center.y + num3 * 0.5f - num5, num4, num5);
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x00036DF0 File Offset: 0x00034FF0
	public Rect GetClockArea(float time)
	{
		float num = this.CityLayer.scale;
		float zoomAtTime = this.zoom;
		if (this.Game != null)
		{
			if (time < 0f)
			{
				time = this.Clock.Time;
			}
			zoomAtTime = this.Game.GetZoomAtTime(time);
			num = zoomAtTime * Main.Instance.AspectScale;
		}
		Rect layerRectAtTime = this.GetLayerRectAtTime(time);
		float num2 = layerRectAtTime.width;
		float num3 = layerRectAtTime.height;
		float num4;
		float num5;
		if (Main.IsMobile)
		{
			num4 = 220f / zoomAtTime;
			num5 = 100f / zoomAtTime;
		}
		else
		{
			num4 = 280f / zoomAtTime;
			num5 = 110f / zoomAtTime;
		}
		if (this.Game != null && !this.Game.IsPlayableAreaLimited)
		{
			num2 = Futile.screen.width / num;
			num3 = Futile.screen.height / num;
			num4 -= Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x / num;
		}
		return new Rect(layerRectAtTime.center.x + num2 * 0.5f - num4, layerRectAtTime.center.y + num3 * 0.5f - num5, num4, num5);
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x00036F0C File Offset: 0x0003510C
	public Rect GetLayerRectAtTime(float time = -1f)
	{
		return this.GetLayerRectAtTime(time, this.origin);
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x00036F1C File Offset: 0x0003511C
	public Rect GetLayerRectAtTime(float time, Vector2 origin)
	{
		float zoomAtTime = this.zoom;
		if (this.Game != null)
		{
			if (time < 0f)
			{
				time = this.Clock.Time;
			}
			zoomAtTime = this.Game.GetZoomAtTime(time);
		}
		return this.GetLayerRectAtZoom(zoomAtTime, origin);
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x00036F62 File Offset: 0x00035162
	public Rect GetLayerRectAtZoom(float zoom)
	{
		return this.GetLayerRectAtZoom(zoom, this.origin);
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x00036F74 File Offset: 0x00035174
	public Rect GetLayerRectAtZoom(float zoom, Vector2 origin)
	{
		float num = zoom * Main.Instance.AspectScale;
		Main instance = Main.Instance;
		float num2 = Futile.screen.width;
		float num3 = Futile.screen.height;
		if (instance.AspectRatio > Main.DefaultAspectRatio)
		{
			num2 = Futile.screen.height * Main.DefaultAspectRatio;
		}
		else if (instance.AspectRatio < Main.DefaultAspectRatio)
		{
			num3 = Futile.screen.width / Main.DefaultAspectRatio;
		}
		num2 /= num;
		num3 /= num;
		float num4 = 2048f;
		float num5 = 1536f;
		float num6 = (num4 - num2) * 0.5f * origin.x * zoom / zoom;
		float num7 = (num5 - num3) * 0.5f * origin.y * zoom / zoom;
		return new Rect(num6 - num2 * 0.5f, num7 - num3 * 0.5f, num2, num3);
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06000923 RID: 2339 RVA: 0x00037040 File Offset: 0x00035240
	public Rect VisibleRect
	{
		get
		{
			Vector2 vector = this.CityLayer.GetPosition() / -this.CityLayer.scale;
			float num = Futile.screen.width / this.CityLayer.scale;
			float num2 = Futile.screen.height / this.CityLayer.scale;
			return new Rect(vector.x - num * 0.5f, vector.y - num2 * 0.5f, num, num2);
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000924 RID: 2340 RVA: 0x000370BC File Offset: 0x000352BC
	public int NumStations
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] != null)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000925 RID: 2341 RVA: 0x000370ED File Offset: 0x000352ED
	public Theme Theme
	{
		get
		{
			return this.definition.Theme;
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000926 RID: 2342 RVA: 0x000370FA File Offset: 0x000352FA
	public int Layer
	{
		get
		{
			return this.layer;
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000927 RID: 2343 RVA: 0x00037102 File Offset: 0x00035302
	public CityLayer CityLayer
	{
		get
		{
			return this.cityLayer;
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06000928 RID: 2344 RVA: 0x0003710A File Offset: 0x0003530A
	public Vector2 CanonicalPosition
	{
		get
		{
			return this.canonicalPosition;
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x00037112 File Offset: 0x00035312
	public LinkErrorSystem LinkErrorSystem
	{
		get
		{
			return this.linkErrorSystem;
		}
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x0600092A RID: 2346 RVA: 0x0003711A File Offset: 0x0003531A
	public Clock Clock
	{
		get
		{
			return this.clock;
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x00037122 File Offset: 0x00035322
	// (set) Token: 0x0600092C RID: 2348 RVA: 0x0003712A File Offset: 0x0003532A
	public Game Game
	{
		get
		{
			return this.game;
		}
		set
		{
			this.game = value;
		}
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x0600092D RID: 2349 RVA: 0x00037133 File Offset: 0x00035333
	public CityGrid CityGrid
	{
		get
		{
			return this.cityGrid;
		}
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0003713C File Offset: 0x0003533C
	public CityArchive CreateArchive()
	{
		CityArchive cityArchive = new CityArchive(this.definition);
		cityArchive.Time = this.clock.Time;
		cityArchive.Origin = this.Origin;
		cityArchive.CityCentre = this.CityCentre;
		cityArchive.Planner = this.planner.CreateArchive();
		cityArchive.TripCount = this.tripCount;
		for (int i = 0; i < this.stations.Length; i++)
		{
			if (this.stations[i] != null)
			{
				cityArchive.AddStation(this.stations[i].CreateArchive());
			}
		}
		for (int j = 0; j < this.lines.Count; j++)
		{
			LineArchive lineArchive = this.lines[j].CreateArchive(true, true);
			if (!(lineArchive == null))
			{
				cityArchive.AddLine(lineArchive);
			}
		}
		return cityArchive;
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x00037206 File Offset: 0x00035406
	public void HandleLineOpened(Line line)
	{
		if (this.game != null)
		{
			this.game.HandleLineOpened(line);
		}
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0003721C File Offset: 0x0003541C
	public void HandleLineClosed(Line line)
	{
		if (this.game != null)
		{
			this.game.HandleLineClosed(line);
		}
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x00037232 File Offset: 0x00035432
	public void HandleLineMothballed(Line line)
	{
		if (this.game != null)
		{
			this.game.HandleLineMothballed(line);
		}
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x00037248 File Offset: 0x00035448
	public void HandleLinkStateChanged(Link link, LinkState newState)
	{
		if (this.game != null)
		{
			this.Game.TipSystem.HandleLinkStateChanged(link, newState);
		}
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x00037264 File Offset: 0x00035464
	public void HandleThemeChanged()
	{
		for (int i = 0; i < this.obstacles.Count; i++)
		{
			this.obstacles[i].HandleThemeChanged(this);
		}
		for (int j = 0; j < this.stations.Length; j++)
		{
			if (this.stations[j] != null)
			{
				this.stations[j].HandleThemeChanged();
			}
		}
		for (int k = 0; k < this.lines.Count; k++)
		{
			this.lines[k].HandleThemeChanged();
		}
		if (this.cityGrid != null)
		{
			this.cityGrid.HandleThemeChanged(this.Theme, false);
		}
		this.linkErrorSystem.HandleThemeChanged(this.Theme);
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x00037318 File Offset: 0x00035518
	private void MeasureHourlyStatistics()
	{
		int num = this.newTripCount;
		int num2 = 0;
		float num3 = 0f;
		for (int i = 0; i < this.lines.Count; i++)
		{
			Line line = this.lines[i];
			for (int j = 0; j < line.TrainCount; j++)
			{
				Train train = line.GetTrain(j);
				for (int k = 0; k < train.RailcarCount; k++)
				{
					Railcar railcar = train.GetRailcar(k);
					num2 += railcar.Capacity;
					num += railcar.PeepCount;
				}
			}
			num3 += line.Length;
		}
		this.totalCapacity = Math.Max(this.totalCapacity, num2);
		this.trackLength = Math.Max(this.trackLength, num3);
		this.passengersInTransit = Math.Max(this.passengersInTransit, num);
		int num4 = 0;
		for (int l = 0; l < this.stations.Length; l++)
		{
			if (this.stations[l] != null)
			{
				num4 += this.stations[l].NumPeepsOverCapacity;
				num += this.stations[l].PeepCount;
			}
		}
		this.impatientPeeps = Math.Max(this.impatientPeeps, num4);
		this.maxPeepCount = Math.Max(this.maxPeepCount, num);
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x00037460 File Offset: 0x00035660
	public void ResetStatistics()
	{
		this.newTripCount = 0;
		this.newPeepCount = 0;
		this.maxPeepCount = 0;
		this.newStationCount = 0;
		this.totalDistanceTravelled = 0f;
		this.totalWaitingTime = 0f;
		this.totalNumTransfers = 0;
		this.totalCapacity = 0;
		this.trackLength = 0f;
		this.passengersInTransit = 0;
		this.impatientPeeps = 0;
		for (int i = 0; i < this.lines.Count; i++)
		{
			Line line = this.lines[i];
			for (int j = 0; j < line.TrainCount; j++)
			{
				Train train = line.GetTrain(j);
				for (int k = 0; k < train.RailcarCount; k++)
				{
					Railcar railcar = train.GetRailcar(k);
					for (int l = 0; l < railcar.Peeps.Count; l++)
					{
						railcar.Peeps[l].ResetTotalWaitTime(this.Clock.Time);
					}
				}
			}
		}
		for (int m = 0; m < this.stations.Length; m++)
		{
			Station station = this.stations[m];
			if (station != null)
			{
				for (int n = 0; n < station.PeepCount; n++)
				{
					station.GetPeep(n).ResetTotalWaitTime(this.Clock.Time);
				}
			}
		}
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x06000936 RID: 2358 RVA: 0x000375B5 File Offset: 0x000357B5
	public int NewTripCount
	{
		get
		{
			return this.newTripCount;
		}
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000937 RID: 2359 RVA: 0x000375BD File Offset: 0x000357BD
	public int TripCount
	{
		get
		{
			return this.tripCount;
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000938 RID: 2360 RVA: 0x000375C5 File Offset: 0x000357C5
	public int NewPeepCount
	{
		get
		{
			return this.newPeepCount;
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06000939 RID: 2361 RVA: 0x000375CD File Offset: 0x000357CD
	public int MaxPeepCount
	{
		get
		{
			return this.maxPeepCount;
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x0600093A RID: 2362 RVA: 0x000375D5 File Offset: 0x000357D5
	public float TotalDistanceTravelled
	{
		get
		{
			return this.totalDistanceTravelled;
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x0600093B RID: 2363 RVA: 0x000375E0 File Offset: 0x000357E0
	public float TotalWaitingTime
	{
		get
		{
			float num = this.totalWaitingTime;
			for (int i = 0; i < this.lines.Count; i++)
			{
				Line line = this.lines[i];
				for (int j = 0; j < line.TrainCount; j++)
				{
					Train train = line.GetTrain(j);
					for (int k = 0; k < train.RailcarCount; k++)
					{
						Railcar railcar = train.GetRailcar(k);
						for (int l = 0; l < railcar.Peeps.Count; l++)
						{
							num += railcar.Peeps[l].TotalWaitTime(this.Clock.Time);
						}
					}
				}
			}
			for (int m = 0; m < this.stations.Length; m++)
			{
				Station station = this.stations[m];
				if (station != null)
				{
					for (int n = 0; n < station.PeepCount; n++)
					{
						num += station.GetPeep(n).TotalWaitTime(this.Clock.Time);
					}
				}
			}
			return num;
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x0600093C RID: 2364 RVA: 0x000376ED File Offset: 0x000358ED
	public int TotalNumTransfers
	{
		get
		{
			return this.totalNumTransfers;
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x0600093D RID: 2365 RVA: 0x000376F8 File Offset: 0x000358F8
	public int PeepCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] != null)
				{
					num += this.stations[i].PeepCount;
				}
			}
			for (int j = 0; j < this.lines.Count; j++)
			{
				num += this.lines[j].PeepCount;
			}
			return num;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x0600093E RID: 2366 RVA: 0x0003775F File Offset: 0x0003595F
	public int ImpatientPeepCount
	{
		get
		{
			return this.impatientPeeps;
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x0600093F RID: 2367 RVA: 0x00037767 File Offset: 0x00035967
	public int NewStationCount
	{
		get
		{
			return this.newStationCount;
		}
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06000940 RID: 2368 RVA: 0x0003776F File Offset: 0x0003596F
	public int TotalCapacity
	{
		get
		{
			return this.totalCapacity;
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000941 RID: 2369 RVA: 0x00037777 File Offset: 0x00035977
	public float TrackLength
	{
		get
		{
			return this.trackLength;
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000942 RID: 2370 RVA: 0x0003777F File Offset: 0x0003597F
	public float PassengersInTransit
	{
		get
		{
			return (float)this.passengersInTransit;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000943 RID: 2371 RVA: 0x00037788 File Offset: 0x00035988
	public int LastConnectivityUpdateFrame
	{
		get
		{
			return this.lastConnectivityUpdateFrame;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000944 RID: 2372 RVA: 0x00037790 File Offset: 0x00035990
	// (set) Token: 0x06000945 RID: 2373 RVA: 0x00037798 File Offset: 0x00035998
	public bool IsInTransition
	{
		get
		{
			return this.isInTransition;
		}
		set
		{
			if (this.isInTransition == value)
			{
				return;
			}
			this.isInTransition = value;
			if (this.isInTransition)
			{
				this.Definition.AttachTransitionSprites(this.Theme.BackgroundColor, this.CityLayer);
			}
			else
			{
				this.CityLayer.BackgroundLayer.RemoveAllChildren();
			}
			for (int i = 0; i < this.obstacles.Count; i++)
			{
				if (this.obstacles[i].IsTransitional)
				{
					this.obstacles[i].IsVisible = this.isInTransition;
				}
			}
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000946 RID: 2374 RVA: 0x00037831 File Offset: 0x00035A31
	// (set) Token: 0x06000947 RID: 2375 RVA: 0x00037843 File Offset: 0x00035A43
	public bool AreMessagesVisible
	{
		get
		{
			return this.cityLayer.MessageLayer.isVisible;
		}
		set
		{
			this.cityLayer.MessageLayer.isVisible = value;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000948 RID: 2376 RVA: 0x00037856 File Offset: 0x00035A56
	// (set) Token: 0x06000949 RID: 2377 RVA: 0x00037868 File Offset: 0x00035A68
	public bool AreStationWarningsVisible
	{
		get
		{
			return this.cityLayer.StationWarningLayer.isVisible;
		}
		set
		{
			this.cityLayer.StationWarningLayer.isVisible = value;
			this.cityLayer.TimerLayer.isVisible = value;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x0600094A RID: 2378 RVA: 0x0003788C File Offset: 0x00035A8C
	// (set) Token: 0x0600094B RID: 2379 RVA: 0x0003789E File Offset: 0x00035A9E
	public bool AreObstaclesVisible
	{
		get
		{
			return this.cityLayer.ObstacleLayer.isVisible;
		}
		set
		{
			this.cityLayer.ObstacleLayer.isVisible = value;
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x0600094C RID: 2380 RVA: 0x000378B1 File Offset: 0x00035AB1
	public bool HasPeeps
	{
		get
		{
			return this._hasPeeps;
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x0600094D RID: 2381 RVA: 0x000378B9 File Offset: 0x00035AB9
	// (set) Token: 0x0600094E RID: 2382 RVA: 0x000378C4 File Offset: 0x00035AC4
	public bool IsGameVisible
	{
		get
		{
			return this.isGameVisible;
		}
		set
		{
			this.isGameVisible = value;
			this.cityLayer.TerminatorLayer.isVisible = value;
			this.cityLayer.TrainLayer.isVisible = value;
			this.cityLayer.StationWarningLayer.isVisible = value;
			this.cityLayer.StationHighlightLayer.isVisible = value;
			this.cityLayer.TimerLayer.isVisible = value;
			for (int i = 0; i < this.stations.Length; i++)
			{
				if (this.stations[i] != null)
				{
					this.stations[i].IsGameVisible = value;
				}
			}
			for (int j = 0; j < this.lines.Count; j++)
			{
				this.lines[j].IsGameVisible = value;
			}
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x0600094F RID: 2383 RVA: 0x00037980 File Offset: 0x00035B80
	// (set) Token: 0x06000950 RID: 2384 RVA: 0x00037988 File Offset: 0x00035B88
	public bool IsStationGridVisible
	{
		get
		{
			return this.isStationGridVisible;
		}
		set
		{
			if (this.isStationGridVisible == value)
			{
				return;
			}
			this.isStationGridVisible = value;
			if (this.isStationGridVisible)
			{
				this.planner.ShowGrid();
				return;
			}
			Main.Instance.Scene.CityDebugView.RemoveAllMarkers();
		}
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x000379C4 File Offset: 0x00035BC4
	private void GenerateRandomOrigin()
	{
		Game game = this.Game;
		Randomator randomator = ((game != null) ? game.Random : null) ?? this.randomator;
		float num = (Mathf.Cos(randomator.Range(0f, 3.1415927f)) + 1f) * 0.5f;
		this.origin.x = this.definition.StartArea.xMin + num * (this.definition.StartArea.xMax - this.definition.StartArea.xMin);
		float num2 = (Mathf.Cos(randomator.Range(0f, 3.1415927f)) + 1f) * 0.5f;
		this.origin.y = this.definition.StartArea.yMin + num2 * (this.definition.StartArea.yMax - this.definition.StartArea.yMin);
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x00037AC0 File Offset: 0x00035CC0
	private List<City.OverlappedLink> GetOverlappingLinks(Station station)
	{
		List<City.OverlappedLink> list = null;
		for (int i = 0; i < this.lines.Count; i++)
		{
			Line line = this.lines[i];
			if (!line.IsMothballed)
			{
				for (int j = 0; j < line.Count; j++)
				{
					Link link = line[j];
					if (link.State != LinkState.MOTHBALLED && link.State != LinkState.DANGLING)
					{
						CardinalDirection direction = link.Start.Direction;
						CardinalDirection direction2 = link.End.Direction;
						bool flag = false;
						LinkStopConfiguration linkStopConfiguration = default(LinkStopConfiguration);
						LinkStopConfiguration linkStopConfiguration2 = default(LinkStopConfiguration);
						if (direction == Direction.Opposite(direction2))
						{
							if (this.IsStationOnLine(station, link.Start.Position, link.End.Position))
							{
								linkStopConfiguration.Direction = link.End.Direction;
								linkStopConfiguration.Platform = link.End.Platform;
								linkStopConfiguration2.Direction = link.Start.Direction;
								linkStopConfiguration2.Platform = link.Start.Platform;
								flag = true;
							}
						}
						else
						{
							Vector2 vector;
							Geometry.TryLineIntersection(link.Start.Position, direction, link.End.Position, direction2, out vector);
							if ((vector - station.Position).sqrMagnitude < 1f)
							{
								flag = true;
								linkStopConfiguration.Direction = Direction.Opposite(link.Start.Direction);
								linkStopConfiguration.Platform = -link.Start.Platform;
								linkStopConfiguration2.Direction = Direction.Opposite(link.End.Direction);
								linkStopConfiguration2.Platform = -link.End.Platform;
							}
							else if (this.IsStationOnLine(station, link.Start.Position, vector))
							{
								flag = true;
								linkStopConfiguration.Direction = Direction.Opposite(link.Start.Direction);
								linkStopConfiguration.Platform = -link.Start.Platform;
								linkStopConfiguration2.Direction = link.Start.Direction;
								linkStopConfiguration2.Platform = link.Start.Platform;
							}
							else if (this.IsStationOnLine(station, vector, link.End.Position))
							{
								flag = true;
								linkStopConfiguration.Direction = link.End.Direction;
								linkStopConfiguration.Platform = link.End.Platform;
								linkStopConfiguration2.Direction = Direction.Opposite(link.End.Direction);
								linkStopConfiguration2.Platform = -link.End.Platform;
							}
						}
						if (flag)
						{
							if (list == null)
							{
								list = new List<City.OverlappedLink>();
							}
							list.Add(new City.OverlappedLink(link, linkStopConfiguration, linkStopConfiguration2));
							break;
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x00037D8C File Offset: 0x00035F8C
	public bool CanStationActivate(Station station)
	{
		List<City.OverlappedLink> overlappingLinks = this.GetOverlappingLinks(station);
		if (overlappingLinks != null)
		{
			for (int i = 0; i < overlappingLinks.Count; i++)
			{
				if (overlappingLinks[i].link.Line.IsBeingEdited)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x00037DD0 File Offset: 0x00035FD0
	public bool ActivateStation(Station station)
	{
		List<City.OverlappedLink> overlappingLinks = this.GetOverlappingLinks(station);
		if (overlappingLinks != null)
		{
			for (int i = 0; i < overlappingLinks.Count; i++)
			{
				if (overlappingLinks[i].link.Line.IsBeingEdited)
				{
					return false;
				}
			}
			for (int j = 0; j < overlappingLinks.Count; j++)
			{
				Link link = overlappingLinks[j].link;
				LinkStopConfiguration inConfiguration = overlappingLinks[j].inConfiguration;
				LinkStopConfiguration outConfiguration = overlappingLinks[j].outConfiguration;
				Line line = link.Line;
				link.IsPendingMothball = true;
				Link link2 = line.InsertLink(link, LineDirection.FORWARDS);
				link2.Start.Configuration = link.Start.Configuration;
				link2.End.Configuration = inConfiguration;
				link2.End.Station = station;
				Link link3 = line.InsertLink(link, LineDirection.BACKWARDS);
				link3.Start.Configuration = outConfiguration;
				link3.End.Configuration = link.End.Configuration;
				link3.Start.Station = station;
				if (link2.End.Station == station && link3.Start.Station == station)
				{
					LinkConnection.Connect(link2, link3);
					line.CommitMiddleEdit(link.PreviousLink, link.NextLink);
					line.Start(LineDirection.FORWARDS, null, true, false, false);
					if (line.IsSelected)
					{
						station.ShowHighlight(line, false);
					}
				}
				else
				{
					link2.Remove(true);
					link3.Remove(true);
					line.RollbackMiddleEdit();
				}
				line.DirtyTracks();
			}
		}
		return true;
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x00037F5C File Offset: 0x0003615C
	private bool IsStationOnLine(Station station, Vector2 lineStart, Vector2 lineEnd)
	{
		if ((lineEnd - lineStart).sqrMagnitude < 1f)
		{
			return false;
		}
		LineSegment lineSegment = new LineSegment(lineStart, lineEnd);
		float parametricCoordinate = lineSegment.GetParametricCoordinate(station.Position);
		return parametricCoordinate >= 0f && parametricCoordinate <= 1f && (lineSegment.GetPosition(parametricCoordinate * lineSegment.Length) - station.Position).sqrMagnitude < 1f;
	}

	// Token: 0x04000522 RID: 1314
	private CityDefinition definition;

	// Token: 0x04000523 RID: 1315
	private AudioEnvironment audioEnvironment;

	// Token: 0x04000524 RID: 1316
	private bool _hasPeeps = true;

	// Token: 0x04000525 RID: 1317
	private int nextStationId;

	// Token: 0x04000526 RID: 1318
	private int nextPeepId;

	// Token: 0x04000527 RID: 1319
	private int nextLinkId;

	// Token: 0x04000528 RID: 1320
	private int nextTrainId;

	// Token: 0x04000529 RID: 1321
	private int nextRailcarId;

	// Token: 0x0400052A RID: 1322
	public const int STATION_ID_BITS = 7;

	// Token: 0x0400052B RID: 1323
	private const int MAX_STATION_COUNT = 128;

	// Token: 0x0400052C RID: 1324
	private Station[] stations;

	// Token: 0x0400052D RID: 1325
	private List<Line> lines = new List<Line>();

	// Token: 0x0400052E RID: 1326
	public List<Obstacle> obstacles = new List<Obstacle>();

	// Token: 0x0400052F RID: 1327
	private bool isPreview;

	// Token: 0x04000530 RID: 1328
	private int layer;

	// Token: 0x04000531 RID: 1329
	private CityLayer cityLayer;

	// Token: 0x04000532 RID: 1330
	private Vector2 canonicalPosition = Vector2.zero;

	// Token: 0x04000533 RID: 1331
	private Vector2 origin;

	// Token: 0x04000534 RID: 1332
	private Vector2 offset;

	// Token: 0x04000535 RID: 1333
	private float zoom;

	// Token: 0x04000536 RID: 1334
	private bool hasScheduledStartAudioEvent;

	// Token: 0x04000537 RID: 1335
	private Clock clock = new Clock(4.1666665f);

	// Token: 0x04000538 RID: 1336
	private Game game;

	// Token: 0x04000539 RID: 1337
	private bool isUnarchiving;

	// Token: 0x0400053A RID: 1338
	private int pulseCount;

	// Token: 0x0400053B RID: 1339
	private CityPlanner planner;

	// Token: 0x0400053C RID: 1340
	private LinkErrorSystem linkErrorSystem;

	// Token: 0x0400053D RID: 1341
	private bool isConnectivityDirty;

	// Token: 0x0400053E RID: 1342
	private bool isInTransition;

	// Token: 0x0400053F RID: 1343
	private bool isGameVisible = true;

	// Token: 0x04000540 RID: 1344
	private bool isStationGridVisible;

	// Token: 0x04000541 RID: 1345
	private int newTripCount;

	// Token: 0x04000542 RID: 1346
	private int tripCount;

	// Token: 0x04000543 RID: 1347
	private int newPeepCount;

	// Token: 0x04000544 RID: 1348
	private int maxPeepCount;

	// Token: 0x04000545 RID: 1349
	private int newStationCount;

	// Token: 0x04000546 RID: 1350
	private float totalDistanceTravelled;

	// Token: 0x04000547 RID: 1351
	private float totalWaitingTime;

	// Token: 0x04000548 RID: 1352
	private int totalNumTransfers;

	// Token: 0x04000549 RID: 1353
	private int totalCapacity;

	// Token: 0x0400054A RID: 1354
	private int passengersInTransit;

	// Token: 0x0400054B RID: 1355
	private int impatientPeeps;

	// Token: 0x0400054C RID: 1356
	private float trackLength;

	// Token: 0x0400054D RID: 1357
	private int lastHour;

	// Token: 0x0400054E RID: 1358
	private float lastPulseTime;

	// Token: 0x0400054F RID: 1359
	private int lastPulseStep;

	// Token: 0x04000550 RID: 1360
	private int lastConnectivityUpdateFrame;

	// Token: 0x04000551 RID: 1361
	private bool isSchedulingAudioEvents = true;

	// Token: 0x04000552 RID: 1362
	private Randomator randomator;

	// Token: 0x04000553 RID: 1363
	private CityGrid cityGrid;

	// Token: 0x04000554 RID: 1364
	private static List<Station> stationsOfType = new List<Station>(32);

	// Token: 0x04000555 RID: 1365
	private float stationZoomScale = 1f;

	// Token: 0x04000558 RID: 1368
	private List<Vector2> linkIntersections = new List<Vector2>();

	// Token: 0x04000559 RID: 1369
	private const float DefaultListenerRadius = 0f;

	// Token: 0x0400055A RID: 1370
	private const float DefaultRolloffRadius = 750f;

	// Token: 0x020000FA RID: 250
	private struct OverlappedLink
	{
		// Token: 0x06000957 RID: 2391 RVA: 0x00037FE2 File Offset: 0x000361E2
		public OverlappedLink(Link link, LinkStopConfiguration inConfiguration, LinkStopConfiguration outConfiguration)
		{
			this.link = link;
			this.inConfiguration = inConfiguration;
			this.outConfiguration = outConfiguration;
		}

		// Token: 0x0400055B RID: 1371
		public Link link;

		// Token: 0x0400055C RID: 1372
		public LinkStopConfiguration inConfiguration;

		// Token: 0x0400055D RID: 1373
		public LinkStopConfiguration outConfiguration;
	}
}
