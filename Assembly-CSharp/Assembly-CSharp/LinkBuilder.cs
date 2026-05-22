using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000118 RID: 280
public class LinkBuilder
{
	// Token: 0x06000BC6 RID: 3014 RVA: 0x000466C4 File Offset: 0x000448C4
	public bool ConfigureLink(Link link)
	{
		if (!link.Start.IsPositionInitialized || !link.End.IsPositionInitialized)
		{
			return true;
		}
		if (Mathf.Approximately(link.Distance, 0f))
		{
			return true;
		}
		bool flag = true;
		for (int i = 0; i < link.Line.Count; i++)
		{
			Link link2 = link.Line[i];
			if (link2.State == LinkState.PENDING || link2.State == LinkState.ACTIVE)
			{
				flag = false;
				break;
			}
			if (link2.State == LinkState.DANGLING)
			{
				LinkStop linkStop = link2.Start;
				if (linkStop.Station == null)
				{
					linkStop = link2.End;
				}
				if (linkStop.Station == null || !linkStop.Station.IsPort)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			LinkStop stop = link.GetStop(null);
			if (stop != null)
			{
				link.Line.Type = (link.Line.City.IsPointInObstacle(stop.Position) ? LinkType.Nautical : LinkType.Terrestrial);
			}
		}
		Vector2 vector = link.End.Position - link.Start.Position;
		if (link.Start.Station != null && link.End.Station != null && (Mathf.Approximately(vector.x, 0f) || Mathf.Approximately(vector.y, 0f) || Mathf.Approximately(Mathf.Abs(vector.x), Mathf.Abs(vector.y))))
		{
			return this.ConfigureStraightLink(link, Direction.FromVector(vector));
		}
		return this.ConfigureAngledLink(link);
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x00046840 File Offset: 0x00044A40
	public bool ConfigureTerminator(Terminator link)
	{
		LinkStop anchoredStop = link.AnchoredStop;
		if (anchoredStop == null || anchoredStop.ConnectedStop == null)
		{
			return true;
		}
		int num = 0;
		CardinalDirection cardinalDirection;
		if (!link.Line.IsLooping)
		{
			cardinalDirection = Direction.Opposite(anchoredStop.ConnectedStop.Direction);
			if (anchoredStop.ConnectedStop.Platform != 0)
			{
				num = -anchoredStop.ConnectedStop.Platform;
				cardinalDirection = Direction.Rotate(cardinalDirection, num);
			}
		}
		else
		{
			global::Metro.Debug.Assert(link.Line.LoopLinkStop.ConnectedStop != null);
			cardinalDirection = Direction.Opposite(Direction.Average(link.Line.LoopLinkStop.Direction, link.Line.LoopLinkStop.ConnectedStop.Direction));
		}
		anchoredStop.Direction = cardinalDirection;
		anchoredStop.Platform = 0;
		CardinalDirection cardinalDirection2 = CardinalDirection.NONE;
		for (int i = 0; i < 8; i++)
		{
			bool flag = anchoredStop.Station.IsTerminatorPresent(cardinalDirection);
			if (!flag && anchoredStop.Station.IsLinePresent(cardinalDirection, 0))
			{
				flag = true;
				if (cardinalDirection2 == CardinalDirection.NONE)
				{
					cardinalDirection2 = cardinalDirection;
				}
			}
			if (!flag)
			{
				anchoredStop.Direction = cardinalDirection;
				anchoredStop.Platform = 0;
				break;
			}
			if (num == 0)
			{
				cardinalDirection = Direction.Rotate(cardinalDirection, num);
				num *= -1;
				num += ((num > 0) ? 1 : (-1));
			}
			else if (i < 2)
			{
				cardinalDirection = Direction.Rotate(cardinalDirection, num);
			}
			else if (i == 2)
			{
				cardinalDirection = Direction.Rotate(Direction.Opposite(anchoredStop.ConnectedStop.Direction), -num);
			}
			else if (i < 5)
			{
				cardinalDirection = Direction.Rotate(cardinalDirection, -num);
			}
			else if (i == 5)
			{
				cardinalDirection = Direction.Opposite(anchoredStop.ConnectedStop.Direction);
			}
			else if (i == 6)
			{
				cardinalDirection = anchoredStop.ConnectedStop.Direction;
			}
		}
		if (!anchoredStop.IsPlatformInitialized && cardinalDirection2 != CardinalDirection.NONE)
		{
			anchoredStop.Direction = cardinalDirection2;
			anchoredStop.Platform = 0;
		}
		global::Metro.Debug.Assert(anchoredStop.IsPlatformInitialized);
		if (!anchoredStop.IsPlatformInitialized)
		{
			return false;
		}
		anchoredStop.OtherStop.Direction = Direction.Opposite(anchoredStop.Direction);
		return true;
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00046A1F File Offset: 0x00044C1F
	public static LinkBuilder Instance
	{
		get
		{
			if (LinkBuilder.instance == null)
			{
				LinkBuilder.instance = new LinkBuilder();
			}
			return LinkBuilder.instance;
		}
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x00046A38 File Offset: 0x00044C38
	private bool ConfigureStraightLink(Link link, CardinalDirection linkDirection)
	{
		List<LinkConfiguration> list = new List<LinkConfiguration>();
		for (int i = -1; i <= 1; i++)
		{
			list.Add(new LinkConfiguration(new LinkStopConfiguration(linkDirection, i), new LinkStopConfiguration(Direction.Opposite(linkDirection), -i)));
		}
		return this.ConfigureLink(link, list);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x00046A80 File Offset: 0x00044C80
	private bool ConfigureAngledLink(Link link)
	{
		int platform = link.Start.Platform;
		int platform2 = link.End.Platform;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		if (link.Start.Station != null)
		{
			num = -1;
			num2 = 1;
		}
		else
		{
			flag = true;
		}
		if (link.End.Station != null)
		{
			num3 = -1;
			num4 = 1;
		}
		CardinalDirection cardinalDirection;
		if (link.Start.Station != null)
		{
			cardinalDirection = link.Start.Direction;
		}
		else
		{
			cardinalDirection = link.End.Direction;
		}
		global::Metro.Debug.Assert(LinkBuilder.anchorDirections.Count == 0);
		CardinalDirection cardinalDirection2;
		CardinalDirection cardinalDirection3;
		this.CalculateAngledLinkDirection(link, true, flag, out cardinalDirection2, out cardinalDirection3);
		LinkBuilder.anchorDirections.Add(cardinalDirection2);
		LinkBuilder.anchorDirections.Add(Direction.Opposite(cardinalDirection3));
		bool flag2 = false;
		if (!link.Line.HasMiddleEdit)
		{
			LinkStop linkStop = (flag ? link.End : link.Start);
			LinkStop otherStop = linkStop.OtherStop;
			for (int i = 0; i < LinkBuilder.anchorDirections.Count; i++)
			{
				Vector2 tangent = Direction.ToVector(LinkBuilder.anchorDirections[i]).GetTangent();
				float num5 = Line.LineWidth * 4f;
				Vector2 vector = linkStop.Position - tangent * num5 * 0.5f;
				Vector2 vector2 = linkStop.Position + tangent * num5 * 0.5f;
				if (Vector2.Dot(tangent, otherStop.Position - vector) * Vector2.Dot(tangent, otherStop.Position - vector2) < 0f && linkStop.Station != null && linkStop.Station.HasAnotherLinkInSameDirection(link, LinkBuilder.anchorDirections[i]))
				{
					CardinalDirection cardinalDirection4 = LinkBuilder.anchorDirections[i];
					LinkBuilder.anchorDirections.Clear();
					LinkBuilder.anchorDirections.Add(cardinalDirection4);
					flag2 = true;
					break;
				}
			}
		}
		List<LinkConfiguration> list = new List<LinkConfiguration>();
		CardinalDirection cardinalDirection5 = CardinalDirection.NONE;
		CardinalDirection cardinalDirection6 = CardinalDirection.NONE;
		for (int j = 0; j < LinkBuilder.anchorDirections.Count; j++)
		{
			if (!flag)
			{
				link.Start.Direction = LinkBuilder.anchorDirections[j];
			}
			else
			{
				link.End.Direction = LinkBuilder.anchorDirections[j];
			}
			for (int k = num; k <= num2; k++)
			{
				for (int l = num3; l <= num4; l++)
				{
					link.Start.Platform = k;
					link.End.Platform = l;
					this.CalculateAngledLinkDirection(link, false, flag, out cardinalDirection5, out cardinalDirection6);
					for (int m = 0; m < 2; m++)
					{
						if (!flag)
						{
							if (cardinalDirection5 == LinkBuilder.anchorDirections[j])
							{
								list.Add(new LinkConfiguration(new LinkStopConfiguration(cardinalDirection5, k), new LinkStopConfiguration(cardinalDirection6, l)));
							}
							else if (!flag2 && !LinkBuilder.anchorDirections.Contains(cardinalDirection5))
							{
								LinkBuilder.anchorDirections.Add(cardinalDirection5);
							}
						}
						else if (cardinalDirection5 == LinkBuilder.anchorDirections[j])
						{
							list.Add(new LinkConfiguration(new LinkStopConfiguration(cardinalDirection6, k), new LinkStopConfiguration(cardinalDirection5, l)));
						}
						else if (!flag2 && !LinkBuilder.anchorDirections.Contains(cardinalDirection5))
						{
							LinkBuilder.anchorDirections.Add(cardinalDirection5);
						}
						CardinalDirection cardinalDirection7 = Direction.Opposite(cardinalDirection6);
						cardinalDirection6 = Direction.Opposite(cardinalDirection5);
						cardinalDirection5 = cardinalDirection7;
					}
				}
			}
		}
		LinkBuilder.anchorDirections.Clear();
		if (!flag)
		{
			link.Start.Direction = cardinalDirection;
		}
		else
		{
			link.End.Direction = cardinalDirection;
		}
		link.Start.Platform = platform;
		link.End.Platform = platform2;
		return this.ConfigureLink(link, list);
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x00046E40 File Offset: 0x00045040
	private bool ConfigureLink(Link link, List<LinkConfiguration> configurations)
	{
		if (configurations.Count == 0)
		{
			return false;
		}
		CardinalDirection direction = link.Start.Direction;
		CardinalDirection direction2 = link.End.Direction;
		int platform = link.Start.Platform;
		int platform2 = link.End.Platform;
		LinkBuilder.incomingLinkStop.Direction = CardinalDirection.NONE;
		int num;
		CardinalDirection cardinalDirection;
		int num2;
		if (link.Line.HasMiddleEdit)
		{
			if (link.Start.Station == null)
			{
				num = 0;
				cardinalDirection = link.Start.Direction;
			}
			else
			{
				num = 1;
				cardinalDirection = link.End.Direction;
			}
			LinkBuilder.incomingLinkStop.Direction = Direction.Opposite(cardinalDirection);
			LinkBuilder.incomingLinkStop.Platform = 0;
			num2 = 0;
		}
		else
		{
			Station station;
			if (link.End.Station == null || link.End.ConfigurationFrame == -1 || (link.Start.ConfigurationFrame > -1 && link.Start.ConfigurationFrame < link.End.ConfigurationFrame))
			{
				num = 0;
				cardinalDirection = direction;
				num2 = platform;
				station = link.Start.Station;
			}
			else
			{
				num = 1;
				cardinalDirection = direction2;
				num2 = platform2;
				station = link.End.Station;
			}
			for (int i = 0; i < station.LinkStops.Count; i++)
			{
				LinkStop linkStop = station.LinkStops[i];
				if (linkStop.Link.Line == link.Line && linkStop.Link != link && (linkStop.Link.State == LinkState.ACTIVE || linkStop.Link.State == LinkState.PENDING) && !linkStop.Link.IsPendingMothball)
				{
					LinkStop stop = linkStop.Link.GetStop(station);
					LinkBuilder.incomingLinkStop.Direction = stop.Direction;
					LinkBuilder.incomingLinkStop.Platform = stop.Platform;
					break;
				}
			}
		}
		for (int j = 0; j < configurations.Count; j++)
		{
			configurations[j].HasStartPlatformAvailable = ((link.Start.Station == null) ? (configurations[j].Start.Platform == 0) : link.Start.Station.IsPlatformAvailable(link.Start, configurations[j].Start.Direction, configurations[j].Start.Platform));
			configurations[j].HasEndPlatformAvailable = ((link.End.Station == null) ? (configurations[j].End.Platform == 0) : link.End.Station.IsPlatformAvailable(link.End, configurations[j].End.Direction, configurations[j].End.Platform));
			link.Start.Direction = configurations[j].Start.Direction;
			link.End.Direction = configurations[j].End.Direction;
			link.Start.Platform = configurations[j].Start.Platform;
			link.End.Platform = configurations[j].End.Platform;
			if (this.DoesLinkCross(link))
			{
				configurations[j].HasTunnel = true;
			}
			configurations[j].NumCrossings = link.Line.City.GetLinkIntersections(link.Footprint, link.IsReversed).Count;
			configurations[j].SquaredDistance = (link.Start.PlatformPosition - link.End.PlatformPosition).sqrMagnitude;
		}
		LinkConfiguration.SearchState = new LinkConfigurationSearchState(link, num, new LinkStopConfiguration(cardinalDirection, num2), LinkBuilder.incomingLinkStop);
		configurations.Sort();
		link.Start.Direction = configurations[0].Start.Direction;
		link.End.Direction = configurations[0].End.Direction;
		link.Start.Platform = configurations[0].Start.Platform;
		link.End.Platform = configurations[0].End.Platform;
		bool flag = true;
		if (configurations[0].HasPlatformsAvailable)
		{
			LinkError getErrorForUnattachedStation = link.GetErrorForUnattachedStation;
			if (getErrorForUnattachedStation != null)
			{
				getErrorForUnattachedStation.Update();
			}
			else
			{
				link.RemoveError(NoPlatformAvailable.Type, null);
			}
		}
		else
		{
			if (link.Distance > 75f)
			{
				if (!configurations[0].HasStartPlatformAvailable && link.Start.Station != null)
				{
					link.AddError(new NoPlatformAvailable(link.Start.Station));
				}
				else if (!configurations[0].HasEndPlatformAvailable && link.End.Station != null)
				{
					link.AddError(new NoPlatformAvailable(link.End.Station));
				}
			}
			flag = false;
		}
		Vector2 vector;
		if (!link.Line.City.GetFirstCrossing(link.Footprint, link.IsReversed, out vector))
		{
			link.ReleaseCrossing();
			if (link.Line.City.Definition.RequireTunnelsInsideObstacles && link.Line.City.Game != null && link.Line.City.Game.AssetDatabase.GetAvailableAssets(AssetType.Crossing) < 1 && ((link.Start.Station != null && link.Start.Station.IsInsideObstacle) || (link.End.Station != null && link.End.Station.IsInsideObstacle)))
			{
				link.AddError(new NoCrossing(vector));
			}
			else
			{
				link.RemoveError(NoCrossing.Type, null);
			}
		}
		else if (!link.ReserveCrossing())
		{
			link.AddError(new NoCrossing(vector));
			flag = false;
		}
		else
		{
			link.RemoveError(NoCrossing.Type, null);
		}
		return flag;
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x00047452 File Offset: 0x00045652
	private bool DoesLinkCross(Link link)
	{
		return link.Line.City.HasCrossingSection(link.Footprint);
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x0004746A File Offset: 0x0004566A
	private bool ReserveCrossing(Link link)
	{
		if (!this.DoesLinkCross(link))
		{
			link.ReleaseCrossing();
			link.RemoveError(NoCrossing.Type, null);
			return true;
		}
		if (link.ReserveCrossing())
		{
			link.RemoveError(NoCrossing.Type, null);
			return true;
		}
		return false;
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x000474A0 File Offset: 0x000456A0
	private void CalculateAngledLinkDirection(Link link, bool ignorePlatforms, bool reverseAngle, out CardinalDirection startDirection, out CardinalDirection endDirection)
	{
		Vector2 vector;
		if (reverseAngle)
		{
			vector = (ignorePlatforms ? (link.Start.Position - link.End.Position) : (link.Start.PlatformPosition - link.End.PlatformPosition));
		}
		else
		{
			vector = (ignorePlatforms ? (link.End.Position - link.Start.Position) : (link.End.PlatformPosition - link.Start.PlatformPosition));
		}
		startDirection = Direction.FromVector(vector);
		if (Vector2.Dot(Direction.ToVector(startDirection).GetTangent(), vector) > 0f)
		{
			endDirection = Direction.Rotate(Direction.Opposite(startDirection), 1);
		}
		else
		{
			endDirection = Direction.Rotate(Direction.Opposite(startDirection), -1);
		}
		if (reverseAngle)
		{
			CardinalDirection cardinalDirection = startDirection;
			startDirection = Direction.Opposite(endDirection);
			endDirection = Direction.Opposite(cardinalDirection);
		}
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x0004758C File Offset: 0x0004578C
	private LinkBuilder()
	{
		this.defaultPlatforms.Add(0);
	}

	// Token: 0x04000668 RID: 1640
	private List<int> defaultPlatforms = new List<int>();

	// Token: 0x04000669 RID: 1641
	private static LinkBuilder instance;

	// Token: 0x0400066A RID: 1642
	private static List<CardinalDirection> anchorDirections = new List<CardinalDirection>();

	// Token: 0x0400066B RID: 1643
	private static LinkStopConfiguration incomingLinkStop = new LinkStopConfiguration(CardinalDirection.NONE, 0);
}
