using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class LineBuilder
{
	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x06001354 RID: 4948 RVA: 0x00072183 File Offset: 0x00070383
	// (set) Token: 0x06001355 RID: 4949 RVA: 0x0007218B File Offset: 0x0007038B
	public LineBuilder.LinkModifyType LinkModify { get; private set; }

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x06001356 RID: 4950 RVA: 0x00072194 File Offset: 0x00070394
	// (set) Token: 0x06001357 RID: 4951 RVA: 0x0007219C File Offset: 0x0007039C
	public bool DoesUseHaptics { get; set; }

	// Token: 0x06001358 RID: 4952 RVA: 0x000721A5 File Offset: 0x000703A5
	public LineBuilder(Game game)
	{
		this.DoesUseHaptics = true;
		this.game = game;
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x000721D4 File Offset: 0x000703D4
	public void HandleStationTouchBegan(Station station, Vector2 touchPosition)
	{
		if (this.IsBuilding)
		{
			global::Metro.Debug.Assert(false);
			return;
		}
		if (station.IsGhost)
		{
			return;
		}
		if (this.game.AssetBuilder.IsBuilding)
		{
			return;
		}
		if (this.game.IsScreenChangeScheduled)
		{
			return;
		}
		if (!station.CanBeConnected)
		{
			return;
		}
		Line selectedLine = this.game.City.SelectedLine;
		this.lastTouchPosition = touchPosition;
		int nextFreeLineIndex = station.City.GetNextFreeLineIndex(-1, this.allocatedLineIndices);
		bool flag = nextFreeLineIndex != -1;
		if (!flag || selectedLine != null)
		{
			Terminator terminator = null;
			foreach (LinkStop linkStop in station.LinkStops)
			{
				if (!linkStop.Link.Line.IsLooping && linkStop.OtherStop != null && linkStop.OtherStop.Link is Terminator && (linkStop.Link.Line.IsSelected || terminator == null))
				{
					terminator = linkStop.OtherStop.Link as Terminator;
				}
			}
			if (selectedLine != null && flag && terminator != null && terminator.Line != selectedLine)
			{
				terminator = null;
			}
			if (terminator != null)
			{
				touchPosition = station.City.CityLayer.GlobalToLocal(touchPosition);
				this.HandleTerminatorTouchBegan(terminator, touchPosition);
				this.focus = station;
				return;
			}
		}
		this.Line = station.City.AddLine(station, nextFreeLineIndex, true, this.allocatedLineIndices);
		this.LinkModify = LineBuilder.LinkModifyType.NEW_LINE;
		if (this.Line.Index == -1)
		{
			this.line.City.LinkErrorSystem.AddError(this.Line[0], new NoLine(station.Position));
		}
		this.links[0] = new DirectedLink(this.Line[0], LineDirection.FORWARDS);
		this.linkDirection = LineDirection.FORWARDS;
		this.focus = station;
		station.ShowHighlight(this.Line, true);
		this.game.TipSystem.HandleLineEditBegan(this.Line[0], this.LinkModify);
		this.Line.ScheduleAudioEvent(LineChangeType.Created, station);
		if (this.DoesUseHaptics)
		{
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.LinkStation);
		}
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x0007240C File Offset: 0x0007060C
	public void HandleStationTouchOver(Station station)
	{
		if (!this.IsBuilding || this.Line.Index == -1)
		{
			return;
		}
		if (station.IsGhost)
		{
			return;
		}
		if (this.focus == station)
		{
			return;
		}
		if (station == this.loopBreak)
		{
			this.loopBreak = null;
			if (Time.time - this.loopBreakTime < 1f)
			{
				return;
			}
		}
		this.focus = station;
		if (this.Line.ContainsStation(station))
		{
			bool flag = false;
			bool flag2 = !this.links[1].IsNull;
			for (int i = 0; i < 2; i++)
			{
				if (!this.links[i].IsNull && this.links[i].Start.Station == station)
				{
					DirectedLink directedLink = this.links[i].PreviousLink;
					if (!this.game.CanRemoveTracks && directedLink.State != LinkState.PENDING)
					{
						this.game.TipSystem.ShowExtremeTip();
					}
					else
					{
						if (flag2 && directedLink.IsNull)
						{
							directedLink = this.prefixLinks[i];
							DirectedLink directedLink2 = ((!directedLink.IsNull) ? directedLink.PreviousLink : DirectedLink.Null);
							if (this.Line.IsLooping && (directedLink2.IsNull || directedLink2.Link.IsPendingMothball))
							{
								return;
							}
							this.prefixLinks[i] = directedLink2;
						}
						if (!directedLink.IsNull && directedLink.Start.Station != null)
						{
							bool flag3 = this.Line.IsLooping && flag2;
							Vector2 platformPosition = this.links[i].End.PlatformPosition;
							DirectedLink directedLink3 = directedLink.PreviousLink;
							if (!directedLink3.IsNull && directedLink3.Start.Station == null)
							{
								directedLink3 = DirectedLink.Null;
							}
							Station station2 = null;
							if (directedLink3.IsNull)
							{
								station2 = directedLink.Start.Station;
							}
							CardinalDirection direction = directedLink.Start.Direction;
							int platform = directedLink.Start.Platform;
							CardinalDirection direction2 = directedLink.End.Direction;
							this.links[i].State = LinkState.MOTHBALLED;
							if (!flag2)
							{
								directedLink.State = LinkState.MOTHBALLED;
							}
							else if (directedLink.State == LinkState.PENDING)
							{
								directedLink.State = LinkState.MOTHBALLED;
							}
							else
							{
								directedLink.Link.IsPendingMothball = true;
							}
							station.HideHighlight(this.Line, true);
							this.Line.ForceAudioEventSchedule(LineChangeType.StationRemoved, station);
							if (this.DoesUseHaptics)
							{
								Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.UnlinkStation);
							}
							if (!directedLink3.IsNull)
							{
								bool flag4 = !flag2 || directedLink3.Link.State == LinkState.PENDING;
								this.links[i] = directedLink3.AppendLink(flag4);
							}
							else
							{
								LineDirection lineDirection = this.linkDirection;
								if (flag2)
								{
									lineDirection = ((i == 0) ? LineDirection.FORWARDS : LineDirection.BACKWARDS);
								}
								this.links[i] = new DirectedLink(this.Line.AddLink(station2, lineDirection), lineDirection);
							}
							this.links[i].Start.Direction = direction;
							this.links[i].Start.Platform = platform;
							this.links[i].End.Direction = direction2;
							this.links[i].End.Platform = 0;
							this.links[i].End.Position = platformPosition;
							flag = true;
							break;
						}
						if (!flag2)
						{
							return;
						}
						this.LinkModify = LineBuilder.LinkModifyType.MIDDLE_LINE;
						this.Line.MothballMiddleEdit();
						this.Line.RemoveTerminator(station, true);
						station.HideHighlight(this.Line, true);
						this.links[i].Remove();
						this.links[i] = DirectedLink.Null;
						this.prefixLinks[i] = DirectedLink.Null;
						this.Line.ConnectMiddleEdit(this.prefixLinks[0].IsNull ? null : this.prefixLinks[0].Link, this.prefixLinks[1].IsNull ? null : this.prefixLinks[1].Link);
						int num = 1 - i;
						if (this.links[num].End.Connection == null && !this.prefixLinks[num].IsNull)
						{
							LinkConnection.Connect(this.links[num].Link, this.prefixLinks[num].Link);
						}
						if (i == 0)
						{
							this.links[0] = this.links[1];
							this.links[1] = DirectedLink.Null;
							this.linkDirection = LineDirection.BACKWARDS;
						}
						this.prefixLinks[0] = DirectedLink.Null;
						this.prefixLinks[1] = DirectedLink.Null;
						this.Line.ScheduleAudioEvent(LineChangeType.StationRemoved, station);
						if (this.DoesUseHaptics)
						{
							Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.UnlinkStation);
						}
						return;
					}
				}
			}
			if (!flag)
			{
				DirectedLink firstLink = this.links[0].FirstLink;
				if (!this.links[1].IsNull || firstLink.IsNull || firstLink.Start.Station != station)
				{
					this.links[0].Link.AddError(new DuplicateStation(station));
					return;
				}
				if (firstLink.End.Station == this.links[0].Start.Station)
				{
					if (!this.line.City.LinkErrorSystem.AnyLinkErrors(this.links[0].Link))
					{
						this.HandleTouchEnded();
						return;
					}
				}
				else
				{
					this.links[0].End.Station = station;
					if (this.links[0].End.Station == station)
					{
						this.links[0].Link.RemoveAllErrors();
						this.game.TipSystem.HandleLineAdded(this.links[0].Line);
						this.links[0].Line.Start(this.links[0].Direction, this.links[0].Link, true, false, true);
						this.HideStationHighlights();
						this.Line.ScheduleAudioEvent(LineChangeType.StationAdded, station);
						if (this.DoesUseHaptics)
						{
							Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.LinkStation);
						}
						station.PulseIn(this.links[0].Line);
						this.links[0] = DirectedLink.Null;
						this.Line = null;
						this.focus = null;
						this.LinkModify = LineBuilder.LinkModifyType.NONE;
						this.game.OnLineEditComplete();
						return;
					}
				}
			}
		}
		else if (station.CanBeConnected)
		{
			if (this.links[1].IsNull)
			{
				this.links[0].End.Station = station;
				if (this.links[0].End.Station == station)
				{
					this.game.TipSystem.HandleLineExtended(this.links[0].Line, this.LinkModify);
					this.links[0].Link.RemoveAllErrors();
					this.links[0] = this.links[0].AppendLink(true);
					station.ShowHighlight(this.Line, true);
					this.Line.ScheduleAudioEvent(LineChangeType.StationAdded, station);
					if (this.DoesUseHaptics)
					{
						Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.LinkStation);
						return;
					}
				}
			}
			else
			{
				float num2 = 0f;
				int num3 = -1;
				for (int j = 0; j < 2; j++)
				{
					float num4 = (this.links[j].Start.Position - station.Position).sqrMagnitude - (this.links[j].Start.Position - this.lastTouchPosition).sqrMagnitude;
					if (num3 == -1 || num2 < num4)
					{
						num3 = j;
						num2 = num4;
					}
				}
				int num5 = num3;
				if ((station.IsInsideObstacle || this.links[0].Start.Station.IsInsideObstacle || this.links[1].Start.Station.IsInsideObstacle) && (!this.links[0].End.PseudoStationSet(station) || !this.links[1].End.PseudoStationSet(station)))
				{
					return;
				}
				int k = 0;
				while (k < 2)
				{
					this.links[num5].End.Station = station;
					if (this.links[num5].End.Station == station)
					{
						this.links[num5].Link.RemoveAllErrors();
						this.links[num5] = this.links[num5].AppendLink(true);
						station.ShowHighlight(this.Line, true);
						this.game.TipSystem.HandleLineExtended(this.links[0].Line, this.LinkModify);
						this.Line.ScheduleAudioEvent(LineChangeType.StationAdded, station);
						if (this.DoesUseHaptics)
						{
							Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.LinkStation);
							return;
						}
						break;
					}
					else
					{
						num5 = 1 - num5;
						k++;
					}
				}
			}
		}
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x00072DA4 File Offset: 0x00070FA4
	public void HandleStationTouchOut(Station station)
	{
		if (!this.IsBuilding)
		{
			return;
		}
		if (this.focus == station)
		{
			this.focus = null;
			for (int i = 0; i < 2; i++)
			{
				if (!this.links[i].IsNull)
				{
					this.links[i].Link.RemoveErrors(station);
				}
			}
		}
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x00072E00 File Offset: 0x00071000
	public void HandleLinkTouchBegan(Link link, Vector2 touchPosition)
	{
		if (this.IsBuilding)
		{
			return;
		}
		if (!this.game.CanRemoveTracks)
		{
			this.game.TipSystem.ShowExtremeTip();
			return;
		}
		if (this.allocatedLineIndices != null && !this.allocatedLineIndices.Contains(link.Line.Index))
		{
			return;
		}
		this.lastTouchPosition = touchPosition;
		link.IsPendingMothball = true;
		Link link2 = link.Line.InsertLink(link, LineDirection.FORWARDS);
		link2.Start.Direction = Direction.Opposite(link.End.Direction);
		Link link3 = link.Line.InsertLink(link, LineDirection.BACKWARDS);
		link3.End.Direction = Direction.Opposite(link.Start.Direction);
		if (link.IsStraight)
		{
			link2.End.Direction = link.End.Direction;
		}
		else if (link.Footprint.IsPointBeforeCorner(touchPosition))
		{
			link2.End.Direction = Direction.Opposite(link.Start.Direction);
		}
		else
		{
			link2.End.Direction = link.End.Direction;
		}
		link3.Start.Direction = Direction.Opposite(link2.End.Direction);
		this.links[0] = new DirectedLink(link2, LineDirection.FORWARDS);
		this.links[1] = new DirectedLink(link3, LineDirection.BACKWARDS);
		this.linkDirection = LineDirection.FORWARDS;
		this.prefixLinks[0] = ((link.PreviousLink == null) ? DirectedLink.Null : new DirectedLink(link.PreviousLink, LineDirection.FORWARDS));
		this.prefixLinks[1] = ((link.NextLink == null) ? DirectedLink.Null : new DirectedLink(link.NextLink, LineDirection.BACKWARDS));
		this.Line = link.Line;
		this.LinkModify = LineBuilder.LinkModifyType.MIDDLE_LINE;
		this.ShowStationHighlights();
		this.game.TipSystem.HandleLineEditBegan(link, this.LinkModify);
		this.Line.ScheduleAudioEvent(LineChangeType.Edited, null);
		Platform.Instance.PrepareHapticEngine();
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x00072FF4 File Offset: 0x000711F4
	public void HandleTerminatorTouchBegan(Terminator terminator, Vector2 touchPosition)
	{
		if (this.IsBuilding)
		{
			return;
		}
		if (this.game.IsScreenChangeScheduled)
		{
			return;
		}
		if (this.allocatedLineIndices != null && !this.allocatedLineIndices.Contains(terminator.Line.Index))
		{
			return;
		}
		this.Line = terminator.Line;
		this.LinkModify = LineBuilder.LinkModifyType.LINE_EXTEND;
		CardinalDirection cardinalDirection = CardinalDirection.NONE;
		int num = 0;
		CardinalDirection cardinalDirection2 = CardinalDirection.NONE;
		Link link;
		if (!this.Line.IsLooping)
		{
			if (terminator.PreviousLink != null)
			{
				link = terminator.PreviousLink;
				this.linkDirection = LineDirection.FORWARDS;
			}
			else
			{
				if (terminator.NextLink == null)
				{
					this.Line = null;
					this.LinkModify = LineBuilder.LinkModifyType.NONE;
					return;
				}
				link = terminator.NextLink;
				this.linkDirection = LineDirection.BACKWARDS;
			}
			this.loopBreak = null;
		}
		else
		{
			Link link2 = this.Line.LoopLinkStop.Link;
			if (this.Line.LoopLinkStop.Index == 1)
			{
				link = this.Line.LoopLinkStop.Link.PreviousLink;
				this.linkDirection = LineDirection.FORWARDS;
				cardinalDirection = link2.Start.Direction;
				num = link2.Start.Platform;
				cardinalDirection2 = link2.End.Direction;
			}
			else
			{
				link = this.Line.LoopLinkStop.Link.NextLink;
				this.linkDirection = LineDirection.BACKWARDS;
				cardinalDirection = link2.End.Direction;
				num = link2.End.Platform;
				cardinalDirection2 = link2.Start.Direction;
			}
			this.loopBreak = this.Line.LoopLinkStop.Station;
			this.loopBreakTime = Time.time;
			link2.State = LinkState.MOTHBALLED;
			this.Line.BreakLoop();
		}
		terminator.Remove(true);
		this.links[0] = new DirectedLink(this.Line.AppendLink(link, this.linkDirection, true), this.linkDirection);
		if (cardinalDirection != CardinalDirection.NONE)
		{
			this.links[0].Start.Direction = cardinalDirection;
			this.links[0].Start.Platform = num;
			this.links[0].End.Direction = cardinalDirection2;
			this.links[0].End.Platform = 0;
		}
		this.links[0].End.Position = touchPosition;
		this.ShowStationHighlights();
		this.game.TipSystem.HandleLineEditBegan(this.Line[0], this.LinkModify);
		this.Line.ScheduleAudioEvent((this.loopBreak == null) ? LineChangeType.Extended : LineChangeType.LoopBroken, null);
		Platform.Instance.PrepareHapticEngine();
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x00073284 File Offset: 0x00071484
	public void HandleTouchMove(Vector2 position)
	{
		if (!this.IsBuilding)
		{
			return;
		}
		this.lastTouchPosition = this.Line.City.CityLayer.GlobalToLocal(position);
		for (int i = 0; i < 2; i++)
		{
			if (!this.links[i].IsNull)
			{
				this.links[i].End.Position = this.lastTouchPosition;
				this.linkErrorDirty = true;
			}
		}
		if (this.lastFramePreparedHaptic < Time.timeSinceLevelLoad - 1f)
		{
			Platform.Instance.PrepareHapticEngine();
			this.lastFramePreparedHaptic = Time.timeSinceLevelLoad;
		}
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x00073320 File Offset: 0x00071520
	public void Update(TimeInterval time)
	{
		if (!this.IsBuilding)
		{
			return;
		}
		if (this.Line != null && this.Line.Index == -1 && this.linkErrorDirty && !this.links[0].IsNull)
		{
			float num = Math.Min(75f, this.Line.PendingLength * 0.5f);
			TrackPosition trackPosition = this.links[0].GetTrackPosition(num);
			if (trackPosition.Track != null)
			{
				this.line.City.LinkErrorSystem.AddError(this.Line[0], new NoLine(trackPosition.Position));
			}
		}
		this.linkErrorDirty = false;
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x000733DC File Offset: 0x000715DC
	public bool HandleTouchEnded()
	{
		bool flag = true;
		if (!this.IsBuilding)
		{
			this.game.City.LinkErrorSystem.RemoveError(null, NoLine.Type, null);
			return false;
		}
		this.loopBreak = null;
		if (this.focus != null)
		{
			this.HandleStationTouchOut(this.focus);
		}
		LineDirection direction = this.links[0].Direction;
		if (!this.links[1].IsNull)
		{
			if (!this.Line.HasMiddleEdit)
			{
				this.links[0].Link.ReleaseCrossing();
				this.links[1].Link.ReleaseCrossing();
				this.Line.RollbackMiddleEdit();
				this.Line.ForceAudioEventSchedule(LineChangeType.FailedEdit, null);
			}
			else if (this.Line.IsLooping && this.prefixLinks[0].Link == this.prefixLinks[1].Link && this.links[0].PreviousLink.IsNull && this.links[1].PreviousLink.IsNull)
			{
				this.Line.BreakLoop();
				this.Line.MothballMiddleEdit();
				this.Line.ForceAudioEventSchedule(LineChangeType.Completed, null);
			}
			else
			{
				float magnitude = (this.links[0].Start.Position - this.links[1].Start.Position).magnitude;
				float distance = this.links[0].Link.Distance;
				float distance2 = this.links[1].Link.Distance;
				if (distance * 0.3f <= distance2 || magnitude * 1.1f <= distance)
				{
					if (distance2 * 0.3f > distance && magnitude * 1.1f > distance2)
					{
						this.links[0].Start.Direction = this.links[1].End.Direction;
						this.links[0].End.Direction = this.links[1].Start.Direction;
					}
					else
					{
						Vector2 vector = this.links[1].Start.Station.Position - this.links[0].Start.Station.Position;
						CardinalDirection cardinalDirection = Direction.FromVector(vector);
						CardinalDirection cardinalDirection2;
						if (Vector2.Dot(Direction.ToVector(cardinalDirection), vector.GetTangent()) > 0f)
						{
							cardinalDirection2 = Direction.Rotate(cardinalDirection, -1);
						}
						else
						{
							cardinalDirection2 = Direction.Rotate(cardinalDirection, 1);
						}
						Vector2 vector2 = Direction.ToVector(cardinalDirection);
						Vector2 normalized = (this.links[0].End.Position - this.links[0].Start.Position).normalized;
						Vector2 normalized2 = (this.links[1].Start.Position - this.links[0].End.Position).normalized;
						float num = Mathf.Abs(Vector2.Dot(vector2, normalized));
						float num2 = Mathf.Abs(Vector2.Dot(vector2, normalized2));
						if (num > num2)
						{
							this.links[0].Start.Direction = cardinalDirection;
							this.links[0].End.Direction = Direction.Opposite(cardinalDirection2);
						}
						else
						{
							this.links[0].Start.Direction = cardinalDirection2;
							this.links[0].End.Direction = Direction.Opposite(cardinalDirection);
						}
					}
				}
				this.links[0].End.Platform = this.links[1].Start.Platform;
				Station station = this.links[1].Start.Station;
				DirectedLink previousLink = this.links[1].PreviousLink;
				this.links[1].Remove();
				this.links[1] = DirectedLink.Null;
				this.links[0].End.Station = station;
				if (this.links[0].End.Station != station)
				{
					flag = false;
					this.Line.RollbackMiddleEdit();
					this.Line.ForceAudioEventSchedule(LineChangeType.FailedEdit, null);
				}
				else
				{
					if (!previousLink.IsNull)
					{
						LinkConnection linkConnection = new LinkConnection(this.links[0].End, previousLink.End);
						this.links[0].End.Connection = linkConnection;
						previousLink.End.Connection = linkConnection;
					}
					this.Line.CommitMiddleEdit((!this.prefixLinks[0].IsNull) ? this.prefixLinks[0].Link : null, (!this.prefixLinks[1].IsNull) ? this.prefixLinks[1].Link : null);
					this.links[0] = DirectedLink.Null;
					this.Line.ForceAudioEventSchedule(LineChangeType.Completed, null);
				}
			}
			this.prefixLinks[0] = DirectedLink.Null;
			this.prefixLinks[1] = DirectedLink.Null;
		}
		else
		{
			this.Line.ForceAudioEventSchedule(LineChangeType.Completed, null);
		}
		for (int i = 0; i < 2; i++)
		{
			if (!this.links[i].IsNull)
			{
				global::Metro.Debug.Assert(this.links[i].State == LinkState.DANGLING);
				this.links[i].Remove();
				this.links[i] = DirectedLink.Null;
			}
		}
		if (this.Line.LiveLinkCount > 0)
		{
			this.game.TipSystem.HandleLineAdded(this.Line);
			this.Line.Start(direction, null, true, false, true);
		}
		else
		{
			this.Line.Mothball();
		}
		this.HideStationHighlights();
		Line line = this.Line;
		this.Line = null;
		this.game.TipSystem.HandleLineEditEnded(line);
		this.LinkModify = LineBuilder.LinkModifyType.NONE;
		this.game.OnLineEditComplete();
		Platform.Instance.ReleaseHapticEngine();
		return flag;
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x00073A6C File Offset: 0x00071C6C
	public void HandleTouchCanceled()
	{
		this.HandleTouchEnded();
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x00073A75 File Offset: 0x00071C75
	public void HandleGameOver()
	{
		this.HandleTouchCanceled();
	}

	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x06001363 RID: 4963 RVA: 0x00073A7D File Offset: 0x00071C7D
	public bool IsBuilding
	{
		get
		{
			return this.Line != null;
		}
	}

	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x06001364 RID: 4964 RVA: 0x00073A88 File Offset: 0x00071C88
	// (set) Token: 0x06001365 RID: 4965 RVA: 0x00073A90 File Offset: 0x00071C90
	public Line Line
	{
		get
		{
			return this.line;
		}
		private set
		{
			if (this.line == value)
			{
				return;
			}
			this.line = value;
			if (this.line != null && !this.line.IsSelected)
			{
				this.game.HudScreen.AssetPanel.DeselectAllLines();
			}
		}
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x00073ACD File Offset: 0x00071CCD
	public void AllocateLines(List<int> indices)
	{
		if (this.allocatedLineIndices == null || indices == null)
		{
			this.allocatedLineIndices = indices;
			return;
		}
		this.allocatedLineIndices.AddRange(indices);
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x00073AF0 File Offset: 0x00071CF0
	public void RemoveAllocatedLines(City city, bool instantly = false)
	{
		List<Line> list = new List<Line>();
		for (int i = 0; i < city.LineCount; i++)
		{
			Line line = city.GetLine(i);
			if (this.allocatedLineIndices == null || this.allocatedLineIndices.Contains(line.Index))
			{
				list.Add(line);
			}
		}
		foreach (Line line2 in list)
		{
			if (instantly)
			{
				line2.Remove();
			}
			else
			{
				line2.Mothball();
			}
		}
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x00073B8C File Offset: 0x00071D8C
	public bool IsAllocatedLine(int index)
	{
		return this.allocatedLineIndices == null || this.allocatedLineIndices.Contains(index);
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x00073BA4 File Offset: 0x00071DA4
	private void ShowStationHighlights()
	{
		if (this.Line == null)
		{
			return;
		}
		City city = this.Line.City;
		for (int i = 0; i < city.StationCount; i++)
		{
			Station station = city.GetStation(i);
			if (station.IsOnLine(this.Line))
			{
				station.ShowHighlight(this.Line, false);
			}
		}
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x00073BFC File Offset: 0x00071DFC
	private void HideStationHighlights()
	{
		if (this.Line == null)
		{
			return;
		}
		if (this.Line.IsSelected)
		{
			return;
		}
		City city = this.Line.City;
		for (int i = 0; i < city.StationCount; i++)
		{
			city.GetStation(i).HideHighlight(this.Line, false);
		}
	}

	// Token: 0x04000B5A RID: 2906
	private Game game;

	// Token: 0x04000B5B RID: 2907
	private Line line;

	// Token: 0x04000B5C RID: 2908
	private DirectedLink[] links = new DirectedLink[2];

	// Token: 0x04000B5D RID: 2909
	private LineDirection linkDirection;

	// Token: 0x04000B5E RID: 2910
	private DirectedLink[] prefixLinks = new DirectedLink[2];

	// Token: 0x04000B5F RID: 2911
	private Vector2 lastTouchPosition;

	// Token: 0x04000B60 RID: 2912
	private List<int> allocatedLineIndices;

	// Token: 0x04000B61 RID: 2913
	private Station focus;

	// Token: 0x04000B62 RID: 2914
	private Station loopBreak;

	// Token: 0x04000B63 RID: 2915
	private float loopBreakTime;

	// Token: 0x04000B64 RID: 2916
	private bool linkErrorDirty;

	// Token: 0x04000B65 RID: 2917
	private float lastFramePreparedHaptic;

	// Token: 0x04000B66 RID: 2918
	private const float DominantLinkFraction = 0.3f;

	// Token: 0x04000B67 RID: 2919
	private const float MaxDominantLinkLength = 1.1f;

	// Token: 0x020001A9 RID: 425
	public enum LinkModifyType
	{
		// Token: 0x04000B6B RID: 2923
		NONE,
		// Token: 0x04000B6C RID: 2924
		NEW_LINE,
		// Token: 0x04000B6D RID: 2925
		LINE_EXTEND,
		// Token: 0x04000B6E RID: 2926
		MIDDLE_LINE
	}
}
