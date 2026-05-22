using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200016E RID: 366
public class DevLineView
{
	// Token: 0x060010AA RID: 4266 RVA: 0x000602B8 File Offset: 0x0005E4B8
	public void Update()
	{
		if (this.City == null)
		{
			return;
		}
		int i = -1;
		if (this.Line != null)
		{
			for (int j = 0; j < this.City.LineCount; j++)
			{
				if (this.City.GetLine(j) == this.Line)
				{
					i = j;
					break;
				}
			}
			if (i == -1)
			{
				this.Line = null;
			}
		}
		if (this.City.LineCount > 0)
		{
			int num = 0;
			if (Input.GetKeyDown(KeyCode.Minus))
			{
				num = -1;
			}
			else if (Input.GetKeyDown(KeyCode.Equals))
			{
				num = 1;
			}
			if (num != 0)
			{
				if (i == -1)
				{
					this.Line = this.City.GetLine((num == 1) ? 0 : (this.City.LineCount - 1));
				}
				else if (this.City.LineCount > 1)
				{
					for (i += num; i >= this.City.LineCount; i -= this.City.LineCount)
					{
					}
					while (i < 0)
					{
						i += this.City.LineCount;
					}
					this.Line = this.City.GetLine(i);
				}
			}
		}
		this.UpdateLine();
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x000603CC File Offset: 0x0005E5CC
	public void StartDebugging()
	{
		global::Metro.Debug.Log("DevLineView.StartDebugging");
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = -Futile.screen.halfHeight + 20f;
		float num2 = -Futile.screen.halfWidth + 20f;
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 30f), "LINE MODE", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 15f), "Press 'y' to leave line mode.", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num), "Press +/- to select the line to debug.", Color.black, -1));
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0006048C File Offset: 0x0005E68C
	public void StopDebugging()
	{
		global::Metro.Debug.Log("DevStationView.StopDebugging");
		this.RemoveMenu();
		this.RemoveLine();
		this.Line = null;
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x000604AC File Offset: 0x0005E6AC
	private void UpdateLine()
	{
		this.RemoveLine();
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		if (this.Line != null)
		{
			for (int i = 0; i < this.Line.Count; i++)
			{
				Link link = this.Line[i];
				Vector2 vector = link.Start.Position;
				Vector2 vector2 = link.End.Position;
				Vector2 vector3 = (vector + vector2) * 0.5f;
				Vector2 vector4 = vector2 - vector;
				vector4 /= vector4.magnitude;
				vector += vector4 * 10f;
				vector2 -= vector4 * 10f;
				Vector2 vector5 = ((Mathf.Abs(Vector2.Dot(vector4, new Vector2(0f, 1f))) > 0.6f) ? new Vector2(20f, 0f) : new Vector2(0f, 20f));
				Color color = ((link.State == LinkState.MOTHBALLED) ? Color.gray : Color.black);
				this.lineMarkers.Add(cityDebugView.SetLine(vector, vector2, color, -1));
				this.lineMarkers.Add(cityDebugView.SetText(vector3 + vector5, string.Format("{0} ({1})", link.Id, link.State), Color.black, -1));
				Vector2 rotatedVector = vector4.GetRotatedVector(-30f);
				Vector2 rotatedVector2 = vector4.GetRotatedVector(30f);
				this.lineMarkers.Add(cityDebugView.SetLine(vector3, vector3 - rotatedVector * 15f, color, -1));
				this.lineMarkers.Add(cityDebugView.SetLine(vector3, vector3 - rotatedVector2 * 15f, color, -1));
				LinkConnection connection = link.Start.Connection;
				if (connection != null)
				{
					Vector2 vector6 = vector * 0.5f + vector3 * 0.5f + vector5;
					this.lineMarkers.Add(cityDebugView.SetText(vector6, string.Format("prev: {0}", connection.GetOtherStop(link.Start).Link.Id), Color.black, -1));
				}
				LinkConnection connection2 = link.End.Connection;
				if (connection2 != null)
				{
					Vector2 vector7 = vector2 * 0.5f + vector3 * 0.5f + vector5;
					this.lineMarkers.Add(cityDebugView.SetText(vector7, string.Format("next: {0}", connection2.GetOtherStop(link.End).Link.Id), Color.black, -1));
				}
			}
		}
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00060780 File Offset: 0x0005E980
	private void RemoveMenu()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.menuMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.menuMarkers.Clear();
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x000607F0 File Offset: 0x0005E9F0
	private void RemoveLine()
	{
		DebugView cityDebugView = Main.Instance.Scene.CityDebugView;
		foreach (int num in this.lineMarkers)
		{
			cityDebugView.RemoveMarker(num);
		}
		this.lineMarkers.Clear();
	}

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x060010B0 RID: 4272 RVA: 0x00060860 File Offset: 0x0005EA60
	public static DevLineView Instance
	{
		get
		{
			if (DevLineView.instance == null)
			{
				DevLineView.instance = new DevLineView();
			}
			return DevLineView.instance;
		}
	}

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00060878 File Offset: 0x0005EA78
	// (set) Token: 0x060010B2 RID: 4274 RVA: 0x00060880 File Offset: 0x0005EA80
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

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x060010B3 RID: 4275 RVA: 0x00060889 File Offset: 0x0005EA89
	// (set) Token: 0x060010B4 RID: 4276 RVA: 0x00060894 File Offset: 0x0005EA94
	public Line Line
	{
		get
		{
			return this.line;
		}
		set
		{
			this.line = value;
			global::Metro.Debug.Log("DevLineView: Switching line to {0}.", new object[] { (value == null) ? "null" : value.Index.ToString() });
		}
	}

	// Token: 0x0400098C RID: 2444
	private static DevLineView instance;

	// Token: 0x0400098D RID: 2445
	private City city;

	// Token: 0x0400098E RID: 2446
	private Line line;

	// Token: 0x0400098F RID: 2447
	private List<int> menuMarkers = new List<int>();

	// Token: 0x04000990 RID: 2448
	private List<int> lineMarkers = new List<int>();
}
