using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000171 RID: 369
public class DevStationView
{
	// Token: 0x060010CD RID: 4301 RVA: 0x00061348 File Offset: 0x0005F548
	public DevStationView()
	{
		this.stationServiceGraph = new DevViewGraph(Main.Instance.Scene.OverlayDebugView.PartitionId, 100f, 100f);
		this.stationServiceGraph.x = -Futile.screen.halfWidth + 75f;
		this.stationServiceGraph.y = Futile.screen.halfHeight - 125f;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x000613D4 File Offset: 0x0005F5D4
	public void DisplayStationService()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		for (int i = 0; i < this.city.StationCount; i++)
		{
			Station station = this.city.GetStation(i);
			this.stationMarkers.Add(overlayDebugView.SetText(overlayDebugView.GlobalToLocal(this.City.CityLayer.LocalToGlobal(station.Position + new Vector2(-4.5f, 29f)) + new Vector2(0f, 10f)), station.Service.ToString("0.00"), Color.black, -1));
		}
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x00061485 File Offset: 0x0005F685
	public void Update()
	{
		this.RemoveStationService();
		this.DisplayStationService();
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00061494 File Offset: 0x0005F694
	public void StartDebugging()
	{
		global::Metro.Debug.Log("DevStationView.StartDebugging");
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = -Futile.screen.halfHeight + 20f;
		float num2 = -Futile.screen.halfWidth + 20f;
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 30f), "STATION MODE", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 15f), "Press 'o' or unpause the game to leave station mode.", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num), "Click on a station to view its service history.", Color.black, -1));
		this.DisplayStationService();
		overlayDebugView.AddChild(this.stationServiceGraph);
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x00061566 File Offset: 0x0005F766
	public void StopDebugging()
	{
		global::Metro.Debug.Log("DevStationView.StopDebugging");
		this.RemoveStationService();
		this.RemoveMenu();
		this.stationServiceGraph.RemoveFromContainer();
		this.Station = null;
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x00061590 File Offset: 0x0005F790
	private void RemoveMenu()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.menuMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.menuMarkers.Clear();
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00061600 File Offset: 0x0005F800
	private void RemoveStationService()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.stationMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.stationMarkers.Clear();
	}

	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x060010D4 RID: 4308 RVA: 0x00061670 File Offset: 0x0005F870
	public static DevStationView Instance
	{
		get
		{
			if (DevStationView.instance == null)
			{
				DevStationView.instance = new DevStationView();
			}
			return DevStationView.instance;
		}
	}

	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x060010D5 RID: 4309 RVA: 0x00061688 File Offset: 0x0005F888
	// (set) Token: 0x060010D6 RID: 4310 RVA: 0x00061690 File Offset: 0x0005F890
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

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x060010D7 RID: 4311 RVA: 0x00061699 File Offset: 0x0005F899
	// (set) Token: 0x060010D8 RID: 4312 RVA: 0x000616A4 File Offset: 0x0005F8A4
	public Station Station
	{
		get
		{
			return this.station;
		}
		set
		{
			if (this.station == value)
			{
				return;
			}
			this.station = value;
			if (this.station != null)
			{
				global::Metro.Debug.Log("Debugging station {0}.", new object[] { this.station });
				this.stationServiceGraph.Clear();
				return;
			}
			this.stationServiceGraph.RemoveFromContainer();
		}
	}

	// Token: 0x0400099F RID: 2463
	private static DevStationView instance;

	// Token: 0x040009A0 RID: 2464
	private City city;

	// Token: 0x040009A1 RID: 2465
	private Station station;

	// Token: 0x040009A2 RID: 2466
	private List<int> menuMarkers = new List<int>();

	// Token: 0x040009A3 RID: 2467
	private List<int> stationMarkers = new List<int>();

	// Token: 0x040009A4 RID: 2468
	private DevViewGraph stationServiceGraph;
}
