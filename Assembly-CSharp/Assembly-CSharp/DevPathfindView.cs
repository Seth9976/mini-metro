using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200016F RID: 367
public class DevPathfindView
{
	// Token: 0x060010B6 RID: 4278 RVA: 0x0006092C File Offset: 0x0005EB2C
	public void DebugConnections()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		for (int i = 0; i < this.City.StationCount; i++)
		{
			Station station = this.City.GetStation(i);
			Dictionary<Station, List<int>> dictionary = new Dictionary<Station, List<int>>();
			for (int j = 0; j < station.ConnectionCount; j++)
			{
				AStarConnection connection = station.GetConnection(j);
				if (dictionary.ContainsKey(connection.End))
				{
					dictionary[connection.End].Add(connection.Train.Id);
				}
				else
				{
					List<int> list = new List<int>();
					list.Add(connection.Train.Id);
					dictionary[connection.End] = list;
				}
			}
			foreach (Station station2 in dictionary.Keys)
			{
				this.connectionMarkers.Add(cityDebugView.SetLine(station.Position, station2.Position, Color.grey, -1));
				string text = "";
				List<int> list2 = dictionary[station2];
				for (int k = 0; k < list2.Count; k++)
				{
					if (k > 0)
					{
						text += ", ";
					}
					text += list2[k].ToString();
				}
				Vector2 vector = station.Position * 0.25f + station2.Position * 0.75f;
				if (station.Position.y > station2.Position.y)
				{
					vector += new Vector2(20f, 20f);
				}
				else
				{
					vector += new Vector2(-20f, -20f);
				}
				this.connectionMarkers.Add(cityDebugView.SetText(vector, text, Color.grey, -1));
			}
		}
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00060B4C File Offset: 0x0005ED4C
	public void DebugPeep(Peep peep)
	{
		if (this.peep == peep)
		{
			this.RemoveDebugging();
			this.DebugConnections();
			return;
		}
		if (this.peep != null)
		{
			this.RemoveDebugging();
		}
		else
		{
			this.RemoveConnections();
		}
		this.peep = peep;
		global::Metro.Debug.Log("Debugging peep {0}", new object[] { this.peep.Id });
		this.peepColor = this.peep.Color;
		this.peep.Color = Constants.DEBUG_PEEP_HIGHLIGHT;
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x00060BDC File Offset: 0x0005EDDC
	public void DebugTrains()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		for (int i = 0; i < this.city.LineCount; i++)
		{
			Line line = this.city.GetLine(i);
			for (int j = 0; j < line.TrainCount; j++)
			{
				Train train = line.GetTrain(j);
				this.trainMarkers.Add(cityDebugView.SetText(train.FrontPosition, train.Id.ToString(), Color.black, -1));
			}
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x00060C64 File Offset: 0x0005EE64
	public void DebugStations()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		for (int i = 0; i < this.city.StationCount; i++)
		{
			Station station = this.city.GetStation(i);
			this.stationMarkers.Add(cityDebugView.SetText(station.Position, station.Id.ToString(), Color.black, -1));
		}
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x00060CCF File Offset: 0x0005EECF
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Equals))
		{
			this.NextPathfind();
			return;
		}
		if (Input.GetKeyDown(KeyCode.Minus))
		{
			this.PreviousPathfind();
		}
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x00060CF0 File Offset: 0x0005EEF0
	public void StartDebugging()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = -Futile.screen.halfHeight + 20f;
		float num2 = -Futile.screen.halfWidth + 20f;
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 30f), "PATHFIND MODE", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 15f), "Press 'd' or unpause the game to leave pathfind mode.", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num), "Click on a peep to debug its pathfinding. Press - or + to show previous or next pathfind.", Color.black, -1));
		this.DebugTrains();
		this.DebugStations();
		this.DebugConnections();
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00060DB8 File Offset: 0x0005EFB8
	public void StopDebugging()
	{
		this.RemoveTrains();
		this.RemoveStations();
		this.RemoveMenu();
		this.RemoveConnections();
		this.RemoveDebugging();
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00060DD8 File Offset: 0x0005EFD8
	public void RemoveDebugging()
	{
		if (this.peep != null)
		{
			this.peep.Color = this.peepColor;
			this.peep = null;
		}
		this.RemoveMarkers();
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00060E05 File Offset: 0x0005F005
	private void DrawPathfind()
	{
		this.RemoveMarkers();
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00060E10 File Offset: 0x0005F010
	private void RemoveMenu()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.menuMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.menuMarkers.Clear();
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00060E80 File Offset: 0x0005F080
	private void RemoveTrains()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		foreach (int num in this.trainMarkers)
		{
			cityDebugView.RemoveMarker(num);
		}
		this.trainMarkers.Clear();
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00060EF0 File Offset: 0x0005F0F0
	private void RemoveStations()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		foreach (int num in this.stationMarkers)
		{
			cityDebugView.RemoveMarker(num);
		}
		this.stationMarkers.Clear();
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00060F60 File Offset: 0x0005F160
	private void RemoveConnections()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		foreach (int num in this.connectionMarkers)
		{
			cityDebugView.RemoveMarker(num);
		}
		this.connectionMarkers.Clear();
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x00060FD0 File Offset: 0x0005F1D0
	private void RemoveMarkers()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		foreach (int num in this.cityDebugMarkers)
		{
			cityDebugView.RemoveMarker(num);
		}
		this.cityDebugMarkers.Clear();
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num2 in this.overlayDebugMarkers)
		{
			overlayDebugView.RemoveMarker(num2);
		}
		this.overlayDebugMarkers.Clear();
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x000610A0 File Offset: 0x0005F2A0
	public void NextPathfind()
	{
		Peep peep = this.peep;
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x000610A0 File Offset: 0x0005F2A0
	public void PreviousPathfind()
	{
		Peep peep = this.peep;
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x060010C6 RID: 4294 RVA: 0x000610A9 File Offset: 0x0005F2A9
	public Peep Peep
	{
		get
		{
			return this.peep;
		}
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x060010C7 RID: 4295 RVA: 0x000610B1 File Offset: 0x0005F2B1
	public static DevPathfindView Instance
	{
		get
		{
			if (DevPathfindView.instance == null)
			{
				DevPathfindView.instance = new DevPathfindView();
			}
			return DevPathfindView.instance;
		}
	}

	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x060010C8 RID: 4296 RVA: 0x000610C9 File Offset: 0x0005F2C9
	// (set) Token: 0x060010C9 RID: 4297 RVA: 0x000610D1 File Offset: 0x0005F2D1
	public City City
	{
		get
		{
			return this.city;
		}
		set
		{
			this.city = value;
		}
	}

	// Token: 0x04000991 RID: 2449
	private static DevPathfindView instance;

	// Token: 0x04000992 RID: 2450
	private City city;

	// Token: 0x04000993 RID: 2451
	private Peep peep;

	// Token: 0x04000994 RID: 2452
	private Color peepColor;

	// Token: 0x04000995 RID: 2453
	private List<int> menuMarkers = new List<int>();

	// Token: 0x04000996 RID: 2454
	private List<int> trainMarkers = new List<int>();

	// Token: 0x04000997 RID: 2455
	private List<int> stationMarkers = new List<int>();

	// Token: 0x04000998 RID: 2456
	private List<int> connectionMarkers = new List<int>();

	// Token: 0x04000999 RID: 2457
	private List<int> cityDebugMarkers = new List<int>();

	// Token: 0x0400099A RID: 2458
	private List<int> overlayDebugMarkers = new List<int>();
}
