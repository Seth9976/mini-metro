using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000140 RID: 320
public class Peep : FContainer, ITouchable
{
	// Token: 0x06000D7E RID: 3454 RVA: 0x000500F8 File Offset: 0x0004E2F8
	public Peep(Theme theme, StationType type, int id)
	{
		if (Peep.popTween == null)
		{
			Peep.popTween = new Tween();
			Peep.popTween.AddKeyframe(0f, new TweenKeyframe(Vector2.zero, 0f, 0f));
			Peep.popTween.AddKeyframe(0.067f, new TweenKeyframe(Vector2.zero, 20f, 1.25f));
			Peep.popTween.AddKeyframe(0.067f, new TweenKeyframe(Vector2.zero, -10f, 0.9f));
			Peep.popTween.AddKeyframe(0.067f, new TweenKeyframe(Vector2.zero, 5f, 1.05f));
			Peep.popTween.AddKeyframe(0.067f, new TweenKeyframe(Vector2.zero, -2f, 1f));
			Peep.popTween.AddKeyframe(0.033f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.shoutTween = new Tween();
			Peep.shoutTween.AddKeyframe(0f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.shoutTween.AddKeyframe(0.033f, new TweenKeyframe(Vector2.zero, 0f, 1.2f));
			Peep.shoutTween.AddKeyframe(0.067f, new TweenKeyframe(Vector2.zero, 0f, 1.2f));
			Peep.shoutTween.AddKeyframe(0.1f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.shoutTween.AddKeyframe(0.1f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.shoutTween.AddKeyframe(0.033f, new TweenKeyframe(Vector2.zero, 0f, 1.2f));
			Peep.shoutTween.AddKeyframe(0.067f, new TweenKeyframe(Vector2.zero, 0f, 1.2f));
			Peep.shoutTween.AddKeyframe(0.1f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.jumpTween = new Tween();
			Peep.jumpTween.AddKeyframe(0f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.jumpTween.AddKeyframe(0.134f, new TweenKeyframe(new Vector2(0f, 5f), -6f, 1f));
			Peep.jumpTween.AddKeyframe(0.133f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.jumpTween.AddKeyframe(0.133f, new TweenKeyframe(new Vector2(0f, 5f), 5f, 1f));
			Peep.jumpTween.AddKeyframe(0.134f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.jumpTween.AddKeyframe(0.133f, new TweenKeyframe(new Vector2(0f, 5f), -5f, 1f));
			Peep.jumpTween.AddKeyframe(0.133f, new TweenKeyframe(Vector2.zero, 0f, 1f));
			Peep.jumpTween.AddKeyframe(0.134f, new TweenKeyframe(new Vector2(0f, 5f), 5f, 1f));
			Peep.jumpTween.AddKeyframe(0.133f, new TweenKeyframe(Vector2.zero, 0f, 1f));
		}
		this.type = type;
		this.typeIndex = StationTypes.GetIndexForStationType(this.type);
		this.GenerateGeo(theme);
		this.jumpDelay = RXRandom.Float(0.06666667f);
		this.startWaitTime = -1f;
		this.id = id;
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x00050535 File Offset: 0x0004E735
	public Peep(Theme theme, PeepArchive archive)
		: this(theme, archive.Type, archive.Id)
	{
		this.stationAbandonTime = archive.StationAbandonTime;
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x00050558 File Offset: 0x0004E758
	~Peep()
	{
		if (DevPathfindView.Instance.Peep == this)
		{
			DevPathfindView.Instance.RemoveDebugging();
		}
	}

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00050598 File Offset: 0x0004E798
	// (set) Token: 0x06000D82 RID: 3458 RVA: 0x000505A0 File Offset: 0x0004E7A0
	public Vector2 Position
	{
		get
		{
			return this.position;
		}
		set
		{
			this.position = value;
			base.SetPosition(value);
		}
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x000505B0 File Offset: 0x0004E7B0
	public PeepArchive CreateArchive(int index = -1)
	{
		return new PeepArchive(this.Id, this.Type, index, this.stationAbandonTime);
	}

	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06000D84 RID: 3460 RVA: 0x000505CA File Offset: 0x0004E7CA
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x000505D2 File Offset: 0x0004E7D2
	public void Release()
	{
		base.RemoveAllChildren();
		base.RemoveFromContainer();
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x000505E0 File Offset: 0x0004E7E0
	public void Pop()
	{
		this.playingPopTween = true;
		this.playingShoutTween = false;
		this.playingJumpTween = false;
		this.tweenTime = 0f;
		if (this.Sprite != null)
		{
			this.Sprite.scale = 0f;
		}
	}

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0005061A File Offset: 0x0004E81A
	public bool IsPopping
	{
		get
		{
			return this.playingPopTween;
		}
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x00050624 File Offset: 0x0004E824
	public void Reset()
	{
		this.IsImpatient = false;
		base.rotation = 0f;
		base.scale = 1f;
		this.Sprite.y = 0f;
		this.Sprite.scale = 1f;
		this.playingPopTween = false;
		this.playingShoutTween = false;
		this.playingJumpTween = false;
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x00050684 File Offset: 0x0004E884
	public void Update(TimeInterval time, float zoomScale)
	{
		float unpausedScaledDelta = time.UnpausedScaledDelta;
		if (this.playingPopTween)
		{
			this.tweenTime += unpausedScaledDelta;
			this.popScale = Peep.popTween.TweenFNode(this.tweenTime, this, this.Position);
			if (this.tweenTime >= Peep.popTween.Duration)
			{
				this.playingPopTween = false;
			}
		}
		else
		{
			this.popScale = 1f;
		}
		if (this.playingShoutTween)
		{
			this.tweenTime += unpausedScaledDelta;
			this.shoutScale = Peep.shoutTween.TweenFNode(this.tweenTime, this, this.Position);
			if (this.tweenTime >= Peep.shoutTween.Duration)
			{
				this.playingShoutTween = false;
			}
			if (this.shoutFrameCount < 2 && ((this.shoutFrameCount == 0 && this.tweenTime > 0.033f) || (this.shoutFrameCount == 1 && this.tweenTime > 0.333f)))
			{
				this.shoutFrameCount++;
				this.DoShout();
			}
		}
		else
		{
			this.shoutScale = 1f;
		}
		if (this.playingJumpTween)
		{
			this.tweenTime += unpausedScaledDelta;
			Peep.jumpTween.TweenFNode(this.tweenTime, this, this.Position);
			if (this.tweenTime >= Peep.jumpTween.Duration)
			{
				this.playingJumpTween = false;
			}
		}
		if (zoomScale != this.zoomScale)
		{
			this.zoomScale = zoomScale;
		}
		this.Sprite.scale = this.zoomScale * this.popScale * this.shoutScale;
		this.UpdateSpritePositions();
		if (this.shoutTime >= 0f)
		{
			this.shoutTime += time.Delta;
			int num;
			if (this.shoutTime > Peep.ShoutDuration)
			{
				num = -1;
				this.shoutTime = -1f;
			}
			else
			{
				num = Mathf.Clamp(Mathf.FloorToInt(this.shoutTime / (Peep.ShoutDuration / (float)Peep.ShoutFrameCount)), 0, Peep.ShoutFrameCount - 1);
			}
			int num2 = ((num < 0) ? (-1) : Peep.ShoutFrameIndices[num]);
			for (int i = 0; i < this.shoutSprites.Length; i++)
			{
				bool flag = i == num2;
				if (flag && this.shoutSprites[i].container != this)
				{
					this.AddChild(this.shoutSprites[i]);
					this.shoutSprites[i].MoveToBack();
				}
				else if (!flag && this.shoutSprites[i].container == this)
				{
					this.shoutSprites[i].RemoveFromContainer();
				}
			}
		}
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x000508F2 File Offset: 0x0004EAF2
	public void UpdateSpritePositions()
	{
		if (this.batchedSprite != null)
		{
			this.batchedSprite.x = base.x;
			this.batchedSprite.y = base.y;
		}
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0005091E File Offset: 0x0004EB1E
	public override void HandleAddedToStage()
	{
		base.HandleAddedToStage();
		this.UpdateSpritePositions();
	}

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0005092C File Offset: 0x0004EB2C
	// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00050950 File Offset: 0x0004EB50
	public Color32 Color
	{
		get
		{
			if (this.batchedSprite != null)
			{
				return this.batchedSprite.color;
			}
			return this.instancedSprite.color;
		}
		set
		{
			if (this.batchedSprite != null)
			{
				this.batchedSprite.color = value;
			}
			else
			{
				this.instancedSprite.color = value;
			}
			for (int i = 0; i < this.shoutSprites.Length; i++)
			{
				if (this.shoutSprites[i] != null)
				{
					this.shoutSprites[i].color = value;
				}
			}
		}
	}

	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000509AA File Offset: 0x0004EBAA
	// (set) Token: 0x06000D8F RID: 3471 RVA: 0x000509B4 File Offset: 0x0004EBB4
	public PeepContainer PeepContainer
	{
		get
		{
			return this.peepContainer;
		}
		set
		{
			this.peepContainer = value;
			this.EnsureSpriteLayerMatchesContainer();
			if (this.peepContainer != null)
			{
				if (this.Alpha == 0)
				{
					this.peepContainer.RemoveChild(this);
				}
				if (this.instancedSprite != null)
				{
					this.instancedSprite.partitionId = this.peepContainer.PartitionId;
				}
			}
		}
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00050A08 File Offset: 0x0004EC08
	// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00050A18 File Offset: 0x0004EC18
	public int Alpha
	{
		get
		{
			return this.Sprite.alpha;
		}
		set
		{
			bool flag = (float)this.Alpha > 0f;
			this.Sprite.alpha = value;
			for (int i = 0; i < this.shoutSprites.Length; i++)
			{
				if (this.shoutSprites[i] != null)
				{
					this.shoutSprites[i].alpha = value;
				}
			}
			bool flag2 = (float)this.Alpha > 0f;
			if (this.peepContainer != null && flag2 != flag)
			{
				if (flag2)
				{
					this.peepContainer.AddChild(this);
					return;
				}
				this.peepContainer.RemoveChild(this);
			}
		}
	}

	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00050AA2 File Offset: 0x0004ECA2
	// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00050AAC File Offset: 0x0004ECAC
	public bool IsImpatient
	{
		get
		{
			return this.isImpatient;
		}
		set
		{
			if (this.isImpatient == value)
			{
				return;
			}
			this.isImpatient = value;
			if (!this.isImpatient)
			{
				this.playingShoutTween = false;
				this.playingJumpTween = false;
				base.rotation = 0f;
				this.Sprite.y = 0f;
				this.Sprite.rotation = 0f;
				this.shoutTime = -1f;
				for (int i = 0; i < this.shoutSprites.Length; i++)
				{
					this.shoutSprites[i].RemoveFromContainer();
				}
			}
		}
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x00050B36 File Offset: 0x0004ED36
	public void EnsureSpriteLayerMatchesContainer()
	{
		if (this.peepContainer != null && this.batchedSprite != null)
		{
			this.batchedSprite.Layer = this.peepContainer.Layer;
		}
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x00050B60 File Offset: 0x0004ED60
	public void UpdateComplaintAnim(TimeInterval time, PeepComplaintAnimPhase phase, bool isGamePaused)
	{
		if (!this.isComplaining || isGamePaused)
		{
			return;
		}
		if (phase == PeepComplaintAnimPhase.Shout)
		{
			this.playingJumpTween = false;
			this.playingShoutTween = true;
			this.tweenTime = 0f;
			this.shoutFrameCount = 0;
			return;
		}
		if (phase == PeepComplaintAnimPhase.Jump)
		{
			this.playingShoutTween = false;
			this.playingJumpTween = true;
			this.tweenTime = -this.jumpDelay;
			this.isComplaining = false;
			this.isComplaintForced = false;
		}
	}

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00050BCD File Offset: 0x0004EDCD
	// (set) Token: 0x06000D97 RID: 3479 RVA: 0x00050BD5 File Offset: 0x0004EDD5
	public bool IsComplaintForced
	{
		get
		{
			return this.isComplaintForced;
		}
		set
		{
			this.isComplaintForced = value;
			if (value && !this.IsImpatient)
			{
				this.IsImpatient = true;
			}
		}
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x00050BF0 File Offset: 0x0004EDF0
	public void Complain()
	{
		this.isComplaining = true;
		this.complaintCount++;
	}

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06000D99 RID: 3481 RVA: 0x00050C07 File Offset: 0x0004EE07
	public int ComplaintCount
	{
		get
		{
			return this.complaintCount;
		}
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x00050C10 File Offset: 0x0004EE10
	public void ScheduleEmbark(Railcar railcar = null, float embarkTime = -1f)
	{
		if (railcar != null && embarkTime >= 0f)
		{
			railcar.SchedulePeepEmbark(this);
		}
		if (railcar != null && this.embarkingToRailcar != null)
		{
			string.Format("Peep {0} overwriting embark ({1}, {2}) with ({3}, {4})", new object[]
			{
				this.Id,
				this.embarkingToRailcar.Id,
				this.embarkTime,
				railcar.Id,
				embarkTime
			});
		}
		this.embarkingToRailcar = railcar;
		this.embarkTime = embarkTime;
	}

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00050C9F File Offset: 0x0004EE9F
	public bool IsEmbarking
	{
		get
		{
			return this.embarkTime != -1f && this.embarkingToRailcar != null;
		}
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00050CB9 File Offset: 0x0004EEB9
	public Train EmbarkingToTrain
	{
		get
		{
			if (this.embarkingToRailcar != null)
			{
				return this.embarkingToRailcar.Train;
			}
			return null;
		}
	}

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00050CD0 File Offset: 0x0004EED0
	public Railcar EmbarkingToRailcar
	{
		get
		{
			return this.embarkingToRailcar;
		}
	}

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00050CD8 File Offset: 0x0004EED8
	public float EmbarkTime
	{
		get
		{
			return this.embarkTime;
		}
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x00050CE0 File Offset: 0x0004EEE0
	public void ScheduleDisembark(Railcar railcar = null, float disembarkTime = -1f)
	{
		if (railcar != null && disembarkTime >= 0f)
		{
			railcar.SchedulePeepDisembark(this);
		}
		if (disembarkTime != -1f && this.disembarkTime != -1f)
		{
			string text = string.Format("Peep {0} overwriting disembark ({1}) with ({2})", this.Id, this.disembarkTime, disembarkTime);
			global::Metro.Debug.Assert(false, text, Array.Empty<object>());
		}
		this.disembarkTime = disembarkTime;
	}

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00050D4E File Offset: 0x0004EF4E
	public bool IsDisembarking
	{
		get
		{
			return this.disembarkTime != -1f;
		}
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x00050D60 File Offset: 0x0004EF60
	public float DisembarkTime
	{
		get
		{
			return this.disembarkTime;
		}
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x00050D68 File Offset: 0x0004EF68
	public void MakeReservation(Train train)
	{
		if (train.Locomotive == null || train.Locomotive.State == RailcarState.MOTHBALLED)
		{
			global::Metro.Debug.Assert(false, string.Format("Peep ignoring reservation on defunct train {0}", train.Id), Array.Empty<object>());
			return;
		}
		if (this.reservedTrain != train)
		{
			this.CancelReservation();
			this.reservedTrain = train;
			this.reservedTrain.MakeReservation(this);
		}
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x00050DCE File Offset: 0x0004EFCE
	public void CancelReservation()
	{
		if (this.reservedTrain != null)
		{
			this.reservedTrain.CancelReservation(this);
			this.reservedTrain = null;
		}
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00050DEB File Offset: 0x0004EFEB
	public bool HasReservation
	{
		get
		{
			return this.reservedTrain != null;
		}
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x00050DF6 File Offset: 0x0004EFF6
	public bool HasReservationOnTrain(Train train)
	{
		return this.reservedTrain == train;
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x00050E04 File Offset: 0x0004F004
	public bool HasReservationOnAnotherTrain(Train train)
	{
		if (this.reservedTrain != null && (this.reservedTrain.Locomotive == null || this.reservedTrain.Locomotive.State == RailcarState.MOTHBALLED))
		{
			global::Metro.Debug.Log(string.Format("Peep has reservation on defunct train {0}, resetting to null", this.reservedTrain.Id));
			this.CancelReservation();
		}
		return this.reservedTrain != null && this.reservedTrain != train;
	}

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x00050E74 File Offset: 0x0004F074
	public float DistanceTravelled
	{
		get
		{
			return this.distanceTravelled;
		}
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x00050E7C File Offset: 0x0004F07C
	public void RecordDistance(float distance)
	{
		this.distanceTravelled += distance;
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x00050E8C File Offset: 0x0004F08C
	public void VisitStation(Station station)
	{
		if (this.visitedStations.Count > 0 && this.visitedStations[this.visitedStations.Count - 1] == station)
		{
			return;
		}
		this.visitedStations.Add(station);
		this.numStops++;
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x00050EDD File Offset: 0x0004F0DD
	public bool HasVisitedStation(Station station)
	{
		return this.visitedStations.Contains(station);
	}

	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06000DAB RID: 3499 RVA: 0x00050EEB File Offset: 0x0004F0EB
	public int VisitedStationsCount
	{
		get
		{
			return this.visitedStations.Count;
		}
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x00050EF8 File Offset: 0x0004F0F8
	public void ArriveAtStation(float time)
	{
		this.startWaitTime = time;
		if (this.distanceTravelled > 0f)
		{
			this.numTransfers++;
			this.isComplaintForced = false;
		}
		this.isComplaining = false;
		this.complaintCount = 0;
		this.ResetStationAbandonTime(-1f);
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x00050F47 File Offset: 0x0004F147
	public void ResetStationAbandonTime(float fromTime = -1f)
	{
		if (fromTime < 0f)
		{
			fromTime = this.startWaitTime;
		}
		if (fromTime < 0f)
		{
			this.stationAbandonTime = -1f;
			return;
		}
		this.stationAbandonTime = fromTime + RXRandom.Range(Constants.MinPeepWaitTime, Constants.MaxPeepWaitTime);
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00050F84 File Offset: 0x0004F184
	public float StationAbandonTime
	{
		get
		{
			return this.stationAbandonTime;
		}
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x00050F8C File Offset: 0x0004F18C
	public void LeaveStation(float time)
	{
		this.totalWaitTime += time - this.startWaitTime;
		this.startWaitTime = -1f;
		this.stationAbandonTime = -1f;
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x00050FB9 File Offset: 0x0004F1B9
	public void ResetTotalWaitTime(float currentTime)
	{
		this.totalWaitTime = 0f;
		if (this.startWaitTime != -1f)
		{
			this.startWaitTime = currentTime;
		}
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x00050FDA File Offset: 0x0004F1DA
	public float TotalWaitTime(float currentTime)
	{
		if (this.startWaitTime != -1f)
		{
			return this.totalWaitTime + (currentTime - this.startWaitTime);
		}
		return this.totalWaitTime;
	}

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00050FFF File Offset: 0x0004F1FF
	public int NumTransfers
	{
		get
		{
			return this.numTransfers;
		}
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00051007 File Offset: 0x0004F207
	public StationType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0005100F File Offset: 0x0004F20F
	public StationTypeIndex TypeIndex
	{
		get
		{
			return this.typeIndex;
		}
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x00051017 File Offset: 0x0004F217
	public void SetPath(AStarSearch path)
	{
		this.currentPathResult = new AStarSearchResult(path);
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00051025 File Offset: 0x0004F225
	public AStarSearchResult CurrentPath
	{
		get
		{
			return this.currentPathResult;
		}
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x00051030 File Offset: 0x0004F230
	public float DistanceToPoint(Vector2 globalPoint, City city)
	{
		Vector2 vector = city.CityLayer.LocalToGlobal(globalPoint);
		Vector2 vector2 = base.LocalToGlobal(Vector2.zero);
		return Mathf.Max(0f, (vector - vector2).magnitude - 15f);
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x00051075 File Offset: 0x0004F275
	public override string ToString()
	{
		return string.Format("[Peep: Type={0}]", this.Type);
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchBegan(Game game, Vector2 position)
	{
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchMoved(Game game, Vector2 position)
	{
	}

	// Token: 0x06000DBB RID: 3515 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchEnded(Game game, Vector2 position)
	{
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchOver(Game game, Vector2 position)
	{
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchOut(Game game, Vector2 position)
	{
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x0005108C File Offset: 0x0004F28C
	public void HandleSingleTap(Game game)
	{
		if (DevPathfindView.Instance.Peep == this)
		{
			DevPathfindView.Instance.RemoveDebugging();
			return;
		}
		DevPathfindView.Instance.DebugPeep(this);
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleDoubleTap(Game game)
	{
	}

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool OnlyTouchOnMove
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x000510B1 File Offset: 0x0004F2B1
	private FNode Sprite
	{
		get
		{
			if (this.batchedSprite != null)
			{
				return this.batchedSprite;
			}
			return this.instancedSprite;
		}
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x000510C8 File Offset: 0x0004F2C8
	private void GenerateGeo(Theme theme)
	{
		base.RemoveAllChildren();
		this.batchedSprite = null;
		this.instancedSprite = null;
		if (FBatchedGeoSprite.IsSupported)
		{
			this.batchedSprite = new FBatchedGeoSprite(this.type);
			this.batchedSprite.color = theme.PeepColor;
			this.AddChild(this.batchedSprite);
		}
		else
		{
			this.instancedSprite = GeoFactory.Instance.GetPeep(this.type, theme.PeepColor);
			this.AddChild(this.instancedSprite);
		}
		for (int i = 0; i < Peep.ShoutSpriteCount; i++)
		{
			this.shoutSprites[i] = GeoFactory.Instance.GetShoutSprite(i, 49.5f);
			this.shoutSprites[i].color = theme.PeepColor.GetColor(theme);
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x00051194 File Offset: 0x0004F394
	private void DoShout()
	{
		this.shoutTime = 0f;
		int num = Peep.ShoutFrameIndices[0];
		if (this.shoutSprites[num].container != this)
		{
			this.AddChild(this.shoutSprites[num]);
			this.shoutSprites[num].MoveToBack();
		}
		for (int i = 0; i < this.shoutSprites.Length; i++)
		{
			if (i != num)
			{
				this.shoutSprites[i].RemoveFromContainer();
			}
		}
	}

	// Token: 0x04000734 RID: 1844
	private StationType type;

	// Token: 0x04000735 RID: 1845
	private StationTypeIndex typeIndex;

	// Token: 0x04000736 RID: 1846
	private FBatchedGeoSprite batchedSprite;

	// Token: 0x04000737 RID: 1847
	private FInstancedGeoSprite instancedSprite;

	// Token: 0x04000738 RID: 1848
	private float zoomScale = 1f;

	// Token: 0x04000739 RID: 1849
	private float popScale = 1f;

	// Token: 0x0400073A RID: 1850
	private float shoutScale = 1f;

	// Token: 0x0400073B RID: 1851
	private PeepContainer peepContainer;

	// Token: 0x0400073C RID: 1852
	private Vector2 position;

	// Token: 0x0400073D RID: 1853
	private bool playingPopTween;

	// Token: 0x0400073E RID: 1854
	private bool playingShoutTween;

	// Token: 0x0400073F RID: 1855
	private bool playingJumpTween;

	// Token: 0x04000740 RID: 1856
	private float tweenTime = -1f;

	// Token: 0x04000741 RID: 1857
	private bool isImpatient;

	// Token: 0x04000742 RID: 1858
	private bool isComplaining;

	// Token: 0x04000743 RID: 1859
	private bool isComplaintForced;

	// Token: 0x04000744 RID: 1860
	private int complaintCount;

	// Token: 0x04000745 RID: 1861
	private int shoutFrameCount;

	// Token: 0x04000746 RID: 1862
	private float jumpDelay;

	// Token: 0x04000747 RID: 1863
	private static int ShoutFrameCount = 8;

	// Token: 0x04000748 RID: 1864
	private static int ShoutSpriteCount = 5;

	// Token: 0x04000749 RID: 1865
	private static int[] ShoutFrameIndices = new int[] { 0, 1, 2, 2, 2, 2, 3, 4 };

	// Token: 0x0400074A RID: 1866
	private FSprite[] shoutSprites = new FSprite[Peep.ShoutSpriteCount];

	// Token: 0x0400074B RID: 1867
	private float shoutTime = -1f;

	// Token: 0x0400074C RID: 1868
	private float embarkTime = -1f;

	// Token: 0x0400074D RID: 1869
	private Railcar embarkingToRailcar;

	// Token: 0x0400074E RID: 1870
	private float disembarkTime = -1f;

	// Token: 0x0400074F RID: 1871
	private Train reservedTrain;

	// Token: 0x04000750 RID: 1872
	private List<Station> visitedStations = new List<Station>();

	// Token: 0x04000751 RID: 1873
	private AStarSearchResult currentPathResult = new AStarSearchResult(null);

	// Token: 0x04000752 RID: 1874
	private float distanceTravelled;

	// Token: 0x04000753 RID: 1875
	private int numTransfers;

	// Token: 0x04000754 RID: 1876
	private int numStops;

	// Token: 0x04000755 RID: 1877
	private float totalWaitTime;

	// Token: 0x04000756 RID: 1878
	private float startWaitTime;

	// Token: 0x04000757 RID: 1879
	private float stationAbandonTime;

	// Token: 0x04000758 RID: 1880
	private int id;

	// Token: 0x04000759 RID: 1881
	private static Tween popTween = null;

	// Token: 0x0400075A RID: 1882
	private static Tween shoutTween = null;

	// Token: 0x0400075B RID: 1883
	private static Tween jumpTween = null;

	// Token: 0x0400075C RID: 1884
	public static float ShoutDuration = (float)Peep.ShoutFrameCount * 0.033333335f;
}
