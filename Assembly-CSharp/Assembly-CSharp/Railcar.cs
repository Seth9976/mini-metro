using System;
using System.Collections.Generic;
using GAudio;
using Metro;
using UnityEngine;

// Token: 0x0200015E RID: 350
public class Railcar : FContainer, ITouchable
{
	// Token: 0x06000F99 RID: 3993 RVA: 0x00059928 File Offset: 0x00057B28
	public Railcar(Train train, int id)
	{
		this.id = id;
		this.train = train;
		this.sortOrder = (this.train.Line.Index << 16) + (this.train.Index << 8) + this.id;
		train.Link.Line.City.CityLayer.TrainLayer.AddChild(this);
		this.SetCapacity(train.Definition.Capacity, 0f);
		this.direction = LineDirection.FORWARDS;
		this.panInfo = new GATDynamicPanInfo(GATManager.DefaultPlayer, true);
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x000599F0 File Offset: 0x00057BF0
	public Railcar(Train train, RailcarArchive archive)
		: this(train, archive.Id)
	{
		for (int i = 0; i < archive.PeepCount; i++)
		{
			PeepArchive peep = archive.GetPeep(i);
			this.AddPeep(new Peep(this.Train.Line.Theme, peep), peep.Index);
		}
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00059A48 File Offset: 0x00057C48
	public void Release(bool tween = true, float delay = 0f)
	{
		this.train = null;
		this.FrontLink = null;
		this.RearLink = null;
		if (tween)
		{
			this.ScaleOut(0.45f, delay);
		}
		else
		{
			base.RemoveFromContainer();
		}
		if (this.linkedRailcar != null && this.linkedRailcar.Train != null)
		{
			if (this.state == RailcarState.PENDING)
			{
				for (int i = 0; i < this.linkedRailcar.Train.RailcarCount; i++)
				{
					Railcar railcar = this.linkedRailcar.Train.GetRailcar(i);
					if (railcar.linkedRailcar == this)
					{
						railcar.State = RailcarState.ACTIVE;
					}
				}
			}
			else if (this.state == RailcarState.MOTHBALLED)
			{
				if (this.linkedRailcar is Locomotive)
				{
					for (int j = 0; j < this.linkedRailcar.Train.RailcarCount; j++)
					{
						this.linkedRailcar.Train.GetRailcar(j).State = RailcarState.ACTIVE;
					}
				}
				else
				{
					this.linkedRailcar.State = RailcarState.ACTIVE;
				}
			}
			this.linkedRailcar.LinkedRailcar = null;
			this.linkedRailcar = null;
		}
		this.panInfo.Active = false;
	}

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00059B59 File Offset: 0x00057D59
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00059B61 File Offset: 0x00057D61
	public override void HandleAddedToStage()
	{
		base.UpdateMatrix();
		base.HandleAddedToStage();
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00059B70 File Offset: 0x00057D70
	public virtual void Update(TimeInterval time)
	{
		this.sprite.scale = this.train.SelectionScale;
		if (this.directionalSprite != null)
		{
			this.directionalSprite.scale = this.train.SelectionScale;
		}
		base.UpdateMatrix();
		this.peeps.Update(time, 1f);
		Game game = this.Train.Line.City.Game;
		if (this.directionalSprite != null && game != null)
		{
			if (game.IsPaused && !game.IsLocked && this.directionalSprite.container == null)
			{
				this.sprite.RemoveFromContainer();
				base.AddChildAtStart(this.directionalSprite);
				return;
			}
			if (!game.IsPaused && this.sprite.container == null)
			{
				this.directionalSprite.RemoveFromContainer();
				base.AddChildAtStart(this.sprite);
			}
		}
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00059C50 File Offset: 0x00057E50
	public TrackPosition SetPosition(TrackCursor trackCursor)
	{
		float frontBogiePosition = this.FrontBogiePosition;
		float rearBogiePosition = this.RearBogiePosition;
		Link link;
		if ((link = this.RearLink) == null)
		{
			link = this.FrontLink ?? this.train.Link.Link;
		}
		Link link2 = link;
		DirectedTrack directedTrack = new DirectedTrack((this.Direction == LineDirection.FORWARDS) ? link2.FirstTrack : link2.LastTrack, this.Direction);
		TrackPosition trackPosition = trackCursor.Position;
		TrackPosition trackPosition2 = trackCursor.MoveAlongChord(frontBogiePosition - rearBogiePosition, directedTrack);
		this.direction = trackCursor.Direction;
		if ((trackPosition2.TrackDistance < 0f || trackPosition2.TrackDistance > trackPosition2.Track.Length) && ((trackPosition2.TrackDistance < 0f) ? (-trackPosition2.TrackDistance) : (trackPosition2.TrackDistance - trackPosition2.Track.Length)) > -rearBogiePosition)
		{
			trackPosition2 = trackCursor.Move(0f, directedTrack, false);
			trackPosition = new TrackCursor(trackCursor).Move(-(frontBogiePosition - rearBogiePosition), directedTrack, true);
			this.direction = trackCursor.Direction;
		}
		Vector2 vector = (trackPosition.Position - trackPosition2.Position) / (Mathf.Abs(frontBogiePosition) + Mathf.Abs(rearBogiePosition));
		base.SetPosition(trackPosition2.Position + vector * Mathf.Abs(rearBogiePosition));
		base.rotation = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
		this.FrontLink = trackPosition.Link;
		this.RearLink = trackPosition2.Link;
		this.footprint.Start = trackPosition.Position;
		this.footprint.End = trackPosition2.Position;
		float gain = this.Gain;
		float pan = this.Train.Line.City.GetPan(base.GetPosition());
		this.panInfo.SetGainForChannel((1f - pan) * gain, 0);
		this.panInfo.SetGainForChannel(pan * gain, 1);
		return trackPosition2;
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00059E4A File Offset: 0x0005804A
	public void AddPeep(Peep peep, int index = -1)
	{
		if (this.scheduledEmbarks.Contains(peep))
		{
			this.scheduledEmbarks.Remove(peep);
		}
		peep.Color = this.Train.PeepColor;
		this.peeps.AddPeep(peep, index);
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x00059E85 File Offset: 0x00058085
	public void RemovePeep(Peep peep)
	{
		if (this.scheduledDisembarks.Contains(peep))
		{
			this.scheduledDisembarks.Remove(peep);
		}
		this.peeps.RemovePeep(peep);
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00059EAE File Offset: 0x000580AE
	public bool ContainsPeep(Peep peep)
	{
		return this.peeps.ContainsPeep(peep);
	}

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x00059EBC File Offset: 0x000580BC
	public List<Peep> Peeps
	{
		get
		{
			return this.peeps.Peeps;
		}
	}

	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00059EC9 File Offset: 0x000580C9
	public Peep RandomPeep
	{
		get
		{
			return this.peeps.RandomPeep;
		}
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x00059ED6 File Offset: 0x000580D6
	public int GetPeepIndex(Peep peep)
	{
		return this.peeps.GetPeepIndex(peep);
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x00059EE4 File Offset: 0x000580E4
	public int GetPeepOrder(Peep peep)
	{
		return this.peeps.GetPeepOrder(peep);
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x00059EF2 File Offset: 0x000580F2
	public void VisitStation(Station station)
	{
		this.peeps.VisitStation(station);
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x00059F00 File Offset: 0x00058100
	public void RecordDistance(float distance)
	{
		this.peeps.RecordDistance(distance);
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x00059F0E File Offset: 0x0005810E
	public List<Peep> GetPeepsGoingToStationOnTrain(Station currentStation, Station nextStation, Train train, int maxPeepCount)
	{
		return this.peeps.GetPeepsGoingToStationOnTrain(currentStation, nextStation, train, null, maxPeepCount);
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x00059F21 File Offset: 0x00058121
	public List<Peep> GetPeepsNotGoingToStationOnTrain(Station currentStation, Station nextStation, Train train, int maxPeepCount)
	{
		return this.peeps.GetPeepsNotGoingToStationOnTrain(currentStation, nextStation, train, maxPeepCount);
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x00059F34 File Offset: 0x00058134
	public void SchedulePeepEmbark(Peep peep)
	{
		if (this.scheduledEmbarks.Contains(peep))
		{
			global::Metro.Debug.LogWarning("Attempting to queue embark for peep {0} to railcar {1}, already queued.", new object[] { peep.Id, this.Id });
			return;
		}
		this.scheduledEmbarks.Add(peep);
		peep.CancelReservation();
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x00059F90 File Offset: 0x00058190
	public void SchedulePeepDisembark(Peep peep)
	{
		if (this.scheduledDisembarks.Contains(peep))
		{
			global::Metro.Debug.LogWarning("Attempting to queue disembark for peep {0} to railcar {1}, already queued.", new object[] { peep.Id, this.Id });
			return;
		}
		this.scheduledDisembarks.Add(peep);
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x00059FE4 File Offset: 0x000581E4
	public void ClearSchedule()
	{
		while (this.scheduledEmbarks.Count > 0)
		{
			if (this.scheduledEmbarks[0].EmbarkingToRailcar == this)
			{
				this.scheduledEmbarks[0].ScheduleEmbark(null, -1f);
			}
			this.scheduledEmbarks.RemoveAt(0);
		}
		while (this.scheduledDisembarks.Count > 0)
		{
			if (this.scheduledDisembarks[0].IsDisembarking)
			{
				this.scheduledDisembarks[0].ScheduleDisembark(null, -1f);
			}
			this.scheduledDisembarks.RemoveAt(0);
		}
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x0005A07E File Offset: 0x0005827E
	public void ScheduleRelease(float time)
	{
		this.releaseTime = time;
	}

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0005A087 File Offset: 0x00058287
	public float ReleaseTime
	{
		get
		{
			return this.releaseTime;
		}
	}

	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x0005A08F File Offset: 0x0005828F
	public bool IsReleaseScheduled
	{
		get
		{
			return this.releaseTime >= 0f;
		}
	}

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0005A0A1 File Offset: 0x000582A1
	public Train Train
	{
		get
		{
			return this.train;
		}
	}

	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x0005A0A9 File Offset: 0x000582A9
	// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x0005A0B6 File Offset: 0x000582B6
	public Color32 Color
	{
		get
		{
			return this.sprite.color;
		}
		set
		{
			this.sprite.color = value;
			if (this.directionalSprite != null)
			{
				this.directionalSprite.color = value;
			}
		}
	}

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0005A0D8 File Offset: 0x000582D8
	public int Capacity
	{
		get
		{
			return this.train.Definition.Capacity;
		}
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x0005A0EC File Offset: 0x000582EC
	private void SetCapacity(int capacity, float delay = 0f)
	{
		int num = (capacity + 1) / 2;
		float num2 = 52f;
		float num3 = (float)num * 13f;
		num3 += (num2 - num3) * 0.5f;
		float num4 = 13f;
		float num5 = num3 / (float)num;
		float num6 = num5 * (float)(num - 1) * 0.5f;
		if (this.peeps == null)
		{
			this.peepSeparation = num5;
			this.peeps = new PeepContainer(capacity, 2, new Vector2(num4, num5), true, this.sortOrder * 2, this.train.City.HasPeeps);
			this.peeps.PartitionId = Main.Instance.Scene.TrainPartitionId;
			this.peeps.SetPosition(num4 * 1f * -0.5f, num6);
			this.peeps.scale = 0.75f;
			this.AddChild(this.peeps);
			this.Length = num3;
			return;
		}
		this.peeps.SetPosition(num4 * 1f * -0.5f, num6);
		this.peeps.PeepSpacing = new Vector2(num4, num5);
		this.PeepSeparation = num5;
		this.peeps.y = num6;
	}

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0005A47E File Offset: 0x0005867E
	// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0005A210 File Offset: 0x00058410
	public RailcarState State
	{
		get
		{
			return this.state;
		}
		set
		{
			if (this.state == value)
			{
				if (this.Train != null)
				{
					if ((this.state == RailcarState.PENDING || this.Train.Locomotive.State == RailcarState.PENDING) && !this.Color.Equals(this.Train.Line.MothballedColor))
					{
						if (this.colorTween != null)
						{
							this.colorTween.destroy();
							this.colorTween = null;
						}
						this.Color = this.Train.Line.MothballedColor;
						return;
					}
					if (this.state == RailcarState.MOTHBALLED && !this.Color.Equals(this.Train.Line.MothballedColor))
					{
						this.colorTween = this.TweenToColor(this.Train.Line.MothballedColor, 0.45f);
						return;
					}
					if (this.state == RailcarState.ACTIVE && !this.Color.Equals(this.Train.Line.Color))
					{
						this.colorTween = this.TweenToColor(this.Train.Line.Color, 0.45f);
					}
				}
				return;
			}
			this.state = value;
			if (this.Train != null)
			{
				if (this.state == RailcarState.PENDING || this.Train.Locomotive.State == RailcarState.PENDING)
				{
					if (this.colorTween != null)
					{
						this.colorTween.destroy();
						this.colorTween = null;
					}
					this.Color = this.Train.Line.MothballedColor;
				}
				else if (this.state == RailcarState.MOTHBALLED)
				{
					this.colorTween = this.TweenToColor(this.Train.Line.MothballedColor, 0.45f);
				}
				else if (this.state == RailcarState.ACTIVE)
				{
					this.colorTween = this.TweenToColor(this.Train.Line.Color, 0.45f);
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.RailcarStarts, this, null, false));
				}
			}
			if (this.colorTween != null)
			{
				this.colorTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnColorTweenComplete));
			}
			if (this.Train != null && this.Train.City != null)
			{
				this.Train.City.DirtyConnectivity();
			}
			this.HandleStateChanged(this.state);
		}
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x0005A488 File Offset: 0x00058688
	public GoTween TweenToColor(Color32 color, float duration)
	{
		if (this.colorTween != null)
		{
			this.colorTween.destroy();
			this.colorTween = null;
		}
		this.colorTween = Go.to(this, duration, new GoTweenConfig().color32Prop("Color", color, false).setEaseType(GoEaseType.SineInOut));
		return this.colorTween;
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x0005A4D9 File Offset: 0x000586D9
	private void OnColorTweenComplete(AbstractGoTween tween)
	{
		this.colorTween = null;
	}

	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0005A4EB File Offset: 0x000586EB
	// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0005A4E2 File Offset: 0x000586E2
	public Railcar LinkedRailcar
	{
		get
		{
			return this.linkedRailcar;
		}
		set
		{
			this.linkedRailcar = value;
		}
	}

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0005A4F3 File Offset: 0x000586F3
	public int PeepCount
	{
		get
		{
			return this.peeps.Count;
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x0005A500 File Offset: 0x00058700
	public int NumPeepsOfType(StationType type)
	{
		return this.peeps.PeepTypeCount(type);
	}

	// Token: 0x1700046D RID: 1133
	// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0005A50E File Offset: 0x0005870E
	public int ScheduledPeepCount
	{
		get
		{
			return this.PeepCount + this.scheduledEmbarks.Count - this.scheduledDisembarks.Count;
		}
	}

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0005A52E File Offset: 0x0005872E
	public int FreePeepCapacity
	{
		get
		{
			return this.peeps.FreeCapacity;
		}
	}

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0005A53B File Offset: 0x0005873B
	public int ScheduledFreePeepCapacity
	{
		get
		{
			return this.peeps.FreeCapacity - this.scheduledEmbarks.Count + this.scheduledDisembarks.Count;
		}
	}

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0005A560 File Offset: 0x00058760
	public string PeepDebug
	{
		get
		{
			string text = "(";
			for (int i = 0; i < this.peeps.Count; i++)
			{
				if (i > 0)
				{
					text += ", ";
				}
				text += this.peeps.GetPeep(i).Id.ToString();
			}
			text += ")";
			if (this.scheduledEmbarks.Count > 0)
			{
				text += " +(";
				for (int j = 0; j < this.scheduledEmbarks.Count; j++)
				{
					if (j > 0)
					{
						text += ", ";
					}
					text += this.scheduledEmbarks[j].Id.ToString();
				}
				text += ")";
			}
			if (this.scheduledDisembarks.Count > 0)
			{
				text += " -(";
				for (int k = 0; k < this.scheduledDisembarks.Count; k++)
				{
					if (k > 0)
					{
						text += ", ";
					}
					text += this.scheduledDisembarks[k].Id.ToString();
				}
				text += ")";
			}
			return text;
		}
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x0005A6A4 File Offset: 0x000588A4
	public Peep GetPeep(int peepIndex)
	{
		return this.peeps.GetPeep(peepIndex);
	}

	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0005A6B2 File Offset: 0x000588B2
	// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0005A6BC File Offset: 0x000588BC
	public float Length
	{
		get
		{
			return this.length;
		}
		set
		{
			if (this.length == value)
			{
				return;
			}
			this.length = value;
			if (this.sprite == null)
			{
				this.sprite = GeoFactory.Instance.GetRailcarSprite(this.Train.Color, this.AssetType, this.Capacity, false, Main.Instance.Scene.TrainPartitionId, this.Train.Line.City.Layer);
				int num = this.sortOrder * 2 + 1;
				this.sprite.SortOrder = num;
				base.AddChildAtStart(this.sprite);
				if (Asset.IsRectangularLocomotive(this.AssetType))
				{
					this.directionalSprite = GeoFactory.Instance.GetRailcarSprite(this.Train.Color, this.AssetType, this.Capacity, true, Main.Instance.Scene.TrainPartitionId, this.Train.Line.City.Layer);
					this.directionalSprite.SortOrder = num;
				}
			}
		}
	}

	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0005A7BC File Offset: 0x000589BC
	public float FrontBogiePosition
	{
		get
		{
			float num = this.Length;
			if (this.AssetType == AssetType.Shinkansen)
			{
				num *= 1.8f;
			}
			float num2 = (num - 26f) * 0.5f;
			if (num2 <= 0f)
			{
				num2 = num * 0.25f;
			}
			return num2;
		}
	}

	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x0005A800 File Offset: 0x00058A00
	public float RearBogiePosition
	{
		get
		{
			float num = (this.Length - 26f) * 0.5f;
			if (num <= 0f)
			{
				num = this.Length * 0.25f;
			}
			return -num;
		}
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0005A837 File Offset: 0x00058A37
	// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0005A83F File Offset: 0x00058A3F
	public float PeepSeparation
	{
		get
		{
			return this.peepSeparation;
		}
		set
		{
			if (this.peepSeparation == value)
			{
				return;
			}
			this.peepSeparation = value;
			this.peeps.PeepSpacing = new Vector2(this.peeps.PeepSpacing.x, value);
		}
	}

	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0005A8D5 File Offset: 0x00058AD5
	// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x0005A874 File Offset: 0x00058A74
	public Link FrontLink
	{
		get
		{
			return this.frontLink;
		}
		set
		{
			if (this.frontLink != value)
			{
				if (this.frontLink != null && this.rearLink != this.frontLink)
				{
					this.frontLink.RemoveRailcar(this);
				}
				this.frontLink = value;
				if (this.frontLink != null && this.rearLink != this.frontLink)
				{
					this.frontLink.AddRailcar(this);
				}
			}
		}
	}

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0005A941 File Offset: 0x00058B41
	// (set) Token: 0x06000FCB RID: 4043 RVA: 0x0005A8E0 File Offset: 0x00058AE0
	public Link RearLink
	{
		get
		{
			return this.rearLink;
		}
		set
		{
			if (this.rearLink != value)
			{
				if (this.rearLink != null && this.frontLink != this.rearLink)
				{
					this.rearLink.RemoveRailcar(this);
				}
				this.rearLink = value;
				if (this.rearLink != null && this.frontLink != this.rearLink)
				{
					this.rearLink.AddRailcar(this);
				}
			}
		}
	}

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0005A949 File Offset: 0x00058B49
	public LineDirection Direction
	{
		get
		{
			return this.direction;
		}
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x0005A951 File Offset: 0x00058B51
	public float DistanceToPoint(Vector2 globalPoint)
	{
		return Mathf.Max(0f, Geometry.GetDistance(this.footprint, globalPoint) - 13f);
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0005A96F File Offset: 0x00058B6F
	public float Pan
	{
		get
		{
			return this.Train.Line.City.GetPan(base.GetPosition());
		}
	}

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x0005A98C File Offset: 0x00058B8C
	public float Gain
	{
		get
		{
			return this.Train.Line.City.GetGain(base.GetPosition(), -1f, -1f) * this.Train.Line.Gain;
		}
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x0005A9C4 File Offset: 0x00058BC4
	public void HandleTouchBegan(Game game, Vector2 globalPosition)
	{
		if (game.IsEditModeActive)
		{
			game.StationEditor.HandleLinkTouchBegan(this.train.Link.Link);
			return;
		}
		if (!game.City.Definition.IsUgc || game.City.Definition.CanEditTrains == null)
		{
			if (game.CanMoveAssets)
			{
				this.touchPosition = globalPosition;
				this.isTouched = true;
				return;
			}
			game.TipSystem.ShowExtremeTip();
			return;
		}
		else
		{
			if (game.CanMoveAssets && game.City.Definition.CanEditTrains[this.Train.Line.Index])
			{
				this.touchPosition = globalPosition;
				this.isTouched = true;
				return;
			}
			if (game.CanMoveAssets)
			{
				game.TipSystem.HandleAttemptEditPermanentLineTrains();
				return;
			}
			game.TipSystem.ShowExtremeTip();
			return;
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x0005AAA0 File Offset: 0x00058CA0
	public void HandleTouchMoved(Game game, Vector2 position)
	{
		if (this.isTouched && position != this.touchPosition)
		{
			this.isTouched = false;
			for (int i = 0; i < this.Train.RailcarCount; i++)
			{
				if (this.Train.GetRailcar(i).State == RailcarState.PENDING)
				{
					return;
				}
			}
			if (this.Train.Line.IsMothballed)
			{
				return;
			}
			AssetType assetType = this.AssetType;
			Railcar railcar = this;
			if (Asset.IsLocomotive(assetType))
			{
				if (railcar.State == RailcarState.MOTHBALLED)
				{
					return;
				}
			}
			else if (assetType == AssetType.Carriage)
			{
				railcar = null;
				for (int j = this.Train.RailcarCount - 1; j >= 1; j--)
				{
					Railcar railcar2 = this.Train.GetRailcar(j);
					if (railcar2.State == RailcarState.ACTIVE)
					{
						railcar = railcar2;
						break;
					}
				}
			}
			if (railcar == null)
			{
				return;
			}
			game.AssetBuilder.NewAsset(this.AssetType, this.Capacity, position, railcar);
		}
	}

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0005AB81 File Offset: 0x00058D81
	public GATDynamicPanInfo PanInfo
	{
		get
		{
			return this.panInfo;
		}
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchEnded(Game game, Vector2 position)
	{
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x0005AB89 File Offset: 0x00058D89
	public void HandleSingleTap(Game game)
	{
		if (DevTrainView.Instance.Train == this.Train)
		{
			DevTrainView.Instance.Train = null;
			return;
		}
		DevTrainView.Instance.Train = this.Train;
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleDoubleTap(Game game)
	{
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchOver(Game game, Vector2 position)
	{
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchOut(Game game, Vector2 position)
	{
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool OnlyTouchOnMove
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x0005ABBC File Offset: 0x00058DBC
	public RailcarArchive CreateArchive()
	{
		RailcarArchive railcarArchive = new RailcarArchive();
		railcarArchive.Id = this.Id;
		List<Peep> list = this.peeps.Peeps;
		for (int i = 0; i < list.Count; i++)
		{
			railcarArchive.AddPeep(list[i].CreateArchive(this.peeps.GetPeepIndex(list[i])));
		}
		return railcarArchive;
	}

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0005AC1D File Offset: 0x00058E1D
	public virtual AssetType AssetType
	{
		get
		{
			return AssetType.Carriage;
		}
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void HandleStateChanged(RailcarState newState)
	{
	}

	// Token: 0x04000865 RID: 2149
	private Train train;

	// Token: 0x04000866 RID: 2150
	private RailcarState state;

	// Token: 0x04000867 RID: 2151
	private float length;

	// Token: 0x04000868 RID: 2152
	private float peepSeparation;

	// Token: 0x04000869 RID: 2153
	private FInstancedGeoSprite sprite;

	// Token: 0x0400086A RID: 2154
	private FInstancedGeoSprite directionalSprite;

	// Token: 0x0400086B RID: 2155
	private PeepContainer peeps;

	// Token: 0x0400086C RID: 2156
	private List<Peep> scheduledEmbarks = new List<Peep>(16);

	// Token: 0x0400086D RID: 2157
	private List<Peep> scheduledDisembarks = new List<Peep>(16);

	// Token: 0x0400086E RID: 2158
	private float releaseTime = -1f;

	// Token: 0x0400086F RID: 2159
	private Link frontLink;

	// Token: 0x04000870 RID: 2160
	private Link rearLink;

	// Token: 0x04000871 RID: 2161
	private LineDirection direction;

	// Token: 0x04000872 RID: 2162
	private LineSegment footprint;

	// Token: 0x04000873 RID: 2163
	private Vector2 touchPosition;

	// Token: 0x04000874 RID: 2164
	private bool isTouched;

	// Token: 0x04000875 RID: 2165
	private GoTween colorTween;

	// Token: 0x04000876 RID: 2166
	private Railcar linkedRailcar;

	// Token: 0x04000877 RID: 2167
	private GATDynamicPanInfo panInfo;

	// Token: 0x04000878 RID: 2168
	private int id;

	// Token: 0x04000879 RID: 2169
	private int sortOrder;
}
