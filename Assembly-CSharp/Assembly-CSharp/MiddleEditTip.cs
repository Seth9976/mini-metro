using System;
using UnityEngine;

// Token: 0x0200020B RID: 523
public class MiddleEditTip : TouchTip
{
	// Token: 0x06001729 RID: 5929 RVA: 0x0008BD3A File Offset: 0x00089F3A
	public MiddleEditTip(TipSystem tipSystem, Link start, Station end)
		: base(tipSystem)
	{
		this.middleLink = start;
		base.DoDrag(MiddleEditTip.GetLinkMidpoint(start), end.Position, tipSystem, false, null, null, null);
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x0008BD64 File Offset: 0x00089F64
	public MiddleEditTip(TipSystem tipSystem, Link start, Station end, Pair<AnchoredMessage, AnchoredMessage> textTips)
		: base(tipSystem)
	{
		MiddleEditTip <>4__this = this;
		Vector2 startPosition = MiddleEditTip.GetLinkMidpoint(start);
		this.middleLink = start;
		bool flag = !RXMath.Approximately(textTips.First.GetPosition(), startPosition);
		bool flag2 = !RXMath.Approximately(textTips.Second.GetPosition(), end.Position);
		if (flag)
		{
			textTips.First.Hide(0.3f, null);
		}
		if (flag2)
		{
			textTips.Second.Hide(0.3f, null);
		}
		CardinalDirection firstDirection = tipSystem.OptimalDirection(startPosition, textTips.First.TextDirection, CardinalDirection.NONE, textTips.First);
		CardinalDirection secondDirection = tipSystem.OptimalDirection(end.Position, Direction.Opposite(firstDirection), CardinalDirection.NONE, textTips.Second);
		bool flag3 = tipSystem.TipPairIsValid(textTips.First, startPosition, firstDirection, textTips.Second, end.Position, secondDirection);
		if (!flag3)
		{
			textTips.First.ReduceFontSize();
			textTips.Second.ReduceFontSize();
			firstDirection = tipSystem.OptimalDirection(startPosition, Direction.Reflect(firstDirection, CardinalDirection.NORTH), CardinalDirection.NONE, textTips.First);
			secondDirection = tipSystem.OptimalDirection(end.Position, Direction.Opposite(firstDirection), secondDirection, textTips.Second);
			flag3 = tipSystem.TipPairIsValid(textTips.First, startPosition, firstDirection, textTips.Second, end.Position, secondDirection);
		}
		if (flag3)
		{
			Action action = delegate
			{
				<>4__this.container.AddChild(textTips.First);
				textTips.First.Show(startPosition, firstDirection, false);
			};
			Action action2 = delegate
			{
				if (end.ConnectionCount == 0)
				{
					<>4__this.container.AddChild(textTips.Second);
					textTips.Second.Anchor = end;
					textTips.Second.Show(end.Position, secondDirection, false);
				}
			};
			base.DoDrag(startPosition, end.Position, tipSystem, false, action, action2, null);
			return;
		}
		base.DoDrag(startPosition, end.Position, tipSystem, false, null, null, null);
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x0008BFC8 File Offset: 0x0008A1C8
	public static Vector2 GetLinkMidpoint(Link link)
	{
		TrackPosition trackPosition = link.GetTrackPosition(link.Distance * 0.5f);
		if (trackPosition.Track == null)
		{
			return (link.Start.Position + link.End.Position) * 0.5f;
		}
		return trackPosition.Position;
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x0008A2BD File Offset: 0x000884BD
	public override void HandleAssetApplied(bool isNewAsset)
	{
		this.Release();
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x0008C01E File Offset: 0x0008A21E
	public override void HandleLinkStateChanged(Link link, LinkState newState)
	{
		if (this.middleLink == link && newState == LinkState.MOTHBALLED)
		{
			this.Release();
		}
	}

	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x0600172E RID: 5934 RVA: 0x0008C033 File Offset: 0x0008A233
	public static Type Type
	{
		get
		{
			return typeof(MiddleEditTip);
		}
	}

	// Token: 0x0600172F RID: 5935 RVA: 0x0008C040 File Offset: 0x0008A240
	public static Link ClosestLinkToPoint(City city, Vector2 point, LineBuilder lineBuilder = null)
	{
		Link link = null;
		float num = float.MaxValue;
		for (int i = 0; i < city.LineCount; i++)
		{
			Line line = city.GetLine(i);
			if (lineBuilder == null || lineBuilder.IsAllocatedLine(line.Index))
			{
				for (int j = 0; j < line.Count; j++)
				{
					Link link2 = line[j];
					if (link2.State == LinkState.ACTIVE)
					{
						Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(link2);
						float sqrMagnitude = (point - linkMidpoint).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							link = link2;
							num = sqrMagnitude;
						}
					}
				}
			}
		}
		return link;
	}

	// Token: 0x06001730 RID: 5936 RVA: 0x0008C0D0 File Offset: 0x0008A2D0
	public static bool GetLinkStationPair(City city, out Link link, out Station station, bool avoidObstacles = false, bool requiresUnconnectedStation = true, LineBuilder builder = null)
	{
		float num = float.MaxValue;
		link = null;
		station = null;
		for (int i = 0; i < city.StationCount; i++)
		{
			Station station2 = city.GetStation(i);
			Link link2 = MiddleEditTip.ClosestLinkToPoint(city, station2.Position, builder);
			if ((!requiresUnconnectedStation || station2.ConnectionCount == 0) && link2 != null && !link2.Line.ContainsStation(station2))
			{
				Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(link2);
				if (avoidObstacles)
				{
					LinkFootprint linkFootprint = new LinkFootprint(null);
					linkFootprint.Update(station2, link2.Start.Station);
					if (station2.City.HasCrossingSection(linkFootprint))
					{
						goto IL_00A2;
					}
				}
				float magnitude = (station2.Position - linkMidpoint).magnitude;
				if (magnitude < num)
				{
					link = link2;
					station = station2;
					num = magnitude;
				}
			}
			IL_00A2:;
		}
		return station != null && link != null;
	}

	// Token: 0x06001731 RID: 5937 RVA: 0x0008C19C File Offset: 0x0008A39C
	public static MiddleEditTip Create(TipSystem tipSystem, Pair<AnchoredMessage, AnchoredMessage> textTips = null)
	{
		Link link;
		Station station;
		if (!MiddleEditTip.GetLinkStationPair(tipSystem.Game.City, out link, out station, true, true, null))
		{
			return null;
		}
		if (textTips != null)
		{
			Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(link);
			if ((station.Position - linkMidpoint).magnitude > textTips.First.DesiredRadius)
			{
				return new MiddleEditTip(tipSystem, link, station, textTips);
			}
			textTips.First.Hide(0.45f, null);
			textTips.Second.Hide(0.45f, null);
		}
		return new MiddleEditTip(tipSystem, link, station);
	}

	// Token: 0x04000DC0 RID: 3520
	public Link middleLink;
}
