using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200016D RID: 365
public class DevAudioView
{
	// Token: 0x060010A2 RID: 4258 RVA: 0x0005FF18 File Offset: 0x0005E118
	public void Update()
	{
		this.RemoveLineLoops();
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = Futile.screen.halfHeight - 200f;
		float num2 = -Futile.screen.halfWidth + 20f;
		int num3 = 0;
		foreach (LineLoop lineLoop in this.lineLoops)
		{
			if (lineLoop != null)
			{
				string text = string.Format("line {0}: ", num3);
				if (lineLoop.LastEvent != null && lineLoop.LastEvent.IsLineActive && lineLoop.LastEvent.LineChangeType != LineChangeType.Created && !string.IsNullOrEmpty(lineLoop.LastSample))
				{
					text += string.Format("{0} at {1:N2}s", lineLoop.LastSample, lineLoop.LastSampleTime);
				}
				if (lineLoop.IsPaused)
				{
					text += ", (paused)";
				}
				else if (lineLoop.LastEvent != null)
				{
					text += string.Format(", ({0} on {1}, id {2})", lineLoop.LastEvent.LineChangeType, lineLoop.LastEvent.LineIndex, lineLoop.LastEvent.Id);
				}
				this.lineLoopMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num - (float)(15 * num3)), text, Color.black, -1));
				num3++;
			}
		}
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x000600B8 File Offset: 0x0005E2B8
	public void SetLineLoop(int lineIndex, LineLoop lineLoop)
	{
		while (this.lineLoops.Count <= lineIndex)
		{
			this.lineLoops.Add(null);
		}
		this.lineLoops[lineIndex] = lineLoop;
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x000600E4 File Offset: 0x0005E2E4
	public void StartDebugging()
	{
		global::Metro.Debug.Log("DevAudioView.StartDebugging");
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = -Futile.screen.halfHeight + 20f;
		float num2 = -Futile.screen.halfWidth + 20f;
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num + 15f), "AUDIO MODE", Color.black, -1));
		this.menuMarkers.Add(overlayDebugView.SetText(new Vector2(num2, num), "Press 'n' to leave line mode.", Color.black, -1));
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x0006017B File Offset: 0x0005E37B
	public void StopDebugging()
	{
		global::Metro.Debug.Log("DevAudioView.StopDebugging");
		this.RemoveMenu();
		this.RemoveLineLoops();
		this.lineLoops.Clear();
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x000601A0 File Offset: 0x0005E3A0
	private void RemoveMenu()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.menuMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.menuMarkers.Clear();
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x00060210 File Offset: 0x0005E410
	private void RemoveLineLoops()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.lineLoopMarkers)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.lineLoopMarkers.Clear();
	}

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x060010A8 RID: 4264 RVA: 0x00060280 File Offset: 0x0005E480
	public static DevAudioView Instance
	{
		get
		{
			if (DevAudioView.instance == null)
			{
				DevAudioView.instance = new DevAudioView();
			}
			return DevAudioView.instance;
		}
	}

	// Token: 0x04000988 RID: 2440
	private static DevAudioView instance;

	// Token: 0x04000989 RID: 2441
	private List<int> menuMarkers = new List<int>();

	// Token: 0x0400098A RID: 2442
	private List<int> lineLoopMarkers = new List<int>();

	// Token: 0x0400098B RID: 2443
	private List<LineLoop> lineLoops = new List<LineLoop>();
}
