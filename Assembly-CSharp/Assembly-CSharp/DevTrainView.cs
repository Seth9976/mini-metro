using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000172 RID: 370
public class DevTrainView
{
	// Token: 0x060010DA RID: 4314 RVA: 0x00061718 File Offset: 0x0005F918
	public void Update()
	{
		if (this.train != null)
		{
			this.DrawConnections();
		}
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x00061728 File Offset: 0x0005F928
	public void StartDebugging()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = -Futile.screen.halfHeight + 20f;
		float num2 = -Futile.screen.halfWidth + 20f;
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 30f), "CONNECTION MODE", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 15f), "Press 't' to leave connection mode.", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num), "Click on a train to examine its connection estimates.", Color.black, -1));
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x000617DE File Offset: 0x0005F9DE
	public void StopDebugging()
	{
		this.train = null;
		this.RemoveMenu();
		this.RemoveConnections();
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x000617F3 File Offset: 0x0005F9F3
	private void DrawConnections()
	{
		this.RemoveConnections();
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x000617FC File Offset: 0x0005F9FC
	private void RemoveMenu()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.menuMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.menuMarkers.Clear();
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x0006186C File Offset: 0x0005FA6C
	private void RemoveConnections()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		foreach (int num in this.connectionMarkers)
		{
			cityDebugView.RemoveMarker(num);
		}
		this.connectionMarkers.Clear();
	}

	// Token: 0x170004CA RID: 1226
	// (get) Token: 0x060010E0 RID: 4320 RVA: 0x000618DC File Offset: 0x0005FADC
	// (set) Token: 0x060010E1 RID: 4321 RVA: 0x000618E4 File Offset: 0x0005FAE4
	public Train Train
	{
		get
		{
			return this.train;
		}
		set
		{
			this.train = value;
			if (this.train == null)
			{
				this.RemoveConnections();
			}
		}
	}

	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x060010E2 RID: 4322 RVA: 0x000618FB File Offset: 0x0005FAFB
	public static DevTrainView Instance
	{
		get
		{
			if (DevTrainView.instance == null)
			{
				DevTrainView.instance = new DevTrainView();
			}
			return DevTrainView.instance;
		}
	}

	// Token: 0x040009A5 RID: 2469
	private static DevTrainView instance;

	// Token: 0x040009A6 RID: 2470
	private Train train;

	// Token: 0x040009A7 RID: 2471
	private List<int> menuMarkers = new List<int>();

	// Token: 0x040009A8 RID: 2472
	private List<int> connectionMarkers = new List<int>();
}
