using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x020001FD RID: 509
public class ExampleSystem : TouchTip
{
	// Token: 0x17000654 RID: 1620
	// (get) Token: 0x060016EE RID: 5870 RVA: 0x0008A5A7 File Offset: 0x000887A7
	public LineBuilder LineBuilder
	{
		get
		{
			return this.builder;
		}
	}

	// Token: 0x17000655 RID: 1621
	// (get) Token: 0x060016EF RID: 5871 RVA: 0x0008A5AF File Offset: 0x000887AF
	private City City
	{
		get
		{
			return this.game.City;
		}
	}

	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x060016F0 RID: 5872 RVA: 0x0008A5BC File Offset: 0x000887BC
	private bool IsDoingExample
	{
		get
		{
			return this.destinationStation != null;
		}
	}

	// Token: 0x17000657 RID: 1623
	// (get) Token: 0x060016F1 RID: 5873 RVA: 0x0008A5C7 File Offset: 0x000887C7
	private bool IsEndingExample
	{
		get
		{
			return this.endHoverTimer > 0f;
		}
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x0008A5D6 File Offset: 0x000887D6
	public ExampleSystem(Game game)
		: base(game)
	{
		this.game = game;
		this.builder = new LineBuilder(game);
		this.builder.DoesUseHaptics = false;
		this.HandleThemeChanged(game.City.Theme);
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x0008A610 File Offset: 0x00088810
	public override bool Update(TimeInterval time)
	{
		base.Update(time);
		bool flag = false;
		if (this.IsEndingExample)
		{
			flag = true;
			this.endHoverTimer -= time.Delta;
			if (this.endHoverTimer < 0f)
			{
				this.LineBuilder.HandleStationTouchOut(this.destinationStation);
				this.LineBuilder.HandleTouchEnded();
				this.destinationStation = null;
			}
		}
		else if (this.IsDoingExample)
		{
			flag = true;
			if (Vector2.Distance(base.GetPosition(), this.destinationStation.Position) < 2f)
			{
				this.LineBuilder.HandleStationTouchOver(this.destinationStation);
			}
			this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(base.GetPosition()));
		}
		this.LineBuilder.Update(time);
		return flag;
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x0008A6E0 File Offset: 0x000888E0
	public void StopExample()
	{
		if (!this.IsDoingExample && !this.IsEndingExample)
		{
			return;
		}
		this.LineBuilder.HandleStationTouchOut(this.destinationStation);
		this.LineBuilder.HandleTouchEnded();
		this.Release();
		this.destinationStation = null;
		this.endHoverTimer = 0f;
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x0008A734 File Offset: 0x00088934
	public void ShowLineCreationExample(Station startStation = null, Station endStation = null, bool tween = true, List<Vector2> path = null)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		int num = global::UnityEngine.Random.Range(1, this.City.StationCount);
		startStation = startStation ?? this.City.GetStation(num);
		endStation = endStation ?? this.City.GetStation(num - 1);
		if (startStation == null || endStation == null)
		{
			global::Metro.Debug.Log("ExampleSystem: Need at least two stations on this city to run this example");
			return;
		}
		Vector2 startPosition = startStation.Position;
		Vector2 position = endStation.Position;
		if (tween)
		{
			this.destinationStation = endStation;
			base.DoDrag(startPosition, position, null, false, delegate
			{
				this.LineBuilder.HandleStationTouchBegan(startStation, this.City.CityLayer.LocalToGlobal(startPosition));
				this.LineBuilder.Line.IsAnimated = true;
			}, this.EndActionForStation(this.destinationStation), path);
			return;
		}
		this.LineBuilder.HandleStationTouchBegan(startStation, this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.Line.IsAnimated = false;
		if (path != null)
		{
			foreach (Vector2 vector in path)
			{
				this.LineBuilder.HandleTouchMove(vector);
			}
		}
		this.LineBuilder.HandleStationTouchOver(endStation);
		this.LineBuilder.HandleStationTouchOut(endStation);
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016F6 RID: 5878 RVA: 0x0008A8AC File Offset: 0x00088AAC
	public void ConnectStations(List<Station> stations, List<List<Vector2>> paths)
	{
		if (!this.CanDoExample || stations.Count < 2)
		{
			return;
		}
		this.LineBuilder.HandleStationTouchBegan(stations[0], this.City.CityLayer.LocalToGlobal(stations[0].Position));
		this.LineBuilder.Line.IsAnimated = false;
		foreach (Vector2 vector in paths[0])
		{
			this.LineBuilder.HandleTouchMove(vector);
		}
		for (int i = 1; i < stations.Count; i++)
		{
			if (i < stations.Count - 1)
			{
				foreach (Vector2 vector2 in paths[i])
				{
					this.LineBuilder.HandleTouchMove(vector2);
				}
			}
			this.LineBuilder.HandleStationTouchOver(stations[i]);
		}
		this.LineBuilder.HandleStationTouchOut(stations[stations.Count - 1]);
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016F7 RID: 5879 RVA: 0x0008A9F4 File Offset: 0x00088BF4
	public void ShowLineExtendExample(Line line = null, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		if (line == null)
		{
			line = this.GetFirstValidLine();
			if (line == null)
			{
				return;
			}
		}
		else if (!this.LineBuilder.IsAllocatedLine(line.Index))
		{
			return;
		}
		Terminator terminator = line.GetTerminator(0);
		Station station = null;
		float maxValue = float.MaxValue;
		Vector2 vector = this.City.CityLayer.LocalToGlobal(terminator.HandleCentre);
		for (int i = 0; i < this.City.StationCount; i++)
		{
			Station station2 = this.City.GetStation(i);
			if (Vector3.Distance(station2.Position, vector) < maxValue && !line.ContainsStation(station2))
			{
				station = station2;
			}
		}
		this.ShowLineExtendExample(line.GetTerminator(0), station, tween);
	}

	// Token: 0x060016F8 RID: 5880 RVA: 0x0008AAB4 File Offset: 0x00088CB4
	public void ShowLineExtendExample(Station startStation, Station endStation, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		Terminator terminator = null;
		foreach (LinkStop linkStop in startStation.LinkStops)
		{
			if (linkStop.Link is Terminator)
			{
				terminator = (Terminator)linkStop.Link;
			}
		}
		if (terminator != null)
		{
			this.ShowLineExtendExample(terminator, endStation, tween);
		}
	}

	// Token: 0x060016F9 RID: 5881 RVA: 0x0008AB30 File Offset: 0x00088D30
	public void ShowLineExtendExample(Terminator terminator, Station endStation, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		if (terminator == null || endStation == null)
		{
			return;
		}
		Vector2 startPosition = terminator.HandleCentre;
		if (tween)
		{
			this.destinationStation = endStation;
			base.DoDrag(startPosition, endStation.Position, null, false, delegate
			{
				this.LineBuilder.HandleTerminatorTouchBegan(terminator, this.City.CityLayer.LocalToGlobal(startPosition));
				this.LineBuilder.Line.IsAnimated = true;
			}, this.EndActionForStation(this.destinationStation), null);
			return;
		}
		this.LineBuilder.HandleTerminatorTouchBegan(terminator, this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.Line.IsAnimated = false;
		this.LineBuilder.HandleStationTouchOver(endStation);
		this.LineBuilder.HandleStationTouchOut(endStation);
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016FA RID: 5882 RVA: 0x0008AC0B File Offset: 0x00088E0B
	public void ShowStationRemoveExample(Line line = null, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		if (line == null)
		{
			line = this.GetFirstValidLine();
			if (line == null)
			{
				return;
			}
		}
		else if (!this.LineBuilder.IsAllocatedLine(line.Index))
		{
			return;
		}
		this.ShowStationRemoveExample(line.GetTerminator(1), tween);
	}

	// Token: 0x060016FB RID: 5883 RVA: 0x0008AC48 File Offset: 0x00088E48
	public void ShowStationRemoveExample(Terminator terminator, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		Vector2 startPosition = terminator.HandleCentre;
		Station station = terminator.AnchoredStop.Station;
		Vector2 vector = station.Position - startPosition;
		Vector2 vector2 = station.Position + vector;
		if (tween)
		{
			this.destinationStation = station;
			base.DoDrag(startPosition, vector2, null, false, delegate
			{
				this.LineBuilder.HandleTerminatorTouchBegan(terminator, this.City.CityLayer.LocalToGlobal(startPosition));
				this.LineBuilder.Line.IsAnimated = true;
				this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(startPosition));
			}, this.EndActionForStation(this.destinationStation), null);
			return;
		}
		this.LineBuilder.HandleTerminatorTouchBegan(terminator, this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.Line.IsAnimated = false;
		this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.HandleStationTouchOver(station);
		this.LineBuilder.HandleStationTouchOut(station);
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016FC RID: 5884 RVA: 0x0008AD64 File Offset: 0x00088F64
	public void ShowLoopUndoExample(Line line, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		Terminator terminator = line.GetTerminator(0);
		Vector2 startPosition = terminator.HandleCentre;
		Station station = terminator.AnchoredStop.Station;
		float magnitude = (startPosition - station.Position).magnitude;
		Vector2 vector = startPosition - Vector2.right * magnitude;
		if (tween)
		{
			this.destinationStation = station;
			base.DoDrag(startPosition, vector, null, false, delegate
			{
				this.LineBuilder.HandleTerminatorTouchBegan(terminator, this.City.CityLayer.LocalToGlobal(startPosition));
				this.LineBuilder.Line.IsAnimated = true;
				this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(startPosition));
			}, delegate
			{
				this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(this.GetPosition()));
				this.endHoverTimer = 0.4f;
			}, null);
			return;
		}
		this.LineBuilder.HandleTerminatorTouchBegan(terminator, this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.Line.IsAnimated = false;
		this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(vector));
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016FD RID: 5885 RVA: 0x0008AE7C File Offset: 0x0008907C
	public void ShowMiddleEditExample(bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		Link link;
		Station station;
		if (!MiddleEditTip.GetLinkStationPair(this.City, out link, out station, false, false, this.LineBuilder))
		{
			return;
		}
		Vector2 startPosition = MiddleEditTip.GetLinkMidpoint(link);
		if (tween)
		{
			this.destinationStation = station;
			base.DoDrag(startPosition, station.Position, null, false, delegate
			{
				this.LineBuilder.HandleLinkTouchBegan(link, this.City.CityLayer.LocalToGlobal(startPosition));
				this.LineBuilder.Line.IsAnimated = true;
			}, this.EndActionForStation(this.destinationStation), null);
			return;
		}
		this.LineBuilder.HandleLinkTouchBegan(link, this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.Line.IsAnimated = false;
		this.LineBuilder.HandleStationTouchOver(station);
		this.LineBuilder.HandleStationTouchOut(station);
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x0008AF64 File Offset: 0x00089164
	public void ShowMiddleEditRemoveExample(Line line = null, bool tween = true)
	{
		if (!this.CanDoExample)
		{
			return;
		}
		if (line == null || line.LiveLinkCount <= 1)
		{
			return;
		}
		Link link = line.FirstActiveLink;
		Station station = link.End.Station;
		Vector2 startPosition = MiddleEditTip.GetLinkMidpoint(link);
		Vector2 vector = (station.Position - startPosition) * 0.5f + station.Position;
		if (tween)
		{
			this.destinationStation = station;
			base.DoDrag(startPosition, vector, null, false, delegate
			{
				this.LineBuilder.HandleLinkTouchBegan(link, this.City.CityLayer.LocalToGlobal(startPosition));
				this.LineBuilder.Line.IsAnimated = true;
			}, this.EndActionForStation(this.destinationStation), null);
			return;
		}
		this.LineBuilder.HandleLinkTouchBegan(link, this.City.CityLayer.LocalToGlobal(startPosition));
		this.LineBuilder.Line.IsAnimated = false;
		this.LineBuilder.HandleStationTouchOver(station);
		this.LineBuilder.HandleStationTouchOut(station);
		this.LineBuilder.HandleTouchEnded();
	}

	// Token: 0x060016FF RID: 5887 RVA: 0x0008B078 File Offset: 0x00089278
	public Line GetFirstValidLine()
	{
		Line line = null;
		for (int i = 0; i < this.City.LineCount; i++)
		{
			Line line2 = this.City.GetLine(i);
			if (!line2.IsMothballed && this.LineBuilder.IsAllocatedLine(line2.Index))
			{
				line = line2;
			}
		}
		return line;
	}

	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x06001700 RID: 5888 RVA: 0x0008B0C8 File Offset: 0x000892C8
	private bool CanDoExample
	{
		get
		{
			return !this.IsDoingExample;
		}
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x0008B0D3 File Offset: 0x000892D3
	private Action EndActionForStation(Station station)
	{
		return delegate
		{
			this.LineBuilder.HandleTouchMove(this.City.CityLayer.LocalToGlobal(this.GetPosition()));
			this.LineBuilder.HandleStationTouchOver(station);
			this.endHoverTimer = 0.4f;
		};
	}

	// Token: 0x04000D9C RID: 3484
	private const float END_HOVER_DURATION = 0.4f;

	// Token: 0x04000D9D RID: 3485
	private const float STATION_TOUCH_RADIUS = 2f;

	// Token: 0x04000D9E RID: 3486
	private Game game;

	// Token: 0x04000D9F RID: 3487
	private LineBuilder builder;

	// Token: 0x04000DA0 RID: 3488
	private Station destinationStation;

	// Token: 0x04000DA1 RID: 3489
	private float endHoverTimer;
}
