using System;
using UnityEngine;

// Token: 0x02000205 RID: 517
public class ExtendLineTip : TouchTip
{
	// Token: 0x06001711 RID: 5905 RVA: 0x0008B3F7 File Offset: 0x000895F7
	public ExtendLineTip(TipSystem tipSystem, Terminator start, Station end)
		: base(tipSystem)
	{
		this.start = start;
		this.end = end;
		base.DoDrag(start.HandleCentre, end.Position, null, false, null, null, null);
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x0008B428 File Offset: 0x00089628
	public ExtendLineTip(TipSystem tipSystem, Terminator start, Station end, Pair<AnchoredMessage, AnchoredMessage> textTips)
		: base(tipSystem)
	{
		ExtendLineTip <>4__this = this;
		this.start = start;
		this.end = end;
		LinkStop anchoredStop = start.AnchoredStop;
		CardinalDirection firstDirection = tipSystem.OptimalDirection(start.HandleCentre, CardinalDirection.SOUTHWEST, anchoredStop.Direction, textTips.First);
		CardinalDirection secondDirection = tipSystem.OptimalDirection(end.Position, Direction.Opposite(firstDirection), CardinalDirection.NONE, textTips.Second);
		bool flag = tipSystem.TipPairIsValid(textTips.First, start.HandleCentre, firstDirection, textTips.Second, end.Position, secondDirection);
		if (!flag)
		{
			textTips.First.ReduceFontSize();
			textTips.Second.ReduceFontSize();
			firstDirection = tipSystem.OptimalDirection(start.HandleCentre, CardinalDirection.SOUTHWEST, anchoredStop.Direction, textTips.First);
			secondDirection = tipSystem.OptimalDirection(end.Position, Direction.Opposite(firstDirection), secondDirection, textTips.Second);
			flag = tipSystem.TipPairIsValid(textTips.First, start.HandleCentre, firstDirection, textTips.Second, end.Position, secondDirection);
		}
		Action action = null;
		Action action2 = null;
		bool flag2;
		bool flag3;
		if (!flag)
		{
			flag2 = true;
			flag3 = true;
		}
		else
		{
			flag2 = !RXMath.Approximately(textTips.First.GetPosition(), start.HandleCentre);
			flag3 = !RXMath.Approximately(textTips.Second.GetPosition(), end.Position);
			CardinalDirection cardinalDirection = Direction.Opposite(firstDirection);
			if (anchoredStop.Direction == firstDirection || anchoredStop.Direction == cardinalDirection)
			{
				flag2 = true;
				flag3 = true;
			}
			action = delegate
			{
				<>4__this.container.AddChild(textTips.First);
				if (<>4__this.start.AnchoredStop != null)
				{
					textTips.First.Anchor = <>4__this.start;
				}
				textTips.First.Show(start.HandleCentre, firstDirection, false);
			};
			action2 = delegate
			{
				<>4__this.container.AddChild(textTips.Second);
				textTips.Second.Anchor = end;
				textTips.Second.Show(end.Position, secondDirection, false);
			};
		}
		if (flag2)
		{
			textTips.First.Hide(0.3f, null);
		}
		if (flag3)
		{
			textTips.Second.Hide(0.3f, null);
		}
		base.DoDrag(start.HandleCentre, end.Position, null, false, action, action2, null);
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x0008A2BD File Offset: 0x000884BD
	public override void HandleLineExtended(Line line)
	{
		this.Release();
	}

	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x06001714 RID: 5908 RVA: 0x0008B6D9 File Offset: 0x000898D9
	public Terminator Start
	{
		get
		{
			return this.start;
		}
	}

	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x06001715 RID: 5909 RVA: 0x0008B6E1 File Offset: 0x000898E1
	public Station End
	{
		get
		{
			return this.end;
		}
	}

	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x06001716 RID: 5910 RVA: 0x0008B6E9 File Offset: 0x000898E9
	public static Type Type
	{
		get
		{
			return typeof(ExtendLineTip);
		}
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x0008B6F8 File Offset: 0x000898F8
	public static ExtendLineTip Create(TipSystem tipSystem, City city, Station startHint, CardinalDirection startTerminatorDirectionHint, int startTerminatorPlatformHint, Station endHint, Pair<AnchoredMessage, AnchoredMessage> textTips = null)
	{
		Station station = null;
		int num = -1;
		int num2 = -1;
		if (startHint != null && endHint != null)
		{
			if (endHint.LinkStops.Count == 0)
			{
				station = endHint;
			}
			else
			{
				for (int i = 0; i < city.StationCount; i++)
				{
					Station station2 = city.GetStation(i);
					if (station2.LinkStops.Count == 0)
					{
						station = station2;
						break;
					}
				}
			}
			if (station != null)
			{
				bool flag = false;
				for (int j = 0; j < city.LineCount; j++)
				{
					Line line = city.GetLine(j);
					if (!line.IsLooping)
					{
						for (int k = 0; k < 2; k++)
						{
							Terminator terminator = line.GetTerminator(k);
							if (terminator != null && terminator.AnchoredStop != null)
							{
								LinkStop anchoredStop = terminator.AnchoredStop;
								if (anchoredStop.Station == startHint && anchoredStop.Direction == startTerminatorDirectionHint && anchoredStop.Platform == startTerminatorPlatformHint)
								{
									if (ExtendLineTip.CanConnectStationToStation(station, anchoredStop.Station) && ExtendLineTip.ShouldConnectStationToLine(station, line))
									{
										num = j;
										num2 = k;
									}
									else
									{
										station = null;
									}
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
				if (!flag)
				{
					station = null;
				}
			}
		}
		if (station == null)
		{
			for (int l = 0; l < city.StationCount; l++)
			{
				Station station3 = city.GetStation(l);
				if (station3.LinkStops.Count == 0)
				{
					station = station3;
					break;
				}
			}
			if (station != null)
			{
				Vector2 center = tipSystem.Game.City.GetLayerRectAtTime(-1f).center;
				float num3 = -1f;
				int num4 = -1;
				int num5 = -1;
				float num6 = -1f;
				for (int m = 0; m < city.LineCount; m++)
				{
					Line line2 = city.GetLine(m);
					if (!line2.IsLooping)
					{
						for (int n = 0; n < 2; n++)
						{
							Terminator terminator2 = line2.GetTerminator(n);
							if (terminator2 != null && terminator2.AnchoredStop != null && ExtendLineTip.CanConnectStationToStation(station, terminator2.AnchoredStop.Station) && ExtendLineTip.ShouldConnectStationToLine(station, line2))
							{
								LinkStop anchoredStop2 = terminator2.AnchoredStop;
								CardinalDirection direction = anchoredStop2.Direction;
								bool flag2 = false;
								if (direction == CardinalDirection.EAST || direction == CardinalDirection.WEST)
								{
									bool flag3 = anchoredStop2.Station.Position.x < center.x;
									flag2 = (flag3 && direction == CardinalDirection.WEST) || (!flag3 && direction == CardinalDirection.EAST);
								}
								float num7 = Mathf.Abs(terminator2.AnchoredStop.Station.Position.x - center.x);
								if (flag2)
								{
									if (num6 == -1f || num6 > num7)
									{
										num4 = m;
										num5 = n;
										num6 = num7;
									}
								}
								else if (num3 == -1f || num3 > num7)
								{
									num = m;
									num2 = n;
									num3 = num7;
								}
							}
						}
					}
				}
				if (num == -1 && num4 != -1)
				{
					num = num4;
					num2 = num5;
				}
			}
		}
		if (station == null || num == -1 || num2 == -1)
		{
			if (textTips != null)
			{
				textTips.First.Hide(0.5f, null);
				textTips.Second.Hide(0.5f, null);
			}
			return null;
		}
		if (textTips == null)
		{
			return new ExtendLineTip(tipSystem, city.GetLine(num).GetTerminator(num2), station);
		}
		return new ExtendLineTip(tipSystem, city.GetLine(num).GetTerminator(num2), station, textTips);
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x0008BA34 File Offset: 0x00089C34
	private static bool CanConnectStationToStation(Station a, Station b)
	{
		if (a == b)
		{
			return false;
		}
		if (a.City.Game.AssetDatabase.GetAvailableAssets(AssetType.Crossing) == 0)
		{
			LinkFootprint linkFootprint = new LinkFootprint(null);
			linkFootprint.Update(a, b);
			return !a.City.HasCrossingSection(linkFootprint);
		}
		return true;
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x0008BA80 File Offset: 0x00089C80
	public static bool ShouldConnectStationToLine(Station station, Line line)
	{
		foreach (StationType stationType in station.PeepTypes)
		{
			if (line.ContainsStationOfType(stationType))
			{
				return true;
			}
		}
		Link link = line.FirstActiveLink;
		if (link.Start.Station.ContainsPeepOfType(station.Type))
		{
			return true;
		}
		while (link != null && link.End.Station != null)
		{
			if (link.End.Station.ContainsPeepOfType(station.Type))
			{
				return true;
			}
			link = link.NextLink;
		}
		return false;
	}

	// Token: 0x04000DB6 RID: 3510
	private Terminator start;

	// Token: 0x04000DB7 RID: 3511
	private Station end;
}
